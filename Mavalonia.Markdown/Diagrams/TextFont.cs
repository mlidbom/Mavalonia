namespace Mavalonia.Markdown.Diagrams;

///<summary>The font of some text in a diagram.</summary>
///<param name="Families">A list as in CSS, such as <c>Arimo, Arial, sans-serif</c>.</param>
///<param name="Size">In pixels.</param>
///<param name="Weight">As in CSS: 400 is normal, and 700 is bold.</param>
///<param name="IsItalic">Whether it's italic.</param>
readonly record struct TextFont(string Families, double Size, double Weight, bool IsItalic)
{
   internal const double NormalWeight = 400;
   internal const double BoldWeight = 700;
}
