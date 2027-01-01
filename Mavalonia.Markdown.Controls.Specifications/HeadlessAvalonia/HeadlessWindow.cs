using System.Diagnostics;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Embedding;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Input.Platform;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Styling;
using Avalonia.Threading;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia.AvaloniaBX.ControlsBX;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia.AvaloniaBX.VisualTreeBX;
using Testalonia;

namespace Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

///<summary>A window, shown only in memory, in which a specification does what a person would do with mouse and keyboard, and sees what they would see.</summary>
class HeadlessWindow
{
   const double Width = 800;
   const double Height = 600;

   readonly TopLevel _window;

   public HeadlessWindow(Control content, ThemeVariant? theme = null) : this(new Window { Width = Width, Height = Height, Content = content, RequestedThemeVariant = theme ?? ThemeVariant.Light })
   {
      OwnWindow.Show();
      DoWhatIsPending();
   }

   HeadlessWindow(TopLevel window) => _window = window;

   ///<summary>A window of another program, such as an IDE, with <paramref name="content"/> in a part of it: that is in no <see cref="Avalonia.Controls.Window"/>.</summary>
   public static HeadlessWindow OfAnotherProgram(Control content)
   {
#pragma warning disable CA2000 //review: Nothing closes it, unlike the windows of the application: it ends with the process.
      var root = new EmbeddableControlRoot(new Window { Width = Width, Height = Height }.PlatformImpl!) { Content = content, RequestedThemeVariant = ThemeVariant.Light }; // The headless platform has nothing else to embed it in.
#pragma warning restore CA2000
      root.Prepare();
      root.StartRendering();
      DoWhatIsPending();
      return new HeadlessWindow(root);
   }

   ///<summary>The window that <paramref name="control"/> is in. That of what is in a popup, such as a menu, is the popup itself.</summary>
   public static HeadlessWindow Around(Control control) => new(TopLevel.GetTopLevel(control)!);

   ///<summary>Not of another program.</summary>
   Window OwnWindow => (Window)_window;

   ///<summary>The windows that belong to this one, such as a dialog.</summary>
   public IReadOnlyList<HeadlessWindow> OwnedWindows => [..OwnWindow.OwnedWindows.Select(it => new HeadlessWindow(it))];

   ///<summary>Shows <paramref name="window"/> as one that belongs to this. Ends once that is closed.</summary>
   public Task ShowOwned(Window window)
   {
      var isClosed = new TaskCompletionSource();
      window.Closed += (_, _) => isClosed.SetResult();
      window.Show(OwnWindow);
      return isClosed.Task;
   }

   public string? Title => OwnWindow.Title;
   public ThemeVariant ActualTheme => _window.ActualThemeVariant;
   public bool IsOpen => _window.IsVisible;

   ///<summary>What is in it or in a popup over it, such as a tooltip, and seen.</summary>
   public IEnumerable<T> Seen<T>() where T : Control => _window.GetSelfAndOpenedPopups().SelectMany(it => it.GetVisibleDescendants<T>());

   ///<summary>The button that says <paramref name="label"/>. Null when none is seen.</summary>
   public Button? FindButton(string label) => Seen<Button>().SingleOrDefault(it => it.Content as string == label);

   ///<summary>As by the button in its corner.</summary>
   public void Close() => IDesktop.Current.GetFrame(OwnWindow).ClickCloseButton();

   ///<summary>As by its title bar, until its corner is at <paramref name="position"/> on the screen.</summary>
   public void MoveTo(PixelPoint position) => IDesktop.Current.GetFrame(OwnWindow).MoveTo(position);

   ///<summary>As by its button on the taskbar.</summary>
   public void SwitchTo() => IDesktop.Current.SwitchTo(OwnWindow);

   public IClipboard Clipboard => _window.Clipboard!;

   public Task PutOnTheClipboard(string text)
   {
      var item = new DataTransferItem();
      item.SetText(text);
      return PutOnTheClipboard(item);
   }

   public async Task PutOnTheClipboard(DataTransferItem item)
   {
#pragma warning disable CA2000 //review: The clipboard owns what is put on it, and disposes it once it is no longer used: IClipboard.SetDataAsync says that its caller must not dispose it.
      var content = new DataTransfer();
#pragma warning restore CA2000
      content.Add(item);
      await Clipboard.SetDataAsync(content);
   }

   public Control Content
   {
      set
      {
         _window.Content = value;
         DoWhatIsPending();
      }
   }

   public ThemeVariant Theme
   {
      set
      {
         _window.RequestedThemeVariant = value;
         DoWhatIsPending();
      }
   }

   public Size Size
   {
      get => _window.ClientSize;
      set
      {
         (_window.Width, _window.Height) = (value.Width, value.Height);
         DoWhatIsPending();
      }
   }

   ///<summary>How many pixels of the screen, which has 1920 x 1280, one unit of the window's size takes.</summary>
   public double Scale
   {
      set
      {
         _window.SetRenderScaling(value);
         DoWhatIsPending();
      }
   }

   ///<summary>Clicks the button that says <paramref name="label"/>, or that programs that help people call that: see <see cref="IDesktop.Find{T}"/>.</summary>
   public void ClickButton(string label) => IDesktop.Current.Mouse.Click(IDesktop.Current.Find<Button>(label, OwnWindow));

   public void Click(Point point, RawInputModifiers modifiers = RawInputModifiers.None)
   {
      _window.MouseDown(point, MouseButton.Left, modifiers);
      _window.MouseUp(point, MouseButton.Left, modifiers);
      DoWhatIsPending();
   }

   ///<summary>Clicks with <paramref name="key"/>, a modifier key such as Ctrl, held down as a person holds it: pressed before the click and let go after it.</summary>
   public void ClickHolding(PhysicalKey key, RawInputModifiers modifier, Point point)
   {
      _window.KeyPressQwerty(key, modifier);
      Click(point, modifier);
      _window.KeyReleaseQwerty(key, RawInputModifiers.None);
      DoWhatIsPending();
   }

   ///<summary>Presses the button, and doesn't release it.</summary>
   public void PressTheButton(Point point)
   {
      _window.MouseDown(point, MouseButton.Left);
      DoWhatIsPending();
   }

   public void ReleaseTheButton(Point point)
   {
      _window.MouseUp(point, MouseButton.Left);
      DoWhatIsPending();
   }

   public void Drag(Point from, Point to, RawInputModifiers modifiers = RawInputModifiers.None)
   {
      DragAndHold(from, to, modifiers);
      _window.MouseUp(to, MouseButton.Left, modifiers);
      DoWhatIsPending();
   }

   ///<summary>Drags, and doesn't release the button.</summary>
   public void DragAndHold(Point from, Point to, RawInputModifiers modifiers = RawInputModifiers.None)
   {
      _window.MouseDown(from, MouseButton.Left, modifiers);
      _window.MouseMove(to, RawInputModifiers.LeftMouseButton | modifiers);
      DoWhatIsPending();
   }

   public void RightClick(Point point, RawInputModifiers modifiers = RawInputModifiers.None)
   {
      _window.MouseDown(point, MouseButton.Right, modifiers);
      _window.MouseUp(point, MouseButton.Right, modifiers);
      DoWhatIsPending();
   }

   ///<summary>Opens the menu of what is at <paramref name="point"/>, with the right button.</summary>
   public IMenu OpenMenuAt(Point point)
   {
      RightClick(point);
      return IDesktop.Current.GetOpenMenu();
   }

   ///<summary>Opens the menu of what has the keyboard, with the menu key: what is selected stays so.</summary>
   public IMenu OpenMenuWithKeyboard()
   {
      Press(PhysicalKey.ContextMenu);
      return IDesktop.Current.GetOpenMenu();
   }

   public void DragWithTheRightButton(Point from, Point to)
   {
      _window.MouseDown(from, MouseButton.Right);
      _window.MouseMove(to, RawInputModifiers.RightMouseButton);
      _window.MouseUp(to, MouseButton.Right);
      DoWhatIsPending();
   }

   public void MoveThePointerTo(Point point, RawInputModifiers modifiers = RawInputModifiers.None)
   {
      _window.MouseMove(point, modifiers);
      DoWhatIsPending();
   }

   ///<summary>Turns the wheel of the mouse, which scrolls down where <paramref name="delta"/> is negative.</summary>
   public void TurnTheWheel(Point point, Vector delta)
   {
      _window.MouseWheel(point, delta);
      DoWhatIsPending();
   }

   ///<summary>Types <paramref name="text"/> as a person does: one character at a time.</summary>
   public void Type(string text)
   {
      foreach(var character in text) _window.KeyTextInput(character.ToString());
      DoWhatIsPending();
   }

   public void Press(PhysicalKey key, RawInputModifiers modifiers = RawInputModifiers.None, int times = 1)
   {
      for(var time = 0; time < times; time++)
      {
         _window.KeyPressQwerty(key, modifiers);
         if(IsOpen) _window.KeyReleaseQwerty(key, modifiers); // The key may have closed it.
         DoWhatIsPending();
      }
   }

   ///<summary>Presses the key, and doesn't release it. A modifier key is one too.</summary>
   ///<param name="key">The key.</param>
   ///<param name="modifiers">The modifier keys that are down afterwards.</param>
   public void PressDown(PhysicalKey key, RawInputModifiers modifiers)
   {
      _window.KeyPressQwerty(key, modifiers);
      DoWhatIsPending();
   }

   ///<summary>Releases the key.</summary>
   ///<param name="key">The key.</param>
   ///<param name="modifiers">The modifier keys that are down afterwards.</param>
   public void LetGo(PhysicalKey key, RawInputModifiers modifiers)
   {
      _window.KeyReleaseQwerty(key, modifiers);
      DoWhatIsPending();
   }

   ///<summary>Where <paramref name="point"/> of <paramref name="visual"/>, which is in the window or in a popup over it, is from the corner of the window.</summary>
   public Point PointOf(Visual visual, Point point) => visual.TranslatePoint(point, _window) ?? _window.PointToClient(visual.PointToScreen(point));

   ///<summary>Where <paramref name="point"/> of the window is in <paramref name="visual"/>.</summary>
   public Point PointIn(Visual visual, Point point) => _window.TranslatePoint(point, visual)!.Value;

   ///<summary>A picture of <paramref name="control"/> in <paramref name="theme"/>, on a page that is gray in every theme. So two of them differ only in what the control itself draws.</summary>
   public static RenderedFrame RenderOnGray(Control control, ThemeVariant theme) => new HeadlessWindow(new Border { Background = Brushes.Gray, Child = control }, theme).RenderFrame();

   ///<summary>A picture of the window with the popups over it. It's larger than the window where one of them goes beyond that.</summary>
   public RenderedFrame RenderFrame()
   {
      DoWhatIsPending();
      using var screenshot = CaptureScreenshot();
      return new RenderedFrame(screenshot);
   }

   ///<remarks>An <see cref="IDesktop"/> captures only a <see cref="Window"/>, which a popup and the window of another program are not. Those are captured without the popups over them.</remarks>
   Bitmap CaptureScreenshot() => _window is Window window ? IDesktop.Current.CaptureScreenshot(window) : _window.CaptureRenderedFrame()!;

   ///<summary>Renders frames until <paramref name="isSeen"/>: what is worked out off the UI thread, such as a diagram, is shown some frames later.</summary>
   public RenderedFrame RenderFramesUntil(Func<bool> isSeen)
   {
      var watch = Stopwatch.StartNew();
      while(true)
      {
         var frame = RenderFrame();
         if(isSeen()) return frame;

         if(watch.Elapsed > TimeSpan.FromSeconds(20)) throw new TimeoutException("What was to be seen wasn't, in 20 seconds.");
         Thread.Sleep(5);
      }
   }

   ///<summary>Whether <paramref name="released"/> is still alive once the garbage collector has had its chances to collect it.</summary>
   public bool IsKeptAlive(WeakReference released)
   {
      for(var attempt = 0; attempt < 5 && released.IsAlive; attempt++)
      {
         RenderFrame();
         GC.Collect();
         GC.WaitForPendingFinalizers();
      }

      return released.IsAlive;
   }

   internal static void DoWhatIsPending()
   {
      Dispatcher.UIThread.RunJobs();
      AvaloniaHeadlessPlatform.ForceRenderTimerTick();
      Dispatcher.UIThread.RunJobs();
   }
}
