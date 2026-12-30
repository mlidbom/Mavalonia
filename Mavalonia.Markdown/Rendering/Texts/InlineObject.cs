namespace Mavalonia.Markdown.Rendering.Texts;

///<summary>What can be shown in a text as one thing, in place of its markup: an image, or a link that the application draws.</summary>
///<remarks>Where a person writes, one that is shown is one char, <see cref="StandIn"/>. See <see cref="ShownObjects"/> for which are.</remarks>
public abstract class InlineObject
{
   ///<summary>The one char that an object is in a text that a person writes: U+FFFC, which Unicode has for an object that is put in a text.</summary>
   internal const char StandIn = (char)0xFFFC;

   ///<param name="markup">All of its markup.</param>
   ///<param name="markupOnOneLine">Its markup without line breaks.</param>
   private protected InlineObject(SourceRange markup, string markupOnOneLine)
   {
      Markup = markup;
      MarkupOnOneLine = markupOnOneLine;
   }

   ///<summary>Where the image is, or where the link leads, as the markdown says it.</summary>
   internal abstract string Address { get; }

   ///<summary>What it's copied as where only text can be pasted.</summary>
   internal abstract string Text { get; }

   ///<summary>All of its markup, such as <c>![A screenshot](shot.png)</c>.</summary>
   internal SourceRange Markup { get; }

   ///<summary>Its markup without line breaks, to be written elsewhere: what its lines start with, such as the mark of a quote, may be wrong there.</summary>
   internal string MarkupOnOneLine { get; }

   ///<summary>Where the markdown says the <see cref="Address"/>, when that's elsewhere than in <see cref="Markup"/>, as for <c>![A screenshot][shot]</c>. Null otherwise.</summary>
   internal SourceRange? DefinitionRange { get; init; }

   ///<summary>The markdown in <see cref="DefinitionRange"/>, such as <c>[shot]: shot.png</c>.</summary>
   internal string? Definition { get; init; }

   ///<summary>Whether <paramref name="selected"/> starts or ends inside the markup, as the caret does while a person writes it.</summary>
   internal bool IsWrittenAt(SourceRange selected) => IsInsideTheMarkup(selected.Start) || IsInsideTheMarkup(selected.End);

   bool IsInsideTheMarkup(int offset) => Markup.Start < offset && offset < Markup.End;

   ///<summary>Whether <paramref name="selected"/> starts or ends in the <see cref="Definition"/>, or at either end of that.</summary>
   internal bool IsDefinedAt(SourceRange selected) => DefinitionRange is {} definition && (definition.Touches(selected.Start) || definition.Touches(selected.End));

   //bug: What is written right after the markup can make something else of it too, and nothing checks that: with [b]: c defined, typing (x) after the link [b] gives [b](x), which leads to x. So it is with an image, and with a link that isn't drawn.
   ///<summary>Whether <paramref name="before"/>, written right before the markup, would make something else of that, unless it's escaped: a backslash escapes what the markup starts with.</summary>
   internal virtual bool IsBrokenBy(char before) => before == '\\';

   ///<summary>Whether it looks the same as <paramref name="other"/> to a person.</summary>
   internal bool LooksLike(InlineObject other) => GetType() == other.GetType() && Address == other.Address;
}
