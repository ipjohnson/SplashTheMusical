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

	/// <summary>The index in <see cref="MockupTexts"/> of an <c>li</c>'s marker, or -1. It is drawn and not laid out.</summary>
	public int Marker { get; set; } = -1;
}

/// <summary>
/// CSS's cascade over a mockup's tree: for each element the declarations of the rules that match it, in the order of
/// specificity and then of the tags' defaults, the preset and the source, then the element's own <c>style</c>.
/// Inherited properties and custom properties come from the parent. A declaration drawn as near as the subset can,
/// and a selector of a moment such as <c>:hover</c>, is the warning <c>Approximated</c> once, however many elements
/// and frames it reaches.
/// </summary>
internal sealed class MockupCascade
{
	private readonly List<(MockupSelector Selector, MockupRule Rule, int Order)> _rules = [];
	private readonly List<(int Specificity, int Order, MockupRule Rule)> _matches = [];
	private readonly HashSet<MockupDeclaration> _approximated = [];
	private readonly Action<MermaidDiagnostic> _report;
	private readonly int _sourceStart;
	private readonly bool[] _sourceMatched;

	public MockupCascade(MockupDocument document, Action<MermaidDiagnostic>? report = null)
	{
		_report = report ?? (static _ => { });
		Add(MockupPresets.TagRules);
		Add(MockupPresets.Rules(document.Preset));
		_sourceStart = _rules.Count;
		Add(document.Rules);
		_sourceMatched = new bool[_rules.Count - _sourceStart];
		foreach (var rule in document.Rules)
		{
			foreach (var selector in rule.Selectors)
			{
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
	}

	/// <summary>The selectors of the source's <c>style</c> that matched no element of any tree this cascade built.</summary>
	public List<MockupSelector> Unmatched()
	{
		var unmatched = new List<MockupSelector>();
		for (var i = 0; i < _sourceMatched.Length; i++)
		{
			// A selector of a moment is the warning Approximated instead.
			if (!_sourceMatched[i] && _rules[_sourceStart + i].Selector.Moment is null)
			{
				unmatched.Add(_rules[_sourceStart + i].Selector);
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
		var variables = MockupPresets.Variables(document.Preset, dark);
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
		AddChildren(root, document.Body, state);
		return root;
	}

	private void Add(IReadOnlyList<MockupRule> rules)
	{
		foreach (var rule in rules)
		{
			foreach (var selector in rule.Selectors)
			{
				_rules.Add((selector, rule, _rules.Count));
			}
		}
	}

	private void AddChildren(MockupNode parent, List<MockupElement> elements, MockupState? state)
	{
		for (var i = 0; i < elements.Count; i++)
		{
			var element = elements[i];
			var node = new MockupNode
			{
				Element = element,
				Parent = parent,
				Classes = element.Classes,
				Index = i,
				Siblings = elements.Count,
				Style = parent.Style.Inherit(),
			};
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

			// A select's options are what it shows and not boxes.
			if (element.Tag != "select")
			{
				AddChildren(node, element.Children, state);
			}
		}
	}

	private void Compute(MockupNode node, List<MockupDeclaration> own)
	{
		_matches.Clear();
		foreach (var (selector, rule, order) in _rules)
		{
			if (selector.Matches(node))
			{
				if (order >= _sourceStart)
				{
					_sourceMatched[order - _sourceStart] = true;
				}

				_matches.Add((selector.Specificity, order, rule));
			}
		}

		_matches.Sort(static (a, b) => a.Specificity != b.Specificity ? a.Specificity.CompareTo(b.Specificity) : a.Order.CompareTo(b.Order));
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
						throw new MermaidParseException(MockupProblems.Error(problem.Code, problem.Message, declaration.Line, declaration.Column));
					}
					else if (approximated is not null && _approximated.Add(declaration))
					{
						_report(MockupProblems.Warning(MockupProblems.Approximated, approximated, declaration.Line, declaration.Column));
					}
				}
			}
		}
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
		new(MockupProblems.Error(MockupProblems.InvalidValue, message, declaration.Line, declaration.Column));
}
