using Markdig.Helpers;
using Markdig.Parsers;

namespace Mavalonia.Markdown.Rendering.Reading;

///<summary>The paths on Windows in one token of a text that Markdig parses, such as <c>(C:\Dev\_a).</c>, by their indexes in the text.</summary>
class PathsInAToken
{
   readonly SourceRange _token;
   readonly PathsOnWindows _paths;

   PathsInAToken(string text, int index)
   {
      _token = text.TokenAt(index);
      _paths = new PathsOnWindows(_token.In(text));
   }

   ///<summary>Those of the token that <paramref name="index"/> of the text of <paramref name="slice"/> is in. <paramref name="parser"/> finds them once for the token, however many backslashes it has.</summary>
   internal static PathsInAToken At(int index, StringSlice slice, InlineProcessor processor, InlineParser parser)
   {
      if(processor.ParserStates[parser.Index] is PathsInAToken latest && latest._token.Contains(index)) return latest;

      var paths = new PathsInAToken(slice.Text, index);
      processor.ParserStates[parser.Index] = paths;
      return paths;
   }

   ///<summary>Where the path ends that the character at <paramref name="index"/> is in. Null when it's in none.</summary>
   internal int? EndOfThePathAt(int index) => _paths.At(index - _token.Start)?.End + _token.Start;

   ///<summary>See <see cref="PathsOnWindows.IsShownSeparatorAt"/>.</summary>
   internal bool IsShownSeparatorAt(int index) => _paths.IsShownSeparatorAt(index - _token.Start);
}
