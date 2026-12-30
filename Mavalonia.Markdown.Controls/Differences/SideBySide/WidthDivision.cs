namespace Mavalonia.Markdown.Controls.Differences.SideBySide;

///<summary>
/// Divides the width that two versions beside each other share, so that they are as close to each other as they can be: the former has only as much as its lines and its name need, and the other has the rest.<br/>
/// Once a person has dragged what is between them, the former has the share that they gave it.
///</summary>
sealed class WidthDivision
{
   ///<summary>That of either version at least, where there's room for it.</summary>
   const double MinVersionWidth = 40;

   readonly NamedVersion _before;
   readonly NamedVersion _after;

   ///<summary>How much of the width a person has given the former version, from 0 to 1. Null when they haven't.</summary>
   double? _draggedShare;

   internal WidthDivision(NamedVersion before, NamedVersion after) => (_before, _after) = (before, after);

   ///<returns>The width that the former version is to have of the <paramref name="shared"/> one.</returns>
   internal double GetBeforeWidth(double shared)
   {
      var min = Math.Min(MinVersionWidth, shared / 2);
      return Math.Clamp(Math.Ceiling(_draggedShare * shared ?? GetNeededBeforeWidth(shared)), min, shared - min);
   }

   ///<summary>As much as it needs. When there's no room for what both need, it's half of the <paramref name="shared"/> width at most, or all that the other doesn't need.</summary>
   double GetNeededBeforeWidth(double shared) => Math.Min(_before.NeededWidth, Math.Max(shared / 2, shared - _after.NeededWidth));

   ///<summary>Has the former version have <paramref name="beforeWidth"/> of the <paramref name="shared"/> width, and as great a share of any other, whatever it needs.</summary>
   internal void DivideAt(double beforeWidth, double shared) => _draggedShare = Math.Clamp(beforeWidth / shared, 0, 1);

   ///<summary>Has the former version have what it needs again.</summary>
   internal void DivideByNeed() => _draggedShare = null;
}
