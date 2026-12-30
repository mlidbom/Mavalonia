using System.Diagnostics.CodeAnalysis;
using System.IO;
using System.Net.Http;
using System.Runtime.InteropServices;
using System.Threading;
using Mavalonia.EditorPlugins.VisualStudio.Appearance;
using Mavalonia.EditorPlugins.VisualStudio.Settings;
using Mavalonia.EditorPlugins.VisualStudio.Spelling;
using Mavalonia.EditorPlugins.VisualStudio.Tabs;
using Mavalonia.EditorPlugins.VisualStudio.Updates;
using Microsoft.VisualStudio;
using Microsoft.VisualStudio.ComponentModelHost;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Events;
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
[ProvideSettingsObserver(typeof(DiffHeightObserver))]
[ProvideSettingsObserver(typeof(SpellingLanguagesObserver))]
[SuppressMessage("Design", "CA1001:Types that own disposable fields should be disposable", Justification = "The base class is, and calls Dispose here.")]
public sealed class MavaloniaPackage : AsyncPackage
{
   Editors? _editors;
   SpellChecker? _spellChecker;
   readonly HttpClient _web = new();
   Updater? _updater;

   protected override async Task InitializeAsync(CancellationToken cancellationToken, IProgress<ServiceProgressData> progress)
   {
      await JoinableTaskFactory.SwitchToMainThreadAsync(cancellationToken);
      var components = await this.GetServiceAsync<SComponentModel, IComponentModel>();
      var solution = await this.GetServiceAsync<SVsSolution, IVsSolution>();
      _spellChecker = new SpellChecker(onChanged => LoadAddedWords(solution, onChanged));
      SolutionEvents.OnAfterOpenSolution += ReloadAddedWords;
      SolutionEvents.OnAfterCloseSolution += ReloadAddedWords;
      _editors = new Editors(JoinableTaskFactory, new TextEditorAppearance(components.GetService<IClassificationFormatMapService>(), components.GetService<IEditorFormatMapService>()), _spellChecker);
      RegisterEditorFactory(new MarkdownEditorFactory(_editors));

      var extension = typeof(MavaloniaPackage).Assembly.GetName();
      _updater = new Updater(_web, extension.Version, Path.Combine(Path.GetTempPath(), $"{extension.Name}.vsix"), SilentInstaller.Of(AppDomain.CurrentDomain.BaseDirectory, UserLocalDataPath) is {} installer ? installer.Start : null, reason => ActivityLog.TryLogWarning("Mavalonia's updates", reason));
      Task.Run(_updater.DownloadAsync, cancellationToken).FileAndForget("mavalonia/updates"); // Nothing of Visual Studio waits for it.
   }

   ///<summary>Those of the solution that is open, or, when none is, those that were added without one.</summary>
   AddedWords LoadAddedWords(IVsSolution solution, Action onChanged)
   {
      ErrorHandler.ThrowOnFailure(solution.GetSolutionInfo(out _, out var solutionFile, out _));
      return string.IsNullOrEmpty(solutionFile)
                ? AddedWords.ForNoSolution(Path.Combine(UserLocalDataPath, "Mavalonia", "Added words.DotSettings"), onChanged, LogWarning)
                : AddedWords.ForSolution(solutionFile, onChanged, LogWarning);

      static void LogWarning(string message) => ActivityLog.TryLogWarning("Mavalonia's spelling", message);
   }

   void ReloadAddedWords(object sender, EventArgs e) => _spellChecker!.ReloadAddedWords();

   ///<summary>Visual Studio calls it once the package is initialized.</summary>
   protected override Task<object?> CreateSettingsObserverAsync(Type observerType, SettingsObserverArguments args, CancellationToken token) =>
      Task.FromResult<object?>(observerType.Name switch
      {
         nameof(LineLengthObserver) => new LineLengthObserver(args, _editors!),
         nameof(DiffHeightObserver) => new DiffHeightObserver(args, _editors!),
         nameof(SpellingLanguagesObserver) => new SpellingLanguagesObserver(args, _spellChecker!),
         _ => throw new ArgumentOutOfRangeException(nameof(observerType), observerType, "The package provides no such observer.")
      });

   protected override void Dispose(bool disposing)
   {
      if(disposing)
      {
         SolutionEvents.OnAfterOpenSolution -= ReloadAddedWords;
         SolutionEvents.OnAfterCloseSolution -= ReloadAddedWords;
         _editors?.Dispose();
         _spellChecker?.Dispose();
         _updater?.InstallWhatIsDownloaded();
         _web.Dispose();
      }

      base.Dispose(disposing);
   }
}
