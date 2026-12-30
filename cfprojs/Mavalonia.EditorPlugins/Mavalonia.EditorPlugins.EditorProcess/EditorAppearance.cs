using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Media;
using Avalonia.Styling;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Mavalonia.Markdown.Controls;

namespace Mavalonia.EditorPlugins.EditorProcess;

///<summary>What the editors look like: the same as the text editors of the IDE, once it has said what those look like.</summary>
static class EditorAppearance
{
   const string Background = "IdeBackground";
   const string FontSize = "IdeFontSize";

   ///<summary>What the theme colours text with, in the editors and in the box of the find bar.</summary>
   const string Foreground = "TextControlForeground";

   internal static void Set(MessageFromIde.Appearance ofTheIde)
   {
      var application = Application.Current!;
      application.RequestedThemeVariant = ofTheIde.IsDark ? ThemeVariant.Dark : ThemeVariant.Light;
      application.Resources[Background] = Brush.Parse(ofTheIde.Background);
      application.Resources[Foreground] = Brush.Parse(ofTheIde.Foreground);
      application.Resources[FontSize] = ofTheIde.FontSize;
   }

   ///<summary>Has <paramref name="editor"/>, and what it's in, always look as was last set.</summary>
   internal static void Follow(MarkdownEditor editor, Panel around)
   {
      around.Bind(Panel.BackgroundProperty, BackgroundIn(around));
      editor.Bind(TemplatedControl.ForegroundProperty, editor.GetResourceObservable(Foreground, it => it as IBrush)); // For the source view: the rendered view has it from the theme.
      editor.Bind(TemplatedControl.FontSizeProperty, editor.GetResourceObservable(FontSize, it => it as double? ?? TemplatedControl.FontSizeProperty.GetDefaultValue(editor)));
   }

   ///<summary>Has <paramref name="window"/> always have the background that was last set, as the editors have.</summary>
   internal static void Follow(Window window) => window.Bind(TemplatedControl.BackgroundProperty, BackgroundIn(window));

   static IObservable<object?> BackgroundIn(Control control) => control.GetResourceObservable(Background, it => it as IBrush ?? Brushes.Transparent);
}
