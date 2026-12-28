using System.Collections.Immutable;
using Mavalonia.Markdown.Rendering;
using Mavalonia.Markdown.Rendering.Blocks;

namespace Mavalonia.Markdown.Editing;

///<summary>The diagram whose code a person is writing: the caret, or the other end of what is selected, is in it. It's shown as that code until the caret leaves it, and the others as diagrams, as far as they can be drawn.</summary>
class DiagramsBeingWritten
{
   readonly RenderedDocument _document;

   internal DiagramsBeingWritten(RenderedDocument document)
   {
      _document = document;
      Drawable = document.Diagrams.Drawable;
   }

   ///<summary>Tells that a diagram is shown where its code was, or the other way around.</summary>
   internal event Action? ShownOtherwise;

   ///<summary>See <see cref="ShownDiagrams.Drawable"/>.</summary>
   internal ImmutableHashSet<string> Drawable { private get; set; }

   ///<summary>
   /// Whether the caret is where a person has just typed or deleted something, so that they write the code that it's in.<br/>
   /// Not when they've only moved it there, such as with a click before the diagram is drawn, nor when they've pasted or undone something: what is there then is shown as a diagram at once.
   ///</summary>
   internal bool IsTypedAtTheCaret { private get; set; }

   ///<summary>Shows the diagrams that can be drawn, but for the one that is being written, where <paramref name="selection"/> is what is selected.</summary>
   ///<returns>Whether anything is shown otherwise than before.</returns>
   internal bool ShowTheOthers(TextSelection selection) => ShowAllBut(CodeWrittenAt(selection));

   ///<summary>To be done when the code that a person was writing is complete, or was gone on with elsewhere, though the caret may still be in it: it's shown as a diagram, as others are.</summary>
   internal void EndTheWriting()
   {
      IsTypedAtTheCaret = false;
      ShowAllBut(written: null);
   }

   bool ShowAllBut(CodeBlock? written)
   {
      var areShownOtherwise = _document.Show(new ShownDiagrams { Drawable = Drawable, Written = written?.Source });
      if(areShownOtherwise) ShownOtherwise?.Invoke();
      return areShownOtherwise;
   }

   ///<summary>The code that has been written stays the one, for as long as the caret or the other end of what is selected is in it.</summary>
   CodeBlock? CodeWrittenAt(TextSelection selection)
   {
      var code = new[] { selection.Caret, selection.Anchor }.Select(it => _document.Rendered.PositionAt(it).Block).Where(it => it is not DiagramBlock).OfType<CodeBlock>().ToList();
      return code.FirstOrDefault(it => _document.Diagrams.Written?.Overlaps(it.Source) == true) ?? (IsTypedAtTheCaret ? code.FirstOrDefault() : null);
   }
}
