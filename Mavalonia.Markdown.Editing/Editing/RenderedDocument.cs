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
   ///<param name="dialect"><see cref="MarkdownDialect.ForEditing"/>, with or without front matter, and with the images that are loaded and the links that the application draws.</param>
   internal RenderedDocument(TextDocument document, MarkdownDialect dialect)
   {
      Document = document;
      _dialect = dialect;
      Document.Changed += FollowTheChange;
   }

   internal TextDocument Document { get; }

   internal RenderedMarkdown Rendered => _rendered ??= RenderedMarkdown.Of(Document.Text, _dialect);

   ///<summary>Shows <paramref name="objects"/>, and the others as they're written.</summary>
   ///<returns>Whether anything is shown otherwise than before.</returns>
   internal bool Show(ShownObjects objects)
   {
      if(_rendered is not {} before)
      {
         _dialect = _dialect.WithObjects(objects);
         return false;
      }

      objects = objects.WithSelectedOnlyInTheMarkupOfAnObjectIn(before);
      if(objects == Objects) return false;

      _rendered = before.WithObjects(objects);
      _dialect = _rendered.Dialect;
      return !ReferenceEquals(_rendered.Blocks, before.Blocks); // They are the same where none had to be read anew.
   }

   ///<summary>Which images are shown now, and which links are drawn.</summary>
   internal ShownObjects Objects => _dialect.Objects;

   ///<summary>Shows <paramref name="visualizations"/>, and other code as it is.</summary>
   ///<returns>Whether anything is shown otherwise than before.</returns>
   internal bool Show(ShownVisualizations visualizations)
   {
      if(visualizations == Visualizations) return false;

      var before = Rendered;
      _rendered = before.WithVisualizations(visualizations);
      _dialect = _rendered.Dialect;
      return !ReferenceEquals(_rendered.Blocks, before.Blocks);
   }

   ///<summary>Which visualizations of code are shown now.</summary>
   internal ShownVisualizations Visualizations => _dialect.Visualizations;

   ///<summary>Tells of a change that wasn't made with <see cref="Make"/>: one made by another editor, or by undoing.</summary>
   internal event EventHandler<DocumentChangeEventArgs>? ChangedByOthers;

   public void Dispose() => Document.Changed -= FollowTheChange;

   ///<remarks>What is rendered is what <paramref name="change"/> leads to before the document tells of it, so that whoever it tells, such as an application that searches anew, gets what is rendered of the text that is there.</remarks>
   internal void Make(SourceChange change)
   {
      _rendered = change.After;
      _dialect = change.After.Dialect;

      _isMakingAChange = true;
      if(!change.ChangesNothing) Document.Replace(change.Replaced.Start, change.Replaced.Length, change.Replacement, change.OffsetChangeMap);
      _isMakingAChange = false;
   }

   void FollowTheChange(object? sender, DocumentChangeEventArgs change)
   {
      if(_isMakingAChange) return;

      _rendered = null;
      _dialect = _dialect.AfterReplacing(new SourceRange(change.Offset, change.Offset + change.RemovalLength), change.InsertionLength);
      ChangedByOthers?.Invoke(this, change);
   }
}
