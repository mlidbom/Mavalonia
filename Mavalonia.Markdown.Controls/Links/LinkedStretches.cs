namespace Mavalonia.Markdown.Controls.Links;

///<summary>The stretches of a text, such as that of a block, that the application shows as links (<see cref="MarkdownView.Links"/>, <see cref="MarkdownEditor.Links"/>), in their order, none overlapping another.</summary>
///<remarks>
/// Two are equal when their stretches are, so that lines drawn with some links are drawn again only when the links in them are others.
///</remarks>
sealed partial class LinkedStretches : IEquatable<LinkedStretches>
{
   readonly IReadOnlyList<Stretch> _stretches;

   LinkedStretches(IReadOnlyList<Stretch> stretches) => _stretches = stretches;

   ///<summary>
   /// The stretches of the links in the text, as they are drawn: where they overlap, the last is, as it's the one clicked there.<br/>
   /// Those that touch and look alike are drawn as one.
   ///</summary>
   ///<param name="uppermostLast">The stretches of the links, in the order of the links.</param>
   internal static LinkedStretches Of(IEnumerable<Stretch> uppermostLast)
   {
      var drawn = new List<Stretch>();
      foreach(var stretch in uppermostLast) drawn = [..drawn.SelectMany(it => it.Outside(stretch)), stretch];

      return new LinkedStretches(Joined(drawn.OrderBy(it => it.Start)));

      static List<Stretch> Joined(IEnumerable<Stretch> inOrder)
      {
         var joined = new List<Stretch>();
         foreach(var stretch in inOrder)
         {
            if(joined.Count > 0 && joined[^1].IsContinuedBy(stretch)) joined[^1] = joined[^1] with { End = stretch.End };
            else joined.Add(stretch);
         }

         return joined;
      }
   }

   internal bool AreAny => _stretches.Count > 0;

   ///<summary>Those that are between the char at <paramref name="start"/> and that before <paramref name="end"/>, as far as they are.</summary>
   internal IEnumerable<Stretch> Between(int start, int end) =>
      _stretches.Where(it => it.End > start && it.Start < end).Select(it => it with { Start = Math.Max(it.Start, start), End = Math.Min(it.End, end) });

   public bool Equals(LinkedStretches? other) => other is not null && _stretches.SequenceEqual(other._stretches);
   public override bool Equals(object? other) => Equals(other as LinkedStretches);
   public override int GetHashCode() => _stretches.Aggregate(_stretches.Count, (hash, it) => HashCode.Combine(hash, it));
}
