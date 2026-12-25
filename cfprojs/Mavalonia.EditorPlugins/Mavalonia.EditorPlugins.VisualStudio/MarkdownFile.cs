namespace Mavalonia.EditorPlugins.VisualStudio;

static class MarkdownFile
{
   static readonly string[] Endings = [".md", ".markdown", ".md.txt"];

   ///<summary>Whether the file at <paramref name="path"/> is one for the Mavalonia editor. Visual Studio itself looks only at what follows the last period, so it also asks for every .txt file.</summary>
   internal static bool IsAt(string path) => Endings.Any(it => path.EndsWith(it, StringComparison.OrdinalIgnoreCase));
}
