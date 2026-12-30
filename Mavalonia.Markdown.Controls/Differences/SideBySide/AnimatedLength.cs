using Avalonia.Animation.Easings;
using Avalonia.Controls;
using Avalonia.Layout;

namespace Mavalonia.Markdown.Controls.Differences.SideBySide;

///<summary>A length that gets to where it's to be in a moment, rather than at once, so that a person's eyes can follow what moves by it.</summary>
sealed class AnimatedLength
{
   static readonly TimeSpan Duration = TimeSpan.FromMilliseconds(120);

   ///<summary>Fast at first, and slower towards the end.</summary>
   static readonly Easing Easing = new CubicEaseOut();

   readonly Layoutable _owner;

   double _start;
   double _target;

   ///<summary>Null before the first frame since it was given another <see cref="_target"/>.</summary>
   TimeSpan? _startTime;

   bool _isAnimating;
   bool _isFrameRequested;

   ///<param name="owner">Is arranged by it, and so arranged anew each time that <see cref="Current"/> is another.</param>
   internal AnimatedLength(Layoutable owner) => _owner = owner;

   internal double Current { get; private set; }

   ///<summary>Is <paramref name="target"/> at once. It's for the owner, which isn't told, and arranges by it next.</summary>
   internal void JumpTo(double target)
   {
      _isAnimating = false;
      Current = _target = target;
   }

   ///<summary>Goes on from where it is now, also when that is on its way to elsewhere.</summary>
   internal void AnimateTo(double target)
   {
      if(target.Equals(_target)) return;

      (_start, _target, _startTime, _isAnimating) = (Current, target, null, true);
      RequestFrame();
   }

   void RequestFrame()
   {
      if(_isFrameRequested) return;
      if(TopLevel.GetTopLevel(_owner) is not {} window)
      {
         JumpTo(_target); // Nobody sees it.
         return;
      }

      _isFrameRequested = true;
      window.RequestAnimationFrame(Advance);
   }

   void Advance(TimeSpan time)
   {
      _isFrameRequested = false;
      if(!_isAnimating) return;

      _startTime ??= time;
      var progress = Math.Min(1, (time - _startTime.Value) / Duration);
      _isAnimating = progress < 1;
      Current = _isAnimating ? _start + (_target - _start) * Easing.Ease(progress) : _target;
      _owner.InvalidateArrange();
      if(_isAnimating) RequestFrame();
   }
}
