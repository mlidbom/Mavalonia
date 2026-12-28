using AvaloniaEdit.Document;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Editing.Changes;

///<summary>A change to a markdown text, and where the caret is after it.</summary>
class SourceChange
{
   readonly RetainedText _retained;

   SourceChange(SourceRange replaced, string replacement, RetainedText retained, SourceRange written, RenderedMarkdown after, int caret)
   {
      Replaced = replaced;
      Replacement = replacement;
      _retained = retained;
      Written = written;
      After = after;
      Caret = caret;
   }

   internal static SourceChange Replace(RenderedMarkdown rendered, SourceRange replaced, string replacement) => Replace(rendered, replaced, [replacement]);

   ///<summary>Puts <paramref name="replacement"/> in place of <paramref name="replaced"/>. What it retains of that is the same text afterwards, and the rest of it is new.</summary>
   internal static SourceChange Replace(RenderedMarkdown rendered, SourceRange replaced, IReadOnlyList<MarkdownPart> replacement)
   {
      var source = rendered.Source;
      var text = string.Concat(replacement.Select(it => it.GetText(source)));
      var after = RenderedMarkdown.Of(source[..replaced.Start] + text + source[replaced.End..], rendered.Dialect.AfterReplacing(replaced, text.Length));
      var retained = RetainedText.FromParts(source.Length, replaced, replacement);
      var written = WrittenOver(source.AsSpan(replaced.Start, replaced.Length), replaced.Start, text);
      return new SourceChange(replaced, text, retained, written.IncludingWholeLineBreaksIn(after.Source), after, caret: replaced.Start + text.Length);
   }

   internal static SourceChange Insert(RenderedMarkdown rendered, int offset, string text) => Replace(rendered, SourceRange.EmptyAt(offset), text);

   internal static SourceChange Remove(RenderedMarkdown rendered, SourceRange removed) => Replace(rendered, removed, "");

   ///<summary>Changes nothing, and leaves <paramref name="caret"/> where it is.</summary>
   internal static SourceChange Nothing(Caret caret) => OnlyMoveTheCaretTo(caret.Rendered, caret.Position).WithTheCaretAt(caret.Offset);

   ///<summary>Changes nothing but where the caret is.</summary>
   internal static SourceChange OnlyMoveTheCaretTo(RenderedMarkdown rendered, RenderedPosition position) =>
      new(SourceRange.EmptyAt(position.Offset), "", RetainedText.AllOf(rendered.Source.Length), SourceRange.EmptyAt(position.Offset), rendered, position.Offset);

   internal SourceRange Replaced { get; }
   internal string Replacement { get; }

   ///<summary>
   /// Which stretches of what is <see cref="Replaced"/> are the same text in <see cref="Replacement"/>, for <see cref="TextDocument"/> to leave what is attached to them where it is.<br/>
   /// Null when none is.
   ///</summary>
   internal OffsetChangeMap? OffsetChangeMap
   {
      get
      {
         var map = new OffsetChangeMap();
         foreach(var replacement in _retained.GetReplacements()) map.Add(replacement);
         return ReplacesAll() ? null : map;

         bool ReplacesAll() => map is [var all] && all.RemovalLength == Replaced.Length && all.InsertionLength == Replacement.Length;
      }
   }

   ///<summary>
   /// The part of <see cref="Replacement"/> that differs from what was <see cref="Replaced"/>, and all of the text that is inserted, also what of it is the same as before.<br/>
   /// A Windows line break belongs to the range in full even when one of its characters was already there.
   ///</summary>
   internal SourceRange Written { get; }

   ///<summary>What is rendered after the change.</summary>
   internal RenderedMarkdown After { get; }

   ///<summary>The offset of the caret after the change. Unless said otherwise, it is after the text that is inserted.</summary>
   internal int Caret { get; }

   internal bool PutsTheCaretAtTheStartOfABlock => After.PositionAt(Caret).IsAtTheStartOfItsBlock;
   internal bool PutsTheCaretOnALineThatIsShown => After.IsOnALineThatIsShown(Caret);
   internal bool ChangesNothing => Replaced.Length == 0 && Replacement.Length == 0;

   internal SourceChange WithTheCaretAt(int offset) => new(Replaced, Replacement, _retained, Written, After, offset);

   ///<summary>Says that the text in <paramref name="inserted"/>, a range of the markdown afterwards, is what the change inserts, and puts the caret after it.</summary>
   internal SourceChange WithInserted(SourceRange inserted)
   {
      var written = new SourceRange(Math.Min(Written.Start, inserted.Start), Math.Max(Written.End, inserted.End));
      return new SourceChange(Replaced, Replacement, _retained, written.IncludingWholeLineBreaksIn(After.Source), After, inserted.End);
   }

   ///<summary>This change and <paramref name="next"/>, a change to what is rendered <see cref="After"/> it, as one.</summary>
   internal SourceChange FollowedBy(SourceChange next)
   {
      if(next.ChangesNothing) return WithTheCaretAt(next.Caret);

      var start = Math.Min(Replaced.Start, next.Replaced.Start);
      var lengthUnchangedAfterBoth = After.Source.Length - Math.Max(Replaced.Start + Replacement.Length, next.Replaced.End);
      var lengthBeforeBoth = After.Source.Length - Replacement.Length + Replaced.Length;

      return new SourceChange(new SourceRange(start, lengthBeforeBoth - lengthUnchangedAfterBoth), next.After.Source[start..^lengthUnchangedAfterBoth], _retained.FollowedBy(next._retained), next.Written, next.After, next.Caret);
   }

   ///<summary>This change, with <paramref name="removed"/>, a range of the markdown after it, removed as well. What is <see cref="Written"/> is what it was, and the caret is where it was in that.</summary>
   internal SourceChange FollowedByRemoving(SourceRange removed)
   {
      var removal = Remove(After, removed);
      var both = FollowedBy(removal);
      return new SourceChange(both.Replaced, both.Replacement, both._retained, new SourceRange(removal.Move(Written.Start), removal.Move(Written.End)), both.After, removal.Move(Caret));
   }

   ///<summary>Where <paramref name="offset"/>, which isn't inside what is <see cref="Replaced"/>, is after the change. One where text is inserted is before that.</summary>
   internal int Move(int offset) => offset <= Replaced.Start ? offset : offset + Replacement.Length - Replaced.Length;

   ///<summary>Where <paramref name="selection"/> is after the change. An end of it that is inside what is <see cref="Replaced"/> is at the start of that.</summary>
   internal TextSelection Move(TextSelection selection)
   {
      return new TextSelection(MoveOutOfWhatIsReplaced(selection.Anchor), MoveOutOfWhatIsReplaced(selection.Caret));

      int MoveOutOfWhatIsReplaced(int offset) => Replaced.Start < offset && offset < Replaced.End ? Replaced.Start : Move(offset);
   }

   ///<summary>Puts the caret at <paramref name="position"/> of what is rendered after the change, or as near to there as it can be.</summary>
   internal SourceChange WithTheCaretAt(PositionByNumbers position) => WithTheCaretAt(After.PositionNearestTo(position).Offset);

   ///<summary>The stretch of <paramref name="replacement"/>, put in at <paramref name="start"/>, that differs from <paramref name="replaced"/>, which it replaces.</summary>
   static SourceRange WrittenOver(ReadOnlySpan<char> replaced, int start, ReadOnlySpan<char> replacement)
   {
      var sameAtTheStart = replaced.CommonPrefixLength(replacement);
      var sameAtTheEnd = CommonSuffixLength(replaced[sameAtTheStart..], replacement[sameAtTheStart..]);
      return new SourceRange(start + sameAtTheStart, start + replacement.Length - sameAtTheEnd);

      static int CommonSuffixLength(ReadOnlySpan<char> first, ReadOnlySpan<char> second)
      {
         var length = 0;
         while(length < first.Length && length < second.Length && first[^(length + 1)] == second[^(length + 1)]) length++;
         return length;
      }
   }
}
