using Avalonia.Input;
using Mavalonia.Markdown.Editing.Tables;

namespace Mavalonia.Markdown.Controls.Tables;

///<summary>The keys that insert rows and columns beside the cell that the caret is in, as they are set now.</summary>
class TableGestures
{
   static readonly CellSide[] Sides = [CellSide.Above, CellSide.Below, CellSide.Left, CellSide.Right];

   ///<summary>That of each of <see cref="Sides"/>.</summary>
   static readonly Key[] ArrowKeys = [Key.Up, Key.Down, Key.Left, Key.Right];

   readonly IHasTableGestures _gestures;

   internal TableGestures(IHasTableGestures gestures) => _gestures = gestures;

   ///<summary>The keys that insert on <paramref name="side"/>. Null when none do.</summary>
   internal KeyGesture? Get(CellSide side) => side switch
   {
      CellSide.Above => _gestures.InsertRowAboveGesture,
      CellSide.Below => _gestures.InsertRowBelowGesture,
      CellSide.Left => _gestures.InsertColumnLeftGesture,
      CellSide.Right => _gestures.InsertColumnRightGesture,
      _ => throw new ArgumentOutOfRangeException(nameof(side), side, null)
   };

   ///<summary>All of the keys in a few words, such as <c>Shift+Alt+arrow key</c> when each is an arrow key with the same modifier keys. Null when there are none.</summary>
   internal string? Description
   {
      get
      {
         KeyGesture[] gestures = [..Sides.Select(Get).OfType<KeyGesture>()];
         if(gestures.Length == 0) return null;

         var modifiers = gestures[0].KeyModifiers;
         var areArrowKeysOfTheirSides = gestures.SequenceEqual(ArrowKeys.Select(it => new KeyGesture(it, modifiers)));
         return areArrowKeysOfTheirSides ? gestures[0].ToPlatformText().Replace(new KeyGesture(ArrowKeys[0]).ToPlatformText(), "arrow key", StringComparison.Ordinal) : string.Join(", ", gestures.Select(it => it.ToPlatformText()));
      }
   }

   ///<summary>The side that <paramref name="press"/> inserts on. Null when it inserts nothing.</summary>
   internal CellSide? FindSide(KeyEventArgs press)
   {
      foreach(var side in Sides)
         if(Get(side)?.Matches(press) == true) return side;

      return null;
   }
}
