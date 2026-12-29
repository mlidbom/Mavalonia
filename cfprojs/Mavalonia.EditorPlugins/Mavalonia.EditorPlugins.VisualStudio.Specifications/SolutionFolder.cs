namespace Mavalonia.EditorPlugins.VisualStudio.Specifications;

///<summary>A folder for a solution and the files of settings beside it. It's gone once it's disposed.</summary>
sealed class SolutionFolder : IDisposable
{
   readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("mavalonia-");

   public void Dispose() => _folder.Delete(recursive: true);

   internal string Solution => GetPath("Sample.slnx");

   internal string GetPath(string name) => Path.Combine(_folder.FullName, name);

   ///<summary>Writes a file as ReSharper does, with a byte order mark.</summary>
   ///<param name="name">Its name.</param>
   ///<param name="entries">The key and the value of each of its settings.</param>
   ///<returns>Its path.</returns>
   internal string WriteSettings(string name, params (string Key, string Value)[] entries)
   {
      var path = GetPath(name);
      var lines = entries.Select(it => $"\r\n\t<s:Boolean x:Key=\"/Default/{it.Key}\">{it.Value}</s:Boolean>");
      File.WriteAllText(path, $"""<wpf:ResourceDictionary xml:space="preserve" xmlns:x="http://schemas.microsoft.com/winfx/2006/xaml" xmlns:s="clr-namespace:System;assembly=mscorlib" xmlns:wpf="http://schemas.microsoft.com/winfx/2006/xaml/presentation">{string.Concat(lines)}</wpf:ResourceDictionary>""", new System.Text.UTF8Encoding(encoderShouldEmitUTF8Identifier: true));
      return path;
   }

   internal string WriteWords(string name, params string[] keys) => WriteSettings(name, [..keys.Select(it => (GetWordKey(it), "True"))]);

   internal static string GetWordKey(string word) => $"UserDictionary/Words/={word}/@EntryIndexedValue";
}
