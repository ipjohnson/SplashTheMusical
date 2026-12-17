namespace SplashTheMusical.Diagrams;

/// <summary>What a module's parser gets besides the source.</summary>
public sealed class DiagramParseContext
{
	private readonly List<MermaidDiagnostic> _diagnostics;

	/// <param name="diagramType">The detected type.</param>
	/// <param name="bodyStart">The offset of the diagram's first keyword in the source.</param>
	/// <param name="limits">The limits of the parse.</param>
	/// <param name="diagnostics">The list the parse adds its diagnostics to.</param>
	/// <param name="cancellationToken">The token that stops the parse. <see cref="ResourceLimits.RenderDeadline"/> starts here.</param>
	public DiagramParseContext(
		string diagramType,
		int bodyStart,
		ResourceLimits limits,
		List<MermaidDiagnostic> diagnostics,
		CancellationToken cancellationToken = default)
		: this(diagramType, bodyStart, limits, diagnostics, SplashTheMusical.Checkpoint.Start(limits, cancellationToken))
	{
	}

	internal DiagramParseContext(string diagramType, int bodyStart, ResourceLimits limits, List<MermaidDiagnostic> diagnostics, Checkpoint checkpoint)
	{
		ArgumentNullException.ThrowIfNull(diagramType);
		ArgumentNullException.ThrowIfNull(limits);
		ArgumentNullException.ThrowIfNull(diagnostics);
		DiagramType = diagramType;
		BodyStart = bodyStart;
		Limits = limits;
		_diagnostics = diagnostics;
		Checkpoint = checkpoint;
	}

	/// <summary>The id of the detector that picked the module.</summary>
	public string DiagramType { get; }

	/// <summary>
	/// The offset of the diagram's first keyword in the source, after the front matter and the space, directives and
	/// comments before it.
	/// </summary>
	public int BodyStart { get; }

	public ResourceLimits Limits { get; }

	/// <summary>
	/// The token of the call. A parser stops with <see cref="OperationCanceledException"/> at its next statement once it
	/// is cancelled.
	/// </summary>
	public CancellationToken CancellationToken => Checkpoint.CancellationToken;

	/// <summary>The token and the deadline of the call, which a core parser checks once per statement.</summary>
	internal Checkpoint Checkpoint { get; }

	public IReadOnlyList<MermaidDiagnostic> Diagnostics => _diagnostics;

	/// <summary>The list <see cref="Diagnostics"/> reads, for a parser that takes a context of its own.</summary>
	internal List<MermaidDiagnostic> DiagnosticList => _diagnostics;

	public void Add(MermaidDiagnostic diagnostic) => _diagnostics.Add(diagnostic);

	/// <summary>Adds an error at a 1-based line and column.</summary>
	public void AddError(string message, int line, int column) =>
		_diagnostics.Add(new MermaidDiagnostic(DiagnosticSeverity.Error, message, line, column));
}
