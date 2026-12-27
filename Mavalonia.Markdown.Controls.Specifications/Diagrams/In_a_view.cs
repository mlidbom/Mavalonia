using System.Net;
using System.Net.Sockets;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.VisualTree;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Html;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams;

public class In_a_view
{
   static readonly DataFormat<byte[]> HtmlFormat = DataFormat.CreateBytesPlatformFormat("HTML Format");

   ///<summary>A view that shows no diagram, or none yet.</summary>
   static ViewInAWindow Show(string markdown, ThemeVariant? theme = null)
   {
      var view = new ViewInAWindow(markdown, theme);
      view.Window.RenderFrame();
      return view;
   }

   ///<summary>A view in which the diagram of <paramref name="description"/> is drawn, which <paramref name="markdown"/> has.</summary>
   static ViewInAWindow ShowDrawn(string markdown, string description = ADiagram.Description, ThemeVariant? theme = null)
   {
      var view = new ViewInAWindow(markdown, theme);
      view.Window.RenderFramesUntil(() => IsDrawn(view, description));
      return view;
   }

   ///<summary>All of a diagram is in one place. The code is on lines of its own.</summary>
   static bool IsDrawn(ViewInAWindow view, string description) => view.View.BoundsOf(view.RangeOf(description)).Count == 1 && view.BoundsOf(description) == view.BoundsOf(description[..5]);

   static string BetweenParagraphs(string markdown) => $"before\n\n{markdown}\n\nafter";

   ///<summary>How far below the text <c>before</c> the text <c>after</c> is, with <paramref name="between"/> between them, which is no diagram.</summary>
   static double HeightWith(string between) => HeightIn(Show(BetweenParagraphs(between)));

   ///<summary>As <see cref="HeightWith"/>, but with the diagram of <paramref name="description"/>.</summary>
   static double HeightWithTheDiagramOf(string description, string language = "mermaid") => HeightIn(ShowDrawn(BetweenParagraphs(ADiagram.InMarkdown(description, language)), description));

   static double HeightIn(ViewInAWindow view) => view.BoundsOf("after").Top - view.BoundsOf("before").Top;

   static string FrameOf(string markdown) => Show(markdown).Window.RenderFrame().Fingerprint;

   ///<summary>A view of what is no diagram, once it says why.</summary>
   static ViewInAWindow ShowWithTheErrorIn(string description)
   {
      var heightWithoutTheError = HeightWith(AsCode(description));
      var view = Show(BetweenParagraphs(ADiagram.InMarkdown(description)));
      view.Window.RenderFramesUntil(() => HeightIn(view) > heightWithoutTheError);
      return view;
   }

   ///<summary>As code in a language that nothing is known of.</summary>
   static string AsCode(string description) => ADiagram.InMarkdown(description, language: "x");

   public class between_paragraphs : In_a_view
   {
      readonly ViewInAWindow _view = ShowDrawn(BetweenParagraphs(ADiagram.Markdown));

      Rect BoundsOfTheDiagram => _view.BoundsOf(ADiagram.Description);

      [XFOnUIThread] public void it_is_one_thing_that_is_far_higher_than_a_line_of_code() => BoundsOfTheDiagram.Height.Must().BeGreaterThan(150);
      [XFOnUIThread] public void any_part_of_the_code_is_where_all_of_the_diagram_is() => _view.BoundsOf("OrderLine").Must().Be(BoundsOfTheDiagram);
      [XFOnUIThread] public void text_after_it_is_below_it() => _view.BoundsOf("after").Top.Must().BeGreaterThan(BoundsOfTheDiagram.Bottom);
      [XFOnUIThread] public void the_plain_text_and_the_text_displayed_have_the_code() => new[] { _view.View.PlainText.Value, _view.View.DisplayedText }.Must().SequenceEqual([$"before\n{ADiagram.Description}\nafter", $"before\n{ADiagram.Description}\nafter"]);

      [XFOnUIThread] public void a_double_click_on_it_selects_all_of_it()
      {
         var middle = _view.CenterOf(ADiagram.Description);
         _view.Window.Click(middle);
         _view.Window.Click(middle);
         _view.View.SelectedMarkdown.Must().Be(ADiagram.Description);
      }

      [XFOnUIThread] public async Task selected_with_the_text_around_it_it_is_copied_as_its_code_in_markdown_in_text_and_in_rich_text()
      {
         _view.View.SelectAll();
         await _view.View.Copy();
         new
         {
            markdown = _view.View.SelectedMarkdown,
            text = await _view.Window.Clipboard.TryGetTextAsync(),
            richText = CopiedHtml.ParseHtmlFormatOfWindows((await _view.Window.Clipboard.TryGetValueAsync(HtmlFormat))!).Markdown
         }.Must().Be(new { markdown = _view.View.Markdown, text = (string?)$"before\n\n{ADiagram.Description}\n\nafter", richText = _view.View.Markdown });
      }

      [XFOnUIThread] public async Task its_copy_button_copies_the_code()
      {
         _view.Window.MoveThePointerTo(_view.CenterOf(ADiagram.Description));
         _view.Window.RenderFrame();
         _view.Window.ClickTheCenterOf(_view.View.GetVisualDescendants().OfType<Button>().Single(it => it.IsEffectivelyVisible));
         (await _view.Window.Clipboard.TryGetTextAsync()).Must().Be(ADiagram.Description);
      }

      [XFOnUIThread] public void a_link_of_the_application_after_it_is_clicked_where_it_is_seen()
      {
         _view.View.Links = [new TextLink(_view.RangeOf("after"), "x")];
         _view.Click("after").ClickedLinks.Must().SequenceEqual(["x"]);
      }

      [XFOnUIThread] public void a_link_of_the_application_over_a_part_of_the_code_is_neither_drawn_nor_clicked()
      {
         var without = _view.Window.RenderFrame().Fingerprint;
         _view.View.Links = [new TextLink(_view.RangeOf("Order"), "x")];
         new { frame = _view.Window.RenderFrame().Fingerprint, clicked = _view.Click("Order").ClickedLinks.Count }.Must().Be(new { frame = without, clicked = 0 });
      }

      [XFOnUIThread] public void a_label_of_such_a_link_leaves_the_diagram_and_the_text_as_they_are()
      {
         var without = _view.Window.RenderFrame().Fingerprint;
         _view.View.Links = [new TextLink(_view.RangeOf("Order"), "x") { Label = "a longer label" }];
         new { frame = _view.Window.RenderFrame().Fingerprint, _view.View.DisplayedText }.Must().Be(new { frame = without, DisplayedText = _view.View.PlainText.Value });
      }

      [XFOnUIThread] public void a_label_of_a_link_before_it_leaves_it_a_diagram()
      {
         var height = HeightIn(_view);
         _view.View.Links = [new TextLink(_view.RangeOf("before"), "x") { Label = "a longer label" }];
         _view.Window.RenderFrame();
         HeightIn(_view).Must().Be(height);
      }

      [XFOnUIThread] public void many_highlights_over_the_code_are_seen_as_one_so_that_they_do_not_hide_what_is_under_them()
      {
         var translucent = new SolidColorBrush(Colors.Yellow, 0.2);
         _view.View.Highlights = [new TextHighlight(_view.RangeOf("Order"), translucent)];
         var one = _view.Window.RenderFrame().Fingerprint;
         _view.View.Highlights = [.._view.View.Highlights, new TextHighlight(_view.RangeOf("OrderLine"), translucent), new TextHighlight(_view.RangeOf("Total"), translucent)];
         _view.Window.RenderFrame().Fingerprint.Must().Be(one);
      }

      [XFOnUIThread] public void a_highlight_over_a_part_of_the_code_is_drawn_behind_all_of_it()
      {
         var without = _view.Window.RenderFrame();
         _view.View.Highlights = [new TextHighlight(_view.RangeOf("OrderLine"), Brushes.Yellow)];
         _view.Window.RenderFrame().PixelsThatDifferFrom(without, _view.PixelsOf(ADiagram.Description)).Skip(1).SkipLast(1).All(it => it > 0).Must().BeTrue();
      }
   }

   public class in_a_theme : In_a_view
   {
      static readonly string Markdown = $"The text before it.\n\n{ADiagram.Markdown}\n\nThe text after it.";

      [XFOnUIThread] public void that_is_switched_to_it_is_drawn_as_it_is_in_a_view_that_was_in_that_theme_from_the_start()
      {
         var theme = new ThemeVariantScope { RequestedThemeVariant = ThemeVariant.Light };
         var window = InThe(theme);
         var light = window.RenderFrame().Fingerprint;
         theme.RequestedThemeVariant = ThemeVariant.Dark;
         var dark = InThe(new ThemeVariantScope { RequestedThemeVariant = ThemeVariant.Dark }).RenderFrame().Fingerprint;
         window.RenderFramesUntil(() => window.RenderFrame().Fingerprint == dark);
         dark.Must().NotBe(light);

         static HeadlessWindow InThe(ThemeVariantScope theme)
         {
            var view = new MarkdownView { Markdown = Markdown };
            theme.Child = view;
            var window = new HeadlessWindow(theme);
            window.RenderFramesUntil(() => view.BoundsOf(new PlainTextRange(view.PlainText.Value.IndexOf("Total", StringComparison.Ordinal), 5))[0].Height > 100);
            return window;
         }
      }

      [XFOnUIThread] public void that_is_light_it_is_seen() => ShowDrawn(Markdown, theme: ThemeVariant.Light).Window.RenderFrame().SaveForInspectionAs("A diagram in a view in the light theme");
      [XFOnUIThread] public void that_is_dark_it_is_seen() => ShowDrawn(Markdown, theme: ThemeVariant.Dark).Window.RenderFrame().SaveForInspectionAs("A diagram in a view in the dark theme");
   }

   public class of_another_size : In_a_view
   {
      [XFOnUIThread] public void with_larger_text_it_is_larger_in_proportion()
      {
         var view = ShowDrawn(ADiagram.Markdown);
         var width = view.BoundsOf(ADiagram.Description).Width;
         view.View.FontSize *= 1.5;
         view.Window.RenderFrame();
         view.BoundsOf(ADiagram.Description).Width.Must().Satisfy(it => Math.Abs(it - width * 1.5) < 1);
      }
   }

   public class that_is_wider_than_the_view : In_a_view
   {
      readonly ViewInAWindow _view = ShowDrawn(BetweenParagraphs(ADiagram.MarkdownOfAWideOne), ADiagram.DescriptionOfAWideOne);
      readonly List<string> _opened = [];

      void LetBlocksBeOpened()
      {
         _view.View.OpenCodeBlockRequested += (_, request) => _opened.Add(request.CodeBlock.Text.Value);
         _view.Window.RenderFrame();
      }

      [XFOnUIThread] public void it_is_made_smaller_to_fit() => _view.BoundsOf(ADiagram.DescriptionOfAWideOne).Right.Must().Satisfy(it => it <= _view.View.Bounds.Width && it > _view.View.Bounds.Width - 30);

      [XFOnUIThread] public void a_click_on_it_opens_its_block()
      {
         LetBlocksBeOpened();
         _view.Click(ADiagram.DescriptionOfAWideOne);
         _opened.Must().SequenceEqual([ADiagram.DescriptionOfAWideOne]);
      }

      [XFOnUIThread] public void a_click_on_the_text_beside_it_opens_nothing()
      {
         LetBlocksBeOpened();
         _view.Click("after");
         _opened.Must().BeEmpty();
      }

      [XFOnUIThread] public void selecting_from_it_to_the_text_after_it_opens_nothing()
      {
         LetBlocksBeOpened();
         _view.Select(ADiagram.DescriptionOfAWideOne, "after");
         _opened.Must().BeEmpty();
      }

      [XFOnUIThread] public void it_is_seen() => _view.Window.RenderFrame().SaveForInspectionAs("A diagram that is wider than the view");
   }

   [XFOnUIThread] public void a_click_on_one_that_there_is_room_for_opens_nothing_as_it_would_be_no_larger()
   {
      var view = ShowDrawn(ADiagram.Markdown);
      var opened = 0;
      view.View.OpenCodeBlockRequested += (_, _) => opened++;
      view.Window.RenderFrame();
      view.Click(ADiagram.Description);
      opened.Must().Be(0);
   }

   public class of_a_sequence_with_a_long_message : In_a_view
   {
      static readonly string Description = ADiagram.DescriptionOfASequenceWith("At the start: its rules, a list of its skills, a list of its memories");

      readonly ViewInAWindow _view = ShowDrawn(ADiagram.InMarkdown(Description), Description);

      [XFOnUIThread] public void it_is_wider_than_with_a_short_message_so_that_the_message_is_not_cut_off()
      {
         var descriptionWithAShortMessage = ADiagram.DescriptionOfASequenceWith("Start");
         var viewWithAShortMessage = ShowDrawn(ADiagram.InMarkdown(descriptionWithAShortMessage), descriptionWithAShortMessage);
         _view.BoundsOf(Description).Width.Must().BeGreaterThan(viewWithAShortMessage.BoundsOf(descriptionWithAShortMessage).Width + 50);
      }

      [XFOnUIThread] public void it_is_seen() => _view.Window.RenderFrame().SaveForInspectionAs("A diagram of a sequence with a long message");
   }

   public class with_long_text : In_a_view
   {
      const string Text = "Some memories were summarised when memory was low";

      ///<summary>With one that <see cref="NarrowFont"/> lacks. All of the text is then drawn in the font that has it, whose letters are far wider.</summary>
      const string TextWithASymbol = "Some memories were summarised ✓ when memory was low";

      static readonly FontFamily WideFont = new("Segoe UI");
      static readonly FontFamily NarrowFont = new("Times New Roman");

      ///<summary>
      /// Avalonia's Inter, which is in an assembly of the application's. Diagrams are drawn in another,<br/>
      /// as what draws them finds only the fonts of the system.
      ///</summary>
      static readonly FontFamily FontInTheApplication = new("fonts:Inter#Inter");

      static string InASequence(string text) => $"sequenceDiagram\n    Cloyt->>Aigent: {text}";
      static string InAFlowchart(string text) => $"flowchart TD\n    a -->|{text}| b";

      static ViewInAWindow ShowDrawnIn(FontFamily font, string description)
      {
         var view = new ViewInAWindow(ADiagram.InMarkdown(description)) { View = { FontFamily = font } };
         view.Window.RenderFramesUntil(() => IsDrawn(view, description));
         return view;
      }

      ///<summary>
      /// How much wider the diagram is than its longest text is drawn, in pixels. The label is as much wider than any text whose width is known,<br/>
      /// and the diagram than the label, but for a few pixels.
      ///</summary>
      static int RoomBesideTheTextOf(string description, FontFamily font)
      {
         var diagram = PixelsOfADiagram.In(ShowDrawnIn(font, description), description);
         return diagram.Width - diagram.WidthOfTheLongestText;
      }

      static void MustBeAlike(int room, int otherRoom) => new { room, otherRoom }.Must().Satisfy(it => Math.Abs(it.room - it.otherRoom) <= 5);

      [XFOnUIThread] public void a_sequence_has_the_same_room_for_it_in_a_wide_font_as_in_a_narrow_one() =>
         MustBeAlike(RoomBesideTheTextOf(InASequence(Text), WideFont), RoomBesideTheTextOf(InASequence(Text), NarrowFont));

      [XFOnUIThread] public void a_flowchart_has_the_same_room_for_it_in_a_wide_font_as_in_a_narrow_one() =>
         MustBeAlike(RoomBesideTheTextOf(InAFlowchart(Text), WideFont), RoomBesideTheTextOf(InAFlowchart(Text), NarrowFont));

      [XFOnUIThread] public void there_is_the_same_room_for_it_in_a_font_that_only_the_application_has() =>
         MustBeAlike(RoomBesideTheTextOf(InAFlowchart(Text), FontInTheApplication), RoomBesideTheTextOf(InAFlowchart(Text), NarrowFont));

      [XFOnUIThread] public void there_is_the_same_room_for_it_with_a_symbol_that_its_font_lacks() =>
         MustBeAlike(RoomBesideTheTextOf(InAFlowchart(TextWithASymbol), NarrowFont), RoomBesideTheTextOf(InAFlowchart(Text), NarrowFont));

      [XFOnUIThread] public void in_a_sequence_it_is_seen() => ShowDrawnIn(WideFont, InASequence(Text)).Window.RenderFrame().SaveForInspectionAs("A diagram of a sequence with long text");
      [XFOnUIThread] public void in_a_flowchart_it_is_seen() => ShowDrawnIn(WideFont, InAFlowchart(Text)).Window.RenderFrame().SaveForInspectionAs("A diagram of a flowchart with long text");
   }

   public class of_a_sequence_with_notes_before_its_first_message : In_a_view
   {
      static readonly string DescriptionWithoutNotes = ADiagram.DescriptionOfASequenceWithNotes();
      static readonly string DescriptionWithOneNote = ADiagram.DescriptionOfASequenceWithNotes("An aigent starts");
      static readonly string DescriptionWithTwoNotes = ADiagram.DescriptionOfASequenceWithNotes("An aigent starts", "It has no context yet");

      [XFOnUIThread] public void it_is_higher_than_without_a_note_so_that_the_note_does_not_hide_the_message() => HeightWithTheDiagramOf(DescriptionWithOneNote).Must().BeGreaterThan(HeightWithTheDiagramOf(DescriptionWithoutNotes) + 20);
      [XFOnUIThread] public void it_is_higher_with_a_second_note_so_that_neither_hides_the_other() => HeightWithTheDiagramOf(DescriptionWithTwoNotes).Must().BeGreaterThan(HeightWithTheDiagramOf(DescriptionWithOneNote) + 20);
      [XFOnUIThread] public void it_is_seen() => ShowDrawn(ADiagram.InMarkdown(DescriptionWithTwoNotes), DescriptionWithTwoNotes).Window.RenderFrame().SaveForInspectionAs("A diagram of a sequence with notes before its first message");
   }

   public class of_a_flowchart_that_uses_an_id_twice : In_a_view
   {
      [XFOnUIThread] public void it_is_drawn_when_two_subgraphs_have_it() => MustBeDrawn("flowchart TD\n    subgraph one\n        a\n    end\n    subgraph one\n        b\n    end");

      [XFOnUIThread] public void it_is_drawn_when_a_subgraph_and_a_node_in_it_have_it_and_an_arrow_leads_there() => MustBeDrawn("flowchart LR\n    subgraph one\n        one\n    end\n    x --> one");

      static void MustBeDrawn(string description) => IsDrawn(ShowDrawn(ADiagram.InMarkdown(description), description), description).Must().BeTrue();
   }

   public class of_a_class_with_a_member_in_Japanese : In_a_view
   {
      static readonly string Description = DescriptionWith(type: "日本語の名前", member: "注文の合計金額を計算する");

      static string DescriptionWith(string type, string member) => $"classDiagram\n    class Order {{\n        +{type} {member}\n    }}";

      [XFOnUIThread] public void it_is_wider_than_with_as_many_Latin_letters_as_those_are_narrower()
      {
         var descriptionInLatin = DescriptionWith(type: "string", member: "CalculateSum");
         WidthOf(Description).Must().BeGreaterThan(WidthOf(descriptionInLatin) + 50);

         static double WidthOf(string description) => ShowDrawn(ADiagram.InMarkdown(description), description).BoundsOf(description).Width;
      }

      [XFOnUIThread] public void it_is_seen() => ShowDrawn(ADiagram.InMarkdown(Description), Description).Window.RenderFrame().SaveForInspectionAs("A diagram of a class with a member in Japanese");
   }

   public class where_the_block_says_it_otherwise : In_a_view
   {
      [XFOnUIThread] public void a_language_in_capitals_is_the_same() => HeightWithTheDiagramOf(ADiagram.Description, "Mermaid").Must().Be(HeightWithTheDiagramOf(ADiagram.Description));
      [XFOnUIThread] public void a_block_in_another_language_is_code() => HeightWith(ADiagram.InMarkdown(ADiagram.Description, "text")).Must().Be(HeightWith(AsCode(ADiagram.Description)));
      [XFOnUIThread] public void a_block_that_no_fence_ends_yet_is_code() => FrameOf(ADiagram.Markdown[..^3]).Must().Be(FrameOf(ADiagram.InMarkdown(ADiagram.Description + "\n", "mermaid.")));
      [XFOnUIThread] public void an_empty_block_is_code_with_no_error() => HeightWith(ADiagram.InMarkdown("")).Must().Be(HeightWith(AsCode("")));
   }

   [XFOnUIThread] public void a_semicolon_after_the_first_line_of_a_flowchart_changes_nothing() => HeightWithTheDiagramOf("graph TD;\n    a-->b;").Must().Be(HeightWithTheDiagramOf("graph TD\n    a-->b"));

   public class that_takes_long_to_draw : In_a_view
   {
      ///<summary>Of 8 boxes with an arrow from each to every other, which takes about a second.</summary>
      static readonly string Description = $"flowchart TD\n{string.Join('\n', from start in Enumerable.Range(1, 8) from end in Enumerable.Range(1, 8) where start != end select $"    box{start} --> box{end}")}";

      [XFOnUIThread] public void it_is_shown_as_code_until_it_is_drawn_so_that_the_application_does_not_hang()
      {
         var view = Show(ADiagram.InMarkdown(Description));
         IsDrawn(view, Description).Must().BeFalse();
         view.Window.RenderFramesUntil(() => IsDrawn(view, Description));
      }
   }

   public class that_takes_too_long_to_draw : In_a_view
   {
      ///<summary>Of 30 boxes with an arrow from each to every other, which would take a minute.</summary>
      static readonly string Description = $"flowchart TD\n{string.Join('\n', from start in Enumerable.Range(1, 30) from end in Enumerable.Range(1, 30) where start != end select $"    box{start} --> box{end}")}";

      [XFOnUIThread] public void it_is_given_up_so_that_the_diagram_after_it_is_drawn()
      {
         var view = Show("");
         view.View.Markdown = $"{ADiagram.InMarkdown(Description)}\n\n{ADiagram.Markdown}";
         view.Window.RenderFramesUntil(() => IsDrawn(view, ADiagram.Description));
         IsDrawn(view, Description).Must().BeFalse();
      }
   }

   public class with_an_error : In_a_view
   {
      readonly ViewInAWindow _view = ShowWithTheErrorIn(ADiagram.DescriptionWithAnError);

      [XFOnUIThread] public void the_code_is_shown_as_any_other() => _view.BoundsOf("Total").Height.Must().BeLessThan(30);
      [XFOnUIThread] public void the_error_is_shown_below_it_in_a_line_or_two() => (HeightIn(_view) - HeightWith(AsCode(ADiagram.DescriptionWithAnError))).Must().Satisfy(it => it is > 20 and < 70);
      [XFOnUIThread] public void the_error_is_in_none_of_the_texts() => new[] { _view.View.PlainText.Value, _view.View.DisplayedText }.Must().SequenceEqual([$"before\n{ADiagram.DescriptionWithAnError}\nafter", $"before\n{ADiagram.DescriptionWithAnError}\nafter"]);
      [XFOnUIThread] public void it_is_seen() => _view.Window.RenderFrame().SaveForInspectionAs("A diagram with an error in a view");
   }

   public class that_nothing_can_be_drawn_of : In_a_view
   {
      [XFOnUIThread] public void as_there_is_nothing_in_it_says_so_below_the_code() => ShowWithTheErrorIn("classDiagram");
      [XFOnUIThread] public void as_a_number_in_it_has_a_full_width_digit_says_so_below_the_code() => ShowWithTheErrorIn("pie\n    \"Dogs\" : ４86\n    \"Cats\" : 85");
      [XFOnUIThread] public void as_it_has_a_control_character_says_so_below_the_code() => ShowWithTheErrorIn("flowchart TD\n    a[\"x\u001b[31m\"] --> b");
      [XFOnUIThread] public void as_it_is_longer_than_Mermaid_takes_says_so_below_the_code() => ShowWithTheErrorIn($"flowchart TD\n    {string.Join(" --> ", Enumerable.Repeat("a", 12_500))}");
   }

   [XFOnUIThread] public void one_of_600_parts_inside_one_another_is_drawn_and_does_not_overflow_the_stack()
   {
      var description = $"flowchart TD\n{string.Concat(Enumerable.Range(1, 600).Select(it => $"subgraph part{it}\n"))}a --> b\n{string.Concat(Enumerable.Repeat("end\n", 600))}".TrimEnd();
      ShowDrawn(ADiagram.InMarkdown(description), description);
   }

   [XFOnUIThread] public void nothing_is_loaded_from_the_network_whatever_the_diagram_says()
   {
      using var server = new TcpListener(IPAddress.Loopback, port: 0);
      server.Start();
      var address = $"http://127.0.0.1:{((IPEndPoint)server.LocalEndpoint).Port}/x.png";
      string[] descriptions =
      [
         $"flowchart TD\n    a[\"<img src='{address}'/>\"] --> b\n    style a fill:url({address})\n    classDef c fill:url({address})\n    class b c",
         $"%%{{init: {{\"themeCSS\": \"@import url({address});\", \"themeVariables\": {{\"fontFamily\": \"url({address})\"}}}}}}%%\nflowchart TD\n    a --> b",
         $"architecture-beta\n    group api(cloud)[API]\n    service x({address})[X] in api",
         $"C4Context\n    Person(a, \"A\", \"d\", $sprite=\"{address}\", $link=\"{address}\")"
      ];

      foreach(var description in descriptions) ShowDrawn(ADiagram.InMarkdown(description), description);

      server.Pending().Must().BeFalse();
   }

   [XFOnUIThread] public void it_is_seen_in_a_list_and_in_a_quote() => ShowDrawn($"- An item\n\n  {ADiagram.Markdown.ReplaceLineEndings("\n  ")}\n- Another\n\n> A quote\n>\n> {ADiagram.Markdown.ReplaceLineEndings("\n> ")}").Window.RenderFrame().SaveForInspectionAs("Diagrams in a list and in a quote");
}
