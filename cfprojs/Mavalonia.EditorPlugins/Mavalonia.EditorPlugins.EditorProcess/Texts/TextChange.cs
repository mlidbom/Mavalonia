namespace Mavalonia.EditorPlugins.EditorProcess.Texts;

///<summary>Stretches of a text that are replaced at once, each at its offset in the text before the change.</summary>
sealed class TextChange
{
   ///<summary>From the start of the text to its end. No two of them touch.</summary>
   readonly IReadOnlyList<Replacement> _replacements;

   TextChange(IReadOnlyList<Replacement> replacements) => _replacements = replacements;

   internal static TextChange Of(Replacement replacement) => new(replacement.ChangesNothing ? [] : [replacement]);

   ///<summary>Replacements that make the change when they are made in this order, each on the text that those before it have left.</summary>
   internal IEnumerable<Replacement> InSequence => _replacements.Reverse();

   ///<summary>What the change is to the text that <paramref name="other"/> has left, when both were made on the same text without knowing of each other.</summary>
   ///<remarks>
   /// The text ends up the same whichever of the two is made first, with the other rebased onto it. What either inserts is there, also when it was inserted in a stretch that the other removes.
   ///</remarks>
   ///<param name="other">The other change.</param>
   ///<param name="goesFirst">Whether what this change inserts goes before what <paramref name="other"/> inserts at the same offset. The opposite is to be said when <paramref name="other"/> is rebased onto this one.</param>
   internal TextChange RebasedOnto(TextChange other, bool goesFirst)
   {
      var rebased = new Builder();
      foreach(var replacement in _replacements)
      {
         rebased.Add(new Replacement(other.Move(replacement.Offset, isBeforeWhatIsInserted: goesFirst), 0, replacement.Inserted));
         foreach(var (start, end) in other.WhatIsLeftOf(replacement))
            rebased.Add(new Replacement(other.Move(start, isBeforeWhatIsInserted: false), end - start, ""));
      }

      return rebased.Change;
   }

   ///<summary>The stretches of what <paramref name="replacement"/> removes that this change neither removes nor inserts anything into.</summary>
   IEnumerable<(int Start, int End)> WhatIsLeftOf(Replacement replacement)
   {
      var start = replacement.Offset;
      foreach(var own in _replacements.Where(it => it.End >= replacement.Offset && it.Offset < replacement.End))
      {
         if(own.Offset > start) yield return (start, own.Offset);
         start = Math.Max(start, own.End);
      }

      if(start < replacement.End) yield return (start, replacement.End);
   }

   ///<summary>Where <paramref name="offset"/> is after the change. In a stretch that is removed, it's after what is inserted there.</summary>
   int Move(int offset, bool isBeforeWhatIsInserted)
   {
      var growth = 0;
      foreach(var replacement in _replacements)
      {
         if(replacement.Offset > offset || replacement.Offset == offset && isBeforeWhatIsInserted) break;
         if(replacement.Offset == offset || replacement.End > offset) return replacement.Offset + growth + replacement.Inserted.Length;

         growth += replacement.Growth;
      }

      return offset + growth;
   }

   public override string ToString() => string.Join(", ", _replacements);

   ///<summary>Puts a change together from replacements that come in the order of the text.</summary>
   sealed class Builder
   {
      readonly List<Replacement> _replacements = [];

      internal TextChange Change => new(_replacements);

      internal void Add(Replacement replacement)
      {
         if(replacement.ChangesNothing) return;

         if(_replacements is [.., var last] && last.End == replacement.Offset)
            _replacements[^1] = new Replacement(last.Offset, last.RemovedLength + replacement.RemovedLength, last.Inserted + replacement.Inserted);
         else
            _replacements.Add(replacement);
      }
   }
}
