using AvaloniaEdit.Document;
using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Editing;

///<summary>A markdown document together with what it is rendered as. Others may change the document at any time, such as an editor of its source.</summary>
sealed class RenderedDocument : IDisposable
{
   ///<summary>That of <see cref="_rendered"/>, when there is any.</summary>
   MarkdownDialect _dialect;

   ///<summary>Null until it's asked for, and once it's outdated.</summary>
   RenderedMarkdown? _rendered;

   bool _isMakingAChange;

   ///<param name="document">The markdown.</param>
   ///<param name="dialect"><see cref="MarkdownDialect.ForEditing"/>, with or without front matter, and with the images that are loaded.</param>
   internal RenderedDocument(TextDocument document, MarkdownDialect dialect)
   {
      Document = document;
      _dialect = dialect;
      Document.Changed += FollowTheChange;
   }

   internal TextDocument Document { get; }

   internal RenderedMarkdown Rendered => _rendered ??= RenderedMarkdown.Of(Document.Text, _dialect);

   ///<summary>Shows <paramref name="images"/>, and the others as their markup.</summary>
   ///<returns>Whether anything is shown otherwise than before.</returns>
   internal bool Show(ShownImages images)
   {
      if(_rendered is not {} before)
      {
         _dialect = _dialect.WithImages(images);
         return false;
      }

      var isAnyWritten = images is { AreAny: true, Selected: {} selected } && before.Images.Any(it => it.IsWrittenAt(selected));
      if(!isAnyWritten) images = images with { Selected = null }; // What is rendered is then the same wherever the caret is, and what is made of it, such as its layout, is used again as the caret moves.
      if(images.Loaded == _dialect.Images.Loaded && images.Selected == _dialect.Images.Selected) return false;

      _dialect = _dialect.WithImages(images);
      _rendered = before.WithImagesOf(_dialect);
      return _rendered.Blocks != before.Blocks;
   }

   ///<summary>Which images are shown now.</summary>
   internal ShownImages Images => _dialect.Images;

   ///<summary>Tells of a change that wasn't made with <see cref="Make"/>: one made by another editor, or by undoing.</summary>
   internal event EventHandler<DocumentChangeEventArgs>? ChangedByOthers;

   public void Dispose() => Document.Changed -= FollowTheChange;

   ///<remarks>What is rendered is what <paramref name="change"/> leads to before the document tells of it, so that whoever it tells, such as an application that searches anew, gets what is rendered of the text that is there.</remarks>
   internal void Make(SourceChange change)
   {
      _rendered = change.After;
      _dialect = change.After.Dialect;

      _isMakingAChange = true;
      if(!change.ChangesNothing) Document.Replace(change.Replaced.Start, change.Replaced.Length, change.Replacement);
      _isMakingAChange = false;
   }

   void FollowTheChange(object? sender, DocumentChangeEventArgs change)
   {
      if(_isMakingAChange) return;

      _rendered = null;
      _dialect = _dialect.WithImages(_dialect.Images.AfterReplacing(new SourceRange(change.Offset, change.Offset + change.RemovalLength), change.InsertionLength));
      ChangedByOthers?.Invoke(this, change);
   }
}
