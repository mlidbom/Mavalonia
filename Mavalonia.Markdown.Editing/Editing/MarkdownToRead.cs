using JetBrains.Annotations;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Editing;

///<summary>A markdown text that a person reads, and selects in to copy out of it.</summary>
public sealed class MarkdownToRead : SelectableMarkdown
{
   RenderedMarkdown _rendered;

   public MarkdownToRead(string markdown, MarkdownDialect dialect) => _rendered = Original = RenderedMarkdown.Of(markdown, dialect);

   ///<summary>The markdown as it is, without any other text in place of its own.</summary>
   internal RenderedMarkdown Original { get; private set; }
   internal override RenderedMarkdown MarkdownToCopy => Original;

   ///<summary>Shows <paramref name="displayed"/>, which is <see cref="Original"/> with other text in place of some of its own, such as the labels of links, or that itself.</summary>
   internal void Display(RenderedMarkdown displayed)
   {
      if(displayed == _rendered) return;
      _rendered = displayed;
      Selection = WhereItIsShown(Selection);
   }

   public override RenderedMarkdown Rendered => _rendered;

   ///<summary>Shows <paramref name="markdown"/> instead. What is selected stays so when the text up to its end is the same, as when the text is still being written.</summary>
   public void Show(string markdown, MarkdownDialect dialect)
   {
      var isTheSameUpToTheEndOfTheSelection = dialect == _rendered.Dialect && markdown.AsSpan().CommonPrefixLength(_rendered.Source) >= Selection.End;

      _rendered = Original = RenderedMarkdown.Of(markdown, dialect);
      Selection = isTheSameUpToTheEndOfTheSelection ? WhereItIsShown(Selection) : TextSelection.CaretAt(Rendered.Start.Offset);
   }

   ///<summary>Selects nothing.</summary>
   [PublicAPI]
   public void SelectNothing() => MoveTo(CaretPosition);
}
