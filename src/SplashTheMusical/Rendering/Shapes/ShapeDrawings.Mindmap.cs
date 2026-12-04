namespace SplashTheMusical.Rendering.Shapes;

// Upstream: packages/mermaid/src/rendering-util/rendering-elements/shapes/{defaultMindmapNode,mindmapCircle}.ts
internal static partial class ShapeDrawings
{
	/// <summary>The corner radius of the default mindmap node.</summary>
	private const double MindmapCorner = 5;

	/// <summary>
	/// <c>defaultMindmapNode</c>: a rect with rounded corners, square at the bottom in the neo look, around the label
	/// padded by four half paddings on each side and one above and below, and a line along its bottom. The path carries
	/// the node's DOM id and the class <c>node-bkg node-</c> with the node's <c>type</c>.
	/// </summary>
	public static ShapeGeometry DefaultMindmapNode(ShapeNode node)
	{
		var label = Measure(node, node.Width);
		var halfPadding = (node.Padding ?? 0) / 2;
		var w = label.Width + 8 * halfPadding;
		var h = label.Height + 2 * halfPadding;
		const double rd = MindmapCorner;
		const string indent = "\n    ";
		var path = node.IsNeo
			? $"M{N(-w / 2)} {N(h / 2 - rd)}{indent}v{N(-h + 2 * rd)}{indent}q0,-{N(rd)} {N(rd)},-{N(rd)}{indent}h{N(w - 2 * rd)}{indent}q{N(rd)},0 {N(rd)},{N(rd)}{indent}v{N(h - rd)}{indent}H{N(-w / 2)}{indent}Z"
			: $"M{N(-w / 2)} {N(h / 2 - rd)}{indent}v{N(-h + 2 * rd)}{indent}q0,-{N(rd)} {N(rd)},-{N(rd)}{indent}h{N(w - 2 * rd)}{indent}q{N(rd)},0 {N(rd)},{N(rd)}{indent}v{N(h - 2 * rd)}{indent}q0,{N(rd)} {N(-rd)},{N(rd)}{indent}h{N(-(w - 2 * rd))}{indent}q{N(-rd)},0 {N(-rd)},{N(-rd)}{indent}Z";
		var background = Path(path, "node-bkg node-" + (node.Type ?? "undefined")) with
		{
			Attributes = node.DomId is { Length: > 0 } id ? [new KeyValuePair<string, string>("id", id)] : null,
		};
		var line = new ShapeElement { Kind = ShapeElementKind.Line, Class = "node-line-", X = -w / 2, Y = h / 2, Width = w / 2, Height = h / 2 };
		return Finish([background, line], label, new ShapePoint(-label.Width / 2, -label.Height / 2), ShapeIntersect.Rect);
	}

	/// <summary><c>mindmapCircle</c>: <c>circle</c> with the node's whole padding as the space around the label.</summary>
	public static ShapeGeometry MindmapCircle(ShapeNode node)
	{
		var label = Measure(node, node.Width, ignoreMinWidth: true);
		var labelRadius = Math.Sqrt(label.Width * label.Width + label.Height * label.Height) / 2;
		var radius = node.IsNeo ? labelRadius + 16 : labelRadius + (node.Padding ?? 0);
		var element = node.IsHandDrawn ? Circle(0, 0, radius, rough: true) : Circle(0, 0, radius, LabelContainer);
		return Finish(element, label, LabelHelperTranslate(label, node.CenterLabel), ShapeIntersect.Circle(radius));
	}
}
