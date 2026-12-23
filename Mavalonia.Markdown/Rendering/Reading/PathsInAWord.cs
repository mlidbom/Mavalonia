using Markdig.Helpers;

namespace Mavalonia.Markdown.Rendering.Reading;

///<summary>The paths in one word of a text that Markdig parses. They are found once for the word, however many backslashes it has.</summary>
class PathsInAWord
{
   readonly int _start;
   readonly int _end;
   readonly IReadOnlyList<PathOnWindows> _paths;

   PathsInAWord(int start, int end, string text)
   {
      _start = start;
      _end = end;
      _paths = [..PathOnWindows.In(text[start..end]).Select(it => new PathOnWindows(start + it.Start, start + it.End))];
   }

   ///<summary>Those of the word that <paramref name="index"/> of the text of <paramref name="slice"/> is in.</summary>
   internal static PathsInAWord At(int index, StringSlice slice)
   {
      var start = index;
      while(start > 0 && !char.IsWhiteSpace(slice.Text[start - 1])) start--;

      var end = index;
      while(end <= slice.End && !char.IsWhiteSpace(slice.Text[end])) end++;

      return new PathsInAWord(start, end, slice.Text);
   }

   internal bool AreInTheWordAt(int index) => _start <= index && index < _end;

   internal PathOnWindows? At(int index)
   {
      foreach(var path in _paths)
         if(path.Contains(index)) return path;

      return null;
   }
}
