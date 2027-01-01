using Mavalonia.Markdown.Editing.Comparison.Cases;
using Mavalonia.Markdown.Editing.Comparison.Versions;

namespace Mavalonia.Markdown.Editing.Comparison.Differences;

///<summary>An edit of which the last release and the checkout make something else.</summary>
sealed record Difference(EditCase Case, EditResult ReleaseResult, EditResult CheckoutResult)
{
   internal DifferenceKind Kind => (ShowsExpectedText(ReleaseResult), ShowsExpectedText(CheckoutResult)) switch
   {
      _ when ReleaseResult.ShownBefore != CheckoutResult.ShownBefore => DifferenceKind.InitialRendering,
      _ when CheckoutResult.IsException                              => DifferenceKind.ExceptionIntroduced,
      _ when ReleaseResult.IsException                               => DifferenceKind.ExceptionRemoved,
      (true, false)                                                  => DifferenceKind.ExpectedTextLost,
      (false, true)                                                  => DifferenceKind.ExpectedTextGained,
      (false, false) when ReleaseResult.Text != CheckoutResult.Text  => DifferenceKind.UnexpectedTextChanged,
      _ when ReleaseResult.Shown != CheckoutResult.Shown             => DifferenceKind.BlocksOrFormatting,
      _                                                              => DifferenceKind.MarkdownOrCaret
   };

   bool ShowsExpectedText(EditResult result) => result.ShowsText(Case.ExpectedText);

   public override string ToString() => $"{Case}\n      release    {ReleaseResult}\n      checkout   {CheckoutResult}";
}
