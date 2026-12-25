using AvaloniaEdit.Document;
using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Mavalonia.EditorPlugins.EditorProcess.Specifications.Texts;
using Mavalonia.EditorPlugins.EditorProcess.Synchronization;
using Mavalonia.EditorPlugins.EditorProcess.Texts;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.Synchronization;

public class When_a_text_is_edited_here_and_in_the_IDE_at_once
{
   const string TextAtFirst = "The text that both have.";

   ///<param name="Seed">What it was made from: the same again leads to the same.</param>
   ///<param name="Here">The text of the editor at the end.</param>
   ///<param name="InTheIde">The text of the IDE's document at the end.</param>
   ///<param name="Lost">What was inserted by either and removed by neither, and yet isn't there at the end.</param>
   sealed record Outcome(int Seed, string Here, string InTheIde, string Lost);

   ///<summary>Edits, changes and messages between the two, in an order at random. Nothing that is inserted is removed on purpose, so all of it must be there at the end.</summary>
   static Outcome EditBothAtRandom(int seed)
   {
      var random = new RandomText(seed);
      var ide = new SimulatedIde(TextAtFirst);
      var text = new TextDocument(TextAtFirst);
      using var synchronized = new SynchronizedText(text, "\n", (edit, changesBefore) => ide.Send(new MessageToIde.Edit(SimulatedIde.Editor, changesBefore, edit.Replacements, edit.UndoStep)));

      for(var step = 0; step < 60; step++)
      {
         switch(random.Random.Next(5))
         {
            case 0: EditHere(); break;
            case 1: ide.Change(AReplacementOfWhatWasThereAtFirstIn(ide.Text)); break;
            case 2 or 3 when ide.HasMessagesToTakeIn: ide.TakeInTheNextMessage(); break;
            case 4 when ide.HasMessagesToGive: TakeInAMessageHere(); break;
            default: break;
         }
      }

      while(ide.HasMessagesToGive || ide.HasMessagesToTakeIn)
      {
         if(ide.HasMessagesToTakeIn) ide.TakeInTheNextMessage();
         if(ide.HasMessagesToGive) TakeInAMessageHere();
      }

      var inserted = Enumerable.Range(RandomText.FirstInserted, random.CharactersInserted).Select(it => (char)it);
      return new Outcome(seed, text.Text, ide.Text, string.Concat(inserted.Except(text.Text)));

      void EditHere()
      {
         using(text.RunUpdate())
            for(var replacements = random.Random.Next(1, 4); replacements > 0; replacements--)
            {
               var replacement = AReplacementOfWhatWasThereAtFirstIn(text.Text);
               text.Replace(replacement.Offset, replacement.RemovedLength, replacement.Inserted);
            }
      }

      void TakeInAMessageHere()
      {
         switch(ide.NextMessage())
         {
            case MessageFromIde.Change change: synchronized.TakeIn(change.EditsBefore, change.Replacements); break;
            case MessageFromIde.Confirm confirm: synchronized.Confirm(confirm.Edits); break;
         }
      }

      Replacement AReplacementOfWhatWasThereAtFirstIn(string current)
      {
         var replacement = random.ReplacementIn(current);
         return current.Substring(replacement.Offset, replacement.RemovedLength).All(char.IsAscii) ? replacement : replacement with { RemovedLength = 0 };
      }
   }

   static readonly IReadOnlyList<Outcome> Outcomes = [..Enumerable.Range(0, 3_000).Select(EditBothAtRandom)];

   [XF] public void both_end_up_with_the_same_text() => Outcomes.Where(it => it.Here != it.InTheIde).Must().BeEmpty();
   [XF] public void nothing_that_either_inserted_is_lost() => Outcomes.Where(it => it.Lost.Length > 0).Must().BeEmpty();
}
