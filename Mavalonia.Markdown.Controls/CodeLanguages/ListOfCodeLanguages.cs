using System.Collections.ObjectModel;

namespace Mavalonia.Markdown.Controls.CodeLanguages;

///<summary>The languages that a person chooses from: the <see cref="KnownCodeLanguages"/>, and those that people have added.</summary>
sealed class ListOfCodeLanguages
{
   readonly ObservableCollection<string> _added;

   ///<param name="added">The words of those that people have added: <see cref="MarkdownEditor.AddedCodeLanguages"/>.</param>
   internal ListOfCodeLanguages(ObservableCollection<string> added) => _added = added;

   ///<summary>Those that are used most first, and then the others by name, with those that are added among them.</summary>
   IEnumerable<CodeLanguage> All => KnownCodeLanguages.UsedMost.Concat(KnownCodeLanguages.Others.Concat(Added).OrderBy(it => it.Name, StringComparer.OrdinalIgnoreCase));

   ///<summary>One may have been added before Mavalonia knew it.</summary>
   IEnumerable<CodeLanguage> Added => _added.Where(it => !KnownCodeLanguages.Has(it)).Select(CodeLanguage.Added);

   ///<summary>Those that <paramref name="typed"/> finds, the best first: those that are called that, such as C# by <c>cs</c>, then those with a name that starts with it, and then those with a name that contains it. All of them when nothing is typed.</summary>
   internal IReadOnlyList<CodeLanguage> FoundBy(string typed)
   {
      var all = All.ToList();
      return
      [
         ..all.Where(it => it.IsCalled(typed))
              .Concat(all.Where(it => it.HasANameThatStartsWith(typed)))
              .Concat(all.Where(it => it.HasANameThatContains(typed)))
              .Distinct()
      ];
   }

   ///<summary>The language that is called <paramref name="typed"/>. Null when none is.</summary>
   internal CodeLanguage? Called(string typed) => All.FirstOrDefault(it => it.IsCalled(typed));

   internal void Add(string word) => _added.Add(word);

   internal void Remove(CodeLanguage added) => _added.Remove(added.Word);
}
