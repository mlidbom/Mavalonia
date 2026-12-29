using Avalonia;
using Avalonia.Input;
using JetBrains.Annotations;

namespace Mavalonia.Markdown.Controls.Rendered;

partial class RenderedEditorView
{
   public static readonly StyledProperty<string?> WatermarkProperty = AvaloniaProperty.Register<RenderedEditorView, string?>(nameof(Watermark));
   public static readonly StyledProperty<KeyGesture?> StartNewBlockGestureProperty = MarkdownEditor.StartNewBlockGestureProperty.AddOwner<RenderedEditorView>();
   public static readonly StyledProperty<KeyGesture?> BreakLineGestureProperty = MarkdownEditor.BreakLineGestureProperty.AddOwner<RenderedEditorView>();
   public static readonly StyledProperty<KeyGesture?> ToggleBoldGestureProperty = MarkdownEditor.ToggleBoldGestureProperty.AddOwner<RenderedEditorView>();
   public static readonly StyledProperty<KeyGesture?> ToggleItalicGestureProperty = MarkdownEditor.ToggleItalicGestureProperty.AddOwner<RenderedEditorView>();
   public static readonly StyledProperty<KeyGesture?> ToggleCodeGestureProperty = MarkdownEditor.ToggleCodeGestureProperty.AddOwner<RenderedEditorView>();
   public static readonly StyledProperty<KeyGesture?> ToggleStrikethroughGestureProperty = MarkdownEditor.ToggleStrikethroughGestureProperty.AddOwner<RenderedEditorView>();
   public static readonly StyledProperty<KeyGesture?> ToggleBulletedListGestureProperty = MarkdownEditor.ToggleBulletedListGestureProperty.AddOwner<RenderedEditorView>();
   public static readonly StyledProperty<KeyGesture?> ToggleNumberedListGestureProperty = MarkdownEditor.ToggleNumberedListGestureProperty.AddOwner<RenderedEditorView>();
   public static readonly StyledProperty<KeyGesture?> ToggleTaskListGestureProperty = MarkdownEditor.ToggleTaskListGestureProperty.AddOwner<RenderedEditorView>();
   public static readonly StyledProperty<KeyGesture?> ToggleTaskGestureProperty = MarkdownEditor.ToggleTaskGestureProperty.AddOwner<RenderedEditorView>();
   public static readonly StyledProperty<KeyGesture?> InsertRowAboveGestureProperty = MarkdownEditor.InsertRowAboveGestureProperty.AddOwner<RenderedEditorView>();
   public static readonly StyledProperty<KeyGesture?> InsertRowBelowGestureProperty = MarkdownEditor.InsertRowBelowGestureProperty.AddOwner<RenderedEditorView>();
   public static readonly StyledProperty<KeyGesture?> InsertColumnLeftGestureProperty = MarkdownEditor.InsertColumnLeftGestureProperty.AddOwner<RenderedEditorView>();
   public static readonly StyledProperty<KeyGesture?> InsertColumnRightGestureProperty = MarkdownEditor.InsertColumnRightGestureProperty.AddOwner<RenderedEditorView>();
   public static readonly StyledProperty<KeyGesture?> CopyAsMarkdownGestureProperty = MarkdownEditor.CopyAsMarkdownGestureProperty.AddOwner<RenderedEditorView>();
   public static readonly StyledProperty<KeyGesture?> PasteTextGestureProperty = MarkdownEditor.PasteTextGestureProperty.AddOwner<RenderedEditorView>();
   public static readonly StyledProperty<KeyGesture?> PasteAsQuoteGestureProperty = MarkdownEditor.PasteAsQuoteGestureProperty.AddOwner<RenderedEditorView>();

   ///<summary>What is shown while the document is empty.</summary>
   public string? Watermark { get => GetValue(WatermarkProperty); set => SetValue(WatermarkProperty, value); }

   ///<inheritdoc cref="MarkdownEditor.StartNewBlockGesture"/>
   [PublicAPI]
   public KeyGesture? StartNewBlockGesture { get => GetValue(StartNewBlockGestureProperty); set => SetValue(StartNewBlockGestureProperty, value); }

   ///<inheritdoc cref="MarkdownEditor.BreakLineGesture"/>
   [PublicAPI]
   public KeyGesture? BreakLineGesture { get => GetValue(BreakLineGestureProperty); set => SetValue(BreakLineGestureProperty, value); }

   ///<inheritdoc cref="MarkdownEditor.ToggleBoldGesture"/>
   [PublicAPI]
   public KeyGesture? ToggleBoldGesture { get => GetValue(ToggleBoldGestureProperty); set => SetValue(ToggleBoldGestureProperty, value); }

   ///<inheritdoc cref="MarkdownEditor.ToggleItalicGesture"/>
   [PublicAPI]
   public KeyGesture? ToggleItalicGesture { get => GetValue(ToggleItalicGestureProperty); set => SetValue(ToggleItalicGestureProperty, value); }

   ///<inheritdoc cref="MarkdownEditor.ToggleCodeGesture"/>
   [PublicAPI]
   public KeyGesture? ToggleCodeGesture { get => GetValue(ToggleCodeGestureProperty); set => SetValue(ToggleCodeGestureProperty, value); }

   ///<inheritdoc cref="MarkdownEditor.ToggleStrikethroughGesture"/>
   [PublicAPI]
   public KeyGesture? ToggleStrikethroughGesture { get => GetValue(ToggleStrikethroughGestureProperty); set => SetValue(ToggleStrikethroughGestureProperty, value); }

   ///<inheritdoc cref="MarkdownEditor.ToggleBulletedListGesture"/>
   [PublicAPI]
   public KeyGesture? ToggleBulletedListGesture { get => GetValue(ToggleBulletedListGestureProperty); set => SetValue(ToggleBulletedListGestureProperty, value); }

   ///<inheritdoc cref="MarkdownEditor.ToggleNumberedListGesture"/>
   [PublicAPI]
   public KeyGesture? ToggleNumberedListGesture { get => GetValue(ToggleNumberedListGestureProperty); set => SetValue(ToggleNumberedListGestureProperty, value); }

   ///<inheritdoc cref="MarkdownEditor.ToggleTaskListGesture"/>
   [PublicAPI]
   public KeyGesture? ToggleTaskListGesture { get => GetValue(ToggleTaskListGestureProperty); set => SetValue(ToggleTaskListGestureProperty, value); }

   ///<inheritdoc cref="MarkdownEditor.ToggleTaskGesture"/>
   [PublicAPI]
   public KeyGesture? ToggleTaskGesture { get => GetValue(ToggleTaskGestureProperty); set => SetValue(ToggleTaskGestureProperty, value); }

   ///<inheritdoc cref="MarkdownEditor.InsertRowAboveGesture"/>
   [PublicAPI]
   public KeyGesture? InsertRowAboveGesture { get => GetValue(InsertRowAboveGestureProperty); set => SetValue(InsertRowAboveGestureProperty, value); }

   ///<inheritdoc cref="MarkdownEditor.InsertRowBelowGesture"/>
   [PublicAPI]
   public KeyGesture? InsertRowBelowGesture { get => GetValue(InsertRowBelowGestureProperty); set => SetValue(InsertRowBelowGestureProperty, value); }

   ///<inheritdoc cref="MarkdownEditor.InsertColumnLeftGesture"/>
   [PublicAPI]
   public KeyGesture? InsertColumnLeftGesture { get => GetValue(InsertColumnLeftGestureProperty); set => SetValue(InsertColumnLeftGestureProperty, value); }

   ///<inheritdoc cref="MarkdownEditor.InsertColumnRightGesture"/>
   [PublicAPI]
   public KeyGesture? InsertColumnRightGesture { get => GetValue(InsertColumnRightGestureProperty); set => SetValue(InsertColumnRightGestureProperty, value); }

   ///<inheritdoc cref="MarkdownEditor.CopyAsMarkdownGesture"/>
   [PublicAPI]
   public KeyGesture? CopyAsMarkdownGesture { get => GetValue(CopyAsMarkdownGestureProperty); set => SetValue(CopyAsMarkdownGestureProperty, value); }

   ///<inheritdoc cref="MarkdownEditor.PasteTextGesture"/>
   [PublicAPI]
   public KeyGesture? PasteTextGesture { get => GetValue(PasteTextGestureProperty); set => SetValue(PasteTextGestureProperty, value); }

   ///<inheritdoc cref="MarkdownEditor.PasteAsQuoteGesture"/>
   [PublicAPI]
   public KeyGesture? PasteAsQuoteGesture { get => GetValue(PasteAsQuoteGestureProperty); set => SetValue(PasteAsQuoteGestureProperty, value); }
}
