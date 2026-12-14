using System.Collections.ObjectModel;
using SplashTheMusical.Layout.Elk;
using SplashTheMusical.Layout.Layered;

namespace SplashTheMusical.Diagrams;

/// <summary>
/// The <see cref="IElkLayoutEngine"/> of a <see cref="Mermaid"/> that is given none, of <see cref="Services.AddSplashTheMusical"/>
/// when the host registers none, and of a <see cref="DiagramRenderContext"/> a host makes. It is the one place the core
/// names a type of <c>SplashTheMusical.ReindeerRenderingKernel</c>, and every layout reaches the engine through the
/// interface.
/// </summary>
internal static class DefaultElkEngine
{
	public static IElkLayoutEngine Instance => RrkElkEngine.Instance;
}

/// <summary>
/// A <see cref="Mermaid"/>'s host engines with its <see cref="IElkLayoutEngine"/>, which its renders' contexts read from
/// the list they already hold, so that a render allocates nothing for the ELK engine.
/// </summary>
internal sealed class LayoutEngines(IList<ILayoutEngine> engines, IElkLayoutEngine elk) : ReadOnlyCollection<ILayoutEngine>(engines)
{
	public IElkLayoutEngine Elk { get; } = elk;
}
