namespace Mavalonia.Markdown.Editing.Comparison;

///<summary>What a version of the editor made of a document.</summary>
///<param name="ShownBefore">What a person saw of it before the edit, as <see cref="ShownBlocks"/> describes it.</param>
///<param name="Markdown">The markdown after the edit, with the caret, or the exception that the edit threw.</param>
///<param name="Text">The text that is shown after the edit.</param>
///<param name="Shown">What a person sees after the edit, as <see cref="ShownBlocks"/> describes it. Empty when the edit threw.</param>
sealed record EditResult(string ShownBefore, string Markdown, string Text, string Shown)
{
   internal bool IsException => Shown.Length == 0;

   ///<summary>White space isn't compared, as it isn't shown everywhere, such as at the start of a line.</summary>
   internal bool ShowsText(string expected) => Text.Where(IsInk).SequenceEqual(expected.Where(IsInk));
   static bool IsInk(char it) => !char.IsWhiteSpace(it);

   public override string ToString() => IsException ? Markdown : $"{Markdown}     {Shown}";
}
