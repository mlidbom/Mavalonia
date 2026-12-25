namespace Mavalonia.Markdown.Controls.Rendered.Layouts.Texts;

///<summary>The layouts of a text, in lines at the widths that it has been needed at lately.</summary>
///<remarks>
/// Most texts fit on their lines, so that a layout of them is the same at any other width that they fit in too.
/// </remarks>
class LayoutsOfAText : IDisposable
{
   const int MostLayoutsKeptBesidesThoseInUse = 1;

   readonly Func<double, RunsOfABlock> _runsWithImagesOfWidth;
   readonly bool _hasImages;

   ///<summary>The one needed latest last.</summary>
   readonly List<(WidthLimits Limits, LaidOutText Text)> _layouts = [];

   ///<summary>How many of the last layouts are in use. The same text may be in several places that are of different widths.</summary>
   int _countInUse;

   ///<param name="runsWithImagesOfWidth">The runs of the text, where its images may be so wide.</param>
   ///<param name="hasImages">Whether it has images, whose runs are others where they may be of another width.</param>
   internal LayoutsOfAText(Func<double, RunsOfABlock> runsWithImagesOfWidth, bool hasImages)
   {
      _runsWithImagesOfWidth = runsWithImagesOfWidth;
      _hasImages = hasImages;
   }

   ///<summary>To be done when all texts are to be laid out anew, so that no layout is in use any more.</summary>
   internal void StartAnew() => _countInUse = 0;

   internal LaidOutText Within(WidthLimits limits)
   {
      var index = _layouts.FindIndex(it => it.Limits == limits || (!_hasImages && it.Text.WidthIncludingTrailingWhitespace <= Math.Min(limits.OfLines, it.Limits.OfLines) && !it.Text.IsWrapped));
      return index < 0 ? UseANewOne(limits) : UseAgain(index);
   }

   LaidOutText UseANewOne(WidthLimits limits)
   {
      var text = new LaidOutText(_runsWithImagesOfWidth(limits.OfImages), limits.OfLines);
      Use((limits, text));
      return text;
   }

   LaidOutText UseAgain(int index)
   {
      var layout = _layouts[index];
      if(index >= _layouts.Count - _countInUse) return layout.Text;

      _layouts.RemoveAt(index);
      Use(layout);
      return layout.Text;
   }

   void Use((WidthLimits Limits, LaidOutText Text) layout)
   {
      _layouts.Add(layout);
      _countInUse++;
      while(_layouts.Count > _countInUse + MostLayoutsKeptBesidesThoseInUse) ForgetTheOldest();
   }

   void ForgetTheOldest()
   {
      _layouts[0].Text.Dispose();
      _layouts.RemoveAt(0);
   }

   public void Dispose()
   {
      while(_layouts.Count > 0) ForgetTheOldest();
   }
}
