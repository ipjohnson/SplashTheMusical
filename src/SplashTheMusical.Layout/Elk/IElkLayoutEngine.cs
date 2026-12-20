using InauguralSwim;

namespace SplashTheMusical.Layout.Elk;

/// <summary>
/// Lays out an ELK graph as elkjs's <c>layout</c> does: the graph mermaid.js gives ELK, with its option keys and values,
/// goes in, and the engine writes the coordinates into it. STM reaches an ELK engine only through this interface, and
/// takes the one a <see cref="IServiceProvider"/> or the <c>Mermaid</c> constructor gives it.
/// </summary>
public interface IElkLayoutEngine
{
	/// <summary>
	/// Lays out <paramref name="graph"/> in place: sets the position and size of every node and of every edge's labels,
	/// and the sections and container of every edge. The engine holds no state between calls, and may serve calls on
	/// several threads at once.
	/// </summary>
	/// <param name="graph">The root of the graph. Every edge of the graph ends on nodes of it.</param>
	/// <param name="cancellationToken">Stops the layout, which then throws <see cref="OperationCanceledException"/>.</param>
	/// <exception cref="ElkLayoutException">The engine does not lay out the graph.</exception>
	void Layout(ElkNode graph, CancellationToken cancellationToken = default);
}

/// <summary>A graph an <see cref="IElkLayoutEngine"/> does not lay out, such as one whose edge ends on a node it lacks.</summary>
public sealed class ElkLayoutException : Exception
{
	[DotNetOnly]
	public ElkLayoutException()
	{
	}

	public ElkLayoutException(string message)
		: base(message)
	{
	}

	[DotNetOnly]
	public ElkLayoutException(string message, Exception innerException)
		: base(message, innerException)
	{
	}
}
