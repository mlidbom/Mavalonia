using Avalonia;
using Avalonia.Controls;
using Avalonia.Input;
using Avalonia.Interactivity;
using Avalonia.VisualTree;
using Mavalonia.Markdown.Controls.Clipboards;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Controls.CodeLanguages;

///<summary>A small box in which a person says the language of some code, with a list below it of the languages that what they type finds.</summary>
///<remarks>It knows nothing of the code, or of why it's asked for: whoever shows it does what is to be done with the answer.</remarks>
partial class LanguageBox : UserControl
{
   ///<summary>In font sizes, so that the box grows with its text.</summary>
   const double WidthInEms = 17;

   ///<inheritdoc cref="WidthInEms"/>
   const double HeightOfTheListInEms = 14;

   ListOfCodeLanguages _languages = new([]);

   ///<summary>The word that a person is asked whether to add to the list. Null while they aren't asked.</summary>
   string? _wordToAdd;

   public LanguageBox()
   {
      InitializeComponent();
      SizeByTheFont();
      AddHandler(KeyDownEvent, Press, RoutingStrategies.Tunnel); // Before the box, which has another use for some of the keys.
      AddHandler(TextInputEvent, IgnoreMoreOfTheFence, RoutingStrategies.Tunnel);
      Box.PastingFromClipboard += Paste;
      Box.PropertyChanged += (_, change) =>
      {
         if(change.Property == TextBox.TextProperty) ShowWhatIsFound();
      };
      Languages.Tapped += ChooseTheTapped;
   }

   ///<summary>Those to choose from.</summary>
   internal ListOfCodeLanguages LanguagesToChooseFrom
   {
      set
      {
         _languages = value;
         ShowWhatIsFound();
      }
   }

   ///<summary>Tells the word that a fence is to say for the language that a person has chosen.</summary>
   internal event Action<string>? Chosen;

   ///<summary>Tells that a person wants no language.</summary>
   internal event Action? LeftEmpty;

   ///<summary>Tells that a person has pasted several lines, which are no language, but the code itself.</summary>
   internal event Action? CodePasted;

   ///<summary>The keys that paste as text in the editor, and here do what those that paste do. Null for none.</summary>
   internal KeyGesture? PasteTextGesture { get; init; }

   ///<summary>Whether the list is above the box rather than below it, so that the box stays where it is, beside the code, when that is below both.</summary>
   internal bool HasTheListAbove
   {
      set => DockPanel.SetDock(Box, value ? Dock.Bottom : Dock.Top);
   }

   internal void TakeTheFocus() => Box.Focus();

   string Typed => Box.Text?.Trim() ?? "";

   protected override void OnPropertyChanged(AvaloniaPropertyChangedEventArgs change)
   {
      base.OnPropertyChanged(change);
      if(change.Property == FontSizeProperty) SizeByTheFont();
   }

   void SizeByTheFont()
   {
      Width = WidthInEms * FontSize;
      Languages.MaxHeight = HeightOfTheListInEms * FontSize;
   }

   ///<summary>The best is selected, for Enter to take it. With nothing typed none is, as Enter then means no language.</summary>
   void ShowWhatIsFound()
   {
      var found = _languages.FoundBy(Typed);
      _wordToAdd = null;
      Message.IsVisible = false;
      Languages.IsVisible = found.Count > 0;
      Languages.ItemsSource = found;
      Select(Typed.Length > 0 ? 0 : -1);
   }

   void Select(int number)
   {
      if(!Languages.IsVisible) return;

      Languages.SelectedIndex = Math.Clamp(number, -1, Languages.ItemCount - 1);
      Languages.ScrollIntoView(Math.Max(Languages.SelectedIndex, 0));
   }

   void Press(object? sender, KeyEventArgs e)
   {
      if(ActionOf(e) is not {} action) return;

      e.Handled = true;
      action();
   }

   Action? ActionOf(KeyEventArgs e)
   {
      if(PasteTextGesture?.Matches(e) == true) return Box.Paste;

      return (e.Key, e.KeyModifiers) switch
      {
         (Key.Enter, KeyModifiers.None) => Answer,
         (Key.Escape, KeyModifiers.None) => GoBack,
         (Key.Down, KeyModifiers.None) => () => Select(Languages.SelectedIndex + 1),
         (Key.Up, KeyModifiers.None) => () => Select(Languages.SelectedIndex - 1),
         (Key.Tab, _) => () => {}, // There is nowhere else to go in the box.
         _ => null
      };
   }

   void Answer()
   {
      if(_wordToAdd is {} word) Add(word);
      else if(Languages is { IsVisible: true, SelectedItem: CodeLanguage selected }) Choose(selected);
      else if(Typed.Length == 0) LeftEmpty?.Invoke();
      else if(_languages.Called(Typed) is {} called) Choose(called);
      else if(CodeBlock.CanSayTheLanguage(Typed)) AskWhetherToAdd(Typed);
      else Say($"“{Typed}” can’t be a language. That has to be one word, without signs such as , {{ ` or \\", keys: "Esc: back");
   }

   void Choose(CodeLanguage language) => Chosen?.Invoke(language.Word);

   void AskWhetherToAdd(string word)
   {
      Say($"Use “{word}” as the language, and add it to the list?", keys: "Enter: yes   Esc: no");
      _wordToAdd = word;
   }

   void Add(string word)
   {
      _languages.Add(word);
      Chosen?.Invoke(word);
   }

   ///<summary>Says something in place of the list, until something else is typed.</summary>
   void Say(string message, string keys)
   {
      Languages.IsVisible = false;
      Message.IsVisible = true;
      WhatIsSaid.Text = message;
      KeysToAnswerWith.Text = keys;
   }

   ///<summary>From a message to the word that was typed, to correct it, and from that out of the box.</summary>
   void GoBack()
   {
      if(Message.IsVisible) ShowWhatIsFound();
      else LeftEmpty?.Invoke();
   }

   void ChooseTheTapped(object? sender, TappedEventArgs e)
   {
      if(e.Source is Visual tapped && tapped.FindAncestorOfType<Button>(includeSelf: true) is null && tapped.FindAncestorOfType<ListBoxItem>(includeSelf: true)?.DataContext is CodeLanguage language) Choose(language);
   }

   void RemoveFromTheList(object? sender, RoutedEventArgs e)
   {
      var scrolledTo = Languages.Scroll!.Offset;
      _languages.Remove((CodeLanguage)((Button)sender!).DataContext!);
      ShowWhatIsFound();
      UpdateLayout();
      Languages.Scroll.Offset = scrolledTo;
   }

   ///<summary>A fence may be longer than the three characters that make the block. Those after them come here, such as when a keyboard types two backticks at a time.</summary>
   void IgnoreMoreOfTheFence(object? sender, TextInputEventArgs e)
   {
      if(string.IsNullOrEmpty(Box.Text) && e.Text is "`" or "~") e.Handled = true;
   }

   void Paste(object? sender, RoutedEventArgs e)
   {
      e.Handled = true;
      Paste().SurfaceExceptions();
   }

   async Task Paste()
   {
      var pasted = (await ClipboardContent.ReadFrom(this.Clipboard)).Text.Trim();
      if(!this.IsAttachedToVisualTree()) return;

      if(pasted.Contains('\n', StringComparison.Ordinal)) CodePasted?.Invoke();
      else Box.SelectedText = pasted;
   }
}
