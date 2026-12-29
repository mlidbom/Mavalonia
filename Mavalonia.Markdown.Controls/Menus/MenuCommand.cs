using Avalonia.Controls;
using Avalonia.Controls.Documents;
using Avalonia.Controls.Templates;
using Avalonia.Input;
using Avalonia.Media;

namespace Mavalonia.Markdown.Controls.Menus;

///<summary>Something that a person can choose in a menu.</summary>
class MenuCommand : MenuItem
{
   ///<param name="header">What the menu calls it.</param>
   ///<param name="action">What choosing it does.</param>
   ///<param name="gesture">The keys that do the same, which the menu tells. Null when none do.</param>
   internal MenuCommand(string header, Func<Task> action, KeyGesture? gesture = null)
   {
      Header = header;
      InputGesture = gesture;
      Click += (_, _) => action().SurfaceExceptions();
   }

   ///<inheritdoc cref="MenuCommand(string, Func{Task}, KeyGesture?)"/>
   internal MenuCommand(string header, Action action, KeyGesture? gesture = null) : this(header, () =>
   {
      action();
      return Task.CompletedTask;
   }, gesture) {}

   ///<summary>The digit or the capital letter whose key chooses it while the menu is open. The menu shows a digit before the header, and underlines a letter where the header starts with it. Null, as it is unless it's set, for none.</summary>
   internal char? Mnemonic
   {
      get;
      init
      {
         field = value;
         if(value is {} mnemonic) HeaderTemplate = new FuncDataTemplate<string>((header, _) => CreateHeader(mnemonic, header));
      }
   }

   ///<summary>Whether <paramref name="press"/> is of the key of its <see cref="Mnemonic"/>.</summary>
   internal bool IsChosenBy(KeyEventArgs press) => IsEnabled && press.KeyModifiers == KeyModifiers.None && Mnemonic is {} mnemonic && GetChar(press.Key) == mnemonic;

   static char? GetChar(Key key) => key switch
   {
      >= Key.D0 and <= Key.D9 => (char)('0' + (key - Key.D0)),
      >= Key.NumPad0 and <= Key.NumPad9 => (char)('0' + (key - Key.NumPad0)),
      >= Key.A and <= Key.Z => (char)('A' + (key - Key.A)),
      _ => null
   };

   static TextBlock CreateHeader(char mnemonic, string header) => new()
   {
      Inlines = header.StartsWith(mnemonic, StringComparison.Ordinal)
                   ? [new Run(header[..1]) { TextDecorations = TextDecorations.Underline }, new Run(header[1..])]
                   : [new Run($"{mnemonic}  "), new Run(header)]
   };

   protected override Type StyleKeyOverride => typeof(MenuItem);
}
