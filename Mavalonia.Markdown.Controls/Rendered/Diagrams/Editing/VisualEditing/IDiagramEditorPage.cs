using Avalonia.Controls;
using Avalonia.Media;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing.VisualEditing;

///<summary>The web page in which a person edits a diagram: <c>diagram-editor.html</c> of the package Visimer, shown in a control. <see cref="DiagramEditorProtocol"/> knows what it and the application send each other.</summary>
interface IDiagramEditorPage
{
   Control Control { get; }

   ///<summary>What is seen until the page is loaded.</summary>
   Color Background { set; }

   ///<summary>Raised with each message that the page sends.</summary>
   event Action<string>? MessageReceived;

   event Action<DiagramEditorFailure>? Failed;

   ///<summary>Starts loading the page. It sends a message once it's loaded.</summary>
   void Load();

   ///<summary>Has the page run <paramref name="script"/>, once it's loaded.</summary>
   void Run(string script);

   ///<summary>Gives the page the keyboard focus. What had it in the page when that lost it has it again.</summary>
   void Focus();
}
