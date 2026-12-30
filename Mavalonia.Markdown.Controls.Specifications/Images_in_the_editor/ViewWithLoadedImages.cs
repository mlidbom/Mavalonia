using Mavalonia.Markdown.Controls.Rendered;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Controls.Specifications.Objects_in_the_editor;

namespace Mavalonia.Markdown.Controls.Specifications.Images_in_the_editor;

///<summary>One that has loaded <c>i.png</c> and <c>j.png</c>, and so shows them.</summary>
sealed class ViewWithLoadedImages : ViewWithObjects
{
   internal ViewWithLoadedImages() : base(new RenderedEditorView { LoadImage = EditorWithImages.LoadUnlessMissing })
   {
      var editor = Open("‸![](i.png)![](j.png)");
      new HeadlessWindow(View).RenderFramesUntil(() => Shown(editor) == "▣▣");
   }
}
