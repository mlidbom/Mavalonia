namespace Mavalonia.Markdown.SpellChecking;

///<summary>What is to be written in place of what to make one word of another, with the letters that both start and end with left as they are, and so with the formatting that they have.</summary>
///<remarks>Letters are never only inserted before the first letter of the word, but written in place of that too: before it, they wouldn't get the formatting of the word.</remarks>
readonly record struct WordDifference
{
   internal WordDifference(string word, string other)
   {
      var shorter = Math.Min(word.Length, other.Length);
      Start = word.AsSpan().CommonPrefixLength(other);
      var lettersAfterIt = Enumerable.Range(0, shorter - Start).TakeWhile(it => word[^(it + 1)] == other[^(it + 1)]).Count();
      if(Start == 0 && lettersAfterIt == word.Length) lettersAfterIt--;

      End = word.Length - lettersAfterIt;
      NewText = other[Start..^lettersAfterIt];
   }

   ///<summary>The index of the first letter of the word that is replaced.</summary>
   internal int Start { get; }

   ///<summary>The index after the last letter of the word that is replaced. <see cref="Start"/> when letters are only inserted.</summary>
   internal int End { get; }

   ///<summary>What is written there. Empty when letters are only removed.</summary>
   internal string NewText { get; }
}
