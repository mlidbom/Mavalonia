namespace Mavalonia.Markdown.Rendering.Reading;

///<summary>The paths on Windows in one word of a text that Markdig parses. They are found once for the word, however many backslashes it has.</summary>
class PathsInAWord
{
   readonly SourceRange _word;
   readonly PathsOnWindows _paths;

   ///<summary>Those of the word that <paramref name="index"/> of <paramref name="text"/> is in.</summary>
   internal PathsInAWord(string text, int index)
   {
      _word = text.WordAt(index);
      _paths = new PathsOnWindows(_word.In(text));
   }

   internal bool AreInTheWordAt(int index) => _word.Contains(index);

   ///<summary>The path that the character at <paramref name="index"/> of the text is in, by its indexes in the text. Null when it's in none.</summary>
   internal PathOnWindows? At(int index) => _paths.At(index - _word.Start)?.MovedBy(_word.Start);
}
