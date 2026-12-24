using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Mockups;

/// <summary>
/// The html form of the element tree: the key <c>html</c>, a text of HTML that <see cref="HtmlReader"/> reads, built into
/// the same elements as the list of <c>body</c>, as docs/mockup.md's "The html form" gives. Each problem is at its place
/// in the HTML, with the code the YAML form gives it.
/// </summary>
internal ref partial struct MockupParser
{
	private const string HtmlKey = "html";

	private void ReadHtml(MermaidValue entry, YamlSpan span, MockupDocument document)
	{
		if (entry.Kind != MermaidValueKind.String)
		{
			Fail(MockupProblems.InvalidValue, "'html' is the element tree as HTML text, in a '|' block, such as 'html: |' with '  <h1>Plans</h1>' under it.", span);
			return;
		}

		document.HtmlForm = true;
		var place = TextPlace(span);
		var problems = new List<MermaidDiagnostic>();
		var nodes = HtmlReader.Read(entry.String, problems, _context.Limits, place.Line, place.Column, place.Indent, _context.Checkpoint);
		foreach (var problem in problems)
		{
			_context.Add(problem with { Code = MockupProblems.Html });
		}

		_htmlIndent = place.Indent;
		ReadHtmlStyles(nodes, document);
		ReadHtmlChildren(Visible(nodes), document.Body, keep: false);
		_htmlIndent = -1;
	}

	/// <summary>
	/// Reads the tree of a prototype that <see cref="MockupFromHtml"/> has made into one the html form takes, into
	/// <paramref name="body"/>. Each problem is a warning, and what it is on is dropped. The converter reads each
	/// <c>style</c> attribute and gets each box with the element of the tree it is made from.
	/// </summary>
	public static void ReadConverted(List<HtmlNode> nodes, List<MockupElement> body, MockupParseContext context, MockupFromHtml converter)
	{
		var parser = new MockupParser([], context);
		parser._converter = converter;
		parser._htmlIndent = 0;
		parser.ReadHtmlChildren(nodes, body, keep: false);
	}

	/// <summary>Adds the rules of each <c>&lt;style&gt;</c> block, in the order they come, after those of <c>style</c>.</summary>
	private void ReadHtmlStyles(List<HtmlNode> nodes, MockupDocument document)
	{
		foreach (var node in nodes)
		{
			if (node is not HtmlElement element)
			{
				continue;
			}

			if (!element.Is("style"))
			{
				ReadHtmlStyles(element.Children, document);
				continue;
			}

			if (element.Attributes.Count > 0)
			{
				var attribute = element.Attributes[0];
				Fail(MockupProblems.UnknownAttribute, $"A <style> block takes no attribute, and '{attribute.Name}' is one. Write its rules alone between <style> and </style>.", KeyOf(attribute));
			}

			if (element.Children is not [HtmlText text])
			{
				continue;
			}

			var css = text.Text;
			var line = text.Line;
			var column = text.Column;
			var lineBreak = css.StartsWith("\r\n", StringComparison.Ordinal) ? 2 : css.StartsWith('\n') ? 1 : 0;
			if (lineBreak > 0)
			{
				css = css[lineBreak..];
				line++;
				column = _htmlIndent + 1;
			}

			// The spaces in front of an end tag on a line of its own.
			var end = css.Length;
			while (end > 0 && css[end - 1] is ' ' or '\t')
			{
				end--;
			}

			if (end == 0 || css[end - 1] == '\n')
			{
				css = css[..end];
			}

			if (css.Length == 0)
			{
				continue;
			}

			MockupCssReader.ReadRules(css, new MockupTextPlace(line, column, _htmlIndent), document.Rules, _context.Add);
			document.StyleText = document.StyleText.Length == 0 || document.StyleText.EndsWith('\n')
				? document.StyleText + css
				: document.StyleText + "\n" + css;
		}
	}

	/// <summary>
	/// The nodes that draw: every node but a <c>style</c> block, which <see cref="ReadHtmlStyles"/> reads, and a
	/// <c>script</c>, a <c>template</c> or a <c>noscript</c>, which is a problem.
	/// </summary>
	private List<HtmlNode> Visible(List<HtmlNode> nodes)
	{
		var visible = new List<HtmlNode>(nodes.Count);
		foreach (var node in nodes)
		{
			if (node is HtmlElement element && (element.Is("style") || element.Is("script") || element.Is("template") || element.Is("noscript")))
			{
				if (!element.Is("style"))
				{
					Fail(MockupProblems.UnknownTag, $"'<{element.Name}>' is not drawn, because a mockup runs no script. Write what the screen shows as elements, and each state it can be in in 'states'.", TagSpan(element));
				}

				continue;
			}

			visible.Add(node);
		}

		return visible;
	}

	/// <summary>
	/// The elements of <paramref name="nodes"/>, each a box, where a text beside them and the inline tags around it are a
	/// <c>span</c> of runs.
	/// </summary>
	private void ReadHtmlChildren(List<HtmlNode> nodes, List<MockupElement> into, bool keep)
	{
		var start = -1;
		var hasText = false;
		for (var i = 0; i < nodes.Count; i++)
		{
			var node = nodes[i];
			if (node is HtmlText text)
			{
				start = start < 0 ? i : start;
				hasText |= !IsBlank(text.Text);
				continue;
			}

			var element = (HtmlElement)node;
			if (IsInline(element))
			{
				start = start < 0 ? i : start;
				continue;
			}

			ReadHtmlGroup(nodes, start, i, hasText, into, keep);
			start = -1;
			hasText = false;
			ReadHtmlElement(element, into, keep);
		}

		ReadHtmlGroup(nodes, start, nodes.Count, hasText, into, keep);
	}

	/// <summary>
	/// The texts and inline tags from <paramref name="start"/> to <paramref name="end"/> beside a box: a <c>span</c> when
	/// one of them is a text, and else a box for each tag.
	/// </summary>
	private void ReadHtmlGroup(List<HtmlNode> nodes, int start, int end, bool hasText, List<MockupElement> into, bool keep)
	{
		if (start < 0)
		{
			return;
		}

		if (!hasText)
		{
			for (var i = start; i < end; i++)
			{
				if (nodes[i] is HtmlElement element)
				{
					ReadHtmlElement(element, into, keep);
				}
			}

			return;
		}

		var first = start;
		while (nodes[first] is HtmlText blank && IsBlank(blank.Text))
		{
			first++;
		}

		var place = nodes[first];
		CountHtmlElement(place.Line, place.Column);
		var span = new MockupElement { Tag = "span", Line = place.Line, Column = place.Column, File = _fileName };
		var inline = false;
		for (var i = start; i < end; i++)
		{
			inline |= nodes[i] is HtmlElement;
		}

		if (inline)
		{
			span.Runs = ReadHtmlRuns(nodes, start, end);
		}
		else
		{
			span.Text = Collapse(JoinedText(nodes.GetRange(start, end - start)));
		}

		into.Add(span);
	}

	private void ReadHtmlElement(HtmlElement html, List<MockupElement> into, bool keep)
	{
		_context.Checkpoint.Check();
		CountHtmlElement(html.Line, html.Column);
		var tagSpan = TagSpan(html);
		if (ReadHtmlKey(html, inLine: false) is not { } element)
		{
			return;
		}

		var nodes = Visible(html.Children);
		if (element.IsUse)
		{
			ReadHtmlUse(html, element, nodes, keep);
			into.Add(element);
			return;
		}

		YamlSpan? shown = null;
		YamlSpan? toggled = null;
		foreach (var attribute in html.Attributes)
		{
			var name = attribute.Name.ToLowerInvariant();
			var keySpan = KeyOf(attribute);
			if (name == "id")
			{
				ReadHtmlId(element, attribute);
				continue;
			}

			if (name is "text" or "children")
			{
				Fail(MockupProblems.UnknownAttribute, $"'{name}' is not an attribute of the html form. Write the element's {name} between its start tag and its end tag.", keySpan);
				continue;
			}

			var read = ReadCheckedAttribute(element, element.Tag, name, MermaidValue.FromString(HtmlValue(name, attribute)), keySpan, ValueOf(attribute));
			if (read == AttributeRead.Shown)
			{
				shown ??= keySpan;
			}
			else if (read == AttributeRead.Toggled)
			{
				toggled = keySpan;
			}
		}

		ReadHtmlContent(element, nodes, keep || element.Tag == "pre");
		if (element.Tag == "icon" && string.IsNullOrWhiteSpace(element.Name))
		{
			Fail(MockupProblems.InvalidElement, "An icon needs its name, such as '<icon name=\"search\"></icon>'.", tagSpan);
		}

		if (element.Raw is null)
		{
			CheckToggle(element, shown, toggled);
		}

		_converter?.Mapped(html, element);
		into.Add(element);
	}

	/// <summary>
	/// What an element holds: its text, its runs when a text has inline tags beside it, or its children. A textarea's
	/// text is its value and an icon's its name.
	/// </summary>
	private void ReadHtmlContent(MockupElement element, List<HtmlNode> nodes, bool keep)
	{
		var hasText = false;
		var hasElement = false;
		var hasBlock = false;
		HtmlNode? place = null;
		foreach (var node in nodes)
		{
			if (node is HtmlText text)
			{
				if (!IsBlank(text.Text))
				{
					hasText = true;
					place ??= node;
				}

				continue;
			}

			hasElement = true;
			hasBlock |= !IsInline((HtmlElement)node);
			place ??= node;
		}

		if (place is null)
		{
			return;
		}

		var at = new YamlSpan(place.Line, place.Column, 0);
		if (element.Tag == "textarea" && !hasElement)
		{
			if (element.Value is not null)
			{
				Fail(MockupProblems.InvalidElement, "A textarea's value is its text or its 'value' attribute, and this one has both. Keep one.", at);
				return;
			}

			ReadAttribute(element, element.Tag, "value", MermaidValue.FromString(JoinedText(nodes)), at, at);
			return;
		}

		if (element.Tag == "icon" && !hasElement)
		{
			if (element.Name is not null)
			{
				Fail(MockupProblems.InvalidElement, "An icon's name is its text or its 'name' attribute, and this one has both. Keep one.", at);
				return;
			}

			element.Name = Collapse(JoinedText(nodes));
			return;
		}

		if (element.Tag == "select" && hasText)
		{
			Fail(MockupProblems.InvalidElement, "'select' holds no text. It shows its value, such as '<select value=\"Monthly\"></select>', or its options, such as '<select><option>Monthly</option></select>'.", at);
			return;
		}

		if (element.HoldsNothing)
		{
			Fail(MockupProblems.InvalidElement, HtmlHoldsNothing(element.Tag), at);
			return;
		}

		if (!hasElement)
		{
			var text = keep ? JoinedText(nodes) : Collapse(JoinedText(nodes));
			element.Text = text.Length == 0 ? null : text;
		}
		else if (!hasBlock && (hasText || element.Tag is "p" or "h1" or "h2" or "h3" or "h4" or "h5" or "h6"))
		{
			element.Runs = ReadHtmlRuns(nodes, 0, nodes.Count);
		}
		else
		{
			ReadHtmlChildren(nodes, element.Children, keep);
		}
	}

	private static string HtmlHoldsNothing(string tag) => tag switch
	{
		"input" => "'input' holds no text and no children. It shows its value or its placeholder, such as '<input placeholder=\"Name\">'.",
		"img" => "'img' holds no text and no children. It shows its alt, such as '<img alt=\"Logo\">'.",
		"progress" => "'progress' holds no text and no children. It is filled to its value over its max, such as '<progress value=\"3\" max=\"10\"></progress>'.",
		_ => $"'{tag}' holds no text and no children.",
	};

	/// <summary>A use of a component: its props and its attributes, and its text, which is the prop <c>text</c>, or its children.</summary>
	private void ReadHtmlUse(HtmlElement html, MockupElement use, List<HtmlNode> nodes, bool keep)
	{
		foreach (var attribute in html.Attributes)
		{
			var name = attribute.Name.ToLowerInvariant();
			var keySpan = KeyOf(attribute);
			var valueSpan = ValueOf(attribute);
			if (name == "id")
			{
				ReadHtmlId(use, attribute);
				continue;
			}

			if (name == "children")
			{
				Fail(MockupProblems.UnknownAttribute, "'children' is not an attribute of the html form. Write the use's children between its start tag and its end tag.", keySpan);
				continue;
			}

			if (Array.IndexOf(UseAttributes, name) < 0)
			{
				use.Props ??= [];
				use.Props.Add(new MockupRawAttribute(attribute.Name, attribute.Value) { KeyAt = keySpan, ValueAt = valueSpan });
				continue;
			}

			if (attribute.Value.Contains('$', StringComparison.Ordinal) && name is "class" or "style" or "in")
			{
				use.Raw ??= [];
				use.Raw.Add(new MockupRawAttribute(name, attribute.Value) { KeyAt = keySpan, ValueAt = valueSpan, Html = true });
				continue;
			}

			ReadAttribute(use, use.Tag, name, MermaidValue.FromString(attribute.Value), keySpan, valueSpan);
		}

		HtmlNode? text = null;
		foreach (var node in nodes)
		{
			if (node is HtmlElement)
			{
				ReadHtmlChildren(nodes, use.Children, keep);
				return;
			}

			text ??= IsBlank(((HtmlText)node).Text) ? null : node;
		}

		if (text is null)
		{
			return;
		}

		var at = new YamlSpan(text.Line, text.Column, 0);
		if (Given(use, "text") is not null)
		{
			Fail(MockupProblems.InvalidElement, $"The use of {use.Tag} gives the prop 'text' twice, as an attribute and as its text. Keep one.", at);
			return;
		}

		use.Props ??= [];
		use.Props.Add(new MockupRawAttribute("text", Collapse(JoinedText(nodes))) { KeyAt = at, ValueAt = at });
	}

	/// <summary>The runs of a line from <paramref name="start"/> to <paramref name="end"/>: each text, and each inline tag.</summary>
	private List<MockupRun> ReadHtmlRuns(List<HtmlNode> nodes, int start, int end)
	{
		var runs = new List<MockupRun>();
		for (var i = start; i < end; i++)
		{
			if (nodes[i] is HtmlText text)
			{
				var words = Collapse(text.Text);
				if (words.Length > 0)
				{
					runs.Add(new MockupRun(words, null));
				}
			}
			else if (ReadHtmlRun((HtmlElement)nodes[i]) is { } run)
			{
				runs.Add(new MockupRun(null, run));
			}
		}

		return runs;
	}

	/// <summary>An inline tag of a line: a run's tag with its classes, and its text, its runs or an a's href, or a br.</summary>
	private MockupElement? ReadHtmlRun(HtmlElement html)
	{
		CountHtmlElement(html.Line, html.Column);
		var tagSpan = TagSpan(html);
		if (ReadHtmlKey(html, inLine: true) is not { } run)
		{
			return null;
		}

		if (run.Tag != "br" && !MockupRun.IsRunTag(run.Tag))
		{
			return NoElement(MockupProblems.InvalidElement, $"'{run.Tag}' is a box, and a box is not drawn inside a line of text. A run is span, strong, b, em, i, u, s, mark, a, small, code or kbd, and br breaks the line. Give the '{run.Tag}' a line of its own, or make the parent a '.row' to put boxes side by side.", tagSpan);
		}

		foreach (var attribute in html.Attributes)
		{
			var name = attribute.Name.ToLowerInvariant();
			var keySpan = KeyOf(attribute);
			if (name == "class")
			{
				ReadAttribute(run, run.Tag, name, MermaidValue.FromString(attribute.Value), keySpan, ValueOf(attribute));
			}
			else if (name == "href" && run.Tag == "a")
			{
				run.Href = attribute.Value;
			}
			else if (name == "id")
			{
				Fail(MockupProblems.InvalidElement, $"A run has no id, because an animation's target is a box. Give it a class, such as '<{run.Tag} class=\"{attribute.Value}\">'.", keySpan);
			}
			else
			{
				Fail(MockupProblems.InvalidElement, run.Tag == "a"
					? $"A run takes no attribute but class and an a's href, and '{name}' is not one. Style a run with a rule, such as 'p a {{ color: red }}'."
					: $"A run takes no attribute but class, and '{name}' is one. Style it with a rule, such as 'p {run.Tag} {{ color: red }}'.", keySpan);
			}
		}

		var nodes = Visible(html.Children);
		var inline = false;
		foreach (var node in nodes)
		{
			inline |= node is HtmlElement;
		}

		if (inline)
		{
			run.Runs = ReadHtmlRuns(nodes, 0, nodes.Count);
		}
		else if (Collapse(JoinedText(nodes)) is { Length: > 0 } text)
		{
			run.Text = text;
		}

		return run;
	}

	/// <summary>The element a start tag names, with no attribute yet. An id and classes are attributes, not part of the name.</summary>
	private MockupElement? ReadHtmlKey(HtmlElement html, bool inLine)
	{
		var span = TagSpan(html);
		if (html.Name.AsSpan().IndexOfAny('#', '.') >= 0)
		{
			return NoElement(MockupProblems.UnknownTag, $"'{html.Name}' is not a tag. In HTML an id and classes are attributes, such as '<div id=\"main\" class=\"card\">'.", span);
		}

		return ReadKey(TagOf(html.Name), span, inLine);
	}

	/// <summary>An element's <c>id</c>, a CSS identifier no other element has.</summary>
	private void ReadHtmlId(MockupElement element, HtmlAttribute attribute)
	{
		var span = ValueOf(attribute);
		if (!CssText.IsIdentifier(attribute.Value))
		{
			Fail(MockupProblems.InvalidValue, $"'{attribute.Value}' is not an id. An id is a CSS identifier, such as 'main'.", span);
			return;
		}

		if (!_ids.Add(attribute.Value))
		{
			Fail(MockupProblems.DuplicateId, $"The id '{attribute.Value}' is used twice. An id names one element, so use a class for several.", span);
			return;
		}

		element.Id = attribute.Value;
	}

	/// <summary>
	/// The names of an html <c>in</c>, separated by spaces, kept until every state is read. Each is a state's name or the
	/// slug of its class, as <c>in-review</c> for the state In review.
	/// </summary>
	private void ReadInWords(MockupElement element, string text, YamlSpan span)
	{
		var names = new List<(string Name, int Line, int Column)>();
		var at = 0;
		while (at < text.Length)
		{
			if (IsHtmlSpace(text[at]))
			{
				at++;
				continue;
			}

			var end = at;
			while (end < text.Length && !IsHtmlSpace(text[end]))
			{
				end++;
			}

			names.Add((text[at..end], span.Line, span.Column + at));
			at = end;
		}

		if (names.Count == 0)
		{
			Fail(MockupProblems.InvalidValue, "'in' is the names of the states the element is drawn in, separated by spaces, such as in=\"List Dialog\".", span);
			return;
		}

		_ins.Add((element, names, true));
	}

	/// <summary>
	/// The tag a start tag's name gives. A name that starts with a capital letter or holds a hyphen is a component's, and
	/// keeps its case, unless it is a tag written all in capitals, as <c>DIV</c>. Any other name is a tag in lower case.
	/// </summary>
	private static string TagOf(string name)
	{
		var lower = name.ToLowerInvariant();
		if (!MockupComponent.IsName(name))
		{
			return lower;
		}

		return name == name.ToUpperInvariant() && (Array.IndexOf(Tags, lower) >= 0 || lower is "br" or "slot") ? lower : name;
	}

	/// <summary>Whether an element is drawn inside a line of text, as a run or a br.</summary>
	private static bool IsInline(HtmlElement element)
	{
		var tag = TagOf(element.Name);
		return tag == "br" || MockupRun.IsRunTag(tag);
	}

	/// <summary>
	/// An attribute's value as the YAML form writes it. A flag, <c>checked</c>, <c>selected</c> or <c>open</c>, written
	/// alone, empty or as its own name, is <c>true</c>.
	/// </summary>
	private static string HtmlValue(string name, HtmlAttribute attribute) =>
		name is "checked" or "selected" or "open"
			&& (!attribute.HasValue || attribute.Value.Length == 0 || string.Equals(attribute.Value, name, StringComparison.OrdinalIgnoreCase))
			? "true"
			: attribute.Value;

	private void CountHtmlElement(int line, int column)
	{
		if (++_elements > _context.Limits.MaxElements)
		{
			throw new MermaidResourceLimitException(nameof(ResourceLimits.MaxElements), _elements, _context.Limits.MaxElements, line, column);
		}
	}

	/// <summary>The texts of <paramref name="nodes"/>, joined as written.</summary>
	private static string JoinedText(List<HtmlNode> nodes)
	{
		var joined = "";
		foreach (var node in nodes)
		{
			if (node is HtmlText text)
			{
				joined += text.Text;
			}
		}

		return joined;
	}

	/// <summary>The text with each run of HTML's white space as one space, and none at either end.</summary>
	private static string Collapse(string text)
	{
		var builder = new System.Text.StringBuilder(text.Length);
		var space = false;
		foreach (var c in text)
		{
			if (IsHtmlSpace(c))
			{
				space = builder.Length > 0;
				continue;
			}

			if (space)
			{
				builder.Append(' ');
				space = false;
			}

			builder.Append(c);
		}

		return builder.ToString();
	}

	private static bool IsBlank(string text)
	{
		foreach (var c in text)
		{
			if (!IsHtmlSpace(c))
			{
				return false;
			}
		}

		return true;
	}

	private static bool IsHtmlSpace(char c) => c is ' ' or '\t' or '\n' or '\r' or '\f';

	/// <summary>The place of a start tag, from its <c>&lt;</c> to the end of its name.</summary>
	private static YamlSpan TagSpan(HtmlElement element) => new(element.Line, element.Column, element.Name.Length + 1);

	private static YamlSpan KeyOf(HtmlAttribute attribute) => new(attribute.Line, attribute.Column, attribute.Name.Length);

	private static YamlSpan ValueOf(HtmlAttribute attribute) => new(attribute.ValueLine, attribute.ValueColumn, attribute.ValueLength);
}
