using CsCheck;
using SplashTheMusical.Mockups;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random mockups in the form <see cref="MockupParser"/> gives them: a tree of every tag the parser draws, three levels
/// deep, with ids, classes, text or children, <c>style</c>, <c>in</c> and the attributes of controls, images and icons,
/// and the body's <c>style</c>, <c>preset</c>, <c>canvas</c> and <c>states</c>. Texts are <see cref="GenText.Label"/>
/// text and the texts docs/mockup.md's Text in YAML says need quotes.
/// </summary>
/// <remarks>
/// The rules of <c>style</c> and the declarations of an element's <c>style</c> are read from their text by
/// <see cref="MockupCssReader"/>, as the parser reads them, so a document holds both. An element's <c>in</c> names
/// states of the document, an id is used once, and an element that holds nothing has neither text nor children.
/// </remarks>
internal static class MockupGenerator
{
	private static readonly string[] Boxes =
	[
		"div", "p", "h1", "h2", "h3", "h4", "h5", "h6", "button", "header", "nav", "main", "section", "aside", "footer", "article", "label", "span",
		"a", "strong", "em", "small",
	];

	private static readonly string[] Leaves = ["input", "select", "textarea", "img", "icon", "hr"];

	private static readonly string[] Classes = ["card", "row", "a", "b-2", "_x", "ünï", "primary"];

	private static readonly string[] Ids = ["main", "new", "x1", "dialog", "ünï"];

	/// <summary>Texts that YAML reads otherwise when they are not quoted, and texts it reads as they are.</summary>
	private static readonly string[] Quoted =
	[
		"", "Due: tomorrow", "Ends with:", "a #b", "a#b", "[x]", "{x}", "- x", "-x", "? x", ":x", "'x'", "\"x\"", "*x", "&x", "!x", "|x", ">x",
		"%x", "@x", "`x`", "1.50", "true", "null", "~", "#1", "x, y", " lead", "trail ", "a\tb", "a\nb", "\\n", "mdi:magnify",
	];

	private static readonly string[] Names = ["Empty", "List", "In Review", "in-review", "Dialog: open", "a, b", "#1 first", "日本", "-x", "[x]", "null"];

	private static readonly string[] Rules =
	[
		".a { gap: 4px }",
		"p { color: var(--muted) }",
		":root { padding: 8px 12px }",
		".row > .card:first-child { flex: 1 }",
		"input[type=checkbox][checked] { opacity: 0.5 }",
		"#main, .card { border: 1px solid #999999 }",
		"div:nth-child(even) .a:not(.b-2) { font-weight: bold }",
		"/* a comment */",
		"  .indented { margin: 0 }",
		"",
	];

	private static readonly string[] Declarations =
	[
		"gap: 4px", "width: 50%; height: 20px", "color: var(--accent)", "padding: 4px 8px;\n  margin: 0", "", "flex:1",
	];

	// A dollar sign is written $$, because $ and a letter read a field of a repeat's row.
	private static readonly Gen<string> Text = Gen.Frequency((2, GenText.Label), (1, Gen.OneOf(Quoted))).Select(Dollars);

	private static string Dollars(string text) => text.Replace("$", "$$", StringComparison.Ordinal);

	private static Gen<MockupElement> Element(int depth) =>
		from leaf in Gen.Frequency((3, Gen.Const(false)), (1, Gen.Const(true)))
		from tag in leaf ? Gen.OneOf(Leaves) : Gen.OneOf(Boxes)
		from id in Gen.OneOf(Ids).OrNull()
		from classes in Gen.OneOf(Classes).List[0, 3]
		from style in Gen.Frequency((3, Gen.Const((string?)null)), (1, Gen.OneOf(Declarations).Select(s => (string?)s)))
		from states in Gen.Frequency((3, Gen.Const((List<int>?)null)), (1, Gen.Int[0, 3].List[1, 2].Select(s => (List<int>?)s)))
		from text in Text.OrNull()
		from children in depth > 0 && !leaf && text is null ? Element(depth - 1).List[0, 3] : Gen.Const(new List<MockupElement>())
		from value in Text.OrNull()
		from placeholder in Text.OrNull()
		from type in Gen.OneOf("text", "checkbox", "radio").OrNull()
		from isOn in Gen.Bool
		from name in Gen.Frequency((2, GenText.Label), (1, Gen.OneOf("mdi:magnify", "search", "mermaid-architecture:cloud"))).Select(Dollars)
		select Build(tag, id, classes, style, states, text, children, value, placeholder, type, isOn, name);

	private static MockupElement Build(
		string tag,
		string? id,
		List<string> classes,
		string? style,
		List<int>? states,
		string? text,
		List<MockupElement> children,
		string? value,
		string? placeholder,
		string? type,
		bool on,
		string name)
	{
		var element = new MockupElement { Tag = tag, Id = id, Classes = classes, Children = children };
		if (style is not null)
		{
			element.StyleText = style;
			MockupCssReader.ReadDeclarations(style, new MockupTextPlace(1, 1, 0), element.Style, Refuse);
		}

		// The indexes become the slugs of the document's states once they are known.
		element.In = states?.ConvertAll(i => i.ToString(System.Globalization.CultureInfo.InvariantCulture));
		switch (tag)
		{
			case "input":
				element.Type = type;
				element.Checked = element.IsToggle && on;
				element.Value = element.IsToggle ? null : value;
				element.Placeholder = element.IsToggle ? null : placeholder;
				break;
			case "select" or "textarea":
				element.Value = value;
				element.Placeholder = placeholder;
				break;
			case "img":
				element.Alt = text;
				break;
			case "icon":
				element.Name = name;
				break;
			case "hr":
				break;
			default:
				element.Text = text;
				break;
		}

		return element;
	}

	private static Gen<string> StyleText { get; } =
		from rules in Gen.OneOf(Rules).List[0, 4]
		from end in Gen.OneOf("", "\n", "\n\n")
		select string.Join('\n', rules) + end;

	private static Gen<List<MockupState>> States { get; } =
		Gen.OneOf(Names).List[0, 3].Select(names =>
		{
			var states = new List<MockupState>();
			foreach (var name in names)
			{
				var slug = MockupState.SlugOf(name);
				if (!states.Exists(s => s.Slug == slug))
				{
					states.Add(new MockupState(name, slug));
				}
			}

			return states;
		});

	public static Gen<MockupDocument> Document { get; } =
		from title in Gen.OneOf("Plans", "Due: tomorrow", "日本語").OrNull()
		from body in Element(2).List[0, 4]
		from style in Gen.Frequency((1, Gen.Const("")), (3, StyleText))
		from preset in Gen.OneOf("wireframe", "none")
		from width in Gen.OneOf(800, 720, 360, 0.5, 1234.75, 0.000015, 100_000)
		from height in Gen.Frequency((2, Gen.Const((double?)null)), (1, Gen.OneOf(300, 0.25, 640.5).Select(h => (double?)h)))
		from states in States
		select Build(title, body, style, preset, width, height, states);

	private static MockupDocument Build(string? title, List<MockupElement> body, string style, string preset, double width, double? height, List<MockupState> states)
	{
		var document = new MockupDocument
		{
			Title = title,
			Body = body,
			StyleText = style,
			Preset = preset,
			CanvasWidth = width,
			CanvasHeight = height,
			States = states,
		};
		foreach (var state in states)
		{
			document.StyleText += $".{state.Class} .a {{ display: none }}\n";
		}

		MockupCssReader.ReadRules(document.StyleText, new MockupTextPlace(1, 1, 0), document.Rules, Refuse);
		var ids = new HashSet<string>(StringComparer.Ordinal);
		Settle(body, states, ids);
		return document;
	}

	/// <summary>Gives each <c>in</c> the slugs of the states its indexes pick, or none without states, and drops an id used before.</summary>
	private static void Settle(List<MockupElement> elements, List<MockupState> states, HashSet<string> ids)
	{
		foreach (var element in elements)
		{
			if (element.Id is { } id && !ids.Add(id))
			{
				element.Id = null;
			}

			if (element.In is { } picks)
			{
				element.In = states.Count == 0 ? null : picks.ConvertAll(i => states[int.Parse(i, System.Globalization.CultureInfo.InvariantCulture) % states.Count].Slug);
			}

			Settle(element.Children, states, ids);
		}
	}

	private static void Refuse(MermaidDiagnostic problem) =>
		throw new InvalidOperationException($"The generator wrote CSS the reader refuses: {problem}");
}
