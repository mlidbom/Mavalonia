namespace Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code;

///<summary>What a person sees of the box that asks for the language of new code.</summary>
///<param name="Typed">What is typed in it.</param>
///<param name="Selected">The language in the list that Enter takes. Null when none is selected.</param>
///<param name="Says">What it says in place of the list. Null while it shows the list.</param>
sealed record LanguageBoxAsSeen(string Typed, string? Selected = null, string? Says = null);
