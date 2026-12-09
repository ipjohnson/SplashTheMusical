using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.Journey;

/// <summary>
/// The layout of a user journey: where <c>journeyRenderer.ts</c> and <c>svgDraw.js</c> put the legend, the sections,
/// the tasks with their faces and people, the title and the activity line, in drawing order.
/// </summary>
public sealed class JourneyLayout : DiagramLayout
{
	internal JourneyLayout(double width, double height, SvgViewBox viewBox, JourneyDrawing drawing)
		: base(width, height)
	{
		ViewBox = viewBox;
		Drawing = drawing;
	}

	internal JourneyDrawing Drawing { get; }

	/// <summary>The sections' names, each once, which number the sections an animation names.</summary>
	internal IReadOnlyList<string> Sections { get; set; } = [];
}

/// <summary>The parts of a user journey, each list in the order mermaid.js appends its elements.</summary>
/// <param name="MarkerId">The id of the activity line's arrowhead, <c>&lt;svg id&gt;-arrowhead</c>.</param>
/// <param name="Placement">The config's <c>textPlacement</c>, which says how the section and task labels are drawn.</param>
/// <param name="TaskFontSize">The <c>font-size</c> of a <see cref="JourneyTextPlacement.Tspan"/> label, the config's <c>taskFontSize</c>.</param>
/// <param name="TaskFontFamily">The <c>font-family</c> of a <see cref="JourneyTextPlacement.Tspan"/> label, the config's <c>taskFontFamily</c>.</param>
/// <param name="Parts">The sections and tasks, a section before the first task of each run of tasks in it.</param>
internal sealed record JourneyDrawing(
	string MarkerId,
	JourneyTextPlacement Placement,
	string? TaskFontSize,
	string? TaskFontFamily,
	IReadOnlyList<JourneyLegendEntry> Legend,
	IReadOnlyList<JourneyPart> Parts,
	JourneyTitle? Title,
	JourneyActivityLine ActivityLine);

/// <summary>How <c>_drawTextCandidateFunc</c> draws a label.</summary>
internal enum JourneyTextPlacement
{
	/// <summary><c>byFo</c>: HTML in a <c>foreignObject</c>, which STM draws as SVG text in the same box.</summary>
	ForeignObject,

	/// <summary><c>byTspan</c>: a centred text per line of <c>/&lt;br\s*\/?&gt;/gi</c>.</summary>
	Tspan,

	/// <summary><c>byText</c>, for <c>textPlacement: old</c>: one text five pixels below the middle.</summary>
	Text,
}

/// <summary>A person of the legend: <c>drawActorLegend</c>'s circle and the lines of the person's name.</summary>
internal sealed record JourneyLegendEntry(string Person, JourneyActor Circle, IReadOnlyList<JourneyLegendLine> Lines);

/// <summary>
/// A line of a legend entry: <c>drawText</c>'s <c>text.legend</c> at <see cref="X"/>, <see cref="Y"/>, whose tspan
/// starts at <see cref="TextX"/>.
/// </summary>
internal sealed record JourneyLegendLine(string Text, double X, double Y, double TextX, JourneyBox Box);

/// <summary>A circle of a person, in the legend or on a task, with the class <c>actor-&lt;position&gt;</c>.</summary>
/// <param name="Title">The person's name, which a task's circle holds as a <c>title</c>, or <c>null</c> in the legend.</param>
internal sealed record JourneyActor(double Cx, double Cy, int Position, string? Fill, string? Title);

/// <summary>A section's header or a task.</summary>
internal abstract record JourneyPart;

/// <summary><c>drawSection</c>: the header of a run of tasks in one section.</summary>
/// <param name="Name">The section's name as the db holds it.</param>
internal sealed record JourneySectionPart(string Name, JourneyRect Rect, JourneyLabel Label) : JourneyPart;

/// <summary><c>drawTask</c>: the dashed line down to the face, the face, the card, the people's circles and the label.</summary>
/// <param name="Section">The name of the section the task belongs to, as the db holds it.</param>
internal sealed record JourneyTaskPart(
	string Section,
	string Name,
	string LineId,
	double Center,
	double LineTop,
	double LineBottom,
	JourneyFace Face,
	JourneyRect Rect,
	IReadOnlyList<JourneyActor> People,
	JourneyLabel Label) : JourneyPart;

/// <summary>A rounded rect with its fill colour, when it is one the writer takes, and its classes.</summary>
internal sealed record JourneyRect(double X, double Y, double Width, double Height, string? Fill, string Class);

/// <summary>
/// <c>drawFace</c>: the face at <see cref="Cx"/>, <see cref="Cy"/>, which smiles above a score of 3 and is sad below
/// it. A score that is not a number, such as <c>2rem</c>, makes <see cref="Cy"/> NaN, which Chromium reads as 0 in each
/// coordinate it reaches.
/// </summary>
internal sealed record JourneyFace(double Cx, double Cy, JourneyMood Mood)
{
	/// <summary>The value Chromium draws for a coordinate: 0 for one that is not finite, which it cannot parse.</summary>
	public static double Drawn(double value) => double.IsFinite(value) ? value : 0;
}

internal enum JourneyMood
{
	Smile,
	Sad,
	Ambivalent,
}

/// <summary>
/// A label in the box <see cref="X"/>, <see cref="Y"/>, <see cref="Width"/>, <see cref="Height"/>, with the classes
/// <c>_setTextAttrs</c> gives it and the fill <c>byTspan</c> writes, and the lines STM draws.
/// </summary>
/// <param name="Text">The label as the db holds it.</param>
internal sealed record JourneyLabel(
	string Text,
	double X,
	double Y,
	double Width,
	double Height,
	string Class,
	string? Fill,
	IReadOnlyList<JourneyLabelLine> Lines);

/// <summary>
/// A line of a label. For <see cref="JourneyTextPlacement.ForeignObject"/> <see cref="Y"/> is the alphabetic baseline
/// of the HTML line. For <see cref="JourneyTextPlacement.Tspan"/> it is the text's middle and <see cref="Dy"/> the
/// tspan's shift. For <see cref="JourneyTextPlacement.Text"/> it is the text's <c>y</c>.
/// </summary>
internal readonly record struct JourneyLabelLine(string Text, double Y, double Dy);

/// <summary>The diagram's title, with the font size in pixels its <c>titleFontSize</c> resolves to.</summary>
internal sealed record JourneyTitle(string Text, double X, double Y, double FontSize, string? Fill, string? FontFamily, JourneyBox Box);

/// <summary>The line along the tasks, with the arrowhead at its end.</summary>
internal readonly record struct JourneyActivityLine(double X1, double Y, double X2);

/// <summary>A box in the SVG's user units.</summary>
internal readonly record struct JourneyBox(double X, double Y, double Width, double Height);
