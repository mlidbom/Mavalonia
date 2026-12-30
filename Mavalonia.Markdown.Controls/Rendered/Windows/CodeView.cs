using Avalonia;
using Avalonia.Threading;

namespace Mavalonia.Markdown.Controls.Rendered.Windows;

///<summary>Shows the code of a <see cref="CodeWindow"/> as the view that it's opened from does, also when that looks otherwise later.</summary>
sealed class CodeView : MarkdownView
{
   static readonly AvaloniaProperty[] FollowedProperties =
   [
      FontFamilyProperty, MonospaceFontFamilyProperty, FontSizeProperty, ForegroundProperty, FaintForegroundProperty, LinkForegroundProperty, CodeBackgroundProperty, LineBrushProperty, SelectionBrushProperty, ColoursCodeProperty
   ];

   readonly RenderedMarkdownView _source;

   ///<param name="source">The view that it's opened from.</param>
   internal CodeView(RenderedMarkdownView source)
   {
      _source = source;
      FollowsLinksOnClick = source.FollowsLinksOnClick;
      LookAsSource();
   }

   ///<summary>What the application's styles set for a <see cref="MarkdownView"/> is for the one that the code is in, which this one follows.</summary>
   protected override Type StyleKeyOverride => typeof(CodeView);

   ///<summary>As in the view that it's opened from.</summary>
   internal override bool FollowsLinksOnClick { get; }

   protected override void OnAttachedToVisualTree(VisualTreeAttachmentEventArgs e)
   {
      base.OnAttachedToVisualTree(e);
      LookAsSource(); // The application may have waited before it showed the window.
      _source.PropertyChanged += FollowSource;
   }

   ///<summary>The view that it's opened from may outlive it, and must not keep it alive.</summary>
   protected override void OnDetachedFromVisualTree(VisualTreeAttachmentEventArgs e)
   {
      base.OnDetachedFromVisualTree(e);
      _source.PropertyChanged -= FollowSource;
   }

   ///<remarks>A view that is taken out of its window, such as when another tab is shown, loses its looks one by one, and still <see cref="RenderedMarkdownView.HasTheme"/> then. It has none once that is done.</remarks>
   void FollowSource(object? sender, AvaloniaPropertyChangedEventArgs change)
   {
      if(FollowedProperties.Contains(change.Property)) Dispatcher.UIThread.Post(LookAsSource);
   }

   void LookAsSource()
   {
      if(!_source.HasTheme) return;

      foreach(var property in FollowedProperties) SetValue(property, _source.GetValue(property));
   }
}
