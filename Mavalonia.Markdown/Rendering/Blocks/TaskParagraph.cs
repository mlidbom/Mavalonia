using JetBrains.Annotations;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Rendering.Blocks;

///<summary>The first paragraph of a list item that is a task, such as <c>- [ ] a</c>, where a person writes. Its box isn't in its <see cref="RenderedBlock.Text"/>, so that no caret can be before it, and no edit of the text changes it.</summary>
///<remarks>Where markdown is only read, the box is the first char of the text of a <see cref="Paragraph"/> instead: see <see cref="BoxOfATask"/>.</remarks>
public class TaskParagraph : Paragraph
{
   ///<summary>What a new task, which isn't done, is written with before its text.</summary>
   internal const string MarksOfANewOne = "[ ] ";

   internal TaskParagraph(BlockContainers containers, RenderedText text, SourceRange source, bool isTicked) : base(containers, text, source) => IsTicked = isTicked;

   ///<summary>Whether the task is done.</summary>
   [PublicAPI]
   public bool IsTicked { get; }

   ///<summary>The box, as the char that it's shown as where there is only text.</summary>
   internal char Box => BoxOfATask.Of(IsTicked);

   ///<summary>What the box is written as, with the spaces between it and the text.</summary>
   internal SourceRange Marks => new(Source.Start, Text.Source.Start);

   internal override Paragraph With(RenderedText text) => new TaskParagraph(Containers, text, Source with { End = text.Source.End }, IsTicked);

   internal override bool IsTheSameKindAs(RenderedBlock other) => other is TaskParagraph task && task.IsTicked == IsTicked;
}
