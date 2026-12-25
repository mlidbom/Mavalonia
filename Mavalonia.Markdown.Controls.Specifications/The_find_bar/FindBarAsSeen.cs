namespace Mavalonia.Markdown.Controls.Specifications.The_find_bar;

///<summary>What a person sees of the <see cref="FindBar"/> of an <see cref="EditorWithAFindBar"/>, and where they are.</summary>
///<param name="TextToFind">What is in the bar's box. Null while the bar isn't seen.</param>
///<param name="Says">What the bar says of the matches. Null while the bar isn't seen.</param>
///<param name="Focused">What gets the keys that are pressed next.</param>
readonly record struct FindBarAsSeen(string? TextToFind, string? Says, PartWithTheFocus Focused)
{
   internal static FindBarAsSeen Closed(PartWithTheFocus focused) => new(null, null, focused);
}
