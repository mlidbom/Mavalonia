using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Diagrams;

///<summary>What describes a diagram in Mermaid.</summary>
static class DiagramDescription
{
   const string FrontMatterDelimiter = "---";
   const string StartOfComment = "%%";
   const string StartOfDirective = "%%{";
   const string EndOfDirective = "}%%";

   ///<summary>The line that says the type of the diagram: the first that isn't empty, a comment, or of the settings before it, which are between two lines of <c>---</c>, or between <c>%%{</c> and <c>}%%</c>.<br/>
   /// Without the spaces around it. Null when there is none.</summary>
   internal static (int Offset, string Text)? FindTypeLine(string description)
   {
      var (isInFrontMatter, isInDirective) = (false, false);
      foreach(var start in description.StartsOfLinesFrom(0))
      {
         var text = description[start..description.EndOfLineAt(start)].Trim();
         if(isInDirective) isInDirective = !text.Contains(EndOfDirective, StringComparison.Ordinal);
         else if(text is FrontMatterDelimiter) isInFrontMatter = !isInFrontMatter;
         else if(isInFrontMatter || text.Length == 0) continue;
         else if(text.StartsWith(StartOfDirective, StringComparison.Ordinal)) isInDirective = !text.Contains(EndOfDirective, StringComparison.Ordinal);
         else if(!text.StartsWith(StartOfComment, StringComparison.Ordinal)) return (description.SkipSpaces(start), text);
      }

      return null;
   }
}
