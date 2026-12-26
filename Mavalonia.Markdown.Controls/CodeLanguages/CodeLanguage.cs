namespace Mavalonia.Markdown.Controls.CodeLanguages;

///<summary>A language that a person can choose for a block of code, with what they may type to find it.</summary>
sealed class CodeLanguage
{
   readonly IReadOnlyList<string> _names;
   readonly IReadOnlyList<string> _fileExtensions;

   ///<param name="name">What people call it, such as <c>C#</c>.</param>
   ///<param name="word">What a fence says for it, such as <c>csharp</c>.</param>
   ///<param name="otherNames">What else it's called.</param>
   ///<param name="fileExtensions">Those of its files, with a space between each two. They find it only when they're typed in full, as it takes a few letters for many of them to start like the name of another language.</param>
   internal CodeLanguage(string name, string word, string[]? otherNames = null, string fileExtensions = "")
   {
      Name = name;
      Word = word;
      _names = [name, word, ..otherNames ?? []];
      _fileExtensions = fileExtensions.Split(' ', StringSplitOptions.RemoveEmptyEntries);
   }

   ///<summary>One that a person has added, which is called what the fence says.</summary>
   internal static CodeLanguage Added(string word) => new(word, word) { IsAdded = true };

   internal string Name { get; }

   internal string Word { get; }

   ///<summary>The <see cref="Word"/>, where the <see cref="Name"/> doesn't tell it already.</summary>
   internal string WordUnlessItIsTheName => Word.Equals(Name, StringComparison.OrdinalIgnoreCase) ? "" : Word;

   ///<summary>Whether a person has added it to the list, and can take it away again.</summary>
   internal bool IsAdded { get; private init; }

   ///<summary>Whether <paramref name="typed"/> is one of its names, or the extension of its files.</summary>
   internal bool IsCalled(string typed) => _names.Concat(_fileExtensions).Contains(typed, StringComparer.OrdinalIgnoreCase);

   internal bool HasANameThatStartsWith(string typed) => _names.Any(it => it.StartsWith(typed, StringComparison.OrdinalIgnoreCase));

   internal bool HasANameThatContains(string typed) => _names.Any(it => it.Contains(typed, StringComparison.OrdinalIgnoreCase));
}
