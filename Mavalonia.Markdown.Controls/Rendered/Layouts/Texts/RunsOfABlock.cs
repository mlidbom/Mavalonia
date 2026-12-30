using Avalonia.Media;
using Avalonia.Media.TextFormatting;
using Mavalonia.Markdown.Controls.Links;
using Mavalonia.Markdown.Controls.Rendered.CodeColours;
using Mavalonia.Markdown.Rendering.Blocks;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Controls.Rendered.Layouts.Texts;

///<summary>The runs that the text of a block is drawn as.</summary>
class RunsOfABlock
{
   ///<summary>Shows the empty line after a line break at the end of a text, without being seen itself. After an image at the end, it's what a caret there is drawn before: Avalonia has a caret after a last run that is drawn itself at the start of that.</summary>
   const string ZeroWidthSpace = "\u200B";

   readonly RenderedBlock _block;
   readonly MarkdownAppearance _appearance;
   readonly WidthLimits _limits;
   readonly double _widthOfTheBoxBeforeTheText;

   ///<param name="block">The block.</param>
   ///<param name="appearance">How it's to look.</param>
   ///<param name="limits">How wide its images and drawn links may be.</param>
   ///<param name="widthOfTheBoxBeforeTheText">How much room there is for the box of a task to the left of the text. 0 when it's no task.</param>
   internal RunsOfABlock(RenderedBlock block, MarkdownAppearance appearance, WidthLimits limits, double widthOfTheBoxBeforeTheText)
   {
      _block = block;
      _appearance = appearance;
      _limits = limits;
      _widthOfTheBoxBeforeTheText = widthOfTheBoxBeforeTheText;
   }

   double FontSize => _appearance.FontSizeOf(_block);
   FontFamily FontFamily => _block is CodeBlock ? _appearance.MonospaceFontFamily : _appearance.FontFamily;
   bool IsAllBold => _block is Heading or AlertTitle or TableCell { IsInTheHeader: true };

   TextRunProperties PropertiesOfPlainText => new GenericTextRunProperties(new Typeface(FontFamily), FontSize, foregroundBrush: _appearance.Foreground);

   internal TextParagraphProperties PropertiesOfTheParagraph(TextWrapping wrapping) =>
      new GenericTextParagraphProperties(FlowDirection.LeftToRight, TextAlignment.Left, firstLineInParagraph: true, alwaysCollapsible: false, PropertiesOfPlainText, wrapping, lineHeight: double.NaN, indent: 0, letterSpacing: 0);

   internal TextOfABlock Text => TextOf(Runs);

   ///<summary>The box that the text starts with. Null when it isn't that of a task that is only read.</summary>
   internal HangingBox? BoxBeforeTheText => field ??= _block.IsATaskThatIsOnlyRead ? new HangingBox(DrawnBoxAt(0, PropertiesOfPlainText), LengthOfTheBoxAndTheSpacesAfterIt, _widthOfTheBoxBeforeTheText) : null;

   ///<summary>Without the spaces that the text of an <see cref="InlineObject"/> starts with: what is drawn is drawn instead of those too.</summary>
   int LengthOfTheBoxAndTheSpacesAfterIt => 1 + _block.Text.Chars.Skip(1).TakeWhile(it => it is { Value: ' ', Formatting.InlineObject: null }).Count();

   DrawnBox DrawnBoxAt(int index, TextRunProperties properties) => new(_block.Text.Value[index], properties);

   IEnumerable<TextOfABlock.Run> Runs => FormattedRuns().SelectMany(WithWhatIsDrawn);

   ///<summary><paramref name="spaces"/> as they would look in the text of the block.</summary>
   internal TextOfABlock TextOfSpaces(string spaces) => new(spaces, [new TextOfABlock.Run(0, spaces.Length, PropertiesOf(TextFormatting.None))]);

   ///<summary>The text in <paramref name="colours"/>: code in its own, and the links that the application shows in theirs, or else in the colour of links, underlined.</summary>
   internal TextOfABlock TextIn(ColoursOfAText colours) => TextOf((colours.OfCode is {} code ? RunsIn(code) : Runs).SelectMany(it => WithTheLinksIn(it, colours.Links)));

   ///<summary>What is drawn instead of all of the text. Null when nothing is, such as while a diagram isn't drawn yet in the colours that a theme has just got.</summary>
   IImage? Diagram => _block is DiagramBlock diagram ? _appearance.DiagramOf(diagram)?.Image : null;

   TextOfABlock TextOf(IEnumerable<TextOfABlock.Run> runs)
   {
      var text = _block.Text.Value;
      IReadOnlyList<TextOfABlock.Run> all = [..runs];
      var needsAnEnd = text.Length == 0 || text.EndsWith('\n', StringComparison.Ordinal) || all[^1].Drawn is not null;
      return needsAnEnd ? new TextOfABlock(text + ZeroWidthSpace, [..all, new TextOfABlock.Run(text.Length, ZeroWidthSpace.Length, PropertiesOfPlainText)]) : new TextOfABlock(text, all);
   }

   IEnumerable<TextOfABlock.Run> FormattedRuns() => _block switch
   {
      DiffBlock diff => [RunOfAll(new DiffPlaceholder(_appearance.MeasureRoomForDiff(diff, _limits.OfImages), _block.Text.Length, PropertiesOfPlainText))],
      _ when Diagram is {} diagram => [RunOf(diagram)],
      _ => RunsOfTheSameFormatting()
   };

   ///<summary><paramref name="drawn"/> instead of all of the text.</summary>
   TextOfABlock.Run RunOfAll(DrawnObject drawn) => new(0, _block.Text.Length, PropertiesOfPlainText, drawn);

   TextOfABlock.Run RunOf(IImage diagram) =>
      RunOfAll(new DrawnImage(diagram, _appearance.SizeOfADiagram(diagram), start: 0, _block.Text.Length, _limits.OfImages, PropertiesOfPlainText) { Opacity = _block is DiagramBlock { IsOutdated: true } ? MarkdownAppearance.OpacityOfWhatIsOutdated : 1 });

   IEnumerable<TextOfABlock.Run> RunsOfTheSameFormatting() =>
      _block.Text.StretchesOfTheSameFormatting.Select(it => new TextOfABlock.Run(it.Start, it.Length, PropertiesOf(it.Formatting), DrawnInsteadOf(it)));

   ///<summary>The image, or the link that the application draws, that <paramref name="stretch"/> is. Null when it's text.</summary>
   DrawnObject? DrawnInsteadOf(StretchOfText stretch) => stretch.Formatting.InlineObject switch
   {
      InlineImage image when _appearance.ImageOf(image) is {} loaded => new DrawnImage(loaded, loaded.Size, stretch.Start, stretch.Length, _limits.OfImages, PropertiesOf(stretch.Formatting)),
      DrawableLink link => new DrawnLink(_appearance.DrawingOf(link, _block), stretch.Start, stretch.Length, _limits.OfLines, PropertiesOf(stretch.Formatting)),
      _ => null
   };

   ///<summary>What is between the stretches that have a colour is drawn as code without any.</summary>
   IEnumerable<TextOfABlock.Run> RunsIn(ColouredCode colours)
   {
      var end = 0;
      foreach(var stretch in colours.Stretches)
      {
         if(stretch.Start > end) yield return Code(end, stretch.Start, _appearance.Foreground);
         yield return Code(stretch.Start, stretch.End, stretch.Foreground);
         end = stretch.End;
      }

      if(_block.Text.Length > end) yield return Code(end, _block.Text.Length, _appearance.Foreground);

      TextOfABlock.Run Code(int start, int endOfRun, IBrush foreground) =>
         new(start, endOfRun - start, new GenericTextRunProperties(new Typeface(_appearance.MonospaceFontFamily), MarkdownAppearance.GetCodeFontSize(FontSize), foregroundBrush: foreground));
   }

   ///<summary>The run, cut at the boxes of tasks in it.</summary>
   IEnumerable<TextOfABlock.Run> WithWhatIsDrawn(TextOfABlock.Run run)
   {
      if(run.Drawn is not null || _block is CodeBlock)
      {
         yield return run;
         yield break;
      }

      var start = run.Start;
      if(start == 0 && BoxBeforeTheText is {} box)
      {
         yield return new TextOfABlock.Run(0, box.Length, run.Properties, box);
         start = box.Length;
      }

      for(var index = start; index < run.End; index++)
      {
         if(_block.Text.Value[index] is not (BoxOfATask.Empty or BoxOfATask.Ticked)) continue;

         if(index > start) yield return run with { Start = start, Length = index - start };
         yield return new TextOfABlock.Run(index, 1, run.Properties, DrawnBoxAt(index, run.Properties));
         start = index + 1;
      }

      if(run.End > start) yield return run with { Start = start, Length = run.End - start };
   }

   ///<summary>The run, cut where <paramref name="links"/> start and end in it, and drawn as a link where they are. What is drawn instead of chars, such as an image, stays as it is.</summary>
   IEnumerable<TextOfABlock.Run> WithTheLinksIn(TextOfABlock.Run run, LinkedStretches links)
   {
      if(run.Drawn is not null)
      {
         yield return run;
         yield break;
      }

      var start = run.Start;
      foreach(var link in links.Between(run.Start, run.End))
      {
         if(link.Start > start) yield return run with { Start = start, Length = link.Start - start };
         yield return run with { Start = link.Start, Length = link.End - link.Start, Properties = AsALink(run.Properties, link.Looks) };
         start = link.End;
      }

      if(run.End > start) yield return run with { Start = start, Length = run.End - start };
   }

   ///<summary>Chars that look as <paramref name="properties"/> say, but underlined as <paramref name="looks"/> says, and in its colour, or else in that of links.</summary>
   TextRunProperties AsALink(TextRunProperties properties, LinkLooks looks) =>
      new GenericTextRunProperties(properties.Typeface, properties.FontRenderingEmSize, UnderlinedAs(looks, properties.TextDecorations), looks.Foreground ?? _appearance.LinkForeground, properties.BackgroundBrush, properties.BaselineAlignment, properties.CultureInfo);

   ///<summary><paramref name="decorations"/> with the underline of <paramref name="looks"/> in place of any that they have, such as that of a link written in the markdown.</summary>
   static TextDecorationCollection UnderlinedAs(LinkLooks looks, TextDecorationCollection? decorations) =>
      [..looks.DrawnUnderline, ..decorations?.Where(it => it.Location != TextDecorationLocation.Underline) ?? []];

   TextRunProperties PropertiesOf(TextFormatting formatting)
   {
      var isMonospace = formatting.Has(TextFormats.Code) || formatting.IsShownAsSource;
      var typeface = new Typeface(isMonospace ? _appearance.MonospaceFontFamily : _appearance.FontFamily,
                                  formatting.Has(TextFormats.Italic) ? FontStyle.Italic : FontStyle.Normal,
                                  IsAllBold || formatting.Has(TextFormats.Bold) ? FontWeight.Bold : FontWeight.Normal);

      return new GenericTextRunProperties(typeface, isMonospace ? MarkdownAppearance.GetCodeFontSize(FontSize) : FontSize, DecorationsOf(formatting), ForegroundOf(formatting));
   }

   ///<summary>An image that isn't shown, since there's none to show, can be clicked as a link can.</summary>
   IBrush ForegroundOf(TextFormatting formatting) => formatting switch
   {
      { Link: not null } or { Image: not null } => _appearance.LinkForeground,
      { IsShownAsSource: true } => _appearance.FaintForeground,
      _ => _block switch
      {
         AlertTitle title => _appearance.BrushOf(title.Alert),
         DiagramErrorBlock => _appearance.BrushOfErrors,
         _ => _appearance.Foreground
      }
   };

   static TextDecorationCollection? DecorationsOf(TextFormatting formatting) => (formatting.Link ?? (object?)formatting.Image, formatting.Has(TextFormats.Strikethrough)) switch
   {
      (not null, true) => [..TextDecorations.Underline, ..TextDecorations.Strikethrough],
      (not null, false) => TextDecorations.Underline,
      (null, true) => TextDecorations.Strikethrough,
      (null, false) => null
   };
}
