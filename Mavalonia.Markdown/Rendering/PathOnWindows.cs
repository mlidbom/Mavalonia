using System.Text.RegularExpressions;

namespace Mavalonia.Markdown.Rendering;

///<summary>Where a path on Windows is in a text, such as <c>C:\Dev\_worktrees</c>. In markdown, its backslashes are shown, though CommonMark takes one before punctuation for an escape.</summary>
///<remarks>
/// It's told by what it starts with, so <c>src\_old</c> is none: that looks just like <c>snake\_case</c>. One whose first backslash is doubled, such as <c>C:\\Dev</c>, is none either: whoever wrote it escaped it as CommonMark says.<br/>
/// It ends before white space, a double quote, a pipe, a backtick, a long dash, or the <c>](</c> after the label of a link, and before the punctuation and the markup that come right before that, such as the <c>).</c> of <c>(C:\Dev\).</c>
///</remarks>
///<param name="Start">The index of its first character.</param>
///<param name="End">The index after its last character.</param>
readonly partial record struct PathOnWindows(int Start, int End)
{
   internal const char Separator = '\\';

   static readonly char[] PunctuationAndMarkupAfterIt = [..".,;:!?…)]}>'’»*_~"];

   ///<summary>The paths in <paramref name="text"/>, the first first.</summary>
   internal static IEnumerable<PathOnWindows> In(string text) =>
      Path().Matches(text).Select(it => new PathOnWindows(it.Index, it.Index + it.Value.TrimEnd(PunctuationAndMarkupAfterIt).Length));

   ///<summary>Whether there is one in a token of <paramref name="text"/> that <paramref name="range"/> starts or ends in or beside. Then a change of the range can make the backslashes of that token be read otherwise.</summary>
   internal static bool IsInATokenAtAnEndOf(SourceRange range, string text) => IsInTheTokenAt(range.Start, text) || IsInTheTokenAt(range.End, text);

   static bool IsInTheTokenAt(int index, string text) => In(text.TokenAt(index).In(text)).Any();

   internal PathOnWindows MovedBy(int offset) => new(Start + offset, End + offset);

   [GeneratedRegex("""
                   (?<! [^\s(\[{<>"'“”„‘’‚«»|*_~] )                       # At the start of a word, or after a bracket, a quote or markup:
                   (?:
                        [a-z]:                                            # C:\
                      | \\{2} (?: [\p{L}\d.$%][\w.$%-]* | \? | <[^\s\\>]+> ) # \\server\
                      | \\{3} [\p{L}\d][\w.$%-]*                           # \\\server\, with the third backslash that a person types who sees only one of the first two
                      | %[\w()]+%                                         # %TEMP%\
                      | \$env:\w+                                         # $env:TEMP\
                      | (?<! ~ ) ~                                        # ~\, but not that of ~~\_a~~, which is _a with an escape, struck through
                      | (?<! (?<!\*)\* ) \.\.?                            # .\ and ..\, but not that of *.\*, which is *.* with an escape
                   )
                   \\ (?!\\)
                   (?: (?! \][(\[] ) [^\s"“”„«»|`—] )*
                   """, RegexOptions.IgnorePatternWhitespace | RegexOptions.IgnoreCase | RegexOptions.CultureInvariant)]
   private static partial Regex Path();
}
