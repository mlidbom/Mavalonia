using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.Styling;
using AvaloniaEdit.Document;
using Mavalonia.Markdown.Controls;

namespace Mavalonia.DesktopHost;

///<summary>Has an editor, with a bar to find text in it, with the paths in it shown as links, with some links drawn as chips and with some misspelled words marked, and beside it what is written there as it's to be read, and tabs of sample documents to select and copy from.</summary>
partial class MainWindow : Window
{
   public MainWindow() : this(Samples.ReadWhatTheEditorStartsWith()) {}

   ///<param name="markdown">What the editor starts with.</param>
   internal MainWindow(string markdown)
   {
      InitializeComponent();

      var document = new TextDocument(markdown);
      var preview = new TabWithAMarkdownView("Preview", document.Text);
      document.TextChanged += (_, _) => preview.View.Markdown = document.Text;
      Editor.Document = document;
      Editor.CodeFiles = Samples.CodeFiles;
      Editor.LoadImage = Samples.LoadImage;
      Editor.DrawLink = ChipOfAPath.TryCreate;
      Editor.SpellChecker = new SampleSpellChecker();
      _ = new PathsInTheEditor(Editor, document);

      Tabs.Items.Add(preview);
      foreach(var sample in Samples.ReadTheDocumentsForTabs()) Tabs.Items.Add(new TabWithAMarkdownView(sample.Name, sample.Markdown));
      AddHandler(MarkdownView.LinkClickedEvent, TellOfTheClickedLink); // Of the editor and of all the views.
   }

   MarkdownView ViewOfTheTabThatIsShown => ((TabWithAMarkdownView)Tabs.SelectedItem!).View;

   void FindInTheEditor(object? sender, RoutedEventArgs e) => FindBar.Open();

   void QuoteWhatIsSelected(object? sender, RoutedEventArgs e)
   {
      if(!ViewOfTheTabThatIsShown.IsAnythingSelected) return;

      Editor.Quote(ViewOfTheTabThatIsShown.SelectedMarkdown);
      Editor.FocusTheView();
   }

   void ChangeTheTheme(object? sender, RoutedEventArgs e) => Application.Current!.RequestedThemeVariant = IsDark.IsChecked == true ? ThemeVariant.Dark : ThemeVariant.Light;

   void ReadFrontMatterOrNot(object? sender, RoutedEventArgs e)
   {
      var reads = ReadsFrontMatter.IsChecked == true;
      Editor.ReadsFrontMatter = reads;
      foreach(var tab in Tabs.Items.OfType<TabWithAMarkdownView>()) tab.View.ReadsFrontMatter = reads;
   }

   void LimitTheLinesOrNot(object? sender, RoutedEventArgs e)
   {
      int? maxLineLength = HasShortLines.IsChecked == true ? 80 : null;
      Editor.MaxLineLength = maxLineLength;
      foreach(var tab in Tabs.Items.OfType<TabWithAMarkdownView>()) tab.View.MaxLineLength = maxLineLength;
   }

   void TellOfTheClickedLink(object? sender, LinkClickedEventArgs click)
   {
      ClickedLink.Text = $"Clicked a link to {click.Target}{WithWhatKeys()}, in {InWhat()}";

      string WithWhatKeys() => click.KeyModifiers == KeyModifiers.None ? "" : $" with {click.KeyModifiers}";
      string InWhat() => click.Source is MarkdownEditor ? "the editor" : "a view";
   }
}
