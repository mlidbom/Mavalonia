namespace Mavalonia.Markdown.Editing.Comparison;

///<summary>An edit of which the last release and the checkout make something else.</summary>
sealed record Difference(EditCase Case, EditResult OfRelease, EditResult OfCheckout)
{
   internal DifferenceKind Kind => (ShowsExpectedText(OfRelease), ShowsExpectedText(OfCheckout)) switch
   {
      _ when OfRelease.ShownBefore != OfCheckout.ShownBefore => DifferenceKind.ShownOtherwiseBefore,
      _ when OfCheckout.IsException                          => DifferenceKind.ThrowsNow,
      _ when OfRelease.IsException                           => DifferenceKind.ThrowsNoLonger,
      (true, false)                                          => DifferenceKind.WrongTextNow,
      (false, true)                                          => DifferenceKind.RightTextNow,
      (false, false) when OfRelease.Text != OfCheckout.Text  => DifferenceKind.OtherWrongText,
      _ when OfRelease.Shown != OfCheckout.Shown             => DifferenceKind.ShownOtherwise,
      _                                                      => DifferenceKind.MarkdownOrCaret
   };

   bool ShowsExpectedText(EditResult result) => result.ShowsText(Case.ExpectedText);

   public override string ToString() => $"{Case}\n      release    {OfRelease}\n      checkout   {OfCheckout}";
}
