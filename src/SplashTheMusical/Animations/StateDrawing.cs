using SplashTheMusical.Layout.Paths;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;
using SplashTheMusical.Text;

namespace SplashTheMusical.Animations;

/// <summary>The sides of an element that its badge, its meter and its count stand on.</summary>
internal enum StateStack
{
	/// <summary>The badge over the element, and the meter and the count under it.</summary>
	Split,

	/// <summary>All over the element, for one with something of its own under it.</summary>
	Above,

	/// <summary>All under the element, for one with something of its own over it.</summary>
	Below,
}

/// <summary>
/// Draws the <see cref="StateOverlay"/>s of an element after the element, each in a layer of its own id and, in the
/// stylesheet output, in a group of its animated class. A ring is 4 units outside the element's box with the role's
/// glyph on a disc at its top right corner, a badge is a pill above the box, a meter a row of slots under it and a count
/// a pill under the meter or the box. A line takes its link's path again in the role's colour. A ghost is a dashed
/// outline 2 units outside the box, a replica tag a pill on the box's bottom left corner, and the replicas themselves
/// are drawn before the node by <see cref="WriteBehind"/>. A link's cut is a cross at its middle, and its ghost the
/// gaps of a dashed line drawn over it in the background's colour.
/// </summary>
/// <param name="all">
/// Whether every overlay is drawn, for an output that plays the animation. Otherwise only those that show at the end of
/// the cycle are, so a still output draws the final state.
/// </param>
internal sealed class StateDrawing(AnimationStates states, AnimationRoles roles, ITextMeasurer measurer, string fontFamily, bool all, AnimationStylesheet? sheet)
{
	public const double FontSize = 12;
	private const double PillHeight = 18;
	private const double PillPadding = 7;
	private const double Gap = 4;
	private const double RingGap = 4;
	private const double GlyphRadius = 8;
	private const double SlotHeight = 6;
	private const double SlotGap = 2;
	private const double GhostGap = 2;
	private const double CutRadius = 7;
	private const string GhostDashes = "4 4";

	// How far a replica tag reaches left of its node.
	private const double TagOverhang = 6;

	/// <summary>How far each replica is moved up and right of the one in front of it.</summary>
	public const double ReplicaOffset = 4;

	/// <summary>
	/// How far the overlays reach past the diagram's box, which the root's size and view box grow by: a badge above a
	/// ring, a meter and a count under it, and a glyph or a pill past either side. The replicas reach
	/// <see cref="AnimationStates.MaxStacked"/> times <see cref="ReplicaOffset"/> up and right, inside it.
	/// </summary>
	public static (double Top, double Right, double Bottom, double Left) Margin { get; } =
		(Gap + RingGap + PillHeight + 2, RingGap + GlyphRadius + 2, Gap + RingGap + SlotHeight + Gap + PillHeight + 2, RingGap + GlyphRadius + 2);

	public AnimationRoles Roles => roles;

	/// <summary>
	/// The overlays of the element with the id that its module's renderer draws inside it, a mockup control's texts and
	/// carets, in the order the lowering made them, drawn in this output or not.
	/// </summary>
	public List<StateOverlay> InElementOverlays(string ownerId)
	{
		var inside = new List<StateOverlay>();
		foreach (var overlay in states.Of(ownerId))
		{
			if (overlay.InElement)
			{
				inside.Add(overlay);
			}
		}

		return inside;
	}

	/// <summary>Whether this output draws <paramref name="overlay"/>: every overlay when it plays, and otherwise those that show at the end.</summary>
	public bool Shows(StateOverlay overlay) => all || overlay.ShownAtEnd;

	/// <summary>
	/// Whether the element with the id has an overlay to draw after it. A region a focus lights is drawn before the element,
	/// by <see cref="WriteRegion"/>, so it counts for neither.
	/// </summary>
	public bool Draws(string ownerId) => Draws(ownerId, behind: false);

	/// <summary>Whether the node with the id has replicas to draw before it.</summary>
	public bool DrawsBehind(string ownerId) => Draws(ownerId, behind: true);

	private bool Draws(string ownerId, bool behind)
	{
		foreach (var overlay in states.Of(ownerId))
		{
			if (overlay.OnElement && overlay.Kind != StateOverlayKind.Region && !overlay.InElement && (overlay.Kind == StateOverlayKind.Replica) == behind && (all || overlay.ShownAtEnd))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Writes the replicas of the node with the id, farthest first, each a copy of the node's box moved
	/// <see cref="ReplicaOffset"/> up and right of the one before it. The box has its centre at
	/// (<paramref name="cx"/>, <paramref name="cy"/>) in the writer's current coordinates.
	/// </summary>
	public void WriteBehind(SvgWriter svg, string ownerId, double cx, double cy, double width, double height)
	{
		var paint = roles.Node;
		var replicas = new List<(StateOverlay Overlay, int Index)>();
		foreach (var overlay in states.Of(ownerId))
		{
			if (overlay.Kind == StateOverlayKind.Replica && (all || overlay.ShownAtEnd))
			{
				replicas.Add((overlay, replicas.Count));
			}
		}

		replicas.Sort((a, b) => a.Overlay.Slot != b.Overlay.Slot ? b.Overlay.Slot.CompareTo(a.Overlay.Slot) : a.Index.CompareTo(b.Index));
		foreach (var (overlay, _) in replicas)
		{
			Begin(svg, overlay);
			svg.StartElement(SvgName.Rect);
			svg.WriteAttribute(SvgName.X, cx - (width / 2) + (overlay.Slot * ReplicaOffset));
			svg.WriteAttribute(SvgName.Y, cy - (height / 2) - (overlay.Slot * ReplicaOffset));
			svg.WriteAttribute(SvgName.Width, width);
			svg.WriteAttribute(SvgName.Height, height);
			svg.WriteAttribute("rx", 3);
			svg.WriteAttribute("ry", 3);
			svg.WriteAttribute(SvgName.Fill, paint.Color);
			svg.WriteAttribute(SvgName.Stroke, paint.On);
			svg.WriteAttribute("stroke-width", 1);
			svg.EndElement();
			End(svg, overlay);
		}
	}

	/// <summary>
	/// Writes the ghost outlines, rings, meters, badges, counts and replica tags of the node or participant with the id,
	/// whose box has its centre at (<paramref name="cx"/>, <paramref name="cy"/>) in the writer's current coordinates.
	/// </summary>
	/// <param name="texts">
	/// The boxes of the texts of a chart, which a badge above the box, a meter and a count under it go past, or <c>null</c>.
	/// </param>
	/// <param name="stack">The side of the box the badge, the meter and the count stand on.</param>
	public void WriteOn(
		SvgWriter svg,
		string ownerId,
		double cx,
		double cy,
		double width,
		double height,
		IReadOnlyList<ShapeBounds>? texts = null,
		StateStack stack = StateStack.Split)
	{
		var overlays = states.Of(ownerId);
		var top = cy - (height / 2);
		var bottom = cy + (height / 2);
		var ring = Has(overlays, StateOverlayKind.Ring);
		var meter = Has(overlays, StateOverlayKind.Meter);
		var above = top - Gap - (ring ? RingGap : 0);
		var under = bottom + Gap + (ring ? RingGap : 0);
		if (texts is not null)
		{
			above = Past(overlays, StateOverlayKind.Badge, 0, cx, above, PillHeight, texts, up: true);
			under = Past(overlays, StateOverlayKind.Count, meter ? width / 2 : 0, cx, under, (meter ? SlotHeight + Gap : 0) + PillHeight, texts, up: false);
		}

		foreach (var kind in (StateOverlayKind[])[StateOverlayKind.Ghost, StateOverlayKind.Ring, StateOverlayKind.Meter, StateOverlayKind.Slot, StateOverlayKind.Badge, StateOverlayKind.Count, StateOverlayKind.Replicas])
		{
			foreach (var overlay in overlays)
			{
				if (overlay.Kind != kind || !(all || overlay.ShownAtEnd))
				{
					continue;
				}

				Begin(svg, overlay);
				switch (kind)
				{
					case StateOverlayKind.Ring:
						WriteRing(svg, overlay, cx, cy, width, height);
						break;
					case StateOverlayKind.Meter or StateOverlayKind.Slot:
						WriteSlots(svg, overlay, cx, stack == StateStack.Above ? above - SlotHeight : under, width);
						break;
					case StateOverlayKind.Badge:
						var first = stack != StateStack.Split && meter ? SlotHeight + Gap : 0;
						WritePill(svg, overlay, cx, stack == StateStack.Below ? under + first + (PillHeight / 2) : above - first - (PillHeight / 2));
						break;
					case StateOverlayKind.Ghost:
						svg.StartElement(SvgName.Rect);
						svg.WriteAttribute(SvgName.X, cx - (width / 2) - GhostGap);
						svg.WriteAttribute(SvgName.Y, top - GhostGap);
						svg.WriteAttribute(SvgName.Width, width + (2 * GhostGap));
						svg.WriteAttribute(SvgName.Height, height + (2 * GhostGap));
						svg.WriteAttribute("rx", 4);
						svg.WriteAttribute("ry", 4);
						svg.WriteAttribute(SvgName.Fill, "none");
						svg.WriteAttribute(SvgName.Stroke, roles.Border);
						svg.WriteAttribute("stroke-width", 1.5);
						svg.WriteAttribute("stroke-dasharray", "5 3");
						svg.EndElement();
						break;
					case StateOverlayKind.Replicas:
						WritePill(svg, overlay, cx - (width / 2) - TagOverhang + (PillWidth(overlay.Text) / 2), bottom);
						break;
					default:
						var before = (meter ? SlotHeight + Gap : 0) + (stack != StateStack.Split && Has(overlays, StateOverlayKind.Badge) ? PillHeight + Gap : 0);
						WritePill(svg, overlay, cx, stack == StateStack.Above ? above - before - (PillHeight / 2) : under + before + (PillHeight / 2));
						break;
				}

				End(svg, overlay);
			}
		}
	}

	/// <summary>
	/// Where the pills of <paramref name="kind"/> start so that they cover none of <paramref name="texts"/>: from
	/// <paramref name="from"/>, up or down past each text in the way.
	/// </summary>
	/// <param name="half">Half of the width of what stands with the pills, such as a meter, or 0.</param>
	private double Past(IReadOnlyList<StateOverlay> overlays, StateOverlayKind kind, double half, double cx, double from, double height, IReadOnlyList<ShapeBounds> texts, bool up)
	{
		foreach (var overlay in overlays)
		{
			if (overlay.Kind == kind)
			{
				half = Math.Max(half, PillWidth(overlay.Text) / 2);
			}
		}

		for (var i = 0; i < texts.Count && half > 0; i++)
		{
			var text = texts[i];
			if (text.MaxX > cx - half && text.MinX < cx + half && (up ? text.MaxY > from - height && text.MinY < from : text.MinY < from + height && text.MaxY > from))
			{
				from = up ? text.MinY - 2 : text.MaxY + 2;
				i = -1;
			}
		}

		return from;
	}

	/// <summary>
	/// Writes the ghost, role lines and cut of the edge or message with the id. A role line is its
	/// <paramref name="path"/> again, in the writer's current coordinates, at <paramref name="strokeWidth"/> and with
	/// <paramref name="dashes"/>, in the role's colour. A ghost is the path in the background's colour over every other
	/// dash, and a cut a cross in a disc of the background at the middle of the path.
	/// </summary>
	public void WriteLink(SvgWriter svg, string ownerId, string path, double strokeWidth, string? dashes)
	{
		if (path.Length == 0 || strokeWidth <= 0)
		{
			return;
		}

		var overlays = states.Of(ownerId);
		foreach (var kind in (StateOverlayKind[])[StateOverlayKind.Ghost, StateOverlayKind.Link, StateOverlayKind.Cut])
		{
			foreach (var overlay in overlays)
			{
				if (overlay.Kind != kind || !(all || overlay.ShownAtEnd))
				{
					continue;
				}

				if (kind == StateOverlayKind.Cut)
				{
					if (PathSampler.Read(path) is { TotalLength: > 0 } sampler && sampler.PointAtLength(sampler.TotalLength / 2) is { } middle)
					{
						Begin(svg, overlay);
						WriteCut(svg, middle.X, middle.Y);
						End(svg, overlay);
					}

					continue;
				}

				var ghost = kind == StateOverlayKind.Ghost;
				Begin(svg, overlay);
				svg.StartElement(SvgName.Path);
				svg.WriteAttribute(SvgName.D, path);
				svg.WriteAttribute(SvgName.Fill, "none");
				svg.WriteAttribute(SvgName.Stroke, ghost ? roles.Background : roles.Of(overlay.Role).Color);
				svg.WriteAttribute("stroke-width", ghost ? strokeWidth + 1 : Math.Max(strokeWidth, 2));
				if ((ghost ? GhostDashes : dashes) is { } pattern)
				{
					svg.WriteAttribute("stroke-dasharray", pattern);
				}

				svg.EndElement();
				End(svg, overlay);
			}
		}
	}

	/// <summary>
	/// Writes the region a focus lights of the element with the id, drawn by <paramref name="write"/> in the writer's
	/// current coordinates.
	/// </summary>
	public void WriteRegion(SvgWriter svg, string ownerId, Action<SvgWriter> write)
	{
		ArgumentNullException.ThrowIfNull(write);
		foreach (var overlay in states.Of(ownerId))
		{
			if (overlay.Kind == StateOverlayKind.Region && (all || overlay.ShownAtEnd))
			{
				Begin(svg, overlay);
				write(svg);
				End(svg, overlay);
			}
		}
	}

	private static bool Has(IReadOnlyList<StateOverlay> overlays, StateOverlayKind kind)
	{
		foreach (var overlay in overlays)
		{
			if (overlay.Kind == kind)
			{
				return true;
			}
		}

		return false;
	}

	private void WriteCut(SvgWriter svg, double x, double y)
	{
		var paint = roles[AnimationRole.Fail];
		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Transform, $"translate({x}, {y})");
		svg.StartElement("circle");
		svg.WriteAttribute(SvgName.Class, "stm-state-glyph");
		svg.WriteAttribute("r", CutRadius);
		svg.WriteAttribute(SvgName.Fill, roles.Background);
		svg.WriteAttribute(SvgName.Stroke, paint.Color);
		svg.WriteAttribute("stroke-width", 1.5);
		svg.EndElement();
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.D, "M-3,-3L3,3M3,-3L-3,3");
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, paint.Color);
		svg.WriteAttribute("stroke-width", 2);
		svg.WriteAttribute("stroke-linecap", "round");
		svg.EndElement();
		svg.EndElement();
	}

	private void Begin(SvgWriter svg, StateOverlay overlay)
	{
		svg.BeginLayer(overlay.Id);
		if (sheet?.ClassOf(overlay.Id) is { } classes)
		{
			svg.StartElement(SvgName.G);
			svg.WriteAttribute(SvgName.Class, classes);
		}

		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, overlay.Kind switch
		{
			StateOverlayKind.Ring => "stm-state stm-state-mark",
			StateOverlayKind.Link => "stm-state stm-state-link",
			StateOverlayKind.Meter => "stm-state stm-state-meter",
			StateOverlayKind.Slot => "stm-state stm-state-slot",
			StateOverlayKind.Badge => "stm-state stm-state-badge",
			StateOverlayKind.Cut => "stm-state stm-state-cut",
			StateOverlayKind.Ghost => "stm-state stm-state-ghost",
			StateOverlayKind.Replica => "stm-state stm-state-replica",
			StateOverlayKind.Replicas => "stm-state stm-state-replicas",
			StateOverlayKind.Region => "stm-state stm-state-region",
			_ => "stm-state stm-state-count",
		});
	}

	private void End(SvgWriter svg, StateOverlay overlay)
	{
		svg.EndElement();
		if (sheet?.ClassOf(overlay.Id) is not null)
		{
			svg.EndElement();
		}

		svg.EndLayer();
	}

	private void WriteRing(SvgWriter svg, StateOverlay overlay, double cx, double cy, double width, double height)
	{
		var paint = roles.Of(overlay.Role);
		svg.StartElement(SvgName.Rect);
		svg.WriteAttribute(SvgName.X, cx - (width / 2) - RingGap);
		svg.WriteAttribute(SvgName.Y, cy - (height / 2) - RingGap);
		svg.WriteAttribute(SvgName.Width, width + (2 * RingGap));
		svg.WriteAttribute(SvgName.Height, height + (2 * RingGap));
		svg.WriteAttribute("rx", 6);
		svg.WriteAttribute("ry", 6);
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, paint.Color);
		svg.WriteAttribute("stroke-width", 2);
		svg.EndElement();

		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Transform, $"translate({cx + (width / 2) + RingGap}, {cy - (height / 2) - RingGap})");
		svg.StartElement("circle");
		svg.WriteAttribute(SvgName.Class, "stm-state-glyph");
		svg.WriteAttribute("r", GlyphRadius);
		svg.WriteAttribute(SvgName.Fill, paint.Color);
		svg.WriteAttribute(SvgName.Stroke, roles.Background);
		svg.WriteAttribute("stroke-width", 1.5);
		svg.EndElement();
		svg.StartElement(SvgName.Path);
		svg.WriteAttribute(SvgName.D, overlay.Role switch
		{
			AnimationRole.Ok => "M-3.5,0.2L-1,2.8L3.8,-2.6",
			AnimationRole.Fail => "M-3,-3L3,3M3,-3L-3,3",
			AnimationRole.Warn => "M0,-4L0,0.8M0,3.6L0,3.7",
			_ => "M0,-3.7L0,-3.6M0,-0.8L0,4",
		});
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, paint.On);
		svg.WriteAttribute("stroke-width", 2);
		svg.WriteAttribute("stroke-linecap", "round");
		svg.WriteAttribute("stroke-linejoin", "round");
		svg.EndElement();
		svg.EndElement();
	}

	// A meter's empty slots, or one filled slot, in a row centred under the box.
	private void WriteSlots(SvgWriter svg, StateOverlay overlay, double cx, double y, double width)
	{
		var slots = overlay.Slots;
		var slotWidth = Math.Clamp((width - 8 - ((slots - 1) * SlotGap)) / slots, 4, 12);
		var left = cx - (((slots * slotWidth) + ((slots - 1) * SlotGap)) / 2);
		var (first, last) = overlay.Kind == StateOverlayKind.Slot ? (overlay.Slot, overlay.Slot) : (1, slots);
		var paint = roles.Of(overlay.Role);
		for (var slot = first; slot <= last; slot++)
		{
			svg.StartElement(SvgName.Rect);
			svg.WriteAttribute(SvgName.X, left + ((slot - 1) * (slotWidth + SlotGap)));
			svg.WriteAttribute(SvgName.Y, y);
			svg.WriteAttribute(SvgName.Width, slotWidth);
			svg.WriteAttribute(SvgName.Height, SlotHeight);
			svg.WriteAttribute("rx", 1.5);
			svg.WriteAttribute("ry", 1.5);
			svg.WriteAttribute(SvgName.Fill, overlay.Kind == StateOverlayKind.Slot ? paint.Color : roles.Background);
			svg.WriteAttribute(SvgName.Stroke, overlay.Kind == StateOverlayKind.Slot ? paint.Color : roles.Border);
			svg.WriteAttribute("stroke-width", 1);
			svg.EndElement();
		}
	}

	private double PillWidth(string text) => measurer.Measure(text, new FontSpec(fontFamily, FontSize)).Width + (2 * PillPadding);

	// A badge's or a count's text on a pill centred at (cx, cy).
	private void WritePill(SvgWriter svg, StateOverlay overlay, double cx, double cy)
	{
		var paint = roles.Of(overlay.Role);
		var width = PillWidth(overlay.Text);
		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Transform, $"translate({cx}, {cy})");
		svg.StartElement(SvgName.Rect);
		svg.WriteAttribute(SvgName.X, -width / 2);
		svg.WriteAttribute(SvgName.Y, -PillHeight / 2);
		svg.WriteAttribute(SvgName.Width, width);
		svg.WriteAttribute(SvgName.Height, PillHeight);
		svg.WriteAttribute("rx", PillHeight / 2);
		svg.WriteAttribute("ry", PillHeight / 2);
		svg.WriteAttribute(SvgName.Fill, paint.Color);
		svg.WriteAttribute(SvgName.Stroke, overlay.Role is null ? roles.Border : paint.Color);
		svg.WriteAttribute("stroke-width", 1);
		svg.EndElement();
		svg.StartElement(SvgName.TextElement);
		svg.WriteAttribute(SvgName.TextAnchor, "middle");
		svg.WriteAttribute("dominant-baseline", "central");
		svg.WriteAttribute(SvgName.FontSize, FontSize);
		svg.WriteAttribute(SvgName.Fill, paint.On);
		svg.WriteText(overlay.Text);
		svg.EndElement();
		svg.EndElement();
	}
}
