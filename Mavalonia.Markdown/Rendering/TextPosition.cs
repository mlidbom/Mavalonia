namespace Mavalonia.Markdown.Rendering;

///<summary>A place in a text, as a person is told it.</summary>
///<param name="Line">The first line is 1.</param>
///<param name="Column">The first character of the line is 1.</param>
readonly record struct TextPosition(int Line, int Column)
{
   ///<summary>That of the character at <paramref name="offset"/> of <paramref name="text"/>, or of its end.</summary>
   internal static TextPosition At(string text, int offset) => new(text.StartsOfLinesFrom(0).TakeWhile(it => it <= offset).Count(), text.ColumnAt(offset) + 1);

   ///<summary>Such as <c>Line 2, column 11</c>.</summary>
   public override string ToString() => $"Line {Line}, column {Column}";
}
