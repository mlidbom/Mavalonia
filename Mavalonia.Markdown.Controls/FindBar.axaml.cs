using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Metadata;
using Avalonia.Input;
using Mavalonia.Markdown.Controls.Finding;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls;

///<summary>
/// Finds text in a <see cref="MarkdownEditor"/>: a box to type what to find in, how many matches there are, and buttons to go from one to the next.<br/>
/// It isn't seen until a person opens it, with <see cref="OpenGesture"/> in the <see cref="Editor"/>, or the application does, with <see cref="Open"/>.
///</summary>
///<remarks>
/// It finds in the text that is seen: that without markup in the rendered view, and the markdown in the source view.<br/>
/// It highlights the matches, over the application's own <see cref="MarkdownEditor.Highlights"/>. The one that it goes to is what is selected in the editor, and looks as any selection does.<br/>
/// It finds anew as the text changes and as the other view is shown.<br/>
/// Letters match whether they're upper or lower case, and white space matches any other, so that a phrase is found also where it goes on to the next line.<br/>
/// Put it above the editor, such as with <c>DockPanel.Dock="Top"</c>: there it's never over a match.
///</remarks>
[PseudoClasses(PseudoClassWhileOpen)]
#pragma warning disable CA1001 //review: A control is never disposed: its life in a window ends as it is detached from the visual tree. It has its _matches only while attached, and disposes them as it is detached (OnDetachedFromVisualTree), so the document stops keeping the control alive.
public partial class FindBar : UserControl
#pragma warning restore CA1001
{
   const string PseudoClassWhileOpen = ":open";

   ///<summary>A person who has selected more than this, and then opens the bar, isn't looking for all of it.</summary>
   const int LongestSelectionToFind = 200;

   readonly KeyboardInput _keyboard;

   ///<summary>The matches in the <see cref="Editor"/>. Null while the bar is closed, isn't in a window, or has no editor.</summary>
   MatchesInAnEditor? _matches;

   public FindBar()
   {
      InitializeComponent();
      _keyboard = new KeyboardInput(this, Box);
      Box.PropertyChanged += (_, change) =>
      {
         if(change.Property == TextBox.TextProperty) FindWhatIsTyped();
      };
   }

   bool CanFind => TopLevel.GetTopLevel(this) is not null && Editor is not null;

   TextToFind TextInTheBox => new(Box.Text ?? "");

   ///<summary>What is selected in the <see cref="Editor"/>, as it's typed in the box. Null when that is nothing, more than <see cref="LongestSelectionToFind"/>, or has an image in it, which can't be typed.</summary>
   string? SelectedTextToFind => TextToFind.OnOneLine(Editor!.SelectedText) is { Length: > 0 and <= LongestSelectionToFind } selected && !selected.Contains(InlineObject.StandIn, StringComparison.Ordinal) ? selected : null;

   ///<summary>
   /// Opens the bar, if it isn't open already, and puts the keyboard focus in its box. What is selected in the <see cref="Editor"/> becomes the text to find.<br/>
   /// With nothing selected, or a long text, it's what was looked for last.
   ///</summary>
   ///<remarks>Only while the bar is in a window, and has an <see cref="Editor"/>.</remarks>
   public void Open()
   {
      var matches = OpenAndFind();
      if(!IsKeyboardFocusWithin && SelectedTextToFind is {} selected)
      {
         Box.Text = selected;
         matches.SelectTheFirstFromTheSelectionOn(); // Also when the box had that text already, so that nothing was found anew.
      }

      GoToTheBox();
   }

   void GoToTheBox()
   {
      UpdateLayout(); // The box can't have the focus before it's laid out.
      Box.Focus();
      Box.SelectAll();
   }

   ///<summary>Closes the bar, and highlights nothing any more. If the bar has the keyboard focus, the <see cref="Editor"/> gets it.</summary>
   public void Close()
   {
      var hadFocus = IsKeyboardFocusWithin;
      IsOpen = false;
      if(hadFocus) Editor?.FocusTheView();
   }

   ///<summary>
   /// Selects the match after the selected one in the <see cref="Editor"/>, or after where the caret is when none is selected, and scrolls to it. After the last, that's the first.<br/>
   /// It opens the bar, if it isn't open already, and leaves the keyboard focus where it is. With nothing to find, it does what <see cref="Open"/> does.
   ///</summary>
   ///<inheritdoc cref="Open" path="/remarks"/>
   public void SelectNextMatch() => SelectAMatch(it => it.SelectNext());

   ///<summary>Does what <see cref="SelectNextMatch"/> does, with the match before. Before the first, that's the last.</summary>
   ///<inheritdoc cref="Open" path="/remarks"/>
   public void SelectPreviousMatch() => SelectAMatch(it => it.SelectPrevious());

   void SelectAMatch(Action<MatchesInAnEditor> select)
   {
      if(TextInTheBox.IsEmpty) Open();
      else select(OpenAndFind());
   }

   ///<returns>The matches of the text in the box.</returns>
   MatchesInAnEditor OpenAndFind()
   {
      if(!CanFind) throw new InvalidOperationException($"A {nameof(FindBar)} finds only while it's in a window and has an {nameof(Editor)}.");

      IsOpen = true;
      return _matches!;
   }

   void FindWhatIsTyped()
   {
      if(_matches is not {} matches) return;

      matches.TextToFind = TextInTheBox;
      matches.SelectTheFirstFromTheSelectionOn();
   }

   protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
   {
      base.OnPropertyChanged(change);
      if(change.Property == EditorProperty)
      {
         change.GetOldValue<MarkdownEditor?>()?.RemoveHandler(KeyDownEvent, TakeAKeyOfTheEditor);
         change.GetNewValue<MarkdownEditor?>()?.AddHandler(KeyDownEvent, TakeAKeyOfTheEditor);
         FindInTheEditorIfOpen();
      }
      else if(change.Property == IsOpenProperty)
      {
         PseudoClasses.Set(PseudoClassWhileOpen, IsOpen);
         FindInTheEditorIfOpen();
      }
      else if(change.Property == MatchBrushProperty) ShowTheMatches();
   }

   protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
   {
      base.OnAttachedToVisualTree(e);
      FindInTheEditorIfOpen();
   }

   ///<summary>The document may outlive the bar, and must not keep it alive.</summary>
   protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
   {
      base.OnDetachedFromVisualTree(e);
      StopFinding();
   }

   void FindInTheEditorIfOpen()
   {
      StopFinding();
      if(!IsOpen || !CanFind) return;

      _matches = new MatchesInAnEditor(Editor!, TextInTheBox);
      _matches.Changed += ShowTheMatches;
      ShowTheMatches();
   }

   void StopFinding()
   {
      _matches?.Dispose();
      _matches = null;
   }

   void ShowTheMatches()
   {
      if(_matches is not {} matches) return;

      CountOfMatches.Text = Describe(matches);
      matches.Highlight(MatchBrush);
   }

   static string Describe(MatchesInAnEditor matches) => (matches.Count, matches.IndexOfTheSelected) switch
   {
      _ when matches.TextToFind.IsEmpty => "",
      (0, _) => "No matches",
      (var count, {} selected) => $"{selected + 1} of {count}",
      (1, _) => "1 match",
      var (count, _) => $"{count} matches"
   };

   protected override void OnKeyDown(KeyEventArgs e)
   {
      base.OnKeyDown(e);
      _keyboard.Press(e);
   }

   ///<summary>The editor has had the key first, and had no use for it. While the bar is out of the window, as when the application has taken it away, the key goes on to the application.</summary>
   void TakeAKeyOfTheEditor(object? sender, KeyEventArgs e)
   {
      if(CanFind) _keyboard.Press(e);
   }
}
