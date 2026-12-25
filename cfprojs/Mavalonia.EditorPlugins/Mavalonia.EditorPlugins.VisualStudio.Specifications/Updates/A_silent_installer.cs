extern alias Extension;
using Compze.Must;
using Compze.xUnitBDD;
using Extension::Mavalonia.EditorPlugins.VisualStudio.Updates;

namespace Mavalonia.EditorPlugins.VisualStudio.Specifications.Updates;

public class A_silent_installer
{
   static SilentInstaller? For(string folder) => SilentInstaller.Of(@"C:\VS\Common7\IDE\", $@"C:\Users\someone\AppData\Local\Microsoft\VisualStudio\{folder}");

   [XF] public void is_for_the_instance_that_runs() => For("18.0_fb906655").Must().Be(new SilentInstaller(@"C:\VS\Common7\IDE\VSIXInstaller.exe", "fb906655"));

   ///<summary>It would change the instance without the suffix too.</summary>
   [XF] public void does_not_exist_for_a_Visual_Studio_that_was_started_with_a_suffix() => For("18.0_fb906655Exp").Must().BeNull();

   ///<summary>There's a program here that writes what it's started with, in place of Visual Studio's.</summary>
   [XF] public async Task is_started_without_a_window_and_for_its_instance_only()
   {
      var folder = Directory.CreateTempSubdirectory("mavalonia-silent-installer-");
      try
      {
         string program = Path.Combine(folder.FullName, "installer.cmd"), written = Path.Combine(folder.FullName, "arguments.txt");
         await File.WriteAllTextAsync(program, $"@echo %* > \"{written}.unfinished\" & move \"{written}.unfinished\" \"{written}\" > nul & exit");

         new SilentInstaller(program, "fb906655").Start(@"C:\temporary files\extension.vsix");

         for(var waited = TimeSpan.Zero; waited < TimeSpan.FromSeconds(20) && !File.Exists(written); waited += TimeSpan.FromMilliseconds(50)) await Task.Delay(50);
         (await File.ReadAllTextAsync(written)).Trim().Must().Be($"/quiet /instanceIds:fb906655 /logFile:{SilentInstaller.LogFileName} \"C:\\temporary files\\extension.vsix\"");
      }
      finally
      {
         folder.Delete(recursive: true);
      }
   }
}
