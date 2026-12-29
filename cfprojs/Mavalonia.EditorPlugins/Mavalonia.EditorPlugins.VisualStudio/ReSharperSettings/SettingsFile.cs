using System.IO;
using System.Text;
using System.Text.RegularExpressions;
using System.Xml.Linq;

namespace Mavalonia.EditorPlugins.VisualStudio.ReSharperSettings;

///<summary>A file that ReSharper and Rider keep settings in, such as <c>Sample.slnx.DotSettings</c> beside a solution: the words in it that the user has added to the dictionary.</summary>
///<remarks>
/// It's a resource dictionary of XAML, with an entry for each word: <c>&lt;s:Boolean x:Key="/Default/UserDictionary/Words/=taggregate/@EntryIndexedValue"&gt;True&lt;/s:Boolean&gt;</c>.<br/>
/// In a key, each char but the letters from a to z and the digits is written as its number, such as <c>_0027</c> for an apostrophe.
///</remarks>
sealed class SettingsFile
{
   const string EndOfTheEntries = "</wpf:ResourceDictionary>";

   const string Empty = $"""
                         <wpf:ResourceDictionary xml:space="preserve" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml" xmlns:s="clr-namespace:System;assembly=mscorlib" xmlns:ss="urn:shemas-jetbrains-com:settings-storage-xaml" xmlns:wpf="http://schemas.microsoft.com/winfx/2006/xaml/presentation">{EndOfTheEntries}
                         """;

   static readonly XName Key = XName.Get("Key", "http://schemas.microsoft.com/winfx/2006/xaml");
   static readonly Regex KeyOfAWord = new("^/Default/UserDictionary/Words/=(?<word>[^/]+)/@EntryIndexedValue$");
   static readonly Regex KeyOfAnIncludedFile = new("^/Default/Environment/InjectedLayers/FileInjectedLayer/=[^/]+/(?<kind>RelativePath|AbsolutePath)/@EntryValue$");
   static readonly Regex EscapedChar = new("_(?<number>[0-9A-F]{4})");

   ///<param name="path">Where it is, or would be: there may be no such file.</param>
   internal SettingsFile(string path) => Path = path;

   internal string Path { get; }

   ///<summary>The words in it, and in the files that it has ReSharper take more settings from.</summary>
   internal IEnumerable<string> ReadWords() => WithTheIncluded().SelectMany(it => it.ReadOwnWords());

   ///<summary>It and the files that it has ReSharper take more settings from, which may have others in turn. Those that there aren't, too.</summary>
   internal IReadOnlyList<SettingsFile> WithTheIncluded()
   {
      var files = new List<SettingsFile>();
      Add(this);
      return files;

      void Add(SettingsFile file)
      {
         if(files.Any(it => string.Equals(it.Path, file.Path, StringComparison.OrdinalIgnoreCase))) return;

         files.Add(file);
         foreach(var included in file.ReadIncluded()) Add(included);
      }
   }

   IEnumerable<string> ReadOwnWords() => ReadEntries().Where(it => it.Value == "True").Select(it => KeyOfAWord.Match(it.Key)).Where(it => it.Success).Select(it => Unescaped(it.Groups["word"].Value));

   ///<summary>By their relative paths where those lead to a file: the absolute ones are those of the machine and the checkout that they were added in.</summary>
   IEnumerable<SettingsFile> ReadIncluded()
   {
      var paths = ReadEntries().Select(it => (Match: KeyOfAnIncludedFile.Match(it.Key), it.Value)).Where(it => it.Match.Success).ToLookup(it => it.Match.Groups["kind"].Value, it => it.Value);
      var relative = paths["RelativePath"].Select(it => System.IO.Path.GetFullPath(System.IO.Path.Combine(Path, it))).Where(File.Exists).ToList(); // ReSharper has them go on from the file, as if that were a folder.
      return (relative.Count > 0 ? relative : [..paths["AbsolutePath"]]).Select(it => new SettingsFile(it));
   }

   IReadOnlyList<(string Key, string Value)> ReadEntries()
   {
      if(!File.Exists(Path)) return [];

      using var file = new FileStream(Path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite | FileShare.Delete);
      return [..XDocument.Load(file).Root!.Elements().Select(it => (it.Attribute(Key)?.Value ?? "", it.Value))];
   }

   ///<summary>Writes <paramref name="word"/> in it, after its other entries. Makes the file when there is none. The rest of it stays as it is, byte for byte.</summary>
   internal void AddWord(string word)
   {
      var (text, encoding) = File.Exists(Path) ? Read() : (Empty, new UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
      var end = text.LastIndexOf(EndOfTheEntries, StringComparison.Ordinal);
      if(end < 0) throw new InvalidDataException($"{Path} isn't a file of ReSharper's settings.");

      var lineBreak = text.Contains("\r\n", StringComparison.Ordinal) || !text.Contains('\n', StringComparison.Ordinal) ? "\r\n" : "\n";
      File.WriteAllText(Path, text.Insert(end, $"{lineBreak}\t<s:Boolean x:Key=\"/Default/UserDictionary/Words/={Escaped(word)}/@EntryIndexedValue\">True</s:Boolean>"), encoding);
   }

   (string Text, Encoding Encoding) Read()
   {
      using var reader = new StreamReader(Path, new UTF8Encoding(encoderShouldEmitUTF8Identifier: false), detectEncodingFromByteOrderMarks: true);
      return (reader.ReadToEnd(), reader.CurrentEncoding);
   }

   static string Unescaped(string key) => EscapedChar.Replace(key, it => ((char)Convert.ToInt32(it.Groups["number"].Value, 16)).ToString());
   static string Escaped(string word) => string.Concat(word.Select(it => it is >= 'a' and <= 'z' or >= 'A' and <= 'Z' or >= '0' and <= '9' ? it.ToString() : $"_{(int)it:X4}"));
}
