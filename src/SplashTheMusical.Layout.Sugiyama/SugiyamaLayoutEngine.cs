using SplashTheMusical.Diagrams;
using Sg = global::Sugiyama;

namespace SplashTheMusical.Layout.Sugiyama;

/// <summary>
/// The layout <c>sugiyama</c>: Mermaider's <c>Sugiyama</c> engine, which ranks with network simplex, orders by barycentre
/// sweeps, places with Brandes and Köpf and routes edges orthogonally. It does not reproduce dagre or ELK, so a diagram
/// laid out with it does not match mermaid.js.
/// </summary>
/// <remarks>The package's README lists what of a <see cref="LayoutGraph"/> the engine does not pass on.</remarks>
public sealed class SugiyamaLayoutEngine : ILayoutEngine
{
	/// <summary>The <c>layout</c> name the engine answers to.</summary>
	public const string LayoutName = "sugiyama";

	public string Name => LayoutName;

	/// <inheritdoc/>
	public void Layout(LayoutGraph graph, CancellationToken cancellationToken = default)
	{
		ArgumentNullException.ThrowIfNull(graph);
		cancellationToken.ThrowIfCancellationRequested();
		var input = SugiyamaInput.Build(graph);
		var options = SugiyamaInput.Options(graph, cancellationToken);
		var result = Sg.HierarchicalLayout.Compute(input, options);
		SugiyamaResult.Apply(graph, result);
	}
}
