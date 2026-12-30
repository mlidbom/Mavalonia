namespace Mavalonia.Markdown.Diffs;

///<summary>A part of the code that a diff was read from, of which a person sees one line: a line of a file, or the name of one.</summary>
interface IDiffText
{
   ///<summary>What a person sees of it.</summary>
   string Text { get; }

   ///<summary>The index in the code of the first char that it's written with.</summary>
   int Start { get; }

   ///<summary>The index in the code after that of the last char that it's written with.</summary>
   int End { get; }

   ///<returns>The part of the <see cref="Text"/> that is written with the code from <paramref name="start"/> up to <paramref name="end"/>, both of which are between <see cref="Start"/> and <see cref="End"/>.</returns>
   (int Start, int Length) FindShown(int start, int end);
}
