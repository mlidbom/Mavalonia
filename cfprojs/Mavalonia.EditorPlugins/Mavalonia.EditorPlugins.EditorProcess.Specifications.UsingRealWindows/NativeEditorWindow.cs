using System.Runtime.InteropServices;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.UsingRealWindows;

///<summary>A window of the editor process, such as the one that it has embedded in one of an IDE, as Windows and a person's hands deal with it.</summary>
///<remarks>What a person does with a window is done by the thread that the window belongs to, so <see cref="Resize"/>, <see cref="Maximize"/> and <see cref="Restore"/> have that thread do it.<br/>
/// When another thread does it, Windows changes the window before Avalonia is told of that. If Avalonia lays the window out in between, it undoes the change, such as by maximizing the window again.</remarks>
sealed partial class NativeEditorWindow
{
   const uint SystemCommand = 0x0112;

   readonly WindowOfAnIde _ide;
   readonly nint _handle;

   NativeEditorWindow(WindowOfAnIde ide, nint handle)
   {
      _ide = ide;
      _handle = handle;
   }

   ///<summary>That in <paramref name="ide"/>. Null when there is none, or it isn't shown.</summary>
   internal static NativeEditorWindow? In(WindowOfAnIde ide)
   {
      const uint firstChild = 5;
      var child = GetWindow((nint)ide.PartForTheEditor, firstChild);
      return child != 0 && IsWindowVisible(child) ? new NativeEditorWindow(ide, child) : null;
   }

   ///<summary>The one that is in front of <paramref name="ide"/>, and belongs to it. Null when there is none.</summary>
   internal static NativeEditorWindow? InFrontOf(WindowOfAnIde ide)
   {
      const uint latestOwned = 6;
      var owned = GetWindow(ide.Handle, latestOwned);
      return owned != 0 && owned != ide.Handle && IsWindowVisible(owned) ? new NativeEditorWindow(ide, owned) : null;
   }

   ///<summary>The window in it whose class Windows knows as <paramref name="windowClass"/>, however deep it is, such as one that the engine shows a page in. Null when there is none.</summary>
   internal NativeEditorWindow? FindPart(string windowClass)
   {
      return FindIn(_handle) is var part and not 0 ? new NativeEditorWindow(_ide, part) : null;

      nint FindIn(nint window)
      {
         const uint firstChild = 5, next = 2;
         var found = FindWindowEx(window, 0, windowClass, null);
         for(var child = GetWindow(window, firstChild); found == 0 && child != 0; child = GetWindow(child, next)) found = FindIn(child);
         return found;
      }
   }

   internal bool Exists => IsWindow(_handle);

   internal int Process
   {
      get
      {
         _ = GetWindowThreadProcessId(_handle, out var process);
         return process;
      }
   }

   internal string GetTitle()
   {
      var title = new char[100];
      return new string(title, 0, GetWindowText(_handle, title, title.Length));
   }

   internal Size Size
   {
      get
      {
         GetClientRect(_handle, out var bounds);
         return new Size(bounds.Right, bounds.Bottom);
      }
   }

   ///<summary>How many pixels are as long as one of Avalonia's units.</summary>
   internal double Scale => GetDpiForWindow(_handle) / 96d;

   Size SizeWithBorders
   {
      get
      {
         GetWindowRect(_handle, out var bounds);
         return new Size(bounds.Right - bounds.Left, bounds.Bottom - bounds.Top);
      }
   }

   ///<summary>As by dragging its lower right corner, and waits until it's done. <paramref name="size"/> is that with its borders.</summary>
   internal void Resize(Size size)
   {
      const uint noMove = 0x0002, noZOrder = 0x0004, noActivate = 0x0010, byItsOwnThread = 0x4000;
      SetWindowPos(_handle, 0, 0, 0, size.Width, size.Height, noMove | noZOrder | noActivate | byItsOwnThread);
      if(!SpinWait.SpinUntil(() => SizeWithBorders == size, TimeSpan.FromMinutes(1))) throw new TimeoutException($"Its size is {SizeWithBorders}, not {size}.");
   }

   internal bool IsMaximized => IsZoomed(_handle);

   ///<summary>As by the button in its title bar.</summary>
   internal void Maximize()
   {
      const int maximize = 0xF030;
      Send(SystemCommand, maximize, 0);
   }

   ///<summary>As by the button in its title bar, while it's maximized.</summary>
   internal void Restore()
   {
      const int restore = 0xF120;
      Send(SystemCommand, restore, 0);
   }

   ///<summary>Whether it has the keyboard focus among the windows of the IDE.</summary>
   internal bool HasTheFocus => _ide.Do(GetFocus) == _handle;

   ///<summary>Types what Windows types it as: a character that takes two is sent as two.</summary>
   internal void Type(string text)
   {
      const uint character = 0x0102;
      foreach(var typed in text) Send(character, typed, 1);
   }

   ///<summary>Moves the pointer to <paramref name="point"/> and clicks there, where something is shown only while the pointer is.</summary>
   ///<remarks>All of it is posted at once: once the window sees the pointer move, Windows tells it that the pointer has left, as the computer's own pointer isn't there.</remarks>
   internal void MoveThePointerToAndClick(Point point)
   {
      const uint pointerMoved = 0x0200, leftButtonDown = 0x0201, leftButtonUp = 0x0202;
      var place = point.X | point.Y << 16;
      PostMessage(_handle, pointerMoved, 0, place);
      PostMessage(_handle, leftButtonDown, 1, place);
      PostMessage(_handle, leftButtonUp, 0, place);
   }

   ///<summary>Presses and releases <paramref name="key"/>, which the window comes to only after all that is posted to it before.</summary>
   internal void PostAPressOf(int key)
   {
      const uint keyDown = 0x0100, keyUp = 0x0101;
      PostMessage(_handle, keyDown, key, 1);
      PostMessage(_handle, keyUp, key, unchecked((int)0xC0000001));
   }

   internal void Click(Point point)
   {
      const uint leftButtonDown = 0x0201, leftButtonUp = 0x0202;
      var place = point.X | point.Y << 16;
      Send(leftButtonDown, 1, place);
      Send(leftButtonUp, 0, place);
   }

   internal void ClickWithCtrl(Point point)
   {
      const uint leftButtonDown = 0x0201, leftButtonUp = 0x0202;
      const int leftButtonIsDown = 1, ctrlIsDown = 8;
      var place = point.X | point.Y << 16;
      Send(leftButtonDown, leftButtonIsDown | ctrlIsDown, place, holding: [VirtualKey.Control]);
      Send(leftButtonUp, ctrlIsDown, place, holding: [VirtualKey.Control]);
   }

   ///<summary>Clicks with the button of the mouse that goes back in a browser.</summary>
   internal void ClickWithTheBackButton()
   {
      const uint extraButtonDown = 0x020B, extraButtonUp = 0x020C;
      const int theFirst = 1 << 16, theFirstIsDown = 0x20;
      Send(extraButtonDown, theFirst | theFirstIsDown, 100 | 100 << 16);
      Send(extraButtonUp, theFirst, 100 | 100 << 16);
   }

   ///<summary>Presses keys together, and releases them.</summary>
   ///<param name="keys">By the numbers that Windows gives them. The last is no modifier key, the others are.</param>
   internal void PressTogether(params int[] keys)
   {
      foreach(var key in keys) Send(MessageFor(isPressed: true, keys), key, 1, holding: keys[..Array.IndexOf(keys, key)].Append(key));
      foreach(var key in keys.Reverse()) Send(MessageFor(isPressed: false, keys), key, unchecked((int)0xC0000001), holding: keys[..Array.IndexOf(keys, key)]);
   }

   ///<summary>Windows has messages of their own for keys pressed together with Alt alone.</summary>
   static uint MessageFor(bool isPressed, int[] keys)
   {
      const uint keyDown = 0x0100, keyUp = 0x0101, systemKeyDown = 0x0104, systemKeyUp = 0x0105;
      var isWithAltAlone = keys.Contains(VirtualKey.Alt) && !keys.Contains(VirtualKey.Control);
      return (isPressed, isWithAltAlone) switch
      {
         (true, false) => keyDown,
         (false, false) => keyUp,
         (true, true) => systemKeyDown,
         (false, true) => systemKeyUp
      };
   }

   ///<summary>Sends the message, and waits until it's handled, while the keyboard is as if <paramref name="holding"/> were down.</summary>
   void Send(uint message, int what, int details, IEnumerable<int>? holding = null) => _ide.Do(() =>
   {
      var keyboard = new byte[256];
      foreach(var key in holding ?? []) keyboard[key] = keyboard[VirtualKey.WithoutItsSide(key)] = 0x80;
      SetKeyboardState(keyboard); // Of the threads of both windows: since one is embedded in the other, they share it.
      return SendMessage(_handle, message, what, details);
   });

   struct Bounds
   {
#pragma warning disable CS0649 // Windows sets them.
      internal int Left, Top, Right, Bottom;
#pragma warning restore CS0649
   }

   [LibraryImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   private static partial nint GetWindow(nint window, uint which);

   [LibraryImport("user32.dll", EntryPoint = "FindWindowExW", StringMarshalling = StringMarshalling.Utf16)]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   private static partial nint FindWindowEx(nint parent, nint after, string windowClass, string? title);

   [LibraryImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   private static partial bool IsWindowVisible(nint window);

   [LibraryImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   private static partial bool IsWindow(nint window);

   [LibraryImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   private static partial uint GetWindowThreadProcessId(nint window, out int process);

   [LibraryImport("user32.dll", EntryPoint = "GetWindowTextW", StringMarshalling = StringMarshalling.Utf16)]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   private static partial int GetWindowText(nint window, [Out] char[] text, int length);

   [LibraryImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   private static partial bool GetClientRect(nint window, out Bounds bounds);

   [LibraryImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   private static partial uint GetDpiForWindow(nint window);

   [LibraryImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   private static partial bool SetWindowPos(nint window, nint after, int left, int top, int width, int height, uint how);

   [LibraryImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   private static partial bool GetWindowRect(nint window, out Bounds bounds);

   [LibraryImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   private static partial bool IsZoomed(nint window);

   [LibraryImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   private static partial nint GetFocus();

   [LibraryImport("user32.dll")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   private static partial bool SetKeyboardState([In] byte[] keys);

   [LibraryImport("user32.dll", EntryPoint = "PostMessageW")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   [return: MarshalAs(UnmanagedType.Bool)]
   private static partial bool PostMessage(nint window, uint message, nint wParam, nint lParam);

   [LibraryImport("user32.dll", EntryPoint = "SendMessageW")]
   [DefaultDllImportSearchPaths(DllImportSearchPath.System32)]
   private static partial nint SendMessage(nint window, uint message, nint wParam, nint lParam);
}
