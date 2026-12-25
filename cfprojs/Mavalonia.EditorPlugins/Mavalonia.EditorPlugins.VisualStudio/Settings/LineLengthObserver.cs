using System.Runtime.InteropServices;
using Mavalonia.EditorPlugins.VisualStudio.Tabs;
using Microsoft.VisualStudio.Shell;

namespace Mavalonia.EditorPlugins.VisualStudio.Settings;

///<summary>Has the lines of the editors be as long as the user's settings in Tools > Options > Mavalonia Markdown Editor say, also when the user changes them.</summary>
///<remarks>Visual Studio shows, checks and keeps the settings, as <c>registration.json</c> declares them.</remarks>
[Guid("c7d1c0f4-6a3b-4a43-9d1a-0d0f2a7f5e36")]
sealed class LineLengthObserver(SettingsObserverArguments args, Editors editors) : SettingsObserver(args, callOnMainThread: true)
{
   internal const string WrapLongLines = "mavaloniaMarkdownEditor.wrapLongLines";
   internal const string MaxLineLength = "mavaloniaMarkdownEditor.maxLineLength";

   protected override string[] ObservedMonikerPatterns => [WrapLongLines, MaxLineLength];

   ///<summary>Called for each setting that has changed, and for both to begin with.</summary>
   protected override void SettingChanged(string moniker) => editors.MaxLineLength = SettingsReader.GetValueOrThrow<bool>(WrapLongLines) ? SettingsReader.GetValueOrThrow<int>(MaxLineLength) : null;
}
