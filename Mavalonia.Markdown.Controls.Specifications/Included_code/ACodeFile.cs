namespace Mavalonia.Markdown.Controls.Specifications.Included_code;

///<summary>A C# file, <see cref="Path"/>, that markdown includes code from.</summary>
static class ACodeFile
{
   internal const string Path = "shop.cs";

   ///<summary>Its region <c>order</c> is on the lines 4 to 7.</summary>
   internal const string Text = "class Shop\n{\n   #region order\n   void Order()\n   {\n      Pay();\n   }\n   #endregion\n}\n";

   ///<summary>What is shown of the region: without the indentation that all of it has.</summary>
   internal const string Region = "void Order()\n{\n   Pay();\n}";

   ///<summary>The line of markdown that includes the region.</summary>
   internal const string InclusionOfTheRegion = "[!code-csharp[](shop.cs#order)]";

   internal static CodeFilesInMemory InMemory => new() { [Path] = Text };
}
