using Mavalonia.EditorPlugins.EditorProcess.Keys;
using Microsoft.VisualStudio.OLE.Interop;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;

namespace Mavalonia.EditorPlugins.VisualStudio.Shortcuts;

///<summary>What Visual Studio takes key strokes to mean, by the user's key bindings for the active window.</summary>
///<remarks>Visual Studio looks up a message that Windows has for a key, with the modifier keys that are down. So each stroke is looked up as such a message, while the keyboard is as if the keys of the stroke were down.</remarks>
sealed class Accelerators
{
   static readonly IReadOnlyList<int> KeysOfShortcuts =
   [
      ..Enumerable.Range(VirtualKey.Backspace, VirtualKey.Last - VirtualKey.Backspace)
                  .Where(it => it is not (>= VirtualKey.Shift and <= VirtualKey.Alt or >= VirtualKey.LeftShift and <= VirtualKey.RightAlt or VirtualKey.CapsLock or VirtualKey.NumLock or VirtualKey.ScrollLock or VirtualKey.LeftWindows or VirtualKey.RightWindows))
   ];

   static readonly IReadOnlyList<KeyStroke> AllStrokes =
   [
      ..from key in KeysOfShortcuts
        from control in new[] { false, true }
        from alt in new[] { false, true }
        from shift in new[] { false, true }
        select new KeyStroke(key, Character: null, control, alt, shift)
   ];

   readonly IVsFilterKeys2 _visualStudio = (IVsFilterKeys2)Package.GetGlobalService(typeof(SVsFilterKeys));

   ///<summary>Those that shortcuts of two strokes start with.</summary>
   ///<remarks>By the key bindings that hold in every window, as those of the Mavalonia tabs are, whichever window is active now.</remarks>
   internal IEnumerable<KeyStroke> FirstStrokes() => AllStrokes.Where(it => LookUp(it, __VSTRANSACCELEXFLAGS.VSTAEXF_NoFireCommand | __VSTRANSACCELEXFLAGS.VSTAEXF_IgnoreActiveKBScopes | __VSTRANSACCELEXFLAGS.VSTAEXF_UseGlobalKBScope).IsAFirstStroke);

   ///<summary>What a stroke means now: the command that it's bound to, after the first stroke of a shortcut that Visual Studio awaits the second of, if it does. No command when it's bound to none, or when it's itself such a first stroke.</summary>
   internal (Command? Command, bool IsAFirstStroke) MeaningOf(KeyStroke stroke) => LookUp(stroke, __VSTRANSACCELEXFLAGS.VSTAEXF_NoFireCommand);

   ///<summary>Has Visual Studio await the second stroke of a shortcut that starts with <paramref name="firstStroke"/>, and tell the user so in the status bar.</summary>
   internal void AwaitTheSecondStrokeAfter(KeyStroke firstStroke) => LookUp(firstStroke, __VSTRANSACCELEXFLAGS.VSTAEXF_Default);

   ///<summary>Has Visual Studio tell the user in the status bar that there is no such shortcut, and no longer await a second stroke.</summary>
   internal void TellThatThereIsNoCommandFor(KeyStroke secondStroke) => LookUp(secondStroke, __VSTRANSACCELEXFLAGS.VSTAEXF_Default);

   ///<summary>There is nothing to tell Visual Studio to do that. But any stroke that is the second of no shortcut has it do so.</summary>
   internal void StopAwaitingASecondStroke()
   {
      TellThatThereIsNoCommandFor(new KeyStroke(VirtualKey.Unassigned, Character: null, Control: false, Alt: false, Shift: false));
      ((IVsStatusbar)Package.GetGlobalService(typeof(SVsStatusbar))).SetText("");
   }

   (Command? Command, bool IsAFirstStroke) LookUp(KeyStroke stroke, __VSTRANSACCELEXFLAGS how)
   {
      using var _ = new KeyboardAsIfDown(stroke);
      MSG[] message = [KeyMessage.ForPressing(stroke)];
      _visualStudio.TranslateAcceleratorEx(message, (uint)how, 0, [], out var group, out var number, out var isBound, out var isAFirstStroke);
      return (isBound != 0 ? new Command(group, number) : null, isAFirstStroke != 0);
   }
}
