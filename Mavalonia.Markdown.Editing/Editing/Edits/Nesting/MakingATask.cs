using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing.Edits.Nesting;

///<summary>Makes a task that isn't done of a list item, by writing an empty box before the paragraph that it starts with. The item keeps its bullet or number.</summary>
class MakingATask
{
   readonly RenderedMarkdown _rendered;
   readonly RenderedBlock _paragraph;

   ///<param name="rendered">What the item is in.</param>
   ///<param name="paragraph">The first block of the item.</param>
   internal MakingATask(RenderedMarkdown rendered, RenderedBlock paragraph)
   {
      _rendered = rendered;
      _paragraph = paragraph;
   }

   ///<summary>The ways to do it, the best first. A line right below an empty item is no part of it, but it would be a part of the text that a box is, so a blank line may have to separate them.</summary>
   internal IEnumerable<SourceChange> Ways()
   {
      var change = SourceChange.Insert(_rendered, _paragraph.Source.Start, Box);
      yield return change;
      if(_rendered.BlockAfter(_paragraph) is {} next) yield return change.FollowedBy(SourceChange.Insert(change.After, _paragraph.Source.End + Box.Length, BlankLineBefore(next)));
   }

   ///<summary>With the space that the marker of an empty item needs after it, where it has none.</summary>
   string Box => (Caret.AtTheStartOf(_paragraph, _rendered).IsRightAfterAMarker ? " " : "") + TaskParagraph.MarksOfANewOne;

   string BlankLineBefore(RenderedBlock next) => new LineBreaksInside(_rendered, _paragraph.Containers.SharedWith(next.Containers)).BlankLine;
}
