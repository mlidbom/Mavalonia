using Mavalonia.Markdown.CodeInclusions;

namespace Mavalonia.Markdown.Controls.Rendered.CodeInclusions;

///<summary>A file that a <see cref="RenderedMarkdownView"/> shows code from. Used on the UI thread only.</summary>
///<param name="path">Where it is, as the markdown says it.</param>
///<param name="files">What has its text.</param>
///<param name="whenOther">Done each time that the file has been loaded with another text than before.</param>
sealed class LoadedFile(string path, ICodeFiles files, Action whenOther)
{
   bool _isLoaded;

   ///<summary>Null while it isn't loaded, and when there is no such file to show.</summary>
   string? _text;

   CodeFile? _code;

   ///<summary>What has been found in it, by the line that includes it.</summary>
   readonly Dictionary<string, IncludedCode> _found = [];

   int _countOfLoads;

   ///<summary>Null while the file isn't loaded yet.</summary>
   internal IncludedCode? CodeOf(CodeInclusion inclusion)
   {
      if(!_isLoaded) return null;

      if(!_found.TryGetValue(inclusion.Written, out var code)) _found[inclusion.Written] = code = IncludedCode.Of(inclusion, _code);
      return code;
   }

   ///<summary>Loads it, also when it is loaded already, as it may have changed.</summary>
   internal async Task Load()
   {
      var load = ++_countOfLoads;
      await Task.Yield(); // It's asked for while what is shown is being laid out.
      var text = await files.TextOf(path);

      var hasBeenAskedForAgain = _countOfLoads != load;
      if(hasBeenAskedForAgain || (_isLoaded && text == _text)) return;

      (_isLoaded, _text, _code) = (true, text, text is null ? null : new CodeFile(text));
      _found.Clear();
      whenOther();
   }
}
