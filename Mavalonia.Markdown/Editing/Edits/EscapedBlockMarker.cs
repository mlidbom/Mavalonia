using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing.Edits;

///<summary>A <see cref="BlockMarker"/> that is shown as text, since it's written with a backslash, such as the dash of <c>\- the</c>.</summary>
///<remarks>
/// A person sees no backslash, so what they type after the marker does the same as after one without it: a space makes a list item or a heading of the line,<br/>
/// and <c>*b*</c> is italic, also when the first <c>*</c> was escaped as it was typed. See <see cref="InsertionTarget.Insert"/>.
/// </remarks>
class EscapedBlockMarker
{
   readonly InsertionTarget _target;

   EscapedBlockMarker(InsertionTarget target) => _target = target;

   ///<summary>The marker that is all there is before <paramref name="target"/> on its line. Null when there is no such marker.</summary>
   internal static EscapedBlockMarker? Before(InsertionTarget target) => new EscapedBlockMarker(target) is { IsThere: true } marker ? marker : null;

   bool IsThere => BlockMarker.IsAllOf(Text) && IsEscaped && !IsFormatted;
   bool IsEscaped => Written.MarkdownWithoutFormatting != Text;
   bool IsFormatted => Written.Chars.Any(it => it.Formatting != TextFormatting.None);

   string Text => _target.TextBeforeItOnItsLine;
   FormattedText Written => FormattedText.In(_target.Replaced with { Start = Start, End = _target.Replaced.Start });
   RenderedPosition Start => _target.Replaced.Start.StartOfItsLine;

   ///<summary>Writes the marker without its backslash, and <paramref name="text"/> after it. Null when that is a space that makes no block of the line, such as in a heading.</summary>
   internal SourceChange? FollowedBy(string text) => text == " " ? MakeABlock() : WriteAnew(Text + text, upTo: _target.Replaced.End);

   ///<summary>The space that is typed takes the place of one that is there, as no space is shown at the start of a block.</summary>
   SourceChange? MakeABlock()
   {
      var change = WriteAnew(Text + " ", upTo: IsBeforeASpace ? _target.Replaced.End with { Index = _target.Replaced.End.Index + 1 } : _target.Replaced.End);
      return change.PutsTheCaretAtTheStartOfABlock ? change : null;
   }

   bool IsBeforeASpace => _target.Replaced.End is { IsAtTheEndOfItsBlock: false } end && end.Block.Text.Chars[end.Index] is { IsWhiteSpace: true, IsLineBreak: false };

   SourceChange WriteAnew(string markdown, RenderedPosition upTo) => InsertionTarget.InPlaceOf(_target.Replaced with { Start = Start, End = upTo }).Insert(markdown);
}
