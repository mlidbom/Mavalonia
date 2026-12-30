using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Primitives;
using Avalonia.Input;
using Avalonia.Media;
using Compze.Must;
using Mavalonia.EditorPlugins.EditorProcess.Protocol;
using Mavalonia.Markdown.Controls;
using Mavalonia.Markdown.Controls.Specifications.HeadlessAvalonia;
using Mavalonia.Markdown.Rendering;

namespace Mavalonia.EditorPlugins.EditorProcess.Specifications.Editors;

public class When_a_person_opens_code_in_a_window : EditorsOfASimulatedIde
{
   const string Text = "```cs\nShop\n```";
   static readonly Point InTheCode = new(50, 33);

   readonly HeadlessWindow _window;

   public When_a_person_opens_code_in_a_window() : base(Text)
   {
      Tell(new MessageFromIde.Appearance(IsDark: true, "#1E1F22", "#BCBEC4", 17));
      Editor.Links = [new SourceLink(new SourceRange(Text.IndexOf("Shop", StringComparison.Ordinal), Text.IndexOf("Shop", StringComparison.Ordinal) + 4), "Shop.cs:3")];
      _window = Open();
   }

   HeadlessWindow Open()
   {
      Window.MoveThePointerTo(InTheCode);
      Window.RenderFrame();
      Window.ClickButton("Open");
      return Window.OwnedWindows.Single();
   }

   MarkdownView Code => _window.Seen<MarkdownView>().Single();

   Point InTheWindow(string text) => _window.PointOf(Code, Code.BoundsOf(new(Code.PlainText.Value.IndexOf(text, StringComparison.Ordinal), text.Length))[0].Center);

   [XFOnUIThread] public void the_window_has_the_code() => Code.PlainText.Value.Must().Be("Shop");

   [XFOnUIThread] public void it_looks_like_the_IDE_also_as_that_changes()
   {
      Looks().Must().Be((Color.Parse("#1E1F22"), 17d));
      Tell(new MessageFromIde.Appearance(IsDark: false, "#FFFFFF", "#000000", 13));
      HeadlessWindow.Around(Code).RenderFrame();
      Looks().Must().Be((Colors.White, 13d));

      (Color, double) Looks() => (((ISolidColorBrush)((TemplatedControl)TopLevel.GetTopLevel(Code)!).Background!).Color, Code.FontSize);
   }

   [XFOnUIThread] public void a_click_with_Ctrl_on_a_link_in_it_asks_the_IDE_for_where_that_leads()
   {
      _window.Click(InTheWindow("Shop"), RawInputModifiers.Control);
      ExchangeMessages();
      Ide.Heard.OfType<MessageToIde.OpenFile>().Must().SequenceEqual([new MessageToIde.OpenFile(SimulatedIde.Editor, "Shop.cs", 3, null)]);
   }

   [XFOnUIThread] public void it_stays_open_while_another_tab_is_shown()
   {
      HideTheEditor();
      _window.IsOpen.Must().BeTrue();
   }

   [XFOnUIThread] public void it_is_closed_with_the_tab()
   {
      Tell(new MessageFromIde.Close(SimulatedIde.Editor));
      _window.IsOpen.Must().BeFalse();
   }

   [XFOnUIThread] public void the_next_one_is_as_large_as_the_person_leaves_it()
   {
      _window.Size = new Size(432, 321);
      _window.Press(PhysicalKey.Escape);
      Open().Size.Must().Be(new Size(432, 321));
   }
}
