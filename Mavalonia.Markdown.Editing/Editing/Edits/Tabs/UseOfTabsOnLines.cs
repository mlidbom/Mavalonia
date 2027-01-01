using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Editing.Edits.Tabs;

///<summary>What the lines of a markdown text have tabs for, for a line that is written beside them to have them for the same.</summary>
class UseOfTabsOnLines
{
   readonly string _source;
   readonly IndentationOfLines _indentation;

   internal UseOfTabsOnLines(string source, IndentationOfLines indentation)
   {
      _source = source;
      _indentation = indentation;
   }

   ///<summary>That of the line that starts at <paramref name="startOfLine"/>, or else of the line that is the nearest to it of those that tell. A blank one tells only when no other does.</summary>
   internal UseOfTabs NearestTo(int startOfLine)
   {
      var nearestFirst = LinesByDistanceFrom(startOfLine).OrderBy(it => it != startOfLine && IsBlank(it)).ToList();
      var hasTabsAfterMarkers = FirstThatTells(it => it.HasAMarker ? it.HasATabAfterAMarker : null) ?? false;
      var isIndentedWithTabs = FirstThatTells(it => it.IsIndented ? it.IsIndentedWithTabs : null) ?? hasTabsAfterMarkers;

      return (isIndentedWithTabs ? UseOfTabs.Indenting : UseOfTabs.None) | (hasTabsAfterMarkers ? UseOfTabs.AfterMarkers : UseOfTabs.None);

      bool? FirstThatTells(Func<Indentation, bool?> tell) => nearestFirst.Select(it => tell(IndentationAt(it))).FirstOrDefault(it => it is not null);
   }

   ///<summary>Where each line starts, from the one that starts at <paramref name="startOfLine"/> on in both directions. Of two that are as near, the one before it comes first.</summary>
   IEnumerable<int> LinesByDistanceFrom(int startOfLine)
   {
      yield return startOfLine;

      var (before, after) = (LineBefore(startOfLine), _source.StartOfLineAfter(startOfLine));
      while(before is not null || after is not null)
      {
         if(before is {} lineBefore)
         {
            yield return lineBefore;
            before = LineBefore(lineBefore);
         }

         if(after is {} lineAfter)
         {
            yield return lineAfter;
            after = _source.StartOfLineAfter(lineAfter);
         }
      }

      int? LineBefore(int start) => start == 0 ? null : _source.StartOfLineAt(_source.EndOfLineBefore(start));
   }

   Indentation IndentationAt(int startOfLine) => new(_indentation.Of(startOfLine).In(_source));

   bool IsBlank(int startOfLine) => _indentation.Of(startOfLine).End == _source.EndOfLineAt(startOfLine) && !IndentationAt(startOfLine).HasAMarker;
}
