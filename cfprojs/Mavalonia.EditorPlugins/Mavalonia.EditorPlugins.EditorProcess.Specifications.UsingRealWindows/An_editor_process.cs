using System.Drawing.Imaging;
using Compze.Must;
using Compze.xUnitBDD;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Mavalonia.EditorPlugins.HiddenDesktops;
using Xunit;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.UsingRealWindows;

public class An_editor_process : IDisposable
{
   const int Editor = 3;

   readonly HiddenDesktop _desktop = new();
   readonly DiagramEditorEngine _engine = new();
   readonly WindowOfAnIde _ide;
   readonly RunningEditorProcess _process;

   public An_editor_process()
   {
      _ide = new WindowOfAnIde(_desktop);
      _process = new RunningEditorProcess(_desktop, _engine);
      _process.Tell(new MessageFromIde.Open(Editor, "[a link that is long enough to be clicked](other.md)", "\n"));
   }

   public void Dispose()
   {
      _process.Dispose();
      _ide.Dispose();
      _desktop.Dispose();
      _engine.Dispose(); // After the desktop, which ends all that runs on it.
      GC.SuppressFinalize(this);
   }

   static T WaitFor<T>(Func<T?> find) where T : class
   {
      T? found = null;
      SpinWait.SpinUntil(() => (found = find()) is not null, TimeSpan.FromMinutes(1)).Must().BeTrue();
      return found!;
   }

   static bool IsSoon(Func<bool> condition) => SpinWait.SpinUntil(condition, TimeSpan.FromSeconds(5));

   NativeEditorWindow Show(int editor = Editor)
   {
      _process.Tell(new MessageFromIde.Show(editor, _ide.PartForTheEditor));
      return WaitFor(() => NativeEditorWindow.In(_ide));
   }

   void GiveItTheKeyboardFocus()
   {
      _process.Tell(new MessageFromIde.Focus(Editor));
      _process.Next<MessageToIde.Focused>();
   }

   NativeEditorWindow ShowWithTheKeyboardFocus()
   {
      var editor = Show();
      GiveItTheKeyboardFocus();
      return editor;
   }

   string InsertedByTheNextEdit() => _process.Next<MessageToIde.Edit>().Replacements.Single().Inserted;

   [XF] public void ends_when_the_IDE_does()
   {
      Show();
      _process.CloseTheConnection();
      _process.EndsSoon().Must().BeTrue();
      _process.ExitCode.Must().Be(0);
   }

   ///<summary>Its markup isn't a link, so the IDE is asked for its file only once the image is shown.</summary>
   ///<remarks>Until the image is loaded, its markup is there as text. A click in that would leave the caret in it, and an image whose markup the caret is in is being written, and isn't loaded. So the markup is too short to reach to where the clicks are.</remarks>
   [XF] public void shows_an_image_that_is_in_the_folder_of_the_document()
   {
      const int editorOfTheImage = 4;
      var folder = Directory.CreateTempSubdirectory("mavalonia-image-");
      try
      {
         using(var image = new Bitmap(300, 200)) image.Save(Path.Combine(folder.FullName, "shot.png"), ImageFormat.Png);
         _process.Tell(new MessageFromIde.Open(editorOfTheImage, "![a][i]\n\n[i]: shot.png", "\n", folder.FullName));
         var editor = Show(editorOfTheImage);

         _process.NextAfterRepeating<MessageToIde.OpenFile>(() =>
         {
            editor.ClickWithCtrl(new Point(100, 100));
            editor.ClickWithTheBackButton(); // So that the next click isn't a double click.
         }).Path.Must().Be("shot.png");
      }
      finally
      {
         folder.Delete(recursive: true);
      }
   }

   public class that_shows_the_window_in_which_a_diagram_is_edited : An_editor_process
   {
      const int EditorOfTheDiagram = 4;

      readonly NativeEditorWindow _editor;
      NativeEditorWindow _window;

      public that_shows_the_window_in_which_a_diagram_is_edited() : this("graph TD\nab") {}

      ///<param name="source">That of the diagram.</param>
      protected that_shows_the_window_in_which_a_diagram_is_edited(string source)
      {
         _process.Tell(new MessageFromIde.Open(EditorOfTheDiagram, $"```mermaid\n{source}\n```\n\nafter", "\n"));
         _editor = Show(EditorOfTheDiagram);
         _window = Open();
      }

      ///<summary>The window, opened by a click on the link Edit at the diagram, or the one that is open already.</summary>
      NativeEditorWindow Open() => WaitFor(() =>
      {
         ClickAlongTheTopOfTheDiagram();
         var window = NativeEditorWindow.InFrontOf(_ide);
         if(window is null || window.GetTitle() == "Edit diagram") return window;

         window.PressTogether(VirtualKey.Escape); // The link Open beside Edit has opened it, to read the code in.
         return null;
      });

      ///<summary>Where the links are, once the diagram is drawn, while the pointer is at that. A click misses a link when Windows has told before it that the pointer has left.</summary>
      void ClickAlongTheTopOfTheDiagram()
      {
         for(var x = 100; x < 400 && NativeEditorWindow.InFrontOf(_ide) is null; x += 12) ClickAndWait(new Point(x, 32));
      }

      ///<summary>Waits until the editor process has dealt with the click: another one, after that which opens the window, would take the keyboard focus back to the editor.</summary>
      ///<remarks>It comes to the key only after the click. The key is one for the IDE, unless the window has opened, and has the keyboard focus.</remarks>
      void ClickAndWait(Point point)
      {
         _editor.MoveThePointerToAndClick(point);
         _editor.PostAPressOf(VirtualKey.F4);
         SpinWait.SpinUntil(() => _process.HasTold<MessageToIde.Key>(it => !it.IsPressed) || NativeEditorWindow.InFrontOf(_ide) is not null, TimeSpan.FromMinutes(1)).Must().BeTrue();
      }

      [XF] public void has_it_in_front_of_the_IDE() => _window.Process.Must().Be(_process.Id);
      [XF] public void gives_it_the_keyboard_focus() => IsSoon(() => _window.HasTheFocus).Must().BeTrue();

      ///<summary>The keys do nothing before the source in it has the keyboard focus. Accepting it then closes it with nothing changed.</summary>
      [XF] public void tells_the_IDE_what_is_accepted_in_it() => _process.NextAfterRepeating<MessageToIde.Edit>(() =>
      {
         _window = Open();
         _window.PressTogether(VirtualKey.Control, VirtualKey.End);
         _window.Type("c");
         _window.PressTogether(VirtualKey.Control, VirtualKey.Enter);
      }).Replacements.Single().Inserted.Must().Be("c");

      [XF] public void has_the_keyboard_focus_in_the_editor_once_it_is_closed()
      {
         IsSoon(() => _window.HasTheFocus).Must().BeTrue();
         CloseWithEscape();
         IsSoon(() => _editor.HasTheFocus).Must().BeTrue();
      }

      [XF] public void opens_the_next_as_large_as_the_person_leaves_it_also_when_that_is_maximized()
      {
         _window.Resize(new Size(640, 480));
         var size = _window.Size;
         CloseWithEscape();
         _window = Open();
         _window.Size.Must().Be(size);

         _window.Maximize();
         CloseWithEscape();
         _window = Open();
         _window.IsMaximized.Must().BeTrue();

         _window.Restore();
         _window.Size.Must().Be(size);
      }

      void CloseWithEscape() => IsSoon(() =>
      {
         _window.PressTogether(VirtualKey.Escape);
         return !_window.Exists;
      }).Must().BeTrue();

      ///<summary>That the page and Mavalonia fit together. What a person can do in the diagram is specified in our fork of Visimer.</summary>
      public class with_the_diagram_editor_in_it : that_shows_the_window_in_which_a_diagram_is_edited, IAsyncLifetime
      {
         readonly string _label = "ab";

         public with_the_diagram_editor_in_it() {}

         ///<param name="source">That of the diagram.</param>
         ///<param name="label">One in the diagram, which is seen once that is drawn.</param>
         protected with_the_diagram_editor_in_it(string source, string label) : base(source) => _label = label;

         DiagramEditorPage Page => _engine.Page;

         public virtual async ValueTask InitializeAsync()
         {
            await _engine.WaitForPage();
            await Page.WaitForLabel(_label);
         }

         public ValueTask DisposeAsync()
         {
            Dispose();
            return ValueTask.CompletedTask;
         }

         [XF] public async Task tells_the_IDE_what_is_changed_in_the_diagram_once_that_is_accepted()
         {
            await Page.ReplaceLabel("ab", "cd");
            await Page.PressCtrlAndEnter();
            _process.Next<MessageToIde.Edit>().Replacements.Single().Inserted.Must().Be("[cd]");
         }

         [XF] public async Task has_it_say_an_error_in_the_source_as_the_text_does()
         {
            _window.PressTogether(VirtualKey.Control, VirtualKey.End);
            _window.Type("[");
            (await Page.WaitForError()).Must().Be("Line 2, column 3: Unclosed node label: the [ has no closing ]. Add ] to close it.");
         }

         [XF] public async Task lets_it_load_nothing_from_the_network() => (await Page.FindBlockingPolicy(new Uri("http://127.0.0.1:9/image.png"))).Must().Be("img-src");

         [XF] public async Task ends_the_engine_once_it_is_closed()
         {
            await Page.PressEscape();
            IsSoon(() => !_window.Exists).Must().BeTrue();
            _engine.EndsSoon().Must().BeTrue();
         }

         [XF] public void ends_the_engine_when_the_IDE_ends()
         {
            _process.CloseTheConnection();
            _process.EndsSoon().Must().BeTrue();
            _engine.EndsSoon().Must().BeTrue();
         }

         [XF] public async Task has_the_keyboard_focus_in_the_editor_once_it_is_closed_from_the_diagram()
         {
            ClickInTheDiagram();
            await Page.PressEscape();
            IsSoon(() => !_window.Exists).Must().BeTrue();
            IsSoon(() => _editor.HasTheFocus).Must().BeTrue();
         }

         [XF] public async Task takes_the_keyboard_focus_from_the_diagram_to_ask_whether_to_discard_the_changes()
         {
            _window.PressTogether(VirtualKey.Control, VirtualKey.End);
            _window.Type("c");
            await Page.WaitForLabel("abc");
            ClickInTheDiagram();
            await Page.PressEscape();
            IsSoon(() => _window.HasTheFocus).Must().BeTrue();
            _window.PressTogether(VirtualKey.Enter);
            IsSoon(() => !_window.Exists).Must().BeTrue();
         }

         [XF] public async Task tells_the_IDE_nothing_of_a_label_that_is_undone_in_the_source_when_the_diagram_is_accepted_with_OK()
         {
            ClickInTheDiagram();
            await Page.ReplaceLabel("ab", "cd");
            ClickInTheSource(); // The label is written, and stays open.
            await Page.WaitUntilUndoIsEnabled();
            _window.PressTogether(VirtualKey.Control, 'Z');
            ClickOk();
            IsSoon(() => _editor.HasTheFocus).Must().BeTrue();
            _editor.PressTogether(VirtualKey.Control, VirtualKey.End);
            _editor.Type("x");
            InsertedByTheNextEdit().Must().Be("x");
         }

         void ClickInTheDiagram()
         {
            IsSoon(() => _window.HasTheFocus).Must().BeTrue();
            WaitFor(() => _window.FindPart("Chrome_RenderWidgetHostHWND")).Click(new Point(5, 200));
            IsSoon(() => !_window.HasTheFocus).Must().BeTrue(); // The engine's own window in it has it then.
         }

         void ClickInTheSource()
         {
            const int fromTheLeftAndTheTop = 100; // In Avalonia's units.
            var distance = (int)(fromTheLeftAndTheTop * _window.Scale);
            _window.Click(new Point(distance, distance));
         }

         void ClickOk()
         {
            const int fromTheRight = 155, fromTheBottom = 28; // Its middle, left of Cancel, in Avalonia's units.
            _window.Click(new Point((int)(_window.Size.Width - fromTheRight * _window.Scale), (int)(_window.Size.Height - fromTheBottom * _window.Scale)));
         }

         public class and_JSON_as_the_diagram : with_the_diagram_editor_in_it
         {
            public and_JSON_as_the_diagram() : base("json\n{ \"name\": \"Lamp\" }", "Lamp") {}

            async Task ReplaceLampAndAccept()
            {
               await Page.ReplaceLabel("Lamp", "Chair");
               await Page.PressCtrlAndEnter();
            }

            [XF] public async Task tells_the_IDE_what_is_changed_in_it_once_that_is_accepted()
            {
               await ReplaceLampAndAccept();
               InsertedByTheNextEdit().Must().Be("Chair");
            }

            public class whose_dialog_for_a_new_property_is_open : and_JSON_as_the_diagram
            {
               const string NewProperty = ", \"price\": \"New value\"";

               public override async ValueTask InitializeAsync()
               {
                  await base.InitializeAsync();
                  await Page.OpenDialogForNewProperty();
               }

               [XF] public async Task tells_the_IDE_of_the_property_when_the_diagram_is_accepted_with_the_keyboard()
               {
                  await Page.Type("price");
                  await Page.PressCtrlAndEnter();
                  InsertedByTheNextEdit().Must().Be(NewProperty);
               }

               [XF] public async Task tells_the_IDE_of_the_property_when_the_diagram_is_accepted_with_OK()
               {
                  await Page.Type("price");
                  ClickOk();
                  InsertedByTheNextEdit().Must().Be(NewProperty);
               }

               [XF] public async Task has_the_keyboard_focus_in_the_dialog_when_the_diagram_is_accepted_with_OK_and_the_name_is_taken()
               {
                  await Page.Type("name");
                  IsSoon(() => _window.HasTheFocus).Must().BeTrue();
                  ClickOk();
                  (await Page.WaitForRefusalInDialog()).Must().Be("A property with this name already exists.");
                  IsSoon(() => !_window.HasTheFocus).Must().BeTrue(); // The engine's own window in it has it then.
               }

               [XF] public async Task goes_back_to_the_diagram_with_the_Escape_key()
               {
                  await Page.Type("price");
                  await Page.PressEscape();
                  await Page.WaitUntilDialogIsClosed();
                  await ReplaceLampAndAccept();
                  InsertedByTheNextEdit().Must().Be("Chair");
               }

               [XF] public async Task closes_only_the_dialog_with_the_Escape_key_in_the_source_and_goes_on_there()
               {
                  await Page.Type("price");
                  IsSoon(() => _window.HasTheFocus).Must().BeTrue();
                  _window.PressTogether(VirtualKey.Escape);
                  await Page.WaitUntilDialogIsClosed();
                  _window.HasTheFocus.Must().BeTrue();
                  _window.PressTogether(VirtualKey.Control, VirtualKey.End);
                  _window.Type(" ");
                  _window.PressTogether(VirtualKey.Control, VirtualKey.Enter);
                  InsertedByTheNextEdit().Must().Be(" ");
               }

               [XF] public async Task closes_the_window_with_another_press_of_the_Escape_key_in_the_source()
               {
                  await Page.Type("price");
                  _window.PressTogether(VirtualKey.Escape);
                  await Page.WaitUntilDialogIsClosed();
                  _window.PressTogether(VirtualKey.Escape);
                  IsSoon(() => !_window.Exists).Must().BeTrue();
               }

               [XF] public async Task closes_the_dialog_and_adds_no_property_when_something_is_typed_in_the_source()
               {
                  await Page.Type("price");
                  _window.PressTogether(VirtualKey.Control, VirtualKey.End);
                  _window.Type(" ");
                  await Page.WaitUntilDialogIsClosed();
                  _window.PressTogether(VirtualKey.Control, VirtualKey.Enter);
                  InsertedByTheNextEdit().Must().Be(" ");
               }
            }
         }
      }

      //bug: This fails by chance on a developer's computer: the editor doesn't get the keyboard focus within 5 seconds. Of 12 runs on 2027-01-01, four at a time, one round of four failed. Nobody has found out yet whether the plugin is at fault or the specification.
      [XF] public void has_the_keyboard_focus_in_the_editor_too_when_the_IDE_is_busy_as_it_is_closed()
      {
         IsSoon(() => _window.HasTheFocus).Must().BeTrue();
         _ide.Do(() =>
         {
            _window.PostAPressOf(VirtualKey.Escape);
            Thread.Sleep(500);
            return true;
         });
         IsSoon(() => _editor.HasTheFocus).Must().BeTrue();
      }
   }

   public class that_shows_an_editor_in_a_window_of_the_IDE : An_editor_process
   {
      readonly NativeEditorWindow _editor;
      public that_shows_an_editor_in_a_window_of_the_IDE() => _editor = Show();

      [XF] public void has_its_window_in_that_of_the_IDE() => _editor.Process.Must().Be(_process.Id);
      [XF] public void fills_the_window_of_the_IDE() => IsSoon(() => _editor.Size == _ide.PartSize).Must().BeTrue();

      [XF] public void fills_it_again_once_told_that_its_size_has_changed()
      {
         _ide.PartSize = new Size(700, 300);
         _process.Tell(new MessageFromIde.Fit(Editor));
         IsSoon(() => _editor.Size == new Size(700, 300)).Must().BeTrue();
      }

      [XF] public void has_the_keyboard_focus_once_told_to_take_it()
      {
         GiveItTheKeyboardFocus();
         _editor.HasTheFocus.Must().BeTrue();
      }

      [XF] public void tells_that_a_click_gave_it_the_keyboard_focus()
      {
         _editor.Click(new Point(100, 100));
         _process.Next<MessageToIde.Focused>().Editor.Must().Be(Editor);
         _editor.HasTheFocus.Must().BeTrue();
      }

      [XF] public void asks_the_IDE_for_the_file_that_a_link_leads_to_when_it_is_clicked_with_Ctrl()
      {
         _process.NextAfterRepeating<MessageToIde.MouseButton>(_editor.ClickWithTheBackButton); // Once this is seen, the link is drawn. A second click on that would be a double click.
         _editor.ClickWithCtrl(new Point(100, 26));
         _process.Next<MessageToIde.OpenFile>().Path.Must().Be("other.md");
      }

      [XF] public void gives_the_IDE_a_click_with_the_back_button_of_the_mouse() => _process.NextAfterRepeating<MessageToIde.MouseButton>(_editor.ClickWithTheBackButton).Button.Must().Be(4);

      public class and_has_the_keyboard_focus : that_shows_an_editor_in_a_window_of_the_IDE
      {
         public and_has_the_keyboard_focus() => GiveItTheKeyboardFocus();

         string KeysGiven(int count) => string.Join(' ', Enumerable.Range(0, count).Select(_ => _process.Next<MessageToIde.Key>()).Select(it => $"{(it.IsPressed ? '+' : '-')}{it.VirtualKey:X}{(it.Control ? "c" : "")}{(it.Alt ? "a" : "")}{(it.Shift ? "s" : "")}"));

         [XF] public void tells_of_the_text_that_is_typed()
         {
            _editor.Type("x");
            InsertedByTheNextEdit().Must().Be("x");
         }

         [XF] public void tells_of_an_emoji_that_is_typed_in_two_halves_with_nothing_lost()
         {
            _editor.Type("\U0001F600");
            (InsertedByTheNextEdit() + InsertedByTheNextEdit()).Must().Be("\U0001F600");
         }

         ///<summary>The box that asks for the language of code is a window of its own, but the keys go on to the editor's.</summary>
         [XF] public void puts_the_language_that_is_typed_after_a_fence_in_the_fence_and_gives_the_IDE_none_of_the_keys()
         {
            _editor.Type("```");
            _editor.PressTogether(VirtualKey.Shift); // Windows types no character without a key, and Avalonia ignores those that come without one after the focus has moved.
            _editor.Type("cs");
            _editor.PressTogether(VirtualKey.Enter);
            _process.Next<MessageToIde.Edit>(it => it.Replacements.Any(replacement => replacement.Inserted == "csharp"));

            _editor.PressTogether(VirtualKey.Escape); // This is for the IDE again.
            KeysGiven(2).Must().Be("+1B -1B");
         }

         [XF] public void gives_the_IDE_Ctrl_and_S()
         {
            _editor.PressTogether(VirtualKey.Control, 'S');
            KeysGiven(4).Must().Be("+A2c +53c -53c -A2");
         }

         [XF] public void gives_the_IDE_Ctrl_Shift_and_Tab()
         {
            _editor.PressTogether(VirtualKey.Control, VirtualKey.Shift, VirtualKey.Tab);
            KeysGiven(6).Must().Be("+A2c +A0cs +9cs -9cs -A0c -A2");
         }

         [XF] public void gives_the_IDE_Alt_and_a_letter()
         {
            _editor.PressTogether(VirtualKey.Alt, 'F');
            KeysGiven(4).Must().Be("+A4a +46a -46a -A4");
         }

         [XF] public void gives_the_IDE_Alt_and_F4()
         {
            _editor.PressTogether(VirtualKey.Alt, VirtualKey.F4);
            KeysGiven(4).Must().Be("+A4a +73a -73a -A4");
         }

         [XF] public void gives_the_IDE_Escape()
         {
            _editor.PressTogether(VirtualKey.Escape);
            KeysGiven(2).Must().Be("+1B -1B");
         }
      }

      public class that_the_IDE_then_destroys : that_shows_an_editor_in_a_window_of_the_IDE
      {
         public that_the_IDE_then_destroys() => _ide.ReplaceThePartForTheEditor();

         [XF] public void shows_the_editor_in_another_when_told_to()
         {
            ShowWithTheKeyboardFocus().Type("x");
            InsertedByTheNextEdit().Must().Be("x");
         }

         [XF] public void does_so_also_when_first_told_to_hide_it()
         {
            _process.Tell(new MessageFromIde.Hide(Editor));
            ShowWithTheKeyboardFocus().Type("x");
            InsertedByTheNextEdit().Must().Be("x");
         }
      }
   }

   [XF] public void goes_on_when_the_IDE_has_destroyed_the_window_before_the_editor_is_in_it()
   {
      _process.Tell(new MessageFromIde.Show(Editor, 0x7FFFFFF0));
      Show().Process.Must().Be(_process.Id);
   }
}
