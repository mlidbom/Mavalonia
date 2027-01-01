namespace Mavalonia.Markdown.Rendering.Containers;

///<summary>The containers that a block is inside, the outermost first.</summary>
public class BlockContainers
{
   internal static readonly BlockContainers None = new([]);

   ///<summary>The bullets of the items of bulleted lists, by how many lists the item is inside, over again from the fourth.</summary>
   static readonly string[] Bullets = ["•", "◦", "▪"];

   BlockContainers(IReadOnlyList<BlockContainer> outermostFirst) => OutermostFirst = outermostFirst;

   public IReadOnlyList<BlockContainer> OutermostFirst { get; }

   internal int Count => OutermostFirst.Count;
   public BlockContainer? Innermost => OutermostFirst.Count > 0 ? OutermostFirst[^1] : null;

   internal BlockContainers Inside(BlockContainer container) => new([..OutermostFirst, container]);

   ///<summary>These, with all of <paramref name="containers"/> inside them.</summary>
   internal BlockContainers Inside(BlockContainers containers) => new([..OutermostFirst, ..containers.OutermostFirst]);

   BlockContainers Outermost(int count) => new([..OutermostFirst.Take(count)]);
   internal BlockContainers WithoutTheInnermost => Outermost(Count - 1);
   internal BlockContainers WithoutTheOutermost(int count) => new([..OutermostFirst.Skip(count)]);

   ///<summary>The containers that <paramref name="container"/> is inside. All of them, when it isn't one of them.</summary>
   internal BlockContainers Around(BlockContainer container) => Outermost(OutermostFirst.TakeWhile(it => it != container).Count());

   ///<summary>What is shown before the first line of <paramref name="item"/>, one of these containers: its number, such as <c>1.</c>, or a bullet, which tells how many lists it is inside.</summary>
   internal string MarkerOf(ListItem item) => item.ShownNumber ?? Bullets[Around(item).OutermostFirst.OfType<ListItem>().Count() % Bullets.Length];

   ///<summary>The containers that a line before the block that is inside them can be inside too, where <paramref name="previous"/> are those of the block before. A list item that isn't one of those starts with the block.</summary>
   internal BlockContainers WithoutItemsAfter(BlockContainers previous) => Outermost(OutermostFirst.TakeWhile(it => it is not ListItem || previous.OutermostFirst.Contains(it)).Count());

   ///<summary>The containers that <paramref name="others"/> has too.</summary>
   internal BlockContainers SharedWith(BlockContainers others) => Outermost(OutermostFirst.Zip(others.OutermostFirst).TakeWhile(it => it.First == it.Second).Count());

   internal bool LookLike(BlockContainers others) => Count == others.Count && OutermostFirst.Zip(others.OutermostFirst).All(it => it.First.LooksLike(it.Second));

   ///<summary>What precedes the text on a line inside the containers, other than the first line of any of them.</summary>
   internal string PrefixOfTheirLines => PrefixOfALine(isTheFirstOf: _ => false);

   ///<summary>What precedes the text on a line that is the first of the innermost container, and not of the others.</summary>
   internal string PrefixOfTheFirstLineOfTheInnermost => PrefixOfALine(isTheFirstOf: it => it == Innermost);

   ///<summary>What precedes the text on a line that is the first line of some of the containers, and not of the others.</summary>
   internal string PrefixOfALine(Func<BlockContainer, bool> isTheFirstOf) => string.Concat(OutermostFirst.Select(it => isTheFirstOf(it) ? it.PrefixOfItsFirstLine : it.PrefixOfItsOtherLines));

   ///<summary>The outermost of the containers: those whose prefixes are on the line that starts at <paramref name="startOfLine"/>.</summary>
   internal BlockContainers OfTheLineAt(string markdown, int startOfLine) => ReadPrefixes(markdown, startOfLine).Containers;

   ///<summary>The column after the prefixes of the containers on the line that starts at <paramref name="startOfLine"/>, as far as they are there.</summary>
   internal LineColumn ColumnAfterTheirPrefixes(string markdown, int startOfLine) => ReadPrefixes(markdown, startOfLine).End;

   ///<summary>As <see cref="ColumnAfterTheirPrefixes"/>, but null when the prefix of any of the containers isn't on the line.</summary>
   internal LineColumn? ColumnAfterAllOfTheirPrefixes(string markdown, int startOfLine)
   {
      LineColumn? end = new LineColumn(startOfLine, 0);
      for(var number = 0; number < Count && end is {} start; number++) end = OutermostFirst[number].EndOfItsPrefix(markdown, start);
      return end;
   }

   ///<summary>The offset after the prefixes of the containers on the line that starts at <paramref name="startOfLine"/>, as far as they are there. That of the tab, when they end inside one.</summary>
   internal int EndOfTheirPrefixes(string markdown, int startOfLine) => ColumnAfterTheirPrefixes(markdown, startOfLine).Offset;

   ///<summary>The offset at which the text starts on the line after that of <paramref name="offset"/>: after the prefixes of the containers, and the spaces after those.</summary>
   internal int StartOfTextOnTheLineAfter(string markdown, int offset) => markdown.SkipSpaces(EndOfTheirPrefixes(markdown, markdown.StartOfLineAfter(offset) ?? markdown.Length));

   (BlockContainers Containers, LineColumn End) ReadPrefixes(string markdown, int startOfLine)
   {
      var (count, end) = (0, new LineColumn(startOfLine, 0));
      while(count < Count && OutermostFirst[count].EndOfItsPrefix(markdown, end) is {} endOfPrefix) (count, end) = (count + 1, endOfPrefix);

      return (Outermost(count), end);
   }
}
