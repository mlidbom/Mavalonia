using Mavalonia.Markdown.Rendering;

namespace Mavalonia.Markdown.Editing.Changes;

///<summary>A part of the markdown that a <see cref="SourceChange"/> puts in place of other markdown: new text, or a stretch of the source that it retains.</summary>
///<remarks>
/// What an application has attached to text, such as a <see cref="AvaloniaEdit.Document.TextSegment"/>, stays on it only where it's retained, not where the same text is written anew.<br/>
/// Comparing the text before and after can't tell which it is: of the <c>aa</c> before <c>aaa</c>, any two could be the ones that were there.
///</remarks>
readonly record struct MarkdownPart
{
   readonly string? _newText;
   readonly SourceRange _retained;

   MarkdownPart(string? newText, SourceRange retained)
   {
      _newText = newText;
      _retained = retained;
   }

   public static implicit operator MarkdownPart(string newText) => new(newText, default);
   public static implicit operator MarkdownPart(SourceRange retained) => new(newText: null, retained);

   ///<summary>The stretch of the source that is retained. Null when it's new text.</summary>
   internal SourceRange? Retained => _newText is null ? _retained : null;

   internal int Length => _newText?.Length ?? _retained.Length;

   ///<summary>The part, for the source as it is after <paramref name="change"/>, which changes nothing of what the part retains.</summary>
   internal MarkdownPart MovedBy(SourceChange change) => Retained is {} retained ? new SourceRange(change.Move(retained.Start), change.Move(retained.End)) : this;

   ///<summary>The part as text, where <paramref name="source"/> is what is changed.</summary>
   internal string TextIn(string source) => _newText ?? source[_retained.Start.._retained.End];
}
