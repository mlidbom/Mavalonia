namespace Mavalonia.Markdown.Differences;

///<param name="Kind">Whether both texts have the line, or only one of them.</param>
///<param name="Parts">Together the text of the line.</param>
public sealed record DifferenceLine(DifferenceKind Kind, IReadOnlyList<DifferenceLine.Part> Parts)
{
   public DifferenceLine(DifferenceKind kind, string text) : this(kind, [new Part(text, IsChangedWord: false)]) {}

   public string Text => string.Concat(Parts.Select(it => it.Text));

   ///<summary>Whether only one of the texts has the line.</summary>
   public bool IsChanged => Kind != DifferenceKind.Unchanged;

   ///<param name="Text">Words, or what is between them.</param>
   ///<param name="IsChangedWord">Whether the text differs from the similar line that this one replaces or that replaces it.</param>
   public sealed record Part(string Text, bool IsChangedWord);
}
