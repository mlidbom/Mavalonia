namespace Mavalonia.Markdown.Differences;

///<summary>A line of a <see cref="TextDifference"/>.</summary>
///<param name="Kind">Whether both texts have the line, or only one of them.</param>
///<param name="Parts">Together the text of the line.</param>
public sealed record DifferenceLine(DifferenceKind Kind, IReadOnlyList<DifferenceLine.Part> Parts)
{
   ///<summary>A line of which no words are marked as changed.</summary>
   public DifferenceLine(DifferenceKind kind, string text) : this(kind, [new Part(text, IsChangedWord: false)]) {}

   ///<summary>The whole line, without the line break after it.</summary>
   public string Text => string.Concat(Parts.Select(it => it.Text));

   ///<summary>Whether only one of the texts has the line.</summary>
   public bool IsChanged => Kind != DifferenceKind.Unchanged;

   ///<summary>A stretch of a line, all of which was changed, or none.</summary>
   ///<param name="Text">Words, or what is between them.</param>
   ///<param name="IsChangedWord">Whether the text differs from the similar line that this one replaces or that replaces it.</param>
   public sealed record Part(string Text, bool IsChangedWord);
}
