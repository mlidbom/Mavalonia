using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Threading;
using Avalonia.VisualTree;
using AvaloniaEdit.Document;
using JetBrains.Annotations;
using Mavalonia.Markdown.Controls.Clipboards;
using Mavalonia.Markdown.Controls.CodeLanguages;
using Mavalonia.Markdown.Controls.Formatting;
using Mavalonia.Markdown.Controls.Help;
using Mavalonia.Markdown.Controls.Menus;
using Mavalonia.Markdown.Controls.Rendered;
using Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing;
using Mavalonia.Markdown.Controls.Source;
using Mavalonia.Markdown.Controls.SpellChecking;
using Mavalonia.Markdown.Controls.Tables;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;
using Mavalonia.Markdown.SpellChecking;

namespace Mavalonia.Markdown.Controls;

///<summary>A control in which a person edits a markdown document, as it is rendered or as its source.</summary>
#pragma warning disable CA1001 //review: A control is never disposed: its life in a window ends as it is detached from the visual tree. It makes its _renderedEditor only while attached, and disposes it as it is detached (OnDetachedFromVisualTree), so the document stops keeping the control alive.
public partial class MarkdownEditor : UserControl, IHasFormattingKeys, IHasTableGestures
#pragma warning restore CA1001
{
   readonly SourceInput _source;
   readonly ShownOverTheText _shownOverTheText;
   readonly DiagramWindows _diagramWindows;

   ///<summary>Edits what the rendered view shows, only while the control is attached to a visual tree.</summary>
   ///<remarks>It follows the changes of the document, which may outlive the control, and the rendered view follows its changes: until it is disposed, the document keeps the control alive.</remarks>
   RenderedEditor? _renderedEditor;

   ///<summary>Asks for the language of the block of code that was typed last. Null before the first.</summary>
   AskingForTheLanguage? _askingForTheLanguage;

   ///<summary>Checks the spelling while the control is in a window and has a <see cref="SpellChecker"/>. Null otherwise.</summary>
   internal SpellingCheck? SpellingCheck { get; private set; }

   public MarkdownEditor()
   {
      InitializeComponent();
      SourceView.Options.AllowScrollBelowDocument = false;
      SourceView.TextArea.SelectionChanged += TellOfTheSelection;
      SourceView.TextArea.Caret.PositionChanged += TellOfTheSelection;
      _source = new SourceInput(this, SourceView);
      _shownOverTheText = new ShownOverTheText(this, RenderedView, SourceView);
      _diagramWindows = new DiagramWindows(this, RenderedView);
      _diagramWindows.UndecidedDiagrams.Changed += () => DiagramDraftsChanged?.Invoke(this, EventArgs.Empty);
      _ = new SpellingFixKey(this);
      RenderedView.AddHandler(MarkdownView.LinkClickedEvent, TellOfALinkClickedInTheRenderedView);
      RenderedView.AddHandler(PastedEvent, TellOfAPasteInTheRenderedView);
      SetCurrentValue(ContextFlyoutProperty, new MenuOfAMarkdownEditor(this));
      SetCurrentValue(DocumentProperty, new TextDocument());
   }

   ///<summary>The application is told by the editor, as of a link in the source view: the views are parts of the editor.</summary>
   void TellOfALinkClickedInTheRenderedView(object? sender, LinkClickedEventArgs click)
   {
      click.Handled = true;
      RaiseEvent(new LinkClickedEventArgs(click.Target, click.KeyModifiers));
   }

   ///<summary>The application is told by the editor, as of a paste in the source view: the views are parts of the editor.</summary>
   void TellOfAPasteInTheRenderedView(object? sender, PastedEventArgs paste)
   {
      paste.Handled = true;
      TellOfAPaste(paste.Written);
   }

   internal void TellOfAPaste(SourceRange written) => RaiseEvent(new PastedEventArgs(written));

   ///<summary>Edits what the rendered view shows. Null while the source is shown instead, and while the control isn't in a window.</summary>
   RenderedEditor? RenderedEditorShown => ShowsSource ? null : _renderedEditor;

   ///<summary>What is selected in the view that is shown.</summary>
   public TextSelection Selection
   {
      get => RenderedEditorShown?.Selection ?? SourceView.TextSelection;
      set
      {
         SourceView.TextSelection = value;
         _renderedEditor?.Select(value);
      }
   }

   ///<summary>Tells that <see cref="Selection"/> may be another than it was, in either view.</summary>
   internal event Action? SelectionChanged;

   void TellOfTheSelection(object? sender, EventArgs e) => SelectionChanged?.Invoke();

   ///<summary>
   /// The text of what is selected, as it's seen in the view that is shown: a part of <see cref="PlainText"/> in the rendered view, and the markdown in the source view.<br/>
   /// Unlike what <see cref="Copy"/> copies, it has nothing that isn't in the text itself, such as the markers of a list's items.
   ///</summary>
   internal string SelectedText => RenderedEditorShown is {} rendered
                                      ? string.Join('\n', rendered.Rendered.PartsShowing(rendered.Selection.Range).Select(TextToFind))
                                      : Document.GetText(Selection.Start, Selection.Range.Length);

   ///<summary>What a person finds <paramref name="part"/> by: see <see cref="RenderedChar.TextToFindItBy"/>.</summary>
   static string TextToFind(PartOfABlock part) => string.Concat(part.Block.Text.Chars.Take(part.Start..part.End).Select(it => it.TextToFindItBy));

   ///<summary>What a <see cref="FindBar"/> has found, drawn over <see cref="Highlights"/>, which are the application's.</summary>
   ///<remarks>They don't move with the edits: the find bar finds anew when the text changes.</remarks>
   internal IReadOnlyList<SourceHighlight> HighlightedMatches
   {
      get;
      set
      {
         field = value;
         _shownOverTheText.DrawTheHighlights();
      }
   } = [];

   ///<summary>The markdown of the words that the <see cref="SpellChecker"/> says are misspelled, which both views mark.</summary>
   internal IReadOnlyList<SourceRange> MisspelledWords
   {
      get;
      set
      {
         field = value;
         _shownOverTheText.MarkTheMisspelledWords();
      }
   } = [];

   [PublicAPI]
   public void SelectAll()
   {
      if(RenderedEditorShown is {} rendered) rendered.SelectAll();
      else Selection = new TextSelection(0, Document.TextLength);
   }

   IClipboardInput ClipboardInputOfTheViewShown => ShowsSource ? _source.ClipboardInput : RenderedView.ClipboardInput;

   ///<summary>Puts what is selected on the clipboard as the text that is seen, for programs that know nothing of markdown. Does nothing when nothing is selected.</summary>
   ///<remarks>
   /// From the rendered view, that's the text without markup, beside the markdown in a format of our own, which pasting in a <see cref="MarkdownEditor"/> takes,<br/>
   /// and rich text, for programs that take that. In the source view, what is seen is the markdown.
   ///</remarks>
   [PublicAPI]
   public Task Copy() => ClipboardInputOfTheViewShown.Copy();

   ///<summary>Does what <see cref="Copy"/> does, but with the markdown as the text, for programs that take markdown as text, such as a terminal.</summary>
   [PublicAPI]
   public Task CopyAsMarkdown() => ClipboardInputOfTheViewShown.CopyAsMarkdown();

   ///<summary>Does what <see cref="Copy"/> does, and deletes what is selected.</summary>
   [PublicAPI]
   public Task Cut() => ClipboardInputOfTheViewShown.Cut();

   ///<summary>Pastes what is on the clipboard in place of the selection: rich text as the markdown for it.</summary>
   [PublicAPI]
   public Task Paste() => ClipboardInputOfTheViewShown.Paste();

   ///<summary>Pastes only the text of what is on the clipboard, in place of the selection, as it is.</summary>
   ///<remarks>In the rendered view, what would be markup in the text is escaped, so that it shows as it is. In the source view, the text goes into the markdown as it is.</remarks>
   [PublicAPI]
   public Task PasteText() => ClipboardInputOfTheViewShown.PasteText();

   ///<summary>Pastes what is on the clipboard as a quote, in place of the selection.</summary>
   [PublicAPI]
   public Task PasteAsQuote() => ClipboardInputOfTheViewShown.PasteAsQuote();

   ///<summary>Puts a quote of <paramref name="markdown"/> in place of the selection, and the caret in a paragraph after it.</summary>
   ///<returns>The stretch of the markdown of <see cref="Document"/> that the quote wrote.</returns>
   public SourceRange Quote(string markdown) => EditInEitherView(it => it.Quote(markdown));

   ///<summary>Formats the selected text, or takes the format away when all of it has it.</summary>
   ///<remarks>With nothing selected, it's the text typed next in the rendered view that gets or loses the format. In the source view, nothing happens then.</remarks>
   public void ToggleFormat(TextFormats format)
   {
      if(RenderedEditorShown is {} rendered) rendered.Toggle(format);
      else EditInEitherView(it => it.Toggle(format));
   }

   ///<summary>Whether <see cref="ToggleFormat"/> does anything: with nothing selected, it's only the rendered view that the format of what is typed next is for.</summary>
   internal bool CanToggleAFormat => !ShowsSource || !Selection.IsEmpty;

   ///<summary>Whether the text typed next has <paramref name="format"/>, or, with text selected, all of that does: <see cref="ToggleFormat"/> then takes the format away.</summary>
   internal bool HasFormat(TextFormats format) => ReadInEitherView(it => it.Has(format));

   ///<summary>
   /// Makes each paragraph and heading that is selected, or that the caret is in, an item of a list of <paramref name="kind"/>.
   /// When each of them is one already, it takes them out of their lists instead.
   ///</summary>
   ///<remarks>An item of a list of the other kind turns its whole list into one of <paramref name="kind"/>.</remarks>
   public void ToggleList(ListKind kind)
   {
      if(RenderedEditorShown is {} rendered) rendered.ToggleList(kind);
      else EditInEitherView(it => it.ToggleList(kind));
   }

   ///<summary>Whether a paragraph or heading is selected, or the caret is in one, for <see cref="ToggleList"/> to make an item.</summary>
   internal bool CanToggleAList => ReadInEitherView(it => it.CanToggleAList);

   ///<summary>Whether each paragraph and heading that is selected, or that the caret is in, is an item of a list of <paramref name="kind"/>: <see cref="ToggleList"/> then takes them out of their lists.</summary>
   internal bool IsInAList(ListKind kind) => ReadInEitherView(it => it.IsInAList(kind));

   ///<summary>
   /// Makes each paragraph that is selected, or that the caret is in, a task that isn't done: an item of a list gets a box and keeps its bullet or number, and any other becomes an item of a bulleted list with one.<br/>
   /// Those that are tasks already stay as they are, ticked or not. When all of them are, it takes them out of their lists instead, as <see cref="ToggleList"/> does.
   ///</summary>
   ///<remarks>A heading stays as it is, as markdown has no box before one.</remarks>
   public void ToggleTaskList()
   {
      if(RenderedEditorShown is {} rendered) rendered.ToggleTaskList();
      else EditInEitherView(it => it.ToggleTaskList());
   }

   ///<summary>Whether a paragraph is selected, or the caret is in one, for <see cref="ToggleTaskList"/> to make a task.</summary>
   internal bool CanToggleATaskList => ReadInEitherView(it => it.CanToggleATaskList);

   ///<summary>Whether each paragraph that is selected, or that the caret is in, is a task: <see cref="ToggleTaskList"/> then takes them out of their lists.</summary>
   internal bool IsInATaskList => ReadInEitherView(it => it.IsInATaskList);

   ///<summary>The block that the caret is in, in either view.</summary>
   internal RenderedBlock BlockAtCaret => ReadInEitherView(it => it.CaretPosition.Block);

   ///<summary>Shows a person what they can do in the editor, and how, over the middle of it: what Help in its menu does. Does nothing while the editor isn't in a window.</summary>
   public void ShowHelp() => Dispatcher.UIThread.Post(() => // Once the menu that it's chosen in has closed, which gives the focus back.
   {
      if(!this.IsAttachedToVisualTree()) return;

      ShownHelp?.Hide();
      ShownHelp = new HelpFlyout(this);
      ShownHelp.Closed += (_, _) => ShownHelp = null;
      ShownHelp.ShowAt(this);
   });

   ///<summary>Null while none is shown.</summary>
   internal HelpFlyout? ShownHelp { get; private set; }

   ///<summary>Whether the right button and the menu key open our menu, and not another that the application has given the editor, or none.</summary>
   internal bool HasOurMenu => ContextMenu is null && ContextFlyout is MenuOfAMarkdownEditor;

   internal bool IsTheCaretInATask => ReadInEitherView(it => it.TaskAtTheCaret is not null);

   ///<summary>Ticks the task that the caret is in, or takes the tick away. What is selected stays selected, also inside the box in the source view.</summary>
   internal void ToggleTheTaskAtTheCaret()
   {
      var selection = Selection; // A box is as long with a tick as without.
      EditInEitherView(it => it.ToggleTask(it.TaskAtTheCaret!));
      Selection = selection;
   }

   ///<summary>What <paramref name="read"/> reads of the editor of the rendered view, or, while the source is shown or the control isn't, of another of the same selection.</summary>
   TResult ReadInEitherView<TResult>(Func<RenderedEditor, TResult> read)
   {
      if(RenderedEditorShown is {} rendered) return read(rendered);

      using var editor = RenderedEditorOf(Document, Selection);
      return read(editor);
   }

   ///<summary>Edits in the view that is shown, and scrolls to the caret.</summary>
   void EditInViewShown(Action<RenderedEditor> edit)
   {
      if(RenderedEditorShown is not {} rendered)
      {
         EditInEitherView(edit);
         return;
      }

      edit(rendered);
      BringTheCaretIntoView();
   }

   ///<summary>Edits also while the source is shown, and while the control isn't.</summary>
   void EditInEitherView(Action<RenderedEditor> edit)
   {
      using var editor = RenderedEditorOf(Document, Selection); // Another than that of the rendered view, which there is none of while the control isn't shown.
      edit(editor);
      Selection = editor.Selection;
      BringTheCaretIntoView();
   }

   ///<summary>Edits also while the source is shown, and while the control isn't.</summary>
   ///<returns>What <paramref name="edit"/> returns.</returns>
   TResult EditInEitherView<TResult>(Func<RenderedEditor, TResult> edit)
   {
      using var editor = RenderedEditorOf(Document, Selection); // Another than that of the rendered view, which there is none of while the control isn't shown.
      var result = edit(editor);
      Selection = editor.Selection;
      BringTheCaretIntoView();
      return result;
   }

   ///<summary>Asks <see cref="DrawLink"/> anew for what is drawn in place of each link: to be done when that is to look otherwise than it did, such as when something that links lead to has got another name.</summary>
   ///<remarks>It's done without this when the theme or the font size changes, and when <see cref="DrawLink"/> is set to another.</remarks>
   public void RedrawLinks() => RenderedView.RedrawLinks();

   ///<summary>Where a click at <paramref name="point"/> of the editor leads, in the view that is shown, such as to show a tooltip about it: the <see cref="LinkClickedEventArgs.Target"/> that <see cref="LinkClicked"/> would have. Null when no link is there, nor an image.</summary>
   ///<remarks>Only while the editor is in a window.</remarks>
   public string? TargetOfTheLinkAt(Point point) =>
      ShowsSource
         ? _source.TargetOfTheLinkAt(this.TranslatePoint(point, SourceView)!.Value)
         : RenderedView.TargetAt(this.TranslatePoint(point, RenderedView)!.Value, KeyModifiers.None);

   ///<summary>Where the link at <paramref name="offset"/> of the markdown leads: one that the markdown has, or else the last of <see cref="Links"/> there. Null when none is there. Only while the control is in a window.</summary>
   internal string? TargetOfTheLinkAt(int offset) => _renderedEditor!.Rendered.LinkWrittenAt(offset)?.Target ?? Links.Where(it => it.Range.Contains(offset)).Select(it => it.Target).LastOrDefault();

   ///<summary>Where the code is that the line at <paramref name="offset"/> of the markdown includes: see <see cref="CodeFiles"/>. Null when it includes none. Only while the control is in a window.</summary>
   internal string? TargetOfTheCodeIncludedAt(int offset) => _renderedEditor!.Rendered.CodeInclusionAt(offset) is {} inclusion ? RenderedView.TargetOf(inclusion) : null;

   ///<summary>Where the caret of the view that is shown is, from the corner of the editor: such as to show something beside it.</summary>
   ///<remarks>Only while the editor is in a window. It is outside of the editor's bounds while the caret is scrolled out of sight.</remarks>
   public Rect CaretRectangle => ShowsSource
                                    ? SourceView.CaretRectangle.Translate(SourceView.TextArea.TextView.TranslatePoint(default, this)!.Value)
                                    : RenderedView.CaretRectangle.Translate(RenderedView.TranslatePoint(default, this)!.Value);

   void BringTheCaretIntoView()
   {
      UpdateLayout(); // A view that has just been made visible has no place for the caret before it is laid out.
      if(RenderedEditorShown is not null) RenderedView.BringTheCaretIntoView();
      else if(ShowsSource) SourceView.TextArea.Caret.BringCaretToView();
   }

   ///<summary>Scrolls the view that is shown as little as it takes for what is selected to be seen, such as what a search has found, once <see cref="Selection"/> is set to it.</summary>
   ///<remarks>Only while the editor is in a window.</remarks>
   public void BringTheSelectionIntoView()
   {
      UpdateLayout(); // A view that has just been made visible has no place for the selection before it is laid out.
      if(RenderedEditorShown is not null) RenderedView.BringTheSelectionIntoView();
      else if(ShowsSource) SourceView.BringIntoView(SourceView.TextSelection.Range);
   }

   ///<summary>Scrolls the view that is shown as little as it takes for <paramref name="range"/> of the markdown to be seen, such as what a search has found. In the rendered view, that scrolls a diff too that has it and is shown side by side.</summary>
   ///<remarks>
   /// Only while the editor is in a window.<br/>
   /// <see cref="BringTheSelectionIntoView"/> doesn't do that when <see cref="Selection"/> is set to a part of such a diff, as all of the diff is selected then.
   ///</remarks>
   public void BringIntoView(SourceRange range)
   {
      UpdateLayout(); // As in BringTheSelectionIntoView.
      if(RenderedEditorShown is not null) RenderedView.BringIntoView(range);
      else if(ShowsSource) SourceView.BringIntoView(range);
   }

   ///<summary>
   /// The text that the rendered view shows, without the markup, such as to search in what a person sees there.<br/>
   /// <see cref="Rendering.Texts.PlainText.SourceOf"/> says what markdown of <see cref="Document"/> a range of it is shown from, such as to highlight or select it.
   ///</summary>
   ///<remarks>
   /// It's of what is shown now: when the text changes, get it anew.<br/>
   /// A link is its text in it, also where <see cref="DrawLink"/> draws something else: a match in that has the whole link as its markdown.<br/>
   /// An image that is shown is one char in it, U+FFFC. So where <see cref="LoadImage"/> is set, it's another too once an image is loaded, and as the caret leaves the markup of one.
   ///</remarks>
   public PlainText PlainText => Rendered.PlainText;

   ///<summary>What the rendered view shows, or would show while the source is shown.</summary>
   internal RenderedMarkdown Rendered => _renderedEditor?.Rendered ?? RenderedMarkdown.Of(Document.Text, EffectiveDialect);

   ///<summary>Tells that the rendered view shows an image where it showed its markup, a drawn link where it showed its text, or a diagram where it showed its code, or the other way around, so that <see cref="PlainText"/> is another though the text of <see cref="Document"/> is as it was.</summary>
   internal event Action? ShownOtherwise;

   void TellThatItIsShownOtherwise() => ShownOtherwise?.Invoke();

   ///<summary>Puts the keyboard focus in the view that is shown.</summary>
   public void FocusTheView()
   {
      UpdateLayout(); // A view that has just been made visible can't have the focus before it is laid out.
      if(ShowsSource) SourceView.TextArea.Focus();
      else RenderedView.Focus();
   }

   protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
   {
      base.OnPropertyChanged(change);
      if(change.Property == DocumentProperty) Edit(change.GetOldValue<TextDocument?>(), change.GetNewValue<TextDocument>());
      else if(change.Property == ShowsSourceProperty) Show(source: change.GetNewValue<bool>());
      else if(change.Property == WatermarkProperty) SourceView.Watermark = change.GetNewValue<string?>();
      else if(PropertiesThatTheDialectDependsOn.Contains(change.Property) && _renderedEditor is {} rendered) EditAsRendered(Document, rendered.Selection);
      else if(change.Property == HighlightsProperty) _shownOverTheText.DrawTheHighlights();
      else if(change.Property == ShowDiagramWindowProperty) _diagramWindows.ShowWhetherOneCanBeOpened();
      else if(change.Property == LinksProperty) _shownOverTheText.DrawTheLinks();
      else if(change.Property == SpellCheckerProperty && this.IsAttachedToVisualTree()) StartSpellingCheck();
   }

   protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
   {
      base.OnAttachedToVisualTree(e);
      EditAsRendered(Document, SourceView.TextSelection);
      _diagramWindows.ShowWhetherOneCanBeOpened();
      StartSpellingCheck();
   }

   ///<summary>The document may outlive the control, and must not keep it alive.</summary>
   protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
   {
      base.OnDetachedFromVisualTree(e);
      SourceView.TextSelection = Selection;
      StopSpellingCheck();
      StopEditingAsRendered();
   }

   ///<summary>To be done when there is another <see cref="Document"/> or another <see cref="SpellChecker"/> than before, or the control is put in a window.</summary>
   void StartSpellingCheck()
   {
      StopSpellingCheck();
      if(SpellChecker is {} spellChecker) SpellingCheck = new SpellingCheck(this, spellChecker);
   }

   void StopSpellingCheck()
   {
      SpellingCheck?.Dispose();
      SpellingCheck = null;
   }

   ///<summary>Puts <paramref name="correction"/> in place of <paramref name="word"/>, one of the words of what is <see cref="Rendered"/> now, and the caret after it, in either view. Only while the control is in a window.</summary>
   internal void Correct(CheckableWord word, string correction)
   {
      _renderedEditor!.Correct(word, correction);
      Selection = _renderedEditor.Selection;
      BringTheCaretIntoView();
   }

   void Edit(TextDocument? before, TextDocument document)
   {
      SourceView.Document = document;
      SourceView.CaretOffset = document.TextLength;
      if(this.IsAttachedToVisualTree()) EditAsRendered(document, TextSelection.CaretAt(document.TextLength));
      _shownOverTheText.GoOnTo(document, before);
      if(this.IsAttachedToVisualTree()) StartSpellingCheck();
   }

   void EditAsRendered(TextDocument document, TextSelection selection)
   {
      StopEditingAsRendered();
      RenderedView.Editor = _renderedEditor = RenderedEditorOf(document, selection);
      _renderedEditor.Changed += TellOfTheSelection;
      _renderedEditor.ShownOtherwise += TellThatItIsShownOtherwise;
      _renderedEditor.CodeBlockTyped += AskForTheLanguageOf;
   }

   ///<summary>Has <paramref name="diagram"/> be the one that <paramref name="source"/> describes in the document, also while the source is shown, and while the control isn't.</summary>
   internal DiagramWriteOutcome Write(EditedDiagram diagram, string source, bool evenIfChangedMeanwhile)
   {
      var outcome = RenderedEditorShown is {} rendered ? diagram.WriteIn(rendered, source, evenIfChangedMeanwhile) : WriteWhereNothingIsRendered();
      if(diagram.IsNew) BringTheCaretIntoView(); // It's beside the diagram now.
      return outcome;

      DiagramWriteOutcome WriteWhereNothingIsRendered()
      {
         using var editor = RenderedEditorOf(Document, Selection);
         var written = diagram.WriteIn(editor, source, evenIfChangedMeanwhile);
         Selection = editor.Selection;
         return written;
      }
   }

   ///<inheritdoc cref="RenderedMarkdownView.CanOpenCode"/>
   internal bool CanOpenCode => RenderedView.CanOpenCode;

   ///<summary>Whether <see cref="InsertDiagram"/> can show a window.</summary>
   internal bool CanInsertADiagram => _diagramWindows.CanOpenOne;

   ///<summary>Has the person make a diagram in a window, starting from what <paramref name="example"/> describes. Once they accept it, it's put after what is selected.</summary>
   internal void InsertDiagram(string example) => _diagramWindows.OpenForANewOne(example);

   void AskForTheLanguageOf(TypedCodeBlock code)
   {
      BringTheCaretIntoView();
      _askingForTheLanguage = new AskingForTheLanguage(this, RenderedView, code);
      _askingForTheLanguage.Start();
   }

   RenderedEditor RenderedEditorOf(TextDocument document, TextSelection selection) => new(document, selection, DialectWhereNothingIsWritten);

   ///<summary>What is markup in <see cref="Document"/> as the rendered view reads it: <see cref="MarkdownDialect.ForEditing"/>, with front matter where <see cref="ReadsFrontMatter"/> is on, with included code where there are <see cref="CodeFiles"/>, with the images that <see cref="LoadImage"/> has loaded, and with the links that <see cref="DrawLink"/> draws.<br/>
   /// <c>RenderedMarkdown.Of(Document.Text, EffectiveDialect)</c>, such as off the UI thread, has the same <see cref="PlainText"/> as the editor.</summary>
   ///<remarks>It says which images are shown now, and which links are drawn, so get it anew along with the text.</remarks>
   [PublicAPI]
   public MarkdownDialect EffectiveDialect => _renderedEditor?.Rendered.Dialect ?? DialectWhereNothingIsWritten;

   ///<summary>As <see cref="EffectiveDialect"/>, but with all images shown that are loaded, all links and diagrams that are drawn, and all diffs in the <see cref="DiffLayout"/>, wherever the caret is.</summary>
   MarkdownDialect DialectWhereNothingIsWritten
   {
      get
      {
         var dialect = ReadsFrontMatter ? MarkdownDialect.ForEditing.WithFrontMatter : MarkdownDialect.ForEditing;
         if(CodeFiles is not null) dialect = dialect.WithIncludedCode;
         return dialect.WithObjects(new ShownObjects { LoadedImages = RenderedView.SourcesOfLoadedImages, DrawnLinks = RenderedView.DrawnLinks })
                       .WithVisualizations(new ShownVisualizations { DrawableDiagrams = RenderedView.DrawableDescriptions, Diffs = new ShownDiffs { AreSideBySide = DiffLayout == DiffLayout.SideBySide } });
      }
   }

   void StopEditingAsRendered()
   {
      _askingForTheLanguage?.Stop();
      RenderedView.Editor = null;
      _renderedEditor?.Dispose();
      _renderedEditor = null;
   }

   void Show(bool source)
   {
      _askingForTheLanguage?.Stop(); // It gives the focus back, before it's looked for here.
      var hadFocus = IsKeyboardFocusWithin;

      if(source && _renderedEditor is not null) SourceView.TextSelection = _renderedEditor.Selection;
      else _renderedEditor?.GoOnFromTheSource(SourceView.TextSelection);

      SourceView.IsVisible = source;
      ScrollOfTheRenderedView.IsVisible = !source;
      if(hadFocus) FocusTheView();
      BringTheCaretIntoView();
   }
}
