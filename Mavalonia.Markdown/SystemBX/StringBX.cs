namespace Mavalonia.Markdown.SystemBX;

static class StringBX
{
   extension(string @this)
   {
      ///<summary>Replaces each unpaired surrogate, which is half of a character, with U+FFFD, the character for what is none. All others stay where they are.</summary>
      internal string ReplaceUnpairedSurrogates() => @this.AsSpan().ContainsAnyInRange('\uD800', '\uDFFF') ? string.Concat(@this.EnumerateRunes()) : @this;
   }
}
