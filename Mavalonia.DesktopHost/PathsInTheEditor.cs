using System.Text.RegularExpressions;
using AvaloniaEdit.Document;
using Mavalonia.Markdown.Controls;
using Mavalonia.Markdown.Rendering.Texts;

namespace Mavalonia.DesktopHost;

///<summary>Shows the paths that the text of a <see cref="MarkdownEditor"/> mentions as links, as an application does that knows what its texts are about: it finds them anew each time the text changes.</summary>
sealed partial class PathsInTheEditor
{
   readonly MarkdownEditor _editor;

   internal PathsInTheEditor(MarkdownEditor editor, TextDocument document)
   {
      _editor = editor;
      document.TextChanged += (_, _) => LinkThem();
      editor.PropertyChanged += (_, change) =>
      {
         if(change.Property == MarkdownEditor.ReadsFrontMatterProperty) LinkThem();
      };
      LinkThem();
   }

   ///<summary>They're found in the text without markup, so that the paths that links written in the markdown lead to aren't linked in the source view.</summary>
   void LinkThem()
   {
      var text = _editor.PlainText;
      _editor.Links = [..APath().Matches(text.Value).Select(it => new SourceLink(text.SourceOf(new PlainTextRange(it.Index, it.Length)), it.Value))];
   }

   ///<summary>Such as <c>src/Answers.cs</c> or <c>src/Answers.cs:12</c>.</summary>
   [GeneratedRegex(@"(?<![\w./\\:-])[\w-][\w.-]*(/[\w.-]+)*/[\w.-]*\.\w+(:\d+)?")]
   private static partial Regex APath();
}
