namespace Mavalonia.Markdown.Controls.Rendered.CodeColours;

///<summary>The colours of the code that was asked for latest.</summary>
class KnownColours
{
   readonly LatestAskedFor<CodeToColour, ColouredCode> _colours = new(mostThatAreKept: 400);

   ///<summary>Null when the colours of <paramref name="code"/> aren't known.</summary>
   internal ColouredCode? Of(CodeToColour code) => _colours.Of(code);

   ///<summary>The colours of <paramref name="code"/>, as far as it starts as code does whose colours are known. Null when it starts as none does.</summary>
   internal ColouredCode? OfCodeThatStartsAs(CodeToColour code) =>
      _colours.Values.MaxBy(it => it.LengthInCommonWith(code)) is {} similar && similar.LengthInCommonWith(code) > 0 ? similar.AsFarAsInCommonWith(code) : null;

   internal void Keep(CodeToColour code, ColouredCode colours) => _colours.Keep(code, colours);
}
