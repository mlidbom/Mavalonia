namespace Mavalonia.Markdown.Controls.Help;

///<summary>What a person can do with one kind of thing in a <see cref="MarkdownEditor"/>, such as with tables.</summary>
sealed record HelpSection(string Title, IReadOnlyList<HelpEntry> Entries);
