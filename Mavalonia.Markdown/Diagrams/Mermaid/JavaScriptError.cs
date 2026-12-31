using Jint;
using Jint.Native.Object;

namespace Mavalonia.Markdown.Diagrams.Mermaid;

///<summary>An error that Mermaid threw: a <c>MermaidError</c>, or another.</summary>
sealed class JavaScriptError
{
   readonly ObjectInstance _error;

   internal JavaScriptError(ObjectInstance error) => _error = error;

   ///<summary>Such as <c>LIMIT</c>. <c>undefined</c> when it isn't a <c>MermaidError</c>.</summary>
   internal string Code => _error.Get("code").ToString();

   ///<summary>Where in the description it is. Null when it doesn't say: Mermaid has 0 as the offset then too, and no diagnostics.</summary>
   internal int? Offset => HasDiagnostics ? (int)_error.Get("offset").AsNumber() : null;

   ///<summary>One line. The whole message repeats the line of the description, with a mark below it.</summary>
   internal string Message => (_error.Get("shortMessage") is { } message && message.IsString() ? message : _error.Get("message")).ToString();

   bool HasDiagnostics => _error.Get("diagnostics") is ObjectInstance diagnostics && diagnostics.Get("length").AsNumber() > 0;
}
