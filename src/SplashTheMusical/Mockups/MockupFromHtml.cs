using System.Text;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Mockups;

/// <summary>
/// Converts a one-file HTML prototype into a mockup, for <see cref="Mockup.FromHtml"/> and <c>stm mockup --from-html</c>.
/// It reads the HTML with <see cref="HtmlReader"/>, maps its tree onto the tags of <see cref="MockupParser.TagGroups"/>
/// and the attributes of <see cref="MockupParser.AttributeTable"/>, reads its <c>style</c> blocks and attributes with
/// <see cref="MockupCssReader"/>, and writes the document with <see cref="MockupWriter"/>. What the subset refuses is
/// dropped, each with a warning placed in the HTML, where the parser of a mockup gives an error.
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
	private readonly HashSet<string> _ids = new(StringComparer.Ordinal);
	private int _elements;

	/// <summary>The elements made from an element of the HTML, which is 0 for a source with none.</summary>
	private int _mapped;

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

	private string? Run(string html, double canvasWidth)
	{
		var read = new List<MermaidDiagnostic>();
		var nodes = HtmlReader.Read(html, read, _limits);
		foreach (var problem in read)
		{
			Warn(MockupProblems.Html, $"{problem.Message} It is read as a browser recovers from it.", problem.Line, problem.Column, problem.Length);
		}

		var top = new List<HtmlNode>();
		Expand(nodes, top);
		MapFlow(null, top);
		if (_mapped == 0)
		{
			_diagnostics.Add(MockupProblems.Error(MockupProblems.Html, "The file holds no HTML element to draw. A prototype is HTML with its elements in the body, such as '<main><h1>Plans</h1></main>'.", 0, 0));
			return null;
		}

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

	/// <summary>
	/// The children of <paramref name="owner"/>, or the canvas's for <c>null</c>: the boxes of <paramref name="nodes"/>,
	/// with each run of text and inline elements beside a box in a <c>span</c>. Without a box, the owner holds the text.
	/// </summary>
	private void MapFlow(MockupElement? owner, List<HtmlNode> nodes)
	{
		var children = owner?.Children ?? _body;
		var boxes = owner is null || owner.Tag == "details";
		foreach (var node in nodes)
		{
			boxes |= node is HtmlElement element && !IsRun(element, nested: false);
		}

		if (!boxes)
		{
			MapLine(owner!, nodes);
			return;
		}

		// A details' first summary and a fieldset's first legend are drawn first, wherever they stand.
		var firstOf = owner?.Tag switch { "details" => "summary", "fieldset" => "legend", _ => null };
		HtmlElement? first = null;
		if (firstOf is not null)
		{
			foreach (var node in nodes)
			{
				if (node is HtmlElement element && element.Is(firstOf))
				{
					first = element;
					break;
				}
			}
		}

		var segment = new List<HtmlNode>();
		foreach (var node in nodes)
		{
			if (node is not HtmlElement element || IsRun(element, nested: false))
			{
				segment.Add(node);
				continue;
			}

			MapSegment(owner, children, segment);
			if (!ReferenceEquals(element, first) && MapElement(element, owner?.Tag) is { } child)
			{
				children.Add(child);
			}
		}

		MapSegment(owner, children, segment);
		if (first is not null && MapElement(first, owner!.Tag, first: true) is { } leading)
		{
			children.Insert(0, leading);
		}
		else if (owner?.Tag == "details")
		{
			children.Insert(0, Made("summary", owner.Line, owner.Column, "Details"));
		}
	}

	/// <summary>A run of text and inline elements beside a box: dropped when it is white space, and else a box of its own.</summary>
	private void MapSegment(MockupElement? owner, List<MockupElement> children, List<HtmlNode> segment)
	{
		HtmlElement? only = null;
		var elements = 0;
		var texts = 0;
		HtmlElement? lineBreak = null;
		foreach (var node in segment)
		{
			if (node is HtmlText text)
			{
				texts += IsSpace(text.Text) ? 0 : 1;
			}
			else if (node is HtmlElement element && element.Is("br"))
			{
				lineBreak ??= element;
			}
			else if (node is HtmlElement inline)
			{
				only = inline;
				elements++;
			}
		}

		if (elements == 0 && texts == 0)
		{
			if (lineBreak is not null)
			{
				Warn(MockupProblems.InvalidElement, "A '<br>' between boxes is dropped, because each box of a column starts a line of its own.", lineBreak);
			}
		}
		else if (elements == 1 && texts == 0 && lineBreak is null)
		{
			if (MapElement(only!, owner?.Tag) is { } box)
			{
				children.Add(box);
			}
		}
		else
		{
			var place = FirstPlace(segment);
			var span = Made("span", place.Line, place.Column, null);
			MapLine(span, segment);
			children.Add(span);
		}

		segment.Clear();
	}

	/// <summary>
	/// What an element holds when it is only text and inline elements: its text, the one inline element as a box of its
	/// own, or runs of text inside a line.
	/// </summary>
	private void MapLine(MockupElement owner, List<HtmlNode> nodes)
	{
		HtmlElement? only = null;
		var elements = 0;
		var texts = 0;
		var breaks = 0;
		foreach (var node in nodes)
		{
			if (node is HtmlText text)
			{
				texts += IsSpace(text.Text) ? 0 : 1;
			}
			else if (node is HtmlElement element && element.Is("br"))
			{
				breaks++;
			}
			else if (node is HtmlElement inline)
			{
				only = inline;
				elements++;
			}
		}

		if (elements == 0 && breaks == 0)
		{
			var text = Collapse(TextOf(nodes)).Trim();
			if (text.Length > 0)
			{
				owner.Text = Escape(text);
			}

			return;
		}

		if (elements == 1 && texts == 0 && breaks == 0)
		{
			if (MapElement(only!, owner.Tag) is { } box)
			{
				owner.Children.Add(box);
			}

			return;
		}

		var runs = new List<MockupRun>();
		MapRuns(nodes, runs);
		if (runs.Count > 0)
		{
			owner.Runs = runs;
		}
	}

	private void MapRuns(List<HtmlNode> nodes, List<MockupRun> runs)
	{
		foreach (var node in nodes)
		{
			if (node is HtmlText text)
			{
				var words = Collapse(text.Text).Trim();
				if (words.Length > 0)
				{
					runs.Add(new MockupRun(Escape(words), null));
				}
			}
			else if (node is HtmlElement element && element.Is("br"))
			{
				runs.Add(new MockupRun(null, Made("br", element.Line, element.Column, null)));
			}
			else if (node is HtmlElement inline && MapRun(inline) is { } run)
			{
				runs.Add(new MockupRun(null, run));
			}
		}
	}

	/// <summary>An inline element as a run: its tag, its classes, and its text or runs. A run has no id and no style.</summary>
	private MockupElement? MapRun(HtmlElement html)
	{
		var name = Lower(html.Name);
		var inner = new List<HtmlNode>();
		Expand(html.Children, inner);
		if (!HasText(inner))
		{
			Warn(MockupProblems.InvalidElement, $"'<{html.Name}>' holds no text, and a run inside a line draws only its text, so it is dropped.", html);
			return null;
		}

		var tag = name;
		if (!MockupRun.IsRunTag(name))
		{
			tag = "span";
			Warn(MockupProblems.UnknownTag, $"'<{html.Name}>' is drawn as a span in its line, because a mockup has no tag '{name}'.", html);
		}

		var run = Made(tag, html.Line, html.Column, null);
		_mapped++;
		foreach (var attribute in html.Attributes)
		{
			var attributeName = Lower(attribute.Name);
			if (attributeName == "class")
			{
				ReadClasses(attribute, run);
			}
			else if (attributeName == "href" && tag == "a")
			{
				run.Href = Escape(attribute.Value);
			}
			else if (attributeName == "id")
			{
				Warn(MockupProblems.InvalidElement, $"The id '{attribute.Value}' of '<{html.Name}>' is dropped, because it is a run inside a line, and an animation's target is a box. Give the text a line of its own to keep the id.", attribute);
			}
			else if (attributeName == "style")
			{
				Warn(MockupProblems.InvalidElement, $"The style of '<{html.Name}>' is dropped, because it is a run inside a line, which takes no style attribute. Give it a class and put the declarations in a rule for it.", attribute);
			}
			else
			{
				Warn(MockupProblems.UnknownAttribute, $"The attribute '{attribute.Name}' of '<{html.Name}>' is dropped. A run inside a line takes a class{(tag == "a" ? " and an a's href" : "")}.", attribute);
			}
		}

		var elements = false;
		foreach (var node in inner)
		{
			elements |= node is HtmlElement;
		}

		if (!elements)
		{
			run.Text = Escape(Collapse(TextOf(inner)).Trim());
			return run;
		}

		var runs = new List<MockupRun>();
		MapRuns(inner, runs);
		run.Runs = runs;
		return run;
	}

	/// <summary>
	/// An element as a box, under a parent of the tag <paramref name="parent"/>, or <c>null</c> when it is dropped.
	/// <paramref name="first"/> is a details' summary or a fieldset's legend that is drawn first.
	/// </summary>
	private MockupElement? MapElement(HtmlElement html, string? parent, bool first = false)
	{
		var name = Lower(html.Name);
		var tag = TagOf(html, name, parent, first);
		if (tag is null)
		{
			return null;
		}

		_mapped++;
		var element = new MockupElement { Tag = tag, Line = html.Line, Column = html.Column };
		Count(html.Line, html.Column);
		var inner = new List<HtmlNode>();
		Expand(html.Children, inner);
		MapAttributes(html, name, element);
		switch (tag)
		{
			case "img":
				// An svg's or a canvas's content is its picture, which the placeholder stands for.
				break;
			case "input" or "hr" or "icon":
				break;
			case "button" when name == "input":
				break;
			case "textarea":
				var value = TextOf(inner);
				if (value.Length > 0)
				{
					element.Value = Escape(value);
				}

				break;
			case "progress":
				// What a progress holds is drawn only by a browser that has no progress bar.
				break;
			case "pre":
				MapPre(element, inner);
				break;
			case "select":
				MapOptions(element, inner);
				break;
			case "option":
				var text = Collapse(TextOf(inner)).Trim();
				element.Text = text.Length > 0 ? Escape(text) : null;
				break;
			case "table":
				MapTable(element, inner);
				break;
			case "thead" or "tbody" or "tfoot" or "tr":
				MapRows(element, inner, tag == "tr" ? "td" : "tr");
				break;
			case "ul" or "ol":
				MapItems(element, inner);
				break;
			default:
				MapFlow(element, inner);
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
				if (IsTag(name))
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

	/// <summary>A pre's text as written, or a code under it with that text, as a pre is written around code.</summary>
	private void MapPre(MockupElement pre, List<HtmlNode> inner)
	{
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
			_mapped++;
			var child = Made("code", code.Line, code.Column, null);
			var codeInner = new List<HtmlNode>();
			Expand(code.Children, codeInner);
			MapAttributes(code, "code", child);
			SetPreText(child, codeInner);
			pre.Children.Add(child);
			return;
		}

		SetPreText(pre, inner);
	}

	private void SetPreText(MockupElement element, List<HtmlNode> inner)
	{
		foreach (var node in inner)
		{
			if (node is HtmlElement tagged && !tagged.Is("br"))
			{
				Warn(MockupProblems.InvalidElement, $"'<{tagged.Name}>' in a pre is dropped and its text kept, because a pre holds its text as written.", tagged);
			}
		}

		var text = TextOf(inner);
		element.Text = text.Length > 0 ? Escape(text) : null;
	}

	/// <summary>A select's options, with an optgroup's options in their place and one option selected at most.</summary>
	private void MapOptions(MockupElement select, List<HtmlNode> inner)
	{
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
		foreach (var html in options)
		{
			if (MapElement(html, "select") is not { } option)
			{
				continue;
			}

			if (option.Selected && selected)
			{
				option.Selected = false;
				Warn(MockupProblems.InvalidElement, "'selected' is dropped from a second option, because a select shows one.", html);
			}

			selected |= option.Selected;
			select.Children.Add(option);
		}

		if (select.Children.Count > 0 && (select.Value is not null || select.Placeholder is not null))
		{
			Warn(MockupProblems.InvalidElement, "The select's value and placeholder are dropped, because a select with options shows the selected one.", select.Line, select.Column, 0);
			select.Value = null;
			select.Placeholder = null;
		}
	}

	/// <summary>A table's caption, then its thead, its rows and bodies, and its tfoot, where a browser draws them.</summary>
	private void MapTable(MockupElement table, List<HtmlNode> inner)
	{
		MockupElement? caption = null;
		MockupElement? head = null;
		MockupElement? foot = null;
		var rows = new List<MockupElement>();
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
			var name = Lower(element.Name);
			switch (name)
			{
				case "caption" when caption is null:
					caption = MapElement(element, "table");
					break;
				case "thead" when head is null:
					head = MapElement(element, "table");
					break;
				case "tfoot" when foot is null:
					foot = MapElement(element, "table");
					break;
				case "thead" or "tfoot":
					// A browser draws a second head or foot among the bodies.
					if (MapElement(element, "table") is { } group)
					{
						rows.Add(Retagged(group, "tbody"));
					}

					break;
				case "tbody" or "tr":
					if (MapElement(element, "table") is { } row)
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
	private void MapRows(MockupElement group, List<HtmlNode> inner, string cell)
	{
		foreach (var node in inner)
		{
			if (node is HtmlText text)
			{
				if (!IsSpace(text.Text))
				{
					Warn(MockupProblems.InvalidElement, $"Text directly in a {group.Tag} is dropped. Put it in a cell.", text.Line, text.Column, text.Length);
				}

				continue;
			}

			var element = (HtmlElement)node;
			if (cell == "td" ? element.Is("td") || element.Is("th") : element.Is("tr"))
			{
				if (MapElement(element, group.Tag) is { } child)
				{
					group.Children.Add(child);
				}
			}
			else
			{
				Warn(MockupProblems.InvalidElement, cell == "td"
					? $"'<{element.Name}>' is dropped, because a row holds only th and td cells. Put it in a cell."
					: $"'<{element.Name}>' is dropped, because a {group.Tag} holds only tr rows. Put it in a cell.", element);
			}
		}
	}

	/// <summary>A list's items, with what a list holds beside its items in an item without a marker, as a browser draws it.</summary>
	private void MapItems(MockupElement list, List<HtmlNode> inner)
	{
		var segment = new List<HtmlNode>();
		foreach (var node in inner)
		{
			if (node is HtmlElement element && element.Is("li"))
			{
				MapLooseItem(list, segment);
				if (MapElement(element, list.Tag) is { } item)
				{
					list.Children.Add(item);
				}
			}
			else
			{
				segment.Add(node);
			}
		}

		MapLooseItem(list, segment);
	}

	private void MapLooseItem(MockupElement list, List<HtmlNode> segment)
	{
		var empty = true;
		foreach (var node in segment)
		{
			empty &= node is HtmlText text && IsSpace(text.Text);
		}

		if (!empty)
		{
			var place = FirstPlace(segment);
			var item = Made("li", place.Line, place.Column, null);
			item.Style.Add(new MockupDeclaration("list-style-type", "none", place.Line, place.Column));
			MapFlow(item, [.. segment]);
			list.Children.Add(item);
		}

		segment.Clear();
	}

	/// <summary>A copy of a mapped element with another tag, which is set when it is made.</summary>
	private static MockupElement Retagged(MockupElement element, string tag)
	{
		var copy = new MockupElement
		{
			Tag = tag,
			Line = element.Line,
			Column = element.Column,
			Classes = element.Classes,
			Children = element.Children,
			Style = element.Style,
		};
		copy.Id = element.Id;
		return copy;
	}

	/// <summary>An element the converter makes, which the HTML does not write as one.</summary>
	private MockupElement Made(string tag, int line, int column, string? text)
	{
		Count(line, column);
		return new MockupElement { Tag = tag, Line = line, Column = column, Text = text };
	}

	private void Count(int line, int column)
	{
		if (++_elements > _limits.MaxElements)
		{
			throw new MermaidResourceLimitException(nameof(ResourceLimits.MaxElements), _elements, _limits.MaxElements, line, column);
		}
	}

	/// <summary>
	/// Whether an element is drawn as a run inside a line: <c>br</c>, or a tag of text inside a line that holds text, at
	/// any depth when <paramref name="nested"/>, and only text and other such elements.
	/// </summary>
	private static bool IsRun(HtmlElement element, bool nested)
	{
		var name = Lower(element.Name);
		if (name == "br")
		{
			return true;
		}

		if (!MockupRun.IsRunTag(name) && Array.IndexOf(InlineTags, name) < 0)
		{
			return false;
		}

		foreach (var child in element.Children)
		{
			if (child is HtmlElement inner && !IsRun(inner, nested: true))
			{
				return false;
			}
		}

		return nested || HasText(element.Children);
	}

	/// <summary>Whether a text that is not white space stands in <paramref name="nodes"/> or under them.</summary>
	private static bool HasText(List<HtmlNode> nodes)
	{
		foreach (var node in nodes)
		{
			if ((node is HtmlText text && !IsSpace(text.Text)) || (node is HtmlElement element && HasText(element.Children)))
			{
				return true;
			}
		}

		return false;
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

	/// <summary>The text with each run of HTML's white space as one space, as a browser draws it.</summary>
	private static string Collapse(string text)
	{
		var collapsed = new StringBuilder(text.Length);
		var space = false;
		foreach (var c in text)
		{
			if (IsHtmlSpace(c))
			{
				space = true;
				continue;
			}

			if (space && collapsed.Length > 0)
			{
				collapsed.Append(' ');
			}

			space = false;
			collapsed.Append(c);
		}

		if (space && collapsed.Length > 0)
		{
			collapsed.Append(' ');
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

	/// <summary>The text with each <c>$</c> that a mockup reads as a field doubled, so it is drawn as written.</summary>
	private static string Escape(string text)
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
