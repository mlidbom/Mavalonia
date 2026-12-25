namespace Mavalonia.EditorPlugins.EditorProcess.Embedding;

///<summary>What Windows tells a window.</summary>
static class WindowMessage
{
   internal const uint SetFocus = 0x0007;
   internal const uint KillFocus = 0x0008;
   internal const uint ScaleChanged = 0x02E0;

   ///<summary>Only a child window is told this, and only a window that isn't one is told <see cref="ScaleChanged"/>.</summary>
   internal const uint ScaleOfTheParentChanged = 0x02E3;
}
