using System.Globalization;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Mockups;

/// <summary>
/// Reads the body of a mockup, the YAML mapping under the keyword line, as docs/mockup.md gives it. It has no upstream
/// grammar, because mermaid.js has no such type.
/// </summary>
internal ref partial struct MockupParser
{
	/// <summary>
	/// The keys of the body the parser reads, each with an example in YAML and what it holds. <see cref="MockupReference"/>
	/// prints it.
	/// </summary>
	internal static readonly (string Key, string Example, string Holds)[] BodyKeyTable = BuildBodyKeyTable();

	private static (string Key, string Example, string Holds)[] BuildBodyKeyTable() =>
	[
		("body", "body:\n  - p.note: No plans yet.", "The element tree, a list. Needed, or html"),
		(HtmlKey, "html: |\n  <p class=\"note\">No plans yet.</p>", "The element tree as HTML, in place of body"),
		("style", "style: |\n  .note { color: var(--muted) }", "CSS text, in a '|' block"),
		("preset", "preset: clean", $"{MockupProblems.List(MockupPresets.Names, "or")}, or the host's own. {MockupPresets.Default} when left out"),
		("canvas", "canvas: { width: 480 }", "In px. 800 wide, and as tall as the content, when left out"),
		("states", "states: [Empty, List]", "The screen's states. The first is the default"),
		("data", "data: { people: 5 }", "Named sets: rows for 'each', a record for $user.name, or a number of rows made up"),
		("fill", "fill: auto", "Makes up a value for each empty input, select and textarea. { seed: 2 } gives others"),
		("components", "components: { Chip: { props: { text: x }, body: [span.chip: $text] } }", "Parts used as tags: '- Chip: Blocked'"),
		("use", "use: [app]", "The libraries of components the host gives, by name"),
	];

	private static readonly string[] BodyKeys = BuildBodyKeys();

	private static string[] BuildBodyKeys()
	{
		var keys = new string[BodyKeyTable.Length];
		for (var i = 0; i < keys.Length; i++)
		{
			keys[i] = BodyKeyTable[i].Key;
		}

		return keys;
	}

	/// <summary>The tags, in groups that behave alike, with what each group is. <see cref="MockupReference"/> prints it.</summary>
	internal static readonly (string[] Tags, string Is)[] TagGroups = BuildTagGroups();

	// Each is a box whose look is its rule in MockupPresets.TagsText.
	private static (string[] Tags, string Is)[] BuildTagGroups() =>
	[
		(["div"], "A box. It holds text or children"),
		(["p", "h1", "h2", "h3", "h4", "h5", "h6", "pre"], "A box of text, wrapped to its width. A heading is bold. pre keeps its lines, in --mono"),
		(["header", "nav", "main", "section", "aside", "footer", "article"], "A box, as div"),
		(["ul", "ol"], "A list. It holds only li, and draws their markers in its left padding"),
		(["li"], "An item of a list, only in a ul or an ol. It holds text or children"),
		(["label", "span", "a", "strong", "em", "small"], "A box, as div, in HTML's style: a is a link, strong bold, em italic"),
		(["button"], "A box that holds text or children, as a row with its content centred"),
		(["input", "select", "textarea"], "A control. It shows its value or its placeholder, and holds nothing"),
		(["img"], "A placeholder with crossed lines and its alt. STM never fetches an image"),
		(["icon"], "An icon by name, in the text's colour, as '- icon: material-symbols:search'"),
		(["hr"], "A line across its parent"),
		(["table", "tr", "th", "td"], "A table holds tr, a tr holds th and td, and a cell holds text or children"),
		(["b", "i", "u", "s", "mark", "kbd", "code"], "A box, as span: b bold, i italic, u underlined, s struck, mark marked, kbd and code --mono"),
		(["blockquote", "figure"], "A box, as div, with a margin of 1em 40px"),
		(["figcaption", "form"], "A box, as div. A form submits nothing"),
		(["thead", "tbody", "tfoot"], "A group of a table's rows. It holds only tr. A thead comes first and a tfoot last"),
		(["fieldset"], "A box with a border, whose first child may be its legend"),
		(["legend"], "The title of a fieldset, its first child, drawn on its top border"),
		(["option"], "A choice of a select, which holds only options. It holds its text alone"),
		(["caption"], "The title of a table, its first child, drawn above its rows"),
		(["progress"], "A bar filled to its value over its max, as '- progress: { value: 3, max: 10 }'"),
		(["details"], "A box whose first child is its summary. It shows the rest when it is open"),
		(["summary"], "The line a details shows when it is closed, its first child"),
		(["dialog"], "A box drawn only when it is open"),
	];

	private static readonly string[] Tags = Flatten(TagGroups);

	/// <summary>
	/// The attributes the parser reads, each with the tags it is for, which are every tag when none are named, and what it
	/// is. <see cref="MockupReference"/> prints it.
	/// </summary>
	internal static readonly (string Name, string[] On, string Is)[] AttributeTable = BuildAttributeTable();

	private static (string Name, string[] On, string Is)[] BuildAttributeTable() =>
	[
		("text", [], "The text, when the element also needs another attribute"),
		("children", [], "The children, when the element also needs another attribute"),
		("style", [], "Declarations for this element alone, as \"width: 120px; color: red\""),
		("class", [], "More classes, separated by spaces"),
		("in", [], "The states it is drawn in, a name or a list, as 'in: [List, Dialog]'"),
		("each", [], "Draws it once for each row of a set of data, as 'each: plans'"),
		("if", [], "Draws it only when the row's field has a value, as 'if: late'"),
		("slot", [], "The slot of the component's use it goes to, as 'slot: actions'"),
		("colspan", ["th", "td"], "The number of columns the cell spans"),
		("value", ["input", "select", "textarea", "progress"], "What it shows, 'auto' to make one up, or a progress bar's number"),
		("placeholder", ["input", "select", "textarea"], "The text it shows dimmed when it has no value"),
		("type", ["input"], MockupProblems.List(MockupElement.InputTypes, "or")),
		("checked", ["input"], "true or false, on a checkbox or a radio"),
		("selected", ["option"], "true or false. The option its select shows"),
		("max", ["progress"], "A number above 0, 1 by default"),
		("open", ["details", "dialog"], "true or false"),
		("name", ["icon"], "The icon's name. '- icon: material-symbols:search' gives it too"),
		("alt", ["img"], "The words the placeholder shows"),
		("href", ["a"], "Where the link goes. It is kept, and draws nothing"),
	];

	private static readonly string[] Attributes = BuildAttributes();

	private static string[] BuildAttributes()
	{
		var names = new string[AttributeTable.Length];
		for (var i = 0; i < names.Length; i++)
		{
			names[i] = AttributeTable[i].Name;
		}

		return names;
	}

	/// <summary>
	/// The attributes whose value the parser checks or reads into more than a text, of which <c>value</c> only on a
	/// progress bar. One whose value holds a <c>$</c> is kept as written in <see cref="MockupElement.Raw"/>, and read for
	/// each row when a repeat draws it.
	/// </summary>
	private static readonly string[] ReadForEachRow = BuildReadForEachRow();

	private static string[] BuildReadForEachRow() => ["style", "class", "in", "colspan", "value", "type", "checked", "selected", "max", "open"];

	private static string[] Flatten((string[] Tags, string Is)[] groups)
	{
		var all = new List<string>();
		foreach (var (tags, _) in groups)
		{
			all.AddRange(tags);
		}

		return [.. all];
	}

	/// <summary>The most columns a cell spans, as HTML's <c>colspan</c> has it.</summary>
	private const int MaxColumnSpan = 1000;

	private readonly ReadOnlySpan<char> _source;
	private readonly MockupParseContext _context;
	private readonly YamlSpans _spans = new();
	private readonly HashSet<string> _ids = new(StringComparer.Ordinal);
	/// <summary>The elements with <c>in</c> and the names it holds. A name of the html form may be a state's slug too.</summary>
	private readonly List<(MockupElement Element, List<(string Name, int Line, int Column)> Names, bool Html)> _ins = [];
	private int _elements;
	private bool _failed;

	/// <summary>The rows the element being drawn reads, the outermost repeat's first.</summary>
	private readonly List<(MockupDataSet Set, MockupRow Row)> _rows = [];

	/// <summary>When it is not <c>null</c>, a problem is given once for each place, as each copy of a repeat is checked.</summary>
	private HashSet<(string? File, int Line, int Column)>? _onePerPlace;

	/// <summary>The elements and runs of the drawn tree so far, which are held to <see cref="ResourceLimits.MaxElements"/>.</summary>
	private int _drawn;

	/// <summary>The document being drawn, whose sets <c>$set.field</c> reads.</summary>
	private MockupDocument? _document;

	/// <summary>The copies whose children are being drawn, the outermost first, where a control finds the label it is inside.</summary>
	private readonly List<MockupElement> _ancestors = [];

	/// <summary>What each problem's message starts with, which names the host's set it is in, or <c>null</c> in the source.</summary>
	private string? _prefix;

	/// <summary>The component whose body is being read, or <c>null</c> outside every body.</summary>
	private MockupComponent? _reading;

	/// <summary>The use whose component's body is being drawn, the innermost, or <c>null</c> outside every body.</summary>
	private MockupUseScope? _scope;

	/// <summary>
	/// The name of the library the problems found now are in: the file being read or checked, or while a source is
	/// drawn, the library whose component's body is being drawn. <c>null</c> in the source.
	/// </summary>
	private string? _fileName;

	/// <summary>The library whose bodies are being checked, which resolves the names of their uses, or <c>null</c>.</summary>
	private MockupLibrary? _library;

	/// <summary>The columns in front of each line of the html text after its first while its tree is read, or -1.</summary>
	private int _htmlIndent;

	/// <summary>
	/// The converter of a prototype whose html tree is being read, or <c>null</c>. While it is set, each problem is a
	/// warning, and what it is on is dropped.
	/// </summary>
	private MockupFromHtml? _converter;

	private MockupParser(ReadOnlySpan<char> source, MockupParseContext context)
	{
		_source = source;
		_context = context;
		_htmlIndent = -1;
	}

	/// <summary>The document, or <c>null</c> with every problem found in <paramref name="context"/>.</summary>
	public static MockupDocument? Parse(ReadOnlySpan<char> source, MockupParseContext context)
	{
		var parser = new MockupParser(source, context);
		return parser.Read();
	}

	private MockupDocument? Read()
	{
		if (ReadYaml(out var line) is not { } value)
		{
			return null;
		}

		if (value.Kind == MermaidValueKind.Null)
		{
			return Fail(MockupProblems.Yaml, "A mockup needs the key 'body' with its elements, or 'html' with them as HTML.", line + 1, 1);
		}

		if (value.Kind != MermaidValueKind.Mapping)
		{
			return Fail(MockupProblems.Yaml, "A mockup's body is a mapping with the key 'body', such as 'body:' and under it '  - h1: Plans'.", line + 1, 1);
		}

		var document = new MockupDocument();
		var hasBody = false;
		var presetWritten = false;
		MermaidValue? html = null;
		var htmlSpan = default(YamlSpan);
		for (var i = 0; i < value.Entries.Count; i++)
		{
			var pair = value.EntryAt(i);
			var key = pair.Key;
			var entry = pair.Value;
			var keySpan = _spans.Key(value, i);
			var valueSpan = _spans.Value(value, i);
			switch (key)
			{
				case "body" or HtmlKey when hasBody:
					Fail(MockupProblems.Yaml, "A mockup's element tree is 'body' or 'html', and this one has both. Keep one.", keySpan);
					break;
				case "body":
					hasBody = true;
					ReadChildren(entry, valueSpan, document.Body, "body");
					break;
				case HtmlKey:
					// Read after the other keys, so the rules of its <style> blocks come after those of 'style'.
					hasBody = true;
					html = entry;
					htmlSpan = valueSpan;
					break;
				case "style":
					if (Text(entry, "style", valueSpan) is { } css)
					{
						document.StyleText = css;
						MockupCssReader.ReadRules(css, TextPlace(valueSpan), document.Rules, _context.Add);
					}

					break;
				case "preset":
					presetWritten = true;
					ReadPreset(entry, valueSpan, document);
					break;
				case "canvas":
					ReadCanvas(entry, valueSpan, document);
					break;
				case "states":
					ReadStates(entry, valueSpan, document);
					break;
				case "data":
					ReadData(entry, valueSpan, document);
					break;
				case "fill":
					ReadFill(entry, valueSpan, document);
					break;
				case "components":
					ReadComponents(entry, valueSpan, document);
					break;
				case "use":
					ReadUses(entry, valueSpan, document.Uses);
					break;
				default:
					Fail(MockupProblems.UnknownKey, $"'{key}' is not a key of a mockup. The keys are {MockupProblems.List(BodyKeys)}.", keySpan);
					break;
			}
		}

		if (html is { } tree)
		{
			ReadHtml(tree, htmlSpan, document);
		}
		else if (!hasBody)
		{
			Fail(MockupProblems.Yaml, "A mockup needs the key 'body' with its elements, or 'html' with them as HTML.", line + 1, 1);
		}

		ResolveFiles(document, presetWritten);
		CheckUses(document);
		CheckRepeatIds(document.Body, false);
		var found = _context.Diagnostics.Count;
		CheckParents(document.Body, null);
		var placed = _context.Diagnostics.Count == found;
		ResolveStates(document);
		DrawAndCheck(document, placed);
		if (document.Data.Count > 0)
		{
			document.Source = _source.ToString();
		}

		foreach (var diagnostic in _context.Diagnostics)
		{
			if (diagnostic.Severity == DiagnosticSeverity.Error)
			{
				return null;
			}
		}

		return _failed ? null : document;
	}

	/// <summary>
	/// The YAML after the keyword line, or <c>null</c> with its problems, and in <paramref name="line"/> the keyword's
	/// line. The keyword line holds nothing else but a comment.
	/// </summary>
	private MermaidValue? ReadYaml(out int line)
	{
		var start = _context.BodyStart + MockupDocument.Type.Length;
		var lineEnd = _source[start..].IndexOf('\n');
		var yamlStart = lineEnd < 0 ? _source.Length : start + lineEnd + 1;
		var place = PlaceOf(start);
		line = place.Line;
		var column = place.Column;
		var rest = _source[start..(lineEnd < 0 ? _source.Length : start + lineEnd)].Trim();
		if (rest.Length > 0 && rest[0] != '#')
		{
			Fail(MockupProblems.Yaml, "The keyword line holds only 'mockup'. The body starts on the next line.", line, column);
			return null;
		}

		var problems = new List<MermaidDiagnostic>();
		var value = YamlReader.Read(_source[yamlStart..], problems, _context.Limits, line + 1, 1, _context.Checkpoint, _spans, plainText: true);
		foreach (var problem in problems)
		{
			if (Unquoted(problem) is { } unquoted)
			{
				_context.Add(unquoted);
			}
			else
			{
				_context.Add(problem with { Code = MockupProblems.Yaml });
			}
		}

		return value;
	}

	/// <summary>Draws the tree and checks the drawn copies, with <paramref name="placed"/> when the written tree's parents are right.</summary>
	private void DrawAndCheck(MockupDocument document, bool placed)
	{
		var resolved = _ins.Count;
		Draw(document);
		if (!ReferenceEquals(document.Drawn, document.Body))
		{
			// The drawn tree shows what the written one cannot, such as an 'if' that leaves a details without its summary.
			if (placed)
			{
				_onePerPlace = [];
				CheckParents(document.Drawn, null);
				_onePerPlace = null;
			}

			ResolveIns(document, resolved);
		}
	}

	/// <summary>
	/// The set <paramref name="name"/> a host gives as YAML or JSON text, read as a set of <c>data</c> is, or <c>null</c>
	/// with its problems in <paramref name="context"/>, each placed in the text and naming the set.
	/// </summary>
	public static MockupDataSet? ReadGiven(string name, string text, MockupParseContext context)
	{
		var parser = new MockupParser(text, context) { _prefix = $"In the set '{name}' the host gives: " };
		return parser.ReadGivenSet(name);
	}

	private MockupDataSet? ReadGivenSet(string name)
	{
		var problems = new List<MermaidDiagnostic>();
		var value = YamlReader.Read(_source, problems, _context.Limits, 1, 1, _context.Checkpoint, _spans, plainText: true);
		foreach (var problem in problems)
		{
			Fail(MockupProblems.Yaml, problem.Message, problem.Line, problem.Column, problem.Length);
		}

		var set = value is null ? null : ReadSet(name, value, new YamlSpan(1, 1, 0));
		return _failed ? null : set;
	}

	/// <summary>
	/// <paramref name="written"/> with <paramref name="data"/> in place of its sets, drawn again from its tree and checked
	/// as a parse checks it, or <c>null</c> with the problems in <paramref name="context"/>.
	/// </summary>
	public static MockupDocument? Redraw(MockupDocument written, List<MockupDataSet> data, MockupParseContext context)
	{
		var document = written.CopyPreambleTo(new MockupDocument
		{
			Body = written.Body,
			Components = written.Components,
			Data = data,
			Rules = written.Rules,
			States = written.States,
			Uses = written.Uses,
			Libraries = written.Libraries,
			Visible = written.Visible,
			Shadowed = written.Shadowed,
		});
		document.StyleText = written.StyleText;
		document.Preset = written.Preset;
		document.DefaultPreset = written.DefaultPreset;
		document.PresetFile = written.PresetFile;
		document.Files = written.Files;
		document.CanvasWidth = written.CanvasWidth;
		document.CanvasHeight = written.CanvasHeight;
		document.FillSeed = written.FillSeed;
		document.Source = written.Source;
		document.HtmlForm = written.HtmlForm;
		var parser = new MockupParser(written.Source ?? "", context);
		parser.DrawAndCheck(document, placed: true);
		return parser._failed ? null : document;
	}

	private void ReadStates(MermaidValue entry, YamlSpan span, MockupDocument document)
	{
		if (entry.Kind != MermaidValueKind.Sequence || entry.Items.Count == 0)
		{
			Fail(MockupProblems.InvalidValue, "'states' is a list of names, such as 'states: [Empty, List]'.", span);
			return;
		}

		for (var i = 0; i < entry.Items.Count; i++)
		{
			var place = _spans.Item(entry, i);
			var name = entry.Items[i].Kind == MermaidValueKind.String ? entry.Items[i].String.Trim() : "";
			var slug = MockupState.SlugOf(name);
			if (slug.Length == 0)
			{
				Fail(MockupProblems.InvalidValue, "A state's name has a letter or a digit, such as Empty.", place);
				continue;
			}

			if (document.States.Find(s => s.Slug == slug) is { } same)
			{
				Fail(MockupProblems.InvalidValue, $"The states '{same.Name}' and '{name}' give the same class, state-{slug}. Rename one.", place);
				continue;
			}

			document.States.Add(new MockupState(name, slug));
		}
	}

	/// <summary>The names an <c>in</c> attribute holds, a name or a list, kept until every state is read.</summary>
	private void ReadIn(MockupElement element, MermaidValue value, YamlSpan span)
	{
		if (_htmlIndent >= 0 && value.Kind == MermaidValueKind.String)
		{
			ReadInWords(element, value.String, span);
			return;
		}

		var names = new List<(string Name, int Line, int Column)>();
		if (value.Kind == MermaidValueKind.String)
		{
			names.Add((value.String.Trim(), span.Line, span.Column));
		}
		else if (value.Kind == MermaidValueKind.Sequence)
		{
			for (var i = 0; i < value.Items.Count; i++)
			{
				var place = _spans.Item(value, i);
				names.Add((value.Items[i].Kind == MermaidValueKind.String ? value.Items[i].String.Trim() : "", place.Line, place.Column));
			}
		}

		if (names.Count == 0)
		{
			Fail(MockupProblems.InvalidValue, "'in' is a state's name or a list of them, such as 'in: Dialog' or 'in: [List, Dialog]'.", span);
			return;
		}

		_ins.Add((element, names, false));
	}

	/// <summary>
	/// Gives each element with <c>in</c> the states it names, and refuses a name, or a selector's <c>state-</c> class,
	/// that names no state. The keys of a source come in any order, so this runs after all of them.
	/// </summary>
	private void ResolveStates(MockupDocument document)
	{
		var states = ResolveIns(document, 0);
		foreach (var rule in document.Rules)
		{
			foreach (var selector in rule.Selectors)
			{
				foreach (var compound in selector.Compounds)
				{
					CheckStateClasses(compound, document, rule, states);
				}
			}
		}
	}

	/// <summary>Gives each element of <see cref="_ins"/> from <paramref name="from"/> on the states it names, and returns the sentence that lists the states.</summary>
	private string ResolveIns(MockupDocument document, int from)
	{
		string[] names = [.. document.States.ConvertAll(s => s.Name)];
		var states = names.Length == 0
			? "The source has no states. List them in 'states', such as 'states: [Empty, List]'."
			: $"The states are {MockupProblems.List(names)}.";
		for (var i = from; i < _ins.Count; i++)
		{
			var (element, written, html) = _ins[i];
			element.In = [];
			foreach (var (name, line, column) in written)
			{
				if ((document.States.Find(s => s.Name == name) ?? (html ? document.States.Find(s => s.Slug == name) : null)) is { } state)
				{
					element.In.Add(state.Slug);
				}
				else
				{
					Fail(MockupProblems.UnknownState, $"'{name}' is not a state. {states}", line, column);
				}
			}
		}

		return states;
	}

	private void CheckStateClasses(MockupCompound compound, MockupDocument document, MockupRule rule, string states)
	{
		foreach (var name in compound.Classes)
		{
			if (name.StartsWith("state-", StringComparison.Ordinal) && document.States.Find(s => s.Class == name) is null)
			{
				Fail(MockupProblems.UnknownState, $"The class '.{name}' names no state. {states}", rule.Line, rule.Column);
			}
		}

		foreach (var not in compound.Not)
		{
			CheckStateClasses(not, document, rule, states);
		}
	}

	/// <summary>
	/// Refuses a <c>tr</c> outside a <c>table</c> or a row group, a row group outside a <c>table</c>, a cell outside a
	/// <c>tr</c>, and anything else under any of them, as an HTML parser would move it out of the table. A <c>thead</c>
	/// comes before every row and other group of its table, and a <c>tfoot</c> after them, because a browser draws them
	/// there whatever their order. Refuses an <c>li</c> outside a <c>ul</c> or an <c>ol</c>, and anything else under a
	/// list. A <c>caption</c>, a <c>legend</c> and a <c>summary</c> are the first child of a <c>table</c>, a
	/// <c>fieldset</c> and a <c>details</c>, and a details has its summary. An <c>option</c> is a child of a
	/// <c>select</c> and holds text alone, and a select holds only options.
	/// </summary>
	private void CheckParents(List<MockupElement> elements, MockupElement? parent)
	{
		var rowsSeen = false;
		var footSeen = false;
		var file = _fileName;
		for (var index = 0; index < elements.Count; index++)
		{
			var element = elements[index];
			var tag = element.Tag;

			// A library's component draws elements of its file, and a problem of their place is there.
			_fileName = element.File;

			// What a use draws, and where its children go, is known only in the drawn tree, which is checked again.
			if (element.IsUse || parent is { IsUse: true })
			{
				CheckParents(element.Children, element);
				continue;
			}

			if (FirstChildOf(tag) is { } owner && (parent?.Tag != owner || index != 0))
			{
				Fail(MockupProblems.InvalidElement, $"{FirstChildReason(tag)}, so it is the first child of a {owner}, and its parent is {Parent(parent)}. Put it first under a {owner}, such as '- {owner}:' with '- {tag}: {element.Text ?? FirstChildExample(tag)}' under it.", element.Line, element.Column);
			}

			if (tag == "details" && (element.Children.Count == 0 || element.Children[0].Tag != "summary") && element.Children is not [{ IsUse: true }, ..])
			{
				Fail(MockupProblems.InvalidElement, "A details needs a 'summary' as its first child, the line it shows when it is closed, such as '- summary: Advanced'. What it shows when it is open comes after.", element.Line, element.Column);
			}

			if (tag == "option" && parent?.Tag != "select")
			{
				Fail(MockupProblems.InvalidElement, $"An 'option' is a choice of a select, and its parent is {Parent(parent)}. Put it under a select, such as '- select:' with '- option: {element.Text ?? "Monthly"}' under it.", element.Line, element.Column);
			}
			else if (parent?.Tag == "select" && tag != "option")
			{
				Fail(MockupProblems.InvalidElement, $"A select holds only 'option' children, and '{tag}' is not one. Put it beside the select.", element.Line, element.Column);
			}

			if (tag == "option" && element.Children.Count > 0)
			{
				Fail(MockupProblems.InvalidElement, "An 'option' holds its text alone, which is the value its select shows, such as '- option: Monthly'.", element.Line, element.Column);
			}

			if (tag == "select" && element.Children.Count > 0)
			{
				CheckOptions(element);
			}

			if (tag == "tr" && parent?.Tag is not ("table" or "thead" or "tbody" or "tfoot"))
			{
				Fail(MockupProblems.InvalidElement, $"A 'tr' is a row of a table, and its parent is {Parent(parent)}. Put it under a table, such as '- table:' with '- tr:' under it.", element.Line, element.Column);
			}
			else if (IsRowGroup(tag) && parent?.Tag != "table")
			{
				Fail(MockupProblems.InvalidElement, $"A '{tag}' groups the rows of a table, and its parent is {Parent(parent)}. Put it under a table, such as '- table:' with '- {tag}:' under it.", element.Line, element.Column);
			}
			else if (tag is "th" or "td" && parent?.Tag != "tr")
			{
				Fail(MockupProblems.InvalidElement, $"A '{tag}' is a cell of a row, and its parent is {Parent(parent)}. Put it under a row, such as '- tr:' with '- {tag}: Plan' under it.", element.Line, element.Column);
			}
			else if (parent?.Tag == "table" && tag != "tr" && tag != "caption" && !IsRowGroup(tag))
			{
				Fail(MockupProblems.InvalidElement, $"A table holds only a 'caption', 'tr' rows and the groups 'thead', 'tbody' and 'tfoot', and '{tag}' is not one. Put it in a cell, such as '- tr:' with '- td:' under it and the '{tag}' under that.", element.Line, element.Column);
			}
			else if (IsRowGroup(parent?.Tag) && tag != "tr")
			{
				Fail(MockupProblems.InvalidElement, $"A '{parent!.Tag}' holds only 'tr' rows, and '{tag}' is not one. Put it in a cell, such as '- tr:' with '- td:' under it and the '{tag}' under that.", element.Line, element.Column);
			}
			else if (parent?.Tag == "tr" && tag is not ("th" or "td"))
			{
				Fail(MockupProblems.InvalidElement, $"A row holds only 'th' and 'td' cells, and '{tag}' is not one. Put it in a cell, such as '- td:' with the '{tag}' under it.", element.Line, element.Column);
			}
			else if (parent?.Tag == "table" && tag == "thead" && rowsSeen)
			{
				Fail(MockupProblems.InvalidElement, "A 'thead' is drawn at the top of its table, so it comes first. Move it above the table's rows and groups.", element.Line, element.Column);
			}
			else if (parent?.Tag == "table" && footSeen)
			{
				Fail(MockupProblems.InvalidElement, "A 'tfoot' is drawn at the bottom of its table, so it comes last. Move it below the table's rows and groups.", element.Line, element.Column);
			}

			if (parent?.Tag == "table" && tag != "caption")
			{
				rowsSeen = true;
				footSeen |= tag == "tfoot";
			}

			if (tag == "li" && parent?.Tag is not ("ul" or "ol"))
			{
				Fail(MockupProblems.InvalidElement, $"An 'li' is an item of a list, and its parent is {Parent(parent)}. Put it under a list, such as '- ul:' with '- li: {element.Text ?? "Plan"}' under it.", element.Line, element.Column);
			}
			else if (parent?.Tag is "ul" or "ol" && tag != "li")
			{
				Fail(MockupProblems.InvalidElement, $"A list holds only 'li' items, and '{tag}' is not one. Put it in an item, such as '- li:' with the '{tag}' under it.", element.Line, element.Column);
			}

			if ((tag is "table" or "tr" || IsRowGroup(tag)) && (element.Text is not null || element.Runs is not null))
			{
				Fail(MockupProblems.InvalidElement, $"A '{tag}' holds no text. Put the text in a cell, such as '- td: {element.Text ?? "Plan"}'.", element.Line, element.Column);
			}
			else if (tag is "ul" or "ol" && (element.Text is not null || element.Runs is not null))
			{
				Fail(MockupProblems.InvalidElement, $"A '{tag}' holds no text. Put the text in an item, such as '- li: {element.Text ?? "Plan"}'.", element.Line, element.Column);
			}

			CheckParents(element.Children, element);
		}

		_fileName = file;
	}

	/// <summary>The tag whose first child <paramref name="tag"/> is, or <c>null</c> for a tag that may stand anywhere.</summary>
	private static string? FirstChildOf(string tag) => tag switch
	{
		"caption" => "table",
		"legend" => "fieldset",
		"summary" => "details",
		_ => null,
	};

	private static string FirstChildReason(string tag) => tag switch
	{
		"caption" => "A 'caption' is the title of a table, drawn above its rows",
		"legend" => "A 'legend' is the title of a fieldset, drawn on its top border",
		_ => "A 'summary' is the line a details shows when it is closed",
	};

	private static string FirstChildExample(string tag) => tag switch
	{
		"caption" => "Plans",
		"legend" => "Account",
		_ => "Advanced",
	};

	/// <summary>Refuses a select whose options leave what it shows in doubt: one with a value or a placeholder too, or with two selected options.</summary>
	private void CheckOptions(MockupElement select)
	{
		if (select.Value is not null || select.Placeholder is not null)
		{
			var attribute = select.Value is not null ? "value" : "placeholder";
			Fail(MockupProblems.InvalidElement, $"A select with options shows the selected one, and this one has a {attribute} too. Pick one: drop the {attribute} and write 'selected: true' on the option to show, or drop the options.", select.Line, select.Column);
		}

		var selected = false;
		foreach (var option in select.Children)
		{
			if (option.Selected && selected)
			{
				Fail(MockupProblems.InvalidElement, "A select shows one option, and a second one is selected. Write 'selected: true' on one option only.", option.Line, option.Column);
			}

			selected |= option.Selected;
		}
	}

	private static bool IsRowGroup(string? tag) => tag is "thead" or "tbody" or "tfoot";

	private static string Parent(MockupElement? parent) => parent is null ? "the canvas" : $"'{parent.Tag}'";

	private void ReadPreset(MermaidValue entry, YamlSpan span, MockupDocument document)
	{
		if (Text(entry, "preset", span) is not { } name)
		{
			return;
		}

		if (_context.Files.Preset(name) is null)
		{
			Fail(MockupProblems.UnknownPreset, $"'{name}' is not a preset. The presets are {MockupProblems.List(_context.Files.PresetNames())}.", span);
			return;
		}

		document.Preset = name;
	}

	private void ReadCanvas(MermaidValue entry, YamlSpan span, MockupDocument document)
	{
		if (entry.Kind != MermaidValueKind.Mapping)
		{
			Fail(MockupProblems.InvalidValue, "'canvas' is a mapping, such as 'canvas: { width: 720 }'.", span);
			return;
		}

		for (var i = 0; i < entry.Entries.Count; i++)
		{
			var pair = entry.EntryAt(i);
			var key = pair.Key;
			var value = pair.Value;
			var keySpan = _spans.Key(entry, i);
			var valueSpan = _spans.Value(entry, i);
			if (key is not ("width" or "height"))
			{
				Fail(MockupProblems.UnknownKey, $"'{key}' is not a key of 'canvas'. The keys are width and height.", keySpan);
				continue;
			}

			if (value.Kind != MermaidValueKind.String
				|| !double.TryParse(value.String, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var pixels)
				|| pixels <= 0
				|| pixels > 100_000)
			{
				Fail(MockupProblems.InvalidValue, $"The canvas's {key} is a number of pixels above 0, such as 720.", valueSpan);
				continue;
			}

			if (key == "width")
			{
				document.CanvasWidth = pixels;
			}
			else
			{
				document.CanvasHeight = pixels;
			}
		}
	}

	/// <summary>The elements of a list, which is <c>body</c> or an element's children.</summary>
	private void ReadChildren(MermaidValue list, YamlSpan span, List<MockupElement> into, string owner)
	{
		if (list.Kind == MermaidValueKind.Null)
		{
			return;
		}

		if (list.Kind != MermaidValueKind.Sequence)
		{
			Fail(MockupProblems.InvalidElement, $"The children of '{owner}' are a list, with one '- tag: ...' line for each element.", span);
			return;
		}

		for (var i = 0; i < list.Items.Count; i++)
		{
			_context.Checkpoint.Check();
			var item = list.Items[i];
			var itemSpan = _spans.Item(list, i);
			if (item.Kind == MermaidValueKind.String)
			{
				// "- hr" with no colon is a scalar, and it is the element all the same.
				if (ReadElement(item.String, MermaidValue.Null, itemSpan, itemSpan) is { } bare)
				{
					into.Add(bare);
				}

				continue;
			}

			if (item.Kind != MermaidValueKind.Mapping || item.Entries.Count != 1)
			{
				Fail(MockupProblems.InvalidElement, "An element is one key and its value, such as '- div.card: Draft the plan'. Its attributes and children are indented under the key.", itemSpan);
				continue;
			}

			var pair = item.EntryAt(0);
			var key = pair.Key;
			var value = pair.Value;
			if (ReadElement(key, value, _spans.Key(item, 0), _spans.Value(item, 0)) is { } element)
			{
				into.Add(element);
			}
		}
	}

	private MockupElement? ReadElement(string key, MermaidValue value, YamlSpan keySpan, YamlSpan valueSpan)
	{
		if (++_elements > _context.Limits.MaxElements)
		{
			throw new MermaidResourceLimitException(nameof(ResourceLimits.MaxElements), _elements, _context.Limits.MaxElements, keySpan.Line, keySpan.Column);
		}

		if (ReadKey(key, keySpan) is not { } element)
		{
			return null;
		}

		if (element.Tag == "slot")
		{
			ReadSlot(element, value, valueSpan);
			return element;
		}

		if (element.IsUse)
		{
			ReadUse(element, key, value, valueSpan);
			return element;
		}

		switch (value.Kind)
		{
			case MermaidValueKind.Null:
				break;
			case MermaidValueKind.String when element.Tag == "icon":
				element.Name = value.String;
				break;
			case MermaidValueKind.String when element.Tag == "select":
				Fail(MockupProblems.InvalidElement, SelectText, valueSpan);
				break;
			case MermaidValueKind.String when element.HoldsNothing:
			case MermaidValueKind.Sequence when element.HoldsNothing:
				Fail(MockupProblems.InvalidElement, HoldsNothing(element.Tag), valueSpan);
				break;
			case MermaidValueKind.String:
				element.Text = value.String;
				break;
			case MermaidValueKind.Sequence when IsRuns(element.Tag, value):
				element.Runs = [];
				ReadRuns(value, valueSpan, element.Runs);
				break;
			case MermaidValueKind.Sequence:
				ReadChildren(value, valueSpan, element.Children, key);
				break;
			case MermaidValueKind.Mapping:
				ReadAttributes(element, key, value);
				break;
		}

		if (element.Tag == "icon" && string.IsNullOrWhiteSpace(element.Name))
		{
			Fail(MockupProblems.InvalidElement, "An icon needs its name, such as '- icon: search' or '- icon: { name: search }'.", keySpan);
		}

		return element;
	}

	/// <summary>Whether a list is the runs of a text: always for a <c>p</c> and a heading, and for another element when an item is a text.</summary>
	private static bool IsRuns(string tag, MermaidValue list)
	{
		if (tag is "p" or "h1" or "h2" or "h3" or "h4" or "h5" or "h6")
		{
			return true;
		}

		foreach (var item in list.Items)
		{
			if (item.Kind == MermaidValueKind.String)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>The runs of a list: each item a text, or one key of a run's tag and its value.</summary>
	private void ReadRuns(MermaidValue list, YamlSpan span, List<MockupRun> into)
	{
		for (var i = 0; i < list.Items.Count; i++)
		{
			_context.Checkpoint.Check();
			var item = list.Items[i];
			var itemSpan = _spans.Item(list, i);
			if (item.Kind == MermaidValueKind.String)
			{
				into.Add(new MockupRun(item.String, null));
				continue;
			}

			if (item.Kind != MermaidValueKind.Mapping || item.Entries.Count != 1)
			{
				Fail(MockupProblems.InvalidElement, "A run is a text, such as '- Ship the editor by', or one key and its value, such as '- strong: Friday'.", itemSpan.Line == 0 ? span.Line : itemSpan.Line, itemSpan.Line == 0 ? span.Column : itemSpan.Column);
				continue;
			}

			var pair = item.EntryAt(0);
			if (ReadRun(pair.Key, pair.Value, _spans.Key(item, 0), _spans.Value(item, 0)) is { } run)
			{
				into.Add(new MockupRun(null, run));
			}
		}
	}

	/// <summary>An inline element of a line: a run's tag with classes, and its text, its runs, or an a's text and href.</summary>
	private MockupElement? ReadRun(string key, MermaidValue value, YamlSpan keySpan, YamlSpan valueSpan)
	{
		if (++_elements > _context.Limits.MaxElements)
		{
			throw new MermaidResourceLimitException(nameof(ResourceLimits.MaxElements), _elements, _context.Limits.MaxElements, keySpan.Line, keySpan.Column);
		}

		if (ReadKey(key, keySpan, inLine: true) is not { } run)
		{
			return null;
		}

		if (run.Tag != "br" && !MockupRun.IsRunTag(run.Tag))
		{
			return NoElement(MockupProblems.InvalidElement, $"'{run.Tag}' is a box, and a box is not drawn inside a line of text. A run is span, strong, b, em, i, u, s, mark, a, small, code or kbd, and br breaks the line. Give the '{run.Tag}' a line of its own, or make the parent a '.row' to put boxes side by side.", keySpan);
		}

		if (run.Id is not null)
		{
			return NoElement(MockupProblems.InvalidElement, $"A run has no id, because an animation's target is a box. Give it a class, such as '{run.Tag}.{run.Id}'.", keySpan);
		}

		if (run.Tag == "br")
		{
			if (value.Kind != MermaidValueKind.Null)
			{
				Fail(MockupProblems.InvalidElement, "A 'br' holds nothing, because it only breaks the line. Write it as '- br:', and put the text after it in a run of its own.", valueSpan);
			}

			return run;
		}

		switch (value.Kind)
		{
			case MermaidValueKind.String:
				run.Text = value.String;
				break;
			case MermaidValueKind.Sequence:
				run.Runs = [];
				ReadRuns(value, valueSpan, run.Runs);
				break;
			case MermaidValueKind.Mapping:
				for (var i = 0; i < value.Entries.Count; i++)
				{
					var pair = value.EntryAt(i);
					var place = _spans.Key(value, i);
					var span = _spans.Value(value, i);
					if (run.Tag != "a" || pair.Key is not ("text" or "href"))
					{
						Fail(MockupProblems.InvalidElement, run.Tag == "a"
							? $"A run takes no attribute but an a's text and href, and '{pair.Key}' is not one. Style a run with a rule, such as 'p a {{ color: red }}'."
							: $"A run takes no attribute, and '{pair.Key}' is one. Write its text after its key, such as '- {run.Tag}: Friday', and style it with a rule, such as 'p {run.Tag} {{ color: red }}'.", place);
					}
					else if (pair.Key == "href")
					{
						run.Href = Text(pair.Value, "href", span);
					}
					else if (pair.Value.Kind == MermaidValueKind.Sequence)
					{
						run.Runs = [];
						ReadRuns(pair.Value, span, run.Runs);
					}
					else
					{
						run.Text = Text(pair.Value, "text", span);
					}
				}

				break;
		}

		return run;
	}

	/// <summary>The problem of a text or children given to an element that holds neither, with what to write instead.</summary>
	private const string SelectText = "'select' holds no text. It shows its value, such as '- select: { value: Monthly }', or its options, such as '- select:' with '- option: Monthly' under it.";

	private static string HoldsNothing(string tag) => tag switch
	{
		"input" or "select" or "textarea" => $"'{tag}' holds no text and no children. It shows its value or its placeholder, such as '- {tag}: {{ placeholder: Name }}'.",
		"img" => "'img' holds no text and no children. It shows its alt, such as '- img: { alt: Logo }'.",
		"progress" => "'progress' holds no text and no children. It is filled to its value over its max, such as '- progress: { value: 3, max: 10 }'.",
		_ => $"'{tag}' holds no text and no children.",
	};

	private void ReadAttributes(MockupElement element, string elementKey, MermaidValue attributes)
	{
		YamlSpan? shown = null;
		YamlSpan? toggled = null;
		for (var i = 0; i < attributes.Entries.Count; i++)
		{
			var pair = attributes.EntryAt(i);
			var name = pair.Key;
			var value = pair.Value;
			var keySpan = _spans.Key(attributes, i);
			var valueSpan = _spans.Value(attributes, i);
			var read = ReadCheckedAttribute(element, elementKey, name, value, keySpan, valueSpan);
			if (read == AttributeRead.Shown)
			{
				shown ??= keySpan;
			}
			else if (read == AttributeRead.Toggled)
			{
				toggled = keySpan;
			}
		}

		if ((element.Text is not null || element.Runs is not null) && element.Children.Count > 0)
		{
			Fail(MockupProblems.InvalidElement, $"'{elementKey}' has text and children. An element has one or the other, so put the text in a child such as 'p'.", element.Line, element.Column);
		}

		// An attribute read for each row may make the element a toggle or not, so each copy is checked when it is drawn.
		if (element.Raw is null)
		{
			CheckToggle(element, shown, toggled);
		}
	}

	/// <summary>
	/// One attribute of an element that is not a use: refused when it is not one of <see cref="AttributeTable"/> or not
	/// one its tag takes, kept as written when it holds a <c>$</c> and is read for each row, and else read.
	/// </summary>
	private AttributeRead ReadCheckedAttribute(MockupElement element, string elementKey, string name, MermaidValue value, YamlSpan keySpan, YamlSpan valueSpan)
	{
		var row = Array.IndexOf(Attributes, name);
		if (row < 0)
		{
			if (name == "rowspan")
			{
				Fail(MockupProblems.UnknownAttribute, "'rowspan' is not supported. A cell spans one row, so write a cell in each row it would span, and leave the ones under the first empty.", keySpan);
			}
			else
			{
				Fail(MockupProblems.UnknownAttribute, $"'{name}' is not an attribute. The attributes are {MockupProblems.List(Attributes)}.", keySpan);
			}

			return AttributeRead.Other;
		}

		var owners = AttributeTable[row].On;
		if (owners.Length > 0 && Array.IndexOf(owners, element.Tag) < 0)
		{
			Fail(MockupProblems.InvalidElement, $"'{name}' is an attribute of {MockupProblems.List(owners)}, and not of '{element.Tag}'.", keySpan);
			return AttributeRead.Other;
		}

		if (value.Kind == MermaidValueKind.String
			&& _converter is null
			&& value.String.Contains('$', StringComparison.Ordinal)
			&& Array.IndexOf(ReadForEachRow, name) >= 0
			&& (name != "value" || element.Tag == "progress"))
		{
			element.Raw ??= [];
			element.Raw.Add(new MockupRawAttribute(name, value.String) { KeyAt = keySpan, ValueAt = valueSpan, Html = _htmlIndent >= 0 });
			return AttributeRead.Other;
		}

		return ReadAttribute(element, elementKey, name, value, keySpan, valueSpan);
	}

	/// <summary>Refuses a text on a checkbox or a radio, at <paramref name="shown"/>, and <c>checked</c> on another input, at <paramref name="toggled"/>.</summary>
	private void CheckToggle(MockupElement element, YamlSpan? shown, YamlSpan? toggled)
	{
		if (element.IsToggle && shown is { } text)
		{
			Fail(MockupProblems.InvalidElement, $"An input of type {element.Type} shows no text. Put its label in an element beside it, such as '- p: Remember me'.", text);
			element.Value = null;
			element.Placeholder = null;
		}

		if (toggled is { } place && !element.IsToggle)
		{
			Fail(MockupProblems.InvalidElement, "'checked' is for an input of type checkbox or radio, such as '- input: { type: checkbox, checked: true }'.", place);
			element.Checked = false;
		}
	}

	/// <summary>What <see cref="ReadAttribute"/> read: a text that an input shows, the state of a toggle, or another attribute.</summary>
	private enum AttributeRead
	{
		Other,
		Shown,
		Toggled,
	}

	/// <summary>One attribute that the element's tag takes, read into the element.</summary>
	private AttributeRead ReadAttribute(MockupElement element, string elementKey, string name, MermaidValue value, YamlSpan keySpan, YamlSpan valueSpan)
	{
		var read = AttributeRead.Other;
		switch (name)
		{
			case "text" or "children" when element.HoldsNothing:
				Fail(MockupProblems.InvalidElement, HoldsNothing(element.Tag), keySpan);
				break;
			case "text" when element.Tag == "select":
				Fail(MockupProblems.InvalidElement, SelectText, keySpan);
				break;
			case "value" when element.Tag == "progress":
				element.Value = Number(value, name, valueSpan, "A progress bar's 'value' is a number from 0, such as 'value: 0.4'.", above: false);
				break;
			case "max":
				element.Max = Number(value, name, valueSpan, "A progress bar's 'max' is a number above 0, such as 'max: 10'.", above: true);
				break;
			case "selected":
				element.Selected = Flag(value, name, valueSpan);
				break;
			case "open":
				element.Open = Flag(value, name, valueSpan);
				break;
			case "value":
				element.Value = Text(value, name, valueSpan);
				read = AttributeRead.Shown;
				break;
			case "placeholder":
				element.Placeholder = Text(value, name, valueSpan);
				read = AttributeRead.Shown;
				break;
			case "name":
				element.Name = Text(value, name, valueSpan);
				break;
			case "alt":
				element.Alt = Text(value, name, valueSpan);
				break;
			case "href":
				element.Href = Text(value, name, valueSpan);
				break;
			case "type":
				if (Text(value, name, valueSpan) is { } type)
				{
					if (MockupElement.IsInputType(type))
					{
						element.Type = type;
					}
					else
					{
						Fail(MockupProblems.InvalidValue, $"'{type}' is not an input's type. The types are {MockupProblems.List(MockupElement.InputTypes)}.", valueSpan);
					}
				}

				break;
			case "checked":
				element.Checked = Flag(value, name, valueSpan);
				read = AttributeRead.Toggled;
				break;
			case "colspan":
				if (Text(value, name, valueSpan) is { } span)
				{
					if (int.TryParse(span, NumberStyles.None, CultureInfo.InvariantCulture, out var columns) && columns is >= 1 and <= MaxColumnSpan)
					{
						element.ColumnSpan = columns;
					}
					else
					{
						Fail(MockupProblems.InvalidValue, $"'colspan' is a whole number of columns from 1 to {MaxColumnSpan}, such as 'colspan: 2'.", valueSpan);
					}
				}

				break;
			case "text" when value.Kind == MermaidValueKind.Sequence:
				element.Runs = [];
				ReadRuns(value, valueSpan, element.Runs);
				break;
			case "text":
				element.Text = Text(value, name, valueSpan);
				break;
			case "children":
				ReadChildren(value, valueSpan, element.Children, elementKey);
				break;
			case "style":
				if (Text(value, name, valueSpan) is { } css)
				{
					element.StyleText = css;
					if (_converter is { } converter)
					{
						converter.ReadDeclarations(css, TextPlace(valueSpan), element.Style);
					}
					else if (_fileName is not { } file)
					{
						MockupCssReader.ReadDeclarations(css, TextPlace(valueSpan), element.Style, _context.Add);
					}
					else
					{
						// A library's body read again for a use's props: its problems and declarations are in the library.
						var from = element.Style.Count;
						var context = _context;
						MockupCssReader.ReadDeclarations(css, TextPlace(valueSpan), element.Style, problem => context.Add(MockupProblems.InFile(problem, file)));
						for (var i = from; i < element.Style.Count; i++)
						{
							var declaration = element.Style[i];
							element.Style[i] = declaration.In(file);
						}
					}
				}

				break;
			case "in":
				ReadIn(element, value, valueSpan);
				break;
			case "each" when _reading is not null:
				Fail(MockupProblems.InvalidElement, $"'each' is in the body of the component {_reading.Name}, and a component sees no data. Put 'each' on the use, such as '- {_reading.Name}: {{ each: plans }}', and give each row's values as props.", keySpan.Line, keySpan.Column);
				break;
			case "each":
				if (Text(value, name, valueSpan) is { } set)
				{
					element.Each = set.Trim();
					element.EachAt = valueSpan;
				}

				break;
			case "if":
				if (Text(value, name, valueSpan) is { } field)
				{
					field = field.Trim();
					if (IsField(field.AsSpan(field.StartsWith('!') ? 1 : 0)))
					{
						element.If = field;
						element.IfAt = valueSpan;
					}
					else
					{
						Fail(MockupProblems.InvalidValue, "'if' names a field of the row, such as 'if: late', or the field with '!' before it to draw the element when the field has no value, as 'if: \"!late\"'.", valueSpan);
					}
				}

				break;
			case "slot":
				if (Text(value, name, valueSpan) is { } slot)
				{
					slot = slot.Trim();
					if (CssText.IsIdentifier(slot))
					{
						element.Slot = slot;
						element.SlotAt = valueSpan;
					}
					else
					{
						Fail(MockupProblems.InvalidValue, $"'{slot}' is not a slot's name. 'slot' names a slot of the component, such as 'slot: actions'.", valueSpan.Line, valueSpan.Column);
					}
				}

				break;
			case "class":
				if (Text(value, name, valueSpan) is { } classes)
				{
					foreach (var range in classes.AsSpan().Split(' '))
					{
						var one = classes.AsSpan()[range];
						if (one.Length == 0)
						{
							continue;
						}

						if (!CssText.IsIdentifier(one))
						{
							Fail(MockupProblems.InvalidValue, $"'{one}' is not a class name.", valueSpan);
							continue;
						}

						element.Classes.Add(one.ToString());
					}
				}

				break;
		}

		return read;
	}

	/// <summary>A boolean attribute's value, <c>true</c> or <c>false</c>, with a problem for anything else.</summary>
	private bool Flag(MermaidValue value, string name, YamlSpan span)
	{
		if (Text(value, name, span) is not { } text)
		{
			return false;
		}

		if (text is not ("true" or "false"))
		{
			Fail(MockupProblems.InvalidValue, $"'{name}' is true or false.", span);
		}

		return text == "true";
	}

	/// <summary>A number as written, from 0 or above 0, or <c>null</c> with <paramref name="problem"/>.</summary>
	private string? Number(MermaidValue value, string name, YamlSpan span, string problem, bool above)
	{
		if (Text(value, name, span) is not { } text)
		{
			return null;
		}

		if (!MockupElement.TryNumber(text, out var number) || (above && number <= 0))
		{
			Fail(MockupProblems.InvalidValue, problem, span);
			return null;
		}

		return text;
	}

	/// <summary>The element a key <c>tag#id.class.class</c> names, with no value yet.</summary>
	private MockupElement? ReadKey(string key, YamlSpan span, bool inLine = false)
	{
		var text = key.AsSpan();
		var tagEnd = text.IndexOfAny('#', '.');
		var tag = (tagEnd < 0 ? text : text[..tagEnd]).ToString();
		if (tag.Length == 0)
		{
			tag = "div";
		}

		var tagSpan = span with { Length = Math.Min(span.Length, tagEnd < 0 ? text.Length : tagEnd) };
		var use = MockupComponent.IsName(tag);
		if (use && !CssText.IsIdentifier(tag))
		{
			return NoElement(MockupProblems.InvalidElement, $"'{tag}' is not a component's name. A name is letters, digits, '-' and '_', such as PlanCard or plan-card.", tagSpan);
		}

		if (tag == "slot" && _reading is not null && key != "slot")
		{
			return NoElement(MockupProblems.InvalidElement, $"'{key}' is not a slot's key. A slot is the key 'slot' alone, as '- slot:' for the default slot or '- slot: actions' for a named one.", span);
		}

		if (tag == "br" && !inLine)
		{
			return NoElement(MockupProblems.InvalidElement, "'br' is a line break inside a paragraph of runs, such as '- p: [First line, br:, Second line]'. Outside one, give each line an element of its own, such as '- p: First line'.", tagSpan);
		}

		if (tag != "br" && !use && (tag == "slot" ? _reading is null : Array.IndexOf(Tags, tag) < 0))
		{
			return tag == "slot"
				? NoElement(MockupProblems.InvalidElement, "'slot' is only for a component's body.", tagSpan)
				: NoElement(MockupProblems.UnknownTag, $"'{tag}' is not a tag. The tags are {MockupProblems.List(Tags)}.", tagSpan);
		}

		var element = new MockupElement { Tag = tag, Line = span.Line, Column = span.Column, File = _fileName };
		var at = tagEnd < 0 ? text.Length : tagEnd;
		while (at < text.Length)
		{
			var mark = text[at];
			var next = text[(at + 1)..].IndexOfAny('#', '.');
			var name = next < 0 ? text[(at + 1)..] : text.Slice(at + 1, next);
			if (!CssText.IsIdentifier(name))
			{
				return NoElement(MockupProblems.InvalidElement, $"'{key}' is not an element's key. A key is a tag, then at most one #id, then any number of .class, such as 'div#main.card'.", span.Line, span.Column + at, 1 + name.Length);
			}

			if (mark == '.')
			{
				element.Classes.Add(name.ToString());
			}
			else if (element.Id is not null || element.Classes.Count > 0)
			{
				return NoElement(MockupProblems.InvalidElement, $"'{key}' is not an element's key. The one #id comes before the classes, such as 'div#main.card'.", span.Line, span.Column + at, 1 + name.Length);
			}
			else if (_reading is not null)
			{
				Fail(MockupProblems.InvalidElement, $"The id '{name}' is in the body of the component {_reading.Name}, which each use draws again, and an id names one element. Write a class, such as '{tag}.{name}', or give the use an id, as '- {_reading.Name}#{name}:'.", span.Line, span.Column + at, 1 + name.Length);
			}
			else
			{
				element.Id = name.ToString();
				if (!_ids.Add(element.Id))
				{
					return NoElement(MockupProblems.DuplicateId, $"The id '{element.Id}' is used twice. An id names one element, so use a class for several.", span.Line, span.Column + at, 1 + name.Length);
				}
			}

			at += 1 + name.Length;
		}

		return element;
	}

	/// <summary>
	/// The problem of a text that YAML needs quoted, in place of the reader's own words when the reader's problem is in
	/// a value written after a key on its line: a text with <c>: </c> in it or that ends in <c>:</c>, and one that starts
	/// with a character YAML reads as syntax. It says what to write, or it is <c>null</c> for any other problem.
	/// </summary>
	private readonly MermaidDiagnostic? Unquoted(MermaidDiagnostic problem)
	{
		var lineStart = OffsetOf(problem.Line, 1);
		var rest = _source[lineStart..];
		var lineEnd = rest.IndexOf('\n');
		var line = (lineEnd < 0 ? rest : rest[..lineEnd]).TrimEnd();
		var at = 0;
		var item = false;
		while (true)
		{
			while (at < line.Length && line[at] == ' ')
			{
				at++;
			}

			if (at + 1 < line.Length && line[at] == '-' && line[at + 1] == ' ')
			{
				at += 2;
				item = true;
				continue;
			}

			break;
		}

		var colon = at;
		while (colon < line.Length && line[colon] != ' ' && !(line[colon] == ':' && (colon + 1 == line.Length || line[colon + 1] == ' ')))
		{
			colon++;
		}

		int start;
		if (colon > at && colon < line.Length && line[colon] == ':')
		{
			start = colon + 1;
			while (start < line.Length && line[start] == ' ')
			{
				start++;
			}
		}
		else if (item && at < line.Length && line[at] is ',' or '!' or '%' or '@' or '`' or '&' or '*')
		{
			// A list's item that is a text, such as a run of a line.
			start = at;
		}
		else
		{
			return null;
		}

		var value = line[start..];
		var comment = value.IndexOf(" #", StringComparison.Ordinal);
		value = (comment < 0 ? value : value[..comment]).TrimEnd();
		if (value.Length == 0 || problem.Column < start + 1)
		{
			return null;
		}

		var text = value.ToString();
		var reason = UnquotedReason(value);
		return reason is null
			? null
			: MockupProblems.Error(MockupProblems.Yaml, $"The text '{text}' {reason}, so it needs quotes. Write {Quoted(text)}.", problem.Line, start + 1, text.Length);
	}

	/// <summary>Why YAML does not read <paramref name="value"/> as a plain text, or <c>null</c> when it may be what it looks like.</summary>
	private static string? UnquotedReason(ReadOnlySpan<char> value)
	{
		var first = value[0];
		switch (first)
		{
			case '"' or '\'':
				var close = value[1..].IndexOf(first);
				return close >= 0 && close + 2 == value.Length ? null : "starts with a quote, which YAML reads as the start of a quoted text";
			case '[' or '{':
				return Closes(value) ? null : $"starts with '{first}', which YAML reads as the start of a {(first == '[' ? "list" : "mapping")}";
			case '|' or '>':
				var header = 1;
				while (header < value.Length && (value[header] is '+' or '-' || char.IsAsciiDigit(value[header])))
				{
					header++;
				}

				return header == value.Length ? null : $"starts with '{first}', which YAML reads as the start of a block of text";
			case '*' or '&' or '!':
				return $"starts with '{first}', which YAML reads as {(first == '*' ? "an alias" : first == '&' ? "an anchor" : "a tag")}";
			case '%' or '@' or '`' or ']' or '}' or ',':
				return $"starts with '{first}', which YAML keeps for itself";
			case '-' or '?' when value.Length == 1 || value[1] == ' ':
				return $"starts with '{first} ', which YAML reads as {(first == '-' ? "a list's item" : "a key")}";
		}

		if (value[^1] == ':')
		{
			return "ends in ':', which YAML reads as a key";
		}

		return value.IndexOf(": ", StringComparison.Ordinal) >= 0 ? "has ': ' in it, which YAML reads as a key and its value" : null;
	}

	/// <summary>Whether a value that opens a flow collection closes it at its end, so that it is the collection it looks like.</summary>
	private static bool Closes(ReadOnlySpan<char> value)
	{
		var depth = 0;
		char quote = default;
		for (var i = 0; i < value.Length; i++)
		{
			var c = value[i];
			if (quote != default)
			{
				quote = c == quote ? default : quote;
				continue;
			}

			if (c is '"' or '\'')
			{
				quote = c;
			}
			else if (c is '[' or '{')
			{
				depth++;
			}
			else if (c is ']' or '}' && --depth == 0)
			{
				return i == value.Length - 1;
			}
		}

		return true;
	}

	/// <summary>A text in the quotes that keep it as it is: double quotes, or single quotes around a text with a double quote.</summary>
	private static string Quoted(string text)
	{
		if (!text.Contains('"', StringComparison.Ordinal))
		{
			return $"\"{text}\"";
		}

		return !text.Contains('\'', StringComparison.Ordinal)
			? $"'{text}'"
			: $"\"{text.Replace("\\", "\\\\", StringComparison.Ordinal).Replace("\"", "\\\"", StringComparison.Ordinal)}\"";
	}

	/// <summary>The text of a scalar value, or <c>null</c> with a problem.</summary>
	private string? Text(MermaidValue value, string key, YamlSpan span)
	{
		if (value.Kind == MermaidValueKind.String)
		{
			return value.String;
		}

		Fail(MockupProblems.InvalidValue, $"'{key}' is a text.", span);
		return null;
	}

	/// <summary>Where the text of the scalar at <paramref name="span"/> starts: after a quote, or on the line under a block scalar's indicator.</summary>
	private readonly MockupTextPlace TextPlace(YamlSpan span)
	{
		if (_htmlIndent >= 0)
		{
			return new(span.Line, span.Column, _htmlIndent);
		}

		var offset = OffsetOf(span.Line, span.Column);
		if (offset >= _source.Length)
		{
			return new(span.Line, span.Column, 0);
		}

		if (_source[offset] is '"' or '\'')
		{
			return new(span.Line, span.Column + 1, 0);
		}

		if (_source[offset] is not ('|' or '>'))
		{
			return new(span.Line, span.Column, 0);
		}

		var lineEnd = _source[offset..].IndexOf('\n');
		var indent = 0;
		if (lineEnd >= 0)
		{
			var next = _source[(offset + lineEnd + 1)..];
			while (indent < next.Length && next[indent] == ' ')
			{
				indent++;
			}
		}

		return new(span.Line + 1, indent + 1, indent);
	}

	private readonly int OffsetOf(int line, int column)
	{
		var offset = 0;
		for (var current = 1; current < line; current++)
		{
			var end = _source[offset..].IndexOf('\n');
			if (end < 0)
			{
				return _source.Length;
			}

			offset += end + 1;
		}

		return Math.Min(_source.Length, offset + column - 1);
	}

	private readonly (int Line, int Column) PlaceOf(int offset)
	{
		var line = 1;
		var lineStart = 0;
		for (var i = 0; i < offset; i++)
		{
			if (_source[i] == '\n')
			{
				line++;
				lineStart = i + 1;
			}
		}

		return (line, offset - lineStart + 1);
	}

	private MockupDocument? Fail(string code, string message, int line, int column, int length = 0)
	{
		if (_converter is not null)
		{
			_context.Add(MockupProblems.Warning(code, message, line, column, length));
			return null;
		}

		_failed = true;
		if (_onePerPlace is not null && !_onePerPlace.Add((_fileName, line, column)))
		{
			return null;
		}

		_context.Add(MockupProblems.Error(code, _prefix + message, line, column, length, _fileName));
		return null;
	}

	private MockupDocument? Fail(string code, string message, YamlSpan span) =>
		Fail(code, message, span.Line, span.Column, span.Length);

	private MockupElement? NoElement(string code, string message, int line, int column, int length = 0)
	{
		Fail(code, message, line, column, length);
		return null;
	}

	private MockupElement? NoElement(string code, string message, YamlSpan span) =>
		NoElement(code, message, span.Line, span.Column, span.Length);
}
