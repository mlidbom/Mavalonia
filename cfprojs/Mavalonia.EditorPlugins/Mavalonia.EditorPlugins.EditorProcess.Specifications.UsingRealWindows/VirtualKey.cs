namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.UsingRealWindows;

///<summary>The numbers that Windows gives keys.</summary>
static class VirtualKey
{
   internal const int Tab = 0x09;
   internal const int Enter = 0x0D;
   internal const int Escape = 0x1B;
   internal const int End = 0x23;
   internal const int F4 = 0x73;
   internal const int Shift = 0xA0;
   internal const int Control = 0xA2;
   internal const int Alt = 0xA4;

   ///<summary>Windows gives each modifier key a number for the left one, one for the right one, and one for either.</summary>
   internal static int WithoutItsSide(int key) => key switch
   {
      Shift => 0x10,
      Control => 0x11,
      Alt => 0x12,
      _ => key
   };
}
