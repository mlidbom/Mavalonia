using System.Text.Json;
using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.EditorPlugins.EditorProcess.Keys;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Mavalonia.EditorPlugins.EditorProcess.Texts;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.Protocol;

///<summary>The plugins of the IDEs, which aren't written in C#, read and write just this.</summary>
public class Messages_as_lines_of_JSON
{
   static MessageFromIde Read(string line) => JsonSerializer.Deserialize(line, Messages.Default.MessageFromIde)!;
   static string Written(MessageToIde message) => JsonSerializer.Serialize(message, Messages.Default.MessageToIde);

   [XF] public void open_is_read() => Read("""{"kind":"open","editor":1,"text":"one\ntwo","lineBreak":"\r\n"}""").Must().Be(new MessageFromIde.Open(1, "one\ntwo", "\r\n"));
   [XF] public void open_with_a_folder_is_read() => Read("""{"kind":"open","editor":1,"text":"one","lineBreak":"\n","folder":"C:\\docs"}""").Must().Be(new MessageFromIde.Open(1, "one", "\n", @"C:\docs"));
   [XF] public void show_is_read() => Read("""{"kind":"show","editor":1,"window":123456}""").Must().Be(new MessageFromIde.Show(1, 123456));
   [XF] public void hide_is_read() => Read("""{"kind":"hide","editor":1}""").Must().Be(new MessageFromIde.Hide(1));
   [XF] public void fit_is_read() => Read("""{"kind":"fit","editor":1}""").Must().Be(new MessageFromIde.Fit(1));
   [XF] public void focus_is_read() => Read("""{"kind":"focus","editor":1}""").Must().Be(new MessageFromIde.Focus(1));
   [XF] public void close_is_read() => Read("""{"kind":"close","editor":1}""").Must().Be(new MessageFromIde.Close(1));
   [XF] public void confirm_is_read() => Read("""{"kind":"confirm","editor":1,"edits":5}""").Must().Be(new MessageFromIde.Confirm(1, 5));
   [XF] public void reset_is_read() => Read("""{"kind":"reset","editor":1,"text":"one"}""").Must().Be(new MessageFromIde.Reset(1, "one"));
   [XF] public void dictionariesChanged_is_read() => Read("""{"kind":"dictionariesChanged","editor":1}""").Must().Be(new MessageFromIde.DictionariesChanged(1));
   [XF] public void words_is_read() => Read("""{"kind":"words","editor":1,"question":2,"answer":["the","ten"]}""").Must().Satisfy(it => it is MessageFromIde.Words { Editor: 1, Question: 2, Answer: ["the", "ten"] });
   [XF] public void awaitSecondStroke_is_read() => Read("""{"kind":"awaitSecondStroke","isAwaited":true}""").Must().Be(new MessageFromIde.AwaitSecondStroke(true));

   [XF] public void appearance_is_read() =>
      Read("""{"kind":"appearance","isDark":true,"background":"#1E1F22","foreground":"#BCBEC4","fontSize":13.5}""").Must().Be(new MessageFromIde.Appearance(true, "#1E1F22", "#BCBEC4", 13.5));

   [XF] public void maxLineLength_is_read() => Read("""{"kind":"maxLineLength","characters":80}""").Must().Be(new MessageFromIde.MaxLineLength(80));
   [XF] public void maxDiffLines_is_read() => Read("""{"kind":"maxDiffLines","lines":25}""").Must().Be(new MessageFromIde.MaxDiffLines(25));
   [XF] public void maxDiffLines_without_a_limit_is_read() => Read("""{"kind":"maxDiffLines"}""").Must().Be(new MessageFromIde.MaxDiffLines());
   [XF] public void maxLineLength_without_a_limit_is_read() => Read("""{"kind":"maxLineLength"}""").Must().Be(new MessageFromIde.MaxLineLength());

   [XF] public void change_is_read() =>
      Read("""{"kind":"change","editor":1,"editsBefore":2,"replacements":[{"offset":3,"removedLength":4,"inserted":"five"}],"isUndo":true}""")
        .Must().Satisfy(it => it is MessageFromIde.Change { Editor: 1, EditsBefore: 2, Replacements: [{ Offset: 3, RemovedLength: 4, Inserted: "five" }], IsUndo: true });

   [XF] public void firstStrokes_is_read_with_keys_said_by_their_number_and_by_their_character() =>
      Read("""{"kind":"firstStrokes","strokes":[{"virtualKey":75,"control":true,"alt":false,"shift":false},{"character":".","control":true,"alt":false,"shift":true}]}""")
        .Must().Satisfy(it => ((MessageFromIde.FirstStrokes)it).Strokes.SequenceEqual(new[] { new KeyStroke(75, null, true, false, false), new KeyStroke(null, ".", true, false, true) }));

   [XF] public void edit_is_written() =>
      Written(new MessageToIde.Edit(1, 2, [new Replacement(3, 4, "five")], 6))
        .Must().Be("""{"kind":"edit","changesBefore":2,"replacements":[{"offset":3,"removedLength":4,"inserted":"five"}],"undoStep":6,"editor":1}""");

   [XF] public void focused_is_written() => Written(new MessageToIde.Focused(1)).Must().Be("""{"kind":"focused","editor":1}""");

   [XF] public void key_is_written() =>
      Written(new MessageToIde.Key(1, true, 83, "S", true, false, false, 1798203600000))
        .Must().Be("""{"kind":"key","isPressed":true,"virtualKey":83,"character":"S","control":true,"alt":false,"shift":false,"time":1798203600000,"editor":1}""");

   [XF] public void mouseButton_is_written() => Written(new MessageToIde.MouseButton(1, 4)).Must().Be("""{"kind":"mouseButton","button":4,"editor":1}""");
   [XF] public void openFile_is_written() => Written(new MessageToIde.OpenFile(1, "a.md", 12, 16)).Must().Be("""{"kind":"openFile","path":"a.md","line":12,"lastLine":16,"editor":1}""");
   [XF] public void openFile_without_a_line_is_written() => Written(new MessageToIde.OpenFile(1, "a.md", null, null)).Must().Be("""{"kind":"openFile","path":"a.md","line":null,"lastLine":null,"editor":1}""");
   [XF] public void openWebPage_is_written() => Written(new MessageToIde.OpenWebPage(1, "https://example.org/")).Must().Be("""{"kind":"openWebPage","address":"https://example.org/","editor":1}""");

   [XF] public void findMisspelled_is_written() => Written(new MessageToIde.FindMisspelled(1, 2, ["teh", "one"])).Must().Be("""{"kind":"findMisspelled","question":2,"words":["teh","one"],"editor":1}""");
   [XF] public void getSuggestions_is_written() => Written(new MessageToIde.GetSuggestions(1, 2, "teh")).Must().Be("""{"kind":"getSuggestions","question":2,"word":"teh","editor":1}""");
   [XF] public void addToDictionary_is_written() => Written(new MessageToIde.AddToDictionary(1, "teh")).Must().Be("""{"kind":"addToDictionary","word":"teh","editor":1}""");

   ///<summary>Each half of an emoji is a character of its own, and what is typed may be sent as two edits, of a half each.</summary>
   public class with_half_an_emoji
   {
      [XF] public void are_written_with_it() => Written(new MessageToIde.Edit(1, 0, [new Replacement(0, 0, "\U0001F600"[..1])], 1)).Must().Contain("""
                                                                                                                                                      "inserted":"\ud83d"
                                                                                                                                                      """);

      [XF] public void are_read_with_it() => ((MessageFromIde.Open)Read("""{"kind":"open","editor":1,"text":"\ud83d","lineBreak":"\n"}""")).Text.Must().Be("\U0001F600"[..1]);
   }

   [XF] public void any_character_comes_back_the_same()
   {
      var all = string.Concat(Enumerable.Range(0, char.MaxValue + 1).Select(it => (char)it));
      var line = Written(new MessageToIde.Edit(1, 0, [new Replacement(0, 0, all)], 1));
      line.Must().Satisfy(it => it.All(character => character is >= ' ' and <= '~'));
      ((MessageToIde.Edit)JsonSerializer.Deserialize(line, Messages.Default.MessageToIde)!).Replacements[0].Inserted.Must().Satisfy(it => it == all);
   }
}
