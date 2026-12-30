namespace Mavalonia.Markdown.Rendering.Texts;

///<summary>A link in a markdown text that the application may draw in place of its text: any that has some, and neither an image nor another link in it.</summary>
///<remarks>
/// Where the text is only read, each char of <see cref="Text"/> is shown, and refers to one that is drawn.<br/>
/// Where a person writes, one that is drawn is one char, <see cref="InlineObject.StandIn"/>, and one that isn't is shown as its text.
///</remarks>
sealed class DrawableLink : InlineObject
{
   ///<param name="link">The link.</param>
   ///<param name="text">Its text, without the markup inside it.</param>
   ///<param name="markup">All of its markup.</param>
   ///<param name="markupOnOneLine">Its markup without line breaks.</param>
   internal DrawableLink(Link link, string text, SourceRange markup, string markupOnOneLine) : base(markup, markupOnOneLine)
   {
      Link = link;
      Text = text;
   }

   internal Link Link { get; }

   ///<summary>What is shown of the link where it isn't drawn.</summary>
   internal override string Text { get; }

   internal override string Address => Link.Target;

   ///<remarks>An exclamation mark would make an image of the link.</remarks>
   internal override bool IsBrokenBy(char before) => before == '!' || base.IsBrokenBy(before);
}
