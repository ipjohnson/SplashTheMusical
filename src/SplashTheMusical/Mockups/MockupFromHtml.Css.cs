using System.Text;
using SplashTheMusical.Parsing;
using SplashTheMusical.Text;

namespace SplashTheMusical.Mockups;

internal sealed partial class MockupFromHtml
{
	/// <summary>The rules of the <c>style</c> blocks that are kept, each with the place of its HTML.</summary>
	private readonly List<MockupRule> _rules = [];

	/// <summary>The rule for <c>:root</c> of the body's style attribute, which comes after every other rule.</summary>
	private readonly List<MockupRule> _rootRules = [];

	/// <summary>
	/// Reads a <c>style</c> block into <see cref="_rules"/>. An at-rule is dropped with what it holds, and so is a
	/// selector outside <see cref="MockupSelector.Forms"/> and a declaration <see cref="MockupProperties.Check"/> refuses.
	/// A selector that starts with <c>html</c> or <c>body</c> is the canvas's, <c>:root</c>.
	/// </summary>
	private void ReadStyleSheet(HtmlText css)
	{
		var text = css.Text;
		var place = new MockupTextPlace(css.Line, css.Column, 0);
		var at = 0;
		while (true)
		{
			at = SkipSpace(text, at);
			if (at >= text.Length)
			{
				return;
			}

			if (text.AsSpan(at).StartsWith("<!--", StringComparison.Ordinal) || text.AsSpan(at).StartsWith("-->", StringComparison.Ordinal))
			{
				at += text[at] == '<' ? 4 : 3;
				continue;
			}

			var end = StatementEnd(text, at, out var open);
			var (line, column) = place.At(text, at);
			if (text[at] == '@')
			{
				var word = at + 1;
				while (word < text.Length && CssNameChar(text[word]))
				{
					word++;
				}

				var name = text[at..word];
				Warn(MockupProblems.UnknownSelector, $"The at-rule '{name}' is dropped with what it holds. A mockup draws one canvas of one size, so it takes no media query, and STM fetches no import or font.", line, column, name.Length);
			}
			else if (open < 0)
			{
				var junk = text[at..end].Trim();
				Warn(MockupProblems.UnknownSelector, $"'{junk}' is dropped, because it is not a rule. A rule is a selector and its declarations in braces, such as '.card {{ padding: 8px }}'.", line, column, junk.Length);
			}
			else
			{
				ReadRule(text, place, at, open, end);
			}

			at = end;
		}
	}

	private void ReadRule(string text, MockupTextPlace place, int start, int open, int end)
	{
		var (line, column) = place.At(text, start);
		var rule = new MockupRule { Line = line, Column = column };
		var depth = 0;
		var from = start;
		for (var i = start; i <= open; i++)
		{
			if (i < open && text[i] is '(' or '[')
			{
				depth++;
			}
			else if (i < open && text[i] is ')' or ']')
			{
				depth--;
			}
			else if (i == open || (text[i] == ',' && depth == 0))
			{
				ReadSelector(text, place, from, i, rule);
				from = i + 1;
			}
		}

		if (rule.Selectors.Count == 0)
		{
			return;
		}

		var close = end > open + 1 && text[end - 1] == '}' ? end - 1 : end;
		var (blockLine, blockColumn) = place.At(text, open + 1);
		ReadDeclarations(text[(open + 1)..close], new MockupTextPlace(blockLine, blockColumn, 0), rule.Declarations);
		foreach (var part in SplitByTable(rule))
		{
			if (part.Declarations.Count > 0)
			{
				_rules.Add(part);
			}
		}
	}

	private void ReadSelector(string text, MockupTextPlace place, int from, int to, MockupRule rule)
	{
		var written = text[from..to];
		var trimmed = written.Trim();
		var (line, column) = place.At(text, from + written.Length - written.TrimStart().Length);
		if (trimmed.Length == 0)
		{
			Warn(MockupProblems.UnknownSelector, "An empty selector of a list is dropped.", line, column, 0);
			return;
		}

		var rooted = RootOf(trimmed);
		if (!MockupSelector.TryParse(rooted, out var selector, out var error))
		{
			Warn(MockupProblems.UnknownSelector, $"The selector '{trimmed}' is dropped. {error}", line, column, trimmed.Length);
			return;
		}

		if (StateClass(selector.Compounds) is { } state)
		{
			Warn(MockupProblems.UnknownState, $"The selector '{trimmed}' is dropped, because the class '{state}' names a state, and a mockup converted from HTML has none.", line, column, trimmed.Length);
			return;
		}

		foreach (var kept in rule.Selectors)
		{
			if (kept.Text == rooted)
			{
				return;
			}
		}

		selector.Text = rooted;
		selector.Line = line;
		selector.Column = column;
		rule.Selectors.Add(selector);
	}

	/// <summary>The selector with a leading <c>html</c>, <c>body</c> or <c>html body</c> as <c>:root</c>, the canvas.</summary>
	private static string RootOf(string selector)
	{
		var html = StartsWithTag(selector, "html");
		if (!html && !StartsWithTag(selector, "body"))
		{
			return selector;
		}

		var rest = selector[4..];
		if (html)
		{
			var after = rest.TrimStart();
			if (after.StartsWith('>'))
			{
				after = after[1..].TrimStart();
			}

			if (StartsWithTag(after, "body"))
			{
				rest = after[4..];
			}
		}

		return ":root" + rest;
	}

	private static bool StartsWithTag(string selector, string tag) =>
		selector.StartsWith(tag, StringComparison.OrdinalIgnoreCase)
		&& (selector.Length == tag.Length || selector[tag.Length] is ' ' or '\t' or '\n' or '\r' or '\f' or '>' or '.' or '#' or ':' or '[');

	/// <summary>A class of <c>state-</c> in the compounds, which names a state, or <c>null</c>.</summary>
	private static string? StateClass(List<MockupCompound> compounds)
	{
		foreach (var compound in compounds)
		{
			foreach (var name in compound.Classes)
			{
				if (name.StartsWith("state-", StringComparison.Ordinal))
				{
					return name;
				}
			}

			if (StateClass(compound.Not) is { } inner)
			{
				return inner;
			}
		}

		return null;
	}

	/// <summary>
	/// The rule, or one rule for each kind of its selectors when some name a table's row or cell: a row and a row group
	/// draw no border and have no padding or margin, and a cell has no margin. Each declaration of those is dropped.
	/// </summary>
	private List<MockupRule> SplitByTable(MockupRule rule)
	{
		var kinds = new List<string>();
		foreach (var selector in rule.Selectors)
		{
			var kind = TableKind(selector.Compounds[^1].Tag);
			if (!kinds.Contains(kind))
			{
				kinds.Add(kind);
			}
		}

		if (kinds is ["box"])
		{
			return [rule];
		}

		var parts = new List<MockupRule>();
		foreach (var kind in kinds)
		{
			var part = new MockupRule { Line = rule.Line, Column = rule.Column };
			foreach (var selector in rule.Selectors)
			{
				if (TableKind(selector.Compounds[^1].Tag) == kind)
				{
					part.Selectors.Add(selector);
				}
			}

			part.Declarations.AddRange(rule.Declarations);
			DropTableSpacing(kind, part.Declarations);
			parts.Add(part);
		}

		return parts;
	}

	private static string TableKind(string? tag) => tag switch
	{
		"tr" or "thead" or "tbody" or "tfoot" => "row",
		"td" or "th" => "cell",
		_ => "box",
	};

	/// <summary>Drops the declarations a table's row or cell of <paramref name="tag"/> does not take, each with a warning.</summary>
	private void DropTableSpacing(string tag, List<MockupDeclaration> declarations)
	{
		var kind = tag is "row" or "cell" or "box" ? tag : TableKind(tag);
		if (kind == "box")
		{
			return;
		}

		for (var i = declarations.Count - 1; i >= 0; i--)
		{
			var declaration = declarations[i];
			var property = declaration.Property;
			var spacing = property.StartsWith("margin", StringComparison.Ordinal)
				|| (kind == "row" && (property.StartsWith("padding", StringComparison.Ordinal) || property.StartsWith("border", StringComparison.Ordinal)) && !property.EndsWith("radius", StringComparison.Ordinal));
			if (spacing && !IsNothing(declaration.Value))
			{
				declarations.RemoveAt(i);
				Warn(MockupProblems.InvalidValue, kind == "row"
					? $"'{property}: {declaration.Value}' is dropped, because a table's row draws no border and has no padding or margin. Put it on the row's cells, such as 'tr td {{ {property}: {declaration.Value} }}'."
					: $"'{property}: {declaration.Value}' is dropped, because the cells of a table touch, so a cell has no margin. Space what it holds with its padding.", declaration.Line, declaration.Column, declaration.Length);
			}
		}
	}

	/// <summary>Whether a value of a border, a padding or a margin draws nothing and takes no room: each word is 0 or none.</summary>
	private static bool IsNothing(string value)
	{
		foreach (var range in value.AsSpan().Split(' '))
		{
			var word = value.AsSpan()[range];
			if (word.Length > 0 && word is not ("0" or "0px" or "none"))
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>
	/// Warns of a declaration the reader refused, which it dropped. A <c>font-family</c> of several families is kept as
	/// the first of them that STM measures, after the declarations before it in <paramref name="into"/>, with or without
	/// <c>!important</c>.
	/// </summary>
	private void Dropped(MermaidDiagnostic problem, string text, MockupTextPlace place, List<MockupDeclaration> into)
	{
		var offset = OffsetOf(text, place, problem.Line, problem.Column);
		var written = offset >= 0 && problem.Length > 0 && offset + problem.Length <= text.Length ? text.Substring(offset, problem.Length).Trim() : "";
		if (written.EndsWith("!important", StringComparison.OrdinalIgnoreCase) && offset > 0)
		{
			// The reader places the problem at the value, so the declaration starts after the ';' or the '{' before it.
			var start = text.LastIndexOf(';', offset - 1) + 1;
			var declaration = text[start..offset];
			var name = declaration.IndexOf(':', StringComparison.Ordinal) is var at and > 0 ? declaration[..at].Trim() : "";
			var value = written[..^"!important".Length].Trim();
			var (line, column) = place.At(text, start + declaration.Length - declaration.TrimStart().Length);
			var kept = new MockupDeclaration(name, value, line, column, offset + problem.Length - start);
			if (name.Length > 0 && MockupProperties.Check(kept) is null)
			{
				into.Add(kept);
				Warn(MockupProblems.InvalidValue, $"'!important' is dropped from '{name}: {written}', and the declaration is kept. A rule wins by its selector's specificity or by coming later.", line, column, kept.Length);
				return;
			}

			if (name == "font-family" && MeasuredFamily(value) is { } measured)
			{
				into.Add(new MockupDeclaration("font-family", measured, line, column, kept.Length));
				Warn(MockupProblems.Approximated, $"'{name}: {written}' is kept as 'font-family: {measured}', without '!important' and as the first of its families STM measures, because a mockup's font-family is one family. A rule wins by its selector's specificity or by coming later.", line, column, kept.Length);
				return;
			}
		}

		var colon = written.IndexOf(':', StringComparison.Ordinal);
		if (colon > 0 && written[..colon].Trim() == "font-family" && MeasuredFamily(written[(colon + 1)..]) is { } family)
		{
			into.Add(new MockupDeclaration("font-family", family, problem.Line, problem.Column, problem.Length));
			Warn(MockupProblems.Approximated, $"'{written}' is kept as 'font-family: {family}', the first of its families STM measures, because a mockup's font-family is one family.", problem.Line, problem.Column, problem.Length);
			return;
		}

		var message = written.Length == 0 ? $"A declaration is dropped. {problem.Message}"
			: problem.Message.Contains(written, StringComparison.Ordinal) ? $"The declaration is dropped. {problem.Message}"
			: $"'{written}' is dropped. {problem.Message}";
		Warn(problem.Code ?? MockupProblems.InvalidValue, message, problem.Line, problem.Column, problem.Length);
	}

	/// <summary>The first family of a list of them that <see cref="MockupProperties.Check"/> takes, or <c>null</c>.</summary>
	private static string? MeasuredFamily(string families)
	{
		foreach (var range in families.AsSpan().Split(','))
		{
			var family = families.AsSpan()[range].Trim().Trim('"').Trim('\'').ToString();
			if (family.Length > 0 && MockupProperties.Check(new MockupDeclaration("font-family", family, 0, 0)) is null)
			{
				return family;
			}
		}

		return null;
	}

	/// <summary>The offset in <paramref name="text"/> of a place <see cref="MockupTextPlace.At"/> gives, or -1.</summary>
	private static int OffsetOf(string text, MockupTextPlace place, int line, int column)
	{
		if (line == place.Line)
		{
			return column - place.Column;
		}

		var start = 0;
		for (var current = place.Line; current < line; current++)
		{
			var next = text.IndexOf('\n', start);
			if (next < 0)
			{
				return -1;
			}

			start = next + 1;
		}

		return start + column - 1 - place.Indent;
	}

	/// <summary>
	/// The end of the statement at <paramref name="from"/>: after its block's <c>}</c>, after a <c>;</c> before any block,
	/// or the end of the text. <paramref name="open"/> is its block's <c>{</c>, or -1 without one.
	/// </summary>
	private static int StatementEnd(string text, int from, out int open)
	{
		open = -1;
		var depth = 0;
		for (var i = from; i < text.Length; i++)
		{
			var c = text[i];
			if (c == '/' && i + 1 < text.Length && text[i + 1] == '*')
			{
				var close = text.IndexOf("*/", i + 2, StringComparison.Ordinal);
				i = close < 0 ? text.Length : close + 1;
			}
			else if (c is '"' or '\'')
			{
				var close = text.IndexOf(c, i + 1);
				i = close < 0 ? text.Length : close;
			}
			else if (c == ';' && open < 0)
			{
				return i + 1;
			}
			else if (c == '{')
			{
				open = open < 0 ? i : open;
				depth++;
			}
			else if (c == '}')
			{
				if (depth <= 1)
				{
					return i + 1;
				}

				depth--;
			}
		}

		return text.Length;
	}

	private static int SkipSpace(string text, int at)
	{
		while (at < text.Length)
		{
			if (IsHtmlSpace(text[at]))
			{
				at++;
			}
			else if (text.AsSpan(at).StartsWith("/*", StringComparison.Ordinal))
			{
				var close = text.IndexOf("*/", at + 2, StringComparison.Ordinal);
				at = close < 0 ? text.Length : close + 2;
			}
			else
			{
				break;
			}
		}

		return at;
	}

	private static bool CssNameChar(char c) => char.IsAsciiLetterOrDigit(c) || c is '-' or '_';

	/// <summary>
	/// The tags of HTML that a browser lays out inside a line, as inline or inline-block, where a mockup's box is a block
	/// until a rule says so.
	/// </summary>
	private static readonly string[] InlineLevel = BuildInlineLevel();

	private static string[] BuildInlineLevel() =>
		["span", "a", "strong", "b", "em", "i", "u", "s", "mark", "small", "code", "kbd", "label", "button", "input", "select", "textarea", "img", "progress", "icon"];

	/// <summary>
	/// Adds the rules that give the mockup two defaults of a browser it does not have, before every other rule, so each
	/// rule of the HTML wins over them. A flex container is a row: each rule and style attribute that makes a box
	/// <c>display: flex</c> without a direction gets <c>flex-direction: row</c>. An inline element is laid out in a line:
	/// the tags of <see cref="InlineLevel"/> that the tree has as boxes are <c>display: inline-block</c>, apart from a tag
	/// it also has as a run, which takes no <c>display</c>.
	/// </summary>
	private void AddBrowserDefaults()
	{
		var defaults = new List<MockupRule>();
		var boxes = new List<string>();
		var runs = new List<string>();
		TagsOf(_body, boxes, runs);
		var inline = new MockupRule();
		foreach (var tag in InlineLevel)
		{
			if (boxes.Contains(tag) && !runs.Contains(tag) && MockupSelector.TryParse(tag, out var selector, out _))
			{
				selector.Text = tag;
				inline.Selectors.Add(selector);
			}
		}

		if (inline.Selectors.Count > 0)
		{
			inline.Declarations.Add(new MockupDeclaration("display", "inline-block", 0, 0));
			defaults.Add(inline);
		}

		foreach (var rule in _rules)
		{
			if (RowOf(rule.Declarations) is { } row)
			{
				var rowRule = new MockupRule { Line = rule.Line, Column = rule.Column };
				rowRule.Selectors.AddRange(rule.Selectors);
				rowRule.Declarations.Add(row);
				defaults.Add(rowRule);
			}
		}

		_rules.InsertRange(0, defaults);
		AddRows(_body);
	}

	private static void AddRows(List<MockupElement> elements)
	{
		foreach (var element in elements)
		{
			if (RowOf(element.Style) is { } row)
			{
				element.Style.Insert(0, row);
			}

			AddRows(element.Children);
		}
	}

	/// <summary><c>flex-direction: row</c> for declarations whose last <c>display</c> is <c>flex</c> and that give no direction, or <c>null</c>.</summary>
	private static MockupDeclaration? RowOf(List<MockupDeclaration> declarations)
	{
		MockupDeclaration? display = null;
		foreach (var declaration in declarations)
		{
			if (declaration.Property is "flex-direction" or "flex-flow")
			{
				return null;
			}

			display = declaration.Property == "display" ? declaration : display;
		}

		return display is { Value: "flex" } ? new MockupDeclaration("flex-direction", "row", display.Line, display.Column, display.Length) : null;
	}

	/// <summary>Adds the tags of the boxes under <paramref name="elements"/> to <paramref name="boxes"/>, and those of their runs to <paramref name="runs"/>.</summary>
	private static void TagsOf(List<MockupElement> elements, List<string> boxes, List<string> runs)
	{
		foreach (var element in elements)
		{
			if (!boxes.Contains(element.Tag))
			{
				boxes.Add(element.Tag);
			}

			RunTagsOf(element.Runs, runs);
			TagsOf(element.Children, boxes, runs);
		}
	}

	private static void RunTagsOf(List<MockupRun>? line, List<string> runs)
	{
		foreach (var run in line ?? [])
		{
			if (run.Element is { } element)
			{
				if (!runs.Contains(element.Tag))
				{
					runs.Add(element.Tag);
				}

				RunTagsOf(element.Runs, runs);
			}
		}
	}

	/// <summary>
	/// The source of <paramref name="document"/> once it parses and renders: a declaration the parse or the cascade refuses
	/// is dropped with a warning, and the source is written again. A problem the converter cannot drop is an error.
	/// </summary>
	private string Verified(MockupDocument document)
	{
		_rules.AddRange(_rootRules);
		AddBrowserDefaults();
		var attempts = 1;
		foreach (var rule in _rules)
		{
			attempts += rule.Declarations.Count;
		}

		while (true)
		{
			var text = Write(document);
			if (Problem(text, out var parsed) is not { } problem)
			{
				return text;
			}

			if (attempts-- > 0 && parsed is not null && (DropRefused(problem, parsed) || DropTableSpacing(problem, parsed)))
			{
				continue;
			}

			if (parsed is not null && Find(parsed.Body, _body, problem) is { } element)
			{
				_diagnostics.Add(MockupProblems.Error(problem.Code ?? MockupProblems.InvalidValue, $"{problem.Message} The mockup the converter writes has this error, so change the HTML and convert it again.", element.Line, element.Column));
			}
			else
			{
				_diagnostics.Add(MockupProblems.Error(problem.Code ?? MockupProblems.InvalidValue, $"The mockup the converter writes has this error at its line {problem.Line}, column {problem.Column}: {problem.Message}", 0, 0));
			}

			return text;
		}
	}

	private string Write(MockupDocument document)
	{
		var css = new StringBuilder();
		foreach (var rule in _rules)
		{
			for (var i = 0; i < rule.Selectors.Count; i++)
			{
				css.Append(i == 0 ? "" : ", ").Append(rule.Selectors[i].Text);
			}

			css.Append(" { ");
			AppendDeclarations(css, rule.Declarations);
			css.Append(" }\n");
		}

		document.StyleText = css.ToString();
		SetStyleTexts(_body);
		var output = new StringBuilder();
		MockupWriter.Write(document, output);
		return output.ToString();
	}

	private static void SetStyleTexts(List<MockupElement> elements)
	{
		foreach (var element in elements)
		{
			if (element.Style.Count > 0)
			{
				var style = new StringBuilder();
				AppendDeclarations(style, element.Style);
				element.StyleText = style.ToString();
			}
			else
			{
				element.StyleText = null;
			}

			SetStyleTexts(element.Children);
		}
	}

	private static void AppendDeclarations(StringBuilder css, List<MockupDeclaration> declarations)
	{
		for (var i = 0; i < declarations.Count; i++)
		{
			css.Append(i == 0 ? "" : "; ").Append(declarations[i].Property).Append(": ").Append(declarations[i].Value);
		}
	}

	/// <summary>
	/// The first error of a parse and a layout of every state of <paramref name="text"/>, with STM's own presets, or
	/// <c>null</c>. The layout runs the cascade, which refuses what the parse cannot see, such as a <c>var()</c> no rule sets.
	/// </summary>
	private MermaidDiagnostic? Problem(string text, out MockupDocument? parsed)
	{
		var diagnostics = new List<MermaidDiagnostic>();
		parsed = MockupParser.Parse(text, new MockupParseContext(0, _limits, Checkpoint.Start(_limits, CancellationToken.None), diagnostics));
		foreach (var diagnostic in diagnostics)
		{
			if (diagnostic.Severity == DiagnosticSeverity.Error)
			{
				return diagnostic;
			}
		}

		if (parsed is null)
		{
			return MockupProblems.Error(MockupProblems.Yaml, "The mockup does not parse.", 0, 0);
		}

		try
		{
			MockupLayoutStep.Run(parsed, new MockupRenderContext(Checkpoint.Start(_limits, CancellationToken.None), TextMeasurer.Default, "stm", null, null) { Limits = _limits });
		}
		catch (MermaidParseException exception)
		{
			return exception.Diagnostics[0];
		}

		return null;
	}

	/// <summary>
	/// Drops the declaration of a rule or of a style attribute at the place of <paramref name="problem"/> in the written
	/// source, with a warning at its place in the HTML. It returns false when no declaration is there.
	/// </summary>
	private bool DropRefused(MermaidDiagnostic problem, MockupDocument parsed)
	{
		if (parsed.Rules.Count == _rules.Count)
		{
			for (var i = 0; i < _rules.Count; i++)
			{
				var written = parsed.Rules[i].Declarations;
				var mine = _rules[i].Declarations;
				if (DropAt(problem, written, mine))
				{
					if (mine.Count == 0)
					{
						_rules.RemoveAt(i);
					}

					return true;
				}
			}
		}

		return DropIn(problem, parsed.Body, _body);
	}

	private bool DropIn(MermaidDiagnostic problem, List<MockupElement> written, List<MockupElement> mine)
	{
		if (written.Count != mine.Count)
		{
			return false;
		}

		for (var i = 0; i < written.Count; i++)
		{
			if (DropAt(problem, written[i].Style, mine[i].Style) || DropIn(problem, written[i].Children, mine[i].Children))
			{
				return true;
			}
		}

		return false;
	}

	private bool DropAt(MermaidDiagnostic problem, List<MockupDeclaration> written, List<MockupDeclaration> mine)
	{
		if (written.Count != mine.Count)
		{
			return false;
		}

		for (var j = 0; j < written.Count; j++)
		{
			if (written[j].Line == problem.Line && written[j].Column == problem.Column)
			{
				var declaration = mine[j];
				mine.RemoveAt(j);
				Warn(problem.Code ?? MockupProblems.InvalidValue, $"'{declaration.Property}: {declaration.Value}' is dropped. {problem.Message}", declaration.Line, declaration.Column, declaration.Length);
				return true;
			}
		}

		return false;
	}

	/// <summary>
	/// Drops what a table's row or cell does not take from the rules that may match the element of the layout's
	/// <paramref name="problem"/>, and from its style attribute. A rule may match it when the last compound of one of its
	/// selectors has no other tag, id or class. It returns false when nothing is dropped.
	/// </summary>
	private bool DropTableSpacing(MermaidDiagnostic problem, MockupDocument parsed)
	{
		if (Find(parsed.Body, _body, problem) is not { } element || TableKind(element.Tag) == "box")
		{
			return false;
		}

		var before = _diagnostics.Count;
		for (var i = _rules.Count - 1; i >= 0; i--)
		{
			foreach (var selector in _rules[i].Selectors)
			{
				var subject = selector.Compounds[^1];
				if ((subject.Tag is null || subject.Tag == element.Tag) && (subject.Id is null || subject.Id == element.Id) && Holds(element.Classes, subject.Classes))
				{
					DropTableSpacing(element.Tag, _rules[i].Declarations);
					break;
				}
			}

			if (_rules[i].Declarations.Count == 0)
			{
				_rules.RemoveAt(i);
			}
		}

		DropTableSpacing(element.Tag, element.Style);
		return _diagnostics.Count > before;
	}

	private static bool Holds(List<string> classes, List<string> names)
	{
		foreach (var name in names)
		{
			if (!classes.Contains(name))
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>The element of the converted tree whose written copy is at the place of <paramref name="problem"/>, or <c>null</c>.</summary>
	private static MockupElement? Find(List<MockupElement> written, List<MockupElement> mine, MermaidDiagnostic problem)
	{
		for (var i = 0; i < written.Count && i < mine.Count; i++)
		{
			if (written[i].Line == problem.Line && written[i].Column == problem.Column)
			{
				return mine[i];
			}

			if (Find(written[i].Children, mine[i].Children, problem) is { } inner)
			{
				return inner;
			}
		}

		return null;
	}
}
