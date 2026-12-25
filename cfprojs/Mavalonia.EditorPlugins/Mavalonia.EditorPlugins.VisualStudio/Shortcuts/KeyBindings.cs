using Mavalonia.EditorPlugins.EditorProcess.Keys;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Microsoft.VisualStudio;
using Microsoft.VisualStudio.Shell;
using Microsoft.VisualStudio.Shell.Interop;
using Std97 = Microsoft.VisualStudio.VSConstants.VSStd97CmdID;

namespace Mavalonia.EditorPlugins.VisualStudio.Shortcuts;

///<summary>Has Visual Studio do what the user's key bindings say with the keys that are pressed in an editor and that the editor doesn't use.</summary>
sealed class KeyBindings(Action<MessageFromIde> send)
{
   readonly Accelerators _accelerators = new();

   ///<summary>Those that the editor process knows. Empty before it's told.</summary>
   HashSet<KeyStroke> _firstStrokes = [];
   bool _awaitsASecondStroke;
   MessageToIde.Key? _pressedLast;

   ///<summary>To be called when an editor process has been started.</summary>
   internal void TellTheFirstStrokes()
   {
      _firstStrokes = [.._accelerators.FirstStrokes()];
      send(new MessageFromIde.FirstStrokes([.._firstStrokes]));
   }

   ///<summary>To be told when the user comes back to an editor: a key pressed there is no longer the second stroke of a shortcut that was begun before.</summary>
   internal void StopAwaitingASecondStroke()
   {
      if(!_awaitsASecondStroke) return;

      _accelerators.StopAwaitingASecondStroke();
      Await(false);
   }

   internal void Take(MessageToIde.Key key)
   {
      if(key.IsPressed && !IsAModifierKey(key)) Press(new KeyStroke(key.VirtualKey, key.Character, key.Control, key.Alt, key.Shift));
      else if(IsAltReleasedAlone(key)) MenuBar.TakeTheFocus();
      _pressedLast = key.IsPressed ? key : null;
   }

   void Press(KeyStroke stroke)
   {
      var (command, isAFirstStroke) = _accelerators.MeaningOf(stroke);
      if(!_awaitsASecondStroke && isAFirstStroke != _firstStrokes.Contains(stroke with { Character = null })) TellTheFirstStrokes(); // The user has changed the key bindings, which Visual Studio tells nobody.

      var wasAwaitingASecondStroke = _awaitsASecondStroke;
      Await(isAFirstStroke);

      if(isAFirstStroke) _accelerators.AwaitTheSecondStrokeAfter(stroke);
      else if(command is null && wasAwaitingASecondStroke) _accelerators.TellThatThereIsNoCommandFor(stroke);
      else if(command is not null)
      {
         if(wasAwaitingASecondStroke) _accelerators.StopAwaitingASecondStroke();
         command.Execute();
      }
      else if(stroke is { Alt: true, Control: false, Character: {} letter }) MenuBar.OpenTheMenuOf(letter);
   }

   void Await(bool aSecondStroke)
   {
      _awaitsASecondStroke = aSecondStroke;
      send(new MessageFromIde.AwaitSecondStroke(aSecondStroke));
   }

   internal static void Click(MessageToIde.MouseButton button) => new Command(VSConstants.GUID_VSStandardCommandSet97, (uint)(button.Button == 4 ? Std97.ShellNavBackward : Std97.ShellNavForward)).Execute();

   bool IsAltReleasedAlone(MessageToIde.Key key) => !key.IsPressed && _pressedLast?.VirtualKey == key.VirtualKey && key.VirtualKey is VirtualKey.LeftAlt;

   static bool IsAModifierKey(MessageToIde.Key key) => key.VirtualKey is >= VirtualKey.LeftShift and <= VirtualKey.RightAlt;
}
