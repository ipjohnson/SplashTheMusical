using System.Collections.ObjectModel;
using SplashTheMusical.Layout.Elk;

namespace SplashTheMusical.Diagrams;

/// <summary>
/// A <see cref="Mermaid"/>'s host engines with its <see cref="IElkLayoutEngine"/>, which its renders' contexts read from
/// the list they already hold, so that a render allocates nothing for the ELK engine.
/// </summary>
internal sealed class LayoutEngines(IList<ILayoutEngine> engines, IElkLayoutEngine? elk, bool dagreForElk = false) : ReadOnlyCollection<ILayoutEngine>(engines)
{
	/// <summary>The host's ELK engine, or null when the host gave none.</summary>
	public IElkLayoutEngine? Elk { get; } = elk;

	/// <inheritdoc cref="MermaidOptions.DagreForElk"/>
	public bool DagreForElk { get; } = dagreForElk;
}
