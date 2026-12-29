using AvaloniaEdit.Document;

namespace Mavalonia.Markdown.Controls;

///<summary>What a person has changed a diagram into in the window in which they edit it, and has neither accepted nor discarded. The document doesn't have it.</summary>
///<param name="Id">What tells it from the other drafts, for as long as the person hasn't decided on it. All else in it may change until then. It's still the same after the draft was stored and gone on with.</param>
///<param name="Position">Where the diagram's block of code starts in the <see cref="TextDocument.Text"/> of <see cref="MarkdownEditor.Document"/>, or where a new diagram is to be put. Null when that isn't known, as the text around it was replaced meanwhile.</param>
///<param name="OriginalSource">The source of the diagram in the document, as it was when the person began to edit it. Null for a new diagram, which the document doesn't have.</param>
///<param name="Source">What the person has changed it into. It may be no diagram, as it may be half written.</param>
///<remarks>It has all that is needed to store it, and to have the person go on later: see <see cref="MarkdownEditor.EditDiagram"/>.</remarks>
public sealed record DiagramDraft(Guid Id, int? Position, string? OriginalSource, string Source);
