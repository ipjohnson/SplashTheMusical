namespace SplashTheMusical.Looks;

/// <summary>
/// The shapes of a family of <see cref="StmLook"/>s, which its light and dark looks share: stroke weights, corner radii
/// and spacing.
/// </summary>
/// <param name="StrokeWidth">The width of a node's outline and of an edge, the theme's <c>strokeWidth</c>.</param>
/// <param name="GroupStrokeWidth">The width of a group's frame.</param>
/// <param name="GroupDash">The <c>stroke-dasharray</c> of a group's frame, or <c>null</c> for a solid frame.</param>
/// <param name="CornerRadius">The radius of a square outline, <see cref="LookOptions.CornerRadius"/>.</param>
/// <param name="RoundRadius">The radius of a shape mermaid.js rounds, such as <c>(rounded)</c>, the theme's <c>radius</c>.</param>
/// <param name="Spacing">
/// A factor on mermaid.js's spacing between a graph's nodes and ranks, a sequence diagram's participants and a block
/// diagram's blocks.
/// </param>
internal sealed record StmLookShape(
	double StrokeWidth,
	double GroupStrokeWidth,
	string? GroupDash,
	double CornerRadius,
	double RoundRadius,
	double Spacing);

/// <summary>A fill and an outline colour, as hex.</summary>
internal readonly record struct StmPaint(string Fill, string Stroke);

/// <summary>
/// The colours of one <see cref="StmLook"/>, as hex. Text colours are chosen for a contrast of at least 4.5 to 1 with
/// the fills they are drawn on, which WCAG AA asks of body text.
/// </summary>
internal sealed record StmLookPalette
{
	public required bool Dark { get; init; }

	/// <summary>What the diagram is drawn on, and the box behind an edge label.</summary>
	public required string Background { get; init; }

	public required StmPaint Node { get; init; }

	/// <summary>The text of a node, a participant and a state.</summary>
	public required string NodeText { get; init; }

	/// <summary>The text of an edge label and a message, and other text on <see cref="Background"/>.</summary>
	public required string Text { get; init; }

	/// <summary>Edges, message lines and arrowheads.</summary>
	public required string Line { get; init; }

	/// <summary>A group, a composite state and a sequence diagram's loop label.</summary>
	public required StmPaint Group { get; init; }

	/// <summary>The title of a group, drawn on <see cref="Group"/>'s fill.</summary>
	public required string GroupTitle { get; init; }

	public required StmPaint Note { get; init; }

	public required string NoteText { get; init; }

	/// <summary>A sequence diagram's lifelines.</summary>
	public required string Lifeline { get; init; }

	/// <summary>A sequence diagram's activation boxes.</summary>
	public required string Activation { get; init; }

	/// <summary>The even rows of an ER entity's attributes. The odd rows are <see cref="Node"/>'s fill.</summary>
	public required string RowEven { get; init; }

	public required StmPaint Idle { get; init; }

	public required StmPaint Active { get; init; }

	public required StmPaint Done { get; init; }

	public required StmPaint Blocked { get; init; }
}
