using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using Microsoft.VisualStudio.PlatformUI;
using Microsoft.VisualStudio.Shell;

namespace Mavalonia.EditorPlugins.VisualStudio.Tabs;

///<summary>Tells that the editor process has ended soon after it was started, and lets the user start another.</summary>
sealed class ProcessEndedNotice : TextBlock
{
   internal ProcessEndedNotice(Action startAnother)
   {
      TextWrapping = TextWrapping.Wrap;
      TextAlignment = TextAlignment.Center;
      VerticalAlignment = VerticalAlignment.Center;
      Margin = new Thickness(24);
      SetResourceReference(ForegroundProperty, EnvironmentColors.ToolWindowTextBrushKey);

      var startItAgain = new Hyperlink(new Run("Start it again"));
      startItAgain.SetResourceReference(StyleProperty, VsResourceKeys.ThemedDialogHyperlinkStyleKey);
      startItAgain.Click += (_, _) => startAnother();

      Inlines.Add("Mavalonia's editor process ended soon after it was started. Visual Studio has your text: it's in the text editor too, with View Code.");
      Inlines.Add(new LineBreak());
      Inlines.Add(startItAgain);
   }
}
