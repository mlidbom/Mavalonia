namespace Mavalonia.EditorPlugins.VisualStudio.Shortcuts;

///<summary>The numbers that Windows gives keys.</summary>
static class VirtualKey
{
   internal const int Backspace = 0x08;

   ///<summary>Shift, whichever of the two it is, and so on.</summary>
   internal const int Shift = 0x10, Control = 0x11, Alt = 0x12;
   internal const int CapsLock = 0x14;
   internal const int LeftWindows = 0x5B, RightWindows = 0x5C;
   internal const int NumLock = 0x90, ScrollLock = 0x91;
   internal const int LeftShift = 0xA0, LeftControl = 0xA2, LeftAlt = 0xA4, RightAlt = 0xA5;

   ///<summary>One that no keyboard has.</summary>
   internal const int Unassigned = 0xE8;
   internal const int Last = 0xFE;
}
