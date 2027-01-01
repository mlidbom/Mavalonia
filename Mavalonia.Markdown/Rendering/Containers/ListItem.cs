using System.Globalization;
using JetBrains.Annotations;

namespace Mavalonia.Markdown.Rendering.Containers;

///<summary>An item of a list.</summary>
public class ListItem : BlockContainer
{
   ///<summary>Further in than that, a marker is text. Markdig still takes it for one where the item before it is further in than the list is.</summary>
   const int MostColumnsBeforeAMarker = 3;

   readonly int _indentation;
   readonly string _marker;
   readonly int _width;

   ///<param name="indentation">How many columns are before the marker in what the list is inside.</param>
   ///<param name="marker">What the item is written with, such as <c>-</c> or <c>1.</c>.</param>
   ///<param name="number">The item's number, or null when it is bulleted.</param>
   ///<param name="width">How far the text of the item is indented by the item, with what is before the marker.</param>
   internal ListItem(int indentation, string marker, int? number, int width)
   {
      _indentation = indentation;
      _marker = marker;
      _width = width;
      Number = number;
   }

   ///<summary>The item's number in its list: that of the first item written, counted on from there. Null when the item has a bullet.</summary>
   [PublicAPI]
   public int? Number { get; }

   ///<summary>The first item of a new list of <paramref name="kind"/>.</summary>
   internal static ListItem FirstOf(ListKind kind) => kind == ListKind.Bulleted ? new ListItem(0, "-", null, 2) : new ListItem(0, "1.", 1, 3);

   internal ListKind Kind => Number is null ? ListKind.Bulleted : ListKind.Numbered;

   ///<summary>The number as it's shown before the item, such as <c>1.</c>, or <c>1)</c> when it's written so. Null when the item has a bullet.</summary>
   public string? ShownNumber => Number is {} number ? MarkerOf(number) : null;

   ///<summary>What is after the number. Null when the item has a bullet.</summary>
   char? Delimiter => Number is null ? null : _marker[^1];

   string MarkerOf(int number) => number.ToString(CultureInfo.InvariantCulture) + Delimiter;

   internal override string PrefixOfItsFirstLine => (new string(' ', _indentation) + _marker).PadRight(_width);
   internal override string PrefixOfItsOtherLines => new(' ', _width);

   //bug: A tab is counted as a single space, though it goes on to the next column that is a multiple of four, and so is the width of an item that is indented with tabs. So in a list indented with tabs,
   //   Enter after b in "- a\n\t- b\n\t- c" writes an item that c is then inside, Indent leaves an item where it was, the commands that make or end a list leave other items in it,
   //   and a fence two tabs in is shown as empty code. What is before the text of a line would have to be measured, and written, in columns, as IndentedLine of Mavalonia.Markdown.Editing does.
   internal override int? EndOfItsPrefix(string markdown, int offset)
   {
      var end = offset + _width;
      return end <= markdown.Length && markdown.AsSpan(offset, _width).IsWhiteSpaceWithoutLineBreak() ? end : null;
   }

   internal override bool LooksLike(BlockContainer other) => other is ListItem item && item.Delimiter == Delimiter;

   ///<summary>The item, were it the first of a list.</summary>
   internal ListItem AsTheFirstOfItsList() => Number is null ? this : new ListItem(_indentation, MarkerOf(1), 1, _width);

   ///<summary>A new item to come before this one, the first of its list. It gets this one's number, which the list counts on from.</summary>
   internal ListItem NewItemBefore() => new(0, _marker, Number, _marker.Length + 1);

   ///<summary>A new item to follow this one in its list, as far in as this one.</summary>
   internal ListItem NewItemAfter()
   {
      var indentation = Math.Min(_indentation, MostColumnsBeforeAMarker);
      if(Number is not {} number) return new ListItem(indentation, _marker, null, _width);

      var marker = MarkerOf(number + 1);
      return new ListItem(indentation, marker, number + 1, Math.Max(_width, indentation + marker.Length + 1));
   }
}
