using SplashTheMusical.Layout.Dagre;

namespace SplashTheMusical.Layout.Elk;

/// <summary>
/// An <see cref="IElkLayoutEngine"/> that reuses a render's <see cref="DagreScratch"/> and ticks its
/// <see cref="LayoutCheck"/>, as the dagre port does. The core calls it in place of
/// <see cref="IElkLayoutEngine.Layout"/> when the engine has it, so a render through a <c>MermaidBufferPool</c> allocates
/// no more than before, and the render's deadline stops the engine inside its loops. It is internal, so only an engine of
/// this repository has it. The layout is the same through either method.
/// </summary>
internal interface IElkScratchLayoutEngine : IElkLayoutEngine
{
	/// <param name="scratch">The render's buffers, or null for new ones. One instance serves one layout at a time.</param>
	/// <param name="check">Ticked in the engine's loops and between its stages, so that its callback can stop the layout by throwing. Null for none.</param>
	/// <exception cref="ElkLayoutException">The engine does not lay out the graph.</exception>
	void Layout(ElkNode graph, DagreScratch? scratch, LayoutCheck? check);
}
