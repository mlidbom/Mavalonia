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

   RetainedText(IReadOnlyList<Stretch> stretches, int lengthBefore, int lengthAfterwards)
   {
      _stretches = stretches;
      _lengthBefore = lengthBefore;
      _lengthAfterwards = lengthAfterwards;
   }

   ///<summary>Of a text of <paramref name="length"/> that isn't changed.</summary>
   internal static RetainedText AllOf(int length) => InPlaceOf(length, [new SourceRange(0, length)]);

   ///<summary>Of a text of <paramref name="lengthBefore"/> that is replaced by <paramref name="parts"/>.</summary>
   ///<exception cref="ArgumentException">The parts retain text in another order than it was in.</exception>
   internal static RetainedText InPlaceOf(int lengthBefore, IReadOnlyList<MarkdownPart> parts)
   {
      var stretches = new List<Stretch>();
      var (endBefore, endAfterwards) = (0, 0);
      foreach(var part in parts)
      {
         if(part.Retained is { Length: > 0 } retained)
         {
            if(retained.Start < endBefore) throw new ArgumentException("Text can't be retained in another order than it was in.", nameof(parts));

            stretches.Add(new Stretch(retained.Start, endAfterwards, retained.Length));
            endBefore = retained.End;
         }

         endAfterwards += part.Length;
      }

      return new RetainedText(stretches, lengthBefore, endAfterwards);
   }

   ///<summary>What is retained of the text by this change and <paramref name="next"/>, one after the other.</summary>
   internal RetainedText FollowedBy(RetainedText next) =>
      new([.._stretches.SelectMany(_ => next._stretches, (first, second) => first.FollowedBy(second)).OfType<Stretch>()], _lengthBefore, next._lengthAfterwards);

   ///<summary>What the change replaces: all that is between the stretches. Each replacement is in the text as it is after those before it.</summary>
   internal IEnumerable<OffsetChangeMapEntry> Replacements()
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
