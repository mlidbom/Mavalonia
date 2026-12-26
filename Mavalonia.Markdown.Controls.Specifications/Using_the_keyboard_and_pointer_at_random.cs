using Avalonia;
using Avalonia.Input;
using Avalonia.Media;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Controls.Specifications.Included_code;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Controls.Specifications;

///<summary>Edits in ways that nobody has thought of. The ways are the same each time the specification runs.</summary>
public class Using_the_keyboard_and_pointer_at_random
{
   const string Markdown = "# a‸\n\n> b **c**\n>\n> - d\n>   - e\n\n| A | B |\n|---|---|\n| 1 |  |\n\n```\nx\n\ny\n```\n\n1. f\n2. g\n\n---\n\nh";

   const string MarkdownThatIncludesCode = $"a‸\n{ACodeFile.InclusionOfTheRegion}\nb\n\n- c\n\n  {ACodeFile.InclusionOfTheRegion}\n- {ACodeFile.InclusionOfTheRegion}\n\n> {ACodeFile.InclusionOfTheRegion}\n\n{ACodeFile.InclusionOfTheRegion}";

   static readonly PhysicalKey[] Keys =
   [
      PhysicalKey.Enter, PhysicalKey.Backspace, PhysicalKey.Delete, PhysicalKey.Tab, PhysicalKey.ArrowUp, PhysicalKey.ArrowDown, PhysicalKey.ArrowLeft, PhysicalKey.ArrowRight, PhysicalKey.Home, PhysicalKey.End, PhysicalKey.B, PhysicalKey.E, PhysicalKey.Z
   ];

   static readonly RawInputModifiers[] Modifiers = [RawInputModifiers.None, RawInputModifiers.None, RawInputModifiers.Shift, RawInputModifiers.Control];
   static readonly string[] Typed = ["a", " ", "**", "`", "```", "- ", "> ", "|", "word "];

   [XFOnUIThread] public void never_fails() => NeverFailsIn(() => new EditorInAWindow(Markdown));
   [XFOnUIThread] public void never_fails_where_lines_include_code() => NeverFailsIn(() => new EditorInAWindow(MarkdownThatIncludesCode, codeFiles: ACodeFile.InMemory));

   static void NeverFailsIn(Func<EditorInAWindow> open)
   {
      for(var seed = 0; seed < 8; seed++)
      {
         var random = new Random(seed);
         var editor = open();
         ShowSomethingOverTheText(editor, random);
         for(var time = 0; time < 60; time++) DoSomethingAtRandom(editor, random);
         editor.Editor.Document.Text.Must().NotBeNull();
      }
   }

   static void DoSomethingAtRandom(EditorInAWindow editor, Random random)
   {
      switch(random.Next(7))
      {
         case 0 or 1: editor.Type(AnyOf(Typed)); break;
         case 2 or 3: editor.Press(AnyOf(Keys), AnyOf(Modifiers)); break;
         case 4: editor.Window.Click(new Point(random.Next(800), random.Next(600)), AnyOf(Modifiers)); break;
         case 5: editor.Editor.ShowsSource = !editor.Editor.ShowsSource; break;
         case 6: ShowSomethingOverTheText(editor, random); break;
      }

      T AnyOf<T>(T[] all) => all[random.Next(all.Length)];
   }

   ///<summary>As an application does that finds links and matches in the text now and then: in between, they move with the edits.</summary>
   static void ShowSomethingOverTheText(EditorInAWindow editor, Random random)
   {
      editor.Editor.Links = [..AnyRanges().Select(it => new SourceLink(it, "x") { Underline = (LinkUnderline)random.Next(2) })];
      editor.Editor.Highlights = [..AnyRanges().Select(it => new SourceHighlight(it, Brushes.Yellow))];
      editor.Window.RenderFrame();

      IEnumerable<SourceRange> AnyRanges() => Enumerable.Range(0, 6).Select(_ => random.Next(editor.Editor.Document.TextLength + 1)).Select(start => new SourceRange(start, start + random.Next(12))).ToList();
   }
}
