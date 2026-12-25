extern alias Extension;
using System.Text.Json;
using AvaloniaEdit.Document;
using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.EditorPlugins.EditorProcess.Synchronization;
using Extension::Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Extension::Mavalonia.EditorPlugins.EditorProcess.Texts;
using Extension::Mavalonia.EditorPlugins.VisualStudio.Documents;
using ItsProtocol = Mavalonia.EditorPlugins.EditorProcess.Protocol;

namespace Mavalonia.EditorPlugins.VisualStudio.Specifications.Documents;

///<summary>The extension's end and that of the editor process itself, with the lines of JSON that go between them.</summary>
public class When_a_document_and_an_editor_of_it_change_at_once
{
   const int Editor = 1;
   const string TextAtFirst = "The text that both have.";

   ///<param name="Seed">What it was made from: the same again leads to the same.</param>
   ///<param name="InTheDocument">The text of the document at the end.</param>
   ///<param name="InTheEditor">The text of the editor at the end.</param>
   ///<param name="Lost">What was inserted by either, and isn't there at the end.</param>
   sealed record Outcome(int Seed, string InTheDocument, string InTheEditor, string Lost);

   ///<summary>Insertions in both, and messages between them, in an order at random.</summary>
   static Outcome ChangeBothAtRandom(int seed)
   {
      var random = new Random(seed);
      Queue<string> toTheEditor = [], toTheDocument = [];
      var nextInserted = 'Ā';

      var document = new DocumentInMemory(TextAtFirst);
      using var synchronizedDocument = new SynchronizedDocument(document, Editor, message => toTheEditor.Enqueue(JsonSerializer.Serialize(message, Messages.Default.MessageFromIde)));

      var text = new TextDocument(TextAtFirst);
      using var synchronizedText = new SynchronizedText(text, "\n", (edit, changesBefore) =>
         toTheDocument.Enqueue(JsonSerializer.Serialize(new ItsProtocol.MessageToIde.Edit(Editor, changesBefore, edit.Replacements, edit.UndoStep), ItsProtocol.Messages.Default.MessageToIde)));

      for(var step = 0; step < 60; step++)
      {
         switch(random.Next(5))
         {
            case 0: text.Insert(random.Next(text.TextLength + 1), Inserted()); break;
            case 1: document.Change(new Replacement(random.Next(document.Text.Length + 1), 0, Inserted())); break;
            case 2 or 3: TakeInAMessageOfTheEditor(); break;
            case 4: TakeInAMessageOfTheDocument(); break;
         }
      }

      while(toTheEditor.Count + toTheDocument.Count > 0)
      {
         TakeInAMessageOfTheEditor();
         TakeInAMessageOfTheDocument();
      }

      return new Outcome(seed, document.Text, text.Text, string.Concat(Enumerable.Range('Ā', nextInserted - 'Ā').Select(it => (char)it).Except(document.Text)));

      string Inserted() => (nextInserted++).ToString();

      void TakeInAMessageOfTheEditor()
      {
         if(toTheDocument.TryDequeue(out var line)) synchronizedDocument.Make((MessageToIde.Edit)JsonSerializer.Deserialize(line, Messages.Default.MessageToIde)!);
      }

      void TakeInAMessageOfTheDocument()
      {
         if(!toTheEditor.TryDequeue(out var line)) return;

         switch(JsonSerializer.Deserialize(line, ItsProtocol.Messages.Default.MessageFromIde))
         {
            case ItsProtocol.MessageFromIde.Change change: synchronizedText.TakeIn(change.EditsBefore, change.Replacements); break;
            case ItsProtocol.MessageFromIde.Confirm confirm: synchronizedText.Confirm(confirm.Edits); break;
         }
      }
   }

   static readonly IReadOnlyList<Outcome> Outcomes = [..Enumerable.Range(0, 2_000).Select(ChangeBothAtRandom)];

   [XF] public void both_end_up_with_the_same_text() => Outcomes.Where(it => it.InTheDocument != it.InTheEditor).Must().BeEmpty();
   [XF] public void nothing_that_was_inserted_in_either_is_lost() => Outcomes.Where(it => it.Lost.Length > 0).Must().BeEmpty();
}
