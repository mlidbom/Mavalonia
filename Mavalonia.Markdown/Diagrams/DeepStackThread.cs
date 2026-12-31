namespace Mavalonia.Markdown.Diagrams;

static class DeepStackThread
{
   ///<summary>For as many parts inside one another as the longest description of a diagram has room for, four times over. Only what is used of it takes memory.</summary>
   const int StackSizeInBytes = 128 * 1024 * 1024;

   ///<summary>Does <paramref name="work"/>, such as drawing a diagram, on a thread of its own, whose stack is far deeper than that of others.</summary>
   internal static Task<TResult> Run<TResult>(Func<TResult> work)
   {
      var task = new Task<TResult>(work, TaskCreationOptions.RunContinuationsAsynchronously);
      new Thread(() => task.RunSynchronously(TaskScheduler.Default), StackSizeInBytes) { IsBackground = true, Name = "Mavalonia draws a diagram" }.Start();
      return task;
   }
}
