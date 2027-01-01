using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Editing.Edits.Tabs;

///<summary>What the lines of a markdown text have tabs for, for a line that is written beside them to have them for the same.</summary>
class UsesOfTabs
{
   readonly string _source;
   readonly IndentationOfLines _indentation;

   internal UsesOfTabs(string source, IndentationOfLines indentation)
   {
      _source = source;
      _indentation = indentation;
   }

   ///<summary>That of the line that starts at <paramref name="startOfLine"/>, or else of the line that is the nearest to it of those that tell. A blank one tells only when no other does.</summary>
   internal UseOfTabs NearestTo(int startOfLine)
   {
      bool? isIndentedWithTabs = null, hasTabsAfterMarkers = null;
      foreach(var line in LinesByDistanceFrom(startOfLine).OrderBy(it => it != startOfLine && IsBlank(it)).Select(IndentationAt))
      {
         if(line.IsIndented) isIndentedWithTabs ??= line.IsIndentedWithTabs;
         if(line.HasAMarker) hasTabsAfterMarkers ??= line.HasATabAfterAMarker;
         if(isIndentedWithTabs is not null && hasTabsAfterMarkers is not null) break;
      }

      return (isIndentedWithTabs ?? hasTabsAfterMarkers == true ? UseOfTabs.Indenting : UseOfTabs.None) | (hasTabsAfterMarkers == true ? UseOfTabs.AfterMarkers : UseOfTabs.None);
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
