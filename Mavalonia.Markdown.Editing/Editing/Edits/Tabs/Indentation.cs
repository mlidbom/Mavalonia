using System.Text;

namespace Mavalonia.Markdown.Editing.Edits.Tabs;

///<summary>What is before the text of a line, as it's written: spaces and tabs, the marks of quotes and the markers of list items.</summary>
readonly record struct Indentation(string Written)
{
   const int ColumnsOfATab = 4;

   ///<summary>Whether there are spaces or tabs in it that the line is indented by, rather than those that follow a mark or a marker.</summary>
   internal bool IsIndented => IndentingSpaces.Any();

   ///<summary>Whether the line is indented by any tab.</summary>
   internal bool IsIndentedWithTabs => IndentingSpaces.Any(it => it.Contains('\t', StringComparison.Ordinal));

   internal bool HasAMarker => Parts.Any(it => it.Kind == PartKind.Marker);

   internal bool HasATabAfterAMarker => Parts.Any(it => it is { Kind: PartKind.SpacesAfterAMarker } && it.Text.Contains('\t', StringComparison.Ordinal));

   IEnumerable<string> IndentingSpaces => Parts.Where(it => it.Kind == PartKind.IndentingSpaces).Select(it => it.Text);

   ///<summary>The same with tabs.</summary>
   ///<param name="use">What they're used for. After a marker, that is only where one ends at the column of what follows.</param>
   ///<param name="isAligned">Whether it's indented by tabs alone, and so may be further in than it is. Otherwise, each column that no tab ends at is reached with spaces.</param>
   internal Indentation WithTabs(UseOfTabs use, bool isAligned)
   {
      var isIndentedWithTabs = use.HasFlag(UseOfTabs.Indenting);
      var written = new StringBuilder();
      var (column, columnBefore) = (0, 0);
      foreach(var (text, kind) in Parts)
      {
         var start = columnBefore;
         columnBefore = text.Aggregate(columnBefore, ColumnAfter);
         switch(kind)
         {
            case PartKind.IndentingSpaces:
               var end = column + columnBefore - start;
               WriteSpacesUpTo(isIndentedWithTabs && isAligned ? (end + ColumnsOfATab - 1) / ColumnsOfATab * ColumnsOfATab : end, isIndentedWithTabs);
               break;
            case PartKind.SpacesAfterAMarker:
               var startOfTheText = Math.Max(column + 1, columnBefore); // It stays where it is, as far as there is room for the marker.
               WriteSpacesUpTo(startOfTheText, withTabs: use.HasFlag(UseOfTabs.AfterMarkers) && startOfTheText % ColumnsOfATab == 0);
               break;
            default:
               written.Append(text);
               column += text.Length;
               break;
         }
      }

      return new Indentation(written.ToString());

      void WriteSpacesUpTo(int end, bool withTabs)
      {
         var columnOfTheLastTab = end - end % ColumnsOfATab;
         if(withTabs && columnOfTheLastTab > column)
         {
            written.Append('\t', columnOfTheLastTab / ColumnsOfATab - column / ColumnsOfATab);
            column = columnOfTheLastTab;
         }

         written.Append(' ', end - column);
         column = end;
      }
   }

   ///<summary>The offset in it of the column with <paramref name="number"/>, or of the tab that this is inside.</summary>
   internal int OffsetOfColumn(int number)
   {
      var (offset, column) = (0, 0);
      while(offset < Written.Length && ColumnAfter(column, Written[offset]) <= number) column = ColumnAfter(column, Written[offset++]);
      return offset;
   }

   static int ColumnAfter(int column, char character) => character == '\t' ? column + ColumnsOfATab - column % ColumnsOfATab : column + 1;

   IEnumerable<(string Text, PartKind Kind)> Parts
   {
      get
      {
         var written = Written;
         var kindOfSpaces = PartKind.IndentingSpaces;
         for(var start = 0; start < written.Length;)
         {
            var end = start + 1;
            if(IsASpace(start))
            {
               while(end < written.Length && IsASpace(end)) end++;
               yield return (written[start..end], kindOfSpaces);
            }
            else if(written[start] == '>')
            {
               if(end < written.Length && written[end] == ' ') end++; // It belongs to the mark.
               yield return (written[start..end], PartKind.MarkOfAQuote);
               kindOfSpaces = PartKind.IndentingSpaces;
            }
            else
            {
               while(end < written.Length && !IsASpace(end)) end++;
               yield return (written[start..end], PartKind.Marker);
               kindOfSpaces = PartKind.SpacesAfterAMarker;
            }

            start = end;
         }

         bool IsASpace(int index) => written[index] is ' ' or '\t';
      }
   }

   enum PartKind
   {
      IndentingSpaces,
      MarkOfAQuote,
      Marker,
      SpacesAfterAMarker
   }
}
