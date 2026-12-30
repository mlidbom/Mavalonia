using System.Runtime.InteropServices;
using Mavalonia.EditorPlugins.VisualStudio.Tabs;
using Microsoft.VisualStudio.Shell;

namespace Mavalonia.EditorPlugins.VisualStudio.Settings;

///<summary>Has the diffs in the editors be as high as the user's settings in Tools > Options > Mavalonia Markdown Editor say, also when the user changes them.</summary>
///<remarks>Visual Studio shows, checks and keeps the settings, as <c>registration.json</c> declares them.</remarks>
[Guid("0a6e2a0d-8f0c-4a7e-b0b2-5e4c1d9a7f21")]
sealed class DiffHeightObserver(SettingsObserverArguments args, Editors editors) : SettingsObserver(args, callOnMainThread: true)
{
   internal const string ScrollLongDiffs = "mavaloniaMarkdownEditor.scrollLongDiffs";
   internal const string MaxDiffLines = "mavaloniaMarkdownEditor.maxDiffLines";

   protected override string[] ObservedMonikerPatterns => [ScrollLongDiffs, MaxDiffLines];

   ///<summary>Called for each setting that has changed, and for both to begin with.</summary>
   protected override void SettingChanged(string moniker) => editors.MaxDiffLines = SettingsReader.GetValueOrThrow<bool>(ScrollLongDiffs) ? SettingsReader.GetValueOrThrow<int>(MaxDiffLines) : null;
}
