using System.Collections.Frozen;
using System.Text;

namespace SplashTheMusical.Diagrams.Flowchart;

/// <summary>
/// The text a browser shows for a flowchart label, as mermaid.js's <c>createText</c> draws it. mermaid.js turns the
/// label's entity codes into HTML entities and sanitizes it. An HTML label is then rendered as Markdown or as text with
/// <c>\n</c> as a line break, each <c>fa:fa-name</c> becomes an icon, and the result is set as HTML. An SVG label is
/// split into lines of words, and its tags are drawn as text.
/// </summary>
/// <remarks>
/// <see cref="Text"/> does not wrap an SVG label at <c>wrappingWidth</c>, which takes text measurement.
/// <see cref="FlowchartLabelText.MeasureSvg"/> wraps the lines of <see cref="SvgLines"/>.
/// </remarks>
internal static class FlowchartLabels
{
	/// <summary>
	/// The label's text, and the Font Awesome icons it draws, as <c>fa:fa-name</c>. An HTML label reads each line break
	/// as a space. An SVG label's lines are separate <c>tspan</c> elements, so they run together.
	/// </summary>
	public static string Text(string label, FlowchartLabelType type, bool htmlLabels = true, List<string>? icons = null) =>
		Text(label, type, htmlLabels, icons, backslashBreaks: true);

	/// <summary>The text of a run of an HTML Markdown label, where <c>\n</c> is text, as <c>markdownToHTML</c> leaves it.</summary>
	public static string MarkdownRunText(string run, bool htmlLabels) =>
		Text(run, FlowchartLabelType.Text, htmlLabels, null, backslashBreaks: !htmlLabels);

	private static string Text(string label, FlowchartLabelType type, bool htmlLabels, List<string>? icons, bool backslashBreaks)
	{
		if (!htmlLabels)
		{
			return SvgText(SvgLines(label, type));
		}

		var html = new StringBuilder(label.Length + 8);
		WithHtmlEntities(label, html);
		var text = html.ToString();
		html.Clear();

		if (type == FlowchartLabelType.Markdown)
		{
			MarkdownText(text, html);
		}
		else if (backslashBreaks)
		{
			LineBreaks(text, html);
		}
		else
		{
			html.Append(text);
		}

		text = html.ToString();
		html.Clear();
		ReplaceIcons(text, html, icons);
		return HtmlText(html.ToString());
	}

	/// <summary>
	/// <c>createText</c>'s structured text without HTML labels: <c>nonMarkdownToLines</c> or <c>markdownToLines</c>
	/// splits the sanitized label into lines of words. Outside Markdown a word is a tag or a run without space or angle
	/// brackets. In Markdown a word is a run between spaces, and the content of strong and emphasis has words of its own.
	/// <c>decodeHTMLEntities</c> then decodes only <c>&amp;amp;</c>, <c>&amp;lt;</c> and <c>&amp;gt;</c> in each word.
	/// <c>createText</c> draws each word as a <c>tspan</c> and puts a space before each but a line's first.
	/// </summary>
	public static List<List<LabelRun>> SvgLines(string label, FlowchartLabelType type)
	{
		var html = new StringBuilder(label.Length + 8);
		WithHtmlEntities(label, html);
		var entities = html.ToString();
		html.Clear();
		Sanitize(entities, html);
		var text = html.ToString();
		var markdown = type == FlowchartLabelType.Markdown;
		var lines = new List<List<LabelRun>>();
		var span = text.AsSpan();
		var lineStart = 0;
		for (var i = 0; i <= span.Length; i++)
		{
			var breakLength = i == span.Length ? 0
				: span[i] == '\n' ? 1
				: span[i] == '\\' && !markdown && i + 1 < span.Length && span[i + 1] == 'n' ? 2
				: span[i] == '<' ? BreakTagLength(span[i..])
				: 0;
			if (i < span.Length && breakLength == 0)
			{
				continue;
			}

			var words = new List<LabelRun>();
			if (markdown)
			{
				foreach (var (run, bold, italic) in FlowchartLabelText.MarkdownRuns(span[lineStart..i].ToString()))
				{
					SpaceSeparatedWords(run, bold, italic, words);
				}

				// preprocessMarkdown joins runs of newlines, so Markdown has no empty lines.
				if (words.Count > 0)
				{
					lines.Add(words);
				}
			}
			else
			{
				Words(span[lineStart..i].Trim(), words);
				lines.Add(words);
			}

			i += Math.Max(breakLength, 1) - 1;
			lineStart = i + 1;
		}

		return lines;
	}

	/// <summary>
	/// The text of the label set as HTML as it is, with its entity codes as HTML entities and each <c>br</c> tag as a
	/// space: what a db's text shows without <c>createText</c>.
	/// </summary>
	public static string HtmlTextOf(string label)
	{
		var html = new StringBuilder(label.Length + 8);
		WithHtmlEntities(label, html);
		return HtmlText(html.ToString());
	}

	/// <summary>The text of an SVG label's lines: each line's words joined with a space, and the lines run together.</summary>
	public static string SvgText(IReadOnlyList<IReadOnlyList<LabelRun>> lines)
	{
		var output = new StringBuilder();
		foreach (var line in lines)
		{
			for (var i = 0; i < line.Count; i++)
			{
				if (i > 0)
				{
					output.Append(' ');
				}

				output.Append(line[i].Text);
			}
		}

		return output.ToString();
	}

	private static string DecodeSvgWord(ReadOnlySpan<char> word) =>
		word.Contains('&') ? word.ToString().Replace("&lt;", "<").Replace("&gt;", ">").Replace("&amp;", "&") : word.ToString();

	/// <summary>The length of the <c>&lt;br&gt;</c>, <c>&lt;br/&gt;</c> or <c>&lt;br /&gt;</c> at the start of <paramref name="text"/>, or 0.</summary>
	private static int BreakTagLength(ReadOnlySpan<char> text)
	{
		if (text.Length < 4 || !text[1..3].Equals("br", StringComparison.OrdinalIgnoreCase))
		{
			return 0;
		}

		var at = 3;
		while (at < text.Length && char.IsWhiteSpace(text[at]))
		{
			at++;
		}

		if (at < text.Length && text[at] == '/')
		{
			at++;
		}

		return at < text.Length && text[at] == '>' ? at + 1 : 0;
	}

	/// <summary>Adds the words of <c>/&lt;[^&gt;]+&gt;|[^\s&lt;&gt;]+/g</c>.</summary>
	private static void Words(ReadOnlySpan<char> line, List<LabelRun> output)
	{
		var i = 0;
		while (i < line.Length)
		{
			int end;
			if (line[i] == '<' && line[(i + 1)..].IndexOf('>') is var close and > 0)
			{
				end = i + 1 + close + 1;
			}
			else if (char.IsWhiteSpace(line[i]) || line[i] is '<' or '>')
			{
				i++;
				continue;
			}
			else
			{
				end = i;
				while (end < line.Length && !char.IsWhiteSpace(line[end]) && line[end] is not ('<' or '>'))
				{
					end++;
				}
			}

			output.Add(new LabelRun(DecodeSvgWord(line[i..end]), false, false));
			i = end;
		}
	}

	/// <summary><c>markdownToLines</c>'s words: the text split at spaces.</summary>
	private static void SpaceSeparatedWords(ReadOnlySpan<char> text, bool bold, bool italic, List<LabelRun> output)
	{
		foreach (var range in text.Split(' '))
		{
			if (range.End.GetOffset(text.Length) > range.Start.GetOffset(text.Length))
			{
				output.Add(new LabelRun(DecodeSvgWord(text[range]), bold, italic));
			}
		}
	}

	/// <summary>The text after <see cref="Sanitize(ReadOnlySpan{char}, StringBuilder, List{Range})"/>.</summary>
	public static string Sanitized(string text) => Sanitized(text, null);

	/// <summary>
	/// The text after <see cref="Sanitize(ReadOnlySpan{char}, StringBuilder, List{Range})"/>, with the ranges of
	/// <paramref name="text"/> it takes out added to <paramref name="removed"/>: each tag, comment or unfinished tag it
	/// does not write, and each element it drops with its content, whole.
	/// </summary>
	public static string Sanitized(string text, List<Range>? removed)
	{
		if (!text.Contains('<', StringComparison.Ordinal))
		{
			return text;
		}

		var output = new StringBuilder(text.Length);
		Sanitize(text, output, removed);
		return output.ToString();
	}

	/// <summary><c>addSubGraph</c>'s title: the text after <see cref="Sanitized"/>, trimmed.</summary>
	public static string SubgraphTitle(string title)
	{
		return title.Contains('<', StringComparison.Ordinal) ? Sanitized(title).Trim() : title;
	}

	/// <summary>
	/// <c>sanitizeText</c>: DOMPurify's sanitize, which mermaid.js runs twice, the second time with <c>style</c>
	/// forbidden. A text without <c>&lt;</c> is returned as it is. Any other text is parsed as HTML in a body and the
	/// tree is written back. Character references are decoded, and <c>&amp;</c>, <c>&lt;</c> and <c>&gt;</c> in text are
	/// written as references. A tag is written with its name and attribute names in lower case and each value quoted.
	/// Comments, end tags without an open element and the elements DOMPurify drops with their content are taken out.
	/// An element DOMPurify does not allow loses its tags and keeps its content, unless its content is forbidden too. An
	/// SVG or MathML element outside <c>svg</c> and <c>math</c> is in the HTML namespace, where DOMPurify removes it with
	/// its content. An element left open is closed at the end.
	/// </summary>
	/// <remarks>
	/// The parse is a stack of open elements. It does not reproduce the HTML tree builder's other rules, such as a
	/// <c>p</c> closing the one before it, and it keeps the attributes DOMPurify would remove.
	/// </remarks>
	private static void Sanitize(ReadOnlySpan<char> html, StringBuilder output, List<Range>? removed = null)
	{
		if (!html.Contains('<'))
		{
			output.Append(html);
			return;
		}

		var open = new List<OpenElement>();
		var removing = 0;
		var removingFrom = 0;
		var text = new StringBuilder();
		var i = 0;
		while (i < html.Length)
		{
			var c = html[i];
			if (c == '&')
			{
				text.Clear();
				i += Entity(html[i..], text);
				if (removing == 0)
				{
					Escaped(text.ToString(), output);
				}

				continue;
			}

			var tag = c == '<' ? Tag(html, i) : default;
			if (tag.End == 0)
			{
				if (removing == 0)
				{
					Escaped(c.ToString(), output);
				}

				i++;
				continue;
			}

			if (tag.End < 0)
			{
				if (removing == 0)
				{
					removed?.Add(i..html.Length);
				}

				break;
			}

			if (tag.Kind == TagKind.DroppedElement)
			{
				var end = SkipElement(html, tag.End + 1, tag.Name(html));
				if (removing == 0)
				{
					removed?.Add(i..end);
				}

				i = end;
				continue;
			}

			var removingBefore = removing;
			var written = output.Length;
			if (tag.Kind == TagKind.Element)
			{
				var name = tag.Name(html).ToString().ToLowerInvariant();
				if (html[i + 1] == '/')
				{
					EndTag(name, open, ref removing, output);
				}
				else
				{
					StartTag(html, tag, name, open, ref removing, output);
				}
			}

			if (removingBefore == 0 && removing > 0)
			{
				removingFrom = i;
			}
			else if (removingBefore > 0 && removing == 0)
			{
				removed?.Add(removingFrom..(tag.End + 1));
			}
			else if (removing == 0 && output.Length == written)
			{
				removed?.Add(i..(tag.End + 1));
			}

			i = tag.End + 1;
		}

		if (removing > 0)
		{
			removed?.Add(removingFrom..html.Length);
		}

		for (var e = open.Count - 1; e >= 0; e--)
		{
			Close(open[e], ref removing, output);
		}

		static void Escaped(string text, StringBuilder output)
		{
			foreach (var c in text)
			{
				_ = c switch
				{
					'&' => output.Append("&amp;"),
					'<' => output.Append("&lt;"),
					'>' => output.Append("&gt;"),
					_ => output.Append(c),
				};
			}
		}
	}

	private enum ElementAction
	{
		/// <summary>The element and its content stay.</summary>
		Keep,

		/// <summary>The element's tags are taken out, and its content stays.</summary>
		Unwrap,

		/// <summary>The element is taken out with its content.</summary>
		Remove,
	}

	private enum ElementNamespace
	{
		Html,
		Svg,
		MathMl,
	}

	private readonly struct OpenElement(string name, ElementNamespace @namespace, ElementAction action)
	{
		public string Name { get; } = name;

		public ElementNamespace Namespace { get; } = @namespace;

		public ElementAction Action { get; } = action;
	}

	private static void StartTag(ReadOnlySpan<char> html, TagToken tag, string name, List<OpenElement> open, ref int removing, StringBuilder output)
	{
		var parent = open.Count > 0 ? open[^1].Namespace : ElementNamespace.Html;
		if (parent == ElementNamespace.Html)
		{
			if (IgnoredInBody.Contains(name))
			{
				return;
			}

			// The tree builder reads an image start tag as img.
			if (name == "image")
			{
				name = "img";
			}
		}

		var ns = parent != ElementNamespace.Html ? parent
			: name == "svg" ? ElementNamespace.Svg
			: name == "math" ? ElementNamespace.MathMl
			: ElementNamespace.Html;

		// _checkValidNamespace, for a parse in which foreign content holds only elements of its own namespace.
		var validNamespace = ns switch
		{
			ElementNamespace.Svg => parent == ElementNamespace.Html ? name == "svg" : AllSvgTags.Contains(name),
			ElementNamespace.MathMl => parent == ElementNamespace.Html ? name == "math" : AllMathMlTags.Contains(name),
			_ => !AllMathMlTags.Contains(name) && (CommonSvgAndHtmlTags.Contains(name) || !AllSvgTags.Contains(name)),
		};
		var action = !AllowedTags.Contains(name) ? (ForbidContents.Contains(name) ? ElementAction.Remove : ElementAction.Unwrap)
			: validNamespace ? ElementAction.Keep
			: ElementAction.Remove;

		if (action == ElementAction.Keep && removing == 0)
		{
			output.Append('<').Append(name);
			Attributes(html[tag.NameEnd..tag.End], output);
			output.Append('>');
		}

		var empty = ns == ElementNamespace.Html ? VoidTags.Contains(name) : html[tag.End - 1] == '/';
		if (!empty)
		{
			open.Add(new OpenElement(name, ns, action));
			if (action == ElementAction.Remove)
			{
				removing++;
			}
		}
	}

	/// <summary>Closes the open element <paramref name="name"/> and those opened after it. An end tag without one is dropped.</summary>
	private static void EndTag(string name, List<OpenElement> open, ref int removing, StringBuilder output)
	{
		var at = open.FindLastIndex(e => e.Name == name);
		if (at < 0)
		{
			// The tree builder reads </br> as <br>, and </p> without a p as <p></p>.
			if (removing == 0 && (open.Count == 0 || open[^1].Namespace == ElementNamespace.Html))
			{
				_ = name switch
				{
					"br" => output.Append("<br>"),
					"p" => output.Append("<p></p>"),
					_ => output,
				};
			}

			return;
		}

		for (var e = open.Count - 1; e >= at; e--)
		{
			Close(open[e], ref removing, output);
			open.RemoveAt(e);
		}
	}

	private static void Close(OpenElement element, ref int removing, StringBuilder output)
	{
		if (element.Action == ElementAction.Remove)
		{
			removing--;
		}
		else if (element.Action == ElementAction.Keep && removing == 0)
		{
			output.Append("</").Append(element.Name).Append('>');
		}
	}

	/// <summary>Writes the attributes of a start tag as the serializer does: ` name="value"`, the first of each name.</summary>
	private static void Attributes(ReadOnlySpan<char> tag, StringBuilder output)
	{
		List<string>? seen = null;
		var value = new StringBuilder();
		var i = 0;
		while (i < tag.Length)
		{
			if (char.IsWhiteSpace(tag[i]) || tag[i] == '/')
			{
				i++;
				continue;
			}

			var nameStart = i;
			i++;
			while (i < tag.Length && !char.IsWhiteSpace(tag[i]) && tag[i] is not ('/' or '='))
			{
				i++;
			}

			var name = tag[nameStart..i].ToString().ToLowerInvariant();
			while (i < tag.Length && char.IsWhiteSpace(tag[i]))
			{
				i++;
			}

			value.Clear();
			if (i < tag.Length && tag[i] == '=')
			{
				i++;
				while (i < tag.Length && char.IsWhiteSpace(tag[i]))
				{
					i++;
				}

				var quote = i < tag.Length && tag[i] is '"' or '\'' ? tag[i] : '\0';
				var start = quote != '\0' ? i + 1 : i;
				var end = start;
				while (end < tag.Length && (quote != '\0' ? tag[end] != quote : !char.IsWhiteSpace(tag[end])))
				{
					end++;
				}

				var raw = tag[start..end];
				var at = 0;
				while (at < raw.Length)
				{
					if (raw[at] == '&')
					{
						at += Entity(raw[at..], value);
					}
					else
					{
						value.Append(raw[at]);
						at++;
					}
				}

				i = quote != '\0' && end < tag.Length ? end + 1 : end;
			}

			seen ??= [];
			if (seen.Contains(name))
			{
				continue;
			}

			seen.Add(name);
			output.Append(' ').Append(name).Append("=\"");
			foreach (var c in value.ToString())
			{
				_ = c switch
				{
					'&' => output.Append("&amp;"),
					'"' => output.Append("&quot;"),
					'<' => output.Append("&lt;"),
					'>' => output.Append("&gt;"),
					(char)0xA0 => output.Append("&nbsp;"),
					_ => output.Append(c),
				};
			}

			output.Append('"');
		}
	}

	/// <summary>DOMPurify's default <c>ALLOWED_TAGS</c>: its HTML, SVG, SVG filter and MathML elements.</summary>
	private static readonly FrozenSet<string> AllowedTags = FrozenSet.Create(StringComparer.Ordinal,
	[
		"a", "abbr", "acronym", "address", "area", "article", "aside", "audio", "b", "bdi", "bdo", "big", "blink",
		"blockquote", "body", "br", "button", "canvas", "caption", "center", "cite", "code", "col", "colgroup", "content",
		"data", "datalist", "dd", "decorator", "del", "details", "dfn", "dialog", "dir", "div", "dl", "dt", "element", "em",
		"fieldset", "figcaption", "figure", "font", "footer", "form", "h1", "h2", "h3", "h4", "h5", "h6", "head", "header",
		"hgroup", "hr", "html", "i", "img", "input", "ins", "kbd", "label", "legend", "li", "main", "map", "mark",
		"marquee", "menu", "menuitem", "meter", "nav", "nobr", "ol", "optgroup", "option", "output", "p", "picture", "pre",
		"progress", "q", "rp", "rt", "ruby", "s", "samp", "search", "section", "select", "shadow", "slot", "small",
		"source", "spacer", "span", "strike", "strong", "style", "sub", "summary", "sup", "table", "tbody", "td",
		"template", "textarea", "tfoot", "th", "thead", "time", "tr", "track", "tt", "u", "ul", "var", "video", "wbr",
		.. SvgTags, .. SvgFilterTags, .. MathMlTags,
	]);

	// Only the static sets read these lists, once each.
	private static string[] SvgTags =>
	[
		"svg", "a", "altglyph", "altglyphdef", "altglyphitem", "animatecolor", "animatemotion", "animatetransform",
		"circle", "clippath", "defs", "desc", "ellipse", "filter", "font", "g", "glyph", "glyphref", "hkern", "image",
		"line", "lineargradient", "marker", "mask", "metadata", "mpath", "path", "pattern", "polygon", "polyline",
		"radialgradient", "rect", "stop", "style", "switch", "symbol", "text", "textpath", "title", "tref", "tspan", "view",
		"vkern",
	];

	private static string[] SvgFilterTags =>
	[
		"feblend", "fecolormatrix", "fecomponenttransfer", "fecomposite", "feconvolvematrix", "fediffuselighting",
		"fedisplacementmap", "fedistantlight", "fedropshadow", "feflood", "fefunca", "fefuncb", "fefuncg", "fefuncr",
		"fegaussianblur", "feimage", "femerge", "femergenode", "femorphology", "feoffset", "fepointlight",
		"fespecularlighting", "fespotlight", "fetile", "feturbulence",
	];

	private static string[] SvgDisallowedTags =>
	[
		"animate", "color-profile", "cursor", "discard", "font-face", "font-face-format", "font-face-name",
		"font-face-src", "font-face-uri", "foreignobject", "hatch", "hatchpath", "mesh", "meshgradient", "meshpatch",
		"meshrow", "missing-glyph", "script", "set", "solidcolor", "unknown", "use",
	];

	private static string[] MathMlTags =>
	[
		"math", "menclose", "merror", "mfenced", "mfrac", "mglyph", "mi", "mlabeledtr", "mmultiscripts", "mn", "mo",
		"mover", "mpadded", "mphantom", "mroot", "mrow", "ms", "mspace", "msqrt", "mstyle", "msub", "msup", "msubsup",
		"mtable", "mtd", "mtext", "mtr", "munder", "munderover", "mprescripts",
	];

	private static string[] MathMlDisallowedTags =>
	[
		"maction", "maligngroup", "malignmark", "mlongdiv", "mscarries", "mscarry", "msgroup", "mstack", "msline", "msrow",
		"semantics", "annotation", "annotation-xml", "mprescripts", "none",
	];

	private static readonly FrozenSet<string> AllSvgTags = FrozenSet.Create(StringComparer.Ordinal, [.. SvgTags, .. SvgFilterTags, .. SvgDisallowedTags]);

	private static readonly FrozenSet<string> AllMathMlTags = FrozenSet.Create(StringComparer.Ordinal, [.. MathMlTags, .. MathMlDisallowedTags]);

	private static readonly FrozenSet<string> CommonSvgAndHtmlTags = FrozenSet.Create(StringComparer.Ordinal, ["title", "style", "font", "a", "script"]);

	/// <summary>DOMPurify's default <c>FORBID_CONTENTS</c>: a disallowed element of these names goes with its content.</summary>
	private static readonly FrozenSet<string> ForbidContents = FrozenSet.Create(StringComparer.Ordinal,
	[
		"annotation-xml", "audio", "colgroup", "desc", "foreignobject", "head", "iframe", "math", "mi", "mn", "mo", "ms",
		"mtext", "noembed", "noframes", "noscript", "plaintext", "script", "selectedcontent", "style", "svg", "template",
		"thead", "title", "video", "xmp",
	]);

	/// <summary>The HTML elements without content, which the tree builder does not leave open.</summary>
	private static readonly FrozenSet<string> VoidTags = FrozenSet.Create(StringComparer.Ordinal,
	[
		"area", "base", "basefont", "bgsound", "br", "col", "embed", "frame", "hr", "img", "input", "keygen", "link", "meta",
		"param", "source", "track", "wbr",
	]);

	/// <summary>The start tags the tree builder ignores in a body.</summary>
	private static readonly FrozenSet<string> IgnoredInBody = FrozenSet.Create(StringComparer.Ordinal,
	[
		"body", "caption", "col", "colgroup", "frame", "head", "html", "tbody", "td", "tfoot", "th", "thead", "tr",
	]);

	/// <summary><c>encodeEntities</c> and <c>decodeEntities</c>: <c>#name;</c> becomes <c>&amp;name;</c> and <c>#123;</c> becomes <c>&amp;#123;</c>.</summary>
	private static void WithHtmlEntities(ReadOnlySpan<char> text, StringBuilder output)
	{
		int hash;
		while ((hash = text.IndexOf('#')) >= 0)
		{
			output.Append(text[..hash]);
			var rest = text[(hash + 1)..];
			var length = 0;
			while (length < rest.Length && IsWordChar(rest[length]))
			{
				length++;
			}

			if (length > 0 && length < rest.Length && rest[length] == ';')
			{
				output.Append('&');
				if (char.IsAsciiDigit(rest[0]) && !rest[..length].ContainsAnyExceptInRange('0', '9'))
				{
					output.Append('#');
				}

				output.Append(rest[..(length + 1)]);
				text = rest[(length + 1)..];
			}
			else
			{
				output.Append('#');
				text = rest;
			}
		}

		output.Append(text);
	}

	/// <summary><c>nonMarkdownToHTML</c>: a newline and the two characters <c>\n</c> are line breaks.</summary>
	private static void LineBreaks(ReadOnlySpan<char> text, StringBuilder output)
	{
		for (var i = 0; i < text.Length; i++)
		{
			if (text[i] == '\n')
			{
				output.Append("<br>");
			}
			else if (text[i] == '\\' && i + 1 < text.Length && text[i + 1] == 'n')
			{
				output.Append("<br>");
				i++;
			}
			else
			{
				output.Append(text[i]);
			}
		}
	}

	/// <summary>
	/// The text of <c>markdownToHTML</c>'s output for the inline Markdown of a label: the <c>*</c> and <c>_</c> markers of
	/// strong and emphasis are taken off, a backslash before ASCII punctuation is marked's <c>escape</c> and leaves the
	/// punctuation, and a newline is a line break.
	/// </summary>
	private static void MarkdownText(ReadOnlySpan<char> text, StringBuilder output)
	{
		// The text between delimiter runs, and the runs, in order. A run's piece holds its index in runs.
		var pieces = new List<(string? Text, int Run)>();
		var runs = new List<DelimiterRun>();
		var literal = new StringBuilder();
		void Flush()
		{
			if (literal.Length > 0)
			{
				pieces.Add((literal.ToString(), -1));
				_ = literal.Clear();
			}
		}

		for (var i = 0; i < text.Length; i++)
		{
			var c = text[i];
			if (c == '\\' && i + 1 < text.Length && char.IsAscii(text[i + 1]) && IsMarkdownPunctuation(text[i + 1]))
			{
				i++;
				_ = text[i] switch
				{
					'&' => literal.Append("&amp;"),
					'<' => literal.Append("&lt;"),
					'>' => literal.Append("&gt;"),
					_ => literal.Append(text[i]),
				};
			}
			else if (c == '\n')
			{
				literal.Append("<br>");
				while (i + 1 < text.Length && text[i + 1] == ' ')
				{
					i++;
				}
			}
			else if (c is '*' or '_')
			{
				var length = 1;
				while (i + length < text.Length && text[i + length] == c)
				{
					length++;
				}

				Flush();
				runs.Add(DelimiterRun.Of(c, length, i > 0 ? text[i - 1] : ' ', i + length < text.Length ? text[i + length] : ' '));
				pieces.Add((null, runs.Count - 1));
				i += length - 1;
			}
			else
			{
				literal.Append(c);
			}
		}

		Flush();
		MatchEmphasis(runs);
		foreach (var (piece, run) in pieces)
		{
			_ = piece is not null ? output.Append(piece) : output.Append(runs[run].Char, runs[run].Count);
		}
	}

	/// <summary>
	/// CommonMark's <c>process emphasis</c>: each run that can close takes the nearest run of its character before it
	/// that can open, one or two characters from each at a time, and the runs between them become text. What a run has
	/// left is text. Only the characters left matter for the label's text, which has no strong or emphasis markers.
	/// <paramref name="matches"/> gets the indexes of each opener and closer that matched, and whether they took two
	/// characters each, which makes strong text, or one, which makes emphasized text.
	/// </summary>
	internal static void MatchEmphasis(List<DelimiterRun> runs, List<(int Opener, int Closer, bool Strong)>? matches = null)
	{
		var bottomStar = 0;
		var bottomUnderscore = 0;
		for (var c = 0; c < runs.Count; c++)
		{
			var closer = runs[c];
			while (closer.CanClose && closer.Count > 0 && !closer.Removed)
			{
				var bottom = closer.Char == '*' ? bottomStar : bottomUnderscore;
				var found = -1;
				for (var o = c - 1; o >= bottom; o--)
				{
					var opener = runs[o];
					if (opener.Removed || opener.Count == 0 || !opener.CanOpen || opener.Char != closer.Char)
					{
						continue;
					}

					// The rule of three. marked applies it only when the closer can also open, where CommonMark also
					// applies it when the opener can close, so marked reads a*b** as emphasis.
					if (closer.CanOpen && (opener.Length + closer.Length) % 3 == 0 && opener.Length % 3 != 0)
					{
						continue;
					}

					found = o;
					break;
				}

				if (found < 0)
				{
					if (closer.Char == '*')
					{
						bottomStar = c;
					}
					else
					{
						bottomUnderscore = c;
					}

					break;
				}

				var use = closer.Count >= 2 && runs[found].Count >= 2 ? 2 : 1;
				matches?.Add((found, c, use == 2));
				runs[found].Count -= use;
				closer.Count -= use;
				for (var between = found + 1; between < c; between++)
				{
					runs[between].Removed = true;
				}
			}
		}
	}

	/// <summary>A run of <c>*</c> or <c>_</c>, with the characters it has left after <see cref="MatchEmphasis"/>.</summary>
	internal sealed class DelimiterRun
	{
		/// <summary>
		/// The run of <paramref name="length"/> copies of <paramref name="c"/> between <paramref name="before"/> and
		/// <paramref name="after"/>, a space past either end of the text. Whether it can open or close follows CommonMark's
		/// flanking rules, under which a run of <c>_</c> inside a word does neither.
		/// </summary>
		public static DelimiterRun Of(char c, int length, char before, char after)
		{
			var left = IsLeftFlanking(before, after);
			var right = IsRightFlanking(before, after);
			return new DelimiterRun
			{
				Char = c,
				Count = length,
				Length = length,
				CanOpen = c == '*' ? left : left && (!right || IsMarkdownPunctuation(before)),
				CanClose = c == '*' ? right : right && (!left || IsMarkdownPunctuation(after)),
			};
		}

		public char Char { get; init; }

		public int Count { get; set; }

		public int Length { get; init; }

		public bool CanOpen { get; init; }

		public bool CanClose { get; init; }

		/// <summary>Whether it lay between an opener and a closer that matched, so it is text.</summary>
		public bool Removed { get; set; }
	}

	private static bool IsLeftFlanking(char before, char after) =>
		!char.IsWhiteSpace(after) && (!IsMarkdownPunctuation(after) || char.IsWhiteSpace(before) || IsMarkdownPunctuation(before));

	private static bool IsRightFlanking(char before, char after) =>
		!char.IsWhiteSpace(before) && (!IsMarkdownPunctuation(before) || char.IsWhiteSpace(after) || IsMarkdownPunctuation(after));

	internal static bool IsMarkdownPunctuation(char c) => char.IsPunctuation(c) || char.IsSymbol(c);

	/// <summary><c>replaceIconSubstring</c>: <c>/(fa[bklrs]?):fa-([\w-]+)/g</c> becomes an empty <c>i</c> element.</summary>
	private static void ReplaceIcons(ReadOnlySpan<char> text, StringBuilder output, List<string>? icons)
	{
		var i = 0;
		while (i < text.Length)
		{
			if (text[i] == 'f' && IconLength(text[i..], out var prefixLength) is var length and > 0)
			{
				icons?.Add(string.Concat(text.Slice(i, prefixLength), ":", text.Slice(i + prefixLength + 1, length - prefixLength - 1)));
				i += length;
				continue;
			}

			output.Append(text[i]);
			i++;
		}
	}

	/// <summary>The label's <c>img</c> tags: how many have a <c>src</c>, and how many do not.</summary>
	public static (int WithSource, int WithoutSource) Images(string label)
	{
		var html = label.AsSpan();
		var withSource = 0;
		var withoutSource = 0;
		for (var at = html.IndexOf('<'); at >= 0 && at < html.Length; at = html[(at + 1)..].IndexOf('<') is var next and >= 0 ? at + 1 + next : -1)
		{
			var tag = Tag(html, at);
			if (tag.Kind != TagKind.Element || tag.End <= 0 || !tag.Name(html).Equals("img", StringComparison.OrdinalIgnoreCase) || html[at + 1] == '/')
			{
				continue;
			}

			var attributes = html[tag.NameEnd..tag.End];
			var src = attributes.IndexOf("src", StringComparison.OrdinalIgnoreCase);
			if (src > 0 && char.IsWhiteSpace(attributes[src - 1]))
			{
				withSource++;
			}
			else
			{
				withoutSource++;
			}
		}

		return (withSource, withoutSource);
	}

	/// <summary>The length of the <c>fa:fa-name</c> at the start of <paramref name="text"/>, or 0.</summary>
	internal static int IconLength(ReadOnlySpan<char> text, out int prefixLength)
	{
		prefixLength = 0;
		if (text.Length < 2 || text[1] != 'a')
		{
			return 0;
		}

		var at = 2;
		if (at < text.Length && text[at] is 'b' or 'k' or 'l' or 'r' or 's')
		{
			at++;
		}

		prefixLength = at;
		if (!text[at..].StartsWith(":fa-", StringComparison.Ordinal))
		{
			return 0;
		}

		var name = at + 4;
		var end = name;
		while (end < text.Length && (IsWordChar(text[end]) || text[end] == '-'))
		{
			end++;
		}

		return end > name ? end : 0;
	}

	/// <summary>The text a browser shows for <paramref name="html"/>, with each <c>br</c> read as a space.</summary>
	internal static string HtmlText(ReadOnlySpan<char> html)
	{
		var output = new StringBuilder(html.Length);
		var i = 0;
		while (i < html.Length)
		{
			var c = html[i];
			if (c == '&')
			{
				i += Entity(html[i..], output);
				continue;
			}

			var tag = c == '<' ? Tag(html, i) : default;
			if (tag.End == 0)
			{
				output.Append(c);
				i++;
				continue;
			}

			if (tag.End < 0)
			{
				break;
			}

			if (tag.Kind == TagKind.Element && tag.Name(html).Equals("br", StringComparison.OrdinalIgnoreCase))
			{
				output.Append(' ');
			}

			i = tag.Kind == TagKind.DroppedElement ? SkipElement(html, tag.End + 1, tag.Name(html)) : tag.End + 1;
		}

		return output.ToString();
	}

	private enum TagKind
	{
		/// <summary>A comment, or a bogus comment such as <c>&lt;!x&gt;</c> or <c>&lt;?x&gt;</c>.</summary>
		Ignored,

		/// <summary>A start or end tag.</summary>
		Element,

		/// <summary>The start tag of an element that is dropped with its content.</summary>
		DroppedElement,
	}

	private readonly struct TagToken(TagKind kind, int end, int nameStart, int nameEnd)
	{
		public TagKind Kind { get; } = kind;

		/// <summary>The index of the tag's <c>&gt;</c>, 0 when the <c>&lt;</c> is text, and -1 when the tag runs to the end of the text.</summary>
		public int End { get; } = end;

		public int NameStart { get; } = nameStart;

		public int NameEnd { get; } = nameEnd;

		public ReadOnlySpan<char> Name(ReadOnlySpan<char> html) => html[NameStart..NameEnd];
	}

	/// <summary>The tag that starts with the <c>&lt;</c> at <paramref name="at"/>, as the HTML tokenizer reads it.</summary>
	private static TagToken Tag(ReadOnlySpan<char> html, int at)
	{
		if (at + 1 >= html.Length)
		{
			return default;
		}

		var next = html[at + 1];
		if (html[(at + 1)..].StartsWith("!--", StringComparison.Ordinal))
		{
			var end = html[(at + 4)..].IndexOf("-->", StringComparison.Ordinal);
			return new(TagKind.Ignored, end < 0 ? -1 : at + 4 + end + 2, 0, 0);
		}

		if (next is '!' or '?' || (next == '/' && at + 2 < html.Length && !char.IsAsciiLetter(html[at + 2])))
		{
			var end = html[at..].IndexOf('>');
			return new(TagKind.Ignored, end < 0 ? -1 : at + end, 0, 0);
		}

		// The tokenizer emits a < that starts no tag, and a </ at the end, as text.
		if ((!char.IsAsciiLetter(next) && next != '/') || (next == '/' && at + 2 == html.Length))
		{
			return default;
		}

		var closing = next == '/';
		var nameStart = at + (closing ? 2 : 1);
		var nameEnd = nameStart;
		while (nameEnd < html.Length && !char.IsWhiteSpace(html[nameEnd]) && html[nameEnd] is not ('/' or '>'))
		{
			nameEnd++;
		}

		var kind = !closing && IsDroppedWithContent(html[nameStart..nameEnd]) ? TagKind.DroppedElement : TagKind.Element;
		return new(kind, TagEnd(html, nameEnd), nameStart, nameEnd);
	}

	private static int TagEnd(ReadOnlySpan<char> html, int at)
	{
		char quote = '\0';
		for (; at < html.Length; at++)
		{
			var c = html[at];
			if (quote != '\0')
			{
				if (c == quote)
				{
					quote = '\0';
				}
			}
			else if (c is '"' or '\'' && at > 0 && html[at - 1] == '=')
			{
				quote = c;
			}
			else if (c == '>')
			{
				return at;
			}
		}

		return -1;
	}

	private static bool IsDroppedWithContent(ReadOnlySpan<char> name) =>
		name.Equals("script", StringComparison.OrdinalIgnoreCase)
		|| name.Equals("style", StringComparison.OrdinalIgnoreCase)
		|| name.Equals("template", StringComparison.OrdinalIgnoreCase)
		|| name.Equals("title", StringComparison.OrdinalIgnoreCase)
		|| name.Equals("iframe", StringComparison.OrdinalIgnoreCase)
		|| name.Equals("noscript", StringComparison.OrdinalIgnoreCase)
		|| name.Equals("textarea", StringComparison.OrdinalIgnoreCase)
		|| name.Equals("xmp", StringComparison.OrdinalIgnoreCase);

	private static int SkipElement(ReadOnlySpan<char> html, int at, ReadOnlySpan<char> name)
	{
		for (var i = at; i + name.Length + 2 <= html.Length; i++)
		{
			if (html[i] == '<' && html[i + 1] == '/' && html.Slice(i + 2, name.Length).Equals(name, StringComparison.OrdinalIgnoreCase))
			{
				var end = html[i..].IndexOf('>');
				return end < 0 ? html.Length : i + end + 1;
			}
		}

		return html.Length;
	}

	/// <summary>Decodes the character reference at the start of <paramref name="text"/>, or writes the <c>&amp;</c>.</summary>
	/// <returns>The number of characters read.</returns>
	private static int Entity(ReadOnlySpan<char> text, StringBuilder output)
	{
		var semicolon = text.IndexOf(';');
		if (semicolon > 1)
		{
			var name = text[1..semicolon];
			Span<char> decoded = stackalloc char[2];
			if (name[0] == '#' && name.Length > 1)
			{
				var digits = name[1..];
				var hex = digits[0] is 'x' or 'X';
				if (hex)
				{
					digits = digits[1..];
				}

				if (!digits.IsEmpty && int.TryParse(digits, hex ? System.Globalization.NumberStyles.AllowHexSpecifier : System.Globalization.NumberStyles.None, System.Globalization.CultureInfo.InvariantCulture, out var value))
				{
					var rune = value != 0 && Rune.IsValid(value) ? new Rune(value) : Rune.ReplacementChar;
					output.Append(decoded[..rune.EncodeToUtf16(decoded)]);
					return semicolon + 1;
				}
			}
			else if (!name.ContainsAnyExcept(WordCharsAndDigits))
			{
				var written = Parsing.EntityCodes.Decode(string.Concat("#", name, ";"));
				if (written.Length > 0 && written[0] != '#')
				{
					output.Append(written);
					return semicolon + 1;
				}
			}
		}

		var legacy = LegacyCharacterReferences.Match(text[1..], out var legacyValue);
		if (legacy > 0)
		{
			output.Append(legacyValue);
			return legacy + 1;
		}

		output.Append('&');
		return 1;
	}

	private static readonly System.Buffers.SearchValues<char> WordCharsAndDigits =
		System.Buffers.SearchValues.Create("ABCDEFGHIJKLMNOPQRSTUVWXYZabcdefghijklmnopqrstuvwxyz0123456789");

	private static bool IsWordChar(char c) => char.IsAsciiLetterOrDigit(c) || c == '_';
}
