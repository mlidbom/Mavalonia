using System.Globalization;
using System.Text.RegularExpressions;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;

namespace Mavalonia.EditorPlugins.EditorProcess.Links;

///<summary>What a link in a document leads to, as the document says it.</summary>
///<remarks>
/// Anyone may have written the document, such as an AI that was told to by a web page that it read. So what isn't known to be safe is not opened:<br/>
/// only a web page, and a file on this machine. A link to a file of another machine may give that machine what it takes to log in as the user.
///</remarks>
sealed partial class LinkTarget
{
   readonly string _written;

   internal LinkTarget(string written) => _written = written.Trim();

   ///<summary>What to ask the IDE for when the user opens the link in <paramref name="editor"/>. Null for a link that isn't opened.</summary>
   internal MessageToIde? OpeningIn(int editor)
   {
      if(Uri.TryCreate(_written, UriKind.Absolute, out var address) && (address.Scheme == Uri.UriSchemeHttp || address.Scheme == Uri.UriSchemeHttps)) return new MessageToIde.OpenWebPage(editor, address.AbsoluteUri);

      var path = address is { IsFile: true, IsUnc: false } && _written.StartsWith("file:", StringComparison.OrdinalIgnoreCase) ? Uri.UnescapeDataString(address.AbsolutePath).TrimStart('/') + address.Fragment
               : StartsWithAProtocol().IsMatch(_written) ? ""
               : Uri.UnescapeDataString(_written);
      return PathAndLine().Match(path) is { Success: true } file && !IsOfAnotherMachineOrADevice(file.Groups["path"].Value)
                ? new MessageToIde.OpenFile(editor, file.Groups["path"].Value, LineIn(file.Groups["line"]), LastLineIn(file))
                : null;
   }

   ///<summary>Null when it says none, or one before the first.</summary>
   static int? LastLineIn(Match file) => LineIn(file.Groups["lastLine"]) is {} last && last >= LineIn(file.Groups["line"]) ? last : null;

   ///<summary>Null when it says none. There is no line 0.</summary>
   static int? LineIn(Group digits) => int.TryParse(digits.Value, NumberStyles.None, CultureInfo.InvariantCulture, out var number) && number > 0 ? number : null;

   static bool IsOfAnotherMachineOrADevice(string path) => path.Length > 1 && path[0] is '/' or '\\' && path[1] is '/' or '\\';

   ///<summary>A letter alone before the colon is a drive of Windows, and what is as <c>Program.cs:12</c> is a line of a file.</summary>
   [GeneratedRegex(@"^(?![^:]*\.[^:]*(:\d+){1,2}$)[a-z][a-z0-9+.-]+:", RegexOptions.IgnoreCase)]
   private static partial Regex StartsWithAProtocol();

   ///<summary>A path that may be followed by a line, as in <c>Program.cs:12</c>, <c>Program.cs:12:5</c> and <c>Program.cs#L12</c>, by several, as in <c>Program.cs#L12-L16</c>, or by the name of a heading, as in <c>README.md#building</c>.</summary>
   [GeneratedRegex(@"^(?<path>([a-z]:)?[^:#?*""<>|]+)((:(?<line>\d+)(:\d+)?)|(#L(?<line>\d+)(C\d+)?(-L(?<lastLine>\d+))?[^#]*)|([#?].*))?$", RegexOptions.IgnoreCase | RegexOptions.ExplicitCapture)]
   private static partial Regex PathAndLine();
}
