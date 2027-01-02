// Upstream: packages/mermaid/src/rendering-util/rendering-elements/shapes/classBox.ts
// Upstream: packages/mermaid/src/diagrams/class/shapeUtil.ts
using SplashTheMusical.Diagrams.Flowchart;
using SplashTheMusical.Layout.Rough;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Diagrams.Class;

/// <summary>
/// What <c>classBox</c> draws for a class: its first annotation, its name, and its members and methods, each with the
/// style of its classifier.
/// </summary>
internal sealed class ClassBoxContent(
	string? annotation,
	string label,
	IReadOnlyList<ClassBoxLine> members,
	IReadOnlyList<ClassBoxLine> methods,
	double padding,
	bool hideEmptyMembersBox,
	bool useGradient)
{
	public string? Annotation { get; } = annotation;

	public string Label { get; } = label;

	public IReadOnlyList<ClassBoxLine> Members { get; } = members;

	public IReadOnlyList<ClassBoxLine> Methods { get; } = methods;

	/// <summary><c>class.padding</c>, or 12.</summary>
	public double Padding { get; } = padding;

	/// <summary><c>class.hideEmptyMembersBox</c>.</summary>
	public bool HideEmptyMembersBox { get; } = hideEmptyMembersBox;

	public bool UseGradient { get; } = useGradient;
}

/// <summary>
/// A member or method line: its text, and whether its classifier makes it italic, as an abstract one is, or underlines
/// it, as a static one is.
/// </summary>
internal readonly struct ClassBoxLine(string text, bool italic, bool underline = false)
{
	public string Text { get; } = text;

	public bool Italic { get; } = italic;

	public bool Underline { get; } = underline;
}

/// <summary>
/// <c>classBox</c> with <c>textHelper</c>: the annotation, the bold name and the members and methods, each through
/// <c>addText</c>, which does not wrap, stacked in groups whose boxes place the frame and its two dividers.
/// </summary>
internal static class ClassBox
{
	// The groups of the members and of the methods among the label groups of a class.
	private const int MemberGroup = 2;
	private const int MethodGroup = 3;

	/// <summary>
	/// The place of a numbered mark at a member of the class, or <c>null</c> when the drawing has no such member.
	/// </summary>
	/// <param name="index">The index of the member among the members and then the methods.</param>
	public static MarkPlace? RowOf(FlowchartDrawing drawing, string id, int index) =>
		FlowchartMarks.OfRow(drawing, id, MemberGroup, index) ?? FlowchartMarks.OfRow(drawing, id, MethodGroup, index - FlowchartMarks.RowsOf(drawing, id, MemberGroup));

	public static void Measure(FlowchartMeasure measure, FlowNode node, ClassBoxContent content)
	{
		var html = measure.NodeHtmlLabels;
		var padding = content.Padding;
		var gap = padding;
		var textPadding = html ? 0 : 3;
		var members = content.Members.Count;
		var methods = content.Methods.Count;
		var empty = members == 0 && methods == 0;

		// textHelper: each group's texts in the group's own space.
		var annotation = new TextGroup();
		if (content.Annotation is { } annotationText)
		{
			annotation.Add(Text(measure, $"«{annotationText}»", false, false), 0);
		}

		var label = new TextGroup();
		label.Add(Text(measure, content.Label, true, false), 0);

		var memberGroup = new TextGroup();
		var yOffset = 0.0;
		foreach (var member in content.Members)
		{
			yOffset += memberGroup.Add(Text(measure, member.Text, false, member.Italic, member.Underline), yOffset) + textPadding;
		}

		var membersHeight = memberGroup.Bounds.IsEmpty || memberGroup.Bounds.Height <= 0 ? gap / 2 : memberGroup.Bounds.Height;

		var methodGroup = new TextGroup();
		var methodsOffset = 0.0;
		foreach (var method in content.Methods)
		{
			methodsOffset += methodGroup.Add(Text(measure, method.Text, false, method.Italic, method.Underline), methodsOffset) + textPadding;
		}

		var annotationHeight = annotation.Height;
		var labelHeight = label.Height;
		var helperOffsets = new (TextGroup Group, double X, double Y)[]
		{
			(annotation, -annotation.Width / 2, 0),
			(label, -label.Width / 2, annotationHeight),
			(memberGroup, 0, annotationHeight + labelHeight + (gap * 2)),
			(methodGroup, 0, annotationHeight + labelHeight + (membersHeight != 0 ? membersHeight + (gap * 4) : gap * 2)),
		};
		var bbox = ShapeBounds.None;
		foreach (var (group, x, y) in helperOffsets)
		{
			if (!group.Bounds.IsEmpty)
			{
				bbox = bbox.Union(group.Bounds.Offset(new ShapePoint(x, y)));
			}
		}

		var bboxWidth = bbox.IsEmpty ? 0 : bbox.Width;
		var bboxHeight = bbox.IsEmpty ? 0 : bbox.Height;

		// classBox.
		var renderExtraBox = empty && !content.HideEmptyMembersBox;
		var w = bboxWidth;
		var h = bboxHeight;
		if (empty)
		{
			h += gap;
		}
		else if (members > 0 && methods == 0)
		{
			h += gap * 2;
		}

		var left = -w / 2;
		var top = -h / 2;
		var extraHeight = renderExtraBox ? padding * 2 : empty ? -padding : 0;
		var shift = renderExtraBox ? padding : empty ? -padding / 2 : 0;
		var rectX = left - padding;
		var rectY = top - padding - shift;
		var rectWidth = w + (2 * padding);
		var rectHeight = h + (2 * padding) + extraHeight;

		// The group heights classBox reads, less half the padding when it draws the extra box. JavaScript's "|| 0" keeps a
		// negative difference.
		var less = renderExtraBox ? padding / 2 : 0;
		var annotationGroupHeight = annotation.Height - less;
		var labelGroupHeight = label.Height - less;
		var membersGroupHeight = memberGroup.Height - less;

		var labelGroups = new FlowLabelGroup[helperOffsets.Length];
		for (var i = 0; i < helperOffsets.Length; i++)
		{
			var (group, _, translateY) = helperOffsets[i];
			// The annotation's translate has no y, which the regular expression does not read.
			var readY = ReferenceEquals(group, annotation) ? 0 : translateY;
			var newY = readY + top + padding - shift;
			if (ReferenceEquals(group, methodGroup))
			{
				newY = annotationGroupHeight + labelGroupHeight + Math.Max(membersGroupHeight, gap / 2) + top + (gap * 4) + padding;
			}

			if (empty && content.HideEmptyMembersBox)
			{
				newY = content.Annotation is not null ? readY - gap : readY;
			}

			if (!html)
			{
				newY -= 4;
			}

			var newX = ReferenceEquals(group, annotation) || ReferenceEquals(group, label) ? -group.Width / 2 : left;
			labelGroups[i] = new FlowLabelGroup(GroupClass(i), newX, newY, group.Texts);
		}

		var neoLine = measure.Look == "neo" && !content.UseGradient;
		var dividerClass = neoLine ? "divider neo-line" : "divider";
		var dividers = !empty || renderExtraBox;
		var firstLineY = annotationGroupHeight + labelGroupHeight + top + padding;
		var secondLineY = annotationGroupHeight + labelGroupHeight + membersGroupHeight + top + (gap * 2) + padding;
		node.LabelGroups = labelGroups;
		if (measure.HandDrawn is { } hand)
		{
			var texts = (content.Annotation is null ? 1 : 2) + members + methods;
			hand.Queue(texts, () =>
			{
				// The dividers span the drawn rectangle's box, which also sizes the node.
				var options = hand.NodeOverrides(node.CssCompiledStyles, node.CssStyles);
				var rect = RoughGenerator.Rectangle(rectX, rectY, rectWidth, rectHeight, options);
				var drawn = hand.Light ? new ShapeBounds(rectX, rectY, rectX + rectWidth, rectY + rectHeight) : PathBounds.Measure(rect);
				var outer = new ShapeElement { Kind = ShapeElementKind.Rect, Class = "basic label-container outer-path", Rough = true, X = rectX, Y = rectY, Width = rectWidth, Height = rectHeight, Drawable = rect };
				List<ShapeElement> rough = [outer];
				if (dividers)
				{
					rough.Add(RoughDivider(dividerClass, drawn, firstLineY, options));
					rough.Add(RoughDivider(dividerClass, drawn, secondLineY, options));
				}

				// The node is as large as its group, whose strokes stray past the rectangle.
				Place(node, ShapeDrawings.BoundsOf(rough, null, default), rough);
			});
			return;
		}

		var paint = RoughOutline.Paint(node);
		var outerRect = new ShapeElement { Kind = ShapeElementKind.Rect, Class = "basic label-container outer-path", X = rectX, Y = rectY, Width = rectWidth, Height = rectHeight, Roughjs = paint };
		List<ShapeElement> elements = [outerRect];
		if (dividers)
		{
			elements.Add(Divider(dividerClass, rectX, rectWidth, firstLineY, paint));
			elements.Add(Divider(dividerClass, rectX, rectWidth, secondLineY, paint));
		}

		Place(node, new ShapeBounds(rectX, rectY, rectX + rectWidth, rectY + rectHeight), elements);
	}

	/// <summary>The class of <c>textHelper</c>'s group at the index, which it writes whether the group holds a text or not.</summary>
	private static string GroupClass(int index) => index switch
	{
		0 => "annotation-group text",
		1 => "label-group text",
		2 => "members-group text",
		_ => "methods-group text",
	};

	private static void Place(FlowNode node, ShapeBounds bounds, List<ShapeElement> elements)
	{
		var geometry = new ShapeGeometry
		{
			Width = bounds.Width,
			Height = bounds.Height,
			Bounds = bounds,
			Elements = elements,
			Intersect = ShapeIntersect.Rect,
		};
		node.Geometry = geometry;
		node.Width = bounds.Width;
		node.Height = bounds.Height;
	}

	/// <summary>roughjs's <c>line</c> of a divider across the drawn rectangle's box, its end 0.001 lower, as <c>classBox</c> draws it.</summary>
	private static ShapeElement RoughDivider(string cls, ShapeBounds rect, double y, RoughOptions options)
	{
		var right = rect.MinX + rect.Width;
		var line = RoughGenerator.Line(rect.MinX, y, right, y + 0.001, options);
		return new() { Kind = ShapeElementKind.Line, Class = cls, Rough = true, X = rect.MinX, Y = y, Width = right, Height = y + 0.001, Drawable = line };
	}

	/// <summary>
	/// A divider line across the frame, its end <see cref="RoughOutline.DividerThickness"/> lower so a gradient stroke has a
	/// box to paint.
	/// </summary>
	private static ShapeElement Divider(string cls, double x, double width, double y, RoughPaint paint) =>
		new() { Kind = ShapeElementKind.Line, Class = cls, X = x, Y = y, Width = x + width, Height = y + RoughOutline.DividerThickness, Roughjs = paint };

	/// <summary>
	/// <c>addText</c>'s label: the text with the backslash before an SVG label's visibility left out, sanitized, through
	/// <c>createText</c> at a width it does not reach, in bold for the name, italic for an abstract member and underlined
	/// for a static one.
	/// </summary>
	private static FlowchartLabelBox Text(FlowchartMeasure measure, string text, bool bold, bool italic, bool underline = false)
	{
		var html = measure.NodeHtmlLabels;
		if (!html && text.StartsWith('\\'))
		{
			text = text[1..];
		}
		else if (html && text.Length > 1 && text[0] == '\\' && text[1] is '+' or '-' or '#' or '~')
		{
			// The db writes a visibility as \+, \-, \# or \~, and marked reads the backslash as an escape.
			text = text[1..];
		}

		text = FlowchartLabels.Sanitized(text);
		var lines = html
			? FlowchartLabelText.Lines(text, FlowchartLabelType.Markdown, true, measure.MarkdownAutoWrap)
			: FlowchartLabels.SvgLines(text, FlowchartLabelType.Markdown);
		if (bold || italic)
		{
			for (var i = 0; i < lines.Count; i++)
			{
				var runs = new List<LabelRun>(lines[i].Count);
				foreach (var run in lines[i])
				{
					runs.Add(run with { Bold = run.Bold || bold, Italic = run.Italic || italic });
				}

				lines[i] = runs;
			}
		}

		var box = html
			? FlowchartLabelText.Measure(lines, measure.Font, double.PositiveInfinity, 0, true)
			: FlowchartLabelText.MeasureSvg(lines, measure.Font, double.PositiveInfinity, 0, false);
		box.Underline = underline;
		box.AtTextOrigin = !html;
		return box;
	}

	/// <summary>A <c>g</c> of <c>textHelper</c>: its texts, each at <c>translate(0, -height / (2 * lines) + yOffset)</c>.</summary>
	private sealed class TextGroup
	{
		public List<(FlowchartLabelBox Box, double Y)> Texts { get; } = [];

		public ShapeBounds Bounds { get; private set; } = ShapeBounds.None;

		public double Width => Bounds.IsEmpty ? 0 : Bounds.Width;

		public double Height => Bounds.IsEmpty ? 0 : Bounds.Height;

		/// <summary>Adds the text at the offset and returns its height.</summary>
		public double Add(FlowchartLabelBox box, double yOffset)
		{
			var lines = Math.Max(1, box.Lines.Count);
			var y = (-box.Height / (2 * lines)) + yOffset;
			Texts.Add((box, y));
			if (box.Width > 0 || box.Height > 0)
			{
				// addText calls createText as a node's text, so an SVG label is not centred: its text starts at x 0.
				var top = y + (box.Html ? 0 : box.Y);
				Bounds = Bounds.Union(new ShapeBounds(0, top, box.Width, top + box.Height));
			}

			return box.Height;
		}
	}
}
