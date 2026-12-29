using Avalonia.Controls;
using Avalonia.Controls.Primitives;

namespace Mavalonia.Markdown.Controls.Help;

///<summary>Shows the help of a <see cref="MarkdownEditor"/> over the middle of it, until the person closes it or clicks elsewhere. The editor then has the keyboard focus again.</summary>
///<remarks>It isn't a window, so an application needn't say how to show it, as it may have to for <see cref="MarkdownEditor.ShowDiagramWindow"/>.</remarks>
sealed class HelpFlyout : PopupFlyoutBase
{
   readonly MarkdownEditor _editor;

   internal HelpFlyout(MarkdownEditor editor)
   {
      _editor = editor;
      Placement = PlacementMode.Center;
      Closed += (_, _) => editor.FocusTheView();
   }

   protected override Control CreatePresenter() => new HelpView(new HelpContents(_editor).Sections, close: Hide);
}
