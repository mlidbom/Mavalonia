using AvaloniaEdit.Document;
using Mavalonia.Markdown.Editing;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing;

///<summary>The diagrams that a person has changed in a <see cref="DiagramWindow"/>, and neither accepted nor discarded.</summary>
///<remarks>One stays here when its window is closed by somebody else than the person, such as when the application ends.</remarks>
sealed class UndecidedDiagrams
{
   readonly List<(EditedDiagram Diagram, string Source)> _diagrams = [];

   ///<summary>Raised when there is another diagram, one less, or another source of one.</summary>
   internal event Action? Changed;

   internal IReadOnlyList<DiagramDraft> GetDrafts(TextDocument document) => [.._diagrams.Where(it => it.Diagram.IsIn(document)).Select(it => new DiagramDraft(it.Diagram.Position, it.Diagram.IsNew ? null : it.Diagram.Code, it.Source))];

   internal (EditedDiagram Diagram, string Source)? Find(CodeBlock block, RenderedEditor editor) => _diagrams.Where(it => it.Diagram.FindIn(editor)?.Source == block.Source).Select(it => ((EditedDiagram, string)?)it).FirstOrDefault();

   ///<param name="diagram">The diagram.</param>
   ///<param name="source">What the person has changed it into. Null when they have accepted or discarded that, or it's as it was.</param>
   internal void Set(EditedDiagram diagram, string? source)
   {
      var index = _diagrams.FindIndex(it => it.Diagram == diagram);
      if(index < 0 && source is null) return;

      if(index < 0) _diagrams.Add((diagram, source!));
      else if(source is null) _diagrams.RemoveAt(index);
      else _diagrams[index] = (diagram, source);
      Changed?.Invoke();
   }
}
