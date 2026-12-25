namespace Mavalonia.Markdown.Controls.Specifications.Included_code.What_a_line_includes;

///<summary>Which code of a file, <c>f.cs</c>, a line shows, and where a click on the code leads, as docfx reads the line.</summary>
static class LineThatIncludesCode
{
   internal const string WithRegions = "a\n#region one\nb\n#region two\nc\n#endregion\nd\n#endregion\ne";

   static ViewInAWindow Show(string line, string file)
   {
      var view = new ViewInAWindow(line) { View = { CodeFiles = new CodeFilesInMemory { ["f.cs"] = file } } };
      view.Window.RenderFrame();
      return view;
   }

   internal static string ShownBy(string line, string file) => Show(line, file).View.DisplayedText;
   internal static string TargetOfTheLine(string line, string file) => Show(line, file).ClickWithCtrl(line).ClickedLinks.Single();

   ///<param name="part">What the line has after the path of the file, to say which part of it to include.</param>
   ///<param name="file">The text of the file.</param>
   internal static string ShownOf(string part, string file) => ShownBy($"[!code-csharp[](f.cs{part})]", file);

   ///<inheritdoc cref="ShownOf"/>
   internal static string TargetOf(string part, string file) => TargetOfTheLine($"[!code-csharp[](f.cs{part})]", file);
}
