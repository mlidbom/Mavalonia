using Avalonia;
using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Specifications.Images_in_the_editor;

///<summary>Edits documents with images in ways that nobody has thought of. The ways are the same each time the specification runs.</summary>
public class Editing_at_random_beside_images
{
   static readonly string[] Documents =
   [
      "‸a ![b c](i.png) d\n\n![e](j.png)", "- ![a](i.png)\n- b ![c](j.png)\n  - ![d](i.png)‸", "> ![a\n> b](i.png)\n> c‸\n\n![d](k.png)", "‸| ![a](i.png) | b |\n|---|---|\n| c | ![d\\|e](j.png) |", "**a ![b](i.png)** `c`![d](j.png)‸*e*", "![a][b] ![b]\n\n[b]: i.png‸", "[![a](i.png)](b) ![c](i.pn‸)"
   ];

   static readonly string[] Typed = ["a", " ", "b", "*", "**", "`", "#", "-", ">", "|", "\\", "_", "!", "![", "](i.png)", "![x](j.png)", "![x](", ")", "[", "]", "(", ".png", "1.", "g"];
   static readonly string[] Pasted = ["x", "![y](i.png)", "x ![y](j.png)\nz", "- a\n- ![b](i.png)", "| A |\n|---|\n| ![b](j.png) |", "\\", "> ![q](i.png)", "\n", "![y](missing.png)"];
   static readonly TextFormats[] Formats = [TextFormats.Bold, TextFormats.Italic, TextFormats.Code, TextFormats.Strikethrough];
   static readonly CaretMovement[] Movements = [CaretMovement.ToTheCharacterBefore, CaretMovement.ToTheCharacterAfter, CaretMovement.ToTheWordBefore, CaretMovement.ToTheWordAfter, CaretMovement.ToTheBlockBefore, CaretMovement.ToTheBlockAfter, CaretMovement.ToTheStart, CaretMovement.ToTheEnd];

   [XFOnUIThread] public void never_fails_and_never_writes_the_char_that_stands_for_an_image()
   {
      var view = new ViewWithLoadedImages();
      Enumerable.Range(0, 500).SelectMany(seed => WhatGoesWrong(view, seed)).Must().BeEmpty();
   }

   static IReadOnlyList<string> WhatGoesWrong(ViewWithLoadedImages view, int seed)
   {
      var random = new Random(seed);
      var editor = view.Open(Documents[random.Next(Documents.Length)]);
      for(var edit = 0; edit < 40 && editor.Document.TextLength < 400; edit++)
      {
         var before = ViewWithLoadedImages.Described(editor);
         var (what, failure) = EditAtRandom(editor, random);
         if((failure ?? WhatIsWrongIn(editor)) is {} wrong) return [$"{wrong}, seed {seed}, by {what}: {before} => {ViewWithLoadedImages.Described(editor)}"];
      }

      return [];
   }

   static string? WhatIsWrongIn(RenderedEditor editor)
   {
      var blocks = editor.Rendered.Blocks;
      if(editor.Rendered.Source != editor.Document.Text) return "What is rendered isn't the document";
      if(editor.Document.Text.Contains(EditorWithImages.StandIn, StringComparison.Ordinal)) return "The char that stands for an image is written";
      if(!blocks.Zip(blocks.Skip(1)).All(it => it.First.Text.Source.End <= it.Second.Text.Source.Start)) return "The blocks aren't in order";
      if(editor.Selection.End > editor.Document.TextLength) return "The selection is outside the document";
      return blocks.SelectMany(it => it.Text.Chars).Any(it => it.Formatting.Image is not null && IsInside(it.Source)) ? "The caret is in the markup of an image that is shown" : null;

      bool IsInside(SourceRange markup) => new[] { editor.Selection.Start, editor.Selection.End }.Any(it => markup.Start < it && it < markup.End);
   }

   static (string What, string? Failure) EditAtRandom(RenderedEditor editor, Random random)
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
         11 => Pasting(AnyOf(Pasted)),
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

   ///<summary>As an application would, it reads the text by itself after each thing that is done, and has to see what the editor shows.</summary>
   [XFOnUIThread] public void with_the_keyboard_and_the_pointer_always_has_an_application_read_what_is_shown()
   {
      PhysicalKey[] keys = [PhysicalKey.Enter, PhysicalKey.Backspace, PhysicalKey.Delete, PhysicalKey.ArrowUp, PhysicalKey.ArrowDown, PhysicalKey.ArrowLeft, PhysicalKey.ArrowRight, PhysicalKey.Home, PhysicalKey.End, PhysicalKey.B, PhysicalKey.Z];
      RawInputModifiers[] modifiers = [RawInputModifiers.None, RawInputModifiers.None, RawInputModifiers.Shift, RawInputModifiers.Control];
      var wrong = new List<string>();

      for(var seed = 0; seed < 6; seed++)
      {
         var random = new Random(seed);
         var editor = new EditorWithImages(Documents[seed]);
         for(var time = 0; time < 50; time++)
         {
            var before = editor.Markdown;
            switch(random.Next(7))
            {
               case 0 or 1: editor.Type(Typed[random.Next(Typed.Length)]); break;
               case 2 or 3 or 4: editor.Press(keys[random.Next(keys.Length)], modifiers[random.Next(modifiers.Length)]); break;
               case 5: editor.After(() => editor.Window.Click(new Point(random.Next(400), random.Next(200)), modifiers[random.Next(modifiers.Length)])); break;
               case 6: editor.After(() => editor.Editor.ShowsSource = !editor.Editor.ShowsSource); break;
            }

            if(editor.Shown != editor.ReadByTheApplication) wrong.Add($"{before} => {editor.Markdown}: {editor.Shown} is read as {editor.ReadByTheApplication}");
         }
      }

      wrong.Must().BeEmpty();
   }
}
