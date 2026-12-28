using Avalonia.Controls;
using Avalonia.Interactivity;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Editing;

///<summary>Tells or asks a person something about what they edit, below that, until they go on editing.</summary>
#pragma warning disable CA1812 //review: It is instantiated, in DiagramWindow.axaml, which the analyzer doesn't see.
partial class MessageBar : UserControl
#pragma warning restore CA1812
{
   ///<summary>Null when nothing is asked.</summary>
   Action? _whenTheySayYes;

   public MessageBar() => InitializeComponent();

   ///<summary>Tells that the person wants to go on editing.</summary>
   internal event Action? KeepsEditing;

   ///<param name="message">What to tell.</param>
   internal void Say(string message)
   {
      Hide();
      Yes.IsVisible = false;
      WhatIsSaid.Text = message;
      IsVisible = true;
   }

   ///<param name="question">What to ask. The other answer is to go on editing.</param>
   ///<param name="yes">What the button to say yes with says. It gets the keyboard focus.</param>
   ///<param name="whenTheySayYes">What to do then.</param>
   internal void Ask(string question, string yes, Action whenTheySayYes)
   {
      Say(question);
      _whenTheySayYes = whenTheySayYes;
      Yes.Content = yes;
      Yes.IsVisible = true;
      UpdateLayout(); // The button can't have the focus before it's laid out.
      Yes.Focus();
   }

   internal void Hide()
   {
      IsVisible = false;
      _whenTheySayYes = null;
   }

   void ClickYes(object? sender, RoutedEventArgs e) => _whenTheySayYes!();
   void ClickNo(object? sender, RoutedEventArgs e) => KeepsEditing?.Invoke();
}
