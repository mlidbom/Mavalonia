using Avalonia;
using Mavalonia.Markdown.Controls.Specifications.Diagrams.Captions;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams.Editing_one_in_a_window;

///<summary>An <see cref="EditorInAWindow"/> in which a person clicks the link to edit a diagram.</summary>
class EditorWithADiagram
{
   ///<param name="markdown">The document, with what is selected of it.</param>
   ///<param name="code">The code of the diagram, which may have an error, as it's written in the document.</param>
   internal EditorWithADiagram(string markdown, string code)
   {
      InAWindow = new EditorInAWindow(markdown);
      Code = code;
   }

   internal EditorInAWindow InAWindow { get; }
   string Code { get; }

   ///<summary>What of the document is shown in place of the code, or the code itself.</summary>
   internal IReadOnlyList<string> Blocks => InAWindow.Blocks;

   ///<summary>Where in the window the link to edit the diagram is, once the diagram is drawn. Until then, it's elsewhere, beside the code.</summary>
   internal Rect Link
   {
      get
      {
         Rect? link = null;
         InAWindow.Window.RenderFramesUntil(() => !HasADiagramToDraw && (link = FindTheLink()) is not null);
         return link!.Value;
      }
   }

   bool HasADiagramToDraw => Blocks.Any(it => it.Contains("code mermaid", StringComparison.Ordinal) && !it.Contains(ADiagram.DescriptionWithAnError, StringComparison.Ordinal));

   Rect? FindTheLink()
   {
      var diagram = InAWindow.BoundsOf(Code)[0];
      return ShownLink.ToEdit(InAWindow, new Rect(diagram.Left, diagram.Top - 8, 500, 38));
   }

   ///<summary>Clicks the link, which opens the window.</summary>
   internal DiagramWindowAsSeen OpenWindow()
   {
      InAWindow.Window.Click(Link.Center);
      return Opened!;
   }

   ///<summary>Opens the window, and waits for the picture of the diagram in that, or for why there is none.</summary>
   internal DiagramWindowAsSeen ClickEdit()
   {
      var window = OpenWindow();
      window.Window.RenderFramesUntil(() => window.SizeOfTheDiagram is not null || window.Error is not null);
      return window;
   }

   ///<summary>The window that the diagram is edited in. Null when none is open.</summary>
   internal DiagramWindowAsSeen? Opened => InAWindow.Window.OwnedWindows is [var window] ? new DiagramWindowAsSeen(window) : null;

   internal bool IsOpen => Opened is not null;
}
