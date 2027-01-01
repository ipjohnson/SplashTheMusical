using SplashTheMusical.Rendering;

namespace SplashTheMusical.Looks;

/// <summary>
/// A look described by its colours, its shapes and its effects, which <see cref="ToLook"/> makes into an
/// <see cref="IDiagramLook"/> a <see cref="Mermaid"/> takes. A host describes its own look with it and writes no theme
/// variable or CSS. Each of <see cref="StmLook.All"/> is made from one, which <see cref="StmLook.Design"/> gives, so a
/// host can start from one of them with a <c>with</c> expression.
/// </summary>
/// <remarks>
/// The look's theme has the look's name and is mermaid's <c>base</c> theme with every colour of
/// <see cref="Palette"/>. Its config defaults name that theme, mermaid's <c>classic</c> look and the spacing of
/// <see cref="LookShape.Spacing"/>. It colours the classes <c>idle</c>, <c>active</c>, <c>done</c> and
/// <c>blocked</c>, and turns on <see cref="LookOptions.OpaqueEdgeLabels"/>, <see cref="LookOptions.SeparateEdgeLabels"/>,
/// <see cref="LookOptions.CompactOutput"/> and the <see cref="LookOptions.EnhancedTypes"/> of <see cref="StmDefaultLook"/>.
/// </remarks>
/// <param name="Name">The look's name, which <see cref="MermaidOptions.Look"/> gives and its theme answers to.</param>
/// <param name="Palette">The look's colours.</param>
/// <param name="Shape">The look's stroke widths, corners and spacing.</param>
public sealed record LookDesign(string Name, LookPalette Palette, LookShape Shape)
{
	/// <summary>Whether <see cref="LookPalette.Background"/> is dark, which mermaid's <c>darkMode</c> theme variable says.</summary>
	public bool Dark { get; init; }

	/// <summary><see cref="LookOptions.Shadow"/>. Default: <c>null</c>, no shadow.</summary>
	public LookShadow? Shadow { get; init; }

	/// <summary><see cref="LookOptions.Sheen"/>. Default: <c>null</c>, a flat fill.</summary>
	public LookSheen? Sheen { get; init; }

	/// <summary>The look this design describes.</summary>
	/// <exception cref="ArgumentException">
	/// <see cref="Name"/> is empty, a colour of <see cref="Palette"/> is not one a theme variable of a site config could
	/// hold or is not opaque, or a value of <see cref="Shape"/> is out of range.
	/// </exception>
	public StmLook ToLook() => new(this);
}

/// <summary>
/// The stroke widths, corner radii and spacing of a <see cref="LookDesign"/>.
/// </summary>
/// <param name="StrokeWidth">The width of a node's outline and of an edge, the theme's <c>strokeWidth</c>.</param>
/// <param name="GroupStrokeWidth">The width of a group's frame.</param>
/// <param name="GroupDash">The <c>stroke-dasharray</c> of a group's frame, such as <c>5 3</c>, or <c>null</c> for a solid frame.</param>
/// <param name="CornerRadius">The radius of a square outline, <see cref="LookOptions.CornerRadius"/>.</param>
/// <param name="RoundRadius">The radius of a shape mermaid.js rounds, such as <c>(rounded)</c>, the theme's <c>radius</c>.</param>
/// <param name="Spacing">
/// A factor on mermaid.js's spacing between a graph's nodes and ranks, a sequence diagram's participants and a block
/// diagram's blocks, and <see cref="LookOptions.LayeredSpacing"/>.
/// </param>
public sealed record LookShape(
	double StrokeWidth,
	double GroupStrokeWidth,
	string? GroupDash,
	double CornerRadius,
	double RoundRadius,
	double Spacing);

/// <summary>A fill and an outline colour.</summary>
public readonly record struct LookPaint(string Fill, string Stroke);

/// <summary>
/// The colours of a <see cref="LookDesign"/>. Each is a CSS colour khroma reads, such as <c>#1e293b</c>, at full
/// opacity. STM's own looks choose text colours for a contrast of at least 4.5 to 1 with the fills they are drawn on,
/// which WCAG AA asks of body text, and a host's palette should too.
/// </summary>
public sealed record LookPalette
{
	/// <summary>What the diagram is drawn on, and the box behind an edge label. STM draws no background, so the host paints it.</summary>
	public required string Background { get; init; }

	/// <summary>A node, a participant and a state.</summary>
	public required LookPaint Node { get; init; }

	/// <summary>The text of a node, a participant and a state.</summary>
	public required string NodeText { get; init; }

	/// <summary>The text of an edge label and a message, and other text on <see cref="Background"/>.</summary>
	public required string Text { get; init; }

	/// <summary>Edges, message lines and arrowheads.</summary>
	public required string Line { get; init; }

	/// <summary>A group, a composite state and a sequence diagram's loop label.</summary>
	public required LookPaint Group { get; init; }

	/// <summary>The title of a group, drawn on <see cref="Group"/>'s fill.</summary>
	public required string GroupTitle { get; init; }

	public required LookPaint Note { get; init; }

	public required string NoteText { get; init; }

	/// <summary>A sequence diagram's lifelines.</summary>
	public required string Lifeline { get; init; }

	/// <summary>A sequence diagram's activation boxes.</summary>
	public required string Activation { get; init; }

	/// <summary>The even rows of an ER entity's attributes. The odd rows are <see cref="Node"/>'s fill.</summary>
	public required string RowEven { get; init; }

	/// <summary>The class <c>idle</c>, drawn with a thin outline.</summary>
	public required LookPaint Idle { get; init; }

	/// <summary>The class <c>active</c>, drawn with a heavy outline and <see cref="LookShadow.ActiveColor"/>'s glow.</summary>
	public required LookPaint Active { get; init; }

	/// <summary>The class <c>done</c>.</summary>
	public required LookPaint Done { get; init; }

	/// <summary>The class <c>blocked</c>, drawn with a dashed outline.</summary>
	public required LookPaint Blocked { get; init; }

	/// <summary>Every colour, by the name of its property.</summary>
	internal List<(string Name, string Color)> Colors()
	{
		List<(string Name, string Color)> colors = [(nameof(Background), Background)];
		foreach (var (name, paint) in new[] { (nameof(Node), Node), (nameof(Group), Group), (nameof(Note), Note), (nameof(Idle), Idle), (nameof(Active), Active), (nameof(Done), Done), (nameof(Blocked), Blocked) })
		{
			colors.Add((name + "." + nameof(LookPaint.Fill), paint.Fill));
			colors.Add((name + "." + nameof(LookPaint.Stroke), paint.Stroke));
		}

		colors.Add((nameof(NodeText), NodeText));
		colors.Add((nameof(Text), Text));
		colors.Add((nameof(Line), Line));
		colors.Add((nameof(GroupTitle), GroupTitle));
		colors.Add((nameof(NoteText), NoteText));
		colors.Add((nameof(Lifeline), Lifeline));
		colors.Add((nameof(Activation), Activation));
		colors.Add((nameof(RowEven), RowEven));
		return colors;
	}
}

/// <summary>The checks of a look's values, which throw <see cref="ArgumentException"/> on a value STM cannot draw.</summary>
internal static class LookChecks
{
	/// <summary>
	/// A colour a theme variable of a site config could hold, at full opacity, which SVG's paint attributes also take.
	/// </summary>
	public static string Color(string? value, string parameter)
	{
		ArgumentNullException.ThrowIfNull(value, parameter);
		SchemeColor.Parse(value, parameter);
		if (!SvgValues.IsAllowedPaint(value))
		{
			throw new ArgumentException($"The {parameter} colour '{value}' is not a colour STM reads.", parameter);
		}

		return value;
	}

	public static double Opacity(double value, string parameter) =>
		value is >= 0 and <= 1 ? value : throw new ArgumentOutOfRangeException(parameter, value, "An opacity is from 0 to 1.");

	public static double Length(double value, string parameter) =>
		double.IsFinite(value) && value >= 0 ? value : throw new ArgumentOutOfRangeException(parameter, value, "A length is finite and not negative.");

	public static double Offset(double value, string parameter) =>
		double.IsFinite(value) ? value : throw new ArgumentOutOfRangeException(parameter, value, "An offset is finite.");
}
