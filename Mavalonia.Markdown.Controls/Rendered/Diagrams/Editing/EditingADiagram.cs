using Avalonia;
using Avalonia.Controls;
using Avalonia.Styling;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing;

///<summary>Has a person edit a diagram of a document in a <see cref="DiagramWindow"/>, and puts what they accept in the document, as one step to undo.</summary>
sealed class EditingADiagram
{
   readonly RenderedEditorView _view;
   readonly EditedDiagram _diagram;

   ///<param name="view">The view that shows the diagram.</param>
   ///<param name="block">The diagram, as it's rendered there now.</param>
   internal EditingADiagram(RenderedEditorView view, CodeBlock block)
   {
      _view = view;
      _diagram = new EditedDiagram(view.Editor!.Document, block);
   }

   ///<summary>Shows the window with <paramref name="show"/>, which ends once the window is closed.</summary>
   internal async Task Start(Func<Window, Task> show)
   {
      var window = new DiagramWindow
      {
         OriginalSource = _diagram.Code,
         GetAppearance = () => _view.Appearance,
         Replace = (source, evenIfChangedMeanwhile) => _diagram.ReplaceIn(_view.Editor, source, evenIfChangedMeanwhile),
         RequestedThemeVariant = _view.ActualThemeVariant,
         Icon = (TopLevel.GetTopLevel(_view) as Window)?.Icon
      };
      using(window.Bind(ThemeVariantScope.RequestedThemeVariantProperty, _view.GetObservable(ThemeVariantScope.ActualThemeVariantProperty))) await show(window);
      _view.Focus();
   }
}
