namespace Mavalonia.Markdown.Rendering;

///<summary>The paths on Windows in a text, by the characters that they are at, and which of the backslashes in the text are shown.</summary>
class PathsOnWindows
{
   readonly string _text;
   readonly PathOnWindows?[] _byIndex;

   internal PathsOnWindows(string text)
   {
      _text = text;
      _byIndex = new PathOnWindows?[text.Length];
      foreach(var path in PathOnWindows.In(text)) _byIndex.AsSpan(path.Start..path.End).Fill(path);
   }

   ///<summary>The path that the character at <paramref name="index"/> is in. Null when it's in none.</summary>
   internal PathOnWindows? At(int index) => index < _text.Length ? _byIndex[index] : null;

   ///<summary>Whether a backslash of a path is at <paramref name="index"/> that is shown as it's written: one that stands alone, or one of the two before a server. Any others in a row are read as CommonMark says: two show one.</summary>
   internal bool IsShownSeparatorAt(int index) => At(index) is {} path && _text[index] == PathOnWindows.Separator && (IsABackslashAloneAt(index) || IsOneOfTheTwoBeforeAServer(index, path));

   internal bool IsABackslashAloneAt(int index) => IsABackslashAt(index) && !IsABackslashAt(index - 1) && !IsABackslashAt(index + 1);

   bool IsOneOfTheTwoBeforeAServer(int index, PathOnWindows path) => index < path.Start + 2 && IsABackslashAt(path.Start) && !IsABackslashAt(path.Start + 2);

   bool IsABackslashAt(int index) => index >= 0 && index < _text.Length && _text[index] == PathOnWindows.Separator;
}
