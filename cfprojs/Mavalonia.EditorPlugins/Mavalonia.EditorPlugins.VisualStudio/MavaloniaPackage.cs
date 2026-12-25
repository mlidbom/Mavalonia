using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Threading;
using Mavalonia.EditorPlugins.VisualStudio.Appearance;
using Mavalonia.EditorPlugins.VisualStudio.Settings;
using Mavalonia.EditorPlugins.VisualStudio.Tabs;
using Mavalonia.EditorPlugins.VisualStudio.Updates;
using Microsoft.VisualStudio.ComponentModelHost;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;
using Microsoft.VisualStudio.Text.Classification;
using Task = System.Threading.Tasks.Task;

namespace Mavalonia.EditorPlugins.VisualStudio;

///<summary>What Visual Studio loads the extension by, once a file is opened that it may be for.</summary>
///<remarks>
/// The build makes the registration with Visual Studio of the attributes here. Of the editors registered for a file's extension, the one with the highest priority opens the file:<br/>
/// Visual Studio's own for .md has 0x100, and its text editor has 0x2A for .txt.
///</remarks>
[PackageRegistration(UseManagedResourcesOnly = true, AllowsBackgroundLoading = true)]
[Guid("5b1cf1c5-2a4a-4a53-9a55-6fd9df3b5a4e")]
[ProvideEditorFactory(typeof(MarkdownEditorFactory), nameResourceID: 101, deferUntilIntellisenseIsReady: false, TrustLevel = __VSEDITORTRUSTLEVEL.ETL_AlwaysTrusted)]
[ProvideEditorExtension(typeof(MarkdownEditorFactory), ".md", 0x200)]
[ProvideEditorExtension(typeof(MarkdownEditorFactory), ".markdown", 0x200)]
[ProvideEditorExtension(typeof(MarkdownEditorFactory), ".txt", 0x200)]
[ProvideSettingsManifest(PackageRelativeManifestFile = @"Settings\registration.json")]
[ProvideSettingsObserver(typeof(LineLengthObserver))]
[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable", Justification = "The base class is, and calls Dispose here.")]
public sealed class MavaloniaPackage : AsyncPackage
{
   Editors? _editors;
   readonly HttpClient _web = new();
   Updater? _updater;

   protected override async Task InitializeAsync(CancellationToken cancellationToken, IProgress<ServiceProgressData> progress)
   {
      await JoinableTaskFactory.SwitchToMainThreadAsync(cancellationToken);
      var components = await this.GetServiceAsync<SComponentModel, IComponentModel>();
      _editors = new Editors(JoinableTaskFactory, new TextEditorAppearance(components.GetService<IClassificationFormatMapService>(), components.GetService<IEditorFormatMapService>()));
      RegisterEditorFactory(new MarkdownEditorFactory(_editors));

      var extension = typeof(MavaloniaPackage).Assembly.GetName();
      _updater = new Updater(_web, extension.Version, Path.Combine(Path.GetTempPath(), $"{extension.Name}.vsix"), SilentInstaller.Of(AppDomain.CurrentDomain.BaseDirectory, UserLocalDataPath) is {} installer ? installer.Start : null, reason => ActivityLog.TryLogWarning("Mavalonia's updates", reason));
      Task.Run(_updater.DownloadAsync, cancellationToken).FileAndForget("mavalonia/updates"); // Nothing of Visual Studio waits for it.
   }

   ///<summary>Visual Studio calls it once the package is initialized.</summary>
   protected override Task<object?> CreateSettingsObserverAsync(Type observerType, SettingsObserverArguments args, CancellationToken token) => Task.FromResult<object?>(new LineLengthObserver(args, _editors!));

   protected override void Dispose(bool disposing)
   {
      if(disposing)
      {
         _editors?.Dispose();
         _updater?.InstallWhatIsDownloaded();
         _web.Dispose();
      }

      base.Dispose(disposing);
   }
}
