using SplashTheMusical.Rendering;

namespace SplashTheMusical.Mockups;

/// <summary>One compound selector, such as <c>button.primary:first-child</c>.</summary>
internal sealed class MockupCompound
{
	public string? Tag { get; set; }

	public string? Id { get; set; }

	public List<string> Classes { get; } = [];

	public bool Root { get; set; }

	/// <summary>Whether the compound holds <c>:scope</c>, which matches only the root of the component whose rule it is.</summary>
	public bool Scope { get; set; }

	public bool FirstChild { get; set; }

	public bool LastChild { get; set; }

	/// <summary>1 for <c>:nth-child(odd)</c>, 2 for <c>:nth-child(even)</c>, and 0 for neither.</summary>
	public int Nth { get; set; }

	public List<MockupCompound> Not { get; } = [];

	/// <summary>The attribute selectors: <c>[type=...]</c> with its value, and <c>[checked]</c> with none.</summary>
	public List<(string Name, string? Value)> Attributes { get; } = [];

	/// <summary>Whether <c>&gt;</c> joins this compound to the one on its left. A space joins them without it.</summary>
	public bool Child { get; set; }

	/// <summary>The pseudo-class of a moment a picture does not show, such as <c>hover</c>, which no element is in.</summary>
	public string? Moment { get; set; }

	public bool Matches(MockupNode node, MockupNode? scope)
	{
		if (Moment is not null
			|| (Tag is not null && Tag != node.Tag)
			|| (Id is not null && Id != node.Id)
			|| (Root && node.Parent is not null)
			|| (Scope && !ReferenceEquals(node, scope)))
		{
			return false;
		}

		foreach (var name in Classes)
		{
			if (!node.Classes.Contains(name))
			{
				return false;
			}
		}

		foreach (var (name, value) in Attributes)
		{
			var holds = name == "checked" ? node.Element is not null && node.Element.Checked : node.Element?.Type is { } type && type == value;
			if (!holds)
			{
				return false;
			}
		}

		if ((FirstChild && node.Index != 0) || (LastChild && node.Index != node.Siblings - 1) || (Nth == 1 && node.Index % 2 != 0) || (Nth == 2 && node.Index % 2 != 1))
		{
			return false;
		}

		foreach (var not in Not)
		{
			if (not.Matches(node, scope))
			{
				return false;
			}
		}

		return true;
	}
}

/// <summary>
/// A selector of the mockup's subset: compounds of a tag, an id, classes, <c>[type=...]</c>, <c>[checked]</c>,
/// <c>:root</c>, <c>:first-child</c>, <c>:last-child</c>, <c>:nth-child(odd)</c>, <c>:nth-child(even)</c> and
/// <c>:not()</c>, joined by a space or <c>&gt;</c>, and in a component's <c>style</c> <c>:scope</c>. Its specificity
/// is CSS's.
/// </summary>
internal sealed class MockupSelector
{
	private const string Supported = "A selector is a tag, a .class, an #id, [type=...], [checked], :root, :first-child, :last-child, :nth-child(odd), :nth-child(even) or :not(), joined by a space or '>', and in a component's style :scope.";

	/// <summary>The pseudo-classes of a moment a picture does not show, whose selectors match no element.</summary>
	internal static readonly string[] Moments = BuildMoments();

	private static string[] BuildMoments() => ["hover", "focus", "focus-visible", "active", "visited"];

	/// <summary>The forms of a selector <see cref="TryParse"/> takes, each with an example. <see cref="MockupReference"/> prints it.</summary>
	internal static readonly (string Form, string Example)[] Forms = BuildForms();

	private static (string Form, string Example)[] BuildForms() =>
	[
		("A tag, a .class and an #id, and any compound of them", "td  .card  #main  button.primary"),
		("A descendant, and a child with '>'", ".board .card  .toolbar > button"),
		("A list of selectors, separated by commas", ".card, .panel"),
		(":root, the canvas, which carries the class of the state", ":root.state-empty .note"),
		(":scope, in a component's style, the root of each use", ":scope.selected  .state-empty :scope h3"),
		(":first-child, :last-child, :nth-child(odd) and :nth-child(even)", "tr:nth-child(even) td"),
		(":not() of one compound selector", ".item:not(.selected)"),
		("An input's [type=...], of the types the attribute type takes, and [checked]", "input[type=checkbox][checked]"),
		($"{MomentList()}: they match nothing", "button:hover"),
	];

	/// <summary><c>:hover, :focus, :focus-visible, :active and :visited</c>.</summary>
	private static string MomentList()
	{
		var names = new string[Moments.Length];
		for (var i = 0; i < names.Length; i++)
		{
			names[i] = ":" + Moments[i];
		}

		return MockupProblems.List(names);
	}

	public List<MockupCompound> Compounds { get; } = [];

	/// <summary>Whether a compound holds <c>:scope</c>, so a rule of a component is matched as written and not under its root.</summary>
	public bool HasScope { get; private set; }

	/// <summary>The pseudo-class of a moment, such as <c>hover</c>, of a compound outside <c>:not()</c>, so the selector matches no element.</summary>
	public string? Moment { get; private set; }

	/// <summary>The ids, then the classes and pseudo-classes, then the tags, each in eight bits.</summary>
	public int Specificity { get; private set; }

	/// <summary>The selector as written, and its place in the text it was read from.</summary>
	public string Text { get; set; } = "";

	public int Line { get; set; }

	public int Column { get; set; }

	public bool Matches(MockupNode node) => Matches(Compounds.Count - 1, node, null);

	/// <summary>
	/// Whether a rule of a component whose use drew <paramref name="scope"/> matches <paramref name="node"/>, which is
	/// <paramref name="scope"/> or under it, as CSS's <c>@scope</c> matches. A selector with <c>:scope</c> is matched
	/// as written, so its other compounds may match above the root. One without is read as
	/// <c>:where(:scope) selector</c>, so each of its compounds matches under the root.
	/// </summary>
	public bool Matches(MockupNode node, MockupNode scope) => Matches(Compounds.Count - 1, node, scope);

	private bool Matches(int index, MockupNode node, MockupNode? scope)
	{
		var under = scope is not null && !HasScope;
		if ((under && ReferenceEquals(node, scope)) || !Compounds[index].Matches(node, scope))
		{
			return false;
		}

		if (index == 0)
		{
			return true;
		}

		for (var up = node.Parent; up is not null && !(under && ReferenceEquals(up, scope)); up = up.Parent)
		{
			if (Matches(index - 1, up, scope))
			{
				return true;
			}

			if (Compounds[index].Child)
			{
				return false;
			}
		}

		return false;
	}

	/// <summary>Reads a selector, with <c>:scope</c> taken only when <paramref name="component"/> names the component whose <c>style</c> holds it.</summary>
	public static bool TryParse(ReadOnlySpan<char> text, out MockupSelector selector, out string error, string? component = null)
	{
		selector = new MockupSelector();
		error = "";
		var at = 0;
		var child = false;
		while (true)
		{
			while (at < text.Length && CssText.IsWhitespace(text[at]))
			{
				at++;
			}

			if (at < text.Length && text[at] == '>')
			{
				if (child || selector.Compounds.Count == 0)
				{
					error = $"'{text}' is not a selector. '>' stands between two selectors.";
					return false;
				}

				child = true;
				at++;
				continue;
			}

			if (at >= text.Length)
			{
				break;
			}

			var compound = new MockupCompound { Child = child };
			var specificity = 0;
			if (!ReadCompound(text, ref at, compound, ref specificity, component, out error))
			{
				return false;
			}

			selector.HasScope |= compound.Scope || compound.Not.Exists(static not => not.Scope);
			selector.Compounds.Add(compound);
			selector.Specificity += specificity;
			selector.Moment ??= compound.Moment;
			child = false;
		}

		if (selector.Compounds.Count == 0 || child)
		{
			error = text.Length == 0 ? "A rule needs a selector before its '{'." : $"'{text}' is not a selector. '>' stands between two selectors.";
			return false;
		}

		return true;
	}

	private static bool ReadCompound(ReadOnlySpan<char> text, ref int at, MockupCompound compound, ref int specificity, string? component, out string error)
	{
		error = "";
		var start = at;
		while (at < text.Length && !CssText.IsWhitespace(text[at]) && text[at] != '>' && text[at] != ')')
		{
			var mark = text[at];
			if (mark is '.' or '#')
			{
				var name = Name(text, at + 1);
				if (name.Length == 0 || (mark == '#' && compound.Id is not null))
				{
					error = $"'{text}' is not a selector. {Supported}";
					return false;
				}

				if (mark == '.')
				{
					compound.Classes.Add(name.ToString());
					specificity += 1 << 8;
				}
				else
				{
					compound.Id = name.ToString();
					specificity += 1 << 16;
				}

				at += 1 + name.Length;
			}
			else if (mark == '[')
			{
				var close = text[at..].IndexOf(']');
				if (close < 0 || !ReadAttribute(text.Slice(at + 1, close - 1), compound, out error))
				{
					error = error.Length > 0 ? error : $"'{text}' has a '[' without its ']'.";
					return false;
				}

				specificity += 1 << 8;
				at += close + 1;
			}
			else if (mark == ':')
			{
				var name = Name(text, at + 1);
				at += 1 + name.Length;
				specificity += 1 << 8;
				if (name is "not" or "nth-child")
				{
					var close = at < text.Length && text[at] == '(' ? text[at..].IndexOf(')') : -1;
					if (close < 0)
					{
						error = $"':{name}' needs its argument in parentheses.";
						return false;
					}

					var argument = text.Slice(at + 1, close - 1).Trim();
					at += close + 1;
					if (name is "nth-child")
					{
						compound.Nth = argument is "odd" ? 1 : argument is "even" ? 2 : 0;
						if (compound.Nth == 0)
						{
							error = $"':nth-child({argument})' is not supported. Write :nth-child(odd) or :nth-child(even).";
							return false;
						}
					}
					else
					{
						var inner = new MockupCompound();
						var innerAt = 0;
						var innerSpecificity = 0;
						if (argument.Length == 0 || !ReadCompound(argument, ref innerAt, inner, ref innerSpecificity, component, out error) || innerAt != argument.Length)
						{
							error = $"':not({argument})' is not supported. :not() takes one compound selector, such as :not(.selected).";
							return false;
						}

						compound.Not.Add(inner);
						specificity += innerSpecificity - (1 << 8);
					}
				}
				else if (name is "root")
				{
					compound.Root = true;
				}
				else if (name is "first-child")
				{
					compound.FirstChild = true;
				}
				else if (name is "last-child")
				{
					compound.LastChild = true;
				}
				else if (Array.IndexOf(Moments, name.ToString()) >= 0)
				{
					compound.Moment = name.ToString();
				}
				else if (name is "scope")
				{
					if (component is null)
					{
						error = "':scope' is the root of a component, so it is only for a component's own style, such as ':scope { gap: 8px }' in the 'style' under 'components:' and 'PlanCard:'.";
						return false;
					}

					compound.Scope = true;
				}
				else
				{
					error = $"':{name}' is not supported. {Supported}";
					return false;
				}
			}
			else if (at == start && CssText.IsNameChar(mark))
			{
				var name = Name(text, at);
				compound.Tag = name.ToString();
				specificity += 1;
				at += name.Length;
			}
			else
			{
				error = $"'{text}' is not a selector. {Supported}";
				return false;
			}
		}

		if (at == start)
		{
			error = $"'{text}' is not a selector. {Supported}";
			return false;
		}

		return true;
	}

	/// <summary>Reads what stands between <c>[</c> and <c>]</c>: <c>type=</c> and an input's type, quoted or not, or <c>checked</c>.</summary>
	private static bool ReadAttribute(ReadOnlySpan<char> inner, MockupCompound compound, out string error)
	{
		error = "";
		var equals = inner.IndexOf('=');
		var name = (equals < 0 ? inner : inner[..equals]).Trim();
		var value = equals < 0 ? ReadOnlySpan<char>.Empty : inner[(equals + 1)..].Trim();
		if (value.Length >= 2 && value[0] is '"' or '\'' && value[^1] == value[0])
		{
			value = value[1..^1];
		}

		if (name is "checked" && equals < 0)
		{
			compound.Attributes.Add(("checked", null));
			return true;
		}

		if (name is "type" && MockupElement.IsInputType(value.ToString()))
		{
			compound.Attributes.Add(("type", value.ToString()));
			return true;
		}

		error = $"'[{inner}]' is not supported. An attribute selector is [checked] or [type=...] with an input's type, such as [type=checkbox].";
		return false;
	}

	private static ReadOnlySpan<char> Name(ReadOnlySpan<char> text, int start)
	{
		var end = start;
		while (end < text.Length && CssText.IsNameChar(text[end]))
		{
			end++;
		}

		return text[start..end];
	}
}
