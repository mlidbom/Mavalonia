using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing.Edits.Deletion;

///<summary>Deletes text. The blocks that it starts and ends in become one.</summary>
class DeletingText
{
   readonly RenderedRange _deleted;

   internal DeletingText(RenderedRange deleted) => _deleted = deleted;

   internal SourceChange Change() => _deleted is { IsInOneBlock: true, Start.Block: CodeBlock block } ? DeleteCodeIn(block) : DeleteFormattedText();

   SourceChange DeleteCodeIn(CodeBlock block) => new CodeReplacement(_deleted.Rendered, block, new SourceRange(_deleted.Start.Offset, _deleted.End.Offset), code: "").Change();

   SourceChange DeleteFormattedText()
   {
      var replacement = new TextReplacement(_deleted, FormattedText.Empty);
      var plain = replacement.Plain();

      var change = replacement.ThatLooksRight(tryFirst: plain) ?? WithTheMarkerBeforeItEscaped(plain) ?? plain;
      return change.WithTheCaretAt(change.After.SkipWhiteSpaceToTheStartOfALine(change.Caret));
   }

   ///<summary>
   /// With <c>5</c> deleted, the dash of <c>-5 the</c> is before a space, which would make a list item of the line. Only a space that is typed is to do that: see <see cref="InsertionTarget.Insert"/>.<br/>
   /// Nor is <c>[x]</c> to become the box of a task when the <c>5</c> of <c>[x5] the</c> is deleted.<br/>
   /// Null when <paramref name="plain"/>, the deletion of nothing but the text, makes neither of what is before it.
   ///</summary>
   SourceChange? WithTheMarkerBeforeItEscaped(SourceChange plain)
   {
      if(!BlockMarker.IsAllOf(_deleted.Start.TextBeforeItOnItsLine) && plain.After.PositionAt(plain.Caret).Block is not TaskParagraph) return null;

      var marker = _deleted with { Start = _deleted.Start.StartOfItsLine, End = _deleted.Start };
      return new TextReplacement(marker with { End = _deleted.End }, FormattedText.In(marker).WithTheStartOfItsLinesEscaped).ThatLooksRight();
   }
}
