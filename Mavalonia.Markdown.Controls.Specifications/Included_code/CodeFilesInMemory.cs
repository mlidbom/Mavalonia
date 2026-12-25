using Mavalonia.Markdown.CodeInclusions;

namespace Mavalonia.Markdown.Controls.Specifications.Included_code;

///<summary>Files that exist only in a specification, which can change them.</summary>
sealed class CodeFilesInMemory : ICodeFiles
{
   readonly Dictionary<string, string> _texts = [];

   public event EventHandler? Changed;

   ///<summary>The paths of the files that have been asked for, once for each time.</summary>
   internal List<string> AskedFor { get; } = [];

   public Task<string?> TextOf(string path)
   {
      AskedFor.Add(path);
      return Task.FromResult(_texts.GetValueOrDefault(path));
   }

   ///<summary>The text of the file at <paramref name="path"/>. Setting it tells that the files have changed.</summary>
   internal string this[string path]
   {
      set
      {
         _texts[path] = value;
         Changed?.Invoke(this, EventArgs.Empty);
      }
   }

   ///<summary>Whether anything is told when the files change.</summary>
   internal bool AreFollowed => Changed is not null;
}
