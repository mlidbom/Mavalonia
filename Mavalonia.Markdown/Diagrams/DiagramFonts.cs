namespace Mavalonia.Markdown.Diagrams;

static class DiagramFonts
{
   ///<summary>The fonts of the text in diagrams, as a list in CSS: Mermaid's own, and then those of Windows for what these lack, in the order that they're tried in.</summary>
   ///<remarks>
   /// Without those of Windows, a browser and Skia would each choose others for Japanese and the like, and break lines elsewhere.<br/>
   /// The ones for emoji and symbols are first of them, since those for Japanese and Korean have some symbols too, which look otherwise.
   ///</remarks>
   internal const string Families = "Arimo, Arial, 'Liberation Sans', Helvetica, 'Segoe UI Emoji', 'Segoe UI Symbol', 'Yu Gothic UI', 'Malgun Gothic', 'Leelawadee UI', sans-serif";
}
