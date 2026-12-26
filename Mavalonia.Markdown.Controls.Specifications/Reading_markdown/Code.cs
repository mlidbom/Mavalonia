using Avalonia;
using Avalonia.Controls;
using Avalonia.Input.Platform;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.VisualTree;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Reading_markdown;

public class Code
{
   const string Markdown = "text\n\n```csharp\nvar one = 1;\n```\n\n```\ntwo\n```";

   readonly ViewInAWindow _view = new(Markdown);

   Button? CopyButton => _view.View.GetVisualDescendants().OfType<Button>().SingleOrDefault(it => it.IsEffectivelyVisible && it.Content as string != "Open");

   [XFOnUIThread] public void has_no_copy_button_while_the_pointer_is_elsewhere() => (CopyButtonAt("text")?.Content as string).Must().BeNull();
   [XFOnUIThread] public void has_a_copy_button_that_says_its_language_while_the_pointer_is_over_it() => CopyButtonAt("one")!.Content.Must().Be("csharp · Copy");
   [XFOnUIThread] public void without_a_language_has_a_copy_button_while_the_pointer_is_over_it() => CopyButtonAt("two")!.Content.Must().Be("Copy");

   [XFOnUIThread] public void in_a_language_with_underscores_has_a_copy_button_that_shows_them_all()
   {
      _view.View.Markdown = "```a_b_c\none\n```";
      _view.Window.RenderFrame();
      TextShownOn(CopyButtonAt("one")!).Must().Be("a_b_c · Copy");
   }

   ///<summary>The text that a person sees on <paramref name="button"/>, which isn't its content where that marks an access key.</summary>
   static string TextShownOn(Button button) => string.Concat(button.GetVisualDescendants().OfType<TextBlock>().Single().TextLayout.TextLines.SelectMany(it => it.TextRuns).Select(it => it.Text.ToString()));

   [XFOnUIThread] public void the_buttons_fit_above_the_code_and_below_the_preceding_text_without_moving_either()
   {
      _view.View.OpenCodeBlockRequested += (_, _) => { };
      var preceding = _view.BoundsOf("text");
      var code = _view.BoundsOf("one");
      var copy = CopyButtonAt("one")!;
      foreach(var button in new[] { OpenButton!, copy })
         BoundsOf(button).Must().Satisfy(it => it.Top >= preceding.Bottom && it.Bottom <= code.Top);
      (_view.BoundsOf("text"), _view.BoundsOf("one")).Must().Be((preceding, code));
   }

   [XFOnUIThread] public void the_buttons_end_where_code_that_is_wider_than_they_are_does()
   {
      const string line = "a line of code that is a good deal wider than the buttons";
      _view.View.Markdown = $"```\n{line}\n```";
      _view.Window.RenderFrame();
      BoundsOf(CopyButtonAt(line)!).Right.Must().Satisfy(it => Math.Abs(it - _view.BoundsOf(line).Right) < 10);
   }

   [XFOnUIThread] public async Task is_copied_with_a_copy_button_that_is_further_to_the_right_than_the_code()
   {
      _view.View.OpenCodeBlockRequested += (_, _) => { };
      _view.View.Markdown = "```csharp\nx\n```";
      _view.Window.RenderFrame();
      var copy = CenterOf(CopyButtonAt("x")!);
      copy.X.Must().BeGreaterThan(_view.BoundsOf("x").Right + 20);

      _view.Window.MoveThePointerTo(copy);
      _view.Window.Click(copy);
      (await _view.Window.Clipboard.TryGetTextAsync()).Must().Be("x");
   }

   [XFOnUIThread] public void the_background_does_not_show_through_either_button_even_under_the_pointer()
   {
      _view.View.OpenCodeBlockRequested += (_, _) => { };
      var copy = CopyButtonAt("one")!;
      _view.Window.MoveThePointerTo(CenterOf(copy));
      _view.ScrollViewer.Background = Brushes.Blue;
      var blue = _view.Window.RenderFrame();
      _view.ScrollViewer.Background = Brushes.Orange;
      var orange = _view.Window.RenderFrame();
      foreach(var button in new[] { OpenButton!, copy })
      {
         var face = PixelRect.FromRect(BoundsOf(button).Deflate(4), scale: 1);
         blue.PixelsThatDifferFrom(orange, face).Sum().Must().Be(0);
      }
   }

   [XFOnUIThread] public void a_taller_button_style_fits_between_the_preceding_text_and_the_code()
   {
      _view.View.Styles.Add(new Style(it => it.OfType<Button>()) { Setters = { new Setter(Button.MinHeightProperty, 52d) } });
      _view.Window.RenderFrame();
      BoundsOf(CopyButtonAt("one")!).Must().Satisfy(it => it.Height >= 52 && it.Top >= _view.BoundsOf("text").Bottom && it.Bottom <= _view.BoundsOf("one").Top);
   }

   [XFOnUIThread] public async Task is_copied_as_text_with_the_copy_button()
   {
      _view.Window.Click(CenterOf(CopyButtonAt("one")!));
      new { Text = await _view.Window.Clipboard.TryGetTextAsync(), CopyButton!.Content }.Must().Satisfy(it => it.Text == "var one = 1;" && (string?)it.Content == "Copied");
   }

   [XFOnUIThread] public void open_is_offered_only_when_the_application_handles_it()
   {
      CopyButtonAt("one");
      OpenButton.Must().BeNull();
      _view.View.OpenCodeBlockRequested += Open;
      _view.Window.RenderFrame();
      OpenButton!.Content.Must().Be("Open");
      _view.View.OpenCodeBlockRequested -= Open;
      _view.Window.RenderFrame();
      OpenButton.Must().BeNull();

      static void Open(object? sender, OpenCodeBlockRequestedEventArgs request) { }
   }

   [XFOnUIThread] public void open_can_be_clicked_on_a_block_that_sizes_to_one_character()
   {
      _view.View.Markdown = "```cs\nx\n```";
      _view.View.HorizontalAlignment = Avalonia.Layout.HorizontalAlignment.Left;
      string? opened = null;
      _view.View.OpenCodeBlockRequested += (_, request) => opened = request.CodeBlock.Text.Value;
      _view.Window.RenderFrame();
      CopyButtonAt("x");
      _view.Window.Click(CenterOf(OpenButton!));
      opened.Must().Be("x");
   }

   [XFOnUIThread] public void open_gives_the_application_the_pointed_blocks_original_text_and_language()
   {
      _view.View.Links = [new(_view.RangeOf("one"), "first") { Label = "a link label" }];
      var opened = new List<(string Text, string Language)>();
      _view.View.OpenCodeBlockRequested += (_, request) => opened.Add((request.CodeBlock.Text.Value, request.CodeBlock.Language));
      CopyButtonAt("var");
      _view.Window.Click(CenterOf(OpenButton!));
      CopyButtonAt("two");
      _view.Window.Click(CenterOf(OpenButton!));
      opened.Must().SequenceEqual([("var one = 1;", "csharp"), ("two", "")]);
   }

   Button? OpenButton => _view.View.GetVisualDescendants().OfType<Button>().SingleOrDefault(it => it.IsEffectivelyVisible && it.Content as string == "Open");

   [XFOnUIThread] public async Task in_a_language_that_is_known_gets_colours()
   {
      var withoutColours = new ViewInAWindow(Markdown) { View = { ColoursCode = false } }.Window.RenderFrame().Fingerprint;
      for(var time = 0; time < 400 && _view.Window.RenderFrame().Fingerprint == withoutColours; time++) await Task.Delay(10);

      _view.Window.RenderFrame().SaveForInspectionAs("Code with colours");
      _view.Window.RenderFrame().Fingerprint.Must().NotBe(withoutColours);
   }

   [XFOnUIThread] public async Task is_as_high_with_colours_as_without_them()
   {
      var height = _view.View.DesiredSize.Height;
      await Task.Delay(500);
      _view.View.InvalidateMeasure();
      _view.Window.RenderFrame();
      _view.View.DesiredSize.Height.Must().Be(height);
   }

   public class when_the_markdown_changes_under_the_pointer : Code
   {
      public when_the_markdown_changes_under_the_pointer() => _view.Window.MoveThePointerTo(CenterOf(CopyButtonAt("one")!));

      Button? CopyButtonAfterChangingTo(string markdown)
      {
         _view.View.Markdown = markdown;
         _view.Window.RenderFrame();
         return CopyButton;
      }

      [XFOnUIThread] public async Task is_copied_as_it_is_then()
      {
         _view.Window.Click(CenterOf(CopyButtonAfterChangingTo("text\n\n```csharp\nvar one = 1;\nvar more = 2;\n```")!));
         (await _view.Window.Clipboard.TryGetTextAsync()).Must().Be("var one = 1;\nvar more = 2;");
      }

      [XFOnUIThread] public void has_a_copy_button_when_it_comes_there_then()
      {
         var view = new ViewInAWindow("text");
         view.Window.MoveThePointerTo(view.CenterOf("text"));
         view.View.Markdown = "```\ntext\n```";
         view.Window.RenderFrame();
         view.View.GetVisualDescendants().OfType<Button>().Where(it => it is { IsEffectivelyVisible: true, Bounds.Width: > 20 }).Select(it => it.Content).Must().SequenceEqual(["Copy"]);
      }

      [XFOnUIThread] public void has_no_copy_button_when_other_text_is_there_then() => (CopyButtonAfterChangingTo("text\n\nother")?.Content as string).Must().BeNull();
      [XFOnUIThread] public void the_button_follows_the_block_when_a_heading_moves_it_lower() =>
         BoundsOf(CopyButtonAfterChangingTo("# text\n\n```csharp\nvar one = 1;\n```")!).Must().Satisfy(it => it.Top >= _view.BoundsOf("text").Bottom && it.Bottom <= _view.BoundsOf("one").Top);
   }

   Button? CopyButtonAt(string text)
   {
      _view.Window.MoveThePointerTo(_view.CenterOf(text));
      return CopyButton;
   }

   Point CenterOf(Control control) => _view.Window.PointOf(control, new Rect(control.Bounds.Size).Center);
   Rect BoundsOf(Control control) => new(_view.Window.PointOf(control, default), control.Bounds.Size);
}
