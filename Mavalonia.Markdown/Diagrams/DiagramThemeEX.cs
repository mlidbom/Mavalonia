namespace Mavalonia.Markdown.Diagrams;

static class DiagramThemeEX
{
   ///<summary>The name that Mermaid has for the theme.</summary>
   internal static string GetMermaidName(this DiagramTheme @this) => @this switch
   {
      DiagramTheme.Light => "default",
      DiagramTheme.Dark => "dark",
      _ => throw new ArgumentOutOfRangeException(nameof(@this), @this, null)
   };
}
