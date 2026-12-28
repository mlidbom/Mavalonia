using Compze.Must;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Controls.Specifications.The_find_bar;

namespace Mavalonia.Markdown.Controls.Specifications.Diagrams.That_hide_their_code_in_an_editor;

public class Finding_in_their_code
{
   const string Diagram = "```mermaid\ngraph TD\nshop --> shopper\n```";

   ///<summary>An editor with the diagram between two texts, once it's drawn.</summary>
   static EditorWithAFindBar EditorWithTheDiagram()
   {
      var editor = new EditorWithAFindBar($"‸a shop\n\n{Diagram}\n\nthe shop");
      var highOnce = 0.0;
      editor.Window.RenderFramesUntil(() => highOnce.Equals(highOnce = editor.Editor.CaretRectangle.Top) && editor.Highlighted("graph").Count == 0);
      return editor;
   }

   [XFOnUIThread] public void finds_each_diagram_once() => EditorWithTheDiagram().Find("shop").Says.Must().Be("1 of 3");
   [XFOnUIThread] public void selects_all_of_the_diagram() => EditorWithTheDiagram().Find("shop").ClickTheButton("Next match").Markdown.Must().Be("a shop\n\n```mermaid\n⟦graph TD\nshop --> shopper⟧\n```\n\nthe shop");
   [XFOnUIThread] public void goes_on_from_the_diagram() => EditorWithTheDiagram().Find("shop").ClickTheButton("Next match").ClickTheButton("Next match").Markdown.Must().Be($"a shop\n\n{Diagram}\n\nthe ⟦shop⟧");
}
