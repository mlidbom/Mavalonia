using System.Security.AccessControl;
using System.Security.Principal;

namespace Mavalonia.EditorPlugins.VisualStudio.Specifications;

///<summary>A folder for a solution and the files of settings beside it. It's gone once it's disposed.</summary>
sealed class SolutionFolder : IDisposable
{
   readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("mavalonia-");

   ///<summary>Null unless the folder can't be watched.</summary>
   FileSystemAccessRule? _denial;

   public void Dispose()
   {
      if(_denial is not null) Change(it => it.RemoveAccessRule(_denial));
      _folder.Delete(recursive: true);
   }

   internal string Path => _folder.FullName;

   ///<summary>Files whose names are known can still be read and written, as on a share that doesn't tell of changes.</summary>
   internal void PreventWatching()
   {
      _denial = new FileSystemAccessRule(WindowsIdentity.GetCurrent().User!, FileSystemRights.ListDirectory, AccessControlType.Deny);
      Change(it => it.AddAccessRule(_denial));
   }

   void Change(Action<DirectorySecurity> change)
   {
      var security = _folder.GetAccessControl();
      change(security);
      _folder.SetAccessControl(security);
   }

   internal string Solution => GetPath("Sample.slnx");

   internal string GetPath(string name) => System.IO.Path.Combine(_folder.FullName, name);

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
