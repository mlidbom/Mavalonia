namespace Mavalonia.Markdown.Rendering.Reading;

///<summary>The paths in one word of a text that Markdig parses. They are found once for the word, however many backslashes it has.</summary>
class PathsInAWord
{
   readonly SourceRange _word;
   readonly IReadOnlyList<PathOnWindows> _paths;

   ///<summary>Those of the word that <paramref name="index"/> of <paramref name="text"/> is in.</summary>
   internal PathsInAWord(string text, int index)
   {
      _word = text.WordAt(index);
      _paths = [..PathOnWindows.In(_word.In(text)).Select(it => new PathOnWindows(_word.Start + it.Start, _word.Start + it.End))];
   }

   internal bool AreInTheWordAt(int index) => _word.Start <= index && index < _word.End;

   internal PathOnWindows? At(int index)
   {
      foreach(var path in _paths)
         if(path.Contains(index)) return path;

      return null;
   }
}
