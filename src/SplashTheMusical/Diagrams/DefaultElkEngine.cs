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
