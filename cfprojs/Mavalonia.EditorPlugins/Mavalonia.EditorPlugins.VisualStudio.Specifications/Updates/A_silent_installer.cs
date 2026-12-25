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
}
