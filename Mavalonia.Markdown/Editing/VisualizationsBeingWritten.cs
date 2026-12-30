using System.Collections.Immutable;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing;

///<summary>The code with a visualization, such as a diagram, that a person is writing: the caret, or the other end of what is selected, is in it. It's shown as code until the caret leaves it, and the other code as its visualization, as far as it has one.</summary>
class VisualizationsBeingWritten
{
   readonly RenderedDocument _document;

   internal VisualizationsBeingWritten(RenderedDocument document)
   {
      _document = document;
      DrawableDiagrams = document.Visualizations.DrawableDiagrams;
   }

   ///<summary>Tells that a visualization is shown where its code was, or the other way around.</summary>
   internal event Action? ShownOtherwise;

   ///<summary>See <see cref="ShownVisualizations.DrawableDiagrams"/>.</summary>
   internal ImmutableHashSet<string> DrawableDiagrams { private get; set; }

   ///<summary>
   /// Whether the caret is where a person has just typed or deleted something, so that they write the code that it's in.<br/>
   /// Not when they've only moved it there, such as with a click before the diagram is drawn, nor when they've pasted or undone something: what is there then is shown as its visualization at once.
   ///</summary>
   internal bool IsTypedAtTheCaret { private get; set; }

   ///<summary>Shows the visualizations, but for that of the code that is being written, where <paramref name="selection"/> is what is selected.</summary>
   ///<returns>Whether anything is shown otherwise than before.</returns>
   internal bool ShowTheOthers(TextSelection selection) => ShowAllBut(CodeWrittenAt(selection));

   ///<summary>To be done when the code that a person was writing is complete, or was gone on with elsewhere, though the caret may still be in it: it's shown as its visualization, as other code is.</summary>
   internal void EndTheWriting()
   {
      IsTypedAtTheCaret = false;
      ShowAllBut(written: null);
   }

   ///<summary>Shows diffs side by side, or as they're written, but for those that the person has switched: they stay as they are.</summary>
   ///<returns>Whether anything is shown otherwise than before.</returns>
   internal bool ShowDiffs(bool areSideBySide) => Show(_document.Visualizations with { Diffs = _document.Visualizations.Diffs with { AreSideBySide = areSideBySide } });

   ///<summary>Shows <paramref name="diff"/> side by side, or as it's written, whatever the others are shown as.</summary>
   internal void ShowDiff(CodeBlock diff, bool isSideBySide)
   {
      EndTheWriting();
      Show(_document.Visualizations with { Diffs = _document.Visualizations.Diffs.With(diff, isSideBySide) });
   }

   bool ShowAllBut(CodeBlock? written) => Show(_document.Visualizations with { DrawableDiagrams = DrawableDiagrams, Written = written?.Source });

   bool Show(ShownVisualizations visualizations)
   {
      var areShownOtherwise = _document.Show(visualizations);
      if(areShownOtherwise) ShownOtherwise?.Invoke();
      return areShownOtherwise;
   }

   ///<summary>The code that has been written stays the one, for as long as the caret or the other end of what is selected is in it.</summary>
   CodeBlock? CodeWrittenAt(TextSelection selection)
   {
      var code = new[] { selection.Caret, selection.Anchor }.Select(it => _document.Rendered.PositionAt(it).Block).Where(it => it is not VisualizedCodeBlock).OfType<CodeBlock>().ToList();
      return code.FirstOrDefault(it => _document.Visualizations.Written?.Overlaps(it.Source) == true) ?? (IsTypedAtTheCaret ? code.FirstOrDefault() : null);
   }
}
