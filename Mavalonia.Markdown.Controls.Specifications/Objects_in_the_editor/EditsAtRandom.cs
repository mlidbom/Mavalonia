using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Specifications.Objects_in_the_editor;

///<summary>Edits documents with objects in ways that nobody has thought of. The ways are the same for the same seed.</summary>
class EditsAtRandom
{
   static readonly TextFormats[] Formats = [TextFormats.Bold, TextFormats.Italic, TextFormats.Code, TextFormats.Strikethrough];
   static readonly CaretMovement[] Movements = [CaretMovement.ToTheCharacterBefore, CaretMovement.ToTheCharacterAfter, CaretMovement.ToTheWordBefore, CaretMovement.ToTheWordAfter, CaretMovement.ToTheBlockBefore, CaretMovement.ToTheBlockAfter, CaretMovement.ToTheStart, CaretMovement.ToTheEnd];

   readonly ViewWithObjects _view;
   readonly string[] _documents;
   readonly string[] _typed;
   readonly string[] _pasted;

   ///<param name="view">What edits them.</param>
   ///<param name="documents">The documents to start from.</param>
   ///<param name="typed">What may be typed.</param>
   ///<param name="pasted">What may be pasted.</param>
   internal EditsAtRandom(ViewWithObjects view, string[] documents, string[] typed, string[] pasted)
   {
      _view = view;
      _documents = documents;
      _typed = typed;
      _pasted = pasted;
   }

   ///<summary>What goes wrong first with each of so many seeds.</summary>
   internal IReadOnlyList<string> WhatGoesWrong(int countOfSeeds) => [..Enumerable.Range(0, countOfSeeds).SelectMany(WhatGoesWrongWith)];

   IReadOnlyList<string> WhatGoesWrongWith(int seed)
   {
      var random = new Random(seed);
      var editor = _view.Open(_documents[random.Next(_documents.Length)]);
      for(var edit = 0; edit < 40 && editor.Document.TextLength < 400; edit++)
      {
         var before = ViewWithObjects.Described(editor);
         var (what, failure) = EditAtRandom(editor, random);
         if((failure ?? WhatIsWrongIn(editor)) is {} wrong) return [$"{wrong}, seed {seed}, by {what}: {before} => {ViewWithObjects.Described(editor)}"];
      }

      return [];
   }

   static string? WhatIsWrongIn(RenderedEditor editor)
   {
      var blocks = editor.Rendered.Blocks;
      if(editor.Rendered.Source != editor.Document.Text) return "What is rendered isn't the document";
      if(editor.Document.Text.Contains(ObjectAsSaid.StandIn, StringComparison.Ordinal)) return "The char that stands for an object is written";
      if(!blocks.Zip(blocks.Skip(1)).All(it => it.First.Text.Source.End <= it.Second.Text.Source.Start)) return "The blocks aren't in order";
      if(editor.Selection.End > editor.Document.TextLength) return "The selection is outside the document";
      return blocks.SelectMany(it => it.Text.Chars).Any(it => it.Value == ObjectAsSaid.StandIn && IsInside(it.Source)) ? "The caret is in the markup of an object that is shown" : null;

      bool IsInside(SourceRange markup) => new[] { editor.Selection.Start, editor.Selection.End }.Any(it => markup.Start < it && it < markup.End);
   }

   (string What, string? Failure) EditAtRandom(RenderedEditor editor, Random random)
   {
      var (what, edit) = random.Next(20) switch
      {
         0 or 1 or 2 or 3 => Typing(AnyOf(_typed)),
         4 => ("starting a block", editor.StartNewBlock),
         5 => ("breaking the line", editor.BreakLine),
         6 or 7 => ("deleting backwards", editor.DeleteCharacterBefore),
         8 => ("deleting forwards", editor.DeleteCharacterAfter),
         9 => ("deleting the word before", editor.DeleteWordBefore),
         10 => ("deleting the word after", editor.DeleteWordAfter),
         11 => Pasting(AnyOf(_pasted)),
         12 => Toggling(AnyOf(Formats)),
         13 or 14 => Selecting(new TextSelection(random.Next(editor.Document.TextLength + 1), random.Next(editor.Document.TextLength + 1))),
         15 or 16 => Moving(Array.IndexOf(Movements, AnyOf(Movements)), extend: random.Next(2) == 0),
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
