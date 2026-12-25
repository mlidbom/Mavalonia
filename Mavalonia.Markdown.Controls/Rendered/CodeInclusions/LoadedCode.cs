using Avalonia.Threading;
using Mavalonia.Markdown.CodeInclusions;

namespace Mavalonia.Markdown.Controls.Rendered.CodeInclusions;

///<summary>The code that a <see cref="RenderedMarkdownView"/> shows from files, as far as it is loaded. Each file is loaded when code in it is first asked for, and kept for as long as the markdown includes code from it. Used on the UI thread only.</summary>
sealed class LoadedCode
{
   readonly ICodeFiles _files;
   readonly Func<IEnumerable<CodeInclusion>> _included;
   readonly Action _whenOther;

   ///<summary>By their paths, as the markdown says them.</summary>
   readonly Dictionary<string, LoadedFile> _loaded = [];

   ///<param name="files">Where the code is.</param>
   ///<param name="included">All that the markdown includes now.</param>
   ///<param name="whenOther">Done each time that there is other code to show than before.</param>
   internal LoadedCode(ICodeFiles files, Func<IEnumerable<CodeInclusion>> included, Action whenOther)
   {
      _files = files;
      _included = included;
      _whenOther = whenOther;
   }

   ///<summary>Null while it isn't loaded yet.</summary>
   internal IncludedCode? Of(CodeInclusion inclusion)
   {
      if(!_loaded.TryGetValue(inclusion.Path, out var file))
      {
         ForgetTheFilesNoLongerIncluded(); // Such as those of each path that there was while this one was typed.
         _loaded[inclusion.Path] = file = new LoadedFile(inclusion.Path, _files, _whenOther);
         file.Load().SurfaceExceptions();
      }

      return file.CodeOf(inclusion);
   }

   void ForgetTheFilesNoLongerIncluded()
   {
      var included = _included().Select(it => it.Path).ToHashSet();
      foreach(var path in _loaded.Keys.Where(it => !included.Contains(it)).ToList()) _loaded.Remove(path);
   }

   ///<summary>Shows what the files have become, now and each time they change, until <see cref="StopFollowingTheFiles"/>: they may outlive what shows them, and must not keep that alive.</summary>
   internal void FollowTheFiles()
   {
      _files.Changed += LoadAllAnewOnTheUIThread;
      LoadAllAnew();
   }

   internal void StopFollowingTheFiles() => _files.Changed -= LoadAllAnewOnTheUIThread;

   void LoadAllAnewOnTheUIThread(object? sender, EventArgs e) => Dispatcher.UIThread.Post(LoadAllAnew);

   ///<summary>What is shown stays until the files are loaded.</summary>
   void LoadAllAnew()
   {
      ForgetTheFilesNoLongerIncluded();
      foreach(var file in _loaded.Values.ToList()) file.Load().SurfaceExceptions();
   }
}
