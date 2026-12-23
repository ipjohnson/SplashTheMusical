using System.Globalization;
using System.Text;
using SplashTheMusical.Animations;
using SplashTheMusical.Rendering;
using SplashTheMusical.Rendering.Shapes;

namespace SplashTheMusical.Mockups;

/// <summary>
/// What an animation names on a mockup: each box of the default state, by its id or its text, as the Animation section of
/// docs/mockup.md gives it. A box without an id is drawn by its tag and its place in the tree, such as
/// <c>button@2.1</c>, the first child of the canvas's second. A box's children are its branches, which a focus lights
/// with it. The file is outside the type's swim unit, and the renderer reaches it through <see cref="IMockupMarks"/>.
/// </summary>
internal static class MockupAnimation
{
	/// <summary>The tags of a control, whose text is its label's.</summary>
	private static bool IsControl(string tag) => tag is "input" or "select" or "textarea";

	/// <summary>
	/// The animation id of the box of <paramref name="node"/> in a frame whose ids start with <paramref name="prefix"/>:
	/// the prefix and its id, or its tag, <c>@</c> and its place among its parent's elements from 1, for it and each box
	/// above it. An id is a CSS identifier, so it holds no <c>@</c>.
	/// </summary>
	public static string IdOf(MockupNode node, string prefix = "")
	{
		if (node.Element is not { } element)
		{
			return "";
		}

		if (element.Id is { } id)
		{
			return prefix + id;
		}

		var places = new List<int>();
		for (var at = node; at?.Element is not null; at = at.Parent)
		{
			places.Add(at.Index + 1);
		}

		places.Reverse();
		return prefix + PlacedId(element.Tag, places);
	}

	private static string PlacedId(string tag, List<int> places)
	{
		var id = new StringBuilder(tag).Append('@');
		for (var i = 0; i < places.Count; i++)
		{
			if (i > 0)
			{
				id.Append('.');
			}

			id.Append(places[i].ToString(CultureInfo.InvariantCulture));
		}

		return id.ToString();
	}

	/// <summary>
	/// The boxes each state draws, in document order, and with several states a frame for each. A source without
	/// <c>states</c> has one state. A box its <c>in</c> keeps out of a state is not in it, and neither is a closed dialog
	/// nor what a closed details holds but its summary, which nothing draws. Its layers are the pointer a walk moves and
	/// the focus ring of each control, which a track names by their ids.
	/// </summary>
	public static AnimationScope Scope(MockupDocument document)
	{
		ArgumentNullException.ThrowIfNull(document);
		var where = new Dictionary<string, string>(StringComparer.Ordinal);
		var captions = new Dictionary<string, string>(StringComparer.Ordinal);
		var branches = new Dictionary<string, IReadOnlyList<ScopeBranch>>(StringComparer.Ordinal);
		var layers = new List<ScopeElement>
		{
			new(new AnimationElement(MockupWalk.PointerId, AnimationElementKind.Node), MockupWalk.PointerId, "Pointer", null, null, []),
		};
		if (document.States.Count == 0)
		{
			return AnimationScope.Boxes(MockupDocument.Type, Elements(document, null, where, captions, branches, layers), branches, new ScreenWords(where, captions)).WithLayers(layers);
		}

		var drafts = new List<ScreenStateDraft>(document.States.Count);
		foreach (var state in document.States)
		{
			var id = state.FrameId;
			var frame = new ScopeElement(new AnimationElement(id, AnimationElementKind.Group), id, state.Name, null, null, []);
			drafts.Add(new ScreenStateDraft(state.Name, frame, Elements(document, state, where, captions, branches, layers)));
		}

		return AnimationScope.Screens(MockupDocument.Type, drafts, branches, new ScreenWords(where, captions)).WithLayers(layers);
	}

	/// <summary>
	/// The boxes of <paramref name="state"/>, each named by its own id, with where a message points at each box without
	/// one, the caption of each box without a text, the boxes inside each, added by their animation ids, and the focus
	/// ring of each control, added to <paramref name="layers"/>.
	/// </summary>
	private static List<ScopeElement> Elements(
		MockupDocument document,
		MockupState? state,
		Dictionary<string, string> where,
		Dictionary<string, string> captions,
		Dictionary<string, IReadOnlyList<ScopeBranch>> branches,
		List<ScopeElement> layers)
	{
		var slug = state?.Slug;
		var prefix = document.PrefixOf(state);
		var items = new List<Box>();
		Walk(document.Drawn, -1, null, []);
		Label(items);
		Caption(items);

		var elements = new List<ScopeElement>(items.Count);
		foreach (var item in items)
		{
			var element = item.Element;
			var id = prefix + item.Id;
			elements.Add(new ScopeElement(new AnimationElement(id, AnimationElementKind.Node), item.Id, item.Label, null, null, element.Classes));
			if (element.Id is null)
			{
				where[id] = $"the {element.Tag} at line {element.Line.ToString(CultureInfo.InvariantCulture)}";
			}

			if (item.Caption is { } caption)
			{
				captions[id] = caption;
			}

			if (MockupWalk.IsControl(element.Tag))
			{
				var ring = MockupWalk.RingId(id);
				layers.Add(new ScopeElement(new AnimationElement(ring, AnimationElementKind.Node), ring, item.Label.Length > 0 ? item.Label : item.Caption ?? id, null, null, []));
			}
		}

		// What a box holds is named by its animation id, as the default state's scope names another state's boxes.
		for (var i = 0; i < items.Count; i++)
		{
			var list = new List<ScopeBranch>(items[i].Children.Count);
			foreach (var child in items[i].Children)
			{
				var held = elements[child];
				list.Add(new ScopeBranch(null, prefix.Length == 0 ? held : held with { SourceId = held.Element.Id }));
			}

			branches[elements[i].Element.Id] = list;
		}

		return elements;

		void Walk(List<MockupElement> children, int parent, MockupElement? parentElement, List<int> places)
		{
			for (var i = 0; i < children.Count; i++)
			{
				var element = children[i];
				if ((slug is not null && element.In is { } shown && !shown.Contains(slug))
					|| (element.Tag == "dialog" && !element.Open)
					|| (parentElement is { Tag: "details", Open: false } && i > 0))
				{
					continue;
				}

				places.Add(i + 1);
				var index = items.Count;
				items.Add(new Box(element, parent, element.Id ?? PlacedId(element.Tag, places), OwnText(element)));
				if (parent >= 0)
				{
					items[parent].Children.Add(index);
				}

				// A select's options are what it shows and not boxes.
				if (element.Tag != "select")
				{
					Walk(element.Children, index, element, places);
				}

				places.RemoveAt(places.Count - 1);
			}
		}
	}

	/// <summary>
	/// Gives each control its label's text: a <c>label</c> that holds it, or else the <c>label</c> just before it among its
	/// parent's children. The label and what gave its text then keep that text only as their caption, so the text names
	/// the control.
	/// </summary>
	private static void Label(List<Box> items)
	{
		var tops = new List<int>();
		for (var i = 0; i < items.Count; i++)
		{
			if (items[i].Parent < 0)
			{
				tops.Add(i);
			}
		}

		for (var i = 0; i < items.Count; i++)
		{
			var control = items[i];
			if (!IsControl(control.Element.Tag))
			{
				continue;
			}

			var holder = control.Parent;
			while (holder >= 0 && items[holder].Element.Tag != "label")
			{
				holder = items[holder].Parent;
			}

			var given = new List<int>();
			if (holder >= 0)
			{
				given.Add(holder);
				Texts(items, holder, given);
			}
			else if (Before(items, tops, i) is { } before && items[before].Element.Tag == "label")
			{
				given.Add(before);
				Texts(items, before, given);
			}

			var text = new StringBuilder();
			foreach (var g in given)
			{
				if (items[g].Label.Length > 0)
				{
					text.Append(text.Length > 0 ? " " : "").Append(items[g].Label);
				}
			}

			if (text.Length == 0)
			{
				continue;
			}

			control.Label = text.ToString();
			foreach (var g in given)
			{
				items[g].Caption ??= items[g].Label.Length > 0 ? items[g].Label : null;
				items[g].Label = "";
			}
		}
	}

	/// <summary>Adds to <paramref name="given"/> the boxes inside <paramref name="label"/> that hold a text and are no control.</summary>
	private static void Texts(List<Box> items, int label, List<int> given)
	{
		foreach (var child in items[label].Children)
		{
			if (IsControl(items[child].Element.Tag))
			{
				continue;
			}

			given.Add(child);
			Texts(items, child, given);
		}
	}

	/// <summary>The box just before <paramref name="index"/> among its parent's, or <c>null</c> for a first box.</summary>
	private static int? Before(List<Box> items, List<int> tops, int index)
	{
		var siblings = items[index].Parent >= 0 ? items[items[index].Parent].Children : tops;
		var at = siblings.IndexOf(index);
		return at > 0 ? siblings[at - 1] : null;
	}

	/// <summary>Gives a box without a text the first text inside it as its caption, which a step's label reads.</summary>
	private static void Caption(List<Box> items)
	{
		// In document order a box comes before what it holds, so from the end each box's children are done before it.
		for (var i = items.Count - 1; i >= 0; i--)
		{
			var item = items[i];
			if (item.Label.Length > 0 || item.Caption is not null)
			{
				continue;
			}

			foreach (var child in item.Children)
			{
				var text = items[child].Label.Length > 0 ? items[child].Label : items[child].Caption;
				if (text is not null)
				{
					item.Caption = text;
					break;
				}
			}
		}
	}

	/// <summary>The element's own text: its text, or its runs with a space where two runs are spaced, or blank.</summary>
	public static string OwnText(MockupElement element)
	{
		if (element.Text is { } text)
		{
			return text.Trim();
		}

		if (element.Runs is not { } runs)
		{
			return "";
		}

		var joined = new StringBuilder();
		Append(runs, joined);
		return joined.ToString().Trim();

		static void Append(List<MockupRun> runs, StringBuilder joined)
		{
			MockupRun? previous = null;
			foreach (var run in runs)
			{
				if (run.IsBreak)
				{
					joined.Append(' ');
					previous = null;
					continue;
				}

				if (previous is not null && MockupRun.Spaced(previous, run))
				{
					joined.Append(' ');
				}

				if (run.Element is { Runs: { } inner })
				{
					Append(inner, joined);
				}
				else
				{
					joined.Append((run.Element?.Text ?? run.Text ?? "").Trim());
				}

				previous = run;
			}
		}
	}

	/// <summary>
	/// The natural order <c>build</c> shows: each box of the canvas in turn, and then each box inside them in turn with
	/// what it holds. From the box <paramref name="from"/> names, it and then each box inside it with what that holds.
	/// </summary>
	public static AnimationOrder Order(AnimationScope scope, string? from)
	{
		ArgumentNullException.ThrowIfNull(scope);
		if (scope.States.Count > 0)
		{
			scope = scope.States[0].Scope;
		}

		var tops = new List<ScopeElement>();
		if (from is not null && scope.Find(from) is { } named)
		{
			tops.Add(named);
		}
		else
		{
			var inside = new HashSet<string>(StringComparer.Ordinal);
			foreach (var branches in scope.Branches.Values)
			{
				foreach (var branch in branches)
				{
					inside.Add(branch.Child.Element.Id);
				}
			}

			foreach (var element in scope.Elements)
			{
				if (!inside.Contains(element.Element.Id))
				{
					tops.Add(element);
				}
			}
		}

		var positions = new List<IReadOnlyList<ScopeElement>>();
		foreach (var top in tops)
		{
			positions.Add([top]);
		}

		foreach (var top in tops)
		{
			foreach (var branch in scope.Branches.GetValueOrDefault(top.Element.Id) ?? [])
			{
				var position = new List<ScopeElement> { branch.Child };
				foreach (var level in scope.Levels(branch.Child))
				{
					position.AddRange(level);
				}

				positions.Add(position);
			}
		}

		return new AnimationOrder(positions, []);
	}

	/// <summary>Where the first frame draws the box with the animation id, in the root's coordinates, or <c>null</c>.</summary>
	public static AttentionPlace? Place(MockupLayout layout, AnimationElement element)
	{
		ArgumentNullException.ThrowIfNull(layout);
		if (layout.Places is null)
		{
			var places = new Dictionary<string, ShapeBounds>(StringComparer.Ordinal);
			foreach (var frame in layout.Frames)
			{
				Placed(frame.Root, frame.X, 0, frame.Prefix, places);
			}

			layout.Places = places;
		}

		return layout.Places.TryGetValue(element.Id, out var box) ? new AttentionPlace(box, box) : null;
	}

	/// <summary>Records the box of <paramref name="node"/> and of each box inside it, where the renderer draws them.</summary>
	private static void Placed(MockupNode node, double originX, double originY, string prefix, Dictionary<string, ShapeBounds> places)
	{
		var box = node.Box;
		if (box.Hidden || node.Run >= 0)
		{
			return;
		}

		var (x, y) = node.Element is null ? (originX, originY) : MockupRenderer.Origin(node, originX, originY);
		if (node.Element is not null)
		{
			places.TryAdd(IdOf(node, prefix), new ShapeBounds(x, y, x + box.BoxWidth, y + box.BoxHeight));
		}

		foreach (var child in node.Children)
		{
			Placed(child, x, y, prefix, places);
		}
	}

	/// <summary>
	/// Reports each box a track of <paramref name="played"/> names that a rule hides in its frame, with the warning
	/// <c>HiddenTarget</c>, because its action draws nothing. A box inside a box a track names is not reported, since a
	/// show takes what its box holds.
	/// </summary>
	public static void ReportHidden(MockupLayout layout, DiagramAnimation played, Action<MermaidDiagnostic> report)
	{
		ArgumentNullException.ThrowIfNull(layout);
		ArgumentNullException.ThrowIfNull(played);
		ArgumentNullException.ThrowIfNull(report);
		var named = new HashSet<string>(StringComparer.Ordinal);
		foreach (var track in played.Tracks)
		{
			foreach (var element in track.Elements)
			{
				named.Add(element.Id);
			}
		}

		var reported = new HashSet<MockupElement>(ReferenceEqualityComparer.Instance);
		foreach (var frame in layout.Frames)
		{
			Walk(frame.Root, frame, hidden: false, parentNamed: false);
		}

		void Walk(MockupNode node, MockupFrame frame, bool hidden, bool parentNamed)
		{
			if (node.Run >= 0)
			{
				return;
			}

			hidden |= node.Box.Hidden;
			var isNamed = false;
			if (node.Element is { } element)
			{
				isNamed = named.Contains(IdOf(node, frame.Prefix));
				if (isNamed && hidden && !parentNamed && reported.Add(element))
				{
					var text = OwnText(element);
					var what = element.Id is { } id ? $"'{id}'" : text.Length > 0 ? $"the {element.Tag} '{text}'" : $"the {element.Tag} at line {element.Line.ToString(CultureInfo.InvariantCulture)}";
					var where = frame.State is { } state ? $" in the state {state.Name}" : "";
					report(MockupProblems.Warning(
						MockupProblems.HiddenTarget,
						$"The animation names {what}, which a rule hides{where}, so its action draws nothing. Show it there, or name a box that is drawn.",
						element.Line,
						element.Column) with
					{ File = element.File });
				}
			}

			foreach (var child in node.Children)
			{
				Walk(child, frame, hidden, isNamed);
			}
		}
	}

	/// <summary>A box of the scope as <see cref="Scope"/> builds it.</summary>
	private sealed class Box(MockupElement element, int parent, string id, string label)
	{
		public MockupElement Element { get; } = element;

		/// <summary>The index of the box that holds it, or -1 for a box of the canvas.</summary>
		public int Parent { get; } = parent;

		public string Id { get; } = id;

		public string Label { get; set; } = label;

		public string? Caption { get; set; }

		public List<int> Children { get; } = [];
	}
}

/// <summary>
/// The marks of an animated render: the layer and the group of the stylesheet's animation around each box's own drawing
/// and each frame's canvas, and after the frames the rings and badges of the state actions on each box drawn. A walk's
/// layers are each text and caret its <c>text</c> and <c>caret</c> tracks give a control, the focus ring of each control
/// a track fades, and the pointer.
/// </summary>
/// <param name="played">The animation the render plays, whose tracks name the rings and the pointer, or <c>null</c>.</param>
/// <param name="all">
/// Whether every layer is drawn, for an output that plays the animation. Otherwise only those that show at the end of
/// the cycle are, as a still output draws the final state.
/// </param>
internal sealed class MockupMarks(SvgWriter svg, AnimationStylesheet? animation, StateDrawing? states, DiagramAnimation? played = null, bool all = true) : IMockupMarks
{
	private Dictionary<string, double>? _ends;

	/// <summary>The opacity at the end of the cycle of each element an opacity track of the played animation fades, the last track's.</summary>
	private Dictionary<string, double> Ends
	{
		get
		{
			if (_ends is null)
			{
				_ends = new Dictionary<string, double>(StringComparer.Ordinal);
				foreach (var track in played?.Tracks ?? [])
				{
					if (track.Property == AnimationProperty.Opacity && track.Keyframes.Count > 0 && track.Keyframes[^1].Value is AnimationNumber end)
					{
						foreach (var element in track.Elements)
						{
							_ends[element.Id] = end.Value;
						}
					}
				}
			}

			return _ends;
		}
	}

	/// <summary>Whether the layer with the id is drawn: a track fades it, and the output plays or it shows at the end.</summary>
	private bool Draws(string id) => Ends.TryGetValue(id, out var end) && (all || end > 0);

	public string? PointerId => Draws(MockupWalk.PointerId) ? MockupWalk.PointerId : null;

	public bool TakesText(MockupNode node, MockupFrame frame)
	{
		if (states is null)
		{
			return false;
		}

		foreach (var overlay in states.InElementOverlays(MockupAnimation.IdOf(node, frame.Prefix)))
		{
			if (overlay.Kind == StateOverlayKind.Text)
			{
				return true;
			}
		}

		return false;
	}

	public IReadOnlyList<MockupWalkLayer> Walk(MockupNode node, MockupFrame frame)
	{
		var id = MockupAnimation.IdOf(node, frame.Prefix);
		var layers = new List<MockupWalkLayer>();
		if (states is not null)
		{
			// A caret stands after characters of the text the control shows at the end, or of the last it shows.
			var overlays = states.InElementOverlays(id);
			string? end = null;
			foreach (var overlay in overlays)
			{
				if (overlay.Kind == StateOverlayKind.Text && (end is null || overlay.ShownAtEnd))
				{
					end = overlay.Text;
				}
			}

			foreach (var kind in (ReadOnlySpan<StateOverlayKind>)[StateOverlayKind.Text, StateOverlayKind.Caret])
			{
				foreach (var overlay in overlays)
				{
					if (overlay.Kind != kind || !states.Shows(overlay))
					{
						continue;
					}

					var text = kind == StateOverlayKind.Text
						? overlay.Text
						: (end ?? "")[..Math.Min(overlay.Characters, (end ?? "").Length)];
					layers.Add(new MockupWalkLayer(overlay.Id, kind == StateOverlayKind.Text ? MockupWalkKind.Text : MockupWalkKind.Caret, text));
				}
			}
		}

		var ring = MockupWalk.RingId(id);
		if (Draws(ring))
		{
			layers.Add(new MockupWalkLayer(ring, MockupWalkKind.Ring, ""));
		}

		return layers;
	}

	public bool BeginLayer(string id)
	{
		svg.BeginLayer(id);
		return AnimationStylesheet.StartGroup(svg, animation?.ClassOf(id));
	}

	public bool Begin(MockupNode node, MockupFrame frame)
	{
		var id = node.Element is null ? frame.State?.FrameId ?? "" : MockupAnimation.IdOf(node, frame.Prefix);
		svg.BeginLayer(id);
		return AnimationStylesheet.StartGroup(svg, animation?.ClassOf(id));
	}

	public void End(bool grouped)
	{
		AnimationStylesheet.EndGroup(svg, grouped);
		svg.EndLayer();
	}

	public void Finish(MockupLayout layout, IReadOnlyList<MockupFrame> frames)
	{
		if (states is null)
		{
			return;
		}

		var started = false;
		foreach (var frame in frames)
		{
			Write(frame.Root, frame.Prefix);
		}

		if (started)
		{
			svg.EndElement();
		}

		void Write(MockupNode node, string prefix)
		{
			if (node.Box.Hidden || node.Run >= 0)
			{
				return;
			}

			if (node.Element is not null)
			{
				var id = MockupAnimation.IdOf(node, prefix);
				if (states.Draws(id) && MockupAnimation.Place(layout, new AnimationElement(id, AnimationElementKind.Node)) is { } place)
				{
					if (!started)
					{
						svg.StartElement("g");
						svg.WriteAttribute("class", "stm-states");
						started = true;
					}

					var box = place.Box;
					states.WriteOn(svg, id, (box.MinX + box.MaxX) / 2, (box.MinY + box.MaxY) / 2, box.MaxX - box.MinX, box.MaxY - box.MinY);
				}
			}

			foreach (var child in node.Children)
			{
				Write(child, prefix);
			}
		}
	}
}
