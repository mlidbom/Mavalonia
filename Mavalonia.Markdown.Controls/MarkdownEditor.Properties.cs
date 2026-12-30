using System.Collections.ObjectModel;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Media;
using AvaloniaEdit.Document;
using JetBrains.Annotations;
using Mavalonia.Markdown.CodeInclusions;
using Mavalonia.Markdown.Controls.Rendered;
using Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing.VisualEditing;
using Mavalonia.Markdown.Controls.SpellChecking;

namespace Mavalonia.Markdown.Controls;

partial class MarkdownEditor
{
   ///<summary>The <see cref="AddedCodeLanguages"/> of all editors that the application gives no others.</summary>
   static readonly ObservableCollection<string> CodeLanguagesAddedInAnyEditor = []; // Before the property, which has it as its default.

   [PublicAPI]
   public static readonly StyledProperty<TextDocument> DocumentProperty = AvaloniaProperty.Register<MarkdownEditor, TextDocument>(nameof(Document));
   public static readonly StyledProperty<bool> ShowsSourceProperty = AvaloniaProperty.Register<MarkdownEditor, bool>(nameof(ShowsSource));
   [PublicAPI]
   public static readonly StyledProperty<IReadOnlyList<SourceHighlight>> HighlightsProperty =
      AvaloniaProperty.Register<MarkdownEditor, IReadOnlyList<SourceHighlight>>(nameof(Highlights), [], coerce: Coercion.InsteadOfNull<IReadOnlyList<SourceHighlight>>([]));
   [PublicAPI]
   public static readonly StyledProperty<IReadOnlyList<SourceLink>> LinksProperty =
      AvaloniaProperty.Register<MarkdownEditor, IReadOnlyList<SourceLink>>(nameof(Links), [], coerce: Coercion.InsteadOfNull<IReadOnlyList<SourceLink>>([]));
   public static readonly StyledProperty<Func<Window, Task>?> ShowDiagramWindowProperty = AvaloniaProperty.Register<MarkdownEditor, Func<Window, Task>?>(nameof(ShowDiagramWindow));
   [PublicAPI]
   public static readonly StyledProperty<bool> HasDiagramEditorProperty = AvaloniaProperty.Register<MarkdownEditor, bool>(nameof(HasDiagramEditor), defaultValue: true);
   public static readonly StyledProperty<string?> WatermarkProperty = AvaloniaProperty.Register<MarkdownEditor, string?>(nameof(Watermark));
   [PublicAPI]
   public static readonly StyledProperty<bool> ReadsFrontMatterProperty = MarkdownView.ReadsFrontMatterProperty.AddOwner<MarkdownEditor>();
   [PublicAPI]
   public static readonly StyledProperty<ICodeFiles?> CodeFilesProperty = RenderedMarkdownView.CodeFilesProperty.AddOwner<MarkdownEditor>();
   [PublicAPI]
   public static readonly StyledProperty<Func<string, Task<IImage?>>?> LoadImageProperty = RenderedMarkdownView.LoadImageProperty.AddOwner<MarkdownEditor>();
   [PublicAPI]
   public static readonly StyledProperty<Func<LinkToDraw, LinkDrawing?>?> DrawLinkProperty = RenderedMarkdownView.DrawLinkProperty.AddOwner<MarkdownEditor>();
   [PublicAPI]
   public static readonly StyledProperty<int?> MaxLineLengthProperty = RenderedMarkdownView.MaxLineLengthProperty.AddOwner<MarkdownEditor>();
   [PublicAPI]
   public static readonly StyledProperty<DiffLayout> DiffLayoutProperty = RenderedMarkdownView.DiffLayoutProperty.AddOwner<MarkdownEditor>();
   [PublicAPI]
   public static readonly StyledProperty<int?> MaxDiffLinesProperty = RenderedMarkdownView.MaxDiffLinesProperty.AddOwner<MarkdownEditor>();
   [PublicAPI]
   public static readonly StyledProperty<ObservableCollection<string>> AddedCodeLanguagesProperty =
      AvaloniaProperty.Register<MarkdownEditor, ObservableCollection<string>>(nameof(AddedCodeLanguages), CodeLanguagesAddedInAnyEditor, coerce: Coercion.InsteadOfNull(CodeLanguagesAddedInAnyEditor));
   public static readonly StyledProperty<KeyGesture?> StartNewBlockGestureProperty = AvaloniaProperty.Register<MarkdownEditor, KeyGesture?>(nameof(StartNewBlockGesture), new KeyGesture(Key.Enter));
   public static readonly StyledProperty<KeyGesture?> BreakLineGestureProperty = AvaloniaProperty.Register<MarkdownEditor, KeyGesture?>(nameof(BreakLineGesture), new KeyGesture(Key.Enter, KeyModifiers.Shift));
   public static readonly StyledProperty<KeyGesture?> ToggleBoldGestureProperty = AvaloniaProperty.Register<MarkdownEditor, KeyGesture?>(nameof(ToggleBoldGesture), new KeyGesture(Key.B, PlatformKeys.ControlOrCommand));
   public static readonly StyledProperty<KeyGesture?> ToggleItalicGestureProperty = AvaloniaProperty.Register<MarkdownEditor, KeyGesture?>(nameof(ToggleItalicGesture), new KeyGesture(Key.I, PlatformKeys.ControlOrCommand));
   public static readonly StyledProperty<KeyGesture?> ToggleCodeGestureProperty = AvaloniaProperty.Register<MarkdownEditor, KeyGesture?>(nameof(ToggleCodeGesture), new KeyGesture(Key.E, PlatformKeys.ControlOrCommand));
   public static readonly StyledProperty<KeyGesture?> ToggleStrikethroughGestureProperty = AvaloniaProperty.Register<MarkdownEditor, KeyGesture?>(nameof(ToggleStrikethroughGesture), new KeyGesture(Key.X, PlatformKeys.ControlOrCommand | KeyModifiers.Shift));
   public static readonly StyledProperty<KeyGesture?> ToggleBulletedListGestureProperty = AvaloniaProperty.Register<MarkdownEditor, KeyGesture?>(nameof(ToggleBulletedListGesture), new KeyGesture(Key.D8, PlatformKeys.ControlOrCommand | KeyModifiers.Shift));
   public static readonly StyledProperty<KeyGesture?> ToggleNumberedListGestureProperty = AvaloniaProperty.Register<MarkdownEditor, KeyGesture?>(nameof(ToggleNumberedListGesture), new KeyGesture(Key.D7, PlatformKeys.ControlOrCommand | KeyModifiers.Shift));
   public static readonly StyledProperty<KeyGesture?> ToggleTaskListGestureProperty = AvaloniaProperty.Register<MarkdownEditor, KeyGesture?>(nameof(ToggleTaskListGesture), new KeyGesture(Key.D9, PlatformKeys.ControlOrCommand | KeyModifiers.Shift));
   public static readonly StyledProperty<KeyGesture?> ToggleTaskGestureProperty = AvaloniaProperty.Register<MarkdownEditor, KeyGesture?>(nameof(ToggleTaskGesture));
   public static readonly StyledProperty<KeyGesture?> InsertRowAboveGestureProperty = AvaloniaProperty.Register<MarkdownEditor, KeyGesture?>(nameof(InsertRowAboveGesture), new KeyGesture(Key.Up, PlatformKeys.TableInsertion));
   public static readonly StyledProperty<KeyGesture?> InsertRowBelowGestureProperty = AvaloniaProperty.Register<MarkdownEditor, KeyGesture?>(nameof(InsertRowBelowGesture), new KeyGesture(Key.Down, PlatformKeys.TableInsertion));
   public static readonly StyledProperty<KeyGesture?> InsertColumnLeftGestureProperty = AvaloniaProperty.Register<MarkdownEditor, KeyGesture?>(nameof(InsertColumnLeftGesture), new KeyGesture(Key.Left, PlatformKeys.TableInsertion));
   public static readonly StyledProperty<KeyGesture?> InsertColumnRightGestureProperty = AvaloniaProperty.Register<MarkdownEditor, KeyGesture?>(nameof(InsertColumnRightGesture), new KeyGesture(Key.Right, PlatformKeys.TableInsertion));
   public static readonly StyledProperty<KeyGesture?> CopyAsMarkdownGestureProperty = MarkdownView.CopyAsMarkdownGestureProperty.AddOwner<MarkdownEditor>();
   public static readonly StyledProperty<KeyGesture?> PasteTextGestureProperty = AvaloniaProperty.Register<MarkdownEditor, KeyGesture?>(nameof(PasteTextGesture), new KeyGesture(Key.V, PlatformKeys.ControlOrCommand | KeyModifiers.Shift));
   public static readonly StyledProperty<ISpellChecker?> SpellCheckerProperty = AvaloniaProperty.Register<MarkdownEditor, ISpellChecker?>(nameof(SpellChecker));
   public static readonly StyledProperty<KeyGesture?> FixSpellingGestureProperty = AvaloniaProperty.Register<MarkdownEditor, KeyGesture?>(nameof(FixSpellingGesture), new KeyGesture(Key.Enter, KeyModifiers.Alt));
   public static readonly StyledProperty<KeyGesture?> PasteAsQuoteGestureProperty = AvaloniaProperty.Register<MarkdownEditor, KeyGesture?>(nameof(PasteAsQuoteGesture), new KeyGesture(Key.Q, PlatformKeys.ControlOrCommand | KeyModifiers.Shift));

   [PublicAPI]
   public static readonly RoutedEvent<LinkClickedEventArgs> LinkClickedEvent = MarkdownView.LinkClickedEvent;
   [PublicAPI]
   public static readonly RoutedEvent<PastedEventArgs> PastedEvent = RoutedEvent.Register<MarkdownEditor, PastedEventArgs>(nameof(Pasted), RoutingStrategies.Bubble);
   [PublicAPI]
   public static readonly RoutedEvent<MenuOpeningEventArgs> MenuOpeningEvent = MarkdownView.MenuOpeningEvent;

   ///<summary>Those that <see cref="EffectiveDialect"/> depends on, and so what the rendered view shows of the same text.</summary>
   internal static readonly AvaloniaProperty[] PropertiesThatTheDialectDependsOn = [ReadsFrontMatterProperty, CodeFilesProperty];

   ///<summary>The document. Its text is the markdown, and is all that is edited: the two views show the same text.</summary>
   public TextDocument Document { get => GetValue(DocumentProperty); set => SetValue(DocumentProperty, value); }

   ///<summary>Whether the source is shown, rather than what it's rendered as.</summary>
   public bool ShowsSource { get => GetValue(ShowsSourceProperty); set => SetValue(ShowsSourceProperty, value); }

   ///<summary>
   /// What is highlighted, in both views, such as what a search has found. Where highlights overlap, the last is uppermost.<br/>
   /// The selection is drawn over them all, and the text over the selection.
   ///</summary>
   ///<remarks>
   /// They move with the edits, as the selection does: text typed inside one becomes part of it, and text typed at either end of it doesn't.<br/>
   /// One whose text is all removed goes away. So does one over text that is made bold, which is written anew inside its markup.<br/>
   /// They're over the text they were set over, as far as it's left, which a search may no longer find, or find more of: search anew when the text changes.<br/>
   /// Setting <see cref="Document"/> takes them all away, as they're of the markdown of the document it was.
   ///</remarks>
   public IReadOnlyList<SourceHighlight> Highlights { get => GetValue(HighlightsProperty); set => SetValue(HighlightsProperty, value); }

   ///<summary>
   /// What the application shows as links where the markdown has none, in both views, such as paths that it finds in the text.<br/>
   /// They're drawn in the colour of links, or each in its own <see cref="SourceLink.Foreground"/>, and underlined, solid or dotted as each <see cref="SourceLink.Underline"/> says,<br/>
   /// and are clicked as the links written in the markdown are: see <see cref="LinkClicked"/>.
   ///</summary>
   ///<remarks>
   /// They move with the edits. One whose text is changed goes away, as its target was found for the text that it was, and might be another for the new text.<br/>
   /// So does one over text that is made bold, which is written anew inside its markup. Text typed at either end of one changes nothing about it.<br/>
   /// So find the links anew when the text changes, such as in <see cref="TextDocument.TextChanged"/> of <see cref="Document"/>.<br/>
   /// Setting <see cref="Document"/> takes them all away, as they're of the markdown of the document it was.<br/>
   /// Where one overlaps a link written in the markdown, that is the one that is clicked. Where they overlap one another, the last is.<br/>
   /// The source view shows URLs as links by itself. Where one overlaps a URL, it's shown and clicked rather than the URL.
   ///</remarks>
   public IReadOnlyList<SourceLink> Links { get => GetValue(LinksProperty); set => SetValue(LinksProperty, value); }

   ///<summary>What is shown while the document is empty.</summary>
   public string? Watermark { get => GetValue(WatermarkProperty); set => SetValue(WatermarkProperty, value); }

   ///<summary>Whether YAML between two <c>---</c> lines at the very start of the document is front matter, as in a skill or a memory:<br/>
   /// shown in a box as code is, with YAML's colours, and edited as it is written. Otherwise the first <c>---</c> is a line across the page.</summary>
   ///<remarks>The <c>---</c> lines aren't shown in the rendered view, as the fences of code aren't. They stay in the document, and the source view shows them.</remarks>
   public bool ReadsFrontMatter { get => GetValue(ReadsFrontMatterProperty); set => SetValue(ReadsFrontMatterProperty, value); }

   ///<summary>
   /// The files that a line such as <c>[!code-csharp[](file.cs#region)]</c> includes code from, as in documentation written for docfx: a <see cref="LocalCodeFiles"/> for a document that is a file.<br/>
   /// Null, as it is unless it's set, for none, so that such a line is text as any other.
   ///</summary>
   ///<remarks>
   /// The rendered view shows the line, which is edited as it is written, and below it the code, as soon as it's loaded, and anew when the files change. The code itself isn't in the document, and can't be edited here.<br/>
   /// Where there is no such file, or it has no such region, that is said below the line instead.<br/>
   /// Ctrl and a click on the line, in either view, or on the code raise <see cref="LinkClicked"/>, with the file and the lines in it as the target, such as <c>file.cs#L12-L16</c>.
   ///</remarks>
   public ICodeFiles? CodeFiles { get => GetValue(CodeFilesProperty); set => SetValue(CodeFilesProperty, value); }

   ///<summary>
   /// Loads the image that the markdown says is at a place, for the rendered view to show it in place of its markup, or returns null when there is none to show.<br/>
   /// Null, as it is unless it's set, to load none, so that all images are shown as their markup.
   ///</summary>
   ///<remarks>
   /// An image that is shown is one character to the caret and to the keys that delete. Its description and its address are edited in the source view.<br/>
   /// Until it's loaded, and when there is none to show, its markup is shown, so that a wrong address can be seen and corrected. So is the markup that the caret is in, until the caret leaves it: no image is asked for while its address is being written.<br/>
   /// What an AI writes can hold an image whose address carries what it knows to somebody else, who gets it as soon as the image is loaded. So load only what can't do that, such as files, or images from places that are known.<br/>
   /// An exception in it surfaces on the dispatcher.<br/>
   /// The editor never disposes an image it loads: each stays its loader's to dispose, once no editor shows it any more.
   ///</remarks>
   public Func<string, Task<IImage?>>? LoadImage { get => GetValue(LoadImageProperty); set => SetValue(LoadImageProperty, value); }

   ///<summary>
   /// Gives what the rendered view draws in place of the text of a link that is written in the markdown, such as a chip, or null for a link that is shown as its text.<br/>
   /// Null, as it is unless it's set, to draw none.
   ///</summary>
   ///<remarks>
   /// The document stays as it is, as do <see cref="PlainText"/> and what is copied. See <see cref="RenderedMarkdownView.DrawLink"/> for when it's asked.<br/>
   /// A link that is drawn is one character to the caret and to the keys that delete, and what is typed at its end isn't a part of it. Its text and its address are edited in the source view.<br/>
   /// One that is typed is drawn as soon as its markup is complete. One whose text the caret is in, such as when <see cref="RedrawLinks"/> has it drawn for the first time, is drawn once the caret leaves it.
   ///</remarks>
   public Func<LinkToDraw, LinkDrawing?>? DrawLink { get => GetValue(DrawLinkProperty); set => SetValue(DrawLinkProperty, value); }

   ///<summary>
   /// About how many characters long a line of text may be in the rendered view, however wide the editor is: see <see cref="RenderedMarkdownView.MaxLineLength"/>.<br/>
   /// Null, as it is unless it's set, for lines as long as the editor is wide. The lines of the source view are always that.
   ///</summary>
   public int? MaxLineLength { get => GetValue(MaxLineLengthProperty); set => SetValue(MaxLineLengthProperty, value); }

   ///<summary>How the rendered view shows code in the language <c>diff</c>, when it says that something was removed or added, until a person switches the layout of one of them. That one then keeps the layout that they chose, also when this is set to another.</summary>
   ///<remarks>
   /// Side by side, a diff is only read: to the caret it's one thing, as a diagram is. A person edits it once they've switched it to <see cref="Mavalonia.Markdown.Controls.DiffLayout.Unified"/>, by the switch at it, or in the source view.<br/>
   /// One that a person writes is shown as it's written until the caret leaves it.
   ///</remarks>
   public DiffLayout DiffLayout { get => GetValue(DiffLayoutProperty); set => SetValue(DiffLayoutProperty, value); }

   ///<inheritdoc cref="RenderedMarkdownView.MaxDiffLines"/>
   public int? MaxDiffLines { get => GetValue(MaxDiffLinesProperty); set => SetValue(MaxDiffLinesProperty, value); }

   ///<summary>
   /// The languages that people have added to the list that they choose the language of a new block of code from, each as a fence says it, such as <c>zig</c>.<br/>
   /// The editor adds one when a person says that it's to be in the list, and removes one when they click its ✕ there.
   ///</summary>
   ///<remarks>
   /// Unless it's set, it's one collection that all editors of the application share, so what is added in one editor is in the list of the others, until the application ends.<br/>
   /// For them to be there the next time too, give all editors one collection of the application's own, filled with the languages that it has saved, and save them each time that its <see cref="ObservableCollection{T}.CollectionChanged"/> tells of a change.<br/>
   /// Each is one word that a fence can say, as those that the editor adds are. Choosing one that no fence can say throws.<br/>
   /// It's used on the UI thread only.
   ///</remarks>
#pragma warning disable CA2227 //review: The collection is the application's, which sets it for its editors to share it. It's a styled property, so that a style can.
   public ObservableCollection<string> AddedCodeLanguages { get => GetValue(AddedCodeLanguagesProperty); set => SetValue(AddedCodeLanguagesProperty, value); }
#pragma warning restore CA2227

   ///<summary>
   /// Knows which words are misspelled: the application's own, which can be that of any number of editors. Null, as it is unless it's set, to check no spelling.<br/>
   /// Misspelled words are marked in both views, and corrected from the menu that the right button or the menu key opens on them, or from the one that <see cref="FixSpellingGesture"/> opens.
   ///</summary>
   ///<remarks>
   /// Only the words of a language are checked: not code, addresses, paths, qualified names, HTML and front matter, nor words with a capital or a digit inside, nor text that isn't in Latin letters, nor what is shown as <see cref="Links"/>.<br/>
   /// The word that a person is typing isn't marked before the caret leaves it.
   ///</remarks>
   public ISpellChecker? SpellChecker { get => GetValue(SpellCheckerProperty); set => SetValue(SpellCheckerProperty, value); }

   ///<summary>A person has clicked a link, or an image that is shown. The editor itself opens nothing.</summary>
   ///<remarks>
   /// A click puts the caret in the link too, to edit it, or beside the image. So an application may want to open only what is clicked with Ctrl pressed: see <see cref="LinkClickedEventArgs.KeyModifiers"/>.<br/>
   /// Links are those that markdown has, those that the application shows in <see cref="Links"/>, and, in the source view, URLs too, wherever they are.
   /// </remarks>
   public event EventHandler<LinkClickedEventArgs>? LinkClicked { add => AddHandler(LinkClickedEvent, value); remove => RemoveHandler(LinkClickedEvent, value); }

   ///<summary>
   /// Shows the window that a person edits a diagram in, which the Edit link at the diagram opens. What it returns ends once the window is closed.<br/>
   /// Null, as it is unless it's set, to show it as a dialog of the <see cref="Window"/> that the editor is in. In something else, such as a window of another program, there is no link then.
   ///</summary>
   ///<remarks>The editor puts the source that the person accepts in the document, as one step to undo, also when others have changed the document meanwhile. So the window needn't keep the person from doing anything else.</remarks>
   public Func<Window, Task>? ShowDiagramWindow { get => GetValue(ShowDiagramWindowProperty); set => SetValue(ShowDiagramWindowProperty, value); }

   ///<summary>
   /// Whether a person can edit a diagram itself, by clicking, dragging and typing in it, in the window that the Edit link at the diagram opens. True unless it's set.<br/>
   /// When it's false, and where it isn't Windows, the window has only a picture of the diagram beside its source.
   ///</summary>
   ///<remarks>It takes effect in the windows that are opened after it's set. The diagram editor is a web page, which Microsoft Edge WebView2 Runtime shows. It loads nothing from the network.</remarks>
   [PublicAPI]
   public bool HasDiagramEditor { get => GetValue(HasDiagramEditorProperty); set => SetValue(HasDiagramEditorProperty, value); }

   ///<summary>
   /// What a person has changed in the windows in which they edit the diagrams of <see cref="Document"/>, and has neither accepted nor discarded: one for each such diagram.<br/>
   /// <see cref="DiagramDraftsChanged"/> says when it's another.
   ///</summary>
   ///<remarks>
   /// They aren't in the document, so an application that stores what is being written stores them beside that, to go on with <see cref="EditDiagram"/> later. Read them along with the text, as their <see cref="DiagramDraft.Position"/> is in that.<br/>
   /// One goes away once the person accepts or discards it. It's still here after its window was closed otherwise, such as when the application ends, and when the person edits that diagram again, they go on with it.
   ///</remarks>
   [PublicAPI]
   public IReadOnlyList<DiagramDraft> DiagramDrafts => _diagramWindows.UndecidedDiagrams.GetDrafts(Document);

   ///<summary>Raised each time that <see cref="DiagramDrafts"/> is another as a person edits a diagram, which is with each key that they press.</summary>
   [PublicAPI]
   public event EventHandler? DiagramDraftsChanged;

   ///<summary>Opens the window in which a person edits a diagram, for them to go on with <paramref name="draft"/>, as if they had just changed the diagram into that. When it's open already, it comes to the front as it is.</summary>
   ///<returns>False, and nothing is opened, when no window can be shown, such as before the editor is in one, and when <see cref="Document"/> doesn't have the diagram with its <see cref="DiagramDraft.OriginalSource"/>, or has several and none at the <see cref="DiagramDraft.Position"/>. A new diagram needn't be there.</returns>
   ///<remarks>The diagram of one that <see cref="DiagramDrafts"/> still has is found by its <see cref="DiagramDraft.Id"/>, also when <paramref name="draft"/> is older than that. The person goes on with <paramref name="draft"/> then, which that one becomes.</remarks>
   [PublicAPI]
   public bool EditDiagram(DiagramDraft draft) => _diagramWindows.TryOpen(draft);

   ///<summary>Creates the diagram editor for a window, where that can show one. The specifications set it, as theirs can't.</summary>
   internal Func<TopLevel, DiagramEditor?> CreateDiagramEditor { get; set; } = DiagramEditor.CreateFor;

   ///<summary>A person has clicked a diagram that there's no room for, and that is drawn smaller than it is.<br/>
   /// The editor itself opens nothing: a <see cref="MarkdownView"/> of the block in a wider place shows the diagram larger.</summary>
   ///<remarks>
   /// It's the counterpart of <see cref="MarkdownView.OpenCodeBlockRequested"/>, but without an Open button: other code is there to be edited, and a diagram has an Edit link.<br/>
   /// Without a subscriber, a click on a diagram only puts the caret beside it, as it does with one too.
   ///</remarks>
   public event EventHandler<OpenCodeBlockRequestedEventArgs>? OpenCodeBlockRequested
   {
      add { _openCodeBlockRequested += value; ShowWhetherCodeCanBeOpened(); }
      remove { _openCodeBlockRequested -= value; ShowWhetherCodeCanBeOpened(); }
   }

   EventHandler<OpenCodeBlockRequestedEventArgs>? _openCodeBlockRequested;

   ///<summary>The rendered view shows that a diagram can be clicked only while the application opens it.</summary>
   void ShowWhetherCodeCanBeOpened() => RenderedView.OpenCodeBlock = _openCodeBlockRequested is {} request ? block => request(this, new OpenCodeBlockRequestedEventArgs(block)) : null;

   ///<summary>A person has pasted, in either view, by a key, the menu, or <see cref="Paste"/>, <see cref="PasteText"/> or <see cref="PasteAsQuote"/>. Not when nothing was pasted.</summary>
   ///<remarks>Such as for an application that sends what was pasted apart from what was typed.</remarks>
   public event EventHandler<PastedEventArgs>? Pasted { add => AddHandler(PastedEvent, value); remove => RemoveHandler(PastedEvent, value); }

   ///<summary>The menu that the right button or the menu key opens is opening. The application can add its own items to a section of it, such as <see cref="MenuOpeningEventArgs.Clipboard"/>, or anywhere in <see cref="MenuOpeningEventArgs.Items"/>.</summary>
   ///<remarks>
   /// It's the same event as that of <see cref="MarkdownView"/>, so one handler on what both are in is enough.<br/>
   /// The event isn't raised while the application has given the editor a menu of its own, in <c>ContextMenu</c> or <c>ContextFlyout</c>.
   /// </remarks>
   public event EventHandler<MenuOpeningEventArgs>? MenuOpening { add => AddHandler(MenuOpeningEvent, value); remove => RemoveHandler(MenuOpeningEvent, value); }

   ///<summary>The keys that start a new block, such as a paragraph or a list item, in the rendered view. Null for none.</summary>
   public KeyGesture? StartNewBlockGesture { get => GetValue(StartNewBlockGestureProperty); set => SetValue(StartNewBlockGestureProperty, value); }

   ///<summary>The keys that break the line inside a block, in the rendered view. Null for none.</summary>
   public KeyGesture? BreakLineGesture { get => GetValue(BreakLineGestureProperty); set => SetValue(BreakLineGestureProperty, value); }

   ///<summary>The keys that make text bold, or no longer bold, in either view. Null for none.</summary>
   public KeyGesture? ToggleBoldGesture { get => GetValue(ToggleBoldGestureProperty); set => SetValue(ToggleBoldGestureProperty, value); }

   ///<summary>The keys that make text italic, or no longer italic, in either view. Null for none.</summary>
   public KeyGesture? ToggleItalicGesture { get => GetValue(ToggleItalicGestureProperty); set => SetValue(ToggleItalicGestureProperty, value); }

   ///<summary>The keys that make text code, or no longer code, in either view. Null for none.</summary>
   public KeyGesture? ToggleCodeGesture { get => GetValue(ToggleCodeGestureProperty); set => SetValue(ToggleCodeGestureProperty, value); }

   ///<summary>The keys that strike text through, or no longer do, in either view. Null for none.</summary>
   public KeyGesture? ToggleStrikethroughGesture { get => GetValue(ToggleStrikethroughGestureProperty); set => SetValue(ToggleStrikethroughGestureProperty, value); }

   ///<summary>The keys that make the paragraphs and headings that are selected, or that the caret is in, items of a bulleted list, or no longer so, in either view. Null for none.</summary>
   ///<remarks>The key is the one that types 8 without Shift, whatever Shift+8 types: <c>(</c> on a Swedish keyboard, for one.</remarks>
   public KeyGesture? ToggleBulletedListGesture { get => GetValue(ToggleBulletedListGestureProperty); set => SetValue(ToggleBulletedListGestureProperty, value); }

   ///<summary>The keys that make the paragraphs and headings that are selected, or that the caret is in, items of a numbered list, or no longer so, in either view. Null for none.</summary>
   ///<remarks>The key is the one that types 7 without Shift, whatever Shift+7 types.</remarks>
   public KeyGesture? ToggleNumberedListGesture { get => GetValue(ToggleNumberedListGestureProperty); set => SetValue(ToggleNumberedListGestureProperty, value); }

   ///<summary>The keys that make the paragraphs that are selected, or that the caret is in, tasks, or ordinary paragraphs again, in either view: see <see cref="ToggleTaskList"/>. Null for none.</summary>
   ///<remarks>The key is the one that types 9 without Shift, whatever Shift+9 types.</remarks>
   public KeyGesture? ToggleTaskListGesture { get => GetValue(ToggleTaskListGestureProperty); set => SetValue(ToggleTaskListGestureProperty, value); }

   ///<summary>The keys that tick the task that the caret is in, or take the tick away, in either view, as a click on its box does in the rendered one. The caret stays where it is. Null, as it is unless it's set, for none.</summary>
   ///<remarks>Where the caret is in no task, the keys go on to the application. So with Ctrl+Enter here, an application that sends what is written with that gets it everywhere but in a task.</remarks>
   public KeyGesture? ToggleTaskGesture { get => GetValue(ToggleTaskGestureProperty); set => SetValue(ToggleTaskGestureProperty, value); }

   ///<summary>The keys that insert a row above the one that the caret is in, in the table that it's in, in the rendered view, or as many as are selected: Shift, Alt and the up arrow key unless it's set. Null for none.</summary>
   public KeyGesture? InsertRowAboveGesture { get => GetValue(InsertRowAboveGestureProperty); set => SetValue(InsertRowAboveGestureProperty, value); }

   ///<summary>The keys that insert a row below the one that the caret is in, in the table that it's in, in the rendered view, or as many as are selected: Shift, Alt and the down arrow key unless it's set. Null for none.</summary>
   public KeyGesture? InsertRowBelowGesture { get => GetValue(InsertRowBelowGestureProperty); set => SetValue(InsertRowBelowGestureProperty, value); }

   ///<summary>The keys that insert a column to the left of the one that the caret is in, in the table that it's in, in the rendered view, or as many as are selected: Shift, Alt and the left arrow key unless it's set. Null for none.</summary>
   public KeyGesture? InsertColumnLeftGesture { get => GetValue(InsertColumnLeftGestureProperty); set => SetValue(InsertColumnLeftGestureProperty, value); }

   ///<summary>The keys that insert a column to the right of the one that the caret is in, in the table that it's in, in the rendered view, or as many as are selected: Shift, Alt and the right arrow key unless it's set. Null for none.</summary>
   public KeyGesture? InsertColumnRightGesture { get => GetValue(InsertColumnRightGestureProperty); set => SetValue(InsertColumnRightGestureProperty, value); }

   ///<summary>The keys that copy what is selected with its markdown as the text, in either view: see <see cref="CopyAsMarkdown"/>. Null for none.</summary>
   public KeyGesture? CopyAsMarkdownGesture { get => GetValue(CopyAsMarkdownGestureProperty); set => SetValue(CopyAsMarkdownGestureProperty, value); }

   ///<summary>The keys that paste only the text of what is on the clipboard, when that is rich text. Null for none.</summary>
   public KeyGesture? PasteTextGesture { get => GetValue(PasteTextGestureProperty); set => SetValue(PasteTextGestureProperty, value); }

   ///<summary>The keys that open a menu of what the misspelled word that the caret is in, or at an end of, may have been meant to be, in either view: Alt+Enter unless it's set. Null for none.</summary>
   ///<remarks>
   /// The first suggestion is selected, for Enter to put it in place of the word, and each is chosen by its number too. A word that is still being typed is checked then.<br/>
   /// Where the caret is in no misspelled word, the keys go on to the application. The exception is a word that the <see cref="SpellChecker"/> hasn't said yet that it's right, unless it says so at once.
   ///</remarks>
   public KeyGesture? FixSpellingGesture { get => GetValue(FixSpellingGestureProperty); set => SetValue(FixSpellingGestureProperty, value); }

   ///<summary>The keys that paste what is on the clipboard as a quote. Null for none.</summary>
   public KeyGesture? PasteAsQuoteGesture { get => GetValue(PasteAsQuoteGestureProperty); set => SetValue(PasteAsQuoteGestureProperty, value); }
}
