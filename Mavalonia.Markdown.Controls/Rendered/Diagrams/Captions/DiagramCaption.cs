using Avalonia.Media;
using Avalonia.Media.TextFormatting;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Captions;

///<summary>Says what type a diagram is of, with links to the pages about that type, and, where diagrams can be edited, one to edit it.</summary>
sealed class DiagramCaption : IDisposable
{
   ///<summary>All that is said, in all the ways to divide it.</summary>
   readonly List<TextLayout> _texts = [];

   ///<summary>The ways to divide it into lines, the widest first.</summary>
   readonly IReadOnlyList<CaptionInLines> _divisions;

   internal DiagramCaption(DiagramType type, MarkdownAppearance appearance)
   {
      var name = Name(type.Name);
      IReadOnlyList<PartOfACaption> links =
      [
         ..appearance.CanEditDiagrams ? [Link("Edit", CaptionLink.ToEditTheDiagram)] : Array.Empty<PartOfACaption>(),
         Link("How to read it", new CaptionLink(type.PageOnReading)),
         Link("How to write it", new CaptionLink(type.PageOnWriting))
      ];
      var linksBelowOneAnother = links.Select(it => new[] { it }).ToList();
      _divisions =
      [
         new CaptionInLines([[name, ..links]], appearance),
         new CaptionInLines([[name], links], appearance),
         new CaptionInLines([[name], ..linksBelowOneAnother], appearance),
         new CaptionInLines([..type.Name.Split(' ').Select(it => new[] { Name(it) }), ..linksBelowOneAnother], appearance)
      ];

      PartOfACaption Name(string text) => new(Kept(new TextLayout(text, new Typeface(appearance.FontFamily, weight: FontWeight.SemiBold), appearance.FontSize, appearance.Foreground)), Link: null);
      PartOfACaption Link(string text, CaptionLink link) => new(Kept(new TextLayout(text, new Typeface(appearance.FontFamily), appearance.FontSize, appearance.LinkForeground, textDecorations: TextDecorations.Underline)), link);

      TextLayout Kept(TextLayout text)
      {
         _texts.Add(text);
         return text;
      }
   }

   internal CaptionInLines OnOneLine => _divisions[0];

   ///<summary>Divided in the first of those ways that is no wider than <paramref name="width"/>, or else in the narrowest.</summary>
   internal CaptionInLines Within(double width) => _divisions.FirstOrDefault(it => it.Size.Width <= width) ?? _divisions[^1];

   public void Dispose()
   {
      foreach(var text in _texts) text.Dispose();
   }
}
