using Avalonia;
using Avalonia.Media;
using AvaloniaEdit.Document;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Controls.Finding;

///<summary>
/// Where a <see cref="TextToFind"/> is in what a <see cref="MarkdownEditor"/> shows: in the text without markup in the rendered view, and in the markdown in the source view.<br/>
/// It's found anew as the text changes, as an image is shown where its markup was or a diagram where its code was, and as the other view is shown, until this is disposed.
///</summary>
///<remarks>Until then, the document keeps this alive, and it may outlive the editor.</remarks>
sealed class MatchesInAnEditor : IDisposable
{
   readonly MarkdownEditor _editor;

   ///<summary>In the order of the markdown.</summary>
   SourceRange[] _matches = [];

   internal MatchesInAnEditor(MarkdownEditor editor, TextToFind text)
   {
      _editor = editor;
      TextToFind = text;
      _editor.Document.TextChanged += FindAnew;
      _editor.ShownOtherwise += FindAnew;
      _editor.PropertyChanged += FindAnewWhenAnotherTextIsShown;
      _editor.SelectionChanged += SeeWhichIsSelected;
   }

   ///<summary>Tells that the matches may be others than they were, or that another of them is selected.</summary>
   internal event Action? Changed;

   internal TextToFind TextToFind
   {
      get;
      set
      {
         field = value;
         FindAnew();
      }
   }

   internal int Count => _matches.Length;

   ///<summary>The index of the match that is what is selected in the editor. Null when none is, such as once a person has clicked elsewhere.</summary>
   internal int? IndexOfTheSelected { get; private set; }

   ///<summary>The match that this selected last, and what of the markdown was selected by that: more than the match when it's in a diff that is shown side by side, which is only selected as a whole. Null before the first.</summary>
   (SourceRange Match, SourceRange Selected)? _latest;

   void FindAnew()
   {
      _matches = [..Find().Where(it => it.Length > 0).Distinct()]; // A line break between two blocks has no markdown of its own, and several chars may be shown from the same markdown.
      IndexOfTheSelected = IndexOfWhatIsSelected();
      Changed?.Invoke();
   }

   IEnumerable<SourceRange> Find()
   {
      if(_editor.ShowsSource) return TextToFind.RangesIn(_editor.Document.Text).Select(it => new SourceRange(it.Start, it.End));

      var plainText = _editor.PlainText;
      return TextToFind.RangesIn(plainText.Value).Select(plainText.SourceOf);
   }

   void SeeWhichIsSelected()
   {
      if(IndexOfWhatIsSelected() is var index && index == IndexOfTheSelected) return;

      IndexOfTheSelected = index;
      Changed?.Invoke();
   }

   int? IndexOfWhatIsSelected()
   {
      var selected = _editor.Selection.Range;
      return Array.IndexOf(_matches, _latest is {} latest && latest.Selected == selected ? latest.Match : selected) is var index and >= 0 ? index : null;
   }

   ///<summary>Selects the first match that starts where the selection does or after it, such as while a person types what to find. The first of all when there is none.</summary>
   internal void SelectTheFirstFromTheSelectionOn() => Select(IndexOfTheFirstFrom(_editor.Selection.Start));

   ///<summary>Selects the match after the selected one, or after what else is selected. After the last, that's the first.</summary>
   internal void SelectNext() => Select(IndexOfTheSelected + 1 ?? IndexOfTheFirstFrom(_editor.Selection.End));

   ///<summary>Selects the match before the selected one, or before what else is selected. Before the first, that's the last.</summary>
   internal void SelectPrevious() => Select((IndexOfTheSelected ?? IndexOfTheFirstFrom(_editor.Selection.Start)) - 1);

   ///<summary>The index of the first match that starts at <paramref name="offset"/> or after it. <see cref="Count"/> when none does.</summary>
   int IndexOfTheFirstFrom(int offset) => _matches.BinarySearchForTheFirst(it => it.Start >= offset);

   ///<param name="index">One before the first is that of the last, and one after the last that of the first.</param>
   void Select(int index)
   {
      if(Count == 0) return;

      var match = _matches[(index + Count) % Count];
      _editor.Selection = new TextSelection(match.Start, match.End);
      _latest = (match, _editor.Selection.Range);
      SeeWhichIsSelected();
      _editor.BringIntoView(match);
   }

   ///<summary>Highlights the matches in the editor with <paramref name="brush"/>, other than one that is what is selected: that has the colour of the selection, which would be blended with it.</summary>
   internal void Highlight(IBrush brush) => _editor.HighlightedMatches = [.._matches.Where(it => it != _editor.Selection.Range).Select(it => new SourceHighlight(it, brush))];

   void FindAnew(object? sender, EventArgs change) => FindAnew();

   void FindAnewWhenAnotherTextIsShown(object? sender, AvaloniaPropertyChangedEventArgs change)
   {
      if(change.Property == MarkdownEditor.DocumentProperty)
      {
         change.GetOldValue<TextDocument>().TextChanged -= FindAnew;
         change.GetNewValue<TextDocument>().TextChanged += FindAnew;
         FindAnew();
      }
      else if(change.Property == MarkdownEditor.ShowsSourceProperty || MarkdownEditor.PropertiesThatTheDialectDependsOn.Contains(change.Property)) FindAnew();
   }

   ///<summary>Nothing is highlighted in the editor any more.</summary>
   public void Dispose()
   {
      _editor.Document.TextChanged -= FindAnew;
      _editor.ShownOtherwise -= FindAnew;
      _editor.PropertyChanged -= FindAnewWhenAnotherTextIsShown;
      _editor.SelectionChanged -= SeeWhichIsSelected;
      _editor.HighlightedMatches = [];
   }
}
