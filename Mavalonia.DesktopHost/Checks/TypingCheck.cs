using System.Diagnostics;
using Avalonia;
using Avalonia.Automation;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Styling;
using Avalonia.Threading;
using AvaloniaEdit.Document;

namespace Mavalonia.DesktopHost.Checks;

///<summary>Types into both views of the editor on the real desktop, and into the box that asks for the language of new code, which is a window of its own. Says whether what comes of it is right, and ends the application.<br/>
/// The exit code is 0 when it is right.</summary>
///<remarks>
/// The specifications run on a desktop in memory, which lacks what the real one has, such as input methods. That once hid that typing the first character threw.<br/>
/// The window is off the screen and never in front, and its popups, which Avalonia moves onto the screen, are drawn transparent, to disturb whoever is using the computer as little as possible.<br/>
/// It isn't unnoticeable, though: Magnus saw its windows while he watched a film full screen (2026-12-30). So run it once, and not again and again, such as to find out how often it fails.
/// </remarks>
class TypingCheck
{
   internal const string Argument = "--check-typing";

   static readonly PixelPoint OffTheScreen = new(-30000, -30000);
   static readonly TimeSpan BetweenKeys = TimeSpan.FromMilliseconds(30); // So that the view is laid out and drawn between them, as when a person types.
   static readonly TimeSpan MostToWait = TimeSpan.FromSeconds(10);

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
      await Type("**bold** tex");
      await UntilTheTextIs("**bold** tex");

      await InTheSourceView();
      await Type("t");
      await UntilTheTextIs("**bold** text");

      await InTheRenderedView();
      await Type(" one");
      await Press(KeyboardKey.Enter);
      await Type("```");
      await UntilTheTextIs("**bold** text one\n\n```\n\n```");

      await Until(() => HasTheLanguageBoxTheFocus, "the box that asks for the language has the focus");
      await Type("cs");
      await Press(KeyboardKey.Enter);
      await UntilTheTextIs("**bold** text one\n\n```csharp\n\n```");

      await Until(() => HasTheEditorTheFocus, "the editor has the focus again");
      await Type("var");
      await UntilTheTextIs("**bold** text one\n\n```csharp\nvar\n```");

      End(exitCode: 0, "Typing works.");

      async Task InTheRenderedView() => await In(showsSource: false);
      async Task InTheSourceView() => await In(showsSource: true);

      async Task In(bool showsSource)
      {
         _window.Editor.ShowsSource = showsSource;
         _window.Editor.FocusTheView();
         await Until(() => HasTheEditorTheFocus, "the editor has the focus");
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

   bool HasTheEditorTheFocus => _window.Editor.IsKeyboardFocusWithin;

   ///<summary>The box is in a window of its own, but there is one focus for all windows of the application.</summary>
   bool HasTheLanguageBoxTheFocus => _window.FocusManager?.GetFocusedElement() is TextBox box && AutomationProperties.GetName(box) == "Language of the code";

   async Task UntilTheTextIs(string markdown) => await Until(() => Markdown == markdown, $"the editor has this text:\n{markdown}");

   string Markdown => _window.Editor.Document.Text.ReplaceLineEndings("\n");

   ///<summary>Before the next key is sent, which would go elsewhere otherwise.</summary>
   async Task Until(Func<bool> isTrue, string whatIsTrue)
   {
      var waited = Stopwatch.StartNew();
      while(!isTrue())
      {
         if(waited.Elapsed > MostToWait) throw new TimeoutException($"Waited in vain until {whatIsTrue}\n\nThe editor has this text:\n{Markdown}");
         await Task.Delay(1);
      }
   }

   void End(int exitCode, string result)
   {
      Console.WriteLine(result);
      _application.Shutdown(exitCode);
   }
}
