using System.Globalization;
using SplashTheMusical.Layout.Paths;

namespace SplashTheMusical.Animations;

/// <summary>What a message overlay draws.</summary>
internal enum MessageOverlayKind
{
	/// <summary>A travel's token: a pill with its text, or a dot, which a translate track moves along the link.</summary>
	Token,

	/// <summary>A travel's highlight: the link's path again, which a dash track draws up to the token.</summary>
	Trail,

	/// <summary>A stream: the link's path again as short dashes, which a dash track runs along it.</summary>
	Stream,

	/// <summary>A drawing or an erasing of the link: its path again, which a dash track draws or takes back.</summary>
	Draw,

	/// <summary>A copy of a task's name, which shows while a sweep grows the task.</summary>
	Name,

	/// <summary>A sweep's playhead: a line down the chart, which a translate track moves along the axis.</summary>
	Playhead,

	/// <summary>A copy of a kanban column's rect at a height a move grows it to, which fades in as the card arrives.</summary>
	Grow,

	/// <summary>A value a bar holds still at: a pill with its number beyond the end of the bar.</summary>
	Value,
}

/// <summary>
/// One drawing of a travel along a link: its token, its highlight, its stream or its drawing of the link. Its id names
/// its layer, such as <c>e1~token-0</c>. A path overlay holds the link's path in the direction the travel runs, and a
/// token the point it is drawn at, both in the link's coordinates.
/// </summary>
internal sealed class MessageOverlay(string id, AnimationElement owner, MessageOverlayKind kind)
{
	public string Id { get; } = id;

	public AnimationElement Owner { get; } = owner;

	public MessageOverlayKind Kind { get; } = kind;

	/// <summary>A token's text, empty for a dot, and its role.</summary>
	public AnimationToken Token { get; init; } = new("", null);

	/// <summary>A dot's radius.</summary>
	public double Radius { get; init; } = AnimationDot.Default.Radius;

	/// <summary>A dot's own fill, or <c>null</c> for its role's colour or the link's stroke.</summary>
	public string? Fill { get; init; }

	/// <summary>The path of a trail, a stream or a drawing.</summary>
	public string Path { get; init; } = "";

	/// <summary>Where a token is drawn before its translate moves it: the start of the path it runs along.</summary>
	public (double X, double Y) Start { get; init; }

	/// <summary>The stroke width of a path overlay.</summary>
	public double Width { get; init; }

	/// <summary>The stroke opacity of a trail.</summary>
	public double Opacity { get; init; } = 1;

	/// <summary>The link's own stroke, which a path overlay and a dot without a role take.</summary>
	public string? Stroke { get; init; }

	/// <summary>The rect a grown column's copy draws.</summary>
	public (double X, double Y, double Width, double Height) Box { get; init; }

	/// <summary>Whether a value's pill goes right of <see cref="Start"/>, beside a bar that lies, rather than above it.</summary>
	public bool Beside { get; init; }

	/// <summary>Whether a value's pill goes on the other side: left of <see cref="Start"/>, or under it.</summary>
	public bool Behind { get; init; }

	/// <summary>The place along the bar that a value's pill does not pass, or <c>null</c>.</summary>
	public double? Limit { get; init; }
}

/// <summary>
/// The travels of an animation that carry a token, become something, end short of their link, stream, or draw or erase
/// their link, lowered after the layout to what both players draw: a <see cref="MessageOverlay"/> per drawing, drawn by
/// the renderer, and its opacity, translate and dash tracks. A token's translate follows the link's path in keys a few
/// units apart, linear between them. A path overlay's dash runs a pattern of the path's length from a gap to a dash. A
/// drawing or an erasing also steps the link's own opacity, so its arrowhead lands as the drawing arrives and leaves as
/// the erasing begins. Each overlay shows from just after its travel's begin.
/// </summary>
internal sealed class AnimationMessages
{
	/// <summary>How far a token moves between two keys of its translate, in diagram units.</summary>
	public const double KeySpacing = 6;

	/// <summary>The most keys a token's translate has per travel.</summary>
	public const int MaxKeys = 64;

	/// <summary>How fast a stream's tokens move, in diagram units a second.</summary>
	public const double StreamSpeed = 60;

	/// <summary>The length of a stream's tokens along the path and their stroke width.</summary>
	public const double StreamToken = 4;

	/// <summary>How far a lost token falls as it fades.</summary>
	public const double Fall = 10;

	/// <summary>How long the highlight that stands for a cell's dashes takes to be drawn.</summary>
	private static readonly TimeSpan CellOutline = TimeSpan.FromMilliseconds(600);

	private static readonly TimeSpan Step = TimeSpan.FromMilliseconds(1);

	private readonly Dictionary<string, List<MessageOverlay>> _byOwner;

	private AnimationMessages(DiagramAnimation lowered, List<MessageOverlay> overlays, double below)
	{
		Lowered = lowered;
		Overlays = overlays;
		Below = below;
		_byOwner = new Dictionary<string, List<MessageOverlay>>(StringComparer.Ordinal);
		foreach (var overlay in overlays)
		{
			if (!_byOwner.TryGetValue(overlay.Owner.Id, out var list))
			{
				_byOwner[overlay.Owner.Id] = list = [];
			}

			list.Add(overlay);
		}
	}

	/// <summary>The animation with each lowered travel replaced, in its place, by its overlays' tracks and its link's opacity.</summary>
	public DiagramAnimation Lowered { get; }

	/// <summary>The overlays, in the order of the travels and of each travel's elements.</summary>
	public IReadOnlyList<MessageOverlay> Overlays { get; }

	/// <summary>How far the overlays reach below the layout's view box, as a column a move grows does.</summary>
	public double Below { get; }

	/// <summary>The overlays of the link with the id, in drawing order.</summary>
	public IReadOnlyList<MessageOverlay> Of(string ownerId) => _byOwner.TryGetValue(ownerId, out var list) ? list : [];

	/// <summary>Whether a travel is drawn by overlays rather than by its dot and highlight alone.</summary>
	public static bool Lowers(AnimationTravel travel) =>
		travel.Token is not null || travel.Becomes is not null || travel.Ends != AnimationTravelEnd.Arrives || travel.Stream is not null || travel.Link is not null;

	/// <summary>Whether the animation has a travel <see cref="Lowers"/> lowers.</summary>
	/// <param name="overRows">Whether a link may go on in another row, as <see cref="Diagrams.DiagramModuleBase.TravelsOverRows"/> says.</param>
	/// <param name="cells">Whether a link is a cell, as <see cref="Diagrams.DiagramModuleBase.DrawsLinksAsCells"/> says.</param>
	public static bool HasMessages(DiagramAnimation animation, bool overRows = false, bool cells = false)
	{
		ArgumentNullException.ThrowIfNull(animation);
		foreach (var track in animation.Tracks)
		{
			if ((track.Travel is { } travel && (cells || Lowers(travel) || (overRows && travel.Highlight is not null))) || (cells && RunsDashes(track)) || track.Property is AnimationProperty.Sweep or AnimationProperty.Move or AnimationProperty.Value)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// The lowering of <paramref name="animation"/>'s travels, whose links <paramref name="targets"/> gives as the layout
	/// draws them, of its sweeps along <paramref name="sweep"/>, of its moves on <paramref name="board"/> and of its values
	/// on <paramref name="bars"/>. A sweep without a chart to run along, a move without a board and a value without bars to
	/// grow are dropped.
	/// </summary>
	/// <param name="overRows">
	/// Whether a link may go on in another row. A dash starts again at each row of a path, so a highlight has an overlay for
	/// each, and no travel with one is left to the players.
	/// </param>
	/// <param name="cells">
	/// Whether a link is a cell, whose path is its outline. A dot, a token, a stream and dashes have no line to run along
	/// there, so each of them is a highlight of the outline for as long.
	/// </param>
	public static AnimationMessages Lower(
		DiagramAnimation animation,
		Func<AnimationElement, AnimationTarget> targets,
		SweepGeometry? sweep = null,
		BoardGeometry? board = null,
		IReadOnlyDictionary<string, BarGeometry>? bars = null,
		bool overRows = false,
		bool cells = false)
	{
		ArgumentNullException.ThrowIfNull(animation);
		ArgumentNullException.ThrowIfNull(targets);
		var tracks = new List<AnimationTrack>();
		var overlays = new List<MessageOverlay>();
		var counters = new Dictionary<string, int>(StringComparer.Ordinal);
		var moves = new List<AnimationTrack>();
		var merges = new List<(AnimationElement Element, List<(TimeSpan At, double Factor)> Factor)>();
		var hasLinkTracks = false;
		foreach (var track in animation.Tracks)
		{
			hasLinkTracks |= track.DrawsLink;
			if (track.Property == AnimationProperty.Move)
			{
				moves.Add(track);
			}
		}

		foreach (var track in animation.Tracks)
		{
			if (track.Property == AnimationProperty.Move)
			{
				continue;
			}

			if (track.Property == AnimationProperty.Sweep)
			{
				if (sweep is not null)
				{
					AnimationSweeps.Lower(track, sweep, tracks, overlays, Name);
				}

				continue;
			}

			if (track.Property == AnimationProperty.Value)
			{
				if (bars is not null)
				{
					AnimationBars.Lower(track, animation.Tracks, bars, tracks, overlays, merges, Name);
				}

				continue;
			}

			if (track.Travel is not { } travel)
			{
				if (!cells || !RunsDashes(track))
				{
					tracks.Add(track);
					continue;
				}

				travel = DashesAsHighlight(track, animation.Duration);
			}
			else if (cells)
			{
				travel = AsHighlight(travel);
			}
			else if (!(Lowers(travel) || (overRows && travel.Highlight is not null)))
			{
				tracks.Add(track);
				continue;
			}

			foreach (var element in track.Elements)
			{
				var target = targets(element);
				if (target.Path is not { Length: > 0 } path || PathSampler.Read(path) is not { TotalLength: > 0 } sampler)
				{
					continue;
				}

				new Travel(track, travel, element, target, path, sampler, animation.Duration, tracks, overlays, hasLinkTracks, Name).Lower();
			}
		}

		var below = moves.Count > 0 && board is not null ? AnimationMoves.Lower(moves, board, tracks, overlays, Name) : 0;
		return new AnimationMessages(animation with { Tracks = merges.Count == 0 ? tracks : FocusLowering.MergeAll(tracks, merges) }, overlays, below);

		string Name(AnimationElement owner, string kind)
		{
			var key = owner.Id + "~" + kind;
			var number = counters.GetValueOrDefault(key);
			counters[key] = number + 1;
			return key + "-" + number.ToString(CultureInfo.InvariantCulture);
		}
	}

	private static bool RunsDashes(AnimationTrack track) =>
		track.Property == AnimationProperty.Dash && track.Elements is [{ Kind: AnimationElementKind.Edge or AnimationElementKind.Message }, ..];

	/// <summary>
	/// <paramref name="travel"/> along a cell, without its dot, its tokens and its stream. What they carried gives the
	/// highlight its role. A highlight that stands for them is drawn in half of the time and stays for the rest, and a
	/// drawing of the cell needs none.
	/// </summary>
	private static AnimationTravel AsHighlight(AnimationTravel travel)
	{
		var stands = travel.Highlight is null && travel.Link is null;
		return travel with
		{
			Duration = stands ? travel.Duration / 2 : travel.Duration,
			Dot = null,
			Token = null,
			Becomes = null,
			Stream = null,
			Highlight = stands ? CellHighlight(travel.Begin + travel.Duration) : travel.Highlight,
			HighlightRole = travel.Token?.Role ?? travel.Becomes?.Role,
		};
	}

	/// <summary>The dashes of <paramref name="track"/> as a highlight that is drawn in <see cref="CellOutline"/> and stays as long as they run.</summary>
	private static AnimationTravel DashesAsHighlight(AnimationTrack track, TimeSpan duration)
	{
		var end = track.End > track.Begin ? track.End : duration;
		var span = end - track.Begin;
		return new AnimationTravel(track.Begin, span < CellOutline ? span : CellOutline, AnimationEase.Linear, null, CellHighlight(end));
	}

	private static AnimationHighlight CellHighlight(TimeSpan until) => new(AnimationReader.HighlightWidth, AnimationReader.HighlightOpacity, until);

	/// <summary>
	/// The opacity of a link that <paramref name="travel"/> draws or erases: the link and its arrowhead show as the drawing
	/// arrives, and leave as the erasing begins. <see cref="AnimationStates.Lower"/> adds the tracks where a focus multiplies
	/// them, and <see cref="Lower"/> otherwise.
	/// </summary>
	public static AnimationTrack LinkTrack(string target, AnimationElement link, AnimationTravel travel)
	{
		ArgumentNullException.ThrowIfNull(travel);
		var end = travel.Begin + travel.Duration;
		var isDraw = travel.Link == AnimationLinkChange.Draw;
		var (from, to) = isDraw ? (end - Step > travel.Begin ? end - Step : travel.Begin, end) : (travel.Begin, travel.Begin + Step);
		return new AnimationTrack
		{
			Target = target,
			Elements = [link],
			Property = AnimationProperty.Opacity,
			Keyframes = [new(from, new AnimationNumber(isDraw ? 0 : 1), AnimationEase.Linear), new(to, new AnimationNumber(isDraw ? 1 : 0), AnimationEase.Linear)],
			Begin = from,
			End = to,
			DrawsLink = true,
		};
	}

	internal static bool Holds(IReadOnlyList<AnimationElement> elements, AnimationElement element)
	{
		for (var i = 0; i < elements.Count; i++)
		{
			if (elements[i] == element)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>The lowering of one travel on one link.</summary>
	private sealed class Travel(
		AnimationTrack track,
		AnimationTravel travel,
		AnimationElement link,
		AnimationTarget target,
		string path,
		PathSampler sampler,
		TimeSpan duration,
		List<AnimationTrack> tracks,
		List<MessageOverlay> overlays,
		bool hasLinkTracks,
		Func<AnimationElement, string, string> name)
	{
		private readonly bool _reverse = Holds(track.Reversed, link);
		private readonly double _length = sampler.TotalLength;
		private readonly TimeSpan _begin = travel.Begin;
		private readonly TimeSpan _end = travel.Begin + travel.Duration;

		// The rows of a path that goes on in another one, in the direction of the travel, each with the length before it. One
		// for every other path.
		private readonly List<(string Path, double Before, double Length)> _rows = RowsOf(path, sampler.TotalLength, Holds(track.Reversed, link));

		/// <summary>The share of the path a dot or token reaches.</summary>
		private double Reach => travel.Ends switch
		{
			AnimationTravelEnd.Lost => 0.5,
			AnimationTravelEnd.Stall => 0.7,
			_ => 1,
		};

		private static List<(string Path, double Before, double Length)> RowsOf(string path, double length, bool reverse)
		{
			var starts = new List<int>();
			for (var i = 0; i < path.Length; i++)
			{
				if (path[i] == 'M')
				{
					starts.Add(i);
				}
			}

			if (starts.Count < 2)
			{
				return [(reverse ? PathData.Reverse(path) ?? path : path, 0, length)];
			}

			var rows = new List<(string Path, double Before, double Length)>(starts.Count);
			var before = 0.0;
			for (var i = 0; i < starts.Count; i++)
			{
				var at = reverse ? starts.Count - 1 - i : i;
				var row = path[starts[at]..(at + 1 < starts.Count ? starts[at + 1] : path.Length)];
				var own = PathSampler.Read(row)?.TotalLength ?? 0;
				rows.Add((reverse ? PathData.Reverse(row) ?? row : row, before, own));
				before += own;
			}

			return rows;
		}

		public void Lower()
		{
			if (travel.Link is { } change)
			{
				LowerLink(change);
			}

			if (travel.Highlight is { } highlight)
			{
				LowerTrail(highlight);
			}

			if (travel.Stream is { } rate)
			{
				LowerStream(rate);
			}

			if (travel.Token is not null || travel.Becomes is not null || travel.Dot is not null)
			{
				LowerTokens();
			}
		}

		private void LowerLink(AnimationLinkChange change)
		{
			foreach (var (row, before, length) in _rows)
			{
				var overlay = Add(new MessageOverlay(name(link, "draw"), link, MessageOverlayKind.Draw)
				{
					Path = row,
					Width = target.StrokeWidth > 0 ? target.StrokeWidth : 1,
					Stroke = target.Stroke,
				});
				var cover = Cover(length);
				Keys(overlay, AnimationProperty.Opacity, Shown(_begin, _end));
				var (from, to) = change == AnimationLinkChange.Draw ? (cover, 0.0) : (0.0, cover);
				Keys(
					overlay,
					AnimationProperty.Dash,
					_rows.Count == 1
						? [new(_begin, Dash(cover, from), AnimationEase.Linear), new(_end, Dash(cover, to), travel.Ease)]
						: Dashes(Motion(), before, length, change == AnimationLinkChange.Erase));
			}

			if (!hasLinkTracks)
			{
				tracks.Add(LinkTrack(track.Target, link, travel));
			}
		}

		private void LowerTrail(AnimationHighlight highlight)
		{
			var role = (travel.Token ?? travel.Becomes)?.Role ?? travel.HighlightRole;
			var motion = Motion();
			foreach (var (row, before, length) in _rows)
			{
				var overlay = Add(new MessageOverlay(name(link, "trail"), link, MessageOverlayKind.Trail)
				{
					Path = row,
					Width = highlight.Width,
					Opacity = highlight.Opacity,
					Stroke = target.Highlight ?? target.Stroke,
					Token = new AnimationToken("", role),
				});
				Keys(overlay, AnimationProperty.Opacity, Shown(_begin, highlight.Until));
				Keys(overlay, AnimationProperty.Dash, Dashes(motion, before, length, erases: false));
			}
		}

		/// <summary>The keys that draw a row up to the dot, or take it back from the end of the path.</summary>
		private List<AnimationKeyframe> Dashes(List<(TimeSpan At, double Along)> motion, double before, double length, bool erases)
		{
			var cover = Cover(length);
			var keys = new List<AnimationKeyframe>(motion.Count);
			foreach (var (at, run) in motion)
			{
				var along = (erases ? _length - run : run) - before;
				keys.Add(new AnimationKeyframe(at, Dash(cover, cover - (_rows.Count == 1 ? along : Math.Clamp(along, 0, length))), AnimationEase.Linear));
			}

			return keys;
		}

		// A pattern longer than the path, so a dash or a gap of it covers the whole path.
		private static double Cover(double length) => Math.Ceiling(length) + 1;

		private void LowerStream(AnimationStreamRate rate)
		{
			var overlay = Add(new MessageOverlay(name(link, "stream"), link, MessageOverlayKind.Stream)
			{
				Path = string.Concat(_rows.ConvertAll(static row => row.Path)),
				Width = StreamToken,
				Stroke = target.Stroke,
			});
			var spacing = Spacing(rate);
			var keys = _begin > TimeSpan.Zero ? Shown(_begin, _end) : _end + Step <= duration ? [new(_end, Number(1), AnimationEase.Linear), new(_end + Step, Number(0), AnimationEase.Linear)] : [];
			if (keys.Count > 0)
			{
				Keys(overlay, AnimationProperty.Opacity, keys);
			}

			var pattern = new[] { StreamToken, spacing - StreamToken };
			Keys(overlay, AnimationProperty.Dash,
			[
				new(_begin, new AnimationDash(pattern, 0), AnimationEase.Linear),
				new(_end, new AnimationDash(pattern, -Math.Round(StreamSpeed * travel.Duration.TotalSeconds, 3)), AnimationEase.Linear),
			]);
		}

		private void LowerTokens()
		{
			var start = At(0);
			var motion = Motion();
			var arrived = motion[^1];
			var translate = new List<AnimationKeyframe>(motion.Count);
			foreach (var (at, along) in motion)
			{
				translate.Add(new AnimationKeyframe(at, Offset(At(along), start), AnimationEase.Linear));
			}

			var fallen = Later(_begin + Scale(travel.Duration, 0.75), arrived.At + Step);
			if (travel.Ends == AnimationTravelEnd.Lost)
			{
				var dropped = Offset(At(arrived.Along), start);
				translate.Add(new(fallen, new AnimationPoint(dropped.X, dropped.Y + Fall), AnimationEase.EaseIn));
			}

			// What the token does after it runs: it hides as it arrives, fades as it falls, or stays where it stalled.
			List<AnimationKeyframe> Ending(TimeSpan shown) => travel.Ends switch
			{
				AnimationTravelEnd.Lost => [new(Later(arrived.At, shown), Number(1), AnimationEase.Linear), new(fallen, Number(0), AnimationEase.EaseIn)],
				AnimationTravelEnd.Stall => Hidden(Later(travel.Highlight?.Until ?? _end, shown)),
				_ => [new(Later(_end - Step, shown), Number(1), AnimationEase.Linear), new(_end, Number(0), AnimationEase.Linear)],
			};

			var first = travel.Token ?? new AnimationToken("", null);
			var middle = _begin + Scale(travel.Duration, 0.5);
			var token = Add(TokenOverlay(first, start));
			var keys = Shown(_begin, null);
			keys.AddRange(travel.Becomes is null ? Ending(_begin + Step) : Hidden(middle));
			Keys(token, AnimationProperty.Opacity, keys);
			Keys(token, AnimationProperty.Translate, translate);
			if (travel.Becomes is { } becomes)
			{
				var after = Add(TokenOverlay(becomes, start));
				var shown = new List<AnimationKeyframe> { new(middle, Number(0), AnimationEase.Linear), new(middle + Step, Number(1), AnimationEase.Linear) };
				shown.AddRange(Ending(middle + Step));
				Keys(after, AnimationProperty.Opacity, shown);
				Keys(after, AnimationProperty.Translate, translate);
			}
		}

		private MessageOverlay TokenOverlay(AnimationToken token, (double X, double Y) start) => new(name(link, "token"), link, MessageOverlayKind.Token)
		{
			Token = token,
			Radius = travel.Dot?.Radius ?? AnimationDot.Default.Radius,
			Fill = travel.Dot?.Fill,
			Start = start,
			Stroke = target.Stroke,
		};

		/// <summary>
		/// The times and the lengths along the path of the dot's run, in keys a few units apart: from the travel's begin
		/// at the travel's pace, eased, until it reaches <see cref="Reach"/>.
		/// </summary>
		private List<(TimeSpan At, double Along)> Motion()
		{
			var reach = Reach;
			var stop = reach >= 1 ? 1 : Until(reach);
			var count = (int)Math.Clamp(Math.Ceiling(reach * _length / KeySpacing), 2, MaxKeys);
			var motion = new List<(TimeSpan, double)>(count + 1);
			for (var k = 0; k <= count; k++)
			{
				var x = stop * k / count;
				var at = k == count && reach >= 1 ? _end : _begin + Scale(travel.Duration, x);
				motion.Add((at, Math.Min(LayeredDocument.Ease(travel.Ease, x), reach) * _length));
			}

			for (var row = 1; row < _rows.Count; row++)
			{
				AddRowStart(motion, _rows[row].Before);
			}

			return motion;
		}

		/// <summary>Adds the end of a row and, a step later, the start of the next one, so a token does not run from one to the other.</summary>
		private static void AddRowStart(List<(TimeSpan At, double Along)> motion, double along)
		{
			const double Beside = 0.001;
			for (var i = 1; i < motion.Count; i++)
			{
				var (from, to) = (motion[i - 1], motion[i]);
				if (from.Along < along && to.Along > along)
				{
					var at = from.At + Scale(to.At - from.At, (along - from.Along) / (to.Along - from.Along));
					motion.InsertRange(i, [(at, along - Beside), (at + Step, along + Beside)]);
					return;
				}
			}
		}

		// The share of the travel's time at which its eased progress reaches the share of the path.
		private double Until(double reach)
		{
			double low = 0, high = 1;
			for (var i = 0; i < 48; i++)
			{
				var middle = (low + high) / 2;
				if (LayeredDocument.Ease(travel.Ease, middle) < reach)
				{
					low = middle;
				}
				else
				{
					high = middle;
				}
			}

			return high;
		}

		private (double X, double Y) At(double along)
		{
			var point = sampler.PointAtLength(_reverse ? _length - along : along)!.Value;
			return (point.X, point.Y);
		}

		private static AnimationPoint Offset((double X, double Y) point, (double X, double Y) start) =>
			new(Math.Round(point.X - start.X, 3), Math.Round(point.Y - start.Y, 3));

		private MessageOverlay Add(MessageOverlay overlay)
		{
			overlays.Add(overlay);
			return overlay;
		}

		private void Keys(MessageOverlay overlay, AnimationProperty property, List<AnimationKeyframe> keys)
		{
			var kept = new List<AnimationKeyframe>(keys.Count);
			foreach (var key in keys)
			{
				if (kept.Count > 0 && key.At <= kept[^1].At)
				{
					var merged = kept[^1] with { Value = key.Value };
					kept[^1] = merged;
					continue;
				}

				kept.Add(key);
			}

			if (kept.Count == 0)
			{
				return;
			}

			tracks.Add(Track(overlay.Id, new AnimationElement(overlay.Id, AnimationElementKind.Overlay), property, kept));
		}

		/// <summary>Hidden until just after <paramref name="from"/>, then shown, and hidden again just after <paramref name="until"/> when that is within the cycle.</summary>
		private List<AnimationKeyframe> Shown(TimeSpan from, TimeSpan? until)
		{
			var keys = new List<AnimationKeyframe> { new(from, Number(0), AnimationEase.Linear), new(from + Step, Number(1), AnimationEase.Linear) };
			if (until is { } end)
			{
				keys.AddRange(Hidden(Later(end, from + Step)));
			}

			return keys;
		}

		private List<AnimationKeyframe> Hidden(TimeSpan at) => at + Step <= duration
			? [new(at, Number(1), AnimationEase.Linear), new(at + Step, Number(0), AnimationEase.Linear)]
			: [];

		private static TimeSpan Later(TimeSpan a, TimeSpan b) => a > b ? a : b;

		private static TimeSpan Scale(TimeSpan time, double factor) => TimeSpan.FromTicks((long)Math.Round(time.Ticks * factor));

		private static AnimationDash Dash(double cover, double offset) => new([cover, cover], Math.Round(offset, 3));

		private static AnimationNumber Number(double value) => new(value);

		private static double Spacing(AnimationStreamRate rate) => rate switch
		{
			AnimationStreamRate.Trickle => 48,
			AnimationStreamRate.Busy => 12,
			_ => 24,
		};

		private static AnimationTrack Track(string target, AnimationElement element, AnimationProperty property, List<AnimationKeyframe> keys) => new()
		{
			Target = target,
			Elements = [element],
			Property = property,
			Keyframes = keys,
			Begin = keys[0].At,
			End = keys[^1].At,
		};
	}
}
