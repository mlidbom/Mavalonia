using AvaloniaEdit;

namespace Mavalonia.Markdown.Controls.Source;

///<summary>The source view of a <see cref="MarkdownEditor"/>: a <see cref="TextEditor"/> whose text is a <see cref="SourceTextArea"/>.</summary>
#pragma warning disable CA1812 //review: It is instantiated, in MarkdownEditor.axaml, which the analyzer doesn't see.
class SourceTextEditor() : TextEditor(new SourceTextArea())
#pragma warning restore CA1812
{
   protected override Type StyleKeyOverride => typeof(TextEditor);
}
