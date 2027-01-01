using System.Text;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Mockups;

/// <summary>
/// Converts a one-file HTML prototype into a mockup, for <see cref="Mockup.FromHtml"/> and <c>stm mockup --from-html</c>.
/// It reads the HTML with <see cref="HtmlReader"/>, makes its tree into one the html form takes, with the tags of
/// <see cref="MockupParser.TagGroups"/> where a browser draws them, and reads that tree into elements with the html
/// form's own reading, <see cref="MockupParser.ReadConverted"/>. Its <c>style</c> blocks and attributes are read with
/// <see cref="MockupCssReader"/>, and the document is written with <see cref="MockupWriter"/>. Where the html form
/// gives an error, the converter drops what it is on and gives a warning placed in the HTML.
/// </summary>
internal sealed partial class MockupFromHtml
{
	/// <summary>The tags of HTML's text inside a line that a mockup has no run for, which become a <c>span</c>.</summary>
	private static readonly string[] InlineTags = BuildInlineTags();

	private static string[] BuildInlineTags() =>
		["abbr", "cite", "time", "sup", "sub", "q", "var", "dfn", "ins", "del", "samp", "data", "bdi", "bdo", "font", "tt", "big"];

	/// <summary>The input types HTML draws as a button, whose value is its text.</summary>
	private static readonly string[] ButtonTypes = BuildButtonTypes();

	private static string[] BuildButtonTypes() => ["submit", "button", "reset", "image"];

	private readonly List<MermaidDiagnostic> _diagnostics = [];
	private readonly ResourceLimits _limits;
	private readonly List<MockupElement> _body = [];

	/// <summary>The declarations an element's attributes give, such as <c>hidden</c>, which come before its style.</summary>
	private readonly Dictionary<HtmlElement, List<MockupDeclaration>> _hints = [];

	/// <summary>The elements of the HTML that are kept, which is 0 for a source with none.</summary>
	private int _kept;

	private MockupFromHtml(ResourceLimits limits) => _limits = limits;

	/// <summary>
	/// The mockup <paramref name="html"/> converts to, or <c>null</c> when it holds no element, with each problem in
	/// <paramref name="diagnostics"/> in the order of their places in the HTML.
	/// </summary>
	public static string? Convert(string html, double canvasWidth, ICollection<MermaidDiagnostic> diagnostics, ResourceLimits limits)
	{
		var converter = new MockupFromHtml(limits);
		try
		{
			return converter.Run(html, canvasWidth);
		}
		finally
		{
			var ordered = new List<(MermaidDiagnostic Diagnostic, int Index)>(converter._diagnostics.Count);
			for (var i = 0; i < converter._diagnostics.Count; i++)
			{
				ordered.Add((converter._diagnostics[i], i));
			}

			ordered.Sort(static (a, b) =>
				a.Diagnostic.Line != b.Diagnostic.Line ? a.Diagnostic.Line.CompareTo(b.Diagnostic.Line)
				: a.Diagnostic.Column != b.Diagnostic.Column ? a.Diagnostic.Column.CompareTo(b.Diagnostic.Column)
				: a.Index.CompareTo(b.Index));
			foreach (var (diagnostic, _) in ordered)
			{
				diagnostics.Add(diagnostic);
			}
		}
	}

	/// <summary>
	/// Reads each declaration of a <c>style</c> attribute into <paramref name="into"/> for the html form's reading, and
	/// drops each one the subset refuses with a warning.
	/// </summary>
	internal void ReadDeclarations(string text, MockupTextPlace place, List<MockupDeclaration> into) =>
		MockupCssReader.ReadDeclarations(text, place, into, problem => Dropped(problem, text, place, into));

	/// <summary>
	/// Adds the declarations of <paramref name="html"/>'s attributes before those of its style, once the html form's
	/// reading has made <paramref name="element"/> from it, and drops what a table's row or cell does not take.
	/// </summary>
	internal void Mapped(HtmlElement html, MockupElement element)
	{
		if (_hints.TryGetValue(html, out var hints))
		{
			element.Style.InsertRange(0, hints);
		}

		DropTableSpacing(element.Tag, element.Style);
	}

	private string? Run(string html, double canvasWidth)
	{
		var read = new List<MermaidDiagnostic>();
		var nodes = HtmlReader.Read(html, read, _limits);
		foreach (var problem in read)
		{
			Warn(MockupProblems.Html, $"{problem.Message} It is read as a browser recovers from it.", problem.Line, problem.Column, problem.Length);
		}

		var tree = new List<HtmlNode>();
		PrepareFlow(nodes, null, tree);
		if (_kept == 0)
		{
			_diagnostics.Add(MockupProblems.Error(MockupProblems.Html, "The file holds no HTML element to draw. A prototype is HTML with its elements in the body, such as '<main><h1>Plans</h1></main>'.", 0, 0));
			return null;
		}

		var context = new MockupParseContext(0, _limits, Checkpoint.Start(_limits, CancellationToken.None), _diagnostics);
		MockupParser.ReadConverted(tree, _body, context, this);
		var document = new MockupDocument
		{
			Body = _body,
			Preset = "none",
			DefaultPreset = MockupPresets.Default,
			CanvasWidth = canvasWidth,
		};
		return Verified(document);
	}

	/// <summary>
	/// Adds <paramref name="nodes"/> to <paramref name="into"/> with <c>html</c>, <c>head</c> and <c>body</c> replaced by
	/// what they hold, each <c>style</c> read, and the elements that draw nothing dropped.
	/// </summary>
	private void Expand(List<HtmlNode> nodes, List<HtmlNode> into)
	{
		foreach (var node in nodes)
		{
			if (node is not HtmlElement element)
			{
				into.Add(node);
				continue;
			}

			switch (Lower(element.Name))
			{
				case "html" or "head":
					Expand(element.Children, into);
					break;
				case "body":
					ReadBodyAttributes(element);
					Expand(element.Children, into);
					break;
				case "style":
					if (element.Children is [HtmlText css])
					{
						ReadStyleSheet(css);
					}

					break;
				case "meta" or "title" or "base":
					break;
				case "script":
					Warn(MockupProblems.UnknownTag, "'<script>' is dropped, because a mockup runs no script. Write the screen as the script would leave it.", element);
					break;
				case "template":
					Warn(MockupProblems.UnknownTag, "'<template>' is dropped, because a browser draws it only once a script uses it.", element);
					break;
				case "noscript":
					Warn(MockupProblems.UnknownTag, "'<noscript>' is dropped with what it holds, because a browser that runs scripts does not draw it.", element);
					break;
				case "link":
					Warn(MockupProblems.UnknownTag, "'<link>' is dropped, because STM fetches no file. Put the rules in a '<style>' block.", element);
					break;
				case "datalist":
					Warn(MockupProblems.UnknownTag, "'<datalist>' is dropped, because it draws nothing until a person types.", element);
					break;
				default:
					into.Add(element);
					break;
			}
		}
	}

	/// <summary>Adds what <paramref name="nodes"/> give under a parent of the tag <paramref name="parent"/>, or the canvas for <c>null</c>.</summary>
	private void PrepareFlow(List<HtmlNode> nodes, string? parent, List<HtmlNode> into)
	{
		var expanded = new List<HtmlNode>();
		Expand(nodes, expanded);
		PrepareEach(expanded, parent, into);
	}

	/// <summary>Adds each text and each kept element of nodes that <see cref="Expand"/> has given.</summary>
	private void PrepareEach(List<HtmlNode> expanded, string? parent, List<HtmlNode> into)
	{
		foreach (var node in expanded)
		{
			if (node is HtmlText text)
			{
				into.Add(Escaped(text));
			}
			else if (Prepared((HtmlElement)node, parent) is { } element)
			{
				into.Add(element);
			}
		}
	}

	/// <summary>
	/// The element the html form takes in place of <paramref name="html"/>, under a parent of the tag
	/// <paramref name="parent"/>, or <c>null</c> when it is dropped. <paramref name="first"/> is a details' summary or a
	/// fieldset's legend that is drawn first.
	/// </summary>
	private HtmlElement? Prepared(HtmlElement html, string? parent, bool first = false)
	{
		var name = Lower(html.Name);
		var tag = TagOf(html, name, parent, first);
		if (tag is null)
		{
			return null;
		}

		_kept++;
		var element = new HtmlElement(tag, html.Line, html.Column, html.Length);
		PrepareAttributes(html, name, element);
		switch (tag)
		{
			case "img" or "progress":
				// An svg's or a canvas's content is its picture, which the placeholder stands for, and what a progress
				// holds is drawn only by a browser that has no progress bar.
				break;
			case "button" when name == "input":
				ButtonText(html, element);
				break;
			case "pre":
				PreparePre(html, element);
				break;
			case "select":
				PrepareOptions(html, element);
				break;
			case "table":
				PrepareTable(html, element);
				break;
			case "thead" or "tbody" or "tfoot" or "tr":
				PrepareRows(html, element, tag == "tr" ? "td" : "tr");
				break;
			case "ul" or "ol":
				PrepareItems(html, element);
				break;
			case "details" or "fieldset":
				PrepareFirst(html, element);
				break;
			default:
				PrepareFlow(html.Children, tag, element.Children);
				break;
		}

		return element;
	}

	/// <summary>The tag an element is drawn with, or <c>null</c> when it is dropped, with the warning of a tag the subset does not have.</summary>
	private string? TagOf(HtmlElement html, string name, string? parent, bool first)
	{
		switch (name)
		{
			case "svg" or "canvas":
				Warn(MockupProblems.UnknownTag, $"'<{html.Name}>' is drawn as an img placeholder, because STM draws no inline SVG or canvas. An icon the host has is '<icon name=\"material-symbols:search\">'.", html);
				return "img";
			case "menu":
				Warn(MockupProblems.UnknownTag, "'<menu>' is drawn as a ul, the list a browser draws it as.", html);
				return "ul";
			case "input" when html.Attribute("type") is { } typed:
				var type = typed.Value.Trim().ToLowerInvariant();
				if (type == "hidden")
				{
					Warn(MockupProblems.UnknownTag, "An input of type hidden is dropped, because it draws nothing.", html);
					return null;
				}

				return Array.IndexOf(ButtonTypes, type) >= 0 ? "button" : "input";
			case "summary" or "legend":
				return first ? name : "div";
			case "caption":
				return parent == "table" ? name : "div";
			case "tr" when parent is not ("table" or "thead" or "tbody" or "tfoot"):
			case "thead" or "tbody" or "tfoot" when parent != "table":
			case "th" or "td" when parent != "tr":
			case "li" when parent is not ("ul" or "ol"):
			case "option" when parent != "select":
				Warn(MockupProblems.InvalidElement, $"'<{html.Name}>' is drawn as a div, because it stands outside {Outside(name)}.", html);
				return "div";
			case "slot":
				break;
			default:
				if (name == "br" || IsTag(name))
				{
					return name;
				}

				break;
		}

		if (Array.IndexOf(InlineTags, name) >= 0)
		{
			Warn(MockupProblems.UnknownTag, $"'<{html.Name}>' is drawn as a span, because a mockup has no tag '{name}'.", html);
			return "span";
		}

		Warn(MockupProblems.UnknownTag, $"'<{html.Name}>' is drawn as a div, because a mockup has no tag '{name}'. stm mockup --reference lists the tags.", html);
		return "div";
	}

	private static string Outside(string tag) => tag switch
	{
		"tr" => "a table",
		"th" or "td" => "a row",
		"li" => "a ul or an ol",
		"option" => "a select",
		_ => "a table",
	};

	/// <summary>The text of an input drawn as a button: its value, or what a browser writes on a submit or a reset.</summary>
	private static void ButtonText(HtmlElement html, HtmlElement button)
	{
		if (html.Attribute("value") is { } value)
		{
			if (value.Value.Length > 0)
			{
				button.Children.Add(new HtmlText(Escape(value.Value), value.ValueLine, value.ValueColumn, value.ValueLength));
			}

			return;
		}

		var type = html.Attribute("type")!.Value.Trim().ToLowerInvariant();
		var text = type == "reset" ? "Reset" : type == "submit" ? "Submit" : null;
		if (text is not null)
		{
			button.Children.Add(new HtmlText(text, html.Line, html.Column, 0));
		}
	}

	/// <summary>A pre's text as written, or a code under it with that text, as a pre is written around code.</summary>
	private void PreparePre(HtmlElement html, HtmlElement pre)
	{
		var inner = new List<HtmlNode>();
		Expand(html.Children, inner);
		HtmlElement? code = null;
		var others = false;
		foreach (var node in inner)
		{
			if (node is HtmlElement element && element.Is("code") && code is null)
			{
				code = element;
			}
			else if (node is HtmlElement || (node is HtmlText text && !IsSpace(text.Text)))
			{
				others = true;
			}
		}

		if (code is not null && !others)
		{
			_kept++;
			var child = new HtmlElement("code", code.Line, code.Column, code.Length);
			PrepareAttributes(code, "code", child);
			var codeInner = new List<HtmlNode>();
			Expand(code.Children, codeInner);
			SetPreText(child, codeInner);
			pre.Children.Add(child);
			return;
		}

		SetPreText(pre, inner);
	}

	private void SetPreText(HtmlElement element, List<HtmlNode> inner)
	{
		foreach (var node in inner)
		{
			if (node is HtmlElement tagged && !tagged.Is("br"))
			{
				Warn(MockupProblems.InvalidElement, $"'<{tagged.Name}>' in a pre is dropped and its text kept, because a pre holds its text as written.", tagged);
			}
		}

		var text = TextOf(inner);
		if (text.Length > 0)
		{
			var place = FirstPlace(inner);
			element.Children.Add(new HtmlText(Escape(text), place.Line, place.Column, text.Length));
		}
	}

	/// <summary>A select's options, with an optgroup's options in their place and one option selected at most.</summary>
	private void PrepareOptions(HtmlElement html, HtmlElement select)
	{
		var inner = new List<HtmlNode>();
		Expand(html.Children, inner);
		var options = new List<HtmlElement>();
		foreach (var node in inner)
		{
			if (node is HtmlText text)
			{
				if (!IsSpace(text.Text))
				{
					Warn(MockupProblems.InvalidElement, "Text in a select is dropped, because a select holds only options.", text.Line, text.Column, text.Length);
				}
			}
			else if (node is HtmlElement element && element.Is("option"))
			{
				options.Add(element);
			}
			else if (node is HtmlElement group && group.Is("optgroup"))
			{
				Warn(MockupProblems.UnknownTag, "'<optgroup>' is dropped and its options are kept in the select, because a mockup has no tag 'optgroup'.", group);
				foreach (var child in group.Children)
				{
					if (child is HtmlElement option && option.Is("option"))
					{
						options.Add(option);
					}
				}
			}
			else if (node is HtmlElement other)
			{
				Warn(MockupProblems.InvalidElement, $"'<{other.Name}>' is dropped, because a select holds only options.", other);
			}
		}

		var selected = false;
		foreach (var option in options)
		{
			if (Prepared(option, "select") is not { } prepared)
			{
				continue;
			}

			var flag = -1;
			for (var i = 0; i < prepared.Attributes.Count && flag < 0; i++)
			{
				flag = prepared.Attributes[i].Name.Equals("selected", StringComparison.OrdinalIgnoreCase) ? i : -1;
			}

			if (flag >= 0 && selected)
			{
				prepared.Attributes.RemoveAt(flag);
				Warn(MockupProblems.InvalidElement, "'selected' is dropped from a second option, because a select shows one.", option);
			}

			selected |= flag >= 0;
			select.Children.Add(prepared);
		}

		if (select.Children.Count > 0)
		{
			for (var i = select.Attributes.Count - 1; i >= 0; i--)
			{
				var attribute = select.Attributes[i];
				if (Lower(attribute.Name) is "value" or "placeholder")
				{
					select.Attributes.RemoveAt(i);
					Warn(MockupProblems.InvalidElement, $"The select's {Lower(attribute.Name)} is dropped, because a select with options shows the selected one.", attribute);
				}
			}
		}
	}

	/// <summary>A table's caption, then its thead, its rows and bodies, and its tfoot, where a browser draws them.</summary>
	private void PrepareTable(HtmlElement html, HtmlElement table)
	{
		var inner = new List<HtmlNode>();
		Expand(html.Children, inner);
		HtmlElement? caption = null;
		HtmlElement? head = null;
		HtmlElement? foot = null;
		var rows = new List<HtmlElement>();
		foreach (var node in inner)
		{
			if (node is HtmlText text)
			{
				if (!IsSpace(text.Text))
				{
					Warn(MockupProblems.InvalidElement, "Text directly in a table is dropped. Put it in a cell.", text.Line, text.Column, text.Length);
				}

				continue;
			}

			var element = (HtmlElement)node;
			switch (Lower(element.Name))
			{
				case "caption" when caption is null:
					caption = Prepared(element, "table");
					break;
				case "thead" when head is null:
					head = Prepared(element, "table");
					break;
				case "tfoot" when foot is null:
					foot = Prepared(element, "table");
					break;
				case "thead" or "tfoot":
					// A browser draws a second head or foot among the bodies.
					if (Prepared(element, "table") is { } group)
					{
						rows.Add(Renamed(group, "tbody"));
					}

					break;
				case "tbody" or "tr":
					if (Prepared(element, "table") is { } row)
					{
						rows.Add(row);
					}

					break;
				case "colgroup" or "col":
					Warn(MockupProblems.UnknownTag, $"'<{element.Name}>' is dropped, because a mockup has no columns of their own. Give a column its width on a cell.", element);
					break;
				default:
					Warn(MockupProblems.InvalidElement, $"'<{element.Name}>' is dropped, because a table holds only a caption, thead, tbody, tfoot and tr. Put it in a cell.", element);
					break;
			}
		}

		if (caption is not null)
		{
			table.Children.Add(caption);
		}

		if (head is not null)
		{
			table.Children.Add(head);
		}

		table.Children.AddRange(rows);
		if (foot is not null)
		{
			table.Children.Add(foot);
		}
	}

	/// <summary>The rows of a row group, or the cells of a row when <paramref name="cell"/> is <c>td</c>.</summary>
	private void PrepareRows(HtmlElement html, HtmlElement group, string cell)
	{
		var inner = new List<HtmlNode>();
		Expand(html.Children, inner);
		foreach (var node in inner)
		{
			if (node is HtmlText text)
			{
				if (!IsSpace(text.Text))
				{
					Warn(MockupProblems.InvalidElement, $"Text directly in a {group.Name} is dropped. Put it in a cell.", text.Line, text.Column, text.Length);
				}

				continue;
			}

			var element = (HtmlElement)node;
			if (cell == "td" ? element.Is("td") || element.Is("th") : element.Is("tr"))
			{
				if (Prepared(element, group.Name) is { } child)
				{
					group.Children.Add(child);
				}
			}
			else
			{
				Warn(MockupProblems.InvalidElement, cell == "td"
					? $"'<{element.Name}>' is dropped, because a row holds only th and td cells. Put it in a cell."
					: $"'<{element.Name}>' is dropped, because a {group.Name} holds only tr rows. Put it in a cell.", element);
			}
		}
	}

	/// <summary>A list's items, with what a list holds beside its items in an item without a marker, as a browser draws it.</summary>
	private void PrepareItems(HtmlElement html, HtmlElement list)
	{
		var inner = new List<HtmlNode>();
		Expand(html.Children, inner);
		var segment = new List<HtmlNode>();
		foreach (var node in inner)
		{
			if (node is HtmlElement element && element.Is("li"))
			{
				LooseItem(list, segment);
				if (Prepared(element, list.Name) is { } item)
				{
					list.Children.Add(item);
				}
			}
			else
			{
				segment.Add(node);
			}
		}

		LooseItem(list, segment);
	}

	private void LooseItem(HtmlElement list, List<HtmlNode> segment)
	{
		var empty = true;
		foreach (var node in segment)
		{
			empty &= node is HtmlText text && IsSpace(text.Text);
		}

		if (!empty)
		{
			var place = FirstPlace(segment);
			var item = new HtmlElement("li", place.Line, place.Column, 0);
			item.Attributes.Add(new HtmlAttribute("style", "list-style-type: none", place.Line, place.Column, place.Line, place.Column) { HasValue = true });
			PrepareEach(segment, "li", item.Children);
			list.Children.Add(item);
		}

		segment.Clear();
	}

	/// <summary>
	/// What a details or a fieldset holds, with its first summary or legend first, wherever it stands. A details without a
	/// summary gets the one a browser shows.
	/// </summary>
	private void PrepareFirst(HtmlElement html, HtmlElement owner)
	{
		var firstOf = owner.Name == "details" ? "summary" : "legend";
		var inner = new List<HtmlNode>();
		Expand(html.Children, inner);
		HtmlElement? first = null;
		foreach (var node in inner)
		{
			if (node is HtmlElement element && element.Is(firstOf))
			{
				first = element;
				break;
			}
		}

		if (first is not null && Prepared(first, owner.Name, first: true) is { } leading)
		{
			owner.Children.Add(leading);
		}
		else if (owner.Name == "details")
		{
			var summary = new HtmlElement("summary", owner.Line, owner.Column, 0);
			summary.Children.Add(new HtmlText("Details", owner.Line, owner.Column, 0));
			owner.Children.Add(summary);
		}

		foreach (var node in inner)
		{
			if (ReferenceEquals(node, first))
			{
				continue;
			}

			if (node is HtmlText text)
			{
				owner.Children.Add(Escaped(text));
			}
			else if (Prepared((HtmlElement)node, owner.Name) is { } child)
			{
				owner.Children.Add(child);
			}
		}
	}

	/// <summary>A prepared element with another tag, which has the same attributes, declarations and children.</summary>
	private HtmlElement Renamed(HtmlElement element, string tag)
	{
		var copy = new HtmlElement(tag, element.Line, element.Column, element.Length);
		copy.Attributes.AddRange(element.Attributes);
		copy.Children.AddRange(element.Children);
		if (_hints.TryGetValue(element, out var hints))
		{
			_hints[copy] = hints;
		}

		return copy;
	}

	/// <summary>The text of <paramref name="nodes"/> and of the elements under them, as written, with a <c>br</c> as a line break.</summary>
	private static string TextOf(List<HtmlNode> nodes)
	{
		var text = new StringBuilder();
		AppendText(nodes, text);
		return text.ToString();
	}

	private static void AppendText(List<HtmlNode> nodes, StringBuilder text)
	{
		foreach (var node in nodes)
		{
			if (node is HtmlText run)
			{
				text.Append(run.Text);
			}
			else if (node is HtmlElement element && element.Is("br"))
			{
				text.Append('\n');
			}
			else if (node is HtmlElement inner && !inner.Is("script") && !inner.Is("style") && !inner.Is("template"))
			{
				AppendText(inner.Children, text);
			}
		}
	}

	/// <summary>The text with each run of HTML's white space as one space, and none at either end.</summary>
	private static string Collapse(string text)
	{
		var collapsed = new StringBuilder(text.Length);
		var space = false;
		foreach (var c in text)
		{
			if (IsHtmlSpace(c))
			{
				space = collapsed.Length > 0;
				continue;
			}

			if (space)
			{
				collapsed.Append(' ');
				space = false;
			}

			collapsed.Append(c);
		}

		return collapsed.ToString();
	}

	private static bool IsHtmlSpace(char c) => c is ' ' or '\t' or '\n' or '\r' or '\f';

	private static bool IsSpace(string text)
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

	/// <summary>The text node with each <c>$</c> that a mockup reads as a field doubled, so it is drawn as written.</summary>
	private static HtmlText Escaped(HtmlText text)
	{
		var escaped = Escape(text.Text);
		return escaped.Length == text.Text.Length ? text : new HtmlText(escaped, text.Line, text.Column, text.Length);
	}

	/// <summary>The text with each <c>$</c> that a mockup reads as a field doubled, so it is drawn as written.</summary>
	internal static string Escape(string text)
	{
		if (!text.Contains('$', StringComparison.Ordinal))
		{
			return text;
		}

		var escaped = new StringBuilder(text.Length + 4);
		for (var i = 0; i < text.Length; i++)
		{
			escaped.Append(text[i]);
			if (text[i] == '$' && i + 1 < text.Length && (char.IsLetter(text[i + 1]) || text[i + 1] is '_' or '{' or '$'))
			{
				escaped.Append('$');
			}
		}

		return escaped.ToString();
	}

	private static (int Line, int Column) FirstPlace(List<HtmlNode> nodes)
	{
		foreach (var node in nodes)
		{
			if (node is HtmlElement || (node is HtmlText text && !IsSpace(text.Text)))
			{
				return (node.Line, node.Column);
			}
		}

		return nodes.Count > 0 ? (nodes[0].Line, nodes[0].Column) : (0, 0);
	}

	private static bool IsTag(string name)
	{
		foreach (var (tags, _) in MockupParser.TagGroups)
		{
			if (Array.IndexOf(tags, name) >= 0)
			{
				return true;
			}
		}

		return false;
	}

	private static string Lower(string name) => name.ToLowerInvariant();

	private void Warn(string code, string message, int line, int column, int length) =>
		_diagnostics.Add(MockupProblems.Warning(code, message, line, column, length));

	private void Warn(string code, string message, HtmlElement element) =>
		Warn(code, message, element.Line, element.Column, element.Length);

	private void Warn(string code, string message, HtmlAttribute attribute) =>
		Warn(code, message, attribute.Line, attribute.Column, attribute.Name.Length);
}
