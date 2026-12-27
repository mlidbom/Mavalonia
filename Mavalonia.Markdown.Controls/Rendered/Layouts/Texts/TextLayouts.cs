using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using Mavalonia.Markdown.Controls.Rendered.Diagrams.Captions;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Rendered.Layouts.Texts;

///<summary>The layouts of the texts of blocks. Laying out text is slow, so the layout of a text that looks the same as before is used again.</summary>
partial class TextLayouts : IDisposable
{
   readonly MarkdownAppearance _appearance;
   Dictionary<Looks, LayoutsOfAText> _used = [];
   Dictionary<Looks, LayoutsOfAText> _usedBefore = [];
   readonly Dictionary<string, TextLayout> _listMarkers = [];
   readonly Dictionary<DiagramType, DiagramCaption> _captions = [];
   readonly Lazy<double> _maxLineWidth;

   internal TextLayouts(MarkdownAppearance appearance)
   {
      _appearance = appearance;
      _maxLineWidth = new Lazy<double>(() => appearance.MaxLineLength is {} length ? TypicalText.WidthOf(length, appearance) : double.PositiveInfinity);
   }

   ///<summary>How wide a line of text may be for its length to be within <see cref="MarkdownAppearance.MaxLineLength"/>. Infinite when any length is.</summary>
   internal double MaxLineWidth => _maxLineWidth.Value;

   ///<summary>Does <paramref name="layOut"/>, and then forgets the layouts of the texts that it didn't use.</summary>
   internal TResult Use<TResult>(Func<TResult> layOut)
   {
      (_usedBefore, _used) = (_used, []);
      var result = layOut();
      foreach(var (looks, text) in _usedBefore)
         if(!_used.ContainsKey(looks)) text.Dispose();

      _usedBefore = [];
      return result;
   }

   internal LaidOutText Of(RenderedBlock block, WidthLimits limits)
   {
      var looks = Looks.Of(block, _appearance);
      if(!_used.TryGetValue(looks, out var text)) _used[looks] = text = UsedBefore(looks) ?? new LayoutsOfAText(widthOfImages => new RunsOfABlock(block, _appearance, widthOfImages, WidthOfTheBoxBeforeTheTextOf(block)), looks.HasImages);

      return text.Within(limits);
   }

   LayoutsOfAText? UsedBefore(Looks looks)
   {
      if(!_usedBefore.TryGetValue(looks, out var text)) return null;

      text.StartAnew();
      return text;
   }

   internal TextLayout OfListMarker(string marker)
   {
      if(!_listMarkers.TryGetValue(marker, out var layout)) _listMarkers[marker] = layout = new TextLayout(marker, new Typeface(_appearance.FontFamily), _appearance.FontSize, _appearance.FaintForeground);
      return layout;
   }

   internal DiagramCaption OfCaption(DiagramType type)
   {
      if(!_captions.TryGetValue(type, out var caption)) _captions[type] = caption = new DiagramCaption(type, _appearance);
      return caption;
   }

   ///<summary>The box of <paramref name="task"/>, which looks as it does in a text that is only read.</summary>
   internal DrawnBox BoxOf(TaskParagraph task) => new(task.Box, new GenericTextRunProperties(new Typeface(_appearance.FontFamily), _appearance.FontSize, foregroundBrush: _appearance.Foreground));

   ///<summary>How wide the box of a task and the space after it are, which are to the left of all lines of its text. 0 when <paramref name="block"/> is no task.</summary>
   internal double WidthOfTheBoxBeforeTheTextOf(RenderedBlock block) => block is TaskParagraph || block.IsATaskThatIsOnlyRead ? DrawnBox.SideAt(_appearance.FontSize) + OfListMarker(" ").WidthIncludingTrailingWhitespace : 0;

   public void Dispose()
   {
      foreach(var text in _used.Values) text.Dispose();
      foreach(var layout in _listMarkers.Values) layout.Dispose();
      foreach(var caption in _captions.Values) caption.Dispose();
   }
}
