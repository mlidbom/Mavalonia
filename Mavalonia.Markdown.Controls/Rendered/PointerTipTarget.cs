using Avalonia.Controls;

namespace Mavalonia.Markdown.Controls.Rendered;

///<summary>Something that a <see cref="PointerTip"/> tells about once the pointer has rested on it.</summary>
///<param name="Subject">What it is. The tip stays while the pointer is on one that is equal.</param>
///<param name="MaxDistance">How far the pointer can move and still rest on it.</param>
///<param name="Delay">How long the pointer is to rest on it before the tip is shown.</param>
///<param name="CreateContent">Creates what the tip shows.</param>
sealed record PointerTipTarget(object Subject, double MaxDistance, TimeSpan Delay, Func<Control> CreateContent);
