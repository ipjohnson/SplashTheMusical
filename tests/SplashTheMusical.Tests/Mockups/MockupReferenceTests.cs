using System.Globalization;
using SplashTheMusical.IconPacks;
using SplashTheMusical.Mockups;

namespace SplashTheMusical.Tests.Mockups;

/// <summary>
/// <see cref="Mockup.Reference"/>, the page <c>stm mockup --reference</c> prints, names every tag, attribute, selector
/// and property the parser takes and nothing it refuses. Each test probes the parser with names an agent writes by
/// habit, and compares what it takes with what the page prints.
/// </summary>
public class MockupReferenceTests
{
	private static readonly string[] HtmlTags =
	[
		"a", "abbr", "address", "article", "aside", "audio", "b", "blockquote", "body", "br", "button", "canvas", "caption", "cite",
		"code", "col", "dd", "details", "dialog", "div", "dl", "dt", "em", "fieldset", "figcaption", "figure", "footer", "form", "h1",
		"h2", "h3", "h4", "h5", "h6", "head", "header", "hr", "html", "i", "icon", "iframe", "img", "input", "kbd", "label", "legend",
		"li", "link", "main", "mark", "menu", "nav", "ol", "optgroup", "option", "output", "p", "picture", "pre", "progress", "q", "s",
		"section", "select", "slot", "small", "span", "strong", "sub", "summary", "sup", "svg", "table", "tbody", "td", "template",
		"textarea", "tfoot", "th", "thead", "time", "tr", "u", "ul", "video",
	];

	private static readonly string[] HtmlAttributes =
	[
		"alt", "aria-label", "checked", "children", "class", "cols", "colspan", "data", "disabled", "each", "for", "height", "href",
		"id", "if", "in", "label", "max", "min", "multiple", "name", "onclick", "placeholder", "role", "rows", "rowspan", "selected",
		"slot", "src", "style", "tabindex", "target", "text", "title", "type", "value", "width",
	];

	private static readonly string[] CssProperties =
	[
		"align-content", "align-items", "align-self", "animation", "appearance", "aspect-ratio", "backdrop-filter", "background",
		"background-clip", "background-color", "background-image", "background-position", "background-repeat", "background-size",
		"border", "border-bottom", "border-bottom-color", "border-bottom-left-radius", "border-bottom-right-radius",
		"border-bottom-style", "border-bottom-width", "border-collapse", "border-color", "border-image", "border-left",
		"border-left-color", "border-left-style", "border-left-width", "border-radius", "border-right", "border-right-color",
		"border-right-style", "border-right-width", "border-spacing", "border-style", "border-top", "border-top-color",
		"border-top-left-radius", "border-top-right-radius", "border-top-style", "border-top-width", "border-width", "bottom",
		"box-shadow", "box-sizing", "clear", "clip-path", "color", "column-count", "column-gap", "content", "cursor", "direction",
		"display", "fill", "filter", "flex", "flex-basis", "flex-direction", "flex-flow", "flex-grow", "flex-shrink", "flex-wrap",
		"float", "font", "font-family", "font-size", "font-stretch", "font-style", "font-variant", "font-weight", "gap", "grid",
		"grid-area", "grid-auto-columns", "grid-auto-flow", "grid-auto-rows", "grid-column", "grid-column-end", "grid-column-start",
		"grid-row", "grid-template", "grid-template-areas", "grid-template-columns", "grid-template-rows", "height", "inset",
		"justify-content", "justify-items", "justify-self", "left", "letter-spacing", "line-height", "list-style",
		"list-style-image", "list-style-position", "list-style-type", "margin", "margin-block", "margin-bottom", "margin-inline",
		"margin-left", "margin-right", "margin-top", "max-height", "max-width", "min-height", "min-width", "object-fit", "opacity",
		"order", "outline", "outline-color", "outline-offset", "outline-style", "outline-width", "overflow", "overflow-wrap",
		"overflow-x", "overflow-y", "padding", "padding-block", "padding-bottom", "padding-inline", "padding-left", "padding-right",
		"padding-top", "place-content", "place-items", "place-self", "pointer-events", "position", "resize", "right", "row-gap",
		"stroke", "table-layout", "text-align", "text-decoration", "text-decoration-color", "text-indent", "text-overflow",
		"text-shadow", "text-transform", "top", "transform", "transition", "user-select", "vertical-align", "visibility",
		"white-space", "width", "will-change", "word-break", "word-spacing", "z-index", "border-", "border-top-", "padding-",
		"margin-x", "--",
	];

	private static readonly string[] CssKeywords =
	[
		"auto", "none", "normal", "inherit", "initial", "unset", "flex", "block", "inline", "inline-flex", "inline-block", "inline-grid",
		"grid", "contents", "table", "list-item", "row", "row-reverse", "column", "column-reverse", "wrap", "nowrap", "wrap-reverse",
		"start", "end", "flex-start", "flex-end", "center", "baseline", "stretch", "space-between", "space-around", "space-evenly",
		"left", "right", "justify", "static", "relative", "absolute", "fixed", "sticky", "visible", "hidden", "scroll", "clip",
		"ellipsis", "pre", "pre-wrap", "pre-line", "break-spaces", "uppercase", "lowercase", "capitalize", "underline", "overline",
		"line-through", "italic", "oblique", "bold", "bolder", "lighter", "disc", "circle", "square", "decimal", "top", "middle",
		"bottom", "text-top", "sub", "super", "solid", "dashed", "dotted", "double", "groove", "collapse",
	];

	private static readonly Mermaid Stm = new(new MermaidOptions { Limits = ResourceLimits.Default with { RenderDeadline = null } }, [Mockup.Module], icons: BundledIcons.Default);

	[VerifyTest]
	public void ThePageNamesEveryTagTheParserTakesAndNoOther()
	{
		var printed = Rows("TAGS").SelectMany(row => row.Left.Split(' ')).ToHashSet();
		var taken = printed.Concat(HtmlTags).Where(Takes).ToHashSet();

		VerifyEquivalent(printed, taken);
	}

	[VerifyTest]
	public void ThePageNamesEveryAttributeTheParserTakesAndNoOther()
	{
		var tags = Rows("TAGS").SelectMany(row => row.Left.Split(' ')).ToArray();
		var printed = Rows("ATTRIBUTES").Select(row => row.Left.Split(' ')[0]).ToHashSet();
		var taken = printed.Concat(HtmlAttributes).Where(attribute => tags.Any(tag => Takes(tag, attribute))).ToHashSet();

		VerifyEquivalent(printed, taken);
	}

	[VerifyTest]
	public void ThePageNamesTheTagsEachAttributeIsFor()
	{
		var problems = new List<string>();
		foreach (var (name, on, _) in MockupParser.AttributeTable)
		{
			foreach (var tag in on)
			{
				if (!Takes(tag, name))
				{
					problems.Add($"{name} on {tag}");
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void ThePageNamesEverySelectorTheParserTakes()
	{
		// The page's last sentence names what is refused, so the forms are the text before it.
		var section = Section("SELECTORS");
		section = section[..section.IndexOf("There is no", StringComparison.Ordinal)];
		string[] pseudo =
		[
			"root", "first-child", "last-child", "nth-child(odd)", "nth-child(even)", "nth-child(2n)", "nth-child(3)", "not(.a)", "hover",
			"focus", "focus-visible", "active", "visited", "scope", "first-of-type", "last-of-type", "nth-of-type(2)", "only-child", "empty",
			"checked", "disabled", "is(.a)", "where(.a)", "has(.a)", ":before", "placeholder",
		];
		string[] attributes = ["[type=text]", "[type=checkbox]", "[type=radio]", "[checked]", "[type=email]", "[type=date]", "[type=color]", "[type=file]", "[disabled]", "[href]", "[type]", "[value=x]"];
		var problems = new List<string>();
		foreach (var name in pseudo)
		{
			var printed = section.Contains(':' + (name.StartsWith("not(", StringComparison.Ordinal) ? "not(" : name), StringComparison.Ordinal);
			// A component's style takes every form the source's style takes, and :scope.
			if (MockupSelector.TryParse("p:" + name, out _, out _, "PlanCard") != printed)
			{
				problems.Add($":{name} is {(printed ? "printed and refused" : "taken and not printed")}");
			}
		}

		// The page prints [type=...] once, and the attribute type's row names the types.
		var types = Rows("ATTRIBUTES").Single(row => row.Left == "type").Right.Replace(" or ", ", ", StringComparison.Ordinal).Split(", ");
		foreach (var attribute in attributes)
		{
			var printed = attribute.StartsWith("[type=", StringComparison.Ordinal)
				? section.Contains("[type=...]", StringComparison.Ordinal) && types.Contains(attribute[6..^1])
				: section.Contains(attribute, StringComparison.Ordinal);
			if (MockupSelector.TryParse("input" + attribute, out _, out _) != printed)
			{
				problems.Add($"{attribute} is {(printed ? "printed and refused" : "taken and not printed")}");
			}
		}

		foreach (var (selector, mark) in new[] { ("a > b", " > "), ("a + b", " + "), ("a ~ b", " ~ "), ("*", " * "), ("a *", " * ") })
		{
			var printed = section.Contains(mark, StringComparison.Ordinal);
			if (MockupSelector.TryParse(selector, out _, out _) != printed)
			{
				problems.Add($"'{selector}' is {(printed ? "printed and refused" : "taken and not printed")}");
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void EverySelectorThePagePrintsIsTaken()
	{
		var problems = new List<string>();
		foreach (var (_, example) in MockupSelector.Forms)
		{
			var component = example.Contains(":scope", StringComparison.Ordinal) ? "PlanCard" : null;
			MockupCssReader.ReadRules($"{example} {{ color: red }}", new MockupTextPlace(1, 1, 0), [], problem => problems.Add($"{example}: {problem}"), component);
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void ThePageNamesEveryPropertyTheParserTakesAndNoOther()
	{
		var section = Section("PROPERTIES");
		var names = MockupProperties.Table.SelectMany(row => row.Names).Concat(CssProperties).Distinct();
		var problems = new List<string>();
		foreach (var name in names)
		{
			var taken = MockupProperties.Apply(new MockupStyle(), name, null) is null;
			var printed = PrintsName(section, name);
			if (taken != printed)
			{
				problems.Add($"{name} is {(printed ? "printed and refused" : "taken and not printed")}");
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void EveryValueThePagePrintsIsTaken()
	{
		var problems = new List<string>();
		foreach (var (_, names, values, _) in MockupProperties.Table)
		{
			foreach (var name in names)
			{
				foreach (var form in values.Split(" | "))
				{
					foreach (var sample in Samples(form))
					{
						if (MockupProperties.Apply(new MockupStyle(), name, sample) is { } problem)
						{
							problems.Add($"{name}: {sample} ({form}): {problem.Message}");
						}
					}
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void APropertyOfKeywordsTakesTheKeywordsThePagePrintsAndNoOther()
	{
		var problems = new List<string>();
		foreach (var (_, names, values, _) in MockupProperties.Table)
		{
			var keywords = values.Split(" | ");
			if (!keywords.All(k => k.All(c => char.IsAsciiLetterLower(c) || char.IsAsciiDigit(c) || c == '-')))
			{
				continue;
			}

			foreach (var name in names)
			{
				foreach (var keyword in CssKeywords)
				{
					var taken = MockupProperties.Apply(new MockupStyle(), name, keyword) is null;
					if (taken != keywords.Contains(keyword))
					{
						problems.Add($"{name}: {keyword} is {(taken ? "taken and not printed" : "printed and refused")}");
					}
				}
			}
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void ThePageNamesEveryClassOfEachPresetAndNoOther()
	{
		var printed = MockupPresets.ClassGroups.SelectMany(group => group.Classes).ToHashSet();
		var section = Section("PRESET CLASSES");
		var builtIn = MockupStandardTests.BodyClasses().Concat(MockupStandard.Variants).ToHashSet();

		foreach (var preset in new[] { "wireframe", "clean" })
		{
			var given = MockupPresets.Rules(preset)
				.SelectMany(rule => rule.Selectors)
				.SelectMany(selector => selector.Compounds)
				.SelectMany(compound => compound.Classes.Concat(compound.Not.SelectMany(not => not.Classes)))
				.ToHashSet();
			given.ExceptWith(builtIn.Except(printed));
			VerifyEquivalent(given, printed);
		}

		foreach (var name in printed)
		{
			section.Should().Contain($".{name}");
		}
	}

	[VerifyTest]
	public void ThePageNamesEveryCustomPropertyOfThePresets()
	{
		var section = Section("COLOURS");

		foreach (var preset in new[] { "wireframe", "clean", "none" })
		{
			foreach (var name in MockupPresets.Variables(preset, dark: false).Keys)
			{
				section.Should().Contain($"var({name})");
			}
		}
	}

	[VerifyTest]
	public void TheDefaultsThePagePrintsAreThoseOfTheCascade()
	{
		var page = Normalized(Mockup.Reference);
		var wireframe = Styles("wireframe");
		var clean = Styles("clean");
		var none = Styles("none");
		string[] headings = ["h1", "h2", "h3", "h4", "h5", "h6"];

		page.Should().Contain(
			$"{Px(wireframe[":root"].FontSize)} with a line-height of {Number(wireframe[":root"].LineHeight)} in wireframe and {Number(clean[":root"].LineHeight)} in clean, and {Px(none[":root"].FontSize)} with line-height normal in none.");
		none[":root"].LineHeight.Should().Be(0);
		clean[":root"].FontSize.Should().Be(wireframe[":root"].FontSize);
		page.Should().Contain(string.Join(", ", headings[..^1].Select(h => $"{h} {Px(wireframe[h].FontSize)}")) + $" and h6 {Px(wireframe["h6"].FontSize)}, all bold, with a line-height of {Number(wireframe["h1"].LineHeight)} in wireframe and {Number(clean["h1"].LineHeight)} in clean.");
		page.Should().Contain($"small is {Px(wireframe["small"].FontSize)}.");
		page.Should().Contain($"input and select are {Size(wireframe["input"])}, textarea {Size(wireframe["textarea"])}, a checkbox or a radio {Size(wireframe["input[type=checkbox]"])}, and img {Size(wireframe["img"])}.");
		page.Should().Contain($"Icons {Size(wireframe["icon"])} with flex: none");
		page.Should().Contain($"padding of {Px(wireframe["button"].Padding[0])} {Px(wireframe["button"].Padding[1])} in wireframe and {Px(clean["button"].Padding[0])} {Px(clean["button"].Padding[1])} in clean.");
		page.Should().Contain($"ul and ol have a padding-left of {Px(wireframe["ul"].Padding[3])}");
		page.Should().Contain($"and 1rem is {Px(wireframe[":root"].FontSize)} in wireframe and clean.");

		foreach (var preset in new[] { wireframe, clean, none })
		{
			foreach (var heading in headings)
			{
				(preset[heading].FontSize, preset[heading].FontWeight).Should().Be((wireframe[heading].FontSize, 700));
				preset[heading].LineHeight.Should().Be(preset["h1"].LineHeight);
			}

			preset["select"].Width.Should().Be(preset["input"].Width);
			preset["input[type=radio]"].Width.Should().Be(preset["input[type=checkbox]"].Width);
			(preset["strong"].FontWeight, preset["th"].FontWeight, preset["em"].Italic).Should().Be((700, 700, true));
		}

		(wireframe["button"].NoWrap, clean["button"].NoWrap).Should().Be((true, true));
	}

	[VerifyTest]
	public void TheWorkedExampleDrawsWithNoProblem()
	{
		var diagnostics = new List<MermaidDiagnostic>();

		var svg = Stm.RenderSvg(MockupReference.Example, new RenderOptions { Diagnostics = diagnostics });

		diagnostics.Should().BeEmpty($"{string.Join('\n', diagnostics)}");
		svg.Should().Contain(">Search plans<");
	}

	[VerifyTest]
	public void TheFileThePagePrintsDrawsWithNoProblem()
	{
		var registry = MockupRegistry.Build(libraries: new Dictionary<string, string> { ["app"] = "mockup\n" });
		foreach (var tree in new[] { "body", "html" })
		{
			// A source writes its tree in body or in html, and not in both.
			var source = "mockup\n" + string.Join('\n', MockupParser.BodyKeyTable.Where(row => row.Key is not ("body" or "html") || row.Key == tree).Select(row => row.Example)) + "\n";
			var diagnostics = new List<MermaidDiagnostic>();

			Stm.RenderSvg(source, new RenderOptions { Diagnostics = diagnostics, MockupRegistry = registry });

			diagnostics.Should().BeEmpty($"{string.Join('\n', diagnostics)}");
		}

		foreach (var (_, example, _) in MockupParser.BodyKeyTable)
		{
			Section("FILE").Should().Contain("\n  " + example.Replace("\n", "\n  ", StringComparison.Ordinal).Split('\n')[0]);
		}
	}

	[VerifyTest]
	public void ThePageListsEveryBuiltInComponentWithItsPropsSlotsAndClasses()
	{
		var lines = Section("BUILT-IN COMPONENTS").Split('\n');
		var problems = new List<string>();
		foreach (var component in MockupRegistry.Default.Components.Where(c => c.Library == MockupStandard.Name))
		{
			var first = Array.FindIndex(lines, line => line.StartsWith($"  {component.Name} ", StringComparison.Ordinal) || line == $"  {component.Name}");
			if (first < 0)
			{
				problems.Add($"{component.Name} is not listed");
				continue;
			}

			var block = string.Join(' ', lines.Skip(first).Take(1).Concat(lines.Skip(first + 1).TakeWhile(line => line.StartsWith(new string(' ', 25), StringComparison.Ordinal))));
			var words = block.Split([' ', ',', ';'], StringSplitOptions.RemoveEmptyEntries).ToHashSet();
			var expected = component.Props.Select(prop => prop.Default is null ? prop.Name + "*" : prop.Default.Length == 0 ? prop.Name : $"{prop.Name}={prop.Default}")
				.Concat(component.Slots.Select(slot => slot.Length == 0 ? "children" : slot))
				.Concat(MockupStandard.UseClasses.Single(c => c.Component == component.Name).Classes.Select(name => "." + name));
			problems.AddRange(expected.Where(word => !words.Contains(word)).Select(word => $"{component.Name} lacks {word}"));
		}

		problems.Should().BeEmpty($"{string.Join('\n', problems)}");
	}

	[VerifyTest]
	public void TheBuiltInComponentsExampleDrawsItsIconBesideItsLabelWithNoProblem()
	{
		var diagnostics = new List<MermaidDiagnostic>();
		var section = Section("BUILT-IN COMPONENTS");
		var start = section.IndexOf("'- ", StringComparison.Ordinal) + 1;
		var use = section[start..section.IndexOf('\'', start)];

		var svg = Stm.RenderSvg($"mockup\nbody:\n  {use}\n", new RenderOptions { Diagnostics = diagnostics });

		use.Should().Be("- Button.filled: { icon: add, text: New plan }");
		diagnostics.Should().BeEmpty($"{string.Join('\n', diagnostics)}");
		svg.Should().NotContain("#087ebf");
		svg.Should().Contain(">New plan</text>");
	}

	[VerifyTest]
	public void ThePageIsOnePageOfLinesNoWiderThanItsWidth()
	{
		var lines = Mockup.Reference.TrimEnd('\n').Split('\n');

		lines.Where(line => line.Length > MockupReference.Width).Should().BeEmpty();
		lines.Length.Should().BeLessThanOrEqualTo(250);
		Mockup.Reference.Should().EndWith("\n");
	}

	/// <summary>Whether the tag parses in the parent it needs, with no value or with a text.</summary>
	private static bool Takes(string tag)
	{
		foreach (var value in new[] { "", " x", "\n      - summary: x" })
		{
			if (Parses(Within(tag, $"- {tag}:{value}")))
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>Whether the parser reads the attribute on the tag, though its value or its tag may be a problem.</summary>
	private static bool Takes(string tag, string attribute)
	{
		var diagnostics = Diagnostics(Within(tag, $"- {tag}: {{ {attribute}: x }}"));
		return !diagnostics.Any(d => d.Code is "UnknownAttribute" or "NotBuilt" or "UnknownTag" || d.Message.StartsWith($"'{attribute}' is an attribute of", StringComparison.Ordinal));
	}

	/// <summary>A source with the element in the parent its tag needs.</summary>
	private static string Within(string tag, string element) => tag switch
	{
		"li" => $"mockup\nbody:\n  - ul:\n      {element}\n",
		"tr" or "thead" or "tbody" or "tfoot" or "caption" => $"mockup\nbody:\n  - table:\n      {element}\n",
		"option" => $"mockup\nbody:\n  - select:\n      {element}\n",
		"legend" => $"mockup\nbody:\n  - fieldset:\n      {element}\n",
		"summary" => $"mockup\nbody:\n  - details:\n      {element}\n",
		"th" or "td" => $"mockup\nbody:\n  - table:\n      - tr:\n          {element}\n",
		_ => $"mockup\nbody:\n  {element}\n",
	};

	private static bool Parses(string source) => !Diagnostics(source).Any(d => d.Severity == DiagnosticSeverity.Error);

	private static IReadOnlyList<MermaidDiagnostic> Diagnostics(string source)
	{
		Stm.TryParse(source, out _, out var diagnostics);
		return diagnostics;
	}

	/// <summary>The lines of a section of the page, from its heading to the blank line after it.</summary>
	private static string Section(string heading)
	{
		var page = Mockup.Reference;
		var start = page.IndexOf("\n" + heading, StringComparison.Ordinal);
		start.Should().BeGreaterThanOrEqualTo(0, $"the page has no heading {heading}");
		start = page.IndexOf('\n', start + 1) + 1;
		var end = page.IndexOf("\n\n", start, StringComparison.Ordinal);
		return page[start..(end < 0 ? page.Length : end + 1)];
	}

	/// <summary>The rows of a section that are a left column and its text, as the page aligns them.</summary>
	private static List<(string Left, string Right)> Rows(string heading) =>
		[.. Section(heading).Split('\n', StringSplitOptions.RemoveEmptyEntries).Select(line =>
		{
			var text = line[2..];
			var gap = text.IndexOf("  ", StringComparison.Ordinal);
			var left = gap < 0 ? text : text[..gap];
			var right = gap < 0 ? "" : text[gap..].Trim();
			if (heading == "ATTRIBUTES")
			{
				left = text.Split(' ')[0];
				right = text[(text.LastIndexOf("  ", StringComparison.Ordinal) + 2)..].Trim();
			}

			return (left, right);
		})];

	/// <summary>Whether the section prints the property as a name before a ':' or a ','.</summary>
	private static bool PrintsName(string section, string name)
	{
		for (var at = section.IndexOf(name, StringComparison.Ordinal); at >= 0; at = section.IndexOf(name, at + 1, StringComparison.Ordinal))
		{
			var before = at == 0 ? ' ' : section[at - 1];
			var after = at + name.Length < section.Length ? section[at + name.Length] : ' ';
			if (before is ' ' or '\n' && after is ':' or ',')
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>The values a form of the page stands for, with each placeholder as a value of its kind.</summary>
	private static IEnumerable<string> Samples(string form)
	{
		var value = form.Replace("<length>", "8px", StringComparison.Ordinal)
			.Replace("<%>", "50%", StringComparison.Ordinal)
			.Replace("<n>", "1", StringComparison.Ordinal)
			.Replace("<color>", "#ccc", StringComparison.Ordinal)
			.Replace("<style>", "solid", StringComparison.Ordinal)
			.Replace("<any>", "none", StringComparison.Ordinal);
		var repeat = value.IndexOf('{', StringComparison.Ordinal);
		if (repeat < 0)
		{
			return [value];
		}

		var most = value[repeat + 3] - '0';
		var one = value[..repeat];
		return [one, string.Join(' ', Enumerable.Repeat(one, most))];
	}

	/// <summary>The computed style of each tag, and of the canvas as <c>:root</c>, under a preset.</summary>
	private static Dictionary<string, MockupStyle> Styles(string preset)
	{
		var document = MockupParserTests.Parse($"""
			mockup
			preset: {preset}
			body:
			  - h1: a
			  - h2: a
			  - h3: a
			  - h4: a
			  - h5: a
			  - h6: a
			  - small: a
			  - strong: a
			  - em: a
			  - button: a
			  - input:
			  - select:
			  - textarea:
			  - input: {"{ type: checkbox }"}
			  - input: {"{ type: radio }"}
			  - img:
			  - icon: x
			  - ul:
			      - li: a
			  - table:
			      - tr:
			          - th: a
			""");
		var root = new MockupCascade(document).Root(document, dark: false);
		var styles = new Dictionary<string, MockupStyle> { [":root"] = root.Style };
		foreach (var node in root.Children.Concat(root.Children.SelectMany(child => child.Children)).Concat(root.Children.SelectMany(c => c.Children).SelectMany(c => c.Children)))
		{
			var key = node.Element!.Type is { } type ? $"input[type={type}]" : node.Tag!;
			styles.TryAdd(key, node.Style);
		}

		return styles;
	}

	private static string Normalized(string text) => string.Join(' ', text.Split((char[])[' ', '\n'], StringSplitOptions.RemoveEmptyEntries));

	private static string Px(double pixels) => Number(pixels) + "px";

	private static string Number(double value) => value.ToString(CultureInfo.InvariantCulture);

	private static string Size(MockupStyle style) => $"{Number(style.Width.Value)} x {Px(style.Height.Value)}";
}
