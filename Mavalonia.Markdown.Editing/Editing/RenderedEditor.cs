using System.Collections.Immutable;
using AvaloniaEdit.Document;
using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Edits;
using Mavalonia.Markdown.Editing.Edits.Deletion;
using Mavalonia.Markdown.Editing.Edits.Nesting;
using Mavalonia.Markdown.Editing.Edits.NewBlocks;
using Mavalonia.Markdown.Editing.Tables;
using Mavalonia.Markdown.Editing.Writing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;
using Mavalonia.Markdown.SpellChecking;
using Mavalonia.Markdown.Writing;

namespace Mavalonia.Markdown.Editing;

///<summary>Edits a markdown document as it is rendered: what a person does is said in terms of what they see, and changes the markdown text.</summary>
public sealed class RenderedEditor : SelectableMarkdown, IDisposable
{
   readonly RenderedDocument _document;
   readonly UndoSteps _undoSteps;
   readonly HardLineBreaks _hardLineBreaks = new();
   readonly EscapesOfTypedText _escapesOfTypedText;
   readonly BlankLinesBeforeEmptyItems _blankLinesBeforeEmptyItems;
   readonly ObjectsBeingWritten _objectsBeingWritten;
   readonly VisualizationsBeingWritten _visualizationsBeingWritten;

   ///<summary>The formatting of the next text typed, when it isn't that of the markup where the caret is.</summary>
   TextFormatting? _formattingToType;

   ///<summary>Whether an edit is being made, of which several changes may be left to make.</summary>
   bool _isEditing;

   public RenderedEditor(TextDocument document, TextSelection selection) : this(document, selection, MarkdownDialect.ForEditing) {}

   ///<param name="document">The markdown.</param>
   ///<param name="selection">What is selected at first.</param>
   ///<param name="dialect"><see cref="MarkdownDialect.ForEditing"/>, with or without front matter, and with the images that are loaded, the links that the application draws, the diagrams that can be drawn and the diffs that are shown side by side.</param>
   internal RenderedEditor(TextDocument document, TextSelection selection, MarkdownDialect dialect)
   {
      _document = new RenderedDocument(document, dialect);
      _undoSteps = new UndoSteps(document);
      _escapesOfTypedText = new EscapesOfTypedText(document);
      _blankLinesBeforeEmptyItems = new BlankLinesBeforeEmptyItems(document);
      _objectsBeingWritten = new ObjectsBeingWritten(_document);
      _visualizationsBeingWritten = new VisualizationsBeingWritten(_document);
      Tables = new TableEditor(this, make: change => AsOneUndo(() => Make(change)));
      Selection = WhereItIsShown(selection);
      _document.ChangedByOthers += FollowTheChange;
   }

   public TextDocument Document => _document.Document;

   public void Dispose() => _document.Dispose();

   public override RenderedMarkdown Rendered => _document.Rendered;

   ///<summary>Edits the rows and columns of the tables in the document.</summary>
   public TableEditor Tables { get; }

   ///<summary>The formatting that text typed now gets.</summary>
   TextFormatting FormattingToType => _formattingToType ?? FormattingOfTheSelection;

   TextFormatting FormattingOfTheSelection => Selection.IsEmpty ? Caret.Formatting : FormattingOfWhatIsSelected;

   ///<summary>Text typed over an object or a visualization of code is text.</summary>
   TextFormatting FormattingOfWhatIsSelected => Selected.Start is { Block: not VisualizedCodeBlock, CharAfter.Formatting: var formatting } ? formatting with { InlineObject = null } : TextFormatting.None;

   ///<summary>Tells that <see cref="Rendered"/> is another though <see cref="Document"/> is as it was: an image is shown where its markup was, a link is drawn where its text was, or a diagram or the sides of a diff are shown where the code was, or the other way around.</summary>
   internal event Action? ShownOtherwise
   {
      add
      {
         _objectsBeingWritten.ShownOtherwise += value;
         _visualizationsBeingWritten.ShownOtherwise += value;
      }
      remove
      {
         _objectsBeingWritten.ShownOtherwise -= value;
         _visualizationsBeingWritten.ShownOtherwise -= value;
      }
   }

   ///<inheritdoc cref="ObjectsBeingWritten.OtherImagesToLoad"/>
   internal IEnumerable<InlineImage> ImagesToLoad => _objectsBeingWritten.OtherImagesToLoad(Selection);

   ///<summary>Shows the images whose <see cref="InlineImage.Source"/> is one of <paramref name="loaded"/>, each once its markup isn't being written. The others are shown as their markup.</summary>
   internal void ShowImages(ImmutableHashSet<string> loaded)
   {
      _objectsBeingWritten.LoadedImages = loaded;
      ShowTheObjectsThatAreNotBeingWritten();
   }

   ///<summary>Has the application draw the links whose <see cref="Link.Target"/> is one of <paramref name="drawn"/>, each once its markup isn't being written. The others are shown as their text.</summary>
   internal void ShowDrawnLinks(ImmutableHashSet<string> drawn)
   {
      _objectsBeingWritten.DrawnLinks = drawn;
      ShowTheObjectsThatAreNotBeingWritten();
   }

   ///<summary>While an edit is made, they're shown once all of it is: see <see cref="AsOneEdit{TResult}"/>.</summary>
   void ShowTheObjectsThatAreNotBeingWritten()
   {
      if(!_isEditing && _objectsBeingWritten.ShowTheOthers(Selection)) Selection = WhereItIsShown(Selection);
   }

   ///<summary>Shows the code that is one of <paramref name="drawable"/>, the descriptions that a diagram can be drawn of, as that diagram, once a person isn't writing it. Other code is shown as it is.</summary>
   internal void ShowDiagrams(ImmutableHashSet<string> drawable)
   {
      _visualizationsBeingWritten.DrawableDiagrams = drawable;
      if(!_isEditing && _visualizationsBeingWritten.ShowTheOthers(Selection)) Selection = OutsideTheVisualizations(Selection);
   }

   ///<inheritdoc cref="VisualizationsBeingWritten.ShowDiffs"/>
   internal void ShowDiffs(bool areSideBySide)
   {
      if(_visualizationsBeingWritten.ShowDiffs(areSideBySide)) Selection = OutsideTheVisualizations(Selection);
   }

   ///<inheritdoc cref="VisualizationsBeingWritten.ShowDiff"/>
   internal void ShowDiff(CodeBlock diff, bool isSideBySide)
   {
      _visualizationsBeingWritten.ShowDiff(diff, isSideBySide);
      Selection = OutsideTheVisualizations(Selection);
   }

   ///<summary>Shows each image, drawn link and visualization of code that isn't being written.</summary>
   ///<returns>Whether anything is shown otherwise than before.</returns>
   bool ShowWhatIsNotBeingWritten() => _objectsBeingWritten.ShowTheOthers(Selection) | _visualizationsBeingWritten.ShowTheOthers(Selection);

   ///<summary>Goes on after the source was edited, with <paramref name="selection"/> as what is selected. An image, a drawn link or a visualization of code is shown also when that is in its markup or code, as soon as it's loaded or drawn: that was written there, and not here.</summary>
   internal void GoOnFromTheSource(TextSelection selection)
   {
      StopTyping();
      _objectsBeingWritten.CaretPutBy = CaretPutBy.Others;
      _objectsBeingWritten.ShowTheOthers(selection);
      _visualizationsBeingWritten.EndTheWriting();
      Selection = WhereItIsShown(selection);
   }

   ///<remarks>A change that somebody else makes can leave an end of what is selected inside code that is shown as its visualization.</remarks>
   private protected override void WhenTheSelectionHasMoved()
   {
      if(_isEditing) return;

      ShowWhatIsNotBeingWritten();
      if(!IsOutsideTheVisualizations(Selection)) Selection = OutsideTheVisualizations(Selection);
   }

   bool IsOutsideTheVisualizations(TextSelection selection) => OutsideTheVisualizations(selection) == selection;

   ///<summary>
   /// Makes <paramref name="edit"/>, which may be of several changes, and be a part of another edit.<br/>
   /// Until all of it is made, no object is shown where it was shown as it's written since the caret has left its markup, nor the other way around, and no visualization in place of its code: an edit says where its changes go by the numbers of the chars that are shown.
   ///</summary>
   TResult AsOneEdit<TResult>(Func<TResult> edit)
   {
      if(_isEditing) return edit();

      _objectsBeingWritten.CaretPutBy = CaretPutBy.AnEdit;
      _visualizationsBeingWritten.IsTypedAtTheCaret = true;
      _isEditing = true;
      try
      {
         return edit();
      }
      finally
      {
         _isEditing = false;
         if(ShowWhatIsNotBeingWritten() || !IsOutsideTheVisualizations(Selection)) Selection = OutsideTheVisualizations(Selection); // What is undone or pasted in code that is shown as its visualization leaves the caret in it.
      }
   }

   ///<inheritdoc cref="AsOneEdit{TResult}"/>
   void AsOneEdit(Action edit) => AsOneEdit(() =>
   {
      edit();
      return true;
   });

   ///<summary>Tells that a person has just made a block of code by typing its fence. The fence doesn't say the language of the code yet: see <see cref="SayTheLanguage"/>.</summary>
   internal event Action<TypedCodeBlock>? CodeBlockTyped;

   public void Type(string text)
   {
      var formatting = FormattingToType;
      var makesACodeBlock = false;

      AsOneEdit(() => _undoSteps.AsPartOfTyping(() =>
      {
         var (target, typed) = _escapesOfTypedText.JoinWithTheBackslashBeforeIt(PrepareToInsertText(), text);
         var typing = new Typing(target, formatting);
         makesACodeBlock = typing.MakesACodeBlock(typed);
         Make(_escapesOfTypedText.RemoveFromNewCode(Rendered, WorkOut(target, (part, it) => new Typing(it, part.FormattingOf(formatting)).Of(typed))));
         _escapesOfTypedText.Find(target, typed, Caret);
      }));

      _formattingToType = formatting != Caret.Formatting && IsShownAsTyped() ? formatting : null;
      if(makesACodeBlock && Caret.Block is CodeBlock made) CodeBlockTyped?.Invoke(new TypedCodeBlock(this, made));

      bool IsShownAsTyped() => Caret.TextBeforeIt.EndsWith(text, StringComparison.Ordinal);
   }

   ///<summary>Has the fence of <paramref name="code"/> say <paramref name="language"/>, and puts the caret at the start of the code. It's undone apart from the typing that made the block.</summary>
   internal void SayTheLanguage(CodeBlock code, string language) => AsOneUndo(() => Make(new SayingTheLanguage(Rendered, code).Change(language)));

   ///<summary>Puts <paramref name="code"/> in place of all the code in <paramref name="block"/>, one of the blocks that are <see cref="Rendered"/> now. What is selected stays selected.</summary>
   internal void ReplaceCode(CodeBlock block, string code) => AsOneUndo(() =>
   {
      var replacing = new ReplacingCode(Rendered, block, code);
      var selection = replacing.Move(Selection);
      Make(replacing.Change);
      _visualizationsBeingWritten.EndTheWriting();
      Selection = selection;
   });

   ///<summary>Puts <paramref name="correction"/> in place of <paramref name="word"/>, one of the words of what is <see cref="Rendered"/> now, and the caret after it. The letters that are right already keep their formatting, and the others get that of those that they replace.</summary>
   internal void Correct(CheckableWord word, string correction) => AsOneUndo(() =>
   {
      var (block, start) = (word.Part.Block, word.Part.Start);
      var blockNumber = Rendered.NumberOf(block);
      var difference = new WordDifference(word.Text, correction);

      Selection = new TextSelection(block.Text.OffsetAt(start + difference.Start), block.Text.OffsetAt(start + difference.End));
      if(difference.NewText.Length == 0) DeleteTheSelection();
      else ReplaceSelection(difference.NewText);
      PutTheCaretAt(Rendered.PositionNearestTo(new PositionByNumbers(blockNumber, start + correction.Length)).Offset);
   });

   void ReplaceSelection(string text)
   {
      var formatting = FormattingToType;
      Make(WorkOut(PrepareToInsertText(), (part, target) => new Typing(target, part.FormattingOf(formatting)).Of(text)));
   }

   ///<summary>Starts a new block, such as a paragraph or a list item, where the caret is.</summary>
   public void StartNewBlock() => Edit(caret => new StartingANewBlock(caret).Change());

   ///<summary>Breaks the line inside the block.</summary>
   public void BreakLine() => AsOneUndo(() =>
   {
      DeleteTheSelection();
      var change = WorkOut(caret => new BreakingTheLine(caret).Change());
      Make(change, lineBreak: ParagraphLineBreak.FindBefore(change.After, change.Caret));
   });

   ///<summary>Whether the caret is in a list item that can be made an item of a list inside the one before it.</summary>
   public bool CanIndent => IndentingAListItem.At(Caret) is not null;

   ///<summary>Makes the list item that the caret is in an item of a list inside the one before it.</summary>
   public void Indent() => AsOneUndo(() => Make(WorkOut(caret => IndentingAListItem.At(caret)!.Change())));

   ///<summary>Whether the caret is in a list item that can be taken out of its list.</summary>
   public bool CanOutdent => Caret.Block is Paragraph or Heading && Caret.Block.Containers.Innermost is ListItem;

   ///<summary>Takes the list item that the caret is in out of its list, into the list that that is in, if any.</summary>
   public void Outdent() => AsOneUndo(() => Make(WorkOut(caret => new LeavingAContainer(caret).Change())));

   ///<summary>Goes from a cell of a table to the next. From the last, that is in a row that is added.</summary>
   public void GoToTheNextCell()
   {
      if(Caret.Block is TableCell { Table: var table } cell && cell == table.LastCell) Tables.InsertRows(table, table.RowCount);
      else Move(CaretMovement.ToTheBlockAfter);
   }

   public void DeleteCharacterBefore() => DeleteBackwards(it => it.TheCharacterBefore());
   public void DeleteCharacterAfter() => DeleteForwards(it => it.TheCharacterAfter());
   public void DeleteWordBefore() => DeleteBackwards(it => it.TheWordBefore());
   public void DeleteWordAfter() => DeleteForwards(it => it.TheWordAfter());

   ///<summary>A visualization of code before the caret, such as a diagram, is only selected, so that it takes another key to delete all of the code.</summary>
   void DeleteBackwards(Func<Deleting, SourceChange> delete)
   {
      if(Selection.IsEmpty && Caret is { Block: VisualizedCodeBlock, IsAtTheStartOfItsBlock: false }) SelectTheBlockAt(CaretPosition);
      else DeleteTheSelectionOr(delete);
   }

   ///<inheritdoc cref="DeleteBackwards"/>
   void DeleteForwards(Func<Deleting, SourceChange> delete)
   {
      if(Selection.IsEmpty && Caret is { Block: VisualizedCodeBlock, IsAtTheEndOfItsBlock: false }) SelectTheBlockAt(CaretPosition);
      else DeleteTheSelectionOr(delete);
   }

   ///<summary>Puts markdown, which may be of several blocks, in place of the selection.</summary>
   ///<returns>The stretch of the markdown afterwards that the paste wrote. It may hold markup around what is pasted that is written anew, such as where bold text is split by a list.</returns>
   public SourceRange Paste(string markdown) => PasteBy(it => it.Of(markdown));

   ///<summary>Puts text that isn't markdown in place of the selection, so that it shows as it is: what would be markup in it is escaped, as little as possible.</summary>
   ///<returns>The stretch of the markdown afterwards that the paste wrote.</returns>
   internal SourceRange PasteText(string text) => PasteBy(it => it.OfText(text));

   SourceRange PasteBy(Func<Pasting, SourceChange> paste) => AsOneUndo(() =>
   {
      _visualizationsBeingWritten.IsTypedAtTheCaret = false;
      return Make(WorkOut(PrepareToInsertText(), (_, target) => paste(new Pasting(target))));
   });

   ///<summary>Puts a quote of markdown in place of the selection, and the caret in a paragraph after it.</summary>
   ///<returns>The stretch of the markdown afterwards that the quote wrote.</returns>
   public SourceRange Quote(string markdown) => AddBlocks(MarkdownOfAQuote.Of(markdown), it => it.WithTheCaretAfterThem());

   ///<summary>Puts the diagram that <paramref name="code"/> describes in place of the selection, in a block of its own, and the caret beside it. What is typed there goes in a paragraph after it.</summary>
   internal void AddDiagram(string code) => AsOneUndo(() =>
   {
      _visualizationsBeingWritten.IsTypedAtTheCaret = false;
      return AddBlocks(string.Join('\n', MarkdownOfCode.Lines(code, CodeBlock.LanguageOfDiagrams)), it => it.WithTheCaretAtTheirEnd());
   });

   ///<summary>Puts an empty table in place of the selection, in a block of its own, and the caret in its first cell.</summary>
   ///<param name="columnCount">How many columns it has: one at least.</param>
   ///<param name="rowCount">How many rows it has, with the header: one at least.</param>
   public void AddTable(int columnCount, int rowCount) => AddBlocks(MarkdownOfATable.CreateEmpty(columnCount, rowCount), it => it.WithCaretInFirstCell());

   SourceRange AddBlocks(string markdown, Func<InsertingBlocks, SourceChange> insert) => AsOneUndo(() =>
   {
      DeleteTheSelection();
      SeparateTheCaretFromTheMarkerBeforeIt();
      if(!new AddingBlocks(Caret).IsPossible) Make(WorkOut(caret => new AddingBlocks(caret).GoToWhereItIsPossible()));
      return Make(WorkOut(caret => insert(new AddingBlocks(caret).Of(markdown))));
   });

   ///<summary>Formats the selected text, or takes the format away when all of it has it. With nothing selected, it's the text typed next that gets or loses the format.</summary>
   public void Toggle(TextFormats format)
   {
      if(Selection.IsEmpty)
         _formattingToType = FormattingToType.WithToggled(format);
      else
         ToggleForTheSelection(format);
   }

   void ToggleForTheSelection(TextFormats format) => MakeAllKeepingTheSelection(new TogglingAFormat(Selected, format).Changes());

   ///<summary>Whether the text typed next has <paramref name="format"/>, or, with text selected, all of that does: <see cref="Toggle"/> then takes the format away.</summary>
   internal bool Has(TextFormats format) => Selection.IsEmpty ? FormattingToType.Has(format) : new TogglingAFormat(Selected, format).TakesTheFormatAway;

   ///<summary>
   /// Makes each paragraph and heading that is selected, or that the caret is in, an item of a list of <paramref name="kind"/>.
   /// When each of them is one already, it takes them out of their lists instead.
   ///</summary>
   ///<remarks>An item of a list of the other kind turns its whole list into one of <paramref name="kind"/>.</remarks>
   public void ToggleList(ListKind kind) => MakeAllKeepingTheSelection(new TogglingAList(Selected, kind).Changes());

   ///<summary>Whether a paragraph or heading is selected, or the caret is in one, for <see cref="ToggleList"/> to make an item.</summary>
   internal bool CanToggleAList => new TogglingAList(Selected, ListKind.Bulleted).IsPossible;

   ///<summary>Whether each paragraph and heading that is selected, or that the caret is in, is an item of a list of <paramref name="kind"/>: <see cref="ToggleList"/> then takes them out of their lists.</summary>
   internal bool IsInAList(ListKind kind) => new TogglingAList(Selected, kind).TakesThemOutOfTheirLists;

   ///<summary>
   /// Makes each paragraph that is selected, or that the caret is in, a task that isn't done: an item of a list gets a box and keeps its bullet or number, and any other becomes an item of a bulleted list with one.<br/>
   /// Those that are tasks already stay as they are, ticked or not. When all of them are, it takes them out of their lists instead, as <see cref="ToggleList"/> does.
   ///</summary>
   ///<remarks>A heading stays as it is, as markdown has no box before one.</remarks>
   public void ToggleTaskList() => MakeAllKeepingTheSelection(new TogglingATaskList(Selected).Changes());

   ///<summary>Whether a paragraph is selected, or the caret is in one, for <see cref="ToggleTaskList"/> to make a task.</summary>
   internal bool CanToggleATaskList => new TogglingATaskList(Selected).IsPossible;

   ///<summary>Whether each paragraph that is selected, or that the caret is in, is a task: <see cref="ToggleTaskList"/> then takes them out of their lists.</summary>
   internal bool IsInATaskList => new TogglingATaskList(Selected).TakesThemOutOfTheirLists;

   ///<summary>Makes <paramref name="changes"/> as one undo, and selects the same as before in what is rendered afterwards: from and to the same chars of the same blocks.</summary>
   void MakeAllKeepingTheSelection(IEnumerable<Func<RenderedMarkdown, SourceChange?>> changes) => AsOneEdit(() =>
   {
      var selected = Selected.ByNumbers;
      AsOneUndo(() => MakeAll(changes));

      var selectedAfterwards = selected.In(Rendered);
      Selection = new TextSelection(selectedAfterwards.Start.Offset, selectedAfterwards.End.Offset);
   });

   ///<summary>The task that the caret is in, also in a later paragraph of it. Null when it's in none.</summary>
   internal TaskParagraph? TaskAtTheCaret => Rendered.TaskAround(Caret.Block);

   ///<summary>Ticks the box of <paramref name="task"/>, or takes the tick away. What is selected stays selected.</summary>
   ///<exception cref="ArgumentException"><paramref name="task"/> isn't one of the blocks that are <see cref="Rendered"/> now.</exception>
   public void ToggleTask(TaskParagraph task)
   {
      if(!Rendered.Blocks.Contains(task)) throw new ArgumentException("It isn't one of the blocks that are rendered now.", nameof(task));

      AsOneUndo(() =>
      {
         var selection = Selection; // A box is as long with a tick as without.
         Make(new TogglingATask(task).Change(Rendered));
         Selection = selection;
      });
   }

   public void Undo() => Revert(Document.UndoStack.Undo);
   public void Redo() => Revert(Document.UndoStack.Redo);

   //bug: The caret goes after the text that is changed, also when that is a line across the page, where the next letter makes text of that line: after undoing Backspace in "a\n\n---\n\n‸", and after redoing a "---" that was typed
   //   before an empty paragraph that was there. GoingPastAThematicBreak, which puts the caret after such a line as it's typed, would have to be used here too, or the caret go back to where it was before the change that is undone.
   void Revert(Action revert) => AsOneEdit(() =>
   {
      StopTyping();
      _visualizationsBeingWritten.IsTypedAtTheCaret = false;
      var isTheCaretAfterAChange = false;
      Document.Changed += PutTheCaretAfterTheChange;
      revert();
      Document.Changed -= PutTheCaretAfterTheChange;
      _objectsBeingWritten.ShowTheOthers(Selection); // What is undone may be in the markup of an object that was shown since.
      if(WhereTypingContinuesAfter(Selection.Caret) is var caret && caret != Selection.Caret) Selection = TextSelection.CaretAt(caret);

      void PutTheCaretAfterTheChange(object? sender, DocumentChangeEventArgs change)
      {
         if(isTheCaretAfterAChange && HardLineBreaks.IsRewriting(change, Document)) return; // It was made with the change that the caret is after, and the caret has moved with the text.

         PutTheCaretAt(change.Offset + change.InsertionLength);
         isTheCaretAfterAChange = true;
      }
   });

   ///<summary>What is inserted may end inside a line break, after its backslash, or in the fence that code starts with, such as after the language that it says. Nothing is shown of the fence, so what is typed goes in the code after it.</summary>
   int WhereTypingContinuesAfter(int offset) => Rendered.CodeWithItsOpeningFenceAt(offset)?.Text.Source.Start ?? Rendered.OffsetWhereTypingCanContinue(offset);

   void DeleteTheSelectionOr(Func<Deleting, SourceChange> delete)
   {
      if(Selection.IsEmpty)
         Edit(caret => delete(new Deleting(caret)));
      else
         AsOneUndo(Selected.IsAllThatIsRendered ? DeleteAll : DeleteTheSelection);
   }

   ///<summary>With nothing left to see, there is nothing to be a heading, or to be in a list.</summary>
   void DeleteAll() => Make(SourceChange.Remove(Rendered, new SourceRange(0, Rendered.Source.Length)));

   void DeleteTheSelection()
   {
      if(Selection.IsEmpty) return;

      var selected = Selected;
      if(IsAllOfSeveralBlocks(selected))
      {
         DeleteAll();
         return;
      }

      MakeAll(new DeletingASelection(selected).Changes());
      if(Caret.SpacesBeforeItThatAreNotShown.Length == 0) Selection = TextSelection.CaretAt(selected.ByNumbers.In(Rendered).Start.Offset); // After such spaces, it stays there, as after the Backspace key: they are before what is typed next.
   }

   static bool IsAllOfSeveralBlocks(RenderedRange selected) => selected is { IsAllThatIsRendered: true, IsInOneBlock: false };

   ///<summary>Deletes what is selected, except the text at its start that the text to insert can replace.</summary>
   InsertionTarget PrepareToInsertText()
   {
      var selected = Selected;
      var deleting = new DeletingASelection(selected);
      if(Selection.IsEmpty || IsAllOfSeveralBlocks(selected) || deleting.TextAtItsStart is not {} text)
      {
         DeleteTheSelection();
         if(Caret.Block is VisualizedCodeBlock) Make(WorkOut(caret => GoingBesideAVisualization.At(caret)!.Change()));
         SeparateTheCaretFromTheMarkerBeforeIt();
         return InsertionTarget.At(Caret);
      }

      MakeAll(deleting.ChangesAfterTheTextAtItsStart());
      return InsertionTarget.InPlaceOf(text.ByNumbers.In(Rendered));
   }

   ///<summary>Writes the space that a list item's marker needs after it before text is inserted there, where it has none.</summary>
   void SeparateTheCaretFromTheMarkerBeforeIt()
   {
      if(Caret.IsRightAfterAMarker) Make(SourceChange.Insert(Rendered, Caret.Offset, " "));
   }

   ///<returns>The stretch of the markdown afterwards that <paramref name="edit"/> wrote.</returns>
   SourceRange Edit(Func<Caret, SourceChange> edit) => AsOneUndo(() =>
   {
      DeleteTheSelection();
      return Make(WorkOut(edit));
   });

   ///<summary>The change that <paramref name="edit"/> makes at the caret.</summary>
   SourceChange WorkOut(Func<Caret, SourceChange> edit)
   {
      var caret = Caret;
      return PartOfADocument.WorkOut(Rendered, caret.Block, caret.Block, part => edit(part.CaretAt(caret)));
   }

   ///<summary>The change that <paramref name="edit"/> makes at <paramref name="target"/>.</summary>
   static SourceChange WorkOut(InsertionTarget target, Func<PartOfADocument, InsertionTarget, SourceChange> edit) =>
      PartOfADocument.WorkOut(target.Rendered, target.Replaced.Start.Block, target.Replaced.End.Block, part => edit(part, target.In(part)));

   void MakeAll(IEnumerable<Func<RenderedMarkdown, SourceChange?>> changes)
   {
      foreach(var change in changes)
         if(change(Rendered) is {} toMake) Make(toMake);
   }

   ///<returns>The stretch of the markdown afterwards that <paramref name="change"/> wrote.</returns>
   ///<param name="change">The change.</param>
   ///<param name="lineBreak">The line break that the person breaks a line with by it. Null when that isn't what they do.</param>
   SourceRange Make(SourceChange change, ParagraphLineBreak? lineBreak = null)
   {
      change = _blankLinesBeforeEmptyItems.RemoveFromBeforeItemsWithText(Rendered, change);
      var rewritingsOfLineBreaks = _hardLineBreaks.Follow(Rendered, change, newLineBreak: lineBreak);
      _document.Make(change);
      _blankLinesBeforeEmptyItems.Find(change);
      foreach(var rewriting in rewritingsOfLineBreaks) _document.Make(rewriting);

      PutTheCaretAt(OffsetAfterwards(change.Caret));
      return new SourceRange(OffsetAfterwards(change.Written.Start), OffsetAfterwards(change.Written.End));

      int OffsetAfterwards(int offset) => rewritingsOfLineBreaks.Aggregate(offset, (it, rewriting) => rewriting.Move(it));
   }

   void PutTheCaretAt(int offset) => Selection = TextSelection.CaretAt(Rendered.SkipTheBoxOfATask(offset));

   void AsOneUndo(Action action)
   {
      _formattingToType = null;
      AsOneEdit(() => _undoSteps.AsOneStep(action));
   }

   TResult AsOneUndo<TResult>(Func<TResult> action)
   {
      _formattingToType = null;
      return AsOneEdit(() => _undoSteps.AsOneStep(action));
   }

   private protected override bool TextIsTypedAtTheCaret => true;

   private protected override void WhenASelectionIsMade()
   {
      StopTyping();
      _objectsBeingWritten.CaretPutBy = CaretPutBy.ASelection;
      _visualizationsBeingWritten.IsTypedAtTheCaret = false;
   }

   void StopTyping()
   {
      _formattingToType = null;
      _undoSteps.EndTyping();
   }

   void FollowTheChange(object? sender, DocumentChangeEventArgs change)
   {
      _hardLineBreaks.Follow(change);
      _visualizationsBeingWritten.IsTypedAtTheCaret = false;
      Selection = new TextSelection(change.GetNewOffset(Selection.Anchor), change.GetNewOffset(Selection.Caret));
   }
}
