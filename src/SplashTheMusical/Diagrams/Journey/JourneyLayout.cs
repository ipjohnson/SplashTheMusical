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

	/// <summary>A journey in the enhanced layout, whose <see cref="Drawing"/> is empty.</summary>
	/// <param name="height">The height of the root element, or <c>null</c> to leave it to the browser.</param>
	internal JourneyLayout(double width, double? height, SvgViewBox viewBox, JourneyCurveDrawing enhanced)
		: base(width, height)
	{
		ViewBox = viewBox;
		Drawing = new JourneyDrawing("", JourneyTextPlacement.ForeignObject, null, null, [], [], null, default);
		Enhanced = enhanced;
	}

	internal JourneyDrawing Drawing { get; }

	/// <summary>The journey in the enhanced layout, or <c>null</c> in mermaid.js's.</summary>
	internal JourneyCurveDrawing? Enhanced { get; }

	/// <summary>The sections' names, each once, which number the sections an animation names.</summary>
	internal IReadOnlyList<string> Sections { get; set; } = [];
}

/// <summary>The parts of a user journey, each list in the order mermaid.js appends its elements.</summary>
internal sealed class JourneyDrawing(
	string markerId,
	JourneyTextPlacement placement,
	string? taskFontSize,
	string? taskFontFamily,
	IReadOnlyList<JourneyLegendEntry> legend,
	IReadOnlyList<IJourneyPart> parts,
	JourneyTitle? title,
	JourneyActivityLine activityLine)
{
	/// <summary>The id of the activity line's arrowhead, <c>&lt;svg id&gt;-arrowhead</c>.</summary>
	public string MarkerId { get; } = markerId;

	/// <summary>The config's <c>textPlacement</c>, which says how the section and task labels are drawn.</summary>
	public JourneyTextPlacement Placement { get; } = placement;

	/// <summary>The <c>font-size</c> of a <see cref="JourneyTextPlacement.Tspan"/> label, the config's <c>taskFontSize</c>.</summary>
	public string? TaskFontSize { get; } = taskFontSize;

	/// <summary>The <c>font-family</c> of a <see cref="JourneyTextPlacement.Tspan"/> label, the config's <c>taskFontFamily</c>.</summary>
	public string? TaskFontFamily { get; } = taskFontFamily;

	public IReadOnlyList<JourneyLegendEntry> Legend { get; } = legend;

	/// <summary>The sections and tasks, a section before the first task of each run of tasks in it.</summary>
	public IReadOnlyList<IJourneyPart> Parts { get; } = parts;

	public JourneyTitle? Title { get; } = title;

	public JourneyActivityLine ActivityLine { get; } = activityLine;
}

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
internal sealed class JourneyLegendEntry(string person, JourneyActor circle, IReadOnlyList<JourneyLegendLine> lines)
{
	public string Person { get; } = person;

	public JourneyActor Circle { get; } = circle;

	public IReadOnlyList<JourneyLegendLine> Lines { get; } = lines;
}

/// <summary>
/// A line of a legend entry: <c>drawText</c>'s <c>text.legend</c> at <see cref="X"/>, <see cref="Y"/>, whose tspan
/// starts at <see cref="TextX"/>.
/// </summary>
internal sealed class JourneyLegendLine(string text, double x, double y, double textX, JourneyBox box)
{
	public string Text { get; } = text;

	public double X { get; } = x;

	public double Y { get; } = y;

	public double TextX { get; } = textX;

	public JourneyBox Box { get; } = box;
}

/// <summary>A circle of a person, in the legend or on a task, with the class <c>actor-&lt;position&gt;</c>.</summary>
internal sealed class JourneyActor(double cx, double cy, int position, string? fill, string? title)
{
	public double Cx { get; } = cx;

	public double Cy { get; } = cy;

	public int Position { get; } = position;

	public string? Fill { get; } = fill;

	/// <summary>The person's name, which a task's circle holds as a <c>title</c>, or <c>null</c> in the legend.</summary>
	public string? Title { get; } = title;
}

/// <summary>A section's header or a task.</summary>
internal interface IJourneyPart;

/// <summary><c>drawSection</c>: the header of a run of tasks in one section.</summary>
internal sealed class JourneySectionPart(string name, JourneyRect rect, JourneyLabel label) : IJourneyPart
{
	/// <summary>The section's name as the db holds it.</summary>
	public string Name { get; } = name;

	public JourneyRect Rect { get; } = rect;

	public JourneyLabel Label { get; } = label;
}

/// <summary><c>drawTask</c>: the dashed line down to the face, the face, the card, the people's circles and the label.</summary>
internal sealed class JourneyTaskPart(
	string section,
	string name,
	string lineId,
	double center,
	double lineTop,
	double lineBottom,
	JourneyFace face,
	JourneyRect rect,
	IReadOnlyList<JourneyActor> people,
	JourneyLabel label) : IJourneyPart
{
	/// <summary>The name of the section the task belongs to, as the db holds it.</summary>
	public string Section { get; } = section;

	public string Name { get; } = name;

	public string LineId { get; } = lineId;

	public double Center { get; } = center;

	public double LineTop { get; } = lineTop;

	public double LineBottom { get; } = lineBottom;

	public JourneyFace Face { get; } = face;

	public JourneyRect Rect { get; } = rect;

	public IReadOnlyList<JourneyActor> People { get; } = people;

	public JourneyLabel Label { get; } = label;
}

/// <summary>A rounded rect with its fill colour, when it is one the writer takes, and its classes.</summary>
internal sealed class JourneyRect(double x, double y, double width, double height, string? fill, string @class)
{
	public double X { get; } = x;

	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;

	public string? Fill { get; } = fill;

	public string Class { get; } = @class;
}

/// <summary>
/// <c>drawFace</c>: the face at <see cref="Cx"/>, <see cref="Cy"/>, which smiles above a score of 3 and is sad below
/// it. A score that is not a number, such as <c>2rem</c>, makes <see cref="Cy"/> NaN, which Chromium reads as 0 in each
/// coordinate it reaches.
/// </summary>
internal sealed class JourneyFace(double cx, double cy, JourneyMood mood)
{
	public double Cx { get; } = cx;

	public double Cy { get; } = cy;

	public JourneyMood Mood { get; } = mood;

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
internal sealed class JourneyLabel(
	string text,
	double x,
	double y,
	double width,
	double height,
	string @class,
	string? fill,
	IReadOnlyList<JourneyLabelLine> lines)
{
	/// <summary>The label as the db holds it.</summary>
	public string Text { get; } = text;

	public double X { get; } = x;

	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;

	public string Class { get; } = @class;

	public string? Fill { get; } = fill;

	public IReadOnlyList<JourneyLabelLine> Lines { get; } = lines;
}

/// <summary>
/// A line of a label. For <see cref="JourneyTextPlacement.ForeignObject"/> <see cref="Y"/> is the alphabetic baseline
/// of the HTML line. For <see cref="JourneyTextPlacement.Tspan"/> it is the text's middle and <see cref="Dy"/> the
/// tspan's shift. For <see cref="JourneyTextPlacement.Text"/> it is the text's <c>y</c>.
/// </summary>
internal readonly struct JourneyLabelLine(string text, double y, double dy)
{
	public string Text { get; } = text;

	public double Y { get; } = y;

	public double Dy { get; } = dy;
}

/// <summary>The diagram's title, with the font size in pixels its <c>titleFontSize</c> resolves to.</summary>
internal sealed class JourneyTitle(string text, double x, double y, double fontSize, string? fill, string? fontFamily, JourneyBox box)
{
	public string Text { get; } = text;

	public double X { get; } = x;

	public double Y { get; } = y;

	public double FontSize { get; } = fontSize;

	public string? Fill { get; } = fill;

	public string? FontFamily { get; } = fontFamily;

	public JourneyBox Box { get; } = box;
}

/// <summary>The line along the tasks, with the arrowhead at its end.</summary>
internal readonly struct JourneyActivityLine(double x1, double y, double x2)
{
	public double X1 { get; } = x1;

	public double Y { get; } = y;

	public double X2 { get; } = x2;
}

/// <summary>A box in the SVG's user units.</summary>
internal readonly struct JourneyBox(double x, double y, double width, double height)
{
	public double X { get; } = x;

	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;
}
