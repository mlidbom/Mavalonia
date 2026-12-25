using Avalonia;
using Avalonia.Input;
using Avalonia.Media;
using JetBrains.Annotations;

namespace Mavalonia.Markdown.Controls;

partial class FindBar
{
   [PublicAPI]
   public static readonly StyledProperty<MarkdownEditor?> EditorProperty = AvaloniaProperty.Register<FindBar, MarkdownEditor?>(nameof(Editor));
   [PublicAPI]
   public static readonly DirectProperty<FindBar, bool> IsOpenProperty = AvaloniaProperty.RegisterDirect<FindBar, bool>(nameof(IsOpen), it => it.IsOpen);
   [PublicAPI]
   public static readonly StyledProperty<IBrush> MatchBrushProperty = AvaloniaProperty.Register<FindBar, IBrush>(nameof(MatchBrush), Brushes.Gold);
   [PublicAPI]
   public static readonly StyledProperty<KeyGesture?> OpenGestureProperty = AvaloniaProperty.Register<FindBar, KeyGesture?>(nameof(OpenGesture), new KeyGesture(Key.F, PlatformKeys.ControlOrCommand));
   [PublicAPI]
   public static readonly StyledProperty<KeyGesture?> NextMatchGestureProperty = AvaloniaProperty.Register<FindBar, KeyGesture?>(nameof(NextMatchGesture), new KeyGesture(Key.F3));
   [PublicAPI]
   public static readonly StyledProperty<KeyGesture?> PreviousMatchGestureProperty = AvaloniaProperty.Register<FindBar, KeyGesture?>(nameof(PreviousMatchGesture), new KeyGesture(Key.F3, KeyModifiers.Shift));

   ///<summary>The editor to find in. The bar takes the keys of finding in it too, those that the editor has no use for itself.</summary>
   public MarkdownEditor? Editor { get => GetValue(EditorProperty); set => SetValue(EditorProperty, value); }

   ///<summary>Whether the bar is seen, and finds: see <see cref="Open"/> and <see cref="Close"/>.</summary>
   public bool IsOpen { get; private set => SetAndRaise(IsOpenProperty, ref field, value); }

   ///<summary>What is drawn behind each match in the <see cref="Editor"/>, other than the selected one, which looks as any selection does. Unless it's set, it suits the theme, dark or light.</summary>
   public IBrush MatchBrush { get => GetValue(MatchBrushProperty); set => SetValue(MatchBrushProperty, value); }

   ///<summary>The keys that open the bar, in the <see cref="Editor"/> and in the bar: see <see cref="Open"/>. Null for none.</summary>
   public KeyGesture? OpenGesture { get => GetValue(OpenGestureProperty); set => SetValue(OpenGestureProperty, value); }

   ///<summary>The keys that go to the next match, in the <see cref="Editor"/> and in the bar: see <see cref="SelectNextMatch"/>. Null for none but Enter, which does it in the bar's box.</summary>
   public KeyGesture? NextMatchGesture { get => GetValue(NextMatchGestureProperty); set => SetValue(NextMatchGestureProperty, value); }

   ///<summary>The keys that go to the previous match, in the <see cref="Editor"/> and in the bar: see <see cref="SelectPreviousMatch"/>. Null for none but Shift+Enter, which does it in the bar's box.</summary>
   public KeyGesture? PreviousMatchGesture { get => GetValue(PreviousMatchGestureProperty); set => SetValue(PreviousMatchGestureProperty, value); }
}
