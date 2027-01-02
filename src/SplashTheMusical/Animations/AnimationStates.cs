using System.Globalization;
using InauguralSwim;

namespace SplashTheMusical.Animations;

/// <summary>What a state overlay draws.</summary>
internal enum StateOverlayKind
{
	/// <summary>A <c>role</c> on a node or participant: a ring around it and the role's glyph at its corner.</summary>
	Ring,

	/// <summary>A <c>role</c> on an edge or a message: its line again, in the role's colour.</summary>
	Link,

	/// <summary>A <c>meter</c>'s empty slots.</summary>
	Meter,

	/// <summary>One filled slot of a <c>meter</c>.</summary>
	Slot,

	/// <summary>A <c>badge</c>, above the node.</summary>
	Badge,

	/// <summary>One value of a <c>count</c>, below the node.</summary>
	Count,

	/// <summary>A <c>callout</c>'s text clear of the diagram, with a leader line to its element.</summary>
	Callout,

	/// <summary>A <c>group</c>'s outline around its members, with its label.</summary>
	Group,

	/// <summary>A <c>because</c>'s curved line from its first member to its second, with its reason.</summary>
	Because,

	/// <summary>A <c>cut</c>: a break with a cross at the middle of the edge or message.</summary>
	Cut,

	/// <summary>A <c>ghost</c>: a dashed outline around a node or participant, or the gaps of a dashed line over a link.</summary>
	Ghost,

	/// <summary>One copy of a node's box, stacked behind it while the node runs as more <c>replicas</c> than its place.</summary>
	Replica,

	/// <summary>The ×n tag of one number of <c>replicas</c>, at the node's bottom left corner.</summary>
	Replicas,

	/// <summary>A <c>note</c>'s bracket clear of the diagram beside its span of messages, with its text.</summary>
	Note,

	/// <summary>
	/// The fill of a region a focus lights, such as a Venn diagram's overlap, which shows while a focus lights its element.
	/// </summary>
	Region,

	/// <summary>One <c>text</c> a mockup's control shows, which the mockup's renderer draws in the control.</summary>
	Text,

	/// <summary>The <c>caret</c> of a mockup's control after a number of characters, which the mockup's renderer draws.</summary>
	Caret,
}

/// <summary>
/// One drawing of a state of an element, which shows while the element is in that state: a role's ring or line, a
/// badge's text, one value a count shows, a meter's empty slots or one of its filled slots. Its id names its layer.
/// </summary>
internal sealed class StateOverlay(string id, AnimationElement owner, StateOverlayKind kind)
{
	public string Id { get; } = id;

	public AnimationElement Owner { get; } = owner;

	public StateOverlayKind Kind { get; } = kind;

	/// <summary>
	/// The elements a group outlines, a reason runs between or a note brackets, in their order. Its owner is the first.
	/// </summary>
	public IReadOnlyList<AnimationElement> Members { get; init; } = [owner];

	/// <summary>Whether the renderer draws it on its element, not beside the diagram as a callout, group, reason or note.</summary>
	public bool OnElement => Kind is not (StateOverlayKind.Callout or StateOverlayKind.Group or StateOverlayKind.Because or StateOverlayKind.Note);

	/// <summary>Whether the module's own renderer draws it inside its element, as a mockup draws a control's text and caret.</summary>
	public bool InElement => Kind is StateOverlayKind.Text or StateOverlayKind.Caret;

	/// <summary>A caret's number of characters before it.</summary>
	public int Characters { get; init; }

	/// <summary>The role whose colours it takes, or <c>null</c> for the theme's.</summary>
	public AnimationRole? Role { get; init; }

	/// <summary>The text of a badge, a count, a callout, a reason or a note, or a group's label.</summary>
	public string Text { get; init; } = "";

	/// <summary>The slots of a meter or a slot's meter.</summary>
	public int Slots { get; init; }

	/// <summary>A slot's place in its meter, or a replica's in its stack, from 1.</summary>
	public int Slot { get; init; }

	/// <summary>Whether it shows at 0 and before.</summary>
	public bool Initial { get; set; }

	/// <summary>The times it starts or stops showing, each from just after the time.</summary>
	public List<(TimeSpan At, bool Shown)> Changes { get; } = [];

	/// <summary>Whether it shows at the end of the cycle, the final state.</summary>
	public bool ShownAtEnd => Changes.Count > 0 ? Changes[^1].Shown : Initial;
}

/// <summary>
/// The tracks of <c>role</c>, <c>badge</c>, <c>count</c>, <c>meter</c>, <c>cut</c>, <c>ghost</c>, <c>replicas</c>,
/// <c>text</c> and <c>caret</c> lowered to what both players draw: a <see cref="StateOverlay"/> per state an element shows, drawn by the renderer
/// after the element, or before it for a replica, and an <c>opacity</c> track that steps it in and out. A state holds
/// from just after its key's time, so the frame at a step's end shows the step's states. Between two counts a count
/// rolls through the values between in up to <see cref="MaxRolls"/> steps, between two meters of the same slots a meter
/// fills or drains one slot a step, and between two numbers of replicas the stack grows or shrinks one replica a step,
/// each step an equal share of the span from the first key.
/// </summary>
internal sealed class AnimationStates
{
	/// <summary>The most values a count shows between two keys.</summary>
	public const int MaxRolls = 10;

	/// <summary>The most copies stacked behind a node, however many replicas its tag counts.</summary>
	public const int MaxStacked = 3;

	/// <summary>How long a state takes to show or hide: the opacity goes from one to the other in this time.</summary>
	public static readonly TimeSpan Step = TimeSpan.FromMilliseconds(1);

	// The shortest share of a span a roll takes, so each roll's key and the next are apart.
	private static readonly TimeSpan ShortestRoll = TimeSpan.FromMilliseconds(4);

	private static readonly AnimationProperty[] StateProperties =
	[
		AnimationProperty.Role, AnimationProperty.Badge, AnimationProperty.Count, AnimationProperty.Meter, AnimationProperty.Callout,
		AnimationProperty.Cut, AnimationProperty.Ghost, AnimationProperty.Replicas, AnimationProperty.Text, AnimationProperty.Caret,
	];

	private readonly Dictionary<string, List<StateOverlay>> _byOwner;
	private readonly Dictionary<string, StateOverlay> _byId;

	private AnimationStates(DiagramAnimation lowered, List<StateOverlay> overlays, IReadOnlyList<FocusChange> focus)
	{
		Lowered = lowered;
		Overlays = overlays;
		Focus = focus;
		_byOwner = new Dictionary<string, List<StateOverlay>>(StringComparer.Ordinal);
		_byId = new Dictionary<string, StateOverlay>(StringComparer.Ordinal);
		foreach (var overlay in overlays)
		{
			_byId[overlay.Id] = overlay;
			if (!_byOwner.TryGetValue(overlay.Owner.Id, out var list))
			{
				_byOwner[overlay.Owner.Id] = list = [];
			}

			list.Add(overlay);
		}
	}

	/// <summary>The animation with the state tracks replaced by the overlays' opacity tracks, after the other tracks.</summary>
	public DiagramAnimation Lowered { get; }

	/// <summary>
	/// The overlays each state track gives, by owner in the order of the tracks, and by kind for each owner, then those of
	/// each <c>group</c>, <c>because</c> and <c>note</c> track in track order.
	/// </summary>
	public IReadOnlyList<StateOverlay> Overlays { get; }

	/// <summary>
	/// The elements the focus lights from just after each time, the first at 0, and whether the view moves in on them.
	/// Empty when no track focuses.
	/// </summary>
	public IReadOnlyList<FocusChange> Focus { get; }

	/// <summary>Whether a close focus moves the view.</summary>
	public bool MovesView
	{
		get
		{
			for (var i = 0; i < Focus.Count; i++)
			{
				if (Focus[i].Close)
				{
					return true;
				}
			}

			return false;
		}
	}

	/// <summary>Whether an overlay is drawn on a node, a participant, an edge or a message, which grows the root by <see cref="StateDrawing.Margin"/>.</summary>
	public bool HasElementOverlays
	{
		get
		{
			for (var i = 0; i < Overlays.Count; i++)
			{
				if (Overlays[i].OnElement && Overlays[i].Kind != StateOverlayKind.Region && !Overlays[i].InElement)
				{
					return true;
				}
			}

			return false;
		}
	}

	/// <summary>The overlays of the element with the id, in drawing order.</summary>
	public IReadOnlyList<StateOverlay> Of(string ownerId) => _byOwner.TryGetValue(ownerId, out var list) ? list : [];

	/// <summary>The overlay with the id, or <c>null</c>.</summary>
	public StateOverlay? Find(string id) => _byId.GetValueOrDefault(id);

	/// <summary>
	/// Whether the animation has a track of <c>role</c>, <c>badge</c>, <c>count</c>, <c>meter</c>, <c>focus</c>,
	/// <c>callout</c>, <c>group</c>, <c>because</c>, <c>cut</c>, <c>ghost</c>, <c>replicas</c> or <c>note</c>.
	/// </summary>
	public static bool HasStates(DiagramAnimation animation)
	{
		ArgumentNullException.ThrowIfNull(animation);
		var tracks = animation.Tracks;
		for (var i = 0; i < tracks.Count; i++)
		{
			if (IsState(tracks[i].Property))
			{
				return true;
			}
		}

		return false;
	}

	public static bool IsState(AnimationProperty property) => property is AnimationProperty.Role or AnimationProperty.Badge or AnimationProperty.Count
		or AnimationProperty.Meter or AnimationProperty.Focus or AnimationProperty.Callout or AnimationProperty.Group or AnimationProperty.Because or AnimationProperty.Note
		or AnimationProperty.Cut or AnimationProperty.Ghost or AnimationProperty.Replicas or AnimationProperty.Text or AnimationProperty.Caret;

	/// <summary>
	/// The lowering of <paramref name="animation"/>'s state tracks. A focus dims the elements of <paramref name="scope"/>
	/// it does not light, and without a scope dims nothing.
	/// </summary>
	public static AnimationStates Lower(DiagramAnimation animation, AnimationScope? scope = null)
	{
		ArgumentNullException.ThrowIfNull(animation);
		var owners = new List<AnimationElement>();
		var byElement = new Dictionary<(string, AnimationProperty), List<AnimationTrack>>();
		var spanning = new List<AnimationTrack>();
		var focused = new List<(AnimationElement Element, List<AnimationTrack> Tracks)>();
		foreach (var track in animation.Tracks)
		{
			if (!IsState(track.Property))
			{
				continue;
			}

			if (track.Property is AnimationProperty.Group or AnimationProperty.Because or AnimationProperty.Note)
			{
				spanning.Add(track);
				continue;
			}

			if (track.Property == AnimationProperty.Focus)
			{
				foreach (var element in track.Elements)
				{
					var index = focused.FindIndex(f => f.Element == element);
					if (index < 0)
					{
						focused.Add((element, [track]));
					}
					else
					{
						focused[index].Tracks.Add(track);
					}
				}

				continue;
			}

			foreach (var element in track.Elements)
			{
				if (!owners.Contains(element))
				{
					owners.Add(element);
				}

				if (!byElement.TryGetValue((element.Id, track.Property), out var tracks))
				{
					byElement[(element.Id, track.Property)] = tracks = [];
				}

				tracks.Add(track);
			}
		}

		var overlays = new List<StateOverlay>();
		foreach (var owner in owners)
		{
			foreach (var property in StateProperties)
			{
				if (byElement.TryGetValue((owner.Id, property), out var tracks))
				{
					AddOverlays(overlays, owner, property, Combine(tracks), animation.Duration);
				}
			}
		}

		var numbers = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (var track in spanning)
		{
			AddSpanning(overlays, track, numbers, animation.Duration);
		}

		var lowered = new List<AnimationTrack>();
		foreach (var track in animation.Tracks)
		{
			if (!IsState(track.Property))
			{
				lowered.Add(track);
			}
		}

		foreach (var overlay in overlays)
		{
			if (Opacity(overlay, animation.Duration) is { } track)
			{
				lowered.Add(track);
			}
		}

		var lines = new List<(AnimationElement Element, Timeline Line)>(focused.Count);
		foreach (var (element, tracks) in focused)
		{
			lines.Add((element, Combine(tracks)));
		}

		var focus = FocusLowering.Changes(lines, scope, animation.Duration);
		if (scope is not null && focus.Count > 0)
		{
			foreach (var track in animation.Tracks)
			{
				if (track.Travel is { Link: not null } travel)
				{
					foreach (var link in track.Elements)
					{
						lowered.Add(AnimationMessages.LinkTrack(track.Target, link, travel));
					}
				}
			}

			lowered = FocusLowering.Dim(lowered, focus, scope, overlays, animation.Duration);
			lowered = FocusLowering.Light(lowered, focus, scope, overlays, animation.Duration);
		}

		return new AnimationStates(animation with { Tracks = lowered }, overlays, focus);
	}

	/// <summary>The overlays of a <c>group</c>, <c>because</c> or <c>note</c> track: one per value it shows, owned by its first element.</summary>
	private static void AddSpanning(List<StateOverlay> overlays, AnimationTrack track, Dictionary<string, int> numbers, TimeSpan duration)
	{
		if (track.Elements.Count == 0 || (track.Property == AnimationProperty.Because && track.Elements.Count != 2))
		{
			return;
		}

		var line = Before(Line(track), duration);
		var values = Values(line);
		var owner = track.Elements[0];
		var (what, kind) = track.Property switch
		{
			AnimationProperty.Group => ("group", StateOverlayKind.Group),
			AnimationProperty.Note => ("note", StateOverlayKind.Note),
			_ => ("because", StateOverlayKind.Because),
		};
		foreach (var note in Distinct(values, static value => value as AnimationNote))
		{
			var key = owner.Id + "~" + what;
			var number = numbers.GetValueOrDefault(key);
			numbers[key] = number + 1;
			var overlay = new StateOverlay(key + "-" + number.ToString(CultureInfo.InvariantCulture), owner, kind)
			{
				Members = track.Elements,
				Role = note.Role,
				Text = note.Text,
			};
			overlay.Initial = line.Initial == note;
			var shown = overlay.Initial;
			var ever = shown;
			foreach (var (at, value) in line.Changes)
			{
				var now = value == note;
				if (now != shown)
				{
					overlay.Changes.Add((at, now));
					shown = now;
					ever |= now;
				}
			}

			if (ever)
			{
				overlays.Add(overlay);
			}
		}
	}

	/// <summary><paramref name="line"/> without its changes at <paramref name="duration"/> and after.</summary>
	private static Timeline Before(Timeline line, TimeSpan duration)
	{
		var changes = new List<(TimeSpan At, AnimationValue Value)>();
		foreach (var change in line.Changes)
		{
			if (change.At < duration)
			{
				changes.Add(change);
			}
		}

		return new Timeline(line.Initial, changes);
	}

	/// <summary>The initial value of <paramref name="line"/> and the value of each change, in order.</summary>
	private static List<AnimationValue> Values(Timeline line)
	{
		var values = new List<AnimationValue>(line.Changes.Count + 1) { line.Initial };
		foreach (var (_, value) in line.Changes)
		{
			values.Add(value);
		}

		return values;
	}

	/// <summary>The values of <paramref name="values"/> that <paramref name="pick"/> gives as a <typeparamref name="T"/>, each once, in the order they first come.</summary>
	private static List<T> Distinct<T>(List<AnimationValue> values, Func<AnimationValue, T?> pick)
		where T : AnimationValue
	{
		var seen = new HashSet<T>();
		var distinct = new List<T>();
		foreach (var value in values)
		{
			if (pick(value) is { } typed && seen.Add(typed))
			{
				distinct.Add(typed);
			}
		}

		return distinct;
	}

	/// <summary>A value that holds from just after each change, and <see cref="Initial"/> before the first.</summary>
	internal sealed class Timeline(AnimationValue initial, List<(TimeSpan At, AnimationValue Value)> changes)
	{
		public AnimationValue Initial { get; } = initial;

		public List<(TimeSpan At, AnimationValue Value)> Changes { get; } = changes;

		public AnimationValue At(TimeSpan time)
		{
			var value = Initial;
			foreach (var (at, changed) in Changes)
			{
				if (at >= time)
				{
					break;
				}

				value = changed;
			}

			return value;
		}
	}

	/// <summary>
	/// One timeline of several tracks of a property on an element, as a player reads them: at each time the value of
	/// the track whose keys span it, else of the last one that ended before it, else of the first one.
	/// </summary>
	private static Timeline Combine(List<AnimationTrack> tracks)
	{
		var lines = new List<(AnimationTrack Track, Timeline Line)>(tracks.Count);
		foreach (var track in tracks)
		{
			lines.Add((track, Line(track)));
		}

		if (lines.Count == 1)
		{
			return lines[0].Line;
		}

		var seen = new HashSet<TimeSpan>();
		var points = new List<TimeSpan>();
		foreach (var (_, line) in lines)
		{
			foreach (var (at, _) in line.Changes)
			{
				if (seen.Add(at))
				{
					points.Add(at);
				}
			}
		}

		points.Sort();
		if (points.Count == 0)
		{
			return lines[0].Line;
		}

		var initial = ValueAt(points[0]);
		var changes = new List<(TimeSpan, AnimationValue)>();
		var last = initial;
		foreach (var point in points)
		{
			var value = ValueAt(point + TimeSpan.FromTicks(1));
			if (!value.Equals(last))
			{
				changes.Add((point, value));
				last = value;
			}
		}

		return new Timeline(initial, changes);

		AnimationValue ValueAt(TimeSpan time)
		{
			(AnimationTrack Track, Timeline Line)? spanning = null, ended = null, first = null;
			foreach (var line in lines)
			{
				var (track, _) = line;
				if (track.Begin <= time && time <= track.End)
				{
					spanning = line;
				}
				else if (track.End < time && (ended is null || track.End >= ended.Value.Track.End))
				{
					ended = line;
				}

				if (first is null || track.Begin < first.Value.Track.Begin)
				{
					first = line;
				}
			}

			return (spanning ?? ended ?? first)!.Value.Line.At(time);
		}
	}

	/// <summary>
	/// The timeline of one track: each key's value from just after its time, a count's keys as their texts, and the
	/// rolls between two counts or two meters of the same slots.
	/// </summary>
	private static Timeline Line(AnimationTrack track)
	{
		// A node without replicas runs as one.
		var keys = track.Keyframes;
		if (track.Property == AnimationProperty.Replicas)
		{
			var replicas = new List<AnimationKeyframe>(keys.Count);
			foreach (var k in keys)
			{
				if (k.Value is AnimationNone)
				{
					var one = k with { Value = new AnimationNumber(1) };
					replicas.Add(one);
				}
				else
				{
					replicas.Add(k);
				}
			}

			keys = replicas;
		}

		var changes = new List<(TimeSpan, AnimationValue)>();
		for (var i = 0; i < keys.Count; i++)
		{
			var key = keys[i];
			var next = i + 1 < keys.Count ? keys[i + 1] : (AnimationKeyframe?)null;
			var nextValue = next?.Value;
			switch (key.Value)
			{
				case AnimationNumber from when nextValue is AnimationNumber to:
					var stackSpan = next!.Value.At - key.At;
					var stacked = Rolls(Math.Abs(to.Value - from.Value), stackSpan);
					changes.Add((key.At, from));
					for (var j = 1; j < stacked; j++)
					{
						var progress = LayeredDocument.Ease(next.Value.Ease, j / (double)stacked);
						changes.Add((key.At + TimeSpan.FromTicks(stackSpan.Ticks * j / stacked), new AnimationNumber(Math.Round(from.Value + ((to.Value - from.Value) * progress), MidpointRounding.AwayFromZero))));
					}

					break;
				case AnimationCount from when nextValue is AnimationCount to:
					var decimals = Math.Max(Decimals(from.Value), Decimals(to.Value));
					var span = next!.Value.At - key.At;
					var rolls = Rolls(Math.Abs(to.Value - from.Value) * JsMath.Pow(10, decimals), span);
					changes.Add((key.At, Text(from, from.Value, decimals)));
					for (var j = 1; j < rolls; j++)
					{
						var progress = LayeredDocument.Ease(next.Value.Ease, j / (double)rolls);
						var value = from.Value + ((to.Value - from.Value) * progress);
						changes.Add((key.At + TimeSpan.FromTicks(span.Ticks * j / rolls), Text(to, value, decimals)));
					}

					break;
				case AnimationMeter from when nextValue is AnimationMeter to && from.Slots == to.Slots:
					var meterSpan = next!.Value.At - key.At;
					var steps = Rolls(Math.Abs(to.Value - from.Value), meterSpan);
					changes.Add((key.At, from));
					for (var j = 1; j < steps; j++)
					{
						var progress = LayeredDocument.Ease(next.Value.Ease, j / (double)steps);
						var filled = (int)Math.Round(from.Value + ((to.Value - from.Value) * progress), MidpointRounding.AwayFromZero);
						changes.Add((key.At + TimeSpan.FromTicks(meterSpan.Ticks * j / steps), new AnimationMeter(filled, from.Slots)));
					}

					break;
				case AnimationCount count:
					changes.Add((key.At, Text(count, count.Value, Decimals(count.Value))));
					break;
				default:
					changes.Add((key.At, key.Value));
					break;
			}
		}

		var initial = changes[0].Item2;
		var kept = new List<(TimeSpan, AnimationValue)>();
		var last = initial;
		foreach (var (at, value) in changes)
		{
			if (!value.Equals(last))
			{
				kept.Add((at, value));
				last = value;
			}
		}

		return new Timeline(initial, kept);
	}

	private static int Rolls(double distance, TimeSpan span)
	{
		var rolls = (int)Math.Min(Math.Ceiling(distance), MaxRolls);
		var fit = span.Ticks / ShortestRoll.Ticks;
		return (int)Math.Max(1, Math.Min(rolls, fit));
	}

	// A count's text, as a badge of its role, which a count overlay draws.
	private static AnimationBadge Text(AnimationCount count, double value, int decimals)
	{
		var rounded = Math.Round(value, decimals, MidpointRounding.AwayFromZero);
		var text = (rounded == 0 ? 0 : rounded).ToString("F" + decimals.ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);
		var unit = count.Unit;
		if (unit.Length > 0)
		{
			text += char.IsLetter(unit[0]) ? " " + unit : unit;
		}

		return new AnimationBadge(text, count.Role);
	}

	// The digits after the point of the shortest text of the number.
	private static int Decimals(double value)
	{
		var text = JsNumber.ToString(value);
		var dot = text.IndexOf('.', StringComparison.Ordinal);
		return dot < 0 || text.Contains('e', StringComparison.Ordinal) ? 0 : Math.Min(text.Length - dot - 1, 6);
	}

	private static void AddOverlays(List<StateOverlay> overlays, AnimationElement owner, AnimationProperty property, Timeline line, TimeSpan duration)
	{
		// A change at the end of the cycle or after it is never drawn.
		line = Before(line, duration);
		var values = Values(line);
		var link = owner.Kind is AnimationElementKind.Edge or AnimationElementKind.Message;
		var counter = 0;
		switch (property)
		{
			case AnimationProperty.Role:
				foreach (var role in Distinct(values, static value => value as AnimationRoleValue))
				{
					Add(new StateOverlay(Name(link ? "link" : "mark"), owner, link ? StateOverlayKind.Link : StateOverlayKind.Ring) { Role = role.Role }, v => v == role);
				}

				break;
			case AnimationProperty.Badge or AnimationProperty.Count:
				var kind = property == AnimationProperty.Badge ? StateOverlayKind.Badge : StateOverlayKind.Count;
				foreach (var badge in Distinct(values, static value => value as AnimationBadge))
				{
					Add(new StateOverlay(Name(property == AnimationProperty.Badge ? "badge" : "count"), owner, kind) { Role = badge.Role, Text = badge.Text }, v => v == badge);
				}

				break;
			case AnimationProperty.Callout:
				foreach (var note in Distinct(values, static value => value as AnimationNote))
				{
					Add(new StateOverlay(Name("callout"), owner, StateOverlayKind.Callout) { Role = note.Role, Text = note.Text }, v => v == note);
				}

				break;
			case AnimationProperty.Text:
				foreach (var text in Distinct(values, static value => value as AnimationText))
				{
					Add(new StateOverlay(Name("text"), owner, StateOverlayKind.Text) { Text = text.Text }, v => v == text);
				}

				break;
			case AnimationProperty.Caret:
				foreach (var caret in Distinct(values, static value => value as AnimationNumber))
				{
					Add(new StateOverlay(Name("caret"), owner, StateOverlayKind.Caret) { Characters = (int)caret.Value }, v => v == caret);
				}

				break;
			case AnimationProperty.Cut or AnimationProperty.Ghost:
				var cut = property == AnimationProperty.Cut;
				Add(new StateOverlay(Name(cut ? "cut" : "ghost"), owner, cut ? StateOverlayKind.Cut : StateOverlayKind.Ghost), v => v is AnimationOn);
				break;
			case AnimationProperty.Replicas:
				var numbers = new List<int>();
				foreach (var value in values)
				{
					if (value is AnimationNumber n)
					{
						numbers.Add((int)n.Value);
					}
				}

				var most = numbers[0];
				foreach (var number in numbers)
				{
					most = Math.Max(most, number);
				}

				for (var copy = 1; copy <= Math.Min(most - 1, MaxStacked); copy++)
				{
					var place = copy;
					Add(new StateOverlay(Name("replica"), owner, StateOverlayKind.Replica) { Slot = place }, v => v is AnimationNumber n && n.Value > place);
				}

				var tags = new HashSet<int>();
				foreach (var number in numbers)
				{
					if (number <= 1 || !tags.Add(number))
					{
						continue;
					}

					var tag = number;
					Add(new StateOverlay(Name("replicas"), owner, StateOverlayKind.Replicas) { Text = "×" + tag.ToString(CultureInfo.InvariantCulture) }, v => v is AnimationNumber n && (int)n.Value == tag);
				}

				break;
			default:
				var sizes = new HashSet<int>();
				foreach (var value in values)
				{
					if (value is not AnimationMeter meter || !sizes.Add(meter.Slots))
					{
						continue;
					}

					var slots = meter.Slots;
					Add(new StateOverlay(Name("meter"), owner, StateOverlayKind.Meter) { Slots = slots }, v => v is AnimationMeter m && m.Slots == slots);
					for (var slot = 1; slot <= slots; slot++)
					{
						var place = slot;
						Add(
							new StateOverlay(Name("slot"), owner, StateOverlayKind.Slot)
							{
								Slots = slots,
								Slot = slot,
								Role = slot * 4 > slots * 3 ? AnimationRole.Warn : AnimationRole.Info,
							},
							v => v is AnimationMeter m && m.Slots == slots && m.Value >= place);
					}
				}

				break;
		}

		string Name(string what) => owner.Id + "~" + what + "-" + (counter++).ToString(CultureInfo.InvariantCulture);

		void Add(StateOverlay overlay, Func<AnimationValue, bool> shows)
		{
			overlay.Initial = shows(line.Initial);
			var shown = overlay.Initial;
			var ever = shown;
			foreach (var (at, value) in line.Changes)
			{
				var now = shows(value);
				if (now != shown)
				{
					overlay.Changes.Add((at, now));
					shown = now;
					ever |= now;
				}
			}

			if (ever)
			{
				overlays.Add(overlay);
			}
		}
	}

	/// <summary>
	/// The opacity track that steps an overlay in and out, from its value at each change to the other one
	/// <see cref="Step"/> later, or <c>null</c> when it always shows.
	/// </summary>
	private static AnimationTrack? Opacity(StateOverlay overlay, TimeSpan duration)
	{
		if (overlay.Changes.Count == 0)
		{
			return null;
		}

		var keys = new List<AnimationKeyframe>();
		var shown = overlay.Initial;
		foreach (var (at, now) in overlay.Changes)
		{
			if (keys.Count > 0 && at <= keys[^1].At)
			{
				var merged = keys[^1] with { Value = Number(now) };
				keys[^1] = merged;
			}
			else
			{
				keys.Add(new AnimationKeyframe(at, Number(shown), AnimationEase.Linear));
				keys.Add(new AnimationKeyframe(at + Step < duration ? at + Step : duration, Number(now), AnimationEase.Linear));
			}

			shown = now;
		}

		var element = new AnimationElement(overlay.Id, AnimationElementKind.Overlay);
		return new AnimationTrack
		{
			Target = overlay.Id,
			Elements = [element],
			Property = AnimationProperty.Opacity,
			Keyframes = keys,
			Begin = keys[0].At,
			End = keys[^1].At,
		};

		static AnimationNumber Number(bool shown) => new(shown ? 1 : 0);
	}
}
