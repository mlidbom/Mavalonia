using AvaloniaEdit.Document;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing.VisualEditing;

///<summary>For the document that a person edits the source of a diagram in.</summary>
static class SourceDocumentEX
{
   extension(TextDocument @this)
   {
      ///<summary>Has the source be what <paramref name="edit"/> made of it. Only the part that differs is changed, so that the caret stays where it is in the rest.<br/>
      /// All the changes with one <see cref="DiagramEdit.Number"/> are one step to undo.</summary>
      internal void Apply(DiagramEdit edit)
      {
         var (start, length, inserted) = FindDifference(@this.Text, edit.Source);

         var history = @this.UndoStack;
         if(edit.Number.Equals(history.LastGroupDescriptor)) history.StartContinuedUndoGroup(edit.Number);
         else history.StartUndoGroup(edit.Number);
         @this.Replace(start, length, inserted);
         history.EndUndoGroup();
      }
   }

   ///<summary>The one part of <paramref name="before"/> to replace, and what with, for it to be <paramref name="after"/>.</summary>
   static (int Start, int Length, string Inserted) FindDifference(string before, string after)
   {
      var start = before.Zip(after).TakeWhile(it => it.First == it.Second).Count();
      var maxCommonEnd = Math.Min(before.Length, after.Length) - start;
      var end = before.Reverse().Zip(after.Reverse()).Take(maxCommonEnd).TakeWhile(it => it.First == it.Second).Count();
      return (start, before.Length - start - end, after[start..^end]);
   }
}
