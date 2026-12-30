namespace Mavalonia.Markdown.Diffs;

///<param name="Text">The name of a file, without what isn't of it where it's written, such as the <c>a/</c> that git writes before it.</param>
///<param name="Start">The index of the first char of <paramref name="Text"/> in the code that the diff was read from.</param>
readonly record struct DiffFileName(string Text, int Start)
{
   internal DiffFileName Skip(int count) => new(Text[count..], Start + count);

   ///<summary>Programs other than git write when the file was changed after a tab. A name with special characters is in quotes.</summary>
   internal DiffFileName RemoveTime()
   {
      var name = Text.Split('\t')[0].Trim().Trim('"');
      return new DiffFileName(name, Start + Text.IndexOf(name, StringComparison.Ordinal));
   }
}
