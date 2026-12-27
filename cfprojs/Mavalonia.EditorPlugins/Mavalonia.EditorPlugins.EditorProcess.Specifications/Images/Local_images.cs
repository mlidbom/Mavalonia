using Compze.Must;
using Mavalonia.EditorPlugins.EditorProcess.Images;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.Images;

public class Local_images : IDisposable
{
   readonly AFolderWithImages _folder = new();
   readonly LocalImages _images;

   public Local_images() => _images = new LocalImages(_folder.FullPath);

   public void Dispose()
   {
      _images.Dispose();
      _folder.Dispose();
   }

   public class can_show : Local_images
   {
      async Task IsThere(string path) => (await _images.Load(path))!.Size.Must().Be(AFolderWithImages.SizeOfTheImages);

      [XFOnUIThread] public Task an_image_in_the_folder() => IsThere("shot.png");
      [XFOnUIThread] public Task an_image_in_a_folder_in_it() => IsThere("in here/a shot.png");
      [XFOnUIThread] public Task an_image_whose_path_is_escaped() => IsThere("in%20here/a%20shot.png");
      [XFOnUIThread] public Task an_image_by_its_full_path() => IsThere(_folder.FullPathOf("shot.png"));
   }

   public class can_not_show : Local_images
   {
      async Task IsNotThere(string path) => (await _images.Load(path)).Must().BeNull();

      static string OnThisMachineByItsName(string file) => $@"\\localhost\{file[0]}${file[2..]}";

      [XFOnUIThread] public Task a_file_that_there_is_not() => IsNotThere("missing.png");
      [XFOnUIThread] public Task a_folder() => IsNotThere("in here");
      [XFOnUIThread] public Task a_file_that_is_not_an_image() => IsNotThere("text.png");
      [XFOnUIThread] public Task an_SVG() => IsNotThere("drawing.svg");
      [XFOnUIThread] public Task an_image_on_the_web() => IsNotThere("https://example.org/shot.png");
      [XFOnUIThread] public Task an_image_of_another_machine() => IsNotThere(OnThisMachineByItsName(_folder.FullPathOf("shot.png")));
      [XFOnUIThread] public Task an_image_of_another_machine_whose_path_is_escaped() => IsNotThere(OnThisMachineByItsName(_folder.FullPathOf("shot.png")).Replace(@"\", "%5C", StringComparison.Ordinal));
      [XFOnUIThread] public Task a_device() => IsNotThere(@"\\.\pipe\shot.png");
      [XFOnUIThread] public Task what_can_not_be_a_path() => IsNotThere("shot\0.png");
      [XFOnUIThread] public Task no_path() => IsNotThere("");
   }

   [XFOnUIThread] public async Task that_are_disposed_while_one_is_being_loaded_leave_it_out()
   {
      var loading = _images.Load("shot.png");
      _images.Dispose();
      (await loading).Must().BeNull();
   }
}
