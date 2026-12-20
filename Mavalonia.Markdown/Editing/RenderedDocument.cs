using AvaloniaEdit.Document;
using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Editing;

///<summary>A markdown document together with what it is rendered as. Others may change the document at any time, such as an editor of its source.</summary>
sealed class RenderedDocument : IDisposable
{
   readonly MarkdownDialect _dialect;
   RenderedMarkdown? _rendered;
   bool _isMakingAChange;

   ///<param name="document">The markdown.</param>
   ///<param name="dialect"><see cref="MarkdownDialect.ForEditing"/>, with or without front matter.</param>
   internal RenderedDocument(TextDocument document, MarkdownDialect dialect)
   {
      Document = document;
      _dialect = dialect;
      Document.Changed += FollowTheChange;
   }

   internal TextDocument Document { get; }

   internal RenderedMarkdown Rendered => _rendered ??= RenderedMarkdown.Of(Document.Text, _dialect);

   ///<summary>Tells of a change that wasn't made with <see cref="Make"/>: one made by another editor, or by undoing.</summary>
   internal event EventHandler<DocumentChangeEventArgs>? ChangedByOthers;

   public void Dispose() => Document.Changed -= FollowTheChange;

   internal void Make(SourceChange change)
   {
      _isMakingAChange = true;
      if(!change.ChangesNothing) Document.Replace(change.Replaced.Start, change.Replaced.Length, change.Replacement);
      _isMakingAChange = false;

      _rendered = change.After;
   }

   void FollowTheChange(object? sender, DocumentChangeEventArgs change)
   {
      if(_isMakingAChange) return;

      _rendered = null;
      ChangedByOthers?.Invoke(this, change);
   }
}
