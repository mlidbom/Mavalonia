using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.VisualTree;
using AvaloniaEdit;
using Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing.VisualEditing;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams.Editing_one_in_a_window;

///<summary>The window that a person edits a diagram in, as they see and use it.</summary>
class DiagramWindowAsSeen
{
   internal DiagramWindowAsSeen(HeadlessWindow window) => Window = window;

   internal HeadlessWindow Window { get; }

   TextEditor SourceEditor => Window.Seen<TextEditor>().Single();

   internal string Source => SourceEditor.Text;

   ///<summary>The size of the diagram in the window. Null when none is shown.</summary>
   internal Size? SizeOfTheDiagram => Window.Seen<Image>().SingleOrDefault() is { Source: not null } image ? image.Bounds.Size : null;

   ///<summary>The lower half of the diagram, where nothing is over it.</summary>
   internal PixelRect LowerHalfOfTheDiagram
   {
      get
      {
         var image = Window.Seen<Image>().Single();
         return PixelRect.FromRect(new Rect(Window.PointOf(image, new Point(0, image.Bounds.Height / 2)), new Size(image.Bounds.Width, image.Bounds.Height / 2)), scale: 1);
      }
   }

   ///<summary>Why no diagram can be drawn of the source. Null while one can.</summary>
   internal string? Error => Window.Seen<TextBlock>().SingleOrDefault(it => it.Name == "Error")?.Text;

   ///<summary>What is said in place of the diagram editor, in lines. Null while nothing is wrong with that.</summary>
   internal string? DiagramEditorFailureText => Window.Seen<DiagramEditorFailureView>().SingleOrDefault() is {} failure ? string.Join('\n', Window.Seen<TextBlock>().Where(failure.IsVisualAncestorOf).Select(it => it.Text).Where(it => it is not null)) : null;

   ///<summary>What the window says or asks at the bottom. Null when that's nothing.</summary>
   internal string? Says => Window.Seen<TextBlock>().SingleOrDefault(it => it.Name == "WhatIsSaid")?.Text;

   ///<summary>What the buttons say that can be clicked, from left to right.</summary>
   internal IReadOnlyList<string> Buttons => [..ShownButtons.OrderBy(it => Window.PointOf(it, default).X).Select(TextOf)];

   IEnumerable<Button> ShownButtons => Window.Seen<Button>().Where(it => it.Content is string);
   static string TextOf(Button button) => (string)button.Content!;

   internal DiagramWindowAsSeen Click(string button)
   {
      Window.ClickTheCenterOf(ShownButtons.Single(it => TextOf(it) == button));
      return this;
   }

   internal DiagramWindowAsSeen Press(PhysicalKey key, RawInputModifiers modifiers = RawInputModifiers.None, int times = 1)
   {
      Window.Press(key, modifiers, times);
      return this;
   }

   internal DiagramWindowAsSeen Type(string text)
   {
      Window.Type(text);
      return this;
   }

   ///<summary>Types <paramref name="text"/> at the end of the source.</summary>
   internal DiagramWindowAsSeen TypeAtTheEnd(string text) => Press(PhysicalKey.End, RawInputModifiers.Control).Type(text);

   ///<summary>Has <paramref name="source"/> in place of all of the source, as by pasting it.</summary>
   internal DiagramWindowAsSeen Write(string source)
   {
      SourceEditor.Document.Text = source;
      HeadlessWindow.DoWhatIsPending();
      return this;
   }
}
