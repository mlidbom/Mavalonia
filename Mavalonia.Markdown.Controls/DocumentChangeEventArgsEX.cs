using System.Text;
using AvaloniaEdit.Document;

namespace Mavalonia.Markdown.Controls;

static class DocumentChangeEventArgsEX
{
   ///<summary>Stands for each char that a replacement writes, whatever it is.</summary>
   const char NewChar = '\0';

   extension(DocumentChangeEventArgs @this)
   {
      ///<summary>
      /// What the change replaces, each replacement in the text as it is after those before it:<br/>
      /// only what differs, where the <see cref="DocumentChangeEventArgs.OffsetChangeMap"/> says which text is retained, or else all that the change says.
      ///</summary>
      ///<remarks>A map may also say where offsets go in text that is another afterwards, as that of <see cref="OffsetChangeMappingType.CharacterReplace"/> does. That text isn't retained.</remarks>
      internal IReadOnlyList<OffsetChangeMapEntry> Replacements => @this.IsAllTextRetainedOutside(@this.OffsetChangeMap) ? @this.OffsetChangeMap : [@this.AsOneReplacement];

      OffsetChangeMapEntry AsOneReplacement => new(@this.Offset, @this.RemovalLength, @this.InsertionLength);

      bool IsAllTextRetainedOutside(IEnumerable<OffsetChangeMapEntry> replacements)
      {
         var text = new StringBuilder(@this.RemovedText.Text);
         foreach(var replacement in replacements)
         {
            var start = replacement.Offset - @this.Offset;
            text.Remove(start, replacement.RemovalLength).Insert(start, NewChar.ToString(), replacement.InsertionLength);
         }

         return text.ToString().Zip(@this.InsertedText.Text).All(it => it.First == NewChar || it.First == it.Second);
      }
   }
}
