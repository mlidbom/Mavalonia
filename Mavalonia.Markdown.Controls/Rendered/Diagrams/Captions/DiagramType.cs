namespace Mavalonia.Markdown.Controls.Rendered.Diagrams.Captions;

///<summary>A type of diagram, such as a class diagram.</summary>
///<param name="Name">As a person is told it.</param>
///<param name="PageOnReading">The address of a page that teaches what the symbols in such a diagram mean.</param>
///<param name="PageOnWriting">The address of a page that teaches how to describe such a diagram.</param>
sealed record DiagramType(string Name, string PageOnReading, string PageOnWriting);
