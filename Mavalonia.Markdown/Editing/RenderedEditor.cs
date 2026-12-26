using System.Collections.Immutable;
using AvaloniaEdit.Document;
using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Editing.Edits;
using Mavalonia.Markdown.Editing.Edits.Deletion;
using Mavalonia.Markdown.Editing.Edits.Nesting;
using Mavalonia.Markdown.Editing.Edits.NewBlocks;
using Mavalonia.Markdown.Editing.Edits.Tables;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing;

///<summary>Edits a markdown document as it is rendered: what a person does is said in terms of what they see, and changes the markdown text.</summary>
public sealed class RenderedEditor : SelectableMarkdown, IDisposable
{
   readonly RenderedDocument _document;
   readonly UndoSteps _undoSteps;
   readonly HardLineBreaks _hardLineBreaks = new();
   readonly EscapesOfTypedText _escapesOfTypedText;
   readonly BlankLinesBeforeEmptyItems _blankLinesBeforeEmptyItems;

   ///<summary>The formatting of the next text typed, when it isn't that of the markup where the caret is.</summary>
   TextFormatting? _formattingToType;

   ///<summary>Whether an edit is being made, of which several changes may be left to make.</summary>
   bool _isEditing;

   CaretPutBy _caretPutBy = CaretPutBy.Others;

   public RenderedEditor(TextDocument document, TextSelection selection) : this(document, selection, MarkdownDialect.ForEditing) {}

   ///<param name="document">The markdown.</param>
   ///<param name="selection">What is selected at first.</param>
   ///<param name="dialect"><see cref="MarkdownDialect.ForEditing"/>, with or without front matter, and with the images that are loaded.</param>
   internal RenderedEditor(TextDocument document, TextSelection selection, MarkdownDialect dialect)
   {
      _document = new RenderedDocument(document, dialect);
      _undoSteps = new UndoSteps(document);
      _escapesOfTypedText = new EscapesOfTypedText(document);
      _blankLinesBeforeEmptyItems = new BlankLinesBeforeEmptyItems(document);
      Selection = WhereItIsShown(selection);
      _document.ChangedByOthers += FollowTheChange;
   }

   public TextDocument Document => _document.Document;

   public void Dispose() => _document.Dispose();

   public override RenderedMarkdown Rendered => _document.Rendered;

   ///<summary>The formatting that text typed now gets.</summary>
   TextFormatting FormattingToType => _formattingToType ?? FormattingOfTheSelection;

   TextFormatting FormattingOfTheSelection => Selection.IsEmpty ? Caret.Formatting : (FirstSelectedChar?.Formatting ?? TextFormatting.None) with { Image = null }; // Text typed over an image is text.

   RenderedChar? FirstSelectedChar => Selected.Start is { IsAtTheEndOfItsBlock: false } start ? start.Block.Text.Chars[start.Index] : null;

   ///<summary>Tells that <see cref="Rendered"/> is another though <see cref="Document"/> is as it was: an image is shown where its markup was, or the other way around.</summary>
   internal event Action? ImagesShownOtherwise;

   ///<summary>The images that are shown as their markup, though it's no longer being written, so that they are to be shown once they're loaded. One whose address may be half-written isn't among them.</summary>
   internal IEnumerable<InlineImage> ImagesToLoad => Rendered.Images.Where(it => !_document.Images.Loaded.Contains(it.Source) && !IsBeingWritten(it));

   ///<summary>Whether <paramref name="image"/> may have half an address, as the caret is in its markup, or where an edit has left it in the definition of its address.</summary>
   bool IsBeingWritten(InlineImage image) => (MarkupIsWrittenAt is {} selected && image.IsWrittenAt(selected)) || (_caretPutBy == CaretPutBy.AnEdit && image.IsDefinedAt(Selection.Range));

   ///<summary>What is selected, when that is where a person writes. Null when it only is where others have left it: the markup there isn't being written.</summary>
   SourceRange? MarkupIsWrittenAt => _caretPutBy == CaretPutBy.Others ? null : Selection.Range;

   ///<summary>Shows the images whose <see cref="InlineImage.Source"/> is one of <paramref name="loaded"/>, each once its markup isn't being written. The others are shown as their markup.</summary>
   internal void ShowImages(ImmutableHashSet<string> loaded)
   {
      if(ShowAllButWhatIsBeingWritten(loaded)) Selection = WhereItIsShown(Selection);
   }

   ///<summary>Goes on after the source was edited, with <paramref name="selection"/> as what is selected. An image is shown also when that is in its markup, as soon as it's loaded: the markup was written there, and not here.</summary>
   internal void GoOnFromTheSource(TextSelection selection)
   {
      StopTyping();
      _caretPutBy = CaretPutBy.Others;
      ShowAllButWhatIsBeingWritten(_document.Images.Loaded);
      Selection = WhereItIsShown(selection);
   }

   private protected override void WhenTheSelectionHasMoved()
   {
      if(!_isEditing) ShowAllButWhatIsBeingWritten(_document.Images.Loaded);
   }

   ///<summary>Shows the images in <paramref name="loaded"/>, but for one that a person has the caret in the markup of, or an end of what is selected: that is shown as it's written until the caret leaves it.</summary>
   ///<returns>Whether anything is shown otherwise than before.</returns>
   bool ShowAllButWhatIsBeingWritten(ImmutableHashSet<string> loaded)
   {
      var isShownOtherwise = _document.Show(new ShownImages { Loaded = loaded, Selected = MarkupIsWrittenAt });
      if(isShownOtherwise) ImagesShownOtherwise?.Invoke();
      return isShownOtherwise;
   }

   ///<summary>
   /// Makes <paramref name="edit"/>, which may be of several changes, and be a part of another edit.<br/>
   /// Until all of it is made, no image is shown in place of its markup since the caret has left that, nor the other way around: an edit says where its changes go by the numbers of the chars that are shown.
   ///</summary>
   TResult AsOneEdit<TResult>(Func<TResult> edit)
   {
      if(_isEditing) return edit();

      _caretPutBy = CaretPutBy.AnEdit;
      _isEditing = true;
      try
      {
         return edit();
      }
      finally
      {
         _isEditing = false;
         if(ShowAllButWhatIsBeingWritten(_document.Images.Loaded)) TellOfAChange();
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
         Make(_escapesOfTypedText.RemoveFromNewCode(Rendered, typing.Of(typed)));
         _escapesOfTypedText.Find(target, typed, Caret);
      }));

      _formattingToType = formatting != Caret.Formatting && IsShownAsTyped() ? formatting : null;
      if(makesACodeBlock && Caret.Block is CodeBlock made) CodeBlockTyped?.Invoke(new TypedCodeBlock(this, made));

      bool IsShownAsTyped() => Caret.TextBeforeIt.EndsWith(text, StringComparison.Ordinal);
   }

   ///<summary>Has the fence of <paramref name="code"/> say <paramref name="language"/>, and puts the caret at the start of the code. It's undone apart from the typing that made the block.</summary>
   internal void SayTheLanguage(CodeBlock code, string language) => AsOneUndo(() => Make(new SayingTheLanguage(Rendered, code).Change(language)));

   ///<summary>Starts a new block, such as a paragraph or a list item, where the caret is.</summary>
   public void StartNewBlock() => Edit(() => new StartingANewBlock(Caret).Change());

   ///<summary>Breaks the line inside the block.</summary>
   public void BreakLine() => AsOneUndo(() =>
   {
      DeleteTheSelection();
      var change = new BreakingTheLine(Caret).Change();
      Make(change, lineBreak: ParagraphLineBreak.FindBefore(change.After, change.Caret));
   });

   ///<summary>Whether the caret is in a list item that can be made an item of a list inside the one before it.</summary>
   public bool CanIndent => IndentingAListItem.At(Caret) is not null;

   ///<summary>Makes the list item that the caret is in an item of a list inside the one before it.</summary>
   public void Indent() => AsOneUndo(() => Make(IndentingAListItem.At(Caret)!.Change()));

   ///<summary>Whether the caret is in a list item that can be taken out of its list.</summary>
   public bool CanOutdent => Caret.Block is Paragraph or Heading && Caret.Block.Containers.Innermost is ListItem;

   ///<summary>Takes the list item that the caret is in out of its list, into the list that that is in, if any.</summary>
   public void Outdent() => AsOneUndo(() => Make(new LeavingAContainer(Caret).Change()));

   ///<summary>Goes from a cell of a table to the next. From the last, that is in a row that is added.</summary>
   public void GoToTheNextCell()
   {
      if(Caret.Block is TableCell { Table: var table } cell && cell == table.LastCell) AsOneUndo(() => Make(new AddingARow(Rendered, table).Change()));
      else Move(CaretMovement.ToTheBlockAfter);
   }

   public void DeleteCharacterBefore() => DeleteTheSelectionOr(it => it.TheCharacterBefore());
   public void DeleteCharacterAfter() => DeleteTheSelectionOr(it => it.TheCharacterAfter());
   public void DeleteWordBefore() => DeleteTheSelectionOr(it => it.TheWordBefore());
   public void DeleteWordAfter() => DeleteTheSelectionOr(it => it.TheWordAfter());

   ///<summary>Puts markdown, which may be of several blocks, in place of the selection.</summary>
   ///<returns>The stretch of the markdown afterwards that the paste wrote. It may hold markup around what is pasted that is written anew, such as where bold text is split by a list.</returns>
   public SourceRange Paste(string markdown) => AsOneUndo(() => Make(new Pasting(PrepareToInsertText()).Of(markdown)));

   ///<summary>Puts text that isn't markdown in place of the selection, so that it shows as it is: what would be markup in it is escaped, as little as possible.</summary>
   ///<returns>The stretch of the markdown afterwards that the paste wrote.</returns>
   internal SourceRange PasteText(string text) => AsOneUndo(() => Make(new Pasting(PrepareToInsertText()).OfText(text)));

   ///<summary>Puts a quote of markdown in place of the selection, and the caret in a paragraph after it.</summary>
   ///<returns>The stretch of the markdown afterwards that the quote wrote.</returns>
   public SourceRange Quote(string markdown) => AsOneUndo(() =>
   {
      DeleteTheSelection();
      SeparateTheCaretFromTheMarkerBeforeIt();
      if(new Quoting(Caret) is { IsPossible: false } elsewhere) Make(elsewhere.GoToWhereItIsPossible());
      return Make(new Quoting(Caret).Of(markdown));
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

   ///<summary>Makes <paramref name="changes"/> as one undo, and selects the same as before in what is rendered afterwards: from and to the same chars of the same blocks.</summary>
   void MakeAllKeepingTheSelection(IEnumerable<Func<RenderedMarkdown, SourceChange?>> changes) => AsOneEdit(() =>
   {
      var selected = Selected.ByNumbers;
      AsOneUndo(() => MakeAll(changes));

      var selectedAfterwards = selected.In(Rendered);
      Selection = new TextSelection(selectedAfterwards.Start.Offset, selectedAfterwards.End.Offset);
   });

   public void Undo() => Revert(Document.UndoStack.Undo);
   public void Redo() => Revert(Document.UndoStack.Redo);

   void Revert(Action revert) => AsOneEdit(() =>
   {
      StopTyping();
      var isTheCaretAfterAChange = false;
      Document.Changed += PutTheCaretAfterTheChange;
      revert();
      Document.Changed -= PutTheCaretAfterTheChange;
      ShowAllButWhatIsBeingWritten(_document.Images.Loaded); // What is undone may be in the markup of an image that was shown since.
      if(WhereTypingContinuesAfter(Selection.Caret) is var caret && caret != Selection.Caret) Selection = TextSelection.CaretAt(caret);

      void PutTheCaretAfterTheChange(object? sender, DocumentChangeEventArgs change)
      {
         if(isTheCaretAfterAChange && HardLineBreaks.IsRewriting(change, Document)) return; // It was made with the change that the caret is after, and the caret has moved with the text.

         Selection = TextSelection.CaretAt(change.Offset + change.InsertionLength);
         isTheCaretAfterAChange = true;
      }
   });

   ///<summary>What is inserted may end inside a line break, after its backslash, or in the fence that code starts with, such as after the language that it says. Nothing is shown of the fence, so what is typed goes in the code after it.</summary>
   int WhereTypingContinuesAfter(int offset) => Rendered.CodeWithItsOpeningFenceAt(offset)?.Text.Source.Start ?? Rendered.OffsetWhereTypingCanContinue(offset);

   void DeleteTheSelectionOr(Func<Deleting, SourceChange> delete)
   {
      if(Selection.IsEmpty)
         Edit(() => delete(new Deleting(Caret)));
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

   ///<returns>The stretch of the markdown afterwards that <paramref name="change"/> wrote.</returns>
   SourceRange Edit(Func<SourceChange> change) => AsOneUndo(() =>
   {
      DeleteTheSelection();
      return Make(change());
   });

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

      Selection = TextSelection.CaretAt(OffsetAfterwards(change.Caret));
      return new SourceRange(OffsetAfterwards(change.Written.Start), OffsetAfterwards(change.Written.End));

      int OffsetAfterwards(int offset) => rewritingsOfLineBreaks.Aggregate(offset, (it, rewriting) => rewriting.Move(it));
   }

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
      _caretPutBy = CaretPutBy.ASelection;
   }

   void StopTyping()
   {
      _formattingToType = null;
      _undoSteps.EndTyping();
   }

   void FollowTheChange(object? sender, DocumentChangeEventArgs change)
   {
      _hardLineBreaks.Follow(change);
      Selection = new TextSelection(change.GetNewOffset(Selection.Anchor), change.GetNewOffset(Selection.Caret));
   }

   ///<summary>What has put the caret where it is, and with it the other end of what is selected.</summary>
   enum CaretPutBy
   {
      ///<summary>Nothing that was done here: it's where the editor was started, or where it was left in the source.</summary>
      Others,

      ///<summary>A person, or the application, has selected something, if only a place.</summary>
      ASelection,

      ///<summary>It's where an edit has left it.</summary>
      AnEdit
   }
}
