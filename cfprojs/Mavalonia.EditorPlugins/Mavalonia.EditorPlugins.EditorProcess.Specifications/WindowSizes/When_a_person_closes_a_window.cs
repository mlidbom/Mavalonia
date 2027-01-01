using Avalonia;
using Avalonia.Controls;
using Compze.Must;
using Mavalonia.EditorPlugins.EditorProcess.WindowSizes;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.WindowSizes;

public class When_a_person_closes_a_window : IDisposable
{
   readonly DirectoryInfo _parent = Directory.CreateTempSubdirectory("mavalonia-window-sizes-");

   public void Dispose()
   {
      _parent.Delete(recursive: true);
      GC.SuppressFinalize(this);
   }

   ///<summary>As an IDE that is started anew does, which finds what others have stored.</summary>
   Window Show(WindowKind kind)
   {
      var window = new Window { Width = 1000, Height = 620 };
      new WindowSizeStore(Path.Combine(_parent.FullName, "not", "there", "yet")).Follow(window, kind);
      window.Show();
      HeadlessWindow.DoWhatIsPending();
      return window;
   }

   static void Resize(Window window, double width, double height)
   {
      (window.Width, window.Height) = (width, height);
      HeadlessWindow.DoWhatIsPending();
   }

   static void SetState(Window window, WindowState state)
   {
      window.WindowState = state;
      HeadlessWindow.DoWhatIsPending();
   }

   static (Size Size, WindowState State) Describe(Window window) => (window.ClientSize, window.WindowState);

   ///<summary>The state that it has, and how large it is once it's restored from that.</summary>
   static (Size RestoredSize, WindowState State) DescribeAndRestore(Window window)
   {
      var state = window.WindowState;
      SetState(window, WindowState.Normal);
      return (window.ClientSize, state);
   }

   [XFOnUIThread] public void the_first_is_as_large_as_it_says() => Describe(Show(WindowKind.Code)).Must().Be((new Size(1000, 620), WindowState.Normal));

   public class that_they_have_made_smaller : When_a_person_closes_a_window
   {
      public that_they_have_made_smaller()
      {
         var window = Show(WindowKind.Code);
         Resize(window, 500, 400);
         window.Close();
      }

      [XFOnUIThread] public void the_next_of_its_kind_is_as_large() => Describe(Show(WindowKind.Code)).Must().Be((new Size(500, 400), WindowState.Normal));
      [XFOnUIThread] public void one_of_another_kind_is_as_large_as_it_says() => Describe(Show(WindowKind.Diagram)).Must().Be((new Size(1000, 620), WindowState.Normal));

      public class and_then_have_closed_a_larger_one : that_they_have_made_smaller
      {
         public and_then_have_closed_a_larger_one()
         {
            var window = Show(WindowKind.Code);
            Resize(window, 700, 600);
            window.Close();
         }

         [XFOnUIThread] public void the_next_is_as_large_as_that() => Describe(Show(WindowKind.Code)).Must().Be((new Size(700, 600), WindowState.Normal));
      }

      public class and_then_have_closed_a_maximized_one : that_they_have_made_smaller
      {
         public and_then_have_closed_a_maximized_one()
         {
            var window = Show(WindowKind.Code);
            SetState(window, WindowState.Maximized);
            window.Close();
         }

         [XFOnUIThread] public void the_next_is_maximized_too_and_as_large_as_before_once_it_is_restored() => DescribeAndRestore(Show(WindowKind.Code)).Must().Be((new Size(500, 400), WindowState.Maximized));

         public class and_the_next_as_soon_as_it_was_opened : and_then_have_closed_a_maximized_one
         {
            public and_the_next_as_soon_as_it_was_opened() => Show(WindowKind.Code).Close();

            [XFOnUIThread] public void the_one_after_that_is_maximized_too_and_as_large_as_before_once_it_is_restored() => DescribeAndRestore(Show(WindowKind.Code)).Must().Be((new Size(500, 400), WindowState.Maximized));
         }
      }

      public class and_then_have_closed_one_that_they_maximized_as_soon_as_it_was_resized : that_they_have_made_smaller
      {
         public and_then_have_closed_one_that_they_maximized_as_soon_as_it_was_resized()
         {
            var window = Show(WindowKind.Code);
            window.Resized += (_, _) => window.WindowState = WindowState.Maximized;
            Resize(window, 700, 600);
            window.Close();
         }

         [XFOnUIThread] public void the_next_is_maximized_too_and_as_large_as_that_once_it_is_restored() => DescribeAndRestore(Show(WindowKind.Code)).Must().Be((new Size(700, 600), WindowState.Maximized));
      }

      public class and_then_have_closed_one_as_soon_as_it_was_resized : that_they_have_made_smaller
      {
         public and_then_have_closed_one_as_soon_as_it_was_resized()
         {
            var window = Show(WindowKind.Code);
            window.Resized += (_, _) => window.Close();
            Resize(window, 700, 600);
         }

         [XFOnUIThread] public void the_next_is_as_large_as_that() => Describe(Show(WindowKind.Code)).Must().Be((new Size(700, 600), WindowState.Normal));
      }

      public class and_then_have_closed_one_as_soon_as_it_was_maximized : that_they_have_made_smaller
      {
         public and_then_have_closed_one_as_soon_as_it_was_maximized()
         {
            var window = Show(WindowKind.Code);
            window.WindowState = WindowState.Maximized;
            window.Close();
         }

         [XFOnUIThread] public void the_next_is_maximized_too() => Show(WindowKind.Code).WindowState.Must().Be(WindowState.Maximized);
      }

      public class and_then_have_closed_a_minimized_one : that_they_have_made_smaller
      {
         public and_then_have_closed_a_minimized_one()
         {
            var window = Show(WindowKind.Code);
            SetState(window, WindowState.Minimized);
            window.Close();
         }

         [XFOnUIThread] public void the_next_is_not() => Describe(Show(WindowKind.Code)).Must().Be((new Size(500, 400), WindowState.Normal));
      }
   }
}
