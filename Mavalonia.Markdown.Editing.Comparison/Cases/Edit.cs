using Mavalonia.Markdown.Rendering.Containers;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.Markdown.Editing.Comparison.Cases;

///<summary>Something that a person does in the editor, such as pressing Backspace.</summary>
///<param name="Name">What it's called in what the program prints.</param>
///<param name="Make">Makes the edit.</param>
///<param name="GetExpectedText">The text that the document is to show afterwards, when the edit changes only what it says.</param>
sealed record Edit(string Name, Action<RenderedEditor> Make, Func<SelectedText, string> GetExpectedText)
{
   internal static readonly Edit Backspace = new("Backspace", it => it.DeleteCharacterBefore(), it => it.WithoutCharacterBefore);
   internal static readonly Edit NewBlock = new("New block", it => it.StartNewBlock(), it => it.ReplacedBy(""));
   internal static readonly Edit LineBreak = new("Line break", it => it.BreakLine(), it => it.ReplacedBy(""));
   internal static readonly Edit TypeX = new("Type x", it => it.Type("x"), it => it.ReplacedBy("x"));

   ///<remarks>Not for the cells of tables, which it's pasted into with its markers.</remarks>
   internal static readonly Edit PasteList = new("Paste a list", it => it.Paste("- x\n  - y"), it => it.ReplacedBy("xy"));

   ///<summary>The edits that change which blocks there are, and what they're inside.</summary>
   internal static readonly IReadOnlyList<Edit> BlockEdits =
   [
      Backspace,
      new("Delete", it => it.DeleteCharacterAfter(), it => it.WithoutCharacterAfter),
      NewBlock,
      LineBreak,
      new("Indent", it => { if(it.CanIndent) it.Indent(); }, it => it.Unchanged),
      new("Outdent", it => { if(it.CanOutdent) it.Outdent(); }, it => it.Unchanged),
      new("Bulleted list", it => it.ToggleList(ListKind.Bulleted), it => it.Unchanged),
      new("Numbered list", it => it.ToggleList(ListKind.Numbered), it => it.Unchanged),
      new("Task list", it => it.ToggleTaskList(), it => it.Unchanged)
   ];

   ///<summary>The edits that write text in place of what is selected.</summary>
   internal static readonly IReadOnlyList<Edit> TextEdits =
   [
      TypeX,
      new("Type a dot", it => it.Type("."), it => it.ReplacedBy(".")),
      new("Type a space", it => it.Type(" "), it => it.ReplacedBy(" ")),
      new("Paste x", it => it.Paste("x"), it => it.ReplacedBy("x"))
   ];

   internal static readonly IReadOnlyList<Edit> FormatEdits =
   [
      new("Bold", it => it.Toggle(TextFormats.Bold), it => it.Unchanged),
      new("Code", it => it.Toggle(TextFormats.Code), it => it.Unchanged)
   ];

   internal static readonly IReadOnlyList<Edit> All = [..BlockEdits, PasteList, ..TextEdits, ..FormatEdits];
}
