using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Editing.Edits.Nesting;

///<summary>
/// Makes each paragraph of a range, such as what is selected or where the caret is, a task: an item of a list gets a box, and any other becomes an item of a bulleted list with one.<br/>
/// When each of them is a task already, it takes them out of their lists instead, as <see cref="TogglingAList"/> does.
///</summary>
///<remarks>
/// There is no <see cref="ListKind"/> for tasks: a list has bullets or numbers whether its items are tasks or not, and each item is one or isn't, whatever the others are.<br/>
/// A heading stays as it is, as markdown has no box before one.
///</remarks>
class TogglingATaskList
{
   readonly RenderedMarkdown _rendered;
   readonly IReadOnlyList<Paragraph> _paragraphs;

   internal TogglingATaskList(RenderedRange range)
   {
      _rendered = range.Rendered;
      _paragraphs = [..range.Blocks.OfType<Paragraph>()];
   }

   ///<summary>Whether the range has a paragraph to make a task.</summary>
   internal bool IsPossible => _paragraphs.Count > 0;

   ///<summary>Whether each paragraph of the range is a task already, so that they are taken out of their lists.</summary>
   internal bool TakesThemOutOfTheirLists => IsPossible && _paragraphs.All(it => it is TaskParagraph);

   ///<summary>The changes to make, one after the other: each is made to what is rendered after the one before it. The paragraphs keep their numbers.</summary>
   internal IEnumerable<Func<RenderedMarkdown, SourceChange?>> Changes()
   {
      IReadOnlyList<Func<RenderedBlock, RenderedMarkdown, SourceChange?>> changesOfEach = TakesThemOutOfTheirLists ? [TakeOutOfItsList] : [MakeAnItem, GiveABox];

      return _paragraphs.Select(_rendered.NumberOf)
                        .SelectMany(_ => changesOfEach, (number, change) => (Func<RenderedMarkdown, SourceChange?>)(rendered => change(rendered.Blocks[number], rendered)));
   }

   static SourceChange TakeOutOfItsList(RenderedBlock task, RenderedMarkdown rendered) => LeavingAContainer.Of(task, rendered).Change();

   ///<summary>Null when it's an item already, which keeps its bullet or number.</summary>
   static SourceChange? MakeAnItem(RenderedBlock paragraph, RenderedMarkdown rendered) => rendered.StartsAListItem(paragraph) ? null : new MakingAListItem(rendered, paragraph, ListKind.Bulleted).Change();

   ///<summary>Null when it has one already, which keeps its tick. So has a paragraph whose text started with what is a box in a list item.</summary>
   static SourceChange? GiveABox(RenderedBlock item, RenderedMarkdown rendered) =>
      item is TaskParagraph ? null : SourceChange.Insert(rendered, item.Source.Start, (Caret.AtTheStartOf(item, rendered).IsRightAfterAMarker ? " " : "") + TaskParagraph.MarksOfANewOne);
}
