using Mavalonia.EditorPlugins.EditorProcess.Texts;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.Texts;

///<summary>Makes texts and replacements at random, the same each time for the same seed.</summary>
sealed class RandomText(int seed)
{
   readonly Random _random = new(seed);

   ///<summary>What was inserted first. Each character inserted after it is the one after that before it, so that each can be told from all others.</summary>
   internal const int FirstInserted = 0x100;

   internal Random Random => _random;

   internal int CharactersInserted { get; private set; }

   string Inserted(int maxLength) => string.Concat(Enumerable.Range(0, _random.Next(maxLength + 1)).Select(_ => (char)(FirstInserted + CharactersInserted++)));

   internal Replacement ReplacementIn(string text)
   {
      var offset = _random.Next(text.Length + 1);
      return new Replacement(offset, _random.Next(Math.Min(4, text.Length - offset) + 1), Inserted(3));
   }
}
