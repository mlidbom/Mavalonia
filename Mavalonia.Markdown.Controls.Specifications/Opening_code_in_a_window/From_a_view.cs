using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Layout;
using Avalonia.Media;
using Avalonia.Styling;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.Diagrams;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Rendering.Blocks;
using static Compze.Must.MustActions;

namespace Mavalonia.Markdown.Controls.Specifications.Opening_code_in_a_window;

public abstract class From_a_view
{
   const string Code = "var one = 1;";
   const string Markdown = $"text\n\n```csharp\n{Code}\n```\n\n```\ntwo\n```";

   static OpenedCodeWindow Open(ViewInAWindow view, string code)
   {
      view.Window.MoveThePointerTo(view.CenterOf(code));
      return OpenedCodeWindow.ClickOpen(view.Window);
   }

   public class that_is_in_a_window : From_a_view
   {
      readonly ViewInAWindow _view = new(Markdown);

      [XFOnUIThread] public void there_is_no_button_while_the_pointer_is_elsewhere()
      {
         _view.Window.MoveThePointerTo(_view.CenterOf("text"));
         OpenedCodeWindow.FindOpenButton(_view.Window).Must().BeNull();
      }

      [XFOnUIThread] public void the_window_shows_the_code_and_says_its_language()
      {
         var opened = Open(_view, "one");
         (opened.Window.Title, opened.Text).Must().Be(("Code block · csharp", Code));
      }

      [XFOnUIThread] public void of_code_without_a_language_it_says_none()
      {
         var opened = Open(_view, "two");
         (opened.Window.Title, opened.Text).Must().Be(("Code block", "two"));
      }

      [XFOnUIThread] public void code_that_has_fences_itself_is_shown_as_it_is()
      {
         var view = new ViewInAWindow("~~~~md\n~~~\n```cs\nx\n```\n~~~\n~~~~");
         Open(view, "x").Text.Must().Be("~~~\n```cs\nx\n```\n~~~");
      }

      [XFOnUIThread] public void the_code_can_be_opened_from_a_view_that_is_only_as_wide_as_one_character()
      {
         var view = new ViewInAWindow("```cs\nx\n```") { View = { HorizontalAlignment = HorizontalAlignment.Left } };
         view.Window.RenderFrame();
         Open(view, "x").Text.Must().Be("x");
      }

      [XFOnUIThread] public void in_the_window_the_code_can_be_copied_but_not_opened_once_more() => Open(_view, "one").ButtonLabels.Must().SequenceEqual(["csharp · Copy"]);

      [XFOnUIThread] public void a_label_of_a_link_in_the_code_is_shown_in_the_window_too()
      {
         _view.View.Links = [new(_view.RangeOf("one"), "the first") { Label = "a label" }];
         var opened = Open(_view, "var");
         (opened.Text, opened.View.DisplayedText).Must().Be((Code, "var a label = 1;"));
      }

      [XFOnUIThread] public void only_the_links_in_that_code_are_in_the_window()
      {
         _view.View.Links = [new(_view.RangeOf("text"), "the text"), new(_view.RangeOf("two"), "the second")];
         Open(_view, "two").View.Links.Select(it => (it.Range.Start, it.Range.Length, it.Target)).Must().SequenceEqual([(0, 3, "the second")]);
      }

      [XFOnUIThread] public void a_click_on_a_link_in_the_window_is_one_in_the_view()
      {
         _view.View.Links = [new(_view.RangeOf("one"), "the first")];
         var opened = Open(_view, "var");
         opened.Window.Click(opened.BoundsOf("one").Center, RawInputModifiers.Control);
         _view.LinkClicks.Select(it => (it.Target, it.KeyModifiers)).Must().SequenceEqual([("the first", KeyModifiers.Control)]);
      }

      [XFOnUIThread] public void several_can_be_open()
      {
         var first = Open(_view, "one");
         _view.Window.SwitchTo(); // It's behind the first.
         var second = Open(_view, "two");
         (first.Window.IsOpen, second.Window.IsOpen).Must().Be((true, true));
      }

      [XFOnUIThread] public void it_is_closed_with_the_window_of_the_view()
      {
         var opened = Open(_view, "one");
         _view.Window.Close();
         opened.Window.IsOpen.Must().BeFalse();
      }

      [XFOnUIThread] public async Task it_stays_open_and_as_it_is_when_the_view_is_gone()
      {
         await ViewInAWindow.WorkOutTheColoursOf(Code, "csharp");
         _view.View.FontSize = 21;
         var opened = Open(_view, "one");
         var before = opened.Window.RenderFrame().Fingerprint;
         _view.Window.Content = new Panel();
         opened.Window.RenderFrame().Fingerprint.Must().Be(before);
      }

      [XFOnUIThread] public void Escape_closes_it()
      {
         var opened = Open(_view, "one");
         opened.Window.Press(PhysicalKey.Escape);
         opened.Window.IsOpen.Must().BeFalse();
      }

      [XFOnUIThread] public void Escape_first_selects_nothing_where_something_is_selected()
      {
         var opened = Open(_view, "one");
         opened.Window.Press(PhysicalKey.A, RawInputModifiers.Control);
         opened.Window.Press(PhysicalKey.Escape);
         (opened.View.IsAnythingSelected, opened.Window.IsOpen).Must().Be((false, true));
      }
   }

   public class whose_looks_the_application_has_set : From_a_view
   {
      readonly ViewInAWindow _view = new(Markdown, ThemeVariant.Dark) { View = { FontSize = 21, MonospaceFontFamily = "Consolas", LinkForeground = Brushes.Red } };

      [XFOnUIThread] public void the_code_has_those_in_the_window()
      {
         var opened = Open(_view, "one");
         (opened.Window.ActualTheme, opened.View.FontSize, opened.View.MonospaceFontFamily.Name, ReferenceEquals(opened.View.LinkForeground, Brushes.Red)).Must().Be((ThemeVariant.Dark, 21d, "Consolas", true));
      }

      [XFOnUIThread] public void it_follows_as_they_become_others()
      {
         var opened = Open(_view, "one");
         _view.View.FontSize = 14;
         _view.Window.Theme = ThemeVariant.Light;
         (opened.Window.ActualTheme, opened.View.FontSize).Must().Be((ThemeVariant.Light, 14d));
      }
   }

   public class with_a_line_that_is_longer_than_the_window_is_wide : From_a_view
   {
      static readonly string Line = $"start {string.Concat(Enumerable.Repeat("long ", 200))}end";

      [XFOnUIThread] public void it_does_not_wrap_and_is_scrolled_sideways()
      {
         var opened = Open(new ViewInAWindow($"```\n{Line}\n```"), "start");
         new
         {
            isOnOneLine = opened.BoundsOf("start").Top.Equals(opened.BoundsOf("end").Top),
            isScrolled = opened.ScrollViewer.Extent.Width > opened.BoundsOf("end").Right && opened.ScrollViewer.ScrollBarMaximum.X > 1000
         }.Must().Be(new { isOnOneLine = true, isScrolled = true });
      }
   }

   public class with_a_diagram_that_is_wider_than_the_view : From_a_view
   {
      readonly ViewInAWindow _view = new(ADiagram.MarkdownOfAWideOne);

      public with_a_diagram_that_is_wider_than_the_view() => _view.Window.RenderFramesUntil(() => _view.View.BoundsOf(_view.RangeOf(ADiagram.DescriptionOfAWideOne)).Count == 1);

      [XFOnUIThread] public void it_is_as_large_in_the_window_as_it_is_drawn()
      {
         var inTheView = _view.BoundsOf(ADiagram.DescriptionOfAWideOne);
         var opened = OpenedCodeWindow.OpenBy(() => _view.Click(ADiagram.DescriptionOfAWideOne));
         opened.Window.RenderFramesUntil(() => opened.View.BoundsOf(new(0, opened.Text.Length)).Count == 1);
         opened.Window.RenderFrame().SaveForInspectionAs("A diagram in a window of its own");
         var inTheWindow = opened.BoundsOf(opened.Text);
         (inTheView.Width < 800, inTheWindow.Width > 1100, inTheWindow.Height > inTheView.Height * 1.3).Must().Be((true, true, true));
      }
   }

   public class that_is_in_a_window_of_another_program : From_a_view
   {
      readonly ViewInAWindow _view = ViewInAWindow.OfAnotherProgram(Markdown);

      Button? FindOpenButtonAtCode()
      {
         _view.Window.MoveThePointerTo(_view.CenterOf("one"));
         return OpenedCodeWindow.FindOpenButton(_view.Window);
      }

      [XFOnUIThread] public void there_is_no_button() => (FindOpenButtonAtCode()?.Content as string).Must().BeNull();

      [XFOnUIThread] public void there_is_one_when_the_application_shows_windows()
      {
         _view.View.ShowCodeWindow = _ => Task.CompletedTask;
         FindOpenButtonAtCode()!.Content.Must().Be("Open");
      }
   }

   public class whose_windows_the_application_shows : From_a_view
   {
      readonly ViewInAWindow _view = new(Markdown);

      [XFOnUIThread] public void it_shows_the_window_as_large_as_it_wants()
      {
         _view.View.ShowCodeWindow = window =>
         {
            (window.Width, window.Height) = (432, 321);
            return _view.Window.ShowOwned(window);
         };
         var opened = Open(_view, "one");
         (opened.Window.Size.Width, opened.Window.Size.Height, _view.Window.OwnedWindows.Count).Must().Be((432d, 321d, 1));
      }

      [XFOnUIThread] public void one_can_be_opened_again_after_it_has_failed_to_show_one()
      {
         _view.View.ShowCodeWindow = _ => throw new NotSupportedException();
         Invoking(() => Open(_view, "one")).Must().Throw<NotSupportedException>();
         _view.View.ShowCodeWindow = null;
         Open(_view, "one").Text.Must().Be(Code);
      }
   }

   public class whose_windows_the_application_creates : From_a_view
   {
      readonly ViewInAWindow _view = new(Markdown);
      readonly List<CodeBlock> _blocks = [];
      readonly MarkdownView _code = new() { MaxLineLength = 40, MaxDiffLines = 3 };

      public whose_windows_the_application_creates() => _view.View.CreateCodeWindow = block =>
      {
         _blocks.Add(block);
         return new WindowOfTheApplication(block, _code);
      };

      [XFOnUIThread] public void it_is_given_the_code_as_the_markdown_has_it()
      {
         _view.View.Links = [new(_view.RangeOf("one"), "the first") { Label = "a label" }];
         Open(_view, "var");
         _blocks.Select(it => (it.Language, it.Text.Value)).Must().SequenceEqual([("csharp", Code)]);
      }

      [XFOnUIThread] public void its_window_shows_the_code_in_its_view_beside_what_else_it_has()
      {
         var opened = Open(_view, "one");
         (opened.Text, ReferenceEquals(opened.View, _code), opened.ButtonLabels.Count, opened.Window.Seen<TextBlock>().Count(it => it.Text == "a notice")).Must().Be((Code, true, 1, 1));
      }

      [XFOnUIThread] public void a_click_on_a_link_in_the_window_is_one_in_the_view()
      {
         _code.Links = [new(new(4, 3), "from the application")];
         var opened = Open(_view, "one");
         opened.Window.Click(opened.BoundsOf("one").Center);
         _view.ClickedLinks.Must().SequenceEqual(["from the application"]);
      }

      [XFOnUIThread] public void a_click_that_its_window_handles_is_not()
      {
         _code.Links = [new(new(4, 3), "from the application")];
         _code.LinkClicked += (_, click) => click.Handled = true;
         var opened = Open(_view, "one");
         opened.Window.Click(opened.BoundsOf("one").Center);
         _view.ClickedLinks.Must().BeEmpty();
      }

      class WindowOfTheApplication : CodeWindow
      {
         public WindowOfTheApplication(CodeBlock block, MarkdownView view) : base(block, view)
         {
            var code = (Control)Content!;
            Content = null;
            Content = new DockPanel { Children = { new TextBlock { Text = "a notice", [DockPanel.DockProperty] = Dock.Bottom }, code } };
         }
      }
   }
}
