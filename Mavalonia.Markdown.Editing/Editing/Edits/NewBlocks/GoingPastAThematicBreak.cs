using Mavalonia.Markdown.Editing.Changes;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing.Edits.NewBlocks;

///<summary>Goes past a <see cref="ThematicBreak"/> once it's typed with dashes, to the empty paragraph after it, as starting a new block on it does. On it, what is typed next would make text of it.</summary>
///<remarks>
/// It's the third dash in a row that goes past it. In a list item written with a dash, the second one makes a <see cref="ThematicBreak"/>, <c>- --</c>, as the dash of the item is a part of it. But it may be the start of text, such as <c>--verbose</c>.<br/>
/// Three asterisks or underscores may be the start of text too, such as <c>***both***</c>, so they are only gone past by starting a new block.
///</remarks>
class GoingPastAThematicBreak
{
   const int DashesThatAreEnough = 3;

   readonly SourceChange _typing;
   readonly ThematicBreak _thematicBreak;

   GoingPastAThematicBreak(SourceChange typing, ThematicBreak thematicBreak)
   {
      _typing = typing;
      _thematicBreak = thematicBreak;
   }

   ///<summary>Null when <paramref name="typing"/> doesn't make enough dashes in a row for a <see cref="ThematicBreak"/>, such as when there were enough already, or when they are shown as text or start front matter.</summary>
   ///<param name="typed">What is typed.</param>
   ///<param name="typing">The change that types it.</param>
   internal static GoingPastAThematicBreak? ByTyping(string typed, SourceChange typing) =>
      MakesEnoughDashes(typed, typing) && typing.After.Blocks.OfType<ThematicBreak>().FirstOrDefault(it => it.Source.Touches(typing.Written.End)) is {} thematicBreak ? new GoingPastAThematicBreak(typing, thematicBreak) : null;

   static bool MakesEnoughDashes(string typed, SourceChange typing)
   {
      if(typed.Any(it => it != '-')) return false;

      var dashes = typing.After.Source.DashesAt(typing.Written.End).Length;
      return dashes >= DashesThatAreEnough && dashes - typed.Length < DashesThatAreEnough;
   }

   internal SourceChange Change() => _typing.FollowedBy(new GoingToAnEmptyParagraphAfter(_typing.After, _thematicBreak).Change());
}
