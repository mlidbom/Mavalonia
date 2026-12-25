using System.Threading.Channels;
using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.Markdown.CodeInclusions;

namespace Mavalonia.Markdown.Specifications.CodeInclusions;

public class Local_code_files : IDisposable
{
   static readonly TimeSpan LongEnough = TimeSpan.FromSeconds(20);

   readonly DirectoryInfo _folder = Directory.CreateTempSubdirectory("Mavalonia local code files ");
   readonly LocalCodeFiles _files;

   ///<summary>One for each time that a change was told of. A change may be on its way still as the specification ends, so it's nothing that is disposed.</summary>
   readonly Channel<bool> _changes = Channel.CreateUnbounded<bool>();

   public Local_code_files()
   {
      Directory.CreateDirectory(PathOf("docs"));
      Write("docs/a.cs", "a");
      _files = new LocalCodeFiles(PathOf("docs"));
      _files.Changed += (_, _) => _changes.Writer.TryWrite(true);
   }

   public void Dispose()
   {
      _files.Dispose();
      _folder.Delete(recursive: true);
   }

   async Task<bool> IsAChangeToldWithin(TimeSpan time)
   {
      using var end = new CancellationTokenSource(time);
      try
      {
         return await _changes.Reader.ReadAsync(end.Token);
      }
      catch(OperationCanceledException)
      {
         return false;
      }
   }

   string PathOf(string path) => Path.Combine(_folder.FullName, path);
   void Write(string path, string text) => File.WriteAllText(PathOf(path), text);

   public class have_the_text_of : Local_code_files
   {
      [XF] public async Task a_file_in_the_folder() => (await _files.TextOf("a.cs")).Must().Be("a");

      [XF] public async Task a_file_in_a_folder_beside_it()
      {
         Directory.CreateDirectory(PathOf("code"));
         Write("code/b.cs", "b");
         (await _files.TextOf("../code/b.cs")).Must().Be("b");
      }

      [XF] public async Task a_file_with_a_full_path() => (await _files.TextOf(PathOf("docs/a.cs"))).Must().Be("a");

      [XF] public async Task a_file_whose_name_has_a_space_that_is_escaped_as_in_a_link()
      {
         Write("docs/b c.cs", "b c");
         (await _files.TextOf("b%20c.cs")).Must().Be("b c");
      }

      [XF] public async Task a_file_that_another_program_is_about_to_be_done_writing()
      {
         var writer = new FileStream(PathOf("docs/a.cs"), FileMode.Open, FileAccess.Write, FileShare.None);
         var text = _files.TextOf("a.cs");
         await Task.Delay(20);
         await writer.DisposeAsync();
         (await text).Must().Be("a");
      }
   }

   public class have_no_text_of : Local_code_files
   {
      async Task HaveNoTextOf(string path) => (await _files.TextOf(path) is null).Must().BeTrue();

      [XF] public Task a_file_that_does_not_exist() => HaveNoTextOf("b.cs");
      [XF] public Task a_file_in_a_folder_that_does_not_exist() => HaveNoTextOf("b/c.cs");
      [XF] public Task a_folder() => HaveNoTextOf(".");
      [XF] public Task a_file_of_another_machine() => HaveNoTextOf(@"\\localhost\c$\Windows\win.ini");
      [XF] public Task a_file_of_another_machine_whose_path_is_escaped() => HaveNoTextOf("%5C%5Clocalhost/c$/Windows/win.ini");
      [XF] public Task a_device() => HaveNoTextOf(@"\\.\C:");
      [XF] public Task a_drive() => HaveNoTextOf("C:/");
      [XF] public Task the_drive_that_the_folder_is_on() => HaveNoTextOf("/");
      [XF] public Task what_goes_further_up_than_there_are_folders() => HaveNoTextOf(string.Concat(Enumerable.Repeat("../", 40)));
      [XF] public Task what_cannot_be_a_path() => HaveNoTextOf("a|b?*<>:c\n.cs");

      [XF] public Task what_cannot_be_a_path_since_it_has_a_zero_character() => HaveNoTextOf("a%00b.cs");
      [XF] public Task what_cannot_be_a_path_since_it_is_too_long() => HaveNoTextOf(new string('a', 40_000));

      [XF] public async Task a_file_that_is_not_text()
      {
         Write("docs/b.exe", "MZ\0b");
         await HaveNoTextOf("b.exe");
      }

      [XF] public async Task a_file_that_is_far_longer_than_code_is()
      {
         Write("docs/b.log", new string('b', 1_000_001));
         await HaveNoTextOf("b.log");
      }

      [XF] public async Task any_file_once_they_are_disposed()
      {
         _files.Dispose();
         await HaveNoTextOf("a.cs");
      }
   }

   public class tell_when : Local_code_files
   {
      async Task IsTold() => (await IsAChangeToldWithin(LongEnough)).Must().BeTrue();

      public tell_when() => _files.TextOf("a.cs").Wait(LongEnough);

      [XF] public async Task a_file_is_written_that_they_were_asked_for()
      {
         Write("docs/a.cs", "b");
         await IsTold();
      }

      [XF] public async Task such_a_file_is_deleted()
      {
         File.Delete(PathOf("docs/a.cs"));
         await IsTold();
      }

      [XF] public async Task another_file_takes_its_place_as_when_an_IDE_saves_it()
      {
         Write("docs/a.tmp", "b");
         File.Move(PathOf("docs/a.tmp"), PathOf("docs/a.cs"), overwrite: true);
         await IsTold();
      }

      [XF] public async Task a_file_is_made_that_they_were_asked_for_in_vain()
      {
         await _files.TextOf("b.cs");
         Write("docs/b.cs", "b");
         await IsTold();
      }

      [XF] public async Task a_file_changes_whose_folder_was_made_after_it_was_first_asked_for()
      {
         await _files.TextOf("later/b.cs");
         Directory.CreateDirectory(PathOf("docs/later"));
         await _files.TextOf("later/b.cs");
         Write("docs/later/b.cs", "b");
         await IsTold();
      }

      [XF] public async Task a_file_changes_whose_folder_was_deleted_and_made_again()
      {
         Directory.CreateDirectory(PathOf("docs/again"));
         Write("docs/again/b.cs", "b");
         await _files.TextOf("again/b.cs");
         Directory.Delete(PathOf("docs/again"), recursive: true);
         await IsTold();
         await Task.Delay(300); // The end of the folder is told of in several ways, one after the other.

         Directory.CreateDirectory(PathOf("docs/again"));
         await _files.TextOf("again/b.cs");
         while(_changes.Reader.TryRead(out _)) {}
         Write("docs/again/b.cs", "c");
         await IsTold();
      }
   }

   [XF] public async Task do_not_tell_of_a_file_that_they_were_not_asked_for()
   {
      await _files.TextOf("a.cs");
      Write("docs/b.cs", "b");
      (await IsAChangeToldWithin(TimeSpan.FromMilliseconds(300))).Must().BeFalse();
   }
}
