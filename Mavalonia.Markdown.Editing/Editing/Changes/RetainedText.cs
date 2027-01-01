using AvaloniaEdit.Document;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Editing.Changes;

///<summary>The stretches of a text that a change of it retains, and where each is afterwards. All that is between them is removed, or written by the change.</summary>
class RetainedText
{
   ///<summary>In the order of the text, both before the change and afterwards. None is empty.</summary>
   readonly IReadOnlyList<Stretch> _stretches;
   readonly int _lengthBefore;
   readonly int _lengthAfterwards;

   RetainedText(IEnumerable<Stretch> stretches, int lengthBefore, int lengthAfterwards)
   {
      _stretches = [..stretches.Where(it => it.Length > 0)];
      _lengthBefore = lengthBefore;
      _lengthAfterwards = lengthAfterwards;
   }

   ///<summary>Of a text of <paramref name="length"/> that isn't changed.</summary>
   internal static RetainedText AllOf(int length) => new([new Stretch(0, 0, length)], length, length);

   ///<summary>Of a text of <paramref name="lengthBefore"/>, in which <paramref name="parts"/> take the place of <paramref name="replaced"/>.</summary>
   ///<remarks>
   /// Each text is retained once. A part that is a stretch from outside of <paramref name="replaced"/>, or from before the end of the one before it, is a copy of text that is retained already, so it's new.<br/>
   /// A <see cref="BlockMove"/> has such a part where the block before ends after the start of the block, as a table that is read from <c>a |</c>, <c>-|</c>, <c>c\</c> and <c>|</c> does, each on a line.
   ///</remarks>
   internal static RetainedText FromParts(int lengthBefore, SourceRange replaced, IEnumerable<MarkdownPart> parts)
   {
      var stretches = new List<Stretch> { new(0, 0, replaced.Start) };
      var (endBefore, endAfterwards) = (replaced.Start, replaced.Start);
      foreach(var part in parts)
      {
         if(part.Retained is {} retained && retained.Start >= endBefore && retained.End <= replaced.End)
         {
            stretches.Add(new Stretch(retained.Start, endAfterwards, retained.Length));
            endBefore = retained.End;
         }

         endAfterwards += part.Length;
      }

      stretches.Add(new Stretch(replaced.End, endAfterwards, lengthBefore - replaced.End));
      return new RetainedText(stretches, lengthBefore, endAfterwards + lengthBefore - replaced.End);
   }

   ///<summary>What is retained of the text by this change and <paramref name="next"/>, one after the other.</summary>
   internal RetainedText FollowedBy(RetainedText next) =>
      new(_stretches.SelectMany(_ => next._stretches, (first, second) => first.FollowedBy(second)).OfType<Stretch>(), _lengthBefore, next._lengthAfterwards);

   ///<summary>What is in <paramref name="range"/> of <paramref name="textAfterwards"/>: the stretches of the text before that are there, and the new text between them.</summary>
   internal IEnumerable<MarkdownPart> PartsIn(SourceRange range, string textAfterwards)
   {
      var start = range.Start;
      foreach(var stretch in _stretches.Skip(_stretches.BinarySearchForTheFirst(it => it.EndAfterwards > range.Start)).TakeWhile(it => it.StartAfterwards < range.End))
      {
         if(start < stretch.StartAfterwards) yield return textAfterwards[start..stretch.StartAfterwards];

         var retained = new SourceRange(Math.Max(start, stretch.StartAfterwards), Math.Min(stretch.EndAfterwards, range.End));
         yield return new SourceRange(stretch.StartBefore + retained.Start - stretch.StartAfterwards, stretch.StartBefore + retained.End - stretch.StartAfterwards);
         start = retained.End;
      }

      if(start < range.End) yield return textAfterwards[start..range.End];
   }

   ///<summary>What is retained of a document of <paramref name="lengthOfTheDocument"/> by a change of <paramref name="part"/> of it that retains this of the part: that, and all that is around the part.</summary>
   ///<remarks>What is after the part's own text, such as the definitions of its links, isn't in the document there.</remarks>
   internal RetainedText InTheDocument(SourceRange part, int lengthOfTheDocument)
   {
      var difference = _lengthAfterwards - _lengthBefore;
      var inThePart = _stretches.Select(it => it with { Length = Math.Min(it.EndBefore, part.Length) - it.StartBefore }).Where(it => it.Length > 0);
      return new RetainedText(
         [
            new Stretch(0, 0, part.Start),
            ..inThePart.Select(it => it with { StartBefore = it.StartBefore + part.Start, StartAfterwards = it.StartAfterwards + part.Start }),
            new Stretch(part.End, part.End + difference, lengthOfTheDocument - part.End)
         ],
         lengthOfTheDocument,
         lengthOfTheDocument + difference);
   }

   ///<summary>What the change replaces: all that is between the stretches. Each replacement is in the text as it is after those before it.</summary>
   internal IEnumerable<OffsetChangeMapEntry> GetReplacements()
   {
      var (endBefore, endAfterwards) = (0, 0);
      foreach(var stretch in _stretches.Append(new Stretch(_lengthBefore, _lengthAfterwards, Length: 0)))
      {
         var replacement = new OffsetChangeMapEntry(endAfterwards, removalLength: stretch.StartBefore - endBefore, insertionLength: stretch.StartAfterwards - endAfterwards);
         if(replacement is not { RemovalLength: 0, InsertionLength: 0 }) yield return replacement;

         (endBefore, endAfterwards) = (stretch.EndBefore, stretch.EndAfterwards);
      }
   }

   readonly record struct Stretch(int StartBefore, int StartAfterwards, int Length)
   {
      internal int EndBefore => StartBefore + Length;
      internal int EndAfterwards => StartAfterwards + Length;

      ///<summary>What is left of it after a change that retains <paramref name="next"/>. Null when nothing is.</summary>
      internal Stretch? FollowedBy(Stretch next)
      {
         var start = Math.Max(StartAfterwards, next.StartBefore);
         var end = Math.Min(EndAfterwards, next.EndBefore);
         return start < end ? new Stretch(StartBefore + start - StartAfterwards, next.StartAfterwards + start - next.StartBefore, end - start) : null;
      }
   }
}
