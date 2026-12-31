using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing.Edits;

///<summary>Has the fence that a <see cref="CodeBlock"/> starts with say the language of the code, where it says none.</summary>
class SayingTheLanguage
{
   readonly RenderedMarkdown _rendered;
   readonly CodeBlock _code;
   readonly int _endOfTheFence;

   internal SayingTheLanguage(RenderedMarkdown rendered, CodeBlock code)
   {
      if(code is not { Language: "", EndOfTheOpeningFence: {} endOfTheFence }) throw new ArgumentException("The code has no fence to say its language, or one that says a language already.", nameof(code));

      _rendered = rendered;
      _code = code;
      _endOfTheFence = endOfTheFence;
   }

   internal SourceChange Change(string language)
   {
      if(!CodeBlock.CanSayTheLanguage(language)) throw new ArgumentException($"A fence can't say {language} as the language of its code.", nameof(language));

      return SourceChange.Insert(_rendered, _endOfTheFence, language).WithTheCaretAt(PositionByNumbers.AtTheStartOf(_rendered.NumberOf(_code)));
   }
}
