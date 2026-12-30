using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Styling;
using Avalonia.Threading;
using AvaloniaEdit.Document;

namespace Mavalonia.DesktopHost.Checks;

///<summary>Types into the editor on the real desktop, also in the box that asks for the language of new code, corrects a misspelled word, and finds in it with the find bar, says whether what comes of it is right, and ends the application.<br/>
/// The exit code is 0 when it is right.</summary>
///<remarks>
/// The specifications run on the headless platform, which lacks what the real one has, such as input methods. That once hid that typing the first character threw.<br/>
/// The window is off the screen and never in front, and its popups, which Avalonia moves onto the screen, are drawn transparent, to disturb whoever is using the computer as little as possible.<br/>
/// It isn't unnoticeable, though: Magnus saw its windows while he watched a film full screen (2026-12-30). So run it once, and not again and again, such as to find out how often it fails.
/// </remarks>
class TypingCheck
{
   internal const string Argument = "--check-typing";

   const string Expected = "**bold** text the one\n\n- found\n- next one\n\n```csharp\nvar\n```";
   static readonly PixelPoint OffTheScreen = new(-30000, -30000);
   //bug: The check fails by chance, about once in thirty times: a key is sent this long after the one before, whether or not the window has done yet what that one does, such as giving the focus back as a menu closes. It's to wait for that instead.
   static readonly TimeSpan BetweenKeys = TimeSpan.FromMilliseconds(30); // So that the view is laid out and drawn between them, as when a person types.

   readonly MainWindow _window;
   readonly IClassicDesktopStyleApplicationLifetime _application;

   internal TypingCheck(MainWindow window, IClassicDesktopStyleApplicationLifetime application)
   {
      _window = window;
      _application = application;
   }

   internal void RunWhenTheWindowOpens()
   {
      DrawPopupsTransparent();
      _window.ShowActivated = false;
      _window.ShowInTaskbar = false;
      _window.WindowStartupLocation = WindowStartupLocation.Manual;
      _window.Position = OffTheScreen;
      _window.Opened += async (_, _) => await Run();

      Dispatcher.UIThread.UnhandledException += (_, failure) =>
      {
         failure.Handled = true;
         End(exitCode: 1, $"Typing threw:\n{failure.Exception}");
      };
   }

   static void DrawPopupsTransparent() => Application.Current!.Styles.Add(new Style(it => it.OfType<PopupRoot>())
   {
      Setters = { new Setter(Visual.OpacityProperty, 0d), new Setter(InputElement.IsHitTestVisibleProperty, false) }
   });

   async Task Run()
   {
      _window.Editor.Document = new TextDocument();
      var keyboard = new WindowsKeyboard(_window);
      keyboard.FocusTheWindow();

      await InTheRenderedView();
      await Type("**bold** text teh");
      await CorrectWordAtCaret();
      await Type(" one");
      await Press(KeyboardKey.Enter);
      await Type("- item");
      await Press(KeyboardKey.Enter);
      await Type("nexx");
      await Press(KeyboardKey.Backspace);

      await InTheSourceView();
      await Type("t");

      await InTheRenderedView();
      await Type(" one");

      await Press(KeyboardKey.Enter);
      await Press(KeyboardKey.Enter); // Out of the list.
      await Type("```cs");
      await Press(KeyboardKey.Enter);
      await Type("var");

      await TypeOverWhatIsFound("item", "found");

      var markdown = _window.Editor.Document.Text.ReplaceLineEndings("\n");
      if(markdown == Expected) End(exitCode: 0, "Typing works.");
      else End(exitCode: 1, $"Typing gave:\n{markdown}\n\nExpected:\n{Expected}");

      // The text goes on in the editor only when it gets the focus back from the menu.
      async Task CorrectWordAtCaret()
      {
         keyboard.HoldAlt();
         await Task.Delay(BetweenKeys);
         keyboard.PressWithAlt(KeyboardKey.Enter);
         await Task.Delay(BetweenKeys);
         keyboard.ReleaseAlt();
         await Task.Delay(BetweenKeys);
         await Press(KeyboardKey.Enter);
      }

      // The text ends up in the editor only when the match is selected, and the editor gets the focus as the bar closes.
      async Task TypeOverWhatIsFound(string textToFind, string text)
      {
         await Press(KeyboardKey.F3);
         await Type(textToFind);
         await Press(KeyboardKey.Enter);
         await Press(KeyboardKey.Escape);
         await Type(text);
      }

      async Task InTheRenderedView() => await In(showsSource: false);
      async Task InTheSourceView() => await In(showsSource: true);

      async Task In(bool showsSource)
      {
         _window.Editor.ShowsSource = showsSource;
         _window.Editor.FocusTheView();
         await Task.Delay(BetweenKeys);
      }

      async Task Type(string text)
      {
         foreach(var typed in text)
         {
            keyboard.Type(typed);
            await Task.Delay(BetweenKeys);
         }
      }

      async Task Press(KeyboardKey key)
      {
         keyboard.Press(key);
         await Task.Delay(BetweenKeys);
      }
   }

   void End(int exitCode, string result)
   {
      Console.WriteLine(result);
      _application.Shutdown(exitCode);
   }
}
