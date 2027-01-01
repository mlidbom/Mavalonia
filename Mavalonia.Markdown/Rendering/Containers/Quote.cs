namespace Mavalonia.Markdown.Rendering.Containers;

///<summary>A quote, whose lines start with <c>&gt;</c>.</summary>
public class Quote : BlockContainer
{
   const int MostSpacesBeforeTheMark = 3;

   internal override string PrefixOfItsFirstLine => "> ";
   internal override string PrefixOfItsOtherLines => "> ";

   internal override LineColumn? EndOfItsPrefix(string markdown, LineColumn start)
   {
      var mark = start.SkipSpaces(markdown, MostSpacesBeforeTheMark);
      if(mark.Offset >= markdown.Length || markdown[mark.Offset] != '>') return null;

      return mark.AfterTheCharacter(markdown).SkipSpaces(markdown, 1);
   }

   internal override bool LooksLike(BlockContainer other) => other is Quote;
}
