using System.Runtime.CompilerServices;
using Avalonia;
using Avalonia.Threading;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams;

///<summary>The diagrams that an application shows. Each is drawn off the UI thread when it's first asked for, one at a time, and kept while it's among those that were asked for latest. Used on the UI thread only.</summary>
sealed class DrawnDiagrams
{
   ///<summary>Most diagrams are drawn in 5 to 20 ms, so they're shown at once, rather than after their code, which would then jump. The first of an application takes 300 ms, and a few with many arrows take seconds.</summary>
   static readonly TimeSpan LongestThatTheUIThreadWaits = TimeSpan.FromMilliseconds(50);

   ///<summary>For as many parts inside one another as the longest description has room for, four times over. Only what is used of it takes memory.</summary>
   const int BytesOfTheStack = 128 * 1024 * 1024;

   static readonly ConditionalWeakTable<Application, DrawnDiagrams> OfApplications = [];

   internal static DrawnDiagrams OfTheApplication => OfApplications.GetValue(Application.Current!, _ => new DrawnDiagrams(new MermaidDiagramRenderer()));

   readonly IDiagramRenderer _renderer;
   readonly LatestAskedFor<(string Description, DiagramLooks Looks), DrawnDiagram> _drawn = new(mostThatAreKept: 500);

   ///<summary>What to do once the diagram that is being drawn is. What asked for another meanwhile is here too: it asks again then, if it still wants it, so that of a description that is being written, only what it has become is drawn.</summary>
   readonly HashSet<Action> _waiting = [];

   ///<summary>Whether one is being drawn. Once none is, each that was asked for is drawn, or can't be.</summary>
   internal bool IsDrawing { get; private set; }

   DrawnDiagrams(IDiagramRenderer renderer) => _renderer = renderer;

   ///<summary>What comes of drawing <paramref name="description"/>. Null while it isn't drawn yet: <paramref name="whenOthersAreDrawn"/> is then done once it may be.</summary>
   internal DrawnDiagram? Of(string description, DiagramLooks looks, Action whenOthersAreDrawn)
   {
      if(_drawn.Of((description, looks)) is {} drawn) return drawn;

      if(!IsDrawing)
      {
         var drawing = OnAThreadOfItsOwn(() => _renderer.Draw(description, looks));
         if(IsDrawnInAMoment(drawing))
         {
            _drawn.Keep((description, looks), drawing.Result);
            return drawing.Result;
         }

         IsDrawing = true;
         KeepOnceItIsDrawn((description, looks), drawing).SurfaceExceptions();
      }

      _waiting.Add(whenOthersAreDrawn);
      return null;
   }

   ///<summary>Not when it fails in a moment, which then surfaces as it does when that takes longer.</summary>
   static bool IsDrawnInAMoment(Task<DrawnDiagram> drawing)
   {
      using(Dispatcher.UIThread.DisableProcessing()) // Otherwise Windows may have the UI thread handle messages while it waits, outside a layout pass, and what those do could ask for a diagram in the middle of this.
         return Task.WaitAny([drawing], LongestThatTheUIThreadWaits) == 0 && drawing.IsCompletedSuccessfully;
   }

   async Task KeepOnceItIsDrawn((string Description, DiagramLooks Looks) diagram, Task<DrawnDiagram> drawing)
   {
      try
      {
         _drawn.Keep(diagram, await drawing.ConfigureAwait(ConfigureAwaitOptions.ContinueOnCapturedContext | ConfigureAwaitOptions.ForceYielding)); // Diagrams are asked for while the view is laid out, and what waits for them lays it out anew, so it's never done at once.
      }
      catch(Exception unexpected)
      {
         _drawn.Keep(diagram, DrawnDiagram.NotDrawnFor($"It can't be drawn: {unexpected.Message}")); // Otherwise it would be asked for, and fail, again and again.
         throw;
      }
      finally
      {
         IsDrawing = false;
         TellWhatWaits();
      }
   }

   void TellWhatWaits()
   {
      var waiting = _waiting.ToList();
      _waiting.Clear();
      foreach(var whenOthersAreDrawn in waiting) whenOthersAreDrawn();
   }

   static Task<TResult> OnAThreadOfItsOwn<TResult>(Func<TResult> work)
   {
      var task = new Task<TResult>(work, TaskCreationOptions.RunContinuationsAsynchronously);
      new Thread(() => task.RunSynchronously(TaskScheduler.Default), BytesOfTheStack) { IsBackground = true, Name = "Mavalonia draws a diagram" }.Start();
      return task;
   }
}
