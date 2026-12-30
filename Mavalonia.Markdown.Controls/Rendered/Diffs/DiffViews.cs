using Avalonia;
using Avalonia.Collections;
using Avalonia.LogicalTree;
using Avalonia.Media;
using Avalonia.VisualTree;
using Mavalonia.Markdown.Controls.Links;
using Mavalonia.Markdown.Controls.Rendered.Layouts;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Rendered.Diffs;

///<summary>The views of the diffs that a <see cref="RenderedMarkdownView"/> shows side by side. Each is a control over the place that the layout leaves for it.</summary>
sealed class DiffViews
{
   ///<summary>Left on either side of a diff, for the caret beside it to be seen.</summary>
   static readonly Thickness CaretMargin = new(2, 0);

   readonly RenderedMarkdownView _markdown;
   readonly IAvaloniaList<Visual> _visualChildren;
   readonly IAvaloniaList<ILogical> _logicalChildren;

   ///<summary>What the <see cref="_views"/> are of. Null before the first.</summary>
   RenderedMarkdown? _rendered;

   Dictionary<DiffBlock, DiffView> _views = [];

   ///<param name="markdown">Shows them.</param>
   ///<param name="visualChildren">Those of <paramref name="markdown"/>.</param>
   ///<param name="logicalChildren">Those of <paramref name="markdown"/> too.</param>
   internal DiffViews(RenderedMarkdownView markdown, IAvaloniaList<Visual> visualChildren, IAvaloniaList<ILogical> logicalChildren)
   {
      _markdown = markdown;
      _visualChildren = visualChildren;
      _logicalChildren = logicalChildren;
   }

   internal bool IsEmpty => _views.Count == 0;

   ///<summary>The height that a <see cref="CodeWindow"/> has for its only diff, whatever <see cref="RenderedMarkdownView.MaxDiffLines"/> says. Null anywhere else.</summary>
   internal double? AvailableHeight
   {
      get;
      set
      {
         if(field.Equals(value)) return;

         field = value;
         InvalidateMeasure();
      }
   }

   ///<summary>How high each of them is at most.</summary>
   double MaxHeight => AvailableHeight ?? (_markdown.MaxDiffLines is {} lines ? DiffSideView.GetHeightOfLines(lines, _markdown.Appearance.CodeLineHeight) : double.PositiveInfinity);

   ///<summary>Has a view for each diff in <paramref name="rendered"/>. One of the same code as before is the same, and stays where a person has scrolled it.</summary>
   internal void Show(RenderedMarkdown rendered)
   {
      if(rendered == _rendered) return;

      _rendered = rendered;
      var unused = _views.Values.ToList();
      _views = rendered.Blocks.OfType<DiffBlock>().ToDictionary(it => it, TakeOrCreate);
      foreach(var view in unused) Remove(view);

      DiffView TakeOrCreate(DiffBlock diff)
      {
         if(unused.Find(it => it.Code == diff.Text.Value) is not {} view) return Add(new DiffView(diff, _markdown, () => MaxHeight));

         unused.Remove(view);
         return view;
      }
   }

   ///<summary>Under the other children, such as the buttons of code.</summary>
   DiffView Add(DiffView view)
   {
      _logicalChildren.Add(view);
      _visualChildren.Insert(0, view);
      return view;
   }

   void Remove(DiffView view)
   {
      _logicalChildren.Remove(view);
      _visualChildren.Remove(view);
      view.Dispose();
   }

   ///<inheritdoc cref="DiffView.MeasureRoom"/>
   ///<param name="diff">One of those that are shown.</param>
   ///<param name="width">The width that is available for it.</param>
   internal Size MeasureRoom(DiffBlock diff, double width)
   {
      var room = _views.Values.First(it => it.Code == diff.Text.Value).MeasureRoom(width); // The layout of a text is used again for a later block of the same text, so this may be an earlier one.
      return double.IsInfinity(width) ? room.Inflate(CaretMargin) : room;
   }

   ///<summary>Whether the layout is to leave other room for any of them than it has.</summary>
   internal bool NeedOtherRoom() => _views.Values.Any(it => it.NeedsOtherRoom());

   ///<summary>To be done when how high a diff may be is another.</summary>
   internal void InvalidateMeasure()
   {
      foreach(var view in _views.Values) view.InvalidateMeasure();
   }

   ///<summary>Puts each view where <paramref name="layout"/> has left room for it.</summary>
   internal void Arrange(DocumentLayout layout)
   {
      foreach(var (diff, view) in _views) view.Arrange(layout.BoundsOf(diff).Deflate(CaretMargin));
   }

   ///<summary>Shows which of the diffs are selected, when <paramref name="selected"/> is.</summary>
   internal void ShowSelection(SourceRange selected)
   {
      foreach(var (diff, view) in _views) view.IsSelected = selected.Length > 0 && selected.Start <= diff.Text.Source.Start && selected.End >= diff.Text.Source.End;
   }

   ///<summary>Shows those of <paramref name="highlights"/> that are over any of the diffs.</summary>
   internal void ShowHighlights(PartsByBlock<IBrush> highlights)
   {
      foreach(var (diff, view) in _views) view.ShowHighlights(highlights.In(diff));
   }

   ///<summary>Shows those of <paramref name="links"/> that are over any of the diffs.</summary>
   internal void ShowLinks(PartsByBlock<LinkOfTheApplication> links)
   {
      foreach(var (diff, view) in _views) view.ShowLinks(links.In(diff));
   }

   ///<summary>Where the link at <paramref name="point"/> of the markdown leads. Null when there is none in a diff there.</summary>
   internal LinkDestination? FindLinkDestination(Point point) =>
      _views.Values.FirstOrDefault(it => it.Bounds.Contains(point)) is {} view ? view.FindLinkDestination(point - view.Bounds.Position) : null;

   ///<returns>Where a person sees <paramref name="part"/> of a diff in the markdown. Empty when it isn't in view.</returns>
   internal IReadOnlyList<Rect> FindVisibleBounds(PartOfABlock part)
   {
      var view = _views[(DiffBlock)part.Block];
      return [..view.FindVisibleBounds(part).Select(it => it.Translate(view.Bounds.Position))];
   }

   ///<summary>Scrolls the diffs to those of <paramref name="parts"/> that are in them: see <see cref="DiffView.ScrollTo"/>.</summary>
   internal void ScrollTo(IEnumerable<PartOfABlock> parts)
   {
      foreach(var part in parts)
         if(part.Block is DiffBlock diff) _views[diff].ScrollTo(part);
   }

   ///<summary>Whether <paramref name="source"/>, such as of an event, is in any of the views.</summary>
   internal bool Contains(object? source) => source is Visual visual && _views.Values.Any(it => it == visual || it.IsVisualAncestorOf(visual));
}
