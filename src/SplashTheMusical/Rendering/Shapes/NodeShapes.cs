namespace SplashTheMusical.Rendering.Shapes;

/// <summary>A node shape: the name of mermaid.js's drawing function for it, and the port of that function.</summary>
internal sealed class NodeShape
{
	private NodeShape(string handler)
	{
		Handler = handler;
	}

	/// <summary>The drawing function's name, the handler of <c>corpus/shapes.txt</c>, such as <c>squareRect</c>.</summary>
	public string Handler { get; }

	/// <summary>The shapes of <see cref="NodeShapes"/>, one per handler of <see cref="Draw"/>.</summary>
	internal static readonly NodeShape[] Known = BuildKnown();

	private static NodeShape[] BuildKnown() =>
	[
		new("anchor"),
		new("bang"),
		new("bowTieRect"),
		new("browser"),
		new("bucket"),
		new("card"),
		new("choice"),
		new("circle"),
		new("cloud"),
		new("collapsedGroup"),
		new("consoleWindow"),
		new("crossedCircle"),
		new("curlyBraceLeft"),
		new("curlyBraceRight"),
		new("curlyBraces"),
		new("curvedTrapezoid"),
		new("cylinder"),
		new("datastore"),
		new("defaultMindmapNode"),
		new("dividedRectangle"),
		new("doublecircle"),
		new("filledCircle"),
		new("flippedTriangle"),
		new("folder"),
		new("forkJoin"),
		new("halfRoundedRectangle"),
		new("hexagon"),
		new("hourglass"),
		new("icon"),
		new("iconCircle"),
		new("iconRounded"),
		new("iconSquare"),
		new("imageSquare"),
		new("inv_trapezoid"),
		new("lean_left"),
		new("lean_right"),
		new("lightningBolt"),
		new("linedCylinder"),
		new("linedWaveEdgedRect"),
		new("mindmapCircle"),
		new("multiRect"),
		new("multiWaveEdgedRectangle"),
		new("note"),
		new("person"),
		new("question"),
		new("rect_left_inv_arrow"),
		new("roundedRect"),
		new("shadedProcess"),
		new("slopedRect"),
		new("squareRect"),
		new("stadium"),
		new("stateEnd"),
		new("stateStart"),
		new("subroutine"),
		new("taggedRect"),
		new("taggedWaveEdgedRectangle"),
		new("text"),
		new("tiltedCylinder"),
		new("trapezoid"),
		new("trapezoidalPentagon"),
		new("triangle"),
		new("waveEdgedRectangle"),
		new("waveRectangle"),
		new("windowPane"),
	];

	public ShapeGeometry Draw(ShapeNode node) => Handler switch
	{
		"anchor" => ShapeDrawings.Anchor(node),
		"bang" => ShapeDrawings.Bang(node),
		"bowTieRect" => ShapeDrawings.BowTieRect(node),
		"browser" => ShapeDrawings.Browser(node),
		"bucket" => ShapeDrawings.Bucket(node),
		"card" => ShapeDrawings.Card(node),
		"choice" => ShapeDrawings.Choice(node),
		"circle" => ShapeDrawings.Circle(node),
		"cloud" => ShapeDrawings.Cloud(node),
		"collapsedGroup" => ShapeDrawings.CollapsedGroup(node),
		"consoleWindow" => ShapeDrawings.ConsoleWindow(node),
		"crossedCircle" => ShapeDrawings.CrossedCircle(node),
		"curlyBraceLeft" => ShapeDrawings.CurlyBraceLeft(node),
		"curlyBraceRight" => ShapeDrawings.CurlyBraceRight(node),
		"curlyBraces" => ShapeDrawings.CurlyBraces(node),
		"curvedTrapezoid" => ShapeDrawings.CurvedTrapezoid(node),
		"cylinder" => ShapeDrawings.Cylinder(node),
		"datastore" => ShapeDrawings.Datastore(node),
		"defaultMindmapNode" => ShapeDrawings.DefaultMindmapNode(node),
		"dividedRectangle" => ShapeDrawings.DividedRectangle(node),
		"doublecircle" => ShapeDrawings.DoubleCircle(node),
		"filledCircle" => ShapeDrawings.FilledCircle(node),
		"flippedTriangle" => ShapeDrawings.FlippedTriangle(node),
		"folder" => ShapeDrawings.Folder(node),
		"forkJoin" => ShapeDrawings.ForkJoin(node),
		"halfRoundedRectangle" => ShapeDrawings.HalfRoundedRectangle(node),
		"hexagon" => ShapeDrawings.Hexagon(node),
		"hourglass" => ShapeDrawings.Hourglass(node),
		"icon" => ShapeDrawings.Icon(node),
		"iconCircle" => ShapeDrawings.IconCircle(node),
		"iconRounded" => ShapeDrawings.IconRounded(node),
		"iconSquare" => ShapeDrawings.IconSquare(node),
		"imageSquare" => ShapeDrawings.ImageSquare(node),
		"inv_trapezoid" => ShapeDrawings.InvTrapezoid(node),
		"lean_left" => ShapeDrawings.LeanLeft(node),
		"lean_right" => ShapeDrawings.LeanRight(node),
		"lightningBolt" => ShapeDrawings.LightningBolt(node),
		"linedCylinder" => ShapeDrawings.LinedCylinder(node),
		"linedWaveEdgedRect" => ShapeDrawings.LinedWaveEdgedRect(node),
		"mindmapCircle" => ShapeDrawings.MindmapCircle(node),
		"multiRect" => ShapeDrawings.MultiRect(node),
		"multiWaveEdgedRectangle" => ShapeDrawings.MultiWaveEdgedRectangle(node),
		"note" => ShapeDrawings.Note(node),
		"person" => ShapeDrawings.Person(node),
		"question" => ShapeDrawings.Question(node),
		"rect_left_inv_arrow" => ShapeDrawings.RectLeftInvArrow(node),
		"roundedRect" => ShapeDrawings.RoundedRect(node),
		"shadedProcess" => ShapeDrawings.ShadedProcess(node),
		"slopedRect" => ShapeDrawings.SlopedRect(node),
		"squareRect" => ShapeDrawings.SquareRect(node),
		"stadium" => ShapeDrawings.Stadium(node),
		"stateEnd" => ShapeDrawings.StateEnd(node),
		"stateStart" => ShapeDrawings.StateStart(node),
		"subroutine" => ShapeDrawings.Subroutine(node),
		"taggedRect" => ShapeDrawings.TaggedRect(node),
		"taggedWaveEdgedRectangle" => ShapeDrawings.TaggedWaveEdgedRectangle(node),
		"text" => ShapeDrawings.Text(node),
		"tiltedCylinder" => ShapeDrawings.TiltedCylinder(node),
		"trapezoid" => ShapeDrawings.Trapezoid(node),
		"trapezoidalPentagon" => ShapeDrawings.TrapezoidalPentagon(node),
		"triangle" => ShapeDrawings.Triangle(node),
		"waveEdgedRectangle" => ShapeDrawings.WaveEdgedRectangle(node),
		"waveRectangle" => ShapeDrawings.WaveRectangle(node),
		"windowPane" => ShapeDrawings.WindowPane(node),
		_ => throw new InvalidOperationException($"No drawing function is named {Handler}."),
	};
}

/// <summary>
/// The node shapes of mermaid.js 12.3.0's <c>shapes</c> map in <c>rendering-elements/shapes.ts</c>: every shape of
/// its shape table, the undocumented <c>anchor</c>, <c>choice</c> and <c>note</c> that flowcharts can name, and the icon
/// and image shapes of a flowchart's <c>icon</c> and <c>img</c> nodes. The other undocumented shapes belong to other
/// diagram types.
/// </summary>
internal static class NodeShapes
{
	public static IReadOnlyList<NodeShape> All => NodeShape.Known;

	/// <summary>The shape drawn by the function named <paramref name="handler"/>, or null when the library has none.</summary>
	public static NodeShape? ForHandler(ReadOnlySpan<char> handler)
	{
		foreach (var shape in NodeShape.Known)
		{
			if (handler.SequenceEqual(shape.Handler))
			{
				return shape;
			}
		}

		return null;
	}

	/// <summary>
	/// The shape a node's shape name draws: a short name, a name, an alias or a handler, as the <c>key</c> lines of
	/// <c>corpus/shapes.txt</c> map them. <c>insertNode</c> draws <c>rect</c> as <c>roundedRect</c> when the node has
	/// <c>rx</c> and <c>ry</c>, which the caller decides.
	/// </summary>
	public static NodeShape? Find(ReadOnlySpan<char> name) => Handler(name) is { } handler ? ForHandler(handler) : null;

	/// <summary>The handler of a key of mermaid.js's <c>shapes</c> map, or null for a name that is not one.</summary>
	public static string? Handler(ReadOnlySpan<char> name) => name switch
	{
		"anchor" => "anchor",
		"bang" => "bang",
		"bow-rect" or "bow-tie-rectangle" or "stored-data" => "bowTieRect",
		"browser" => "browser",
		"bucket" => "bucket",
		"card" or "notch-rect" or "notched-rectangle" => "card",
		"choice" => "choice",
		"circ" or "circle" => "circle",
		"cloud" => "cloud",
		"console" => "consoleWindow",
		"cross-circ" or "crossed-circle" or "summary" => "crossedCircle",
		"brace" or "brace-l" or "comment" => "curlyBraceLeft",
		"brace-r" => "curlyBraceRight",
		"braces" => "curlyBraces",
		"curv-trap" or "curved-trapezoid" or "display" => "curvedTrapezoid",
		"cyl" or "cylinder" or "database" or "db" => "cylinder",
		"data-store" or "datastore" => "datastore",
		"div-proc" or "div-rect" or "divided-process" or "divided-rectangle" => "dividedRectangle",
		"dbl-circ" or "double-circle" or "doublecircle" => "doublecircle",
		"f-circ" or "filled-circle" or "junction" => "filledCircle",
		"flip-tri" or "flipped-triangle" or "manual-file" => "flippedTriangle",
		"directory" or "folder" => "folder",
		"fork" or "forkJoin" or "join" => "forkJoin",
		"delay" or "half-rounded-rectangle" => "halfRoundedRectangle",
		"hex" or "hexagon" or "prepare" => "hexagon",
		"collate" or "hourglass" => "hourglass",
		"inv-trapezoid" or "inv_trapezoid" or "manual" or "trap-t" or "trapezoid-top" => "inv_trapezoid",
		"lean-l" or "lean-left" or "lean_left" or "out-in" => "lean_left",
		"in-out" or "lean-r" or "lean-right" or "lean_right" => "lean_right",
		"bolt" or "com-link" or "lightning-bolt" => "lightningBolt",
		"disk" or "lin-cyl" or "lined-cylinder" => "linedCylinder",
		"lin-doc" or "lined-document" => "linedWaveEdgedRect",
		"processes" or "procs" or "st-rect" or "stacked-rectangle" => "multiRect",
		"docs" or "documents" or "st-doc" or "stacked-document" => "multiWaveEdgedRectangle",
		"note" => "note",
		"person" => "person",
		"decision" or "diam" or "diamond" or "question" => "question",
		"odd" or "rect_left_inv_arrow" => "rect_left_inv_arrow",
		"event" or "rounded" or "roundedRect" => "roundedRect",
		"lin-proc" or "lin-rect" or "lined-process" or "lined-rectangle" or "shaded-process" => "shadedProcess",
		"manual-input" or "sl-rect" or "sloped-rectangle" => "slopedRect",
		"proc" or "process" or "rect" or "rectangle" or "squareRect" => "squareRect",
		"pill" or "stadium" or "terminal" => "stadium",
		"fr-circ" or "framed-circle" or "stateEnd" or "stop" => "stateEnd",
		"sm-circ" or "small-circle" or "start" or "stateStart" => "stateStart",
		"fr-rect" or "framed-rectangle" or "subproc" or "subprocess" or "subroutine" => "subroutine",
		"tag-proc" or "tag-rect" or "tagged-process" or "tagged-rectangle" => "taggedRect",
		"tag-doc" or "tagged-document" => "taggedWaveEdgedRectangle",
		"text" => "text",
		"das" or "h-cyl" or "horizontal-cylinder" => "tiltedCylinder",
		"priority" or "trap-b" or "trapezoid" or "trapezoid-bottom" => "trapezoid",
		"loop-limit" or "notch-pent" or "notched-pentagon" => "trapezoidalPentagon",
		"extract" or "tri" or "triangle" => "triangle",
		"doc" or "document" => "waveEdgedRectangle",
		"flag" or "paper-tape" => "waveRectangle",
		"internal-storage" or "win-pane" or "window-pane" => "windowPane",
		"block_arrow" => "block_arrow",
		"bpmn-activity" => "bpmnActivity",
		"bpmn-annotation" => "bpmnAnnotation",
		"bpmn-boundary" => "bpmnBoundary",
		"bpmn-data" => "bpmnDataObject",
		"bpmn-data-store" => "bpmnDataStore",
		"bpmn-end" => "bpmnEnd",
		"bpmn-gateway" => "bpmnGateway",
		"bpmn-intermediate" => "bpmnIntermediate",
		"bpmn-start" => "bpmnStart",
		"classBox" or "collapsedGroup" or "composite" or "defaultMindmapNode" or "erBox" or "icon" or "iconCircle"
			or "iconRounded" or "iconSquare" or "imageSquare" or "kanbanItem" or "labelRect" or "mindmapCircle"
			or "rectWithTitle" or "requirementBox" or "state" or "usecaseActor" or "usecaseActorAwesome"
			or "usecaseActorHollow" or "usecaseActorIcon" or "usecaseBusiness" or "usecaseEllipse" or "usecaseJsonTable" => name.ToString(),
		_ => null,
	};
}
