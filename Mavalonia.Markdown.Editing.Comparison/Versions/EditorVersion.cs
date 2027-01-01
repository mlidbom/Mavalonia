using System.Reflection;
using Mavalonia.Markdown.Editing.Comparison.Cases;
using Run = System.Func<string, int, int, string, (string ShownBefore, string? Exception, string Markdown, string Text, string Shown)>;

namespace Mavalonia.Markdown.Editing.Comparison.Versions;

///<summary>A version of the editor: that of the last release, or that of the checkout.</summary>
///<remarks>Each has types of its own, also of this program. So only types of .NET go between a version and the rest of the program.</remarks>
sealed class EditorVersion
{
   readonly Run _run;

   ///<param name="program">This program, loaded with the version of the editor that it's to use.</param>
   internal EditorVersion(Assembly program)
   {
      var runner = program.GetType(typeof(EditRunner).FullName!, throwOnError: true)!;
      _run = runner.GetMethod(nameof(EditRunner.Run), BindingFlags.Static | BindingFlags.NonPublic)!.CreateDelegate<Run>();
      Assembly = (Assembly)runner.GetProperty(nameof(EditRunner.EditorAssembly), BindingFlags.Static | BindingFlags.NonPublic)!.GetValue(null)!;
   }

   internal static readonly EditorVersion Checkout = new(typeof(EditRunner).Assembly);

   internal Assembly Assembly { get; }

   ///<summary>Such as <c>0.57.0</c> with the commit that it was built from.</summary>
   internal string Version => Assembly.GetCustomAttribute<AssemblyInformationalVersionAttribute>()!.InformationalVersion;

   internal EditResult Make(EditCase editCase)
   {
      var result = _run(editCase.Document, editCase.Selection.Start, editCase.Selection.End, editCase.Edit.Name);
      return new EditResult(result.ShownBefore, result.Exception, result.Markdown, result.Text, result.Shown);
   }
}
