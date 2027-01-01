using System.Text;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Editing.Edits.Tabs;

///<summary>What is before the text of a line, as it's written: spaces and tabs, the marks of quotes and the markers of list items.</summary>
readonly record struct Indentation(string Written)
{
   const int ColumnsOfATab = LineColumn.ColumnsOfATab;

   ///<summary>Whether there are spaces or tabs in it that the line is indented by, rather than those that follow a mark or a marker.</summary>
   internal bool IsIndented => Parts.Any(it => it.Kind == PartKind.IndentingSpaces);

   ///<summary>Whether the line is indented by any tab.</summary>
   internal bool IsIndentedWithTabs => Parts.Any(it => it is { Kind: PartKind.IndentingSpaces, HasATab: true });

   internal bool HasAMarker => Parts.Any(it => it.Kind == PartKind.Marker);

   internal bool HasATabAfterAMarker => Parts.Any(it => it is { Kind: PartKind.SpacesAfterAMarker, HasATab: true });

   ///<summary>The same with tabs.</summary>
   ///<param name="use">What they're used for. After a marker, that is only where one ends at the column of what follows.</param>
   ///<param name="isAligned">Whether it's indented by tabs alone, and so may be further in than it is. Otherwise, each column that no tab ends at is reached with spaces.</param>
   internal Indentation WithTabs(UseOfTabs use, bool isAligned)
   {
      var isIndentedWithTabs = use.HasFlag(UseOfTabs.Indenting);
      var written = new StringBuilder();
      var column = 0;
      foreach(var part in Parts)
      {
         switch(part.Kind)
         {
            case PartKind.IndentingSpaces:
               var end = column + part.Width;
               WriteSpacesUpTo(isIndentedWithTabs && isAligned ? NextEndOfATab(end) : end, isIndentedWithTabs);
               break;
            case PartKind.SpacesAfterAMarker:
               var startOfTheText = Math.Max(column + 1, part.End.Number); // It stays where it is, as far as there is room for the marker.
               WriteSpacesUpTo(startOfTheText, withTabs: use.HasFlag(UseOfTabs.AfterMarkers) && NextEndOfATab(startOfTheText) == startOfTheText);
               break;
            default:
               written.Append(part.Text);
               column += part.Width;
               break;
         }
      }

      return new Indentation(written.ToString());

      void WriteSpacesUpTo(int end, bool withTabs)
      {
         var endOfTheLastTab = end - end % ColumnsOfATab;
         if(withTabs && endOfTheLastTab > column)
         {
            written.Append('\t', endOfTheLastTab / ColumnsOfATab - column / ColumnsOfATab);
            column = endOfTheLastTab;
         }

         written.Append(' ', end - column);
         column = end;
      }

      // The column itself, when a tab ends there.
      static int NextEndOfATab(int column) => (column + ColumnsOfATab - 1) / ColumnsOfATab * ColumnsOfATab;
   }

   ///<summary>The offset in it of the column with <paramref name="number"/>, or of the tab that this is inside.</summary>
   internal int OffsetOfColumn(int number) => LineColumn.WithNumber(number, Written, startOfLine: 0).Offset;

   IEnumerable<Part> Parts
   {
      get
      {
         var written = Written;
         var kindOfSpaces = PartKind.IndentingSpaces;
         for(var start = new LineColumn(0, 0); start.Offset < written.Length;)
         {
            var end = start.AfterTheCharacter(written);
            if(start.IsAtASpace(written))
            {
               while(end.IsAtASpace(written)) end = end.AfterTheCharacter(written);
               yield return new Part(written, start, end, kindOfSpaces);
            }
            else if(written[start.Offset] == '>')
            {
               if(end.Offset < written.Length && written[end.Offset] == ' ') end = end.AfterTheCharacter(written); // It belongs to the mark.
               yield return new Part(written, start, end, PartKind.MarkOfAQuote);
               kindOfSpaces = PartKind.IndentingSpaces;
            }
            else
            {
               while(end.Offset < written.Length && !end.IsAtASpace(written)) end = end.AfterTheCharacter(written);
               yield return new Part(written, start, end, PartKind.Marker);
               kindOfSpaces = PartKind.SpacesAfterAMarker;
            }

            start = end;
         }
      }
   }

   ///<summary>A part of <paramref name="Indentation"/>, from <paramref name="Start"/> up to, and not including, <paramref name="End"/>.</summary>
   readonly record struct Part(string Indentation, LineColumn Start, LineColumn End, PartKind Kind)
   {
      internal string Text => Indentation[Start.Offset..End.Offset];

      ///<summary>How many columns it has.</summary>
      internal int Width => End.Number - Start.Number;

      internal bool HasATab => Text.Contains('\t', StringComparison.Ordinal);
   }

   enum PartKind
   {
      IndentingSpaces,
      MarkOfAQuote,
      Marker,
      SpacesAfterAMarker
   }
}
