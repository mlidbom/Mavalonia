using System.Windows.Media;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Microsoft.VisualStudio.Text.Classification;
using Microsoft.VisualStudio.Text.Editor;

namespace Mavalonia.EditorPlugins.VisualStudio.Appearance;

///<summary>What Visual Studio's text editors look like, by the theme, colours and font size that the user has chosen.</summary>
sealed class TextEditorAppearance
{
   const string TextEditors = "text";
   const string BackgroundOfTextEditors = "TextView Background";

   readonly IClassificationFormatMap _text;
   readonly IEditorFormatMap _surroundings;

   internal TextEditorAppearance(IClassificationFormatMapService texts, IEditorFormatMapService surroundings)
   {
      _text = texts.GetClassificationFormatMap(TextEditors);
      _surroundings = surroundings.GetEditorFormatMap(TextEditors);
      _text.ClassificationFormatMappingChanged += (_, _) => Changed?.Invoke();
      _surroundings.FormatMappingChanged += (_, change) =>
      {
         if(change.ChangedItems.Contains(BackgroundOfTextEditors)) Changed?.Invoke();
      };
   }

   ///<summary>Raised each time it may have changed.</summary>
   internal event Action? Changed;

   internal Color Background => (Color)_surroundings.GetProperties(BackgroundOfTextEditors)[EditorFormatDefinition.BackgroundColorId];

   internal MessageFromIde.Appearance Current => new(IsDark(Background), InHexadecimal(Background), InHexadecimal(((SolidColorBrush)_text.DefaultTextProperties.ForegroundBrush).Color), _text.DefaultTextProperties.FontRenderingEmSize);

   static string InHexadecimal(Color color) => $"#{color.R:X2}{color.G:X2}{color.B:X2}";

   static bool IsDark(Color color) => 0.299 * color.R + 0.587 * color.G + 0.114 * color.B < 128;
}
