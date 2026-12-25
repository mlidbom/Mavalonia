using Mavalonia.EditorPlugins.EditorProcess.Texts;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.Texts;

static class ReplacementEX
{
   extension(string @this)
   {
      ///<summary>The text with <paramref name="replacements"/> made, each on the text that those before it have left.</summary>
      internal string With(IEnumerable<Replacement> replacements) => replacements.Aggregate(@this, (text, it) => text.Remove(it.Offset, it.RemovedLength).Insert(it.Offset, it.Inserted));

      internal string With(TextChange change) => @this.With(change.InSequence);
   }
}
