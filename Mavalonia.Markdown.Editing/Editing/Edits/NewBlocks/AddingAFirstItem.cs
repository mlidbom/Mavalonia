using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Looks;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;

namespace Mavalonia.Markdown.Editing.Edits.NewBlocks;

///<summary>Adds an empty first item to the list that a list item has right after its text: what the Enter key does at the end of that text. Before a task, it's a new task.</summary>
///<remarks>Right under text, markdown takes the marker of an empty item for a part of the text, or for the underline of a heading. So a blank line is written between them where there is none.</remarks>
class AddingAFirstItem
{
   readonly RenderedMarkdown _rendered;
   readonly RenderedBlock _text;
   readonly ListItem _firstItem;
   readonly bool _addsATask;

   AddingAFirstItem(RenderedMarkdown rendered, RenderedBlock text, ListItem firstItem, bool addsATask)
   {
      _rendered = rendered;
      _text = text;
      _firstItem = firstItem;
      _addsATask = addsATask;
   }

   ///<summary>Null when <paramref name="caret"/> isn't at the end of the text of a list item, right before a list inside that item.</summary>
   internal static AddingAFirstItem? At(Caret caret)
   {
      var (rendered, text) = (caret.Rendered, caret.Block);
      if(!caret.IsAtTheEndOfItsBlock || text.Containers.Innermost is not ListItem item || !rendered.IsTheFirstBlockInside(item, text)) return null;

      return rendered.BlockAfter(text) is {} next && next.IsInside(item) && next.Containers.OutermostFirst.ElementAtOrDefault(text.Containers.Count) is ListItem firstItem
                ? new AddingAFirstItem(rendered, text, firstItem, addsATask: next is TaskParagraph && next.Containers.Innermost == firstItem)
                : null;
   }

   string Source => _rendered.Source;
   ListItem NewItem => field ??= _firstItem.NewItemBefore();

   internal SourceChange Change()
   {
      var expectedLooks = ExpectedLooks.OfReplacing(_rendered, _text, _text, BlockLooks.Of(_text, FormattedText.Of(_rendered, _text)[..LengthWithoutAnEmptyLastLine]), LooksOfTheNewItem);
      var insertion = SourceChange.Insert(_rendered, StartOfTheList, LineOfTheNewItem + Source.LineBreak);
      var change = expectedLooks.AreThoseOf(insertion.After) ? insertion : AddAfterASingleBlankLine();

      return change.WithTheCaretAt(PositionByNumbers.AtTheStartOf(_rendered.NumberOf(_text) + 1));
   }

   BlockContainers ContainersOfTheNewItem => _text.Containers.Inside(NewItem);
   BlockLooks LooksOfTheNewItem => _addsATask ? BlockLooks.OfANewTask(ContainersOfTheNewItem, FormattedText.Empty) : BlockLooks.OfAParagraph(ContainersOfTheNewItem, FormattedText.Empty);

   SourceChange AddAfterASingleBlankLine()
   {
      var endOfTheText = LengthWithoutAnEmptyLastLine == _text.Text.Length ? _text.Source.End : _text.Text.EndOfSourceUpTo(LengthWithoutAnEmptyLastLine);
      return SourceChange.Replace(_rendered, new SourceRange(endOfTheText, StartOfTheList), new LineBreaksInside(_rendered, _text.Containers).BlankLine + Source.LineBreak + LineOfTheNewItem + Source.LineBreak);
   }

   ///<summary>As at the end of any other block, the Enter key replaces a line break that was made there.</summary>
   int LengthWithoutAnEmptyLastLine => _text.Text.SkipLineBreaksBefore(_text.Text.Length);

   ///<summary>As far in as the item that was the first, however far that is, so that the two are in the same list.</summary>
   string LineOfTheNewItem => Source[StartOfTheList..StartOfTheTextOn(StartOfTheList)] + NewItem.PrefixOfItsFirstLine + (_addsATask ? TaskParagraph.MarksOfANewOne : "");

   ///<summary>The start of the first line after the text that isn't blank.</summary>
   int StartOfTheList => Source.StartsOfLinesFrom(Source.StartOfLineAfter(_text.Source.End)!.Value).First(it => StartOfTheTextOn(it) < Source.EndOfLineAt(it));

   int StartOfTheTextOn(int startOfLine) => Source.SkipSpaces(_text.Containers.EndOfTheirPrefixes(Source, startOfLine));
}
