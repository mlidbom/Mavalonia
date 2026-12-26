using Avalonia.Media;
using Avalonia.Media.TextFormatting;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Captions;

///<summary>Says what type a diagram is of, with links to the pages about that type.</summary>
sealed class DiagramCaption : IDisposable
{
   readonly TextLayout _name;
   readonly IReadOnlyList<TextLayout> _wordsOfTheName;
   readonly TextLayout _howToRead;
   readonly TextLayout _howToWrite;

   ///<summary>The ways to divide it into lines, the widest first.</summary>
   readonly IReadOnlyList<CaptionInLines> _divisions;

   internal DiagramCaption(DiagramType type, MarkdownAppearance appearance)
   {
      _name = Name(type.Name);
      _wordsOfTheName = [..type.Name.Split(' ').Select(Name)];
      _howToRead = Link("How to read it");
      _howToWrite = Link("How to write it");

      var name = new PartOfACaption(_name, Target: null);
      var howToRead = new PartOfACaption(_howToRead, type.PageOnReading);
      var howToWrite = new PartOfACaption(_howToWrite, type.PageOnWriting);
      _divisions =
      [
         new CaptionInLines([[name, howToRead, howToWrite]], appearance),
         new CaptionInLines([[name], [howToRead, howToWrite]], appearance),
         new CaptionInLines([[name], [howToRead], [howToWrite]], appearance),
         new CaptionInLines([.._wordsOfTheName.Select(it => new[] { new PartOfACaption(it, Target: null) }), [howToRead], [howToWrite]], appearance)
      ];

      TextLayout Name(string text) => new(text, new Typeface(appearance.FontFamily, weight: FontWeight.SemiBold), appearance.FontSize, appearance.Foreground);
      TextLayout Link(string text) => new(text, new Typeface(appearance.FontFamily), appearance.FontSize, appearance.LinkForeground, textDecorations: TextDecorations.Underline);
   }

   internal CaptionInLines OnOneLine => _divisions[0];

   ///<summary>Divided in the first of those ways that is no wider than <paramref name="width"/>, or else in the narrowest.</summary>
   internal CaptionInLines Within(double width) => _divisions.FirstOrDefault(it => it.Size.Width <= width) ?? _divisions[^1];

   public void Dispose()
   {
      _name.Dispose();
      foreach(var word in _wordsOfTheName) word.Dispose();
      _howToRead.Dispose();
      _howToWrite.Dispose();
   }
}
