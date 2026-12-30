using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;
using Mavalonia.Markdown.Specifications;
using Mavalonia.Markdown.Specifications.Rendering;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams.That_hide_their_code_in_an_editor;

///<summary>Edits documents with diagrams, or with diffs that are shown side by side, in ways that nobody has thought of. The ways are the same each time the specification runs.</summary>
public abstract class Editing_at_random_beside_them
{
   const string First = "graph TD\na1";
   const string Second = "graph TD\na2";
   const string PastedDescription = "graph TD\na3";
   static readonly string[] Descriptions = [First, Second, PastedDescription];

   static readonly string[] Documents =
   [
      "a‸\n\n```mermaid\ngraph TD\na1\n```\n\nb",
      "```mermaid\ngraph TD\na1\n```‸",
      "a\n```mermaid\ngraph TD\na1\n```\nb‸\n```mermaid\ngraph TD\na2\n```",
      "‸```mermaid\ngraph TD\na1\n```\n```mermaid\ngraph TD\na2\n```\n\n\n\na",
      "- ```mermaid\n  graph TD\n  a1\n  ```\n- a‸\n\n  ```mermaid\n  graph TD\n  a2\n  ```\n  - b",
      "1. a\n2. ```mermaid\n   graph TD\n   a1\n   ```\n3. b‸",
      "> ```mermaid\n> graph TD\n> a1\n> ```\n> a‸\n\n# b\n```mermaid\ngraph TD\na2\n```\n| c |\n|---|\n| d |",
      "- [ ] a‸\n\n  ```mermaid\n  graph TD\n  a1\n  ```\n\n***\n\n```mermaid\ngraph TD\na2\n```\n"
   ];

   static readonly string[] Typed = ["a", " ", "b", "*", "**", "#", "-", ">", "|", "\\", "1.", "[", "]", "."];
   static readonly string[] Pasted = ["x", "- a\n- b", $"```mermaid\n{PastedDescription}\n```", $"a\n\n```mermaid\n{PastedDescription}\n```\n\nb", "| A |\n|---|\n| b |", "\n", "> q"];
   static readonly TextFormats[] Formats = [TextFormats.Bold, TextFormats.Italic, TextFormats.Code, TextFormats.Strikethrough];
   static readonly CaretMovement[] Movements = [CaretMovement.ToTheCharacterBefore, CaretMovement.ToTheCharacterAfter, CaretMovement.ToTheWordBefore, CaretMovement.ToTheWordAfter, CaretMovement.ToTheBlockBefore, CaretMovement.ToTheBlockAfter, CaretMovement.ToTheStart, CaretMovement.ToTheEnd];

   readonly ViewWithDiagrams _view = new();

   ///<summary>Gives the markdown to edit, or a part of it, for one that has diagrams.</summary>
   readonly Func<string, string> _translate;

   Editing_at_random_beside_them(Func<string, string> translate) => _translate = translate;

   public class that_are_diagrams : Editing_at_random_beside_them
   {
      public that_are_diagrams() : base(it => it)
      {
         foreach(var description in Descriptions) _view.Open($"‸```mermaid\n{description}\n```"); // So that each is drawn from the start.
      }

      [XFOnUIThread] public void never_fails_and_never_changes_the_code_of_one() => WhatGoesWrong().Must().BeEmpty();
   }

   public class that_are_diffs() : Editing_at_random_beside_them(WithDiffs)
   {
      ///<summary>The markdown with a diff in place of each diagram.</summary>
      static string WithDiffs(string markdown) => markdown.Replace("mermaid", "diff", StringComparison.Ordinal).Replace("graph TD", "-a", StringComparison.Ordinal).Replace("a1", "+a1", StringComparison.Ordinal).Replace("a2", "+a2", StringComparison.Ordinal).Replace("a3", "+a3", StringComparison.Ordinal);

      [XFOnUIThread] public void never_fails_and_never_changes_the_code_of_one() => WhatGoesWrong().Must().BeEmpty();
   }

   string Language => _translate("mermaid");

   IEnumerable<string> WhatGoesWrong() => Enumerable.Range(0, 500).SelectMany(WhatGoesWrong);

   IReadOnlyList<string> WhatGoesWrong(int seed)
   {
      var random = new Random(seed);
      var editor = _view.Open(_translate(Documents[seed % Documents.Length]));
      for(var edit = 0; edit < 40 && editor.Document.TextLength < 500; edit++)
      {
         var before = Described(editor);
         var (what, failure) = EditAtRandom(editor, random);
         if((failure ?? WhatIsWrongIn(editor)) is {} wrong) return [$"{wrong}, seed {seed}, by {what}:\n{before}\n=>\n{Described(editor)}\n"];
      }

      return [];
   }

   static string Described(RenderedEditor editor) => new MarkdownWithSelection(editor.Document.Text, editor.Selection).ToString();

   string? WhatIsWrongIn(RenderedEditor editor)
   {
      var blocks = editor.Rendered.Blocks;
      if(editor.Rendered.Source != editor.Document.Text) return "What is rendered isn't the document";
      if(!blocks.Zip(blocks.Skip(1)).All(it => it.First.Text.Source.End <= it.Second.Text.Source.Start)) return "The blocks aren't in order";
      if(editor.Selection.End > editor.Document.TextLength) return "The selection is outside the document";
      if(blocks.OfType<CodeBlock>().Any(it => it.Language == Language && !Descriptions.Select(_translate).Contains(it.Text.Value))) return "The code of one has changed";
      if(editor.Rendered.Described.Any(it => it.Contains($"code {Language}", StringComparison.Ordinal))) return "The code of one is shown";
      return blocks.OfType<CodeBlock>().Any(it => it.Language == Language && IsInside(it.Text.Source)) ? "The caret is in the code of one" : null;

      bool IsInside(SourceRange code) => new[] { editor.Selection.Start, editor.Selection.End }.Any(it => code.Start < it && it < code.End);
   }

   (string What, string? Failure) EditAtRandom(RenderedEditor editor, Random random)
   {
      var (what, edit) = random.Next(20) switch
      {
         0 or 1 or 2 or 3 => Typing(AnyOf(Typed)),
         4 => ("starting a block", editor.StartNewBlock),
         5 => ("breaking the line", editor.BreakLine),
         6 or 7 => ("deleting backwards", editor.DeleteCharacterBefore),
         8 => ("deleting forwards", editor.DeleteCharacterAfter),
         9 => ("deleting the word before", editor.DeleteWordBefore),
         10 => ("deleting the word after", editor.DeleteWordAfter),
         11 => Pasting(_translate(AnyOf(Pasted))),
         12 => Toggling(AnyOf(Formats)),
         13 => Selecting(new TextSelection(random.Next(editor.Document.TextLength + 1), random.Next(editor.Document.TextLength + 1))),
         14 or 15 or 16 => Moving(Array.IndexOf(Movements, AnyOf(Movements)), extend: random.Next(3) == 0),
         17 => ("toggling a list", () => editor.ToggleList(ListKind.Bulleted)),
         18 => ("undoing", editor.Undo),
         _ => ("copying", (Action)(() => _ = editor.SelectedMarkdown + editor.SelectedText + editor.SelectedHtml))
      };

      try
      {
         edit();
         return (what, null);
      }
#pragma warning disable CA1031 // The specification tells of any exception, with the edit that led to it.
      catch(Exception exception)
      {
         return (what, exception.ToString());
      }
#pragma warning restore CA1031

      T AnyOf<T>(T[] all) => all[random.Next(all.Length)];
      (string, Action) Typing(string text) => ($"typing {text}", () => editor.Type(text));
      (string, Action) Pasting(string markdown) => ($"pasting {markdown}", () => editor.Paste(markdown));
      (string, Action) Toggling(TextFormats format) => ($"toggling {format}", () => editor.Toggle(format));
      (string, Action) Selecting(TextSelection selection) => ($"selecting {selection}", () => editor.Select(selection));
      (string, Action) Moving(int movement, bool extend) => ($"movement {movement}, extending: {extend}", () => editor.Move(Movements[movement], extend));
   }
}
