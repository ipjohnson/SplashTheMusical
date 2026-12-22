using System.Globalization;
using System.Xml.Linq;

namespace SplashTheMusical.Conformance.DrawingFaults;

/// <summary>A named fault and the elements it involves.</summary>
public sealed record Fault(string Kind, string Elements);

/// <summary>A node, an edge label, a group frame or a group title of a graph drawing.</summary>
public sealed class Part
{
	public required string Role { get; init; }

	public required string Name { get; init; }

	public required Rect Box { get; init; }

	/// <summary>The convex outline, without the first point repeated.</summary>
	public required Pt[] Hull { get; init; }

	public List<SvgItem> Texts { get; } = [];

	/// <summary>The outline the text must stay inside: a node's label container, a label's background or a frame.</summary>
	public Pt[]? TextHull { get; set; }

	/// <summary>The edge a label belongs to, or the frame a title belongs to.</summary>
	public string? Owner { get; init; }
}

public sealed class Line
{
	public required string Name { get; init; }

	public required List<Pt> Points { get; init; }

	public required Rect Box { get; init; }

	/// <summary>Points every <see cref="DrawingCheck.Step"/> units along the line.</summary>
	public required Pt[] Samples { get; init; }
}

/// <summary>
/// The fault rules over STM's SVG. Graph drawings, whose SVG has <c>g.node</c>, <c>g.cluster</c>, <c>g.edgeLabel</c>
/// and <c>path[data-edge]</c>, get every rule. Every drawing gets the canvas and text-on-text rules, and the box rule
/// over the boxes of <see cref="StmFactsProvider"/>.
/// </summary>
public static class DrawingCheck
{
	/// <summary>The least gap between two nodes, labels, titles or frames of a graph that do not nest.</summary>
	public const double Clearance = 10;

	/// <summary>The least gap between the boxes of a drawing that is not a graph.</summary>
	public const double BoxClearance = 2;

	/// <summary>The least gap between a frame and what it holds.</summary>
	public const double Padding = 4;

	/// <summary>How near a line runs to another line or a border to run along it.</summary>
	public const double LineClearance = 5;

	/// <summary>How long a line must run along another line or a border to be a fault.</summary>
	public const double RunLength = 20;

	/// <summary>How far inside a shape a line must pass, and for how long, to pass through it.</summary>
	public const double Depth = 1.5;

	public const double ThroughLength = 3;

	/// <summary>How far a line's end may be from the nearest border.</summary>
	public const double EndTolerance = 5;

	/// <summary>How far an edge label may be from its edge.</summary>
	public const double Detached = 20;

	public const double Step = 2;

	public static readonly string[] Rules =
	[
		"1 overlap", "2 line-through", "3 line-along", "4 text-outside", "5 outside-canvas", "6 end-off-border", "7 member-outside-frame",
		"x text-overlap", "x frame-padding", "x label-detached", "x hidden-content", "x render-error",
	];

	public static string RuleOf(string kind) =>
		kind switch
		{
			_ when kind.StartsWith("overlap", StringComparison.Ordinal) => Rules[0],
			_ when kind.StartsWith("line-through", StringComparison.Ordinal) => Rules[1],
			_ when kind.StartsWith("line-along", StringComparison.Ordinal) => Rules[2],
			_ when kind.StartsWith("text-outside", StringComparison.Ordinal) || kind == "text-truncated" => Rules[3],
			"outside-canvas" => Rules[4],
			"outside-canvas hidden" => Rules[10],
			"end-off-border" => Rules[5],
			"member-outside-frame" => Rules[6],
			"text-overlap" => Rules[7],
			"frame-padding" => Rules[8],
			"label-detached" => Rules[9],
			_ => Rules[11],
		};

	/// <summary>The faults of one drawing.</summary>
	/// <param name="members">The members of each frame by name, for rule 7, or null when the type gives none.</param>
	/// <param name="boxes">The boxes of a drawing that is not a graph, with their roles, for rule 1.</param>
	public static List<Fault> Run(string svg, string type, bool graph, IReadOnlyDictionary<string, List<string>>? members, IEnumerable<Box>? boxes)
	{
		var (viewBox, items) = SvgGeometry.Read(svg);
		var faults = new List<Fault>();
		Canvas(viewBox, items, faults);
		TextOverlap(items, faults);
		Truncated(items, faults);
		if (graph)
		{
			Graph(items, members, faults);
		}
		else if (boxes is not null)
		{
			Boxes(type, boxes, faults);
		}

		return faults;
	}

	private static string F(double v) => v.ToString("0.#", CultureInfo.InvariantCulture);

	private static bool IsFrame(XElement e) => HasClass(e, "cluster") || HasClass(e, "statediagram-cluster");

	private static bool HasClass(XElement e, string token) => e.Attribute("class")?.Value is { } c && c.Split(' ', StringSplitOptions.RemoveEmptyEntries).Contains(token);

	private static string Describe(XElement e)
	{
		foreach (var a in e.AncestorsAndSelf())
		{
			if (a.Attribute("data-id")?.Value is { } id)
			{
				return $"{a.Name.LocalName}.{FirstClass(a)} '{id}'";
			}

			if (a.Attribute("id")?.Value is { } id2 && a.Parent is not null)
			{
				return $"{a.Name.LocalName}.{FirstClass(a)} '{id2}'";
			}

			if (a.Attribute("class") is not null && a != e && a.Name.LocalName == "g")
			{
				return $"{e.Name.LocalName} in g.{FirstClass(a)}";
			}
		}

		return e.Name.LocalName;
	}

	private static string FirstClass(XElement e) =>
		e.Attribute("class")?.Value.Split(' ', StringSplitOptions.RemoveEmptyEntries) is { Length: > 0 } c ? c[^1] : "";

	private static void Canvas(Rect viewBox, List<SvgItem> items, List<Fault> faults)
	{
		if (viewBox.Width <= 0 || viewBox.Height <= 0)
		{
			return;
		}

		var seen = new HashSet<string>(StringComparer.Ordinal);
		foreach (var item in items)
		{
			var r = item.Bounds;
			var over = Math.Max(Math.Max(viewBox.X - r.X, r.Right - viewBox.Right), Math.Max(viewBox.Y - r.Y, r.Bottom - viewBox.Bottom));
			if (over > 1)
			{
				var name = item.Kind == ItemKind.Text ? $"text '{item.Text}'" : Describe(item.Element);
				var hidden = r.X > viewBox.Right || r.Right < viewBox.X || r.Y > viewBox.Bottom || r.Bottom < viewBox.Y;
				if (seen.Add(name))
				{
					faults.Add(new Fault(hidden ? "outside-canvas hidden" : "outside-canvas", $"{name} by {F(over)}"));
				}
			}
		}
	}

	private static void TextOverlap(List<SvgItem> items, List<Fault> faults)
	{
		var texts = items.Where(i => i.Kind == ItemKind.Text && i.Bounds.Width > 0).OrderBy(i => i.Bounds.X).ToList();
		for (var i = 0; i < texts.Count; i++)
		{
			for (var j = i + 1; j < texts.Count && texts[j].Bounds.X < texts[i].Bounds.Right - 1; j++)
			{
				var (a, b) = (texts[i], texts[j]);
				if (a.TextElement == b.TextElement || !a.Bounds.Overlaps(b.Bounds, 1))
				{
					continue;
				}

				if (Rotated(a) || Rotated(b))
				{
					if (HullDistance(Shrunk(a.Outlines[0]), Shrunk(b.Outlines[0])) > 0)
					{
						continue;
					}

					faults.Add(new Fault("text-overlap", $"'{a.Text}' / '{b.Text}'"));
					continue;
				}

				// A line box holds the font's ascent and descent, so stacked lines share a strip with no ink in it.
				var sharedHeight = Math.Min(a.Bounds.Bottom, b.Bounds.Bottom) - Math.Max(a.Bounds.Y, b.Bounds.Y);
				if (sharedHeight < 0.25 * Math.Min(a.Bounds.Height, b.Bounds.Height))
				{
					continue;
				}

				if (a.Text == b.Text && Math.Abs(a.Bounds.X - b.Bounds.X) < 0.5 && Math.Abs(a.Bounds.Y - b.Bounds.Y) < 0.5)
				{
					continue;
				}

				faults.Add(new Fault("text-overlap", $"'{a.Text}' / '{b.Text}'"));
			}
		}
	}

	private static bool Rotated(SvgItem text) => Math.Abs(text.Outlines[0][0].Y - text.Outlines[0][1].Y) > 0.01;

	/// <summary>A text box drawn in toward its centre by a fifth, for the strip of a line box that holds no ink.</summary>
	private static Pt[] Shrunk(Pt[] box)
	{
		var corners = box[..4];
		var cx = corners.Average(p => p.X);
		var cy = corners.Average(p => p.Y);
		return corners.Select(p => new Pt(cx + ((p.X - cx) * 0.8), cy + ((p.Y - cy) * 0.8))).ToArray();
	}

	private static void Truncated(List<SvgItem> items, List<Fault> faults)
	{
		foreach (var item in items)
		{
			if (item.Kind == ItemKind.Text && item.Text.EndsWith('…'))
			{
				faults.Add(new Fault("text-truncated", $"'{item.Text}'"));
			}
		}
	}

	private static void Boxes(string type, IEnumerable<Box> boxes, List<Fault> faults)
	{
		if (!OverlapLint.Roles.TryGetValue(type, out var roles))
		{
			return;
		}

		var linted = boxes.Where(b => roles.ContainsKey(b.Kind) && b.Rect.Width > 0 && b.Rect.Height > 0).Select(b => (Box: b, Role: roles[b.Kind])).ToList();
		for (var i = 0; i < linted.Count; i++)
		{
			for (var j = i + 1; j < linted.Count; j++)
			{
				var (a, b) = (linted[i], linted[j]);
				var gap = Gap(a.Box.Rect, b.Box.Rect);
				if ((a.Role == LintRole.Group) != (b.Role == LintRole.Group))
				{
					continue;
				}

				if (a.Role == LintRole.Group && gap > -1)
				{
					continue;
				}

				if (gap >= BoxClearance)
				{
					continue;
				}

				if (Nests(a.Role, a.Box.Rect, b.Role, b.Box.Rect) || Nests(b.Role, b.Box.Rect, a.Role, a.Box.Rect)
					|| (a.Role == LintRole.Group && b.Role == LintRole.Group && Tiled(a.Box.Rect, b.Box.Rect)))
				{
					continue;
				}

				var pair = new[] { $"{Lower(a.Role)}-{Lower(b.Role)}", $"{Lower(b.Role)}-{Lower(a.Role)}" }.Min(StringComparer.Ordinal)!;
				faults.Add(new Fault($"overlap {pair}", $"{a.Box.Kind} '{a.Box.Name}' / {b.Box.Kind} '{b.Box.Name}' gap {F(gap)}"));
			}
		}

		static string Lower(LintRole r) => r.ToString().ToLowerInvariant();

		static bool Nests(LintRole outer, Rect o, LintRole inner, Rect i) =>
			o.Contains(i, 0.5) && (outer == LintRole.Group || (outer == LintRole.Node && inner is LintRole.Node or LintRole.Label));
	}

	/// <summary>Whether two rectangles share one whole side and do not cross, as lanes and quadrants do.</summary>
	public static bool Tiled(Rect a, Rect b)
	{
		static bool Near(double x, double y) => Math.Abs(x - y) <= 1;
		var sideBySide = Near(a.Y, b.Y) && Near(a.Bottom, b.Bottom) && (Near(a.Right, b.X) || Near(b.Right, a.X));
		var stacked = Near(a.X, b.X) && Near(a.Right, b.Right) && (Near(a.Bottom, b.Y) || Near(b.Bottom, a.Y));
		return sideBySide || stacked;
	}

	/// <summary>The gap between two rectangles, negative when they cross.</summary>
	public static double Gap(Rect a, Rect b)
	{
		var gx = Math.Max(a.X - b.Right, b.X - a.Right);
		var gy = Math.Max(a.Y - b.Bottom, b.Y - a.Bottom);
		return Math.Max(gx, gy);
	}

	private static bool Within(XElement e, XElement owner, string token)
	{
		foreach (var a in e.AncestorsAndSelf())
		{
			if (a == owner)
			{
				return false;
			}

			if (HasClass(a, token))
			{
				return true;
			}
		}

		return false;
	}

	private static bool IsMarker(XElement e)
	{
		foreach (var a in e.AncestorsAndSelf())
		{
			if (HasClass(a, "arrowMarkerPath") || a.Attribute("clip-path")?.Value.Contains("marker", StringComparison.Ordinal) == true)
			{
				return true;
			}
		}

		return false;
	}

	private static void Graph(List<SvgItem> items, IReadOnlyDictionary<string, List<string>>? members, List<Fault> faults)
	{
		var owned = new Dictionary<XElement, List<SvgItem>>();
		var lines = new List<Line>();
		var markers = new List<SvgItem>();
		foreach (var item in items)
		{
			if (item.Element.Name.LocalName == "path" && item.Element.Attribute("data-edge")?.Value == "true")
			{
				var points = item.Outlines.SelectMany(o => o).ToList();
				lines.Add(
					new Line
					{
						Name = item.Element.Attribute("data-id")?.Value ?? item.Element.Attribute("id")?.Value ?? "edge",
						Points = points,
						Box = item.Bounds,
						Samples = Resample(points),
					}
				);
				continue;
			}

			if (IsMarker(item.Element))
			{
				markers.Add(item);
				continue;
			}

			foreach (var a in item.Element.AncestorsAndSelf())
			{
				if (a.Name.LocalName == "g" && (HasClass(a, "node") || HasClass(a, "rough-node") || IsFrame(a) || HasClass(a, "edgeLabel")))
				{
					if (!owned.TryGetValue(a, out var list))
					{
						owned[a] = list = [];
					}

					list.Add(item);
					break;
				}
			}
		}

		var nodes = new List<Part>();
		var frames = new List<Part>();
		var titles = new List<Part>();
		var labels = new List<Part>();
		foreach (var (owner, list) in owned)
		{
			var name = owner.Attribute("data-id")?.Value
				?? owner.Elements().FirstOrDefault(c => c.Attribute("data-id") is not null)?.Attribute("data-id")?.Value
				?? owner.Attribute("id")?.Value
				?? "?";
			var texts = list.Where(i => i.Kind == ItemKind.Text).ToList();
			if (HasClass(owner, "edgeLabel"))
			{
				if (texts.Count == 0)
				{
					continue;
				}

				var shapes = list.Where(i => i.Kind != ItemKind.Text).ToList();
				var all = list.SelectMany(i => i.Outlines).ToList();
				var part = new Part { Role = "label", Name = name, Box = SvgGeometry.BoundsOf(all), Hull = Hull(all), Owner = name };
				part.Texts.AddRange(texts);
				part.TextHull = shapes.Count > 0 ? Hull(shapes.SelectMany(s => s.Outlines)) : null;
				labels.Add(part);
			}
			else if (IsFrame(owner))
			{
				var body = list.Where(i => i.Kind != ItemKind.Text && !Within(i.Element, owner, "cluster-label")).ToList();
				if (body.Count == 0)
				{
					continue;
				}

				var box = SvgGeometry.BoundsOf(body.SelectMany(i => i.Outlines));
				var frame = new Part { Role = "frame", Name = name, Box = box, Hull = RectHull(box) };
				frames.Add(frame);
				var title = texts.Where(t => Within(t.Element, owner, "cluster-label")).ToList();
				if (title.Count > 0)
				{
					var tb = SvgGeometry.BoundsOf(title.SelectMany(t => t.Outlines));
					var part = new Part { Role = "title", Name = name, Box = tb, Hull = RectHull(tb), Owner = name };
					part.Texts.AddRange(title);
					part.TextHull = frame.Hull;
					titles.Add(part);
				}
			}
			else
			{
				var shapes = list.Where(i => i.Kind != ItemKind.Text && !Within(i.Element, owner, "label")).ToList();
				var outlines = shapes.Count > 0 ? shapes.SelectMany(s => s.Outlines).ToList() : list.SelectMany(i => i.Outlines).ToList();
				if (outlines.Count == 0)
				{
					continue;
				}

				var hull = Hull(outlines);
				var part = new Part { Role = "node", Name = name, Box = SvgGeometry.BoundsOf(outlines), Hull = hull };
				part.Texts.AddRange(texts);
				var container = shapes.Where(s => s.Element.Attribute("class")?.Value.Contains("label-container", StringComparison.Ordinal) == true).ToList();
				part.TextHull = container.Count > 0 ? Hull(container.SelectMany(s => s.Outlines)) : null;
				nodes.Add(part);
			}
		}

		Overlaps(nodes, labels, titles, frames, faults);
		Through(lines, nodes, labels, titles, faults);
		Along(lines, nodes, frames, faults);
		TextOutside(nodes, labels, titles, faults);
		Ends(lines, markers, nodes, frames, faults);
		LabelsDetached(lines, labels, faults);
		if (members is not null)
		{
			Members(members, nodes, frames, faults);
		}
	}

	private static void Overlaps(List<Part> nodes, List<Part> labels, List<Part> titles, List<Part> frames, List<Fault> faults)
	{
		var parts = nodes.Concat(labels).Concat(titles).Concat(frames).ToList();
		for (var i = 0; i < parts.Count; i++)
		{
			for (var j = i + 1; j < parts.Count; j++)
			{
				var (a, b) = (parts[i], parts[j]);
				if (Gap(a.Box, b.Box) >= Clearance)
				{
					continue;
				}

				if (a.Role == "frame" || b.Role == "frame")
				{
					var (f, o) = a.Role == "frame" ? (a, b) : (b, a);
					if (o.Role == "title" && o.Owner == f.Name)
					{
						continue;
					}

					if (f.Box.Contains(o.Box, 1))
					{
						var inner = Math.Min(Math.Min(o.Box.X - f.Box.X, f.Box.Right - o.Box.Right), Math.Min(o.Box.Y - f.Box.Y, f.Box.Bottom - o.Box.Bottom));
						if (inner < Padding && o.Role != "title")
						{
							faults.Add(new Fault("frame-padding", $"frame '{f.Name}' / {o.Role} '{o.Name}' gap {F(inner)}"));
						}

						continue;
					}

					if (o.Role == "frame" && o.Box.Contains(f.Box, 1))
					{
						var inner = Math.Min(Math.Min(f.Box.X - o.Box.X, o.Box.Right - f.Box.Right), Math.Min(f.Box.Y - o.Box.Y, o.Box.Bottom - f.Box.Bottom));
						if (inner < Padding)
						{
							faults.Add(new Fault("frame-padding", $"frame '{o.Name}' / frame '{f.Name}' gap {F(inner)}"));
						}

						continue;
					}

					if (o.Role == "frame" && Tiled(f.Box, o.Box))
					{
						continue;
					}

					if (o.Role == "title" && o.Owner is { } titled && frames.FirstOrDefault(x => x.Name == titled) is { } own && f.Box.Contains(own.Box, 1))
					{
						continue;
					}
				}
				else if (a.Role == "node" && b.Role == "node" && (a.Box.Contains(b.Box, 1) || b.Box.Contains(a.Box, 1)))
				{
					continue;
				}

				var gap = a.Role == "frame" || b.Role == "frame" ? Gap(a.Box, b.Box) : HullDistance(a.Hull, b.Hull);
				if (gap < Clearance)
				{
					var pair = string.CompareOrdinal(a.Role, b.Role) <= 0 ? $"{a.Role}-{b.Role}" : $"{b.Role}-{a.Role}";
					faults.Add(new Fault($"overlap {pair}", $"{a.Role} '{a.Name}' / {b.Role} '{b.Name}' gap {F(gap)}"));
				}
			}
		}
	}

	private static void Through(List<Line> lines, List<Part> nodes, List<Part> labels, List<Part> titles, List<Fault> faults)
	{
		foreach (var line in lines)
		{
			foreach (var part in nodes.Concat(labels).Concat(titles))
			{
				if (part.Role == "label" && part.Owner == line.Name)
				{
					continue;
				}

				if (Gap(line.Box, part.Box) > 0)
				{
					continue;
				}

				var inside = 0.0;
				foreach (var s in line.Samples)
				{
					if (s.X < part.Box.X || s.X > part.Box.Right || s.Y < part.Box.Y || s.Y > part.Box.Bottom)
					{
						continue;
					}

					if (Inside(s, part.Hull) && DistanceToOutline(s, part.Hull) > Depth)
					{
						inside += Step;
					}
				}

				if (inside > ThroughLength)
				{
					faults.Add(new Fault($"line-through {part.Role}", $"edge '{line.Name}' / {part.Role} '{part.Name}' for {F(inside)}"));
				}
			}
		}
	}

	private static void Along(List<Line> lines, List<Part> nodes, List<Part> frames, List<Fault> faults)
	{
		for (var i = 0; i < lines.Count; i++)
		{
			for (var j = i + 1; j < lines.Count; j++)
			{
				var (a, b) = (lines[i], lines[j]);
				if (Gap(a.Box, b.Box) > LineClearance)
				{
					continue;
				}

				var run = LongestRun(a.Samples, p => DistanceToPolyline(p, b.Points) <= LineClearance);
				if (run > RunLength)
				{
					faults.Add(new Fault("line-along line", $"edge '{a.Name}' / edge '{b.Name}' for {F(run)}"));
				}
			}

			var line = lines[i];
			foreach (var part in nodes.Concat(frames))
			{
				if (Gap(line.Box, part.Box) > LineClearance)
				{
					continue;
				}

				var hull = part.Hull;
				var run = LongestRun(line.Samples, p => DistanceToOutline(p, hull) <= LineClearance);
				if (run > RunLength)
				{
					faults.Add(new Fault($"line-along {part.Role}-border", $"edge '{line.Name}' / {part.Role} '{part.Name}' for {F(run)}"));
				}
			}
		}
	}

	private static void TextOutside(List<Part> nodes, List<Part> labels, List<Part> titles, List<Fault> faults)
	{
		foreach (var part in nodes.Concat(labels).Concat(titles))
		{
			if (part.TextHull is not { Length: > 2 } hull)
			{
				continue;
			}

			var worst = 0.0;
			var text = "";
			foreach (var t in part.Texts)
			{
				foreach (var corner in t.Outlines[0])
				{
					if (!Inside(corner, hull))
					{
						var d = DistanceToOutline(corner, hull);
						if (d > worst)
						{
							(worst, text) = (d, t.Text);
						}
					}
				}
			}

			if (worst > 1)
			{
				faults.Add(new Fault($"text-outside {part.Role}", $"{part.Role} '{part.Name}' text '{text}' by {F(worst)}"));
			}
		}
	}

	/// <remarks>An end's arrowhead, a marker whose box holds the end, may reach the border in its place.</remarks>
	private static void Ends(List<Line> lines, List<SvgItem> markers, List<Part> nodes, List<Part> frames, List<Fault> faults)
	{
		foreach (var line in lines)
		{
			if (line.Points.Count < 2)
			{
				continue;
			}

			foreach (var (end, which) in new[] { (line.Points[0], "start"), (line.Points[^1], "end") })
			{
				var candidates = new List<Pt> { end };
				foreach (var marker in markers)
				{
					var b = marker.Bounds;
					if (end.X >= b.X - 3 && end.X <= b.Right + 3 && end.Y >= b.Y - 3 && end.Y <= b.Bottom + 3)
					{
						candidates.AddRange(marker.Outlines.SelectMany(o => o));
					}
				}

				var best = double.PositiveInfinity;
				var nearest = "";
				foreach (var part in nodes.Concat(frames))
				{
					if (Gap(part.Box, new Rect(end.X, end.Y, 0, 0)) > best + 30)
					{
						continue;
					}

					foreach (var c in candidates)
					{
						var d = DistanceToOutline(c, part.Hull);
						if (d < best)
						{
							(best, nearest) = (d, $"{part.Role} '{part.Name}'");
						}
					}
				}

				if (best > EndTolerance)
				{
					faults.Add(new Fault("end-off-border", $"edge '{line.Name}' {which} / {nearest} by {F(best)}"));
				}
			}
		}
	}

	private static void LabelsDetached(List<Line> lines, List<Part> labels, List<Fault> faults)
	{
		var byName = lines.GroupBy(l => l.Name).ToDictionary(g => g.Key, g => g.First());
		foreach (var label in labels)
		{
			if (label.Owner is null || !byName.TryGetValue(label.Owner, out var line))
			{
				continue;
			}

			var best = double.PositiveInfinity;
			foreach (var s in line.Samples)
			{
				var d = Inside(s, label.Hull) ? 0 : DistanceToOutline(s, label.Hull);
				best = Math.Min(best, d);
			}

			if (best > Detached)
			{
				faults.Add(new Fault("label-detached", $"label '{label.Name}' by {F(best)}"));
			}
		}
	}

	private static void Members(IReadOnlyDictionary<string, List<string>> members, List<Part> nodes, List<Part> frames, List<Fault> faults)
	{
		var nodeBoxes = new Dictionary<string, Rect>(StringComparer.Ordinal);
		foreach (var n in nodes)
		{
			nodeBoxes.TryAdd(n.Name, n.Box);
		}

		var frameBoxes = new Dictionary<string, Rect>(StringComparer.Ordinal);
		foreach (var f in frames)
		{
			frameBoxes.TryAdd(f.Name, f.Box);
		}

		foreach (var (frame, list) in members)
		{
			if (!frameBoxes.TryGetValue(frame, out var box))
			{
				continue;
			}

			foreach (var member in list)
			{
				if ((nodeBoxes.TryGetValue(member, out var r) || frameBoxes.TryGetValue(member, out r)) && !box.Contains(r, 1))
				{
					faults.Add(new Fault("member-outside-frame", $"frame '{frame}' / '{member}'"));
				}
			}
		}
	}

	private static double LongestRun(Pt[] samples, Func<Pt, bool> near)
	{
		var best = 0.0;
		var run = 0.0;
		foreach (var s in samples)
		{
			if (near(s))
			{
				run += Step;
				best = Math.Max(best, run);
			}
			else
			{
				run = 0;
			}
		}

		return best;
	}

	public static Pt[] Resample(List<Pt> points)
	{
		var result = new List<Pt>();
		if (points.Count == 0)
		{
			return [];
		}

		result.Add(points[0]);
		var carry = 0.0;
		for (var i = 1; i < points.Count; i++)
		{
			var (a, b) = (points[i - 1], points[i]);
			var len = (b - a).Length;
			var t = Step - carry;
			while (t <= len)
			{
				result.Add(new Pt(a.X + ((b.X - a.X) * t / len), a.Y + ((b.Y - a.Y) * t / len)));
				t += Step;
			}

			carry = len - (t - Step);
		}

		return result.ToArray();
	}

	private static Pt[] RectHull(Rect r) => [new(r.X, r.Y), new(r.Right, r.Y), new(r.Right, r.Bottom), new(r.X, r.Bottom)];

	/// <summary>The convex hull, counter-clockwise in y-down terms, by the monotone chain.</summary>
	public static Pt[] Hull(IEnumerable<Pt[]> outlines)
	{
		var pts = outlines.SelectMany(o => o).Where(p => double.IsFinite(p.X) && double.IsFinite(p.Y)).Distinct().OrderBy(p => p.X).ThenBy(p => p.Y).ToArray();
		if (pts.Length < 3)
		{
			return pts;
		}

		var hull = new Pt[2 * pts.Length];
		var k = 0;
		foreach (var p in pts)
		{
			while (k >= 2 && Cross(hull[k - 2], hull[k - 1], p) <= 0)
			{
				k--;
			}

			hull[k++] = p;
		}

		for (int i = pts.Length - 2, t = k + 1; i >= 0; i--)
		{
			var p = pts[i];
			while (k >= t && Cross(hull[k - 2], hull[k - 1], p) <= 0)
			{
				k--;
			}

			hull[k++] = p;
		}

		return hull[..(k - 1)];
	}

	private static double Cross(Pt o, Pt a, Pt b) => ((a.X - o.X) * (b.Y - o.Y)) - ((a.Y - o.Y) * (b.X - o.X));

	public static bool Inside(Pt p, Pt[] poly)
	{
		var inside = false;
		for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
		{
			var (a, b) = (poly[i], poly[j]);
			if ((a.Y > p.Y) != (b.Y > p.Y) && p.X < ((b.X - a.X) * (p.Y - a.Y) / (b.Y - a.Y)) + a.X)
			{
				inside = !inside;
			}
		}

		return inside;
	}

	private static double SegmentDistance(Pt p, Pt a, Pt b)
	{
		var ab = b - a;
		var len2 = (ab.X * ab.X) + (ab.Y * ab.Y);
		var t = len2 == 0 ? 0 : Math.Clamp((((p.X - a.X) * ab.X) + ((p.Y - a.Y) * ab.Y)) / len2, 0, 1);
		return (p - new Pt(a.X + (t * ab.X), a.Y + (t * ab.Y))).Length;
	}

	public static double DistanceToOutline(Pt p, Pt[] poly)
	{
		if (poly.Length == 1)
		{
			return (p - poly[0]).Length;
		}

		var best = double.PositiveInfinity;
		for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
		{
			best = Math.Min(best, SegmentDistance(p, poly[j], poly[i]));
		}

		return best;
	}

	public static double DistanceToPolyline(Pt p, List<Pt> line)
	{
		var best = double.PositiveInfinity;
		for (var i = 1; i < line.Count; i++)
		{
			var (a, b) = (line[i - 1], line[i]);
			if (Math.Min(a.X, b.X) - best > p.X || Math.Max(a.X, b.X) + best < p.X || Math.Min(a.Y, b.Y) - best > p.Y || Math.Max(a.Y, b.Y) + best < p.Y)
			{
				continue;
			}

			best = Math.Min(best, SegmentDistance(p, a, b));
		}

		return best;
	}

	/// <summary>The gap between two convex outlines, 0 when they touch or cross.</summary>
	public static double HullDistance(Pt[] a, Pt[] b)
	{
		if (a.Length < 3 || b.Length < 3)
		{
			return Gap(SvgGeometry.BoundsOf([a]), SvgGeometry.BoundsOf([b]));
		}

		if (a.Any(p => Inside(p, b)) || b.Any(p => Inside(p, a)))
		{
			return 0;
		}

		var best = double.PositiveInfinity;
		foreach (var p in a)
		{
			best = Math.Min(best, DistanceToOutline(p, b));
		}

		foreach (var p in b)
		{
			best = Math.Min(best, DistanceToOutline(p, a));
		}

		for (int i = 0, j = a.Length - 1; i < a.Length; j = i++)
		{
			for (int k = 0, l = b.Length - 1; k < b.Length; l = k++)
			{
				if (Crosses(a[j], a[i], b[l], b[k]))
				{
					return 0;
				}
			}
		}

		return best;
	}

	private static bool Crosses(Pt p1, Pt p2, Pt q1, Pt q2)
	{
		var d1 = Cross(q1, q2, p1);
		var d2 = Cross(q1, q2, p2);
		var d3 = Cross(p1, p2, q1);
		var d4 = Cross(p1, p2, q2);
		return ((d1 > 0 && d2 < 0) || (d1 < 0 && d2 > 0)) && ((d3 > 0 && d4 < 0) || (d3 < 0 && d4 > 0));
	}
}
