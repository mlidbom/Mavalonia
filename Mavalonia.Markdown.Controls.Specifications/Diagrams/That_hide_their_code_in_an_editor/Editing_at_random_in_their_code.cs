using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Specifications;
using Mavalonia.Markdown.Specifications.Rendering;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams.That_hide_their_code_in_an_editor;

///<summary>Writes the code of diagrams in ways that nobody has thought of, while somebody else changes the document too: the code is a diagram at one time and none at another. The ways are the same each time the specification runs.</summary>
public class Editing_at_random_in_their_code
{
   static readonly string[] Documents =
   [
      "a\n\n```mermaid\ngraph TD\na1‸\n```\n\nb",
      "```mermaid\ngraph TD\na1 }{‸\n```",
      "a\n```mermaid\ngraph TD\na1 }{\n```\nb‸\n```mermaid\ngraph TD\na1\n```",
      "- ```mermaid\n  graph TD\n  a1\n  ```\n- a‸\n\n  ```mermaid\n  graph TD\n  a1 }{\n  ```",
      "> ```mermaid\n> graph TD\n> a1 }{‸\n> ```\n> a"
   ];

   static readonly string[] Texts = ["a", "1", " ", "gr", "}", "a1", "-->"];
   static readonly CaretMovement[] Movements = [CaretMovement.ToTheCharacterBefore, CaretMovement.ToTheCharacterAfter, CaretMovement.ToTheWordBefore, CaretMovement.ToTheBlockBefore, CaretMovement.ToTheBlockAfter];

   readonly ViewWithDiagrams _view = new();

   [XFOnUIThread] public void never_fails_and_never_leaves_the_caret_in_code_that_is_hidden() => Enumerable.Range(0, 300).Select(WhatGoesWrong).OfType<string>().Must().BeEmpty();

   ///<summary>Null when nothing does.</summary>
   string? WhatGoesWrong(int seed)
   {
      var random = new Random(seed);
      var editor = _view.Open(Documents[seed % Documents.Length]);
      for(var edit = 0; edit < 20; edit++)
      {
         var before = Described(editor);
         EditAtRandom(editor, random);
         if(IsAnEndOfTheSelectionInHiddenCode(editor)) return $"seed {seed}:\n{before}\n=>\n{Described(editor)}\n";
      }

      return null;
   }

   static string Described(RenderedEditor editor) => new MarkdownWithSelection(editor.Document.Text, editor.Selection).ToString();

   static bool IsAnEndOfTheSelectionInHiddenCode(RenderedEditor editor)
   {
      var hidden = editor.Rendered.Blocks.Zip(editor.Rendered.Described).Where(it => it.Second.Contains("diagram \"", StringComparison.Ordinal)).Select(it => it.First.Text.Source);
      return hidden.Any(code => IsInside(code, editor.Selection.Start) || IsInside(code, editor.Selection.End));

      static bool IsInside(SourceRange code, int offset) => code.Start < offset && offset < code.End;
   }

   static void EditAtRandom(RenderedEditor editor, Random random)
   {
      var (text, offset) = (AnyOf(Texts), random.Next(editor.Document.TextLength + 1));
      switch(random.Next(14))
      {
         case 0 or 1 or 2: editor.Type(text); break;
         case 3: editor.StartNewBlock(); break;
         case 4 or 5: editor.DeleteCharacterBefore(); break;
         case 6: editor.DeleteCharacterAfter(); break;
         case 7: editor.Paste(text); break;
         case 8 or 9: editor.Undo(); break;
         case 10: editor.Redo(); break;
         case 11: editor.Select(new TextSelection(offset, random.Next(2) == 0 ? offset : random.Next(editor.Document.TextLength + 1))); break;
         case 12: editor.Move(AnyOf(Movements), extendSelection: random.Next(3) == 0); break;
         case 13: editor.Document.Insert(offset, text); break;
      }

      T AnyOf<T>(T[] all) => all[random.Next(all.Length)];
   }
}
