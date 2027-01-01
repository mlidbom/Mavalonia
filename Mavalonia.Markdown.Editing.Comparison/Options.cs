using System.Globalization;
using System.Text.RegularExpressions;
using Mavalonia.Markdown.Editing.Comparison.Cases;
using Mavalonia.Markdown.Editing.Comparison.Differences;

namespace Mavalonia.Markdown.Editing.Comparison;

///<summary>What the program's arguments ask for: the names of sets of documents, or none for all of them, and the options below.</summary>
sealed class Options
{
   readonly List<DocumentSet> _sets = [];

   ///<summary><c>--all</c> makes the edits in all documents of a set, which takes minutes, and not only in a sample of them.</summary>
   bool _allDocuments;

   ///<summary><c>--without &lt;regex&gt;</c> leaves out the differences that match when they are printed, such as those that a change is meant to make.</summary>
   Regex? _without;

   Options() {}

   internal IReadOnlyList<DocumentSet> Sets => _sets is [] ? DocumentSet.All : _sets;

   ///<summary><c>--examples 50</c> prints as many differences of each kind.</summary>
   internal int ExampleCount { get; private set; } = 5;

   internal IEnumerable<string> GetDocuments(DocumentSet set) => _allDocuments ? set.Documents : set.Sample;

   internal bool IsLeftOut(Difference difference) => _without?.IsMatch(difference.ToString()) == true;

   internal static Options Parse(IEnumerable<string> arguments)
   {
      var options = new Options();
      var remaining = new Queue<string>(arguments);
      while(remaining.TryDequeue(out var argument))
         switch(argument)
         {
            case "--all":      options._allDocuments = true; break;
            case "--examples": options.ExampleCount = int.Parse(remaining.Dequeue(), CultureInfo.InvariantCulture); break;
            case "--without":  options._without = new Regex(remaining.Dequeue()); break;
            default:           options._sets.Add(DocumentSet.Find(argument)); break;
         }

      return options;
   }
}
