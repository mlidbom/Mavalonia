using System.Runtime.CompilerServices;
using Compze.xUnitBDD;

namespace Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

///<summary>An <see cref="XFAttribute">[XF]</see> that runs on the UI thread, constructors and disposal included.<br/>
/// For specifications that create or use Avalonia controls.</summary>
[AttributeUsage(AttributeTargets.Method)]
sealed class XFOnUIThreadAttribute([CallerFilePath] string? sourceFilePath = null, [CallerLineNumber] int sourceLineNumber = -1)
   : ExclusiveFactAttribute(sourceFilePath, sourceLineNumber)
{
   protected override async ValueTask RunTestAsync(Func<ValueTask> runTest) => await UIThread.Run(runTest);
}
