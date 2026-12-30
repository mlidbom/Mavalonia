using Avalonia;
using Mavalonia.Markdown.Controls.Specifications.Diagrams.Captions;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams.Editing_one_in_a_window;

///<summary>An <see cref="EditorInAWindow"/> in which a person clicks the link to edit a diagram.</summary>
class EditorWithADiagram
{
   ///<param name="markdown">The document, with what is selected of it.</param>
   ///<param name="code">The code of the diagram, which may have an error, as it's written in the document.</param>
   internal EditorWithADiagram(string markdown, string code) : this(new EditorInAWindow(markdown), code) {}

   ///<param name="editor">The editor.</param>
   ///<param name="code">The code of the diagram in its document.</param>
   internal EditorWithADiagram(EditorInAWindow editor, string code) => (InAWindow, Code) = (editor, code);

   internal EditorInAWindow InAWindow { get; }
   string Code { get; }

   ///<summary>What of the document is shown in place of the code, or the code itself.</summary>
   internal IReadOnlyList<string> Blocks => InAWindow.Blocks;

   ///<summary>Where in the window the link to edit the diagram is, once the diagram is drawn. Until then, it's elsewhere, beside the code.</summary>
   internal Rect Link => LinksToWindows[0];

   ///<summary>Where the link to open the diagram in a window of its own is, as <see cref="Link"/>.</summary>
   internal Rect LinkToOpen => LinksToWindows[1];

   ///<summary>Where the links to edit the diagram and to open it are, as <see cref="Link"/>. Only those that there are.</summary>
   internal IReadOnlyList<Rect> LinksToWindows
   {
      get
      {
         InAWindow.Window.RenderFramesUntilDiagramsAreDrawn();
         var diagram = InAWindow.BoundsOf(Code)[0];
         return ShownLink.ToWindows(InAWindow, new Rect(diagram.Left, diagram.Top - 8, 500, 38));
      }
   }

   ///<summary>Clicks the link, which opens the window.</summary>
   internal DiagramWindowAsSeen OpenWindow()
   {
      InAWindow.Window.Click(Link.Center);
      return Opened ?? throw new InvalidOperationException("The click on the link to edit the diagram opened no window.");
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
