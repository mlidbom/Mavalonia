using Avalonia;
using Avalonia.Input;
using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Specifications.Rendering;

namespace Mavalonia.Markdown.Controls.Specifications.Tables;

///<summary>Clicks and drags all over two tables, and presses the keys that edit them, in ways that nobody has thought of. The ways are the same each time the specification runs.</summary>
public class Using_the_handles_and_keys_at_random
{
   const string Markdown = "a‸\n\n| b | **c** | `d` |\n|:--|---|--:|\n| 1 |\n| 2 | 3 | [4](x) |\n\n> | e |\n> |---|\n\n- | f | g |\n  |---|---|\n  |  | h |\n\ni";
   const RawInputModifiers ShiftAndAlt = RawInputModifiers.Shift | RawInputModifiers.Alt;

   static readonly (PhysicalKey Key, RawInputModifiers Modifiers)[] Keys =
   [
      (PhysicalKey.ArrowUp, ShiftAndAlt), (PhysicalKey.ArrowDown, ShiftAndAlt), (PhysicalKey.ArrowLeft, ShiftAndAlt), (PhysicalKey.ArrowRight, ShiftAndAlt), (PhysicalKey.Tab, RawInputModifiers.None), (PhysicalKey.Enter, RawInputModifiers.None),
      (PhysicalKey.Backspace, RawInputModifiers.None), (PhysicalKey.ArrowDown, RawInputModifiers.Shift), (PhysicalKey.Z, RawInputModifiers.Control), (PhysicalKey.Y, RawInputModifiers.Control), (PhysicalKey.Escape, RawInputModifiers.None)
   ];

   [XFOnUIThread] public void never_fails_and_shows_what_the_document_says()
   {
      for(var seed = 0; seed < 12; seed++)
      {
         var random = new Random(seed);
         var editor = new EditorInAWindow(Markdown);
         for(var time = 0; time < 60; time++) DoSomethingAtRandom(editor, random);
         editor.Blocks.Must().SequenceEqual(RenderedMarkdown.Of(editor.Editor.Document.Text).Described);
      }
   }

   static void DoSomethingAtRandom(EditorInAWindow editor, Random random)
   {
      switch(random.Next(6))
      {
         case 0: Press(Keys[random.Next(Keys.Length)]); break;
         case 1: editor.Window.Click(AnyPoint()); break;
         case 2: editor.Window.MoveThePointerTo(AnyPoint()); break;
         case 3: Drag(AnyPoint(), AnyPoint()); break;
         case 4: DragAndPressAKey(AnyPoint(), AnyPoint()); break;
         case 5: editor.Type("x"); break;
      }

      Point AnyPoint() => new(random.Next(150), random.Next(420)); // Where the tables are, with their handles.

      void Press((PhysicalKey Key, RawInputModifiers Modifiers) key) => editor.Press(key.Key, key.Modifiers);

      void Drag(Point from, Point to)
      {
         editor.Window.MoveThePointerTo(from);
         editor.Window.Drag(from, to);
      }

      void DragAndPressAKey(Point from, Point to)
      {
         editor.Window.MoveThePointerTo(from);
         editor.Window.DragAndHold(from, to);
         Press(Keys[random.Next(Keys.Length)]);
         editor.Window.ReleaseTheButton(to);
      }
   }
}
