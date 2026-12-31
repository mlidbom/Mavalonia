using Mavalonia.Markdown.CodeInclusions;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Validation;

///<summary>Finds the errors in markdown texts before they're stored or shown.</summary>
///<remarks>
/// The first diagram that is checked in a program takes most of a second, and up to 50 MB of memory from then on. Most others take about 10 ms.<br/>
/// A text without diagrams is checked at once.
///</remarks>
public static class MarkdownValidator
{
   ///<summary>
   /// Finds what the controls of the package Mavalonia would show an error for: each diagram that can't be drawn, such as one with an error in its Mermaid,<br/>
   /// and, with <paramref name="codeFiles"/>, each line that includes code that isn't there. Nothing else can be wrong, as any text is markdown.
   ///</summary>
   ///<param name="markdown">The whole text.</param>
   ///<param name="codeFiles">The files that the text can include code from, as in the property <c>CodeFiles</c> of the controls. Null when it can include none.</param>
   ///<param name="cancellationToken">Ends the search before the next diagram or file.</param>
   ///<returns>The errors, from the start of the text to its end. Empty when there are none.</returns>
   ///<remarks>It can be called on any thread, and needs no user interface.</remarks>
   public static async Task<IReadOnlyList<MarkdownError>> FindErrorsAsync(string markdown, ICodeFiles? codeFiles = null, CancellationToken cancellationToken = default)
   {
      var dialect = codeFiles is null ? MarkdownDialect.ForReading : MarkdownDialect.ForReading.WithIncludedCode;
      List<MarkdownError> errors = [];
      foreach(var block in RenderedMarkdown.Of(markdown, dialect).Blocks)
      {
         cancellationToken.ThrowIfCancellationRequested();
         var error = block switch
         {
            CodeBlock { DescribesDiagram: true } code => await DiagramValidator.FindErrorAsync(code, cancellationToken).ConfigureAwait(false),
            CodeInclusionLine line => await CodeInclusionValidator.FindErrorAsync(line, codeFiles!).ConfigureAwait(false),
            _ => null
         };
         if(error is not null) errors.Add(error.In(markdown));
      }

      return errors;
   }
}
