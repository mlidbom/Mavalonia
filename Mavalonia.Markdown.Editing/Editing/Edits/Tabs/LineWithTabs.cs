using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Editing.Edits.Tabs;

///<summary>A <see cref="ChangedLine"/> as it's written with tabs.</summary>
///<param name="ExpandedIndentation">What is before its text after the change, in the text with spaces.</param>
///<param name="Indentation">What is written in place of that.</param>
///<param name="Parts">What is written of the line, with its line break.</param>
sealed record LineWithTabs(SourceRange ExpandedIndentation, Indentation Indentation, IReadOnlyList<MarkdownPart> Parts)
{
   internal int Length => Parts.Sum(it => it.Length);

   ///<summary>How far into the line <paramref name="offset"/> is, one on the line in <paramref name="expanded"/>, the text with spaces after the change. Where that is inside a tab, it's before the tab.</summary>
   internal int Move(int offset, string expanded) =>
      offset < ExpandedIndentation.End
         ? Indentation.OffsetOfColumn(LineColumn.At(expanded, offset).Number)
         : Indentation.Written.Length + offset - ExpandedIndentation.End;
}
