using System.Globalization;
using System.Text;
using SplashTheMusical.Diagrams;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Animations;

/// <summary>What the stylesheet output needs of an element an animation names, as the layout draws it.</summary>
internal readonly struct AnimationTarget(string? fill, string? stroke, string? path, double strokeWidth = 1)
{
	/// <summary>The element's own fill, which a <c>fill</c> keyframe of <c>inherit</c> returns to, or <c>null</c>.</summary>
	public string? Fill { get; } = fill;

	/// <summary>
	/// The element's own stroke, which a <c>stroke</c> keyframe of <c>inherit</c> returns to and a travel's dot and
	/// highlight are drawn in, or <c>null</c>.
	/// </summary>
	public string? Stroke { get; init; } = stroke;

	/// <summary>The path data of an edge or a message, which a travel runs along, or <c>null</c>.</summary>
	public string? Path { get; } = path;

	/// <summary>The colour of a highlight of the path, or <c>null</c> for <see cref="Stroke"/>.</summary>
	public string? Highlight { get; init; }

	/// <summary>The stroke width of an edge's or a message's line, which a drawing of it takes.</summary>
	public double StrokeWidth { get; } = strokeWidth;
}

/// <summary>The parts of an element a renderer puts in a group of the element's class.</summary>
internal enum AnimationPart
{
	/// <summary>What the element draws, which every property of the element animates.</summary>
	Body,

	/// <summary>A part only the element's opacity animates, such as a participant's lifeline.</summary>
	Fade,
}

/// <summary>
/// A travel's dot and highlight, which the renderer writes after the path they run along, in the path's group. Either
/// class is <c>null</c> when the travel has no dot or no highlight.
/// </summary>
internal sealed class AnimationTravelMark(string path, string? dotClass, double radius, string? dotFill, string? highlightClass, double width,
	double opacity, string? stroke)
{
	public string Path { get; } = path;

	public string? DotClass { get; } = dotClass;

	public double Radius { get; } = radius;

	public string? DotFill { get; } = dotFill;

	public string? HighlightClass { get; } = highlightClass;

	public double Width { get; } = width;

	public double Opacity { get; } = opacity;

	public string? Stroke { get; } = stroke;
}

/// <summary>
/// The animation of a diagram in the stylesheet output, as docs/animation.md designs it: a class for each element an
/// animation names, one scoped <c>@keyframes</c> rule per animated element and property, each one cycle long with its
/// start folded into its keyframes, and the <c>metadata</c> element's JSON. With autoplay every animation plays the
/// cycle once on load, and a host repeats it as the metadata's <c>loop</c>, <c>hold</c> and <c>intro</c> say. Without
/// autoplay, and with reduced motion, every animation is paused with a delay of minus the cycle, so the browser draws
/// the final state. In print every animation is paused with a delay of minus the last step's end, so a printed page
/// shows the frame <c>FrameAtStep</c> gives for the last step.
/// </summary>
internal sealed class AnimationStylesheet
{
	/// <summary>The class of the root's <c>metadata</c> element, which holds <see cref="Metadata"/>.</summary>
	public const string MetadataClass = "stm-animation";

	/// <summary>The class of every animated group, dot and highlight, which the reduced-motion rule keeps paused.</summary>
	public const string AnimatedClass = "stm-anim";

	/// <summary>The class of every travel dot, which the reduced-motion rule hides.</summary>
	public const string DotClass = "stm-anim-dot";

	/// <summary>The class of every travel highlight.</summary>
	public const string HighlightClass = "stm-anim-trail";

	/// <summary>The time after a travel's begin at which its dot and highlight show, so the frame at the step before ends without them.</summary>
	private static readonly TimeSpan Shown = TimeSpan.FromMilliseconds(1);

	private readonly Dictionary<string, (string Body, string? Fade)> _classes = new(StringComparer.Ordinal);
	private readonly Dictionary<string, List<AnimationTravelMark>> _travels = new(StringComparer.Ordinal);
	private readonly List<CssRule> _rules = [];

	// What the reduced-motion and print rules pause: every animated group, dot and highlight, and the shapes a paint
	// track animates inside a group.
	private readonly List<CssSelector> _paused = [CssSelector.Parse("." + AnimatedClass)];
	private readonly string _svgId;
	private readonly double _duration;
	private readonly IReadOnlyList<AnimationStep> _steps;
	private readonly AnimationEnding? _ending;
	private int _keyframes;

	private AnimationStylesheet(string svgId, double duration, string metadata, IReadOnlyList<AnimationStep> steps, AnimationEnding? ending)
	{
		_svgId = svgId;
		_duration = duration;
		Metadata = metadata;
		_steps = steps;
		_ending = ending;
	}

	/// <summary>The rules of the animation: the keyframes, the element rules, the reduced-motion rule and the print rule.</summary>
	public IReadOnlyList<CssRule> Rules => _rules;

	/// <summary>The JSON text of the <c>metadata</c> element: the manifest's version, duration, autoplay, loop, hold, intro, steps and names.</summary>
	public string Metadata { get; }

	/// <summary>
	/// The text of the root's <c>desc</c>: <paramref name="accessibilityDescription"/>, the document's <c>accDescr</c>,
	/// then a line per step with its number and label, in step order, so a screen reader hears the steps once. A step
	/// whose label is blank has no line. Of an animation with endings, a line with the played ending's name comes before
	/// its own steps.
	/// </summary>
	public string Description(string? accessibilityDescription)
	{
		var text = new StringBuilder(accessibilityDescription);
		var named = _ending is null;
		for (var i = 0; i < _steps.Count; i++)
		{
			if (!named && _steps[i].Begin >= _ending!.Begin)
			{
				Line(text, "Ending: " + _ending.Name);
				named = true;
			}

			if (string.IsNullOrWhiteSpace(_steps[i].Label))
			{
				continue;
			}

			Line(text, (i + 1).ToString(CultureInfo.InvariantCulture) + ". " + _steps[i].Label);
		}

		if (!named)
		{
			Line(text, "Ending: " + _ending!.Name);
		}

		return text.ToString();

		static void Line(StringBuilder text, string line)
		{
			if (text.Length > 0)
			{
				text.Append('\n');
			}

			text.Append(line);
		}
	}

	/// <summary>The classes of the group around the part of the element with the id, or <c>null</c> when nothing animates it.</summary>
	public string? ClassOf(string elementId, AnimationPart part = AnimationPart.Body) =>
		_classes.TryGetValue(elementId, out var classes) ? part == AnimationPart.Body ? classes.Body : classes.Fade : null;

	/// <summary>The dots and highlights of the travels along the element with the id, in track order.</summary>
	public IReadOnlyList<AnimationTravelMark> Travels(string elementId) =>
		_travels.TryGetValue(elementId, out var marks) ? marks : [];

	/// <summary>
	/// Starts the group around an animated part, which carries <paramref name="classes"/>, the classes
	/// <see cref="ClassOf"/> gives, and returns whether it did. It does nothing for <c>null</c>.
	/// </summary>
	public static bool StartGroup(SvgWriter svg, string? classes)
	{
		if (classes is null)
		{
			return false;
		}

		svg.StartElement(SvgName.G);
		svg.WriteAttribute(SvgName.Class, classes);
		return true;
	}

	/// <summary>Ends the group <see cref="StartGroup"/> started, when it started one.</summary>
	public static void EndGroup(SvgWriter svg, bool started)
	{
		if (started)
		{
			svg.EndElement();
		}
	}

	/// <summary>
	/// Writes an unpainted rect four pixels round <paramref name="box"/>, the extent of a scaled element, in each group
	/// of the element. The browser scales a group about the centre of its shapes and text, and the layers of the
	/// attribute output about the centre of their shapes, so a rect that holds all of the element gives every group of
	/// it the same centre in both.
	/// </summary>
	public static void WriteExtent(SvgWriter svg, Rendering.Shapes.ShapeBounds box)
	{
		const double Room = 4;
		svg.StartElement(SvgName.Rect);
		svg.WriteAttribute(SvgName.X, box.MinX - Room);
		svg.WriteAttribute(SvgName.Y, box.MinY - Room);
		svg.WriteAttribute(SvgName.Width, box.Width + (2 * Room));
		svg.WriteAttribute(SvgName.Height, box.Height + (2 * Room));
		svg.WriteAttribute(SvgName.Fill, "none");
		svg.WriteAttribute(SvgName.Stroke, "none");
		svg.EndElement();
	}

	/// <summary>
	/// Writes the highlight and the dot of each travel along the element with the id, after its path and in its group, so
	/// they share its coordinates. The stylesheet shows them only while their travel runs.
	/// </summary>
	public void WriteTravels(SvgWriter svg, string elementId)
	{
		foreach (var mark in Travels(elementId))
		{
			var paint = mark.Stroke is { } stroke && SvgValues.IsAllowedPaint(stroke) ? stroke : null;
			if (mark.HighlightClass is { } highlight)
			{
				svg.StartElement(SvgName.Path);
				svg.WriteAttribute(SvgName.Class, highlight);
				svg.WriteAttribute("aria-hidden", "true");
				svg.WriteAttribute(SvgName.D, mark.Path);
				svg.WriteAttribute("pathLength", 1);
				svg.WriteAttribute(SvgName.Fill, "none");
				if (paint is not null)
				{
					svg.WriteAttribute(SvgName.Stroke, paint);
				}

				svg.WriteAttribute("stroke-width", mark.Width);
				svg.WriteAttribute("stroke-opacity", mark.Opacity);
				svg.WriteAttribute("stroke-linecap", "round");
				svg.WriteAttribute("stroke-dasharray", 1);
				svg.WriteAttribute("pointer-events", "none");
				svg.EndElement();
			}

			if (mark.DotClass is { } dot)
			{
				svg.StartElement("circle");
				svg.WriteAttribute(SvgName.Class, dot);
				svg.WriteAttribute("aria-hidden", "true");
				svg.WriteAttribute("r", mark.Radius);
				if (mark.DotFill is { } fill && SvgValues.IsAllowedPaint(fill))
				{
					svg.WriteAttribute(SvgName.Fill, fill);
				}

				svg.WriteAttribute(SvgName.Stroke, "none");
				svg.WriteAttribute("pointer-events", "none");
				svg.EndElement();
			}
		}
	}

	/// <summary>
	/// The animation in the stylesheet output, or <c>null</c> when it has no step to carry. <paramref name="targets"/>
	/// gives what the renderer draws of each element.
	/// </summary>
	/// <param name="autoplay">Whether the animations play on load, as <see cref="AnimationOptions.Autoplay"/> asks.</param>
	/// <param name="states">The lowering of the state tracks <paramref name="animation"/> holds, whose overlays get classes after the scope's elements.</param>
	/// <param name="messages">The lowering of the travels <paramref name="animation"/> holds, whose overlays get classes after the state overlays.</param>
	/// <param name="view">The keys of the view a close focus moves, which a group around the whole drawing plays, or none.</param>
	public static AnimationStylesheet? Build(
		DiagramAnimation animation,
		AnimationScope scope,
		Func<AnimationElement, AnimationTarget> targets,
		string svgId,
		bool autoplay,
		AnimationStates? states = null,
		AnimationMessages? messages = null,
		IReadOnlyList<ViewKey>? view = null)
	{
		ArgumentNullException.ThrowIfNull(animation);
		ArgumentNullException.ThrowIfNull(scope);
		ArgumentNullException.ThrowIfNull(targets);
		var duration = Seconds(animation.Duration);
		if (animation.Steps.Count == 0 || !(duration > 0))
		{
			return null;
		}

		var ending = animation.Endings.Count > 0 ? animation.Endings[animation.Playing] : null;
		var sheet = new AnimationStylesheet(svgId, duration, MetadataJson(animation, scope, autoplay, states, messages), animation.Steps, ending);
		sheet.AddView(view ?? [], autoplay);
		sheet.AddElements(animation, scope, targets, autoplay, states, messages);
		return sheet;
	}

	/// <summary>The classes of the group around the whole drawing that moves the view, or <c>null</c> when the view stays.</summary>
	public string? ViewClass { get; private set; }

	// The view's translate and scale about the root's origin, which map a point p to (x, y) + scale p.
	private void AddView(IReadOnlyList<ViewKey> view, bool autoplay)
	{
		if (view.Count == 0)
		{
			return;
		}

		var keys = new List<Key>();
		for (var i = 0; i < view.Count; i++)
		{
			var key = view[i];
			keys.Add(new Key(
				key.At,
				[CssDeclaration.Animated("translate", $"{Number(key.X)}px {Number(key.Y)}px"), CssDeclaration.Animated("scale", Number(key.Scale))],
				i == 0 ? "step-end" : Ease(key.Ease)));
		}

		var name = Keyframes(keys)!;
		AddRule(
			[CssSelector.Parse(".stm-anim-view")],
			[name],
			Timing(autoplay),
			[CssDeclaration.Animated("transform-box", "view-box"), CssDeclaration.Animated("transform-origin", "0 0")]);
		ViewClass = AnimatedClass + " stm-anim-view";
	}

	/// <param name="messages">The lowering of the travels <paramref name="animation"/> held, whose overlays get classes after the state overlays.</param>
	private void AddElements(DiagramAnimation animation, AnimationScope scope, Func<AnimationElement, AnimationTarget> targets, bool autoplay, AnimationStates? states, AnimationMessages? messages)
	{
		var timing = Timing(autoplay);
		var index = 0;
		var elements = new List<AnimationElement>(scope.Elements.Count);
		foreach (var element in scope.Elements)
		{
			elements.Add(element.Element);
		}

		foreach (var follower in scope.Followers)
		{
			elements.Add(follower.Element);
		}

		foreach (var layer in scope.Layers)
		{
			elements.Add(layer.Element);
		}

		foreach (var level in scope.Drill?.Elements(animation) ?? [])
		{
			elements.Add(level.Element);
		}

		foreach (var overlay in states?.Overlays ?? [])
		{
			elements.Add(new AnimationElement(overlay.Id, AnimationElementKind.Overlay));
		}

		foreach (var overlay in messages?.Overlays ?? [])
		{
			elements.Add(new AnimationElement(overlay.Id, AnimationElementKind.Overlay));
		}

		foreach (var element in elements)
		{
			var tracks = new List<AnimationTrack>();
			foreach (var track in animation.Tracks)
			{
				if (Holds(track.Elements, element))
				{
					tracks.Add(track);
				}
			}

			if (tracks.Count == 0)
			{
				continue;
			}

			var cls = "stm-anim-" + (index++).ToString(CultureInfo.InvariantCulture);
			var target = targets(element);
			var body = new List<string>();
			var fade = new List<string>();
			var paint = new List<string>();
			foreach (var property in Enum.GetValues<AnimationProperty>())
			{
				var keyed = new List<AnimationTrack>();
				foreach (var track in tracks)
				{
					if (track.Property == property && property != AnimationProperty.Travel)
					{
						keyed.Add(track);
					}
				}

				if (keyed.Count == 0 || Keyframes(Keys(keyed, property, target)) is not { } name)
				{
					continue;
				}

				switch (property)
				{
					case AnimationProperty.Opacity:
						body.Add(name);
						if (element.Kind == AnimationElementKind.Participant)
						{
							fade.Add(name);
						}

						break;
					case AnimationProperty.Translate or AnimationProperty.Scale:
						body.Add(name);
						break;
					default:
						paint.Add(name);
						break;
				}
			}

			var travels = 0;
			foreach (var track in tracks)
			{
				if (track.Property == AnimationProperty.Travel)
				{
					AddTravel(element.Id, cls, travels++, track.Travel!, Holds(track.Reversed, element), target, timing);
				}
			}

			var transforms = tracks.Exists(t => t.Property is AnimationProperty.Translate or AnimationProperty.Scale);
			AddRule([CssSelector.Parse("." + cls)], body, timing, transforms
				? [CssDeclaration.Animated("transform-box", "fill-box"), CssDeclaration.Animated("transform-origin", "50% 50%")]
				: []);
			AddRule([CssSelector.Parse("." + cls + "-fade")], fade, timing, []);
			if (paint.Count > 0)
			{
				var selectors = PaintSelectors(cls, element.Kind);
				AddRule(selectors, paint, timing, []);
				_paused.AddRange(selectors);
			}

			_classes[element.Id] = (AnimatedClass + " " + cls, fade.Count > 0 ? AnimatedClass + " " + cls + "-fade" : null);
		}

		// Paused at minus the cycle, an animation that autoplay started at 0 shows the final state too. A printed page
		// shows the frame at the last step's end.
		if (_classes.Count > 0 || ViewClass is not null)
		{
			_rules.Add(new CssReducedMotionRule(Paused(Delay())));
			_rules.Add(new CssPrintRule(Paused("-" + Number(Seconds(animation.Steps[^1].End)) + "s")));
		}
	}

	private CssStyleRule[] Paused(string delay) =>
	[
		new CssStyleRule(
			[.. _paused],
			CssDeclaration.Animated("animation-delay", delay, important: true),
			CssDeclaration.Animated("animation-play-state", "paused", important: true)),
		new CssStyleRule(CssSelector.Parse("." + DotClass), CssDeclaration.FromTheme("display", "none")),
	];

	// The shapes a paint property reaches inside an element's group, as each renderer draws them. A node's shadow or glow
	// is a group of its own with the node's classes, and a participant's is inside its group, and neither is repainted.
	private static CssSelector[] PaintSelectors(string cls, AnimationElementKind kind)
	{
		string[] selectors = kind switch
		{
			AnimationElementKind.Node => [">g:not(.stm-shadow):not(.stm-glow)>:not(.label)", ">g:not(.stm-shadow):not(.stm-glow)>:not(.label) *"],
			AnimationElementKind.Group => [">g>rect", ">g>.stm-journey-band"],
			AnimationElementKind.Participant => [">g>:not(text):not(.stm-shadow)", ">g>:not(text):not(.stm-shadow) *"],
			AnimationElementKind.Edge => [">[data-edge]"],
			AnimationElementKind.Overlay => [">g>path"],
			AnimationElementKind.Note => [">g>rect.note", ">g>.stm-seq-note"],
			AnimationElementKind.Activation => [">g>rect", ">rect"],
			_ => [">[data-et=\"message\"]", ">g>.message-line", ">g>.return-line"],
		};
		var parsed = new CssSelector[selectors.Length];
		for (var i = 0; i < selectors.Length; i++)
		{
			parsed[i] = CssSelector.Parse("." + cls + selectors[i]);
		}

		return parsed;
	}

	private static bool Holds(IReadOnlyList<AnimationElement> elements, AnimationElement element)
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

	/// <summary>
	/// A travel's dot, which runs along the path with <c>offset-path</c> and shows only while it moves, and its
	/// highlight, a copy of the path drawn up to the dot with <c>stroke-dashoffset</c> and kept until its end. A
	/// <paramref name="reverse"/> travel runs from the path's end to its start, and its highlight is drawn from the end.
	/// </summary>
	private void AddTravel(string elementId, string cls, int index, AnimationTravel travel, bool reverse, AnimationTarget target, CssDeclaration?[] timing)
	{
		if (target.Path is not { Length: > 0 } path || CssDeclaration.Animated("offset-path", $"path(\"{path}\")") is not { } offsetPath)
		{
			return;
		}

		var number = index.ToString(CultureInfo.InvariantCulture);
		var end = travel.Begin + travel.Duration;
		var ease = Ease(travel.Ease);
		string? dotClass = null;
		if (travel.Dot is not null)
		{
			var position = Keyframes(
			[
				new(travel.Begin, [CssDeclaration.Animated("offset-distance", reverse ? "100%" : "0%")], "linear"),
				new(end, [CssDeclaration.Animated("offset-distance", reverse ? "0%" : "100%")], ease),
			]);
			var shown = Keyframes(Visibility(travel.Begin + Shown, end));
			var name = $"{cls}-dot-{number}";
			AddRule([CssSelector.Parse("." + name)], [position!, shown!], timing, [offsetPath]);
			dotClass = $"{AnimatedClass} {DotClass} {name}";
		}

		string? highlightClass = null;
		if (travel.Highlight is { } highlight)
		{
			var reveal = Keyframes(
			[
				new(travel.Begin, [CssDeclaration.FromTheme("stroke-dashoffset", reverse ? "-1" : "1")], "linear"),
				new(end, [CssDeclaration.FromTheme("stroke-dashoffset", "0")], ease),
			]);
			var shown = Keyframes(Visibility(travel.Begin + Shown, highlight.Until + Shown));
			var name = $"{cls}-trail-{number}";
			AddRule([CssSelector.Parse("." + name)], [reveal!, shown!], timing, []);
			highlightClass = $"{AnimatedClass} {HighlightClass} {name}";
		}

		if (dotClass is null && highlightClass is null)
		{
			return;
		}

		if (!_travels.TryGetValue(elementId, out var marks))
		{
			_travels[elementId] = marks = [];
		}

		marks.Add(new AnimationTravelMark(
			path,
			dotClass,
			travel.Dot?.Radius ?? 0,
			travel.Dot?.Fill ?? target.Stroke,
			highlightClass,
			travel.Highlight?.Width ?? 0,
			travel.Highlight?.Opacity ?? 0,
			target.Stroke));
	}

	// Hidden before from, and visible from it until to. A to after the cycle's end is left out, so the final frame shows
	// it. Chromium gives an element with an opacity animation a layer of its own, snapped to whole pixels, which moves
	// what the layer covers by part of a pixel, so a dot and a trail show by visibility.
	private List<Key> Visibility(TimeSpan from, TimeSpan to)
	{
		List<Key> keys =
		[
			new(TimeSpan.Zero, [CssDeclaration.FromTheme("visibility", "hidden")], "step-end"),
			new(from, [CssDeclaration.FromTheme("visibility", "visible")], "step-end"),
		];
		if (Seconds(to) <= _duration)
		{
			keys.Add(new(to, [CssDeclaration.FromTheme("visibility", "hidden")], "step-end"));
		}

		return keys;
	}

	private void AddRule(CssSelector[] selectors, List<string> names, CssDeclaration?[] timing, CssDeclaration?[] declarations)
	{
		if (names.Count == 0)
		{
			return;
		}

		var all = new List<CssDeclaration?>(declarations)
		{
			CssDeclaration.Animated("animation-name", string.Join(',', names)),
		};
		all.AddRange(timing);
		_rules.Add(new CssStyleRule(selectors, [.. all]));
	}

	// Every animation is one cycle long and runs it once. Paused at minus the cycle, it shows its last frame. CSS cannot
	// wait a hold or start a repeat after the intro, so a host loops it.
	private CssDeclaration?[] Timing(bool autoplay) =>
	[
		CssDeclaration.Animated("animation-duration", Number(_duration) + "s"),
		CssDeclaration.Animated("animation-timing-function", "linear"),
		CssDeclaration.Animated("animation-delay", autoplay ? "0s" : Delay()),
		CssDeclaration.Animated("animation-iteration-count", "1"),
		CssDeclaration.Animated("animation-fill-mode", "both"),
		CssDeclaration.Animated("animation-play-state", autoplay ? "running" : "paused"),
	];

	private string Delay() => "-" + Number(_duration) + "s";

	/// <summary>A key of a keyframes rule: its time, its declarations, and the timing function of the change into it.</summary>
	private readonly struct Key(TimeSpan at, CssDeclaration?[] declarations, string timing)
	{
		public TimeSpan At { get; } = at;

		public CssDeclaration?[] Declarations { get; } = declarations;

		public string Timing { get; } = timing;
	}

	/// <summary>
	/// The keys of the tracks of one property on one element, in time order. Between two tracks the value of the first
	/// holds until the second begins.
	/// </summary>
	private static List<Key> Keys(List<AnimationTrack> tracks, AnimationProperty property, AnimationTarget target)
	{
		var order = new List<(AnimationTrack Track, int Index)>(tracks.Count);
		for (var i = 0; i < tracks.Count; i++)
		{
			order.Add((tracks[i], i));
		}

		order.Sort((a, b) => a.Track.Begin != b.Track.Begin ? a.Track.Begin.CompareTo(b.Track.Begin) : a.Index.CompareTo(b.Index));
		var keys = new List<Key>();
		foreach (var (track, _) in order)
		{
			for (var i = 0; i < track.Keyframes.Count; i++)
			{
				var keyframe = track.Keyframes[i];
				var declarations = Declarations(property, keyframe.Value, target);
				if (declarations.Length == 0)
				{
					continue;
				}

				keys.Add(new Key(keyframe.At, declarations, i == 0 ? "step-end" : Ease(keyframe.Ease)));
			}
		}

		return keys;
	}

	private static CssDeclaration[] Declarations(AnimationProperty property, AnimationValue value, AnimationTarget target)
	{
		CssDeclaration?[] declarations = property switch
		{
			AnimationProperty.Opacity when value is AnimationNumber number => [CssDeclaration.FromTheme("opacity", Number(number.Value))],
			AnimationProperty.Translate when value is AnimationPoint point => [CssDeclaration.Animated("translate", $"{Number(point.X)}px {Number(point.Y)}px")],
			AnimationProperty.Scale when value is AnimationNumber number => [CssDeclaration.Animated("scale", Number(number.Value))],
			AnimationProperty.Fill when value is AnimationColor color => [Paint("fill", color, target.Fill)],
			AnimationProperty.Stroke when value is AnimationColor color => [Paint("stroke", color, target.Stroke)],
			AnimationProperty.StrokeWidth when value is AnimationNumber number => [CssDeclaration.FromTheme("stroke-width", Number(number.Value) + "px")],
			AnimationProperty.Dash when value is AnimationDash dash =>
			[
				CssDeclaration.FromTheme("stroke-dasharray", DashArray(dash.Pattern)),
				CssDeclaration.FromTheme("stroke-dashoffset", Number(dash.Offset)),
			],
			_ => [],
		};
		var kept = new List<CssDeclaration>(declarations.Length);
		foreach (var declaration in declarations)
		{
			if (declaration is not null)
			{
				kept.Add(declaration);
			}
		}

		return [.. kept];
	}

	private static string DashArray(IReadOnlyList<double> pattern)
	{
		var numbers = new string[pattern.Count];
		for (var i = 0; i < numbers.Length; i++)
		{
			numbers[i] = Number(pattern[i]);
		}

		return string.Join(',', numbers);
	}

	// inherit is the element's own paint, which the layout gives, because a keyframe of inherit would take the parent's.
	private static CssDeclaration? Paint(string property, AnimationColor color, string? own) =>
		color.IsInherit ? own is null ? null : CssDeclaration.FromTheme(property, own) : CssDeclaration.FromTheme(property, color.Value);

	/// <summary>
	/// A scoped <c>@keyframes</c> rule of the keys, with its name, or <c>null</c> when there are none. The value before the
	/// first key is the first key's and after the last the last key's. A key's timing function is the one of the change
	/// into the next key.
	/// </summary>
	private string? Keyframes(List<Key> keys)
	{
		if (keys.Count == 0)
		{
			return null;
		}

		var frames = new List<(string Frame, CssDeclaration?[] Declarations)>();
		if (keys[0].At > TimeSpan.Zero)
		{
			frames.Add(("0%", [.. keys[0].Declarations, CssDeclaration.Animated("animation-timing-function", "linear")]));
		}

		for (var i = 0; i < keys.Count; i++)
		{
			var key = keys[i];
			frames.Add((Percent(key.At), i + 1 < keys.Count
				? [.. key.Declarations, CssDeclaration.Animated("animation-timing-function", keys[i + 1].Timing)]
				: key.Declarations));
		}

		if (Seconds(keys[^1].At) < _duration)
		{
			frames.Add(("100%", keys[^1].Declarations));
		}

		var name = _svgId + CssDeclaration.KeyframesPrefix + (_keyframes++).ToString(CultureInfo.InvariantCulture);
		_rules.Add(new CssKeyframesRule(name, frames));
		return name;
	}

	// The millionth under the key's time, so a seek to that time shows the key's value, as a seek to a step's end must.
	// A browser's progress at the seek can fall a bit short of the exact share: Chromium takes 4.8 s of 6 s as
	// 0.7999999999999999, under a key at 80%. A percentage a hair under a millionth, such as 50.04999999999999, counts
	// as that millionth. 0% and 100% stay.
	private string Percent(TimeSpan at)
	{
		var millionths = Math.Round(Math.Clamp(Seconds(at) / _duration * 100, 0, 100) * 1e6, 3);
		var percent = millionths is <= 0 or >= 100e6 ? millionths / 1e6 : (Math.Ceiling(millionths) - 1) / 1e6;
		return percent.ToString("0.######", CultureInfo.InvariantCulture) + "%";
	}

	private static string Ease(AnimationEase ease) => ease == AnimationEase.Linear
		? "linear"
		: $"cubic-bezier({Number(ease.X1)},{Number(ease.Y1)},{Number(ease.X2)},{Number(ease.Y2)})";

	private static double Seconds(TimeSpan time) => time.Ticks / (double)TimeSpan.TicksPerSecond;

	// A number without an exponent, as the animation declarations' grammar takes it.
	private static string Number(double value)
	{
		var rounded = Math.Round(value, 4, MidpointRounding.AwayFromZero);
		return rounded == 0 ? "0" : rounded.ToString("0.####", CultureInfo.InvariantCulture);
	}

	/// <summary>The JSON of the <c>metadata</c> element, whose members equal the manifest's of the same names.</summary>
	private static string MetadataJson(DiagramAnimation animation, AnimationScope scope, bool autoplay, AnimationStates? states, AnimationMessages? messages)
	{
		var json = new StringBuilder();
		json.Append("{\"version\":1,\"duration\":").Append(JsNumber.ToString(Seconds(animation.Duration)))
			.Append(",\"autoplay\":").Append(autoplay ? "true" : "false")
			.Append(",\"loop\":").Append(animation.Loop ? "true" : "false")
			.Append(",\"hold\":").Append(JsNumber.ToString(Seconds(animation.Hold)))
			.Append(",\"intro\":").Append(JsNumber.ToString(Seconds(animation.Intro)))
			.Append(",\"steps\":[");
		var named = new HashSet<string>(StringComparer.Ordinal);
		for (var i = 0; i < animation.Steps.Count; i++)
		{
			var step = animation.Steps[i];
			json.Append(i == 0 ? "{" : ",{")
				.Append("\"begin\":").Append(JsNumber.ToString(Seconds(step.Begin)))
				.Append(",\"end\":").Append(JsNumber.ToString(Seconds(step.End)))
				.Append(",\"label\":");
			String(json, step.Label);
			json.Append(",\"from\":");
			String(json, step.From);
			json.Append(",\"to\":");
			String(json, step.To);
			json.Append('}');
			if (step.From is not null)
			{
				named.Add(step.From);
			}

			if (step.To is not null)
			{
				named.Add(step.To);
			}
		}

		foreach (var track in animation.Tracks)
		{
			foreach (var element in track.Elements)
			{
				named.Add(element.Id);
			}
		}

		json.Append("],\"names\":{");
		var first = true;
		foreach (var element in scope.Elements)
		{
			if (!named.Remove(element.Element.Id))
			{
				continue;
			}

			json.Append(first ? "" : ",");
			first = false;
			String(json, element.Element.Id);
			json.Append(':');
			String(json, Label(element, scope));
		}

		foreach (var layer in scope.Layers)
		{
			if (!named.Remove(layer.Element.Id))
			{
				continue;
			}

			json.Append(first ? "" : ",");
			first = false;
			String(json, layer.Element.Id);
			json.Append(':');
			String(json, layer.Label);
		}

		foreach (var level in scope.Drill?.Elements(animation) ?? [])
		{
			if (!named.Remove(level.Element.Id))
			{
				continue;
			}

			json.Append(first ? "" : ",");
			first = false;
			String(json, level.Element.Id);
			json.Append(':');
			String(json, level.Label);
		}

		foreach (var overlay in states?.Overlays ?? [])
		{
			if (!named.Remove(overlay.Id))
			{
				continue;
			}

			json.Append(first ? "" : ",");
			first = false;
			String(json, overlay.Id);
			json.Append(':');
			String(json, LayeredDocument.StateName(scope, overlay));
		}

		foreach (var overlay in messages?.Overlays ?? [])
		{
			if (!named.Remove(overlay.Id))
			{
				continue;
			}

			json.Append(first ? "" : ",");
			first = false;
			String(json, overlay.Id);
			json.Append(':');
			String(json, LayeredDocument.OwnerName(scope, overlay.Owner));
		}

		json.Append('}');
		if (animation.Endings.Count > 0)
		{
			json.Append(",\"ending\":").Append(animation.Playing.ToString(CultureInfo.InvariantCulture)).Append(",\"endings\":[");
			for (var i = 0; i < animation.Endings.Count; i++)
			{
				var ending = animation.Endings[i];
				json.Append(i == 0 ? "{" : ",{").Append("\"name\":");
				String(json, ending.Name);
				json.Append(",\"as\":");
				String(json, ending.Role is { } role ? AnimationRoles.Name(role) : null);
				json.Append(",\"begin\":").Append(JsNumber.ToString(Seconds(ending.Begin))).Append('}');
			}

			json.Append(']');
		}

		return json.Append('}').ToString();
	}

	// An element's label, and for an edge or a message without one "from → to" with its ends' labels, as a step's label is.
	private static string Label(ScopeElement element, AnimationScope scope) =>
		element.Label.Length == 0 && element.From is not null && element.To is not null
			? $"{scope.LabelOf(element.From)} → {scope.LabelOf(element.To)}"
			: element.Label;

	private static void String(StringBuilder json, string? value)
	{
		if (value is null)
		{
			json.Append("null");
			return;
		}

		json.Append('"');
		foreach (var c in value)
		{
			switch (c)
			{
				case '"':
					json.Append("\\\"");
					break;
				case '\\':
					json.Append("\\\\");
					break;
				case '\n':
					json.Append("\\n");
					break;
				case '\r':
					json.Append("\\r");
					break;
				case '\t':
					json.Append("\\t");
					break;
				case < ' ':
					json.Append("\\u").Append(((int)c).ToString("x4", CultureInfo.InvariantCulture));
					break;
				default:
					json.Append(c);
					break;
			}
		}

		json.Append('"');
	}
}
