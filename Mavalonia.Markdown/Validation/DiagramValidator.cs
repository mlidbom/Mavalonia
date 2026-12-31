using Mavalonia.Markdown.Diagrams;
using Mavalonia.Markdown.Diagrams.Mermaid;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Validation;

///<summary>Finds the diagrams that can't be drawn, by drawing them. It can be called on any thread, and draws one at a time, as <see cref="MermaidRenderer"/> requires.</summary>
static class DiagramValidator
{
   static readonly MermaidRenderer Mermaid = new();

   ///<summary>Held while <see cref="Mermaid"/> draws.</summary>
   static readonly SemaphoreSlim MermaidLock = new(1);

   ///<returns>Null when the diagram can be drawn.</returns>
   internal static async Task<BlockError?> FindErrorAsync(CodeBlock code, CancellationToken cancellationToken)
   {
      var drawing = await DrawAsync(code.Text.Value, cancellationToken).ConfigureAwait(false);
      return drawing.Error is {} error ? new BlockError(OffsetInMarkdown(error, code), error.Message) : null;
   }

   static async Task<MermaidDrawing> DrawAsync(string description, CancellationToken cancellationToken)
   {
      await MermaidLock.WaitAsync(cancellationToken).ConfigureAwait(false);
      try
      {
         return await DeepStackThread.Run(() => Mermaid.Draw(description, DiagramTheme.Light)).ConfigureAwait(false);
      }
      finally
      {
         MermaidLock.Release();
      }
   }

   ///<summary>An error of all of the diagram is where its code starts.</summary>
   static int OffsetInMarkdown(DiagramError error, CodeBlock code) => error.Offset switch
   {
      null => code.Source.Start,
      {} offset when offset < code.Text.Length => code.Text.Chars[offset].Source.Start,
      _ => code.Text.Source.End
   };
}
