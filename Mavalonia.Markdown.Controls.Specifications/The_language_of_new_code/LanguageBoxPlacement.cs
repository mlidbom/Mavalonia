using Avalonia;

namespace Mavalonia.Markdown.Controls.Specifications.The_language_of_new_code;

///<summary>Where the box that asks for the language of new code is. All is from the corner of the editor's window.</summary>
///<param name="Caret">Where the editor's caret is: at the start of the code, and as high as the text of that line.</param>
///<param name="Box">All of the box.</param>
///<param name="TextBox">What the language is typed in.</param>
///<param name="List">The list of languages.</param>
///<param name="WindowSize">How large the editor's window is.</param>
///<param name="IsWindowOfItsOwn">Whether the box is a window of its own, and not drawn inside that of the editor.</param>
sealed record LanguageBoxPlacement(Rect Caret, Rect Box, Rect TextBox, Rect List, Size WindowSize, bool IsWindowOfItsOwn)
{
   internal bool IsRightBelowTheLine => IsCloseToTheLine(Box.Top - Caret.Bottom) && StartsAtTheCaret;
   internal bool IsRightAboveTheLine => IsCloseToTheLine(Caret.Top - Box.Bottom) && StartsAtTheCaret;

   ///<summary>So that what is typed in is beside the code, when the box is above that.</summary>
   internal bool HasTheListAboveWhatIsTypedIn => List.Bottom <= TextBox.Top + 1;

   internal bool GoesBelowTheWindow => Box.Bottom > WindowSize.Height;

   static bool IsCloseToTheLine(double distance) => distance is >= 0 and < 8;
   bool StartsAtTheCaret => Math.Abs(Box.Left - Caret.Left) < 2;
}
