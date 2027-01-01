namespace Mavalonia.Markdown.Editing.Comparison.Cases;

///<summary>An edit to make in a document, with each version of the editor.</summary>
///<param name="Set">What the document is one of.</param>
///<param name="Document">The markdown before the edit.</param>
///<param name="Selection">What is selected before the edit.</param>
///<param name="Edit">What is done then.</param>
///<param name="ExpectedText">The text that the document is to show afterwards.</param>
sealed record EditCase(DocumentSet Set, string Document, TextSelection Selection, Edit Edit, string ExpectedText)
{
   public override string ToString() => $"{Edit.Name}: {VisibleMarkdown.Of(Document, Selection)}";
}
