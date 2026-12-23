namespace Mavalonia.Markdown.Rendering;

///<summary>The paths on Windows in a text, by the characters that they are at.</summary>
class PathsOnWindows
{
   readonly PathOnWindows?[] _byIndex;

   internal PathsOnWindows(string text)
   {
      _byIndex = new PathOnWindows?[text.Length];
      foreach(var path in PathOnWindows.In(text)) _byIndex.AsSpan(path.Start..path.End).Fill(path);
   }

   ///<summary>The path that the character at <paramref name="index"/> is in. Null when it's in none.</summary>
   internal PathOnWindows? At(int index) => _byIndex[index];
}
