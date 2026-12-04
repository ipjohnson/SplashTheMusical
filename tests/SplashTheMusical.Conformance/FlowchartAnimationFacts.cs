using System.Globalization;
using System.Xml;
using System.Xml.Linq;
using SplashTheMusical.Diagrams.Flowchart;

namespace SplashTheMusical.Conformance;

/// <summary>
/// <c>edgeAnimations</c> of <c>extract.mjs</c>'s flowchart extractor over STM's SVG: each edge path's
/// <c>edge-animation-*</c> classes, the animation the path plays and the one each <c>classDef</c> rule gives, each step
/// edge's dot and highlight, the reduced-motion rule and each step badge. A browser's cascade is read from STM's own
/// stylesheet, whose rules are scoped to the SVG's id and select by classes.
/// </summary>
internal static class FlowchartAnimationFacts
{
	private static readonly XNamespace Svg = "http://www.w3.org/2000/svg";

	/// <param name="layout">The layout STM drew, whose edges name the step badges, or <c>null</c> to leave the badges' edges out.</param>
	public static void Add(List<string> facts, FlowchartDocument document, FlowchartLayout? layout, string svg)
	{
		var root = XDocument.Load(XmlReader.Create(new StringReader(svg), new XmlReaderSettings { DtdProcessing = DtdProcessing.Prohibit })).Root!;
		var scope = "#" + (string?)root.Attribute("id") + " ";
		var sheet = Stylesheet.Read(string.Concat(root.Descendants(Svg + "style").Select(s => s.Value)), scope);

		var paths = root.Descendants(Svg + "path").Where(p => (string?)p.Attribute("data-edge") == "true").ToList();
		foreach (var path in paths)
		{
			var id = Attribute(path, "data-id");
			var classes = Attribute(path, "class").Split(' ', StringSplitOptions.RemoveEmptyEntries);
			var animated = classes.Where(c => c.StartsWith("edge-animation-", StringComparison.Ordinal)).ToList();
			if (animated.Count > 0)
			{
				facts.Add(ConfigLines.Line("edge-animation", id, string.Join(' ', animated)));
			}

			if (sheet.Plays(sheet.Cascade(classes)) is { } plays)
			{
				facts.Add(ConfigLines.Line(["edge-plays", id, .. plays]));
			}
		}

		foreach (var definition in document.Classes)
		{
			var prefix = "." + definition.Id;
			var rule = sheet.StyleRules.FirstOrDefault(r => r.Selectors.Any(s => s == prefix || (s.StartsWith(prefix, StringComparison.Ordinal) && s[prefix.Length] is ' ' or '>'))
				&& sheet.Plays(r.Animation) is not null);
			if (rule is not null)
			{
				facts.Add(ConfigLines.Line(["class-plays", definition.Id, .. sheet.Plays(rule.Animation)!]));
			}
		}

		foreach (var path in paths)
		{
			StepMarks(facts, path);
		}

		foreach (var media in sheet.MediaRules)
		{
			foreach (var rule in media.Rules.Where(r => r.Selectors.Any(s => s.Contains(".edge-step-", StringComparison.Ordinal))))
			{
				facts.Add(ConfigLines.Line("media-rule", media.Condition, string.Join(", ", rule.Selectors), string.Join(' ', rule.Declarations.Select(d => $"{d.Property}: {d.Value}{(d.Important ? " !important" : "")};"))));
			}
		}

		Badges(facts, root, layout);
	}

	private static void StepMarks(List<string> facts, XElement path)
	{
		var id = Attribute(path, "data-id");
		var d = Attribute(path, "d");
		foreach (var element in path.ElementsAfterSelf())
		{
			if (element.Name == Svg + "path" && (string?)element.Attribute("data-edge") == "true")
			{
				break;
			}

			var classes = Attribute(element, "class").Split(' ');
			if (classes.Contains("edge-step-dot"))
			{
				var motion = element.Element(Svg + "animateMotion");
				var motionId = motion is null ? null : Attribute(motion, "id");
				facts.Add(ConfigLines.Line(
					"edge-step-dot",
					id,
					Attribute(element, "data-step"),
					Attribute(element, "r"),
					Attribute(element, "fill"),
					Attribute(element, "stroke"),
					Parked(element, d),
					Self(motion is null ? "" : Attribute(motion, "begin"), motionId),
					motion is null ? "" : Attribute(motion, "dur"),
					motion is null ? "" : Attribute(motion, "fill"),
					motion is not null && Attribute(motion, "path") == d ? "on-edge" : "off-edge",
					Shows(element, motionId)));
			}
			else if (classes.Contains("edge-step-highlight"))
			{
				var step = Attribute(element, "data-step");
				var shows = element.Elements(Svg + "animateTransform").Select(a => Attribute(a, "begin")).ToList();
				var dot = element.Parent!.Elements().FirstOrDefault(e => Attribute(e, "class").Split(' ').Contains("edge-step-dot")
					&& Attribute(e, "data-step") == step && e.Element(Svg + "animateMotion") is { } m && shows.Contains(Attribute(m, "id") + ".begin"));
				var motionId = dot is null ? null : Attribute(dot.Element(Svg + "animateMotion")!, "id");
				facts.Add(ConfigLines.Line(
					"edge-step-highlight",
					id,
					step,
					Attribute(element, "stroke"),
					Attribute(element, "stroke-width"),
					Attribute(element, "stroke-opacity"),
					Attribute(element, "stroke-linecap"),
					Attribute(element, "fill"),
					Parked(element, d),
					Attribute(element, "d") == d ? "on-edge" : "off-edge",
					Shows(element, motionId)));
			}
		}
	}

	// A badge carries only its step. STM writes each g.root's badges in the order of its edges, and a nested g.root, which
	// is inside its parent's nodes, before the parent's.
	private static void Badges(List<string> facts, XElement root, FlowchartLayout? layout)
	{
		var edges = new List<FlowchartEdgeDrawing>();
		void Walk(FlowchartDrawing drawing)
		{
			foreach (var node in drawing.Nodes)
			{
				if (node.Subgraph is { } subgraph)
				{
					Walk(subgraph);
				}
			}

			edges.AddRange(drawing.Edges.Where(e => e.Badge is not null));
		}

		if (layout is not null)
		{
			Walk(layout.Root);
		}

		var badges = root.Descendants(Svg + "g").Where(g => Attribute(g, "class") == "edge-step-badge").ToList();
		for (var i = 0; i < badges.Count; i++)
		{
			var badge = badges[i];
			var circle = badge.Element(Svg + "circle");
			var text = badge.Element(Svg + "text");
			facts.Add(ConfigLines.Line(
				"edge-step-badge",
				i < edges.Count ? edges[i].Id : "",
				Attribute(badge, "data-step"),
				circle is null ? "" : Attribute(circle, "r"),
				circle is null ? "" : Attribute(circle, "fill"),
				text?.Value ?? "",
				text is null ? "" : Attribute(text, "fill"),
				text is null ? "" : Attribute(text, "font-size"),
				text is null ? "" : Attribute(text, "text-anchor"),
				text is null ? "" : Attribute(text, "dominant-baseline"),
				Attribute(badge, "pointer-events")));
		}
	}

	private static string Attribute(XElement element, string name) => (string?)element.Attribute(name) ?? "";

	private static string Self(string text, string? id) => id is null ? text : text.Replace(id, "self", StringComparison.Ordinal);

	private static string Shows(XElement element, string? motionId) => string.Join(" / ", element.Elements(Svg + "animateTransform").Select(a =>
		string.Join(' ', new[] { "attributeName", "type", "values", "dur", "begin", "fill" }.Select(n => Self(Attribute(a, n), motionId)))));

	// The parked transform pathStartTranslate gives the path's first move: its numbers as the path's text writes them.
	private static string Parked(XElement element, string d)
	{
		var transform = Attribute(element, "transform");
		var data = d.Trim();
		var want = "scale(0)";
		if (data.Length > 0 && data[0] is 'M' or 'm')
		{
			var at = 1;
			while (at < data.Length && char.IsWhiteSpace(data[at]))
			{
				at++;
			}

			var x = Number(data, ref at);
			var before = at;
			while (at < data.Length && (data[at] == ',' || char.IsWhiteSpace(data[at])))
			{
				at++;
			}

			var y = at > before ? Number(data, ref at) : "";
			if (x.Length > 0 && y.Length > 0)
			{
				want = $"translate({x},{y}) scale(0)";
			}
		}

		return transform == want ? "parked" : transform;

		static string Number(string text, ref int at)
		{
			var start = at;
			if (at < text.Length && text[at] == '-')
			{
				at++;
			}

			var digits = at;
			while (at < text.Length && (char.IsAsciiDigit(text[at]) || text[at] is '.' or 'e' or 'E'))
			{
				at++;
			}

			return at == digits ? "" : text[start..at];
		}
	}

	private sealed record Declaration(string Property, string Value, bool Important);

	private sealed record StyleRule(IReadOnlyList<string> Selectors, IReadOnlyList<Declaration> Declarations)
	{
		public Declaration? Animation => Declarations.LastOrDefault(d => d.Property == "animation");
	}

	private sealed record MediaRule(string Condition, IReadOnlyList<StyleRule> Rules);

	/// <summary>STM's stylesheet: its <c>@keyframes</c> names, its style rules with the SVG's id left out, and its <c>@media</c> rules.</summary>
	private sealed class Stylesheet
	{
		public HashSet<string> Keyframes { get; } = new(StringComparer.Ordinal);

		public List<StyleRule> StyleRules { get; } = [];

		public List<MediaRule> MediaRules { get; } = [];

		public static Stylesheet Read(string css, string scope)
		{
			var sheet = new Stylesheet();
			var at = 0;
			while (at < css.Length)
			{
				var open = css.IndexOf('{', at);
				if (open < 0)
				{
					break;
				}

				var prelude = css[at..open].Trim();
				if (prelude.StartsWith("@keyframes ", StringComparison.Ordinal))
				{
					sheet.Keyframes.Add(prelude["@keyframes ".Length..].Trim());
					at = Skip(css, open);
				}
				else if (prelude.StartsWith("@media ", StringComparison.Ordinal))
				{
					var end = Skip(css, open);
					var inner = Read(css[(open + 1)..(end - 1)], scope);
					sheet.MediaRules.Add(new MediaRule(prelude["@media ".Length..].Trim(), inner.StyleRules));
					at = end;
				}
				else
				{
					var close = css.IndexOf('}', open);
					var selectors = prelude.Split(',').Select(s => s.Trim()).Select(s => s.StartsWith(scope, StringComparison.Ordinal) ? s[scope.Length..] : s).ToList();
					var declarations = new List<Declaration>();
					foreach (var text in css[(open + 1)..close].Split(';', StringSplitOptions.RemoveEmptyEntries))
					{
						var colon = text.IndexOf(':', StringComparison.Ordinal);
						if (colon < 0)
						{
							continue;
						}

						var value = text[(colon + 1)..].Trim();
						var important = value.EndsWith("!important", StringComparison.Ordinal);
						declarations.Add(new Declaration(text[..colon].Trim(), important ? value[..^"!important".Length].Trim() : value, important));
					}

					sheet.StyleRules.Add(new StyleRule(selectors, declarations));
					at = close + 1;
				}
			}

			return sheet;
		}

		// The index past the } that closes the block opened at open.
		private static int Skip(string css, int open)
		{
			var depth = 0;
			for (var i = open; i < css.Length; i++)
			{
				if (css[i] == '{')
				{
					depth++;
				}
				else if (css[i] == '}' && --depth == 0)
				{
					return i + 1;
				}
			}

			return css.Length;
		}

		/// <summary>
		/// The <c>animation</c> the cascade gives an element of <paramref name="classes"/>: of the rules whose selector is
		/// a compound of its classes, the important one before the others, then the most classes, then the last.
		/// </summary>
		public Declaration? Cascade(IReadOnlyCollection<string> classes)
		{
			Declaration? best = null;
			var (bestImportant, bestSpecificity) = (false, 0);
			foreach (var rule in StyleRules)
			{
				if (rule.Animation is not { } animation)
				{
					continue;
				}

				foreach (var selector in rule.Selectors)
				{
					var names = selector.Length > 1 && selector[0] == '.' ? selector[1..].Split('.') : [];
					if (names.Length == 0 || !names.All(n => n.Length > 0 && n.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_') && classes.Contains(n)))
					{
						continue;
					}

					// A later rule wins a tie, because the rules are read in order.
					var wins = best is null
						|| (animation.Important != bestImportant ? animation.Important : names.Length >= bestSpecificity);
					if (wins)
					{
						(best, bestImportant, bestSpecificity) = (animation, animation.Important, names.Length);
					}
				}
			}

			return best;
		}

		/// <summary>
		/// The longhands a browser computes from an <c>animation</c> shorthand, as the oracle writes them: name, duration,
		/// timing function, delay, iteration count and direction, or <c>null</c> when its name is no <c>@keyframes</c> of
		/// the SVG.
		/// </summary>
		public string[]? Plays(Declaration? animation)
		{
			if (animation is null)
			{
				return null;
			}

			string? name = null, duration = null, delay = null, timing = null, count = null, direction = null, fill = null, state = null;
			foreach (var token in animation.Value.Split(' ', StringSplitOptions.RemoveEmptyEntries))
			{
				if (Seconds(token) is { } seconds)
				{
					if (duration is null)
					{
						duration = seconds;
					}
					else
					{
						delay = seconds;
					}
				}
				else if (timing is null && token is "linear" or "ease" or "ease-in" or "ease-out" or "ease-in-out" or "step-start" or "step-end")
				{
					timing = token;
				}
				else if (count is null && (token == "infinite" || double.TryParse(token, NumberStyles.Float, CultureInfo.InvariantCulture, out _)))
				{
					count = token == "infinite" ? token : Number(double.Parse(token, CultureInfo.InvariantCulture));
				}
				else if (direction is null && token is "normal" or "reverse" or "alternate" or "alternate-reverse")
				{
					direction = token;
				}
				else if (fill is null && token is "none" or "forwards" or "backwards" or "both")
				{
					fill = token;
				}
				else if (state is null && token is "running" or "paused")
				{
					state = token;
				}
				else
				{
					name = token;
				}
			}

			return name is not null && Keyframes.Contains(name)
				? [name, duration ?? "0s", timing ?? "ease", delay ?? "0s", count ?? "1", direction ?? "normal"]
				: null;

			static string? Seconds(string token)
			{
				var ms = token.EndsWith("ms", StringComparison.Ordinal);
				var unit = ms ? 2 : token.EndsWith('s') ? 1 : 0;
				return unit > 0 && double.TryParse(token[..^unit], NumberStyles.Float, CultureInfo.InvariantCulture, out var value)
					? Number(ms ? value / 1000 : value) + "s"
					: null;
			}

			static string Number(double value) => value.ToString("R", CultureInfo.InvariantCulture);
		}
	}
}
