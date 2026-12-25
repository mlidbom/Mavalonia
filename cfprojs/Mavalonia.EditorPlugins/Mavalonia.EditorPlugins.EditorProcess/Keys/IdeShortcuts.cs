namespace Mavalonia.EditorPlugins.EditorProcess.Keys;

///<summary>What the editors know of the shortcuts of the IDE: which keys are for it, also when an editor could use them.</summary>
sealed class IdeShortcuts
{
   ///<summary>Those that shortcuts of two strokes start with.</summary>
   internal IReadOnlyList<KeyStroke> FirstStrokes { private get; set; } = [];

   ///<summary>Whether every key pressed now is for the IDE, since it's, or may be, the second stroke of a shortcut.</summary>
   ///<remarks>So also in the moment before the IDE has told that it waits for one: the next key may be pressed sooner than that.</remarks>
   internal bool AwaitsASecondStroke { get; set; }

   ///<summary>To be told of each key stroke that the IDE is given.</summary>
   internal void Given(KeyStroke stroke)
   {
      if(FirstStrokes.Any(it => it.IsTheSameAs(stroke))) AwaitsASecondStroke = true;
   }
}
