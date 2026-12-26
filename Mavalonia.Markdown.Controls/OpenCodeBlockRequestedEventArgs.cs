using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls;

///<summary>Tells that a person has clicked Open on a code block of a <see cref="MarkdownView"/>, or a diagram that is drawn smaller than it is, in that or in a <see cref="MarkdownEditor"/>.</summary>
public class OpenCodeBlockRequestedEventArgs : EventArgs
{
   internal OpenCodeBlockRequestedEventArgs(CodeBlock codeBlock) => CodeBlock = codeBlock;

   ///<summary>The code block as the markdown has it, before any link labels: its original <see cref="RenderedBlock.Text"/> and its <see cref="CodeBlock.Language"/>.</summary>
   public CodeBlock CodeBlock { get; }
}
