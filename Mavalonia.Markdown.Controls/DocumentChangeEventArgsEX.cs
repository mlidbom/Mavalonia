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
      /// What the change replaces, each replacement in the text as it is after those before it: only what differs, where the <see cref="DocumentChangeEventArgs.OffsetChangeMap"/> says which text is retained, or else all that the change says.
      ///</summary>
      ///<remarks>A map may also say where offsets go in text that is another afterwards, as that of <see cref="OffsetChangeMappingType.CharacterReplace"/> does. That text isn't retained.</remarks>
      internal IReadOnlyList<OffsetChangeMapEntry> Replacements => @this.IsOneReplacement || @this.RetainsAllTextOutside(@this.OffsetChangeMap) ? @this.OffsetChangeMap : [@this.AsOneReplacement];

      OffsetChangeMapEntry AsOneReplacement => new(@this.Offset, @this.RemovalLength, @this.InsertionLength);

      bool IsOneReplacement => @this.OffsetChangeMap is [var all] && all.RemovalLength == @this.RemovalLength && all.InsertionLength == @this.InsertionLength;

      bool RetainsAllTextOutside(IEnumerable<OffsetChangeMapEntry> replacements)
      {
         var text = new StringBuilder(@this.RemovedText.Text);
         foreach(var replacement in replacements) text.Remove(replacement.Offset - @this.Offset, replacement.RemovalLength).Insert(replacement.Offset - @this.Offset, NewChar.ToString(), replacement.InsertionLength);

         return text.ToString().Zip(@this.InsertedText.Text).All(it => it.First == NewChar || it.First == it.Second);
      }
   }
}
