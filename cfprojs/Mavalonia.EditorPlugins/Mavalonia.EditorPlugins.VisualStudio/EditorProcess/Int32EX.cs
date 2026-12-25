using System.Globalization;

namespace Mavalonia.EditorPlugins.EditorProcess.Protocol;

static class Int32EX
{
   extension(int)
   {
      ///<summary>As that of .NET, which .NET Framework doesn't have.</summary>
      internal static int Parse(ReadOnlySpan<char> digits, NumberStyles style, IFormatProvider provider) => int.Parse(digits.ToString(), style, provider);
   }
}
