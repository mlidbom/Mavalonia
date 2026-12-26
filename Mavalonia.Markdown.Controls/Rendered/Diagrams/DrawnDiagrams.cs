using System.Runtime.CompilerServices;
using Avalonia;

namespace Mavalonia.Markdown.Controls.Rendered.Diagrams;

///<summary>The diagrams that an application shows. Each is drawn when it's first asked for, which takes about 10 ms, and kept while it's among those that were asked for latest. Used on the UI thread only.</summary>
sealed class DrawnDiagrams
{
   static readonly ConditionalWeakTable<Application, DrawnDiagrams> OfApplications = [];

   internal static DrawnDiagrams OfTheApplication => OfApplications.GetValue(Application.Current!, _ => new DrawnDiagrams(new MermaidDiagramRenderer()));

   readonly IDiagramRenderer _renderer;
   readonly LatestAskedFor<(string Description, DiagramLooks Looks), DrawnDiagram> _drawn = new(mostThatAreKept: 200);

   DrawnDiagrams(IDiagramRenderer renderer) => _renderer = renderer;

   internal DrawnDiagram Of(string description, DiagramLooks looks)
   {
      if(_drawn.Of((description, looks)) is {} drawn) return drawn;

      drawn = _renderer.Draw(description, looks);
      _drawn.Keep((description, looks), drawn);
      return drawn;
   }
}
