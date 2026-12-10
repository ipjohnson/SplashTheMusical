namespace SplashTheMusical.Layout.Dagre;

/// <summary>
/// The buffers of a layout engine outside this project, which a <see cref="DagreScratch"/> keeps in
/// <see cref="DagreScratch.Engine"/> so that one scratch serves the dagre port and that engine.
/// </summary>
internal interface IEngineScratch
{
	/// <summary>What the buffers hold, counted as <see cref="DagreScratch.Size"/> counts.</summary>
	long Size { get; }

	/// <summary>Whether the buffers hold nothing of a graph, as <see cref="Release"/> leaves them.</summary>
	bool HoldsNoGraph { get; }

	/// <summary>Empties the buffers and keeps their room.</summary>
	void Release();
}
