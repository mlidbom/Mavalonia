using AvaloniaEdit.Document;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing;

///<summary>A block of code that a person has just made by typing its fence, which doesn't say the language of the code yet. It's found again after edits of the document, whoever makes them.</summary>
class TypedCodeBlock
{
   readonly RenderedEditor _editor;

   ///<summary>Gone once the fence is.</summary>
   readonly TextAnchor _endOfTheFence;

   internal TypedCodeBlock(RenderedEditor editor, CodeBlock made)
   {
      _editor = editor;
      _endOfTheFence = editor.Document.CreateAnchor(made.EndOfTheOpeningFence!.Value);
      _endOfTheFence.MovementType = AnchorMovementType.BeforeInsertion;
   }

   ///<summary>The block as it's rendered now. Null once it's gone, or its fence says a language, such as after an edit in another editor of the document.</summary>
   CodeBlock? BlockToSayTheLanguageOf => _endOfTheFence.IsDeleted ? null : _editor.Rendered.Blocks.OfType<CodeBlock>().FirstOrDefault(it => it.Language.Length == 0 && it.EndOfTheOpeningFence == _endOfTheFence.Offset);

   ///<summary>Whether the block is still there, and its fence says no language.</summary>
   internal bool HasNoLanguage => BlockToSayTheLanguageOf is not null;

   ///<summary>Where the code starts, for a caret to be drawn there. Only while it <see cref="HasNoLanguage"/>.</summary>
   internal Caret StartOfTheCode => new(_editor.Rendered, BlockToSayTheLanguageOf!.Text.Source.Start);

   ///<summary>Has the fence say <paramref name="language"/>, and puts the caret at the start of the code. Only while it <see cref="HasNoLanguage"/>.</summary>
   internal void SayTheLanguage(string language) => _editor.SayTheLanguage(BlockToSayTheLanguageOf!, language);
}
