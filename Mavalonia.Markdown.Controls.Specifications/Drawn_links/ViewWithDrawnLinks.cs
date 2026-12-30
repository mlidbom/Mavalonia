using Mavalonia.Markdown.Controls.Rendered;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Controls.Specifications.Objects_in_the_editor;

namespace Mavalonia.Markdown.Controls.Specifications.Drawn_links;

///<summary>One whose application is a <see cref="DrawingApplication"/>.</summary>
sealed class ViewWithDrawnLinks : ViewWithObjects
{
   internal ViewWithDrawnLinks() : base(new RenderedEditorView { DrawLink = new DrawingApplication().Draw }) => _ = new HeadlessWindow(View);
}
