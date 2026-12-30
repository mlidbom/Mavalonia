using JetBrains.Annotations;
using Mavalonia.Markdown.CodeInclusions;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Html;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing;

///<summary>What a markdown text is rendered as, with a selection in it that a person moves.</summary>
public abstract class SelectableMarkdown
{
   ///<summary>Tells that what is rendered or selected has changed.</summary>
   public event EventHandler? Changed;

   public abstract RenderedMarkdown Rendered { get; }

   public TextSelection Selection
   {
      get;
      private protected set
      {
         field = value;
         WhenTheSelectionHasMoved();
         TellOfAChange();
      }
   }

   private protected void TellOfAChange() => Changed?.Invoke(this, EventArgs.Empty);

   ///<summary>To do what follows from where <see cref="Selection"/> is now, before <see cref="Changed"/> tells of it.</summary>
   private protected virtual void WhenTheSelectionHasMoved() {}

   internal Caret Caret => new(Rendered, Selection.Caret);

   ///<summary>The end of the selection that moves.</summary>
   public RenderedPosition CaretPosition => Caret.Position;

   internal virtual RenderedMarkdown MarkdownToCopy => Rendered;
   internal RenderedRange Selected => SelectedIn(MarkdownToCopy);

   ///<summary>The markdown of what is selected. Of a part of some code, it's that part, but of a visualization of code alone, such as a diagram, it's all of its block: that is one thing to a person, and is to be one where it's pasted too.</summary>
   public string SelectedMarkdown => Selection.IsEmpty ? "" : SelectedVisualization is {} visualization ? MarkdownOfCode.Of(visualization, Rendered) : new MarkdownOfASelection(Selected).Markdown;

   ///<summary>The visualization of code that is all that is selected. Null when anything else is.</summary>
   VisualizedCodeBlock? SelectedVisualization => SelectedAsShown is { IsInOneBlock: true, Start.Block: VisualizedCodeBlock visualization } ? visualization : null;

   ///<summary>What is selected as HTML, for programs that take rich text. Empty when it's nothing but code, which is text.</summary>
   public string SelectedHtml => Selection.IsEmpty || Selected.IsCode ? "" : HtmlOfMarkdown.Of(SelectedMarkdown, Rendered.Dialect, CodeShownFor);

   ///<summary>The code that is shown in place of the lines that are written as <paramref name="inclusion"/> is. Null where the lines themselves are shown.</summary>
   IncludedCode? CodeShownFor(CodeInclusion inclusion) => Rendered.Blocks.OfType<IncludedCodeBlock>().Select(it => it.Code).FirstOrDefault(it => it.Inclusion.Written == inclusion.Written);

   ///<summary>The text that is seen of what is selected, without markup, for programs that take plain text.<br/>
   /// Within one block, it's the chars that are selected. Across blocks, each is on lines of its own, a list's items with their markers and a table's cells separated by tabs.</summary>
   ///<remarks><see cref="TextOfASelection"/> says how in full.</remarks>
   public string SelectedText => Selection.IsEmpty ? "" : new TextOfASelection(SelectedAsShown).Text;

   ///<summary>What is selected of what is shown, which may be other text than that of <see cref="MarkdownToCopy"/>, such as labels in place of links.</summary>
   RenderedRange SelectedAsShown => SelectedIn(Rendered);

   RenderedRange SelectedIn(RenderedMarkdown rendered) => new(rendered, rendered.PositionAt(Selection.Start), rendered.PositionAt(Selection.End));

   ///<summary>Puts the caret at <paramref name="position"/>. With <paramref name="extendSelection"/>, what is selected then reaches to there.</summary>
   public void MoveTo(RenderedPosition position, bool extendSelection = false)
   {
      WhenASelectionIsMade();
      Selection = extendSelection ? Selection with { Caret = position.Offset } : TextSelection.CaretAt(position.Offset);
   }

   ///<summary>Selects what is between two offsets in the markdown. A visualization of code, such as a diagram, that any of it is in is selected as a whole.</summary>
   public void Select(TextSelection selection)
   {
      WhenASelectionIsMade();
      Selection = WhereItIsShown(selection);
   }

   ///<summary>The selection in terms of what is shown. In the source, it may start or end where there is nothing to see, such as inside an entity, or at the start of the line of a list item.</summary>
   private protected TextSelection WhereItIsShown(TextSelection selection)
   {
      var outside = OutsideTheVisualizations(selection);
      var start = Rendered.OffsetWhereTextOnItsLineCanBeTyped(outside.Start);
      return outside.WithEnds(start, outside.IsEmpty ? start : Math.Max(start, Rendered.OffsetWhereTextCanBeTyped(outside.End)));
   }

   ///<summary><paramref name="selection"/>, but with all of a visualization of code selected that an end of it is inside the code of, or, with nothing selected, with the caret before that.</summary>
   private protected TextSelection OutsideTheVisualizations(TextSelection selection)
   {
      var start = Rendered.CodeOfTheVisualizationAround(selection.Start)?.Start ?? selection.Start;
      return selection.WithEnds(start, selection.IsEmpty ? start : Rendered.CodeOfTheVisualizationAround(selection.End)?.End ?? selection.End);
   }

   ///<summary>Moves the caret by <paramref name="movement"/>. With <paramref name="extendSelection"/>, what is selected then reaches to there.</summary>
   ///<remarks>Where text is typed at the caret, a caret moved a character at a time stops on both sides of the backticks where inline code starts or ends: see <see cref="Rendering.Texts.RenderedText.CaretStopsAt"/>. A selection that is extended passes them, as nothing is shown between them.</remarks>
   public void Move(CaretMovement movement, bool extendSelection = false)
   {
      if(extendSelection || !TextIsTypedAtTheCaret)
      {
         MoveTo(movement.From(this), extendSelection);
         return;
      }

      WhenASelectionIsMade();
      Selection = TextSelection.CaretAt(movement.CaretStopFrom(this));
   }

   ///<summary>Whether text is typed where the caret is, so that which of the offsets shown at its position it is at matters: whether text typed there is code.</summary>
   private protected virtual bool TextIsTypedAtTheCaret => false;

   public void SelectAll() => Select(Rendered.Start, Rendered.End);

   ///<summary>Selects the word that <paramref name="position"/> is in, or the punctuation or white space, where there is no word.</summary>
   public void SelectTheWordAt(RenderedPosition position)
   {
      var text = position.Block.Text;
      var end = position.IsAtTheEndOfItsBlock ? position.Index : text.Boundaries.EndOfWordWithoutSpacesAfter(position.Index);
      var start = text.StartOfCharsWithTheSameSourceAs(text.Boundaries.StartOfWordBefore(end));

      Select(position with { Index = start }, position with { Index = end });
   }

   ///<summary>Selects all of the block that <paramref name="position"/> is in.</summary>
   [PublicAPI]
   public void SelectTheBlockAt(RenderedPosition position) => Select(RenderedPosition.AtTheStartOf(position.Block), RenderedPosition.AtTheEndOf(position.Block));

   void Select(RenderedPosition start, RenderedPosition end)
   {
      WhenASelectionIsMade();
      Selection = new TextSelection(start.Offset, end.Offset);
   }

   private protected virtual void WhenASelectionIsMade() {}
}
