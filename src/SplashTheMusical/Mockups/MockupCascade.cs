using System.Text;
using SplashTheMusical.Layout.PickwickTriplets;

namespace SplashTheMusical.Mockups;

/// <summary>One box of the drawing: the canvas, an element, or the text of an element, with its computed style and its place.</summary>
internal sealed class MockupNode
{
	/// <summary>The element, or <c>null</c> for the canvas and for a text.</summary>
	public MockupElement? Element { get; init; }

	public MockupNode? Parent { get; init; }

	public string? Tag => Element?.Tag;

	public string? Id => Element?.Id;

	public List<string> Classes { get; init; } = [];

	/// <summary>How many boxes are above it: 0 for the canvas.</summary>
	public int Depth { get; init; }

	/// <summary>The roots of components' uses at or above it, the nearest last, whose components' rules may reach it.</summary>
	public IReadOnlyList<MockupNode> Scopes { get; init; } = [];

	/// <summary>The place among the elements of the parent, from 0, and how many those are.</summary>
	public int Index { get; init; }

	public int Siblings { get; init; }

	public required MockupStyle Style { get; init; }

	public List<MockupNode> Children { get; } = [];

	public PwtBox Box { get; } = new();

	/// <summary>The text's index in <see cref="MockupTexts"/>, or -1 for a box that is not a text.</summary>
	public int Run { get; init; } = -1;

	/// <summary>
	/// The index in <see cref="MockupTexts"/> of the text a control or an img shows inside its box, or -1. It is drawn
	/// and not laid out, because the box's size is its own.
	/// </summary>
	public int Shown { get; set; } = -1;

	/// <summary>Whether the node is an inline element of a line, a run, which is never a box.</summary>
	public bool IsRun { get; init; }

	/// <summary>The inline elements among the runs of an element or of a run, each with its computed style.</summary>
	public List<MockupNode> Inlines { get; } = [];

	/// <summary>The index in <see cref="MockupTexts"/> of an <c>li</c>'s marker, or -1. It is drawn and not laid out.</summary>
	public int Marker { get; set; } = -1;
}

/// <summary>
/// CSS's cascade over a mockup's tree: for each element the declarations of the rules that match it, in the order of
/// specificity, then of how near the root of the component whose rule it is, and then of the tags' defaults, the
/// preset, the libraries, the source and the components, then the element's own <c>style</c>. A rule of a component reaches only the
/// root of each use of it and what is under that root, as CSS's <c>@scope</c> does, and a rule outside a component is
/// further out than any. Inherited properties and custom properties come from the parent. A declaration drawn as near as the subset can,
/// and a selector of a moment such as <c>:hover</c>, is the warning <c>Approximated</c> once, however many elements
/// and frames it reaches.
/// </summary>
internal sealed class MockupCascade
{
	private readonly List<(MockupSelector Selector, MockupRule Rule, int Order, MockupComponent? Component)> _rules = [];

	// Each rule is in one of these, by the compound its selector ends in: its id, or else its first class, or else its
	// tag. An element can match only the rules of its own id, classes and tag and those of none of them.
	private readonly Dictionary<string, List<int>> _byId = new(StringComparer.Ordinal);
	private readonly Dictionary<string, List<int>> _byClass = new(StringComparer.Ordinal);
	private readonly Dictionary<string, List<int>> _byTag = new(StringComparer.Ordinal);
	private readonly List<int> _unkeyed = [];
	private readonly List<(int Specificity, int Proximity, int Order, MockupRule Rule)> _matches = [];
	private readonly HashSet<MockupComponent> _used = [];
	private readonly HashSet<MockupDeclaration> _approximated = [];
	private readonly Action<MermaidDiagnostic> _report;
	private readonly int _sourceStart;
	private readonly bool[] _sourceMatched;
	private readonly HashSet<MockupDeclaration> _seen = [];

	/// <summary>The declarations that give a run a property it is drawn without, each once.</summary>
	public List<(MockupDeclaration Declaration, string Tag)> RunApproximations { get; } = [];

	public MockupCascade(MockupDocument document, Action<MermaidDiagnostic>? report = null)
	{
		_report = report ?? (static _ => { });
		Add(MockupPresets.TagRules);
		Add(PresetOf(document).Rules);
		foreach (var library in document.Libraries)
		{
			Add(library.Rules);
			foreach (var component in library.Components)
			{
				if (document.Drawing.Contains(component))
				{
					Add(component.Rules, component);
				}
			}
		}

		_sourceStart = _rules.Count;
		Add(document.Rules);
		foreach (var component in document.Components)
		{
			Add(component.Rules, component);
		}

		_sourceMatched = new bool[_rules.Count - _sourceStart];
		for (var i = _sourceStart; i < _rules.Count; i++)
		{
			var selector = _rules[i].Selector;
			if (selector.Moment is { } moment)
			{
				_report(MockupProblems.Warning(
					MockupProblems.Approximated,
					$"'{selector.Text}' matches no element, because a picture shows no :{moment}.",
					selector.Line,
					selector.Column));
			}
		}
	}

	/// <summary>
	/// The selectors of the source's <c>style</c>, and of the <c>style</c> of each component a tree draws, that matched
	/// no element of any tree this cascade built, each with the name of the component whose rule it is.
	/// </summary>
	public List<(MockupSelector Selector, string? Component)> Unmatched()
	{
		var unmatched = new List<(MockupSelector, string?)>();
		for (var i = 0; i < _sourceMatched.Length; i++)
		{
			var (selector, _, _, component) = _rules[_sourceStart + i];

			// A selector of a moment is the warning Approximated instead, and a component no tree draws has nothing to match.
			if (!_sourceMatched[i] && selector.Moment is null && (component is null || _used.Contains(component)))
			{
				unmatched.Add((selector, component?.Name));
			}
		}

		return unmatched;
	}

	/// <summary>
	/// The canvas with every element under it, each with its computed style, in <paramref name="state"/>. The canvas
	/// has the state's class, and the class <c>dark</c> in a dark look, and an element whose <c>in</c> leaves the state
	/// out is not displayed. The canvas's custom properties are the preset's, with <paramref name="look"/>'s over them.
	/// </summary>
	public MockupNode Root(MockupDocument document, bool dark, MockupState? state = null, IReadOnlyDictionary<string, string>? look = null)
	{
		var variables = MockupPresets.Variables(PresetOf(document).Palette, dark);
		if (look is not null)
		{
			foreach (var (name, value) in look)
			{
				variables[name] = value;
			}
		}

		var style = new MockupStyle { Variables = variables };
		List<string> classes = dark ? ["dark"] : [];
		if (state is not null)
		{
			classes.Add(state.Class);
		}

		var root = new MockupNode { Style = style, Classes = classes };
		Compute(root, []);
		AddChildren(root, document.Drawn, state);
		return root;
	}

	/// <summary>The preset the document draws in: the registry's it was parsed with, or STM's own of its name.</summary>
	private static MockupFile PresetOf(MockupDocument document) =>
		document.PresetFile ?? MockupPresets.Own(document.Preset) ?? MockupPresets.Own(MockupPresets.Default)!;

	private void Add(IReadOnlyList<MockupRule> rules, MockupComponent? component = null)
	{
		foreach (var rule in rules)
		{
			foreach (var selector in rule.Selectors)
			{
				Index(selector, _rules.Count);
				_rules.Add((selector, rule, _rules.Count, component));
			}
		}
	}

	/// <summary>Puts the rule in the bucket of the compound its selector ends in. A selector of a moment matches no element, so it is in none.</summary>
	private void Index(MockupSelector selector, int order)
	{
		if (selector.Moment is not null)
		{
			return;
		}

		var last = selector.Compounds[selector.Compounds.Count - 1];
		if (last.Id is { } id)
		{
			Bucket(_byId, id).Add(order);
		}
		else if (last.Classes.Count > 0)
		{
			Bucket(_byClass, last.Classes[0]).Add(order);
		}
		else if (last.Tag is { } tag)
		{
			Bucket(_byTag, tag).Add(order);
		}
		else
		{
			_unkeyed.Add(order);
		}
	}

	private static List<int> Bucket(Dictionary<string, List<int>> buckets, string key)
	{
		if (!buckets.TryGetValue(key, out var bucket))
		{
			bucket = [];
			buckets[key] = bucket;
		}

		return bucket;
	}

	private void AddChildren(MockupNode parent, List<MockupElement> elements, MockupState? state)
	{
		for (var i = 0; i < elements.Count; i++)
		{
			var element = elements[i];
			var scopes = element.Components is null ? null : new List<MockupNode>(parent.Scopes);
			var node = new MockupNode
			{
				Element = element,
				Parent = parent,
				Depth = parent.Depth + 1,
				Scopes = scopes ?? parent.Scopes,
				Classes = element.Classes,
				Index = i,
				Siblings = elements.Count,
				Style = parent.Style.Inherit(),
			};
			if (scopes is not null)
			{
				scopes.Add(node);
				_used.UnionWith(element.Components!);
			}

			Compute(node, element.Style);
			if (state is not null && element.In is { } shown && !shown.Contains(state.Slug))
			{
				node.Style.DisplayNone = true;
			}

			// A dialog without open is not drawn, and a details without open shows its summary alone, whatever the rules say.
			if ((element.Tag == "dialog" && !element.Open) || (parent.Tag == "details" && !parent.Element!.Open && i > 0))
			{
				node.Style.DisplayNone = true;
			}

			parent.Children.Add(node);
			if (element.Runs is { } runs)
			{
				AddRuns(node, runs);
			}

			// A select's options are what it shows and not boxes.
			if (element.Tag != "select")
			{
				AddChildren(node, element.Children, state);
			}
		}
	}

	/// <summary>A node for each inline element among the runs, matched by the rules as an element is.</summary>
	private void AddRuns(MockupNode parent, List<MockupRun> runs)
	{
		var count = 0;
		foreach (var run in runs)
		{
			count += run.Element is null ? 0 : 1;
		}

		foreach (var run in runs)
		{
			if (run.Element is not { } element)
			{
				continue;
			}

			var node = new MockupNode
			{
				Element = element,
				Parent = parent,
				Depth = parent.Depth + 1,
				Scopes = parent.Scopes,
				Classes = element.Classes,
				Index = parent.Inlines.Count,
				Siblings = count,
				Style = parent.Style.Inherit(),
				IsRun = true,
			};
			Compute(node, []);
			parent.Inlines.Add(node);
			if (element.Runs is { } inner)
			{
				AddRuns(node, inner);
			}
		}
	}

	/// <summary>
	/// Whether a run is drawn as a declaration of <paramref name="property"/> says: it is one of a run's seven, or CSS
	/// draws nothing of it on an inline box, or its value draws nothing.
	/// </summary>
	private static bool RunTakes(string property, string value) =>
		property is "color" or "font-family" or "font-size" or "font-weight" or "font-style" or "text-decoration" or "background"
			or "background-color" or "line-height"
			or "box-sizing" or "width" or "height" or "min-width" or "min-height" or "max-width" or "max-height"
			or "flex" or "flex-grow" or "flex-shrink" or "flex-basis" or "flex-direction" or "flex-wrap" or "justify-content"
			or "align-items" or "align-self" or "gap" or "row-gap" or "column-gap" or "overflow" or "table-layout"
			or "text-align" or "text-overflow" or "list-style" or "list-style-type" or "z-index"
		|| value.Trim() is "0" or "0px" or "none" or "normal" or "auto" or "static" or "visible" or "transparent";

	private void Compute(MockupNode node, List<MockupDeclaration> own)
	{
		_matches.Clear();
		Match(node, _unkeyed);
		if (node.Id is { } id && _byId.TryGetValue(id, out var byId))
		{
			Match(node, byId);
		}

		var classes = node.Classes;
		for (var i = 0; i < classes.Count; i++)
		{
			// A class an element has twice is looked up once, so no rule matches it twice.
			if (classes.IndexOf(classes[i]) == i && _byClass.TryGetValue(classes[i], out var byClass))
			{
				Match(node, byClass);
			}
		}

		if (node.Tag is { } tag && _byTag.TryGetValue(tag, out var byTag))
		{
			Match(node, byTag);
		}

		// A nearer root wins, so the farther come first, and a rule outside a component is the farthest.
		_matches.Sort(static (a, b) =>
			a.Specificity != b.Specificity ? a.Specificity.CompareTo(b.Specificity)
			: a.Proximity != b.Proximity ? b.Proximity.CompareTo(a.Proximity)
			: a.Order.CompareTo(b.Order));
		var style = node.Style;
		var copied = false;

		// The custom properties first, then font-size, which an em of every other property is of.
		for (var pass = 0; pass < 3; pass++)
		{
			if (pass == 2 && node.Parent is null)
			{
				// A rem in the canvas's own font-size is of the initial 16px, and in every other property of the canvas's font size.
				style.RootFontSize = style.FontSize;
			}

			var custom = pass == 0;
			for (var i = 0; i <= _matches.Count; i++)
			{
				foreach (var declaration in i < _matches.Count ? _matches[i].Rule.Declarations : own)
				{
					if (declaration.Property.StartsWith("--", StringComparison.Ordinal) != custom
						|| (!custom && (declaration.Property == "font-size") != (pass == 1)))
					{
						continue;
					}

					var value = Substitute(declaration.Value, style.Variables, declaration);
					if (custom)
					{
						if (!copied)
						{
							style.Variables = new(style.Variables, StringComparer.Ordinal);
							copied = true;
						}

						style.Variables[declaration.Property] = value;
					}
					else if (MockupProperties.Apply(style, declaration.Property, value, out var approximated) is { } problem)
					{
						throw new MermaidParseException(MockupProblems.Error(problem.Code, problem.Message, declaration.Line, declaration.Column, declaration.Length, declaration.File));
					}
					else if (approximated is not null && _approximated.Add(declaration))
					{
						_report(MockupProblems.Warning(MockupProblems.Approximated, approximated, declaration.Line, declaration.Column, declaration.Length, declaration.File));
					}
					else if (node.IsRun && !RunTakes(declaration.Property, value) && _seen.Add(declaration))
					{
						RunApproximations.Add((declaration, node.Tag!));
					}
				}
			}
		}
	}

	/// <summary>Adds the rules of <paramref name="orders"/> that match the node to the matches, and marks each source rule that matches.</summary>
	private void Match(MockupNode node, List<int> orders)
	{
		foreach (var order in orders)
		{
			var (selector, rule, _, component) = _rules[order];
			if (Proximity(selector, component, node) is not { } proximity)
			{
				continue;
			}

			if (order >= _sourceStart)
			{
				_sourceMatched[order - _sourceStart] = true;
			}

			_matches.Add((selector.Specificity, proximity, order, rule));
		}
	}

	/// <summary>
	/// <see cref="int.MaxValue"/> when a rule outside a component matches the node, the boxes between the node and the
	/// nearest root of <paramref name="component"/> that a rule of it matches the node from, or <c>null</c> when it does not match.
	/// </summary>
	private static int? Proximity(MockupSelector selector, MockupComponent? component, MockupNode node)
	{
		if (component is null)
		{
			return selector.Matches(node) ? int.MaxValue : null;
		}

		for (var i = node.Scopes.Count - 1; i >= 0; i--)
		{
			var scope = node.Scopes[i];
			if (scope.Element!.Components!.Contains(component) && selector.Matches(node, scope))
			{
				return node.Depth - scope.Depth;
			}
		}

		return null;
	}

	/// <summary>The value with each <c>var(--name)</c> and <c>var(--name, fallback)</c> replaced by the custom property's value.</summary>
	private static string Substitute(string value, Dictionary<string, string> variables, MockupDeclaration declaration)
	{
		var open = value.IndexOf("var(", StringComparison.Ordinal);
		if (open < 0)
		{
			return value;
		}

		var builder = new StringBuilder();
		var rest = value.AsSpan();
		while (open >= 0)
		{
			builder.Append(rest[..open]);
			var depth = 0;
			var close = -1;
			var comma = -1;
			for (var i = open + 3; i < rest.Length && close < 0; i++)
			{
				depth += rest[i] == '(' ? 1 : rest[i] == ')' ? -1 : 0;
				if (depth == 0)
				{
					close = i;
				}
				else if (rest[i] == ',' && depth == 1 && comma < 0)
				{
					comma = i;
				}
			}

			if (close < 0)
			{
				throw Problem(declaration, $"'{value}' has a var( without its ')'.");
			}

			var name = rest[(open + 4)..(comma < 0 ? close : comma)].Trim().ToString();
			if (variables.TryGetValue(name, out var found))
			{
				builder.Append(found);
			}
			else if (comma >= 0)
			{
				builder.Append(Substitute(rest[(comma + 1)..close].Trim().ToString(), variables, declaration));
			}
			else
			{
				throw Problem(declaration, $"The custom property '{name}' is not set. Set it in a rule, such as ':root {{ {name}: ... }}', or give a fallback: var({name}, ...).");
			}

			rest = rest[(close + 1)..];
			open = rest.IndexOf("var(", StringComparison.Ordinal);
		}

		return builder.Append(rest).ToString();
	}

	private static MermaidParseException Problem(MockupDeclaration declaration, string message) =>
		new(MockupProblems.Error(MockupProblems.InvalidValue, message, declaration.Line, declaration.Column, declaration.Length, declaration.File));
}
