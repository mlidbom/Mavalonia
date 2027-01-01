namespace Mavalonia.DesktopHost;

static class CommandLineEX
{
   ///<summary>The full path of the file that follows <paramref name="argument"/>, or null without that argument.</summary>
   internal static string? FindFile(this IReadOnlyList<string> arguments, string argument)
   {
      var at = arguments.ToList().IndexOf(argument);
      if(at < 0) return null;
      if(at + 1 >= arguments.Count) throw new ArgumentException($"{argument} needs a file after it.");

      return Path.GetFullPath(arguments[at + 1]);
   }
}
