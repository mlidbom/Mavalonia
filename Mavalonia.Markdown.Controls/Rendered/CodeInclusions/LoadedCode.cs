using Avalonia.Threading;
using Mavalonia.Markdown.CodeInclusions;

namespace Mavalonia.Markdown.Controls.Rendered.CodeInclusions;

///<summary>The code that a <see cref="RenderedMarkdownView"/> shows from files, as far as it is loaded. Each file is loaded when code in it is first asked for. Used on the UI thread only.</summary>
sealed class LoadedCode
{
   readonly ICodeFiles _files;
   readonly Action _whenOther;

   ///<summary>The text of each file that is loaded, by its path as the markdown says it. Null when there is none to show.</summary>
   readonly Dictionary<string, string?> _texts = [];

   ///<summary>How many times each file has been asked for, by its path.</summary>
   readonly Dictionary<string, int> _loads = [];

   ///<summary>What has been found in the files, by the line that includes it.</summary>
   readonly Dictionary<string, IncludedCode> _found = [];

   ///<param name="files">Where the code is.</param>
   ///<param name="whenOther">Done each time that there is other code to show than before.</param>
   internal LoadedCode(ICodeFiles files, Action whenOther)
   {
      _files = files;
      _whenOther = whenOther;
   }

   ///<summary>Null while it isn't loaded yet.</summary>
   internal IncludedCode? Of(CodeInclusion inclusion)
   {
      if(_found.TryGetValue(inclusion.Written, out var found)) return found;
      if(_texts.TryGetValue(inclusion.Path, out var text)) return _found[inclusion.Written] = IncludedCode.Of(inclusion, text);

      if(!_loads.ContainsKey(inclusion.Path)) Load(inclusion.Path).SurfaceExceptions();
      return null;
   }

   async Task Load(string path)
   {
      var load = _loads[path] = _loads.GetValueOrDefault(path) + 1;
      await Task.Yield(); // It's asked for while what is shown is being laid out.
      var text = await _files.TextOf(path);

      var hasBeenAskedForAgain = _loads[path] != load;
      var isAsItWas = _texts.TryGetValue(path, out var before) && before == text;
      if(hasBeenAskedForAgain || isAsItWas) return;

      _texts[path] = text;
      _found.Clear();
      _whenOther();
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
      foreach(var path in _loads.Keys.ToList()) Load(path).SurfaceExceptions();
   }
}
