// Upstream: packages/mermaid/src/diagrams/common/common.ts
// Upstream: DOMPurify 3.4.18, dist/purify.es.mjs
using System.Collections.Frozen;
using System.Text;
using SplashTheMusical.Diagrams.Flowchart;

namespace SplashTheMusical.Diagrams;

/// <summary>
/// mermaid.js's <c>sanitizeText</c>: DOMPurify's <c>sanitize</c> with its default configuration, then again with
/// <c>FORBID_TAGS: ['style']</c>. Each <c>securityLevel</c> mermaid.js accepts runs one or both passes, and a second
/// pass changes only a <c>style</c> element, so one pass that also drops <c>style</c> gives the same text.
/// </summary>
/// <remarks>
/// A text without <c>&lt;</c> is returned as it is. Any other text is read as the body of an HTML document and written
/// back as <c>innerHTML</c>. The reading follows the HTML tokenizer, and the tree is built with a stack of open
/// elements: an end tag closes the nearest open element of its name, and an end tag with none open is ignored. The
/// tree builder's other rules, such as the implied end tags, the adoption agency and SVG and MathML content, are not
/// reproduced. DOMPurify then removes each comment, keeps an element on its list with its allowed attributes, and
/// takes out any other element. A removed element keeps its content in its place, unless it is on
/// <c>FORBID_CONTENTS</c> or is an SVG or MathML element that is not also an HTML one, which
/// <c>_checkValidNamespace</c> refuses in the HTML namespace.
/// </remarks>
internal static class LabelSanitizer
{
	private const char NoBreakSpace = (char)0xA0;

	/// <summary>The text after mermaid.js's <c>sanitizeText</c>.</summary>
	public static string SanitizeText(string text)
	{
		if (string.IsNullOrEmpty(text) || !text.Contains('<', StringComparison.Ordinal))
		{
			return text;
		}

		var output = new StringBuilder(text.Length + 8);
		Write(Parse(text).Children, output);
		return output.ToString();
	}

	private static void Write(List<HtmlNode> nodes, StringBuilder output)
	{
		foreach (var node in nodes)
		{
			if (node.Name is not { } name)
			{
				EscapeText(node.Text, output);
				continue;
			}

			if (name == "style" || !AllowedTags.Contains(name))
			{
				// _sanitizeDisallowedNode hoists the children of a removed element unless FORBID_CONTENTS lists it.
				if (!ForbidContents.Contains(name))
				{
					Write(node.Children, output);
				}

				continue;
			}

			// _checkHtmlNamespace. _isUnsafeNode needs markup in an element's innerHTML, which only a raw text element
			// writes, and the only such element on the list is style.
			if (MathMlTags.Contains(name) || (SvgTags.Contains(name) && !CommonSvgAndHtmlElements.Contains(name)))
			{
				continue;
			}

			output.Append('<').Append(name);
			foreach (var (attribute, value) in node.Attributes)
			{
				if (IsValidAttribute(attribute, value))
				{
					output.Append(' ').Append(attribute).Append("=\"");
					EscapeAttribute(value, output);
					output.Append('"');
				}
			}

			output.Append('>');
			if (VoidElements.Contains(name))
			{
				continue;
			}

			Write(node.Children, output);
			output.Append("</").Append(name).Append('>');
		}
	}

	/// <summary><c>_isValidAttribute</c> for an HTML attribute, with <c>SAFE_FOR_XML</c>'s check of the value.</summary>
	private static bool IsValidAttribute(string name, string value)
	{
		var dataOrAria = (name.StartsWith("data-", StringComparison.Ordinal) || name.StartsWith("aria-", StringComparison.Ordinal)) && name.Length > 5;
		if ((!AllowedAttributes.Contains(name) && !dataOrAria) || ValueBreaksOut(value))
		{
			return false;
		}

		return dataOrAria || UriSafeAttributes.Contains(name) || IsAllowedUri(value) || value.Length == 0;
	}

	/// <summary><c>ATTR_VALUE_BREAKOUT</c>: <c>--&gt;</c>, <c>--!&gt;</c>, <c>]&gt;</c> or the end tag of a raw text element.</summary>
	private static bool ValueBreaksOut(string value)
	{
		var span = value.AsSpan();
		for (var i = 0; i < span.Length; i++)
		{
			if (span[i] == '>' && i > 0 && (span[i - 1] == ']'
				|| (i > 1 && span[i - 1] == '-' && span[i - 2] == '-')
				|| (i > 2 && span[i - 1] == '!' && span[i - 2] == '-' && span[i - 3] == '-')))
			{
				return true;
			}

			if (span[i] == '<' && i + 1 < span.Length && span[i + 1] == '/')
			{
				foreach (var name in RawTextEndTags)
				{
					if (span[(i + 2)..].StartsWith(name, StringComparison.OrdinalIgnoreCase))
					{
						return true;
					}
				}
			}
		}

		return false;
	}

	/// <summary>
	/// <c>IS_ALLOWED_URI</c> on the value without the characters of <c>ATTR_WHITESPACE</c>: a known scheme, a first
	/// character that is not a letter, or a run of scheme characters that does not end in a colon.
	/// </summary>
	private static bool IsAllowedUri(string value)
	{
		var compact = new StringBuilder(value.Length);
		foreach (var c in value)
		{
			if (!IsAttributeWhitespace(c))
			{
				compact.Append(c);
			}
		}

		var uri = compact.ToString();
		foreach (var scheme in AllowedSchemes)
		{
			if (uri.StartsWith(scheme, StringComparison.OrdinalIgnoreCase))
			{
				return true;
			}
		}

		if (uri.Length == 0)
		{
			return false;
		}

		if (!char.IsAsciiLetter(uri[0]))
		{
			return true;
		}

		var end = 0;
		while (end < uri.Length && (char.IsAsciiLetter(uri[end]) || uri[end] is '+' or '.' or '-'))
		{
			end++;
		}

		return end == uri.Length || uri[end] != ':';
	}

	/// <summary><c>ATTR_WHITESPACE</c>.</summary>
	private static bool IsAttributeWhitespace(char c) =>
		c <= 0x20 || c == NoBreakSpace || c == 0x1680 || c == 0x180E || (c >= 0x2000 && c <= 0x2029) || c == 0x205F || c == 0x3000;

	private static void EscapeText(string text, StringBuilder output)
	{
		foreach (var c in text)
		{
			_ = c switch
			{
				'&' => output.Append("&amp;"),
				NoBreakSpace => output.Append("&nbsp;"),
				'<' => output.Append("&lt;"),
				'>' => output.Append("&gt;"),
				_ => output.Append(c),
			};
		}
	}

	private static void EscapeAttribute(string text, StringBuilder output)
	{
		foreach (var c in text)
		{
			_ = c switch
			{
				'&' => output.Append("&amp;"),
				NoBreakSpace => output.Append("&nbsp;"),
				'"' => output.Append("&quot;"),
				'<' => output.Append("&lt;"),
				'>' => output.Append("&gt;"),
				_ => output.Append(c),
			};
		}
	}

	/// <summary>Reads <paramref name="html"/> as the body of a document. A tag or comment that runs to the end is dropped.</summary>
	private static HtmlNode Parse(string html)
	{
		var root = new HtmlNode("#root");
		var open = new List<HtmlNode> { root };
		var text = new StringBuilder();
		var span = html.AsSpan();
		var i = 0;

		void FlushText()
		{
			if (text.Length == 0)
			{
				return;
			}

			var children = open[^1].Children;
			if (children.Count > 0 && children[^1].Name is null)
			{
				children[^1].Text += text.ToString();
			}
			else
			{
				children.Add(new HtmlNode(null) { Text = text.ToString() });
			}

			text.Clear();
		}

		while (i < span.Length)
		{
			var c = span[i];
			if (c == '\r')
			{
				text.Append('\n');
				i += i + 1 < span.Length && span[i + 1] == '\n' ? 2 : 1;
				continue;
			}

			if (c == '\0')
			{
				i++;
				continue;
			}

			if (c == '&')
			{
				i += FlowchartLabels.Entity(span[i..], text);
				continue;
			}

			if (c != '<' || i + 1 >= span.Length)
			{
				text.Append(c);
				i++;
				continue;
			}

			var next = span[i + 1];
			if (char.IsAsciiLetter(next))
			{
				var end = ReadTag(span, i + 1, out var name, out var attributes);
				if (end < 0)
				{
					break;
				}

				FlushText();
				i = StartTag(span, end, name, attributes, open);
				continue;
			}

			if (next == '/')
			{
				if (i + 2 >= span.Length)
				{
					text.Append("</");
					break;
				}

				if (span[i + 2] == '>')
				{
					i += 3;
					continue;
				}

				if (char.IsAsciiLetter(span[i + 2]))
				{
					var end = ReadTag(span, i + 2, out var name, out _);
					if (end < 0)
					{
						break;
					}

					FlushText();
					EndTag(name, open);
					i = end;
					continue;
				}

				// A bogus comment.
				var close = span[(i + 2)..].IndexOf('>');
				if (close < 0)
				{
					break;
				}

				i += 2 + close + 1;
				continue;
			}

			if (next == '!' && span[(i + 2)..].StartsWith("--", StringComparison.Ordinal))
			{
				var end = CommentEnd(span, i + 4);
				if (end < 0)
				{
					break;
				}

				i = end;
				continue;
			}

			if (next is '!' or '?')
			{
				var close = span[(i + 2)..].IndexOf('>');
				if (close < 0)
				{
					break;
				}

				i += 2 + close + 1;
				continue;
			}

			text.Append('<');
			i++;
		}

		FlushText();
		return root;
	}

	/// <summary>The index after the comment whose text starts at <paramref name="at"/>, or -1 when it runs to the end.</summary>
	private static int CommentEnd(ReadOnlySpan<char> html, int at)
	{
		// <!--> and <!---> end at once.
		if (at < html.Length && html[at] == '>')
		{
			return at + 1;
		}

		if (at + 1 < html.Length && html[at] == '-' && html[at + 1] == '>')
		{
			return at + 2;
		}

		for (var i = at; i < html.Length; i++)
		{
			if (html[i..].StartsWith("-->", StringComparison.Ordinal))
			{
				return i + 3;
			}

			if (html[i..].StartsWith("--!>", StringComparison.Ordinal))
			{
				return i + 4;
			}
		}

		return -1;
	}

	/// <summary>
	/// Reads the tag whose name starts at <paramref name="at"/>: its name and attributes, in lower case, with the first of
	/// two attributes of one name. Returns the index after its <c>&gt;</c>, or -1 when the tag runs to the end.
	/// </summary>
	private static int ReadTag(ReadOnlySpan<char> html, int at, out string name, out List<(string Name, string Value)> attributes)
	{
		attributes = [];
		var i = at;
		while (i < html.Length && !IsTagSpace(html[i]) && html[i] is not ('/' or '>'))
		{
			i++;
		}

		name = Lower(html[at..i]);
		while (true)
		{
			while (i < html.Length && (IsTagSpace(html[i]) || html[i] == '/'))
			{
				i++;
			}

			if (i >= html.Length)
			{
				return -1;
			}

			if (html[i] == '>')
			{
				return i + 1;
			}

			// An attribute name may start with "=".
			var nameStart = i;
			i++;
			while (i < html.Length && !IsTagSpace(html[i]) && html[i] is not ('/' or '>' or '='))
			{
				i++;
			}

			var attribute = Lower(html[nameStart..i]);
			while (i < html.Length && IsTagSpace(html[i]))
			{
				i++;
			}

			var value = "";
			if (i < html.Length && html[i] == '=')
			{
				i++;
				while (i < html.Length && IsTagSpace(html[i]))
				{
					i++;
				}

				if (i >= html.Length)
				{
					return -1;
				}

				var raw = new StringBuilder();
				if (html[i] is '"' or '\'')
				{
					var quote = html[i];
					var close = html[(i + 1)..].IndexOf(quote);
					if (close < 0)
					{
						return -1;
					}

					WithReferences(html.Slice(i + 1, close), raw);
					i += close + 2;
				}
				else
				{
					var start = i;
					while (i < html.Length && !IsTagSpace(html[i]) && html[i] != '>')
					{
						i++;
					}

					WithReferences(html[start..i], raw);
				}

				value = raw.ToString();
			}

			if (!attributes.Exists(a => a.Name == attribute))
			{
				attributes.Add((attribute, value));
			}
		}
	}

	/// <summary>The text with its character references decoded, as an attribute value or an RCDATA element holds it.</summary>
	private static void WithReferences(ReadOnlySpan<char> value, StringBuilder output)
	{
		var i = 0;
		while (i < value.Length)
		{
			if (value[i] == '&')
			{
				i += FlowchartLabels.Entity(value[i..], output);
				continue;
			}

			output.Append(value[i] == '\0' ? (char)0xFFFD : value[i]);
			i++;
		}
	}

	/// <summary>Adds the element of a start tag that ends before <paramref name="at"/>, and returns where reading goes on.</summary>
	private static int StartTag(ReadOnlySpan<char> html, int at, string name, List<(string Name, string Value)> attributes, List<HtmlNode> open)
	{
		if (name is "html" or "head" or "body")
		{
			return at;
		}

		var element = new HtmlNode(name) { Attributes = attributes };
		open[^1].Children.Add(element);
		if (VoidElements.Contains(name))
		{
			return at;
		}

		var rcdata = name is "textarea" or "title";
		if (name == "plaintext" || rcdata || RawTextElements.Contains(name))
		{
			// The content runs to the element's end tag, or to the end with no end tag.
			var end = name == "plaintext" ? -1 : RawTextEnd(html, at, name);
			var content = end < 0 ? html[at..] : html[at..end];
			var text = new StringBuilder(content.Length);
			if (rcdata)
			{
				WithReferences(content, text);
			}
			else
			{
				text.Append(content);
			}

			if (text.Length > 0)
			{
				element.Children.Add(new HtmlNode(null) { Text = text.ToString() });
			}

			if (end < 0)
			{
				return html.Length;
			}

			var close = html[end..].IndexOf('>');
			return close < 0 ? html.Length : end + close + 1;
		}

		open.Add(element);
		return at;
	}

	/// <summary>The index of the <c>&lt;/name</c> that ends a raw text element's content, or -1.</summary>
	private static int RawTextEnd(ReadOnlySpan<char> html, int at, string name)
	{
		for (var i = at; i + name.Length + 2 <= html.Length; i++)
		{
			if (html[i] == '<' && html[i + 1] == '/' && html.Slice(i + 2, name.Length).Equals(name, StringComparison.OrdinalIgnoreCase))
			{
				var after = i + 2 + name.Length;
				if (after < html.Length && (IsTagSpace(html[after]) || html[after] is '/' or '>'))
				{
					return i;
				}
			}
		}

		return -1;
	}

	private static void EndTag(string name, List<HtmlNode> open)
	{
		if (name is "html" or "head" or "body")
		{
			return;
		}

		for (var i = open.Count - 1; i > 0; i--)
		{
			if (open[i].Name == name)
			{
				open.RemoveRange(i, open.Count - i);
				return;
			}
		}

		// </br> is a br, and </p> without an open p is an empty p.
		if (name is "br" or "p")
		{
			open[^1].Children.Add(new HtmlNode(name));
		}
	}

	private static bool IsTagSpace(char c) => c is ' ' or '\t' or '\n' or '\f' or '\r';

	private static string Lower(ReadOnlySpan<char> text)
	{
		var chars = new char[text.Length];
		for (var i = 0; i < text.Length; i++)
		{
			chars[i] = text[i] == '\0' ? (char)0xFFFD : char.IsAsciiLetterUpper(text[i]) ? (char)(text[i] + 32) : text[i];
		}

		return new string(chars);
	}

	/// <summary>An element, or a text when <see cref="Name"/> is <c>null</c>.</summary>
	private sealed class HtmlNode(string? name)
	{
		public string? Name { get; } = name;

		public string Text { get; set; } = "";

		public List<(string Name, string Value)> Attributes { get; init; } = [];

		public List<HtmlNode> Children { get; } = [];
	}

	private static readonly string[] AllowedSchemes = ["ftp:", "ftps:", "http:", "https:", "mailto:", "tel:", "callto:", "sms:", "cid:", "xmpp:", "matrix:"];

	private static readonly string[] RawTextEndTags = ["style", "script", "title", "xmp", "textarea", "noscript", "iframe", "noembed", "noframes"];

	/// <summary>The elements whose content the tokenizer reads as text up to their end tag. DOMParser runs no scripts, so noscript is not one.</summary>
	private static readonly FrozenSet<string> RawTextElements = FrozenSet.Create(StringComparer.Ordinal, "style", "script", "xmp", "iframe", "noembed", "noframes");

	private static readonly FrozenSet<string> VoidElements = FrozenSet.Create(StringComparer.Ordinal,
		"area", "base", "basefont", "bgsound", "br", "col", "embed", "frame", "hr", "img", "input", "keygen", "link", "meta", "param", "source", "track", "wbr");

	/// <summary>
	/// DOMPurify's <c>html</c>, <c>svg</c> and <c>mathMl</c> tags. Its <c>svgFilters</c> are listed in camel case, which a
	/// lower-case tag name never matches.
	/// </summary>
	private static readonly FrozenSet<string> AllowedTags = FrozenSet.Create(StringComparer.Ordinal,
		"a", "abbr", "acronym", "address", "area", "article", "aside", "audio", "b", "bdi", "bdo", "big", "blink", "blockquote", "body",
		"br", "button", "canvas", "caption", "center", "cite", "code", "col", "colgroup", "content", "data", "datalist", "dd", "decorator",
		"del", "details", "dfn", "dialog", "dir", "div", "dl", "dt", "element", "em", "fieldset", "figcaption", "figure", "font", "footer",
		"form", "h1", "h2", "h3", "h4", "h5", "h6", "head", "header", "hgroup", "hr", "html", "i", "img", "input", "ins", "kbd", "label",
		"legend", "li", "main", "map", "mark", "marquee", "menu", "menuitem", "meter", "nav", "nobr", "ol", "optgroup", "option", "output",
		"p", "picture", "pre", "progress", "q", "rp", "rt", "ruby", "s", "samp", "search", "section", "select", "shadow", "slot", "small",
		"source", "spacer", "span", "strike", "strong", "style", "sub", "summary", "sup", "table", "tbody", "td", "template", "textarea",
		"tfoot", "th", "thead", "time", "tr", "track", "tt", "u", "ul", "var", "video", "wbr",
		"svg", "altglyph", "altglyphdef", "altglyphitem", "animatecolor", "animatemotion", "animatetransform", "circle", "clippath", "defs",
		"desc", "ellipse", "filter", "g", "glyph", "glyphref", "hkern", "image", "line", "lineargradient", "marker", "mask", "metadata",
		"mpath", "path", "pattern", "polygon", "polyline", "radialgradient", "rect", "stop", "switch", "symbol", "text", "textpath",
		"title", "tref", "tspan", "view", "vkern",
		"math", "menclose", "merror", "mfenced", "mfrac", "mglyph", "mi", "mlabeledtr", "mmultiscripts", "mn", "mo", "mover", "mpadded",
		"mphantom", "mroot", "mrow", "ms", "mspace", "msqrt", "mstyle", "msub", "msup", "msubsup", "mtable", "mtd", "mtext", "mtr",
		"munder", "munderover", "mprescripts");

	/// <summary><c>ALL_SVG_TAGS</c>, without the camel-case filter primitives.</summary>
	private static readonly FrozenSet<string> SvgTags = FrozenSet.Create(StringComparer.Ordinal,
		"svg", "a", "altglyph", "altglyphdef", "altglyphitem", "animatecolor", "animatemotion", "animatetransform", "circle", "clippath",
		"defs", "desc", "ellipse", "filter", "font", "g", "glyph", "glyphref", "hkern", "image", "line", "lineargradient", "marker", "mask",
		"metadata", "mpath", "path", "pattern", "polygon", "polyline", "radialgradient", "rect", "stop", "style", "switch", "symbol", "text",
		"textpath", "title", "tref", "tspan", "view", "vkern",
		"animate", "color-profile", "cursor", "discard", "font-face", "font-face-format", "font-face-name", "font-face-src",
		"font-face-uri", "foreignobject", "hatch", "hatchpath", "mesh", "meshgradient", "meshpatch", "meshrow", "missing-glyph", "script",
		"set", "solidcolor", "unknown", "use");

	/// <summary><c>ALL_MATHML_TAGS</c>.</summary>
	private static readonly FrozenSet<string> MathMlTags = FrozenSet.Create(StringComparer.Ordinal,
		"math", "menclose", "merror", "mfenced", "mfrac", "mglyph", "mi", "mlabeledtr", "mmultiscripts", "mn", "mo", "mover", "mpadded",
		"mphantom", "mroot", "mrow", "ms", "mspace", "msqrt", "mstyle", "msub", "msup", "msubsup", "mtable", "mtd", "mtext", "mtr", "munder",
		"munderover", "mprescripts", "maction", "maligngroup", "malignmark", "mlongdiv", "mscarries", "mscarry", "msgroup", "mstack",
		"msline", "msrow", "semantics", "annotation", "annotation-xml", "none");

	private static readonly FrozenSet<string> CommonSvgAndHtmlElements = FrozenSet.Create(StringComparer.Ordinal, "title", "style", "font", "a", "script");

	/// <summary><c>DEFAULT_FORBID_CONTENTS</c>.</summary>
	private static readonly FrozenSet<string> ForbidContents = FrozenSet.Create(StringComparer.Ordinal,
		"annotation-xml", "audio", "colgroup", "desc", "foreignobject", "head", "iframe", "math", "mi", "mn", "mo", "ms", "mtext", "noembed",
		"noframes", "noscript", "plaintext", "script", "selectedcontent", "style", "svg", "template", "thead", "title", "video", "xmp");

	/// <summary>DOMPurify's <c>html</c> attributes.</summary>
	private static readonly FrozenSet<string> AllowedAttributes = FrozenSet.Create(StringComparer.Ordinal,
		"accept", "action", "align", "alt", "autocapitalize", "autocomplete", "autopictureinpicture", "autoplay", "background", "bgcolor",
		"border", "capture", "cellpadding", "cellspacing", "checked", "cite", "class", "clear", "color", "cols", "colspan", "command",
		"commandfor", "controls", "controlslist", "coords", "crossorigin", "datetime", "decoding", "default", "dir", "disabled",
		"disablepictureinpicture", "disableremoteplayback", "download", "draggable", "enctype", "enterkeyhint", "exportparts", "face", "for",
		"headers", "height", "hidden", "high", "href", "hreflang", "id", "inert", "inputmode", "integrity", "ismap", "kind", "label", "lang",
		"list", "loading", "loop", "low", "max", "maxlength", "media", "method", "min", "minlength", "multiple", "muted", "name", "nonce",
		"noshade", "novalidate", "nowrap", "open", "optimum", "part", "pattern", "placeholder", "playsinline", "popover", "popovertarget",
		"popovertargetaction", "poster", "preload", "pubdate", "radiogroup", "readonly", "rel", "required", "rev", "reversed", "role", "rows",
		"rowspan", "spellcheck", "scope", "selected", "shape", "size", "sizes", "slot", "span", "srclang", "start", "src", "srcset", "step",
		"style", "summary", "tabindex", "title", "translate", "type", "usemap", "valign", "value", "width", "wrap", "xmlns");

	/// <summary><c>DEFAULT_URI_SAFE_ATTRIBUTES</c>.</summary>
	private static readonly FrozenSet<string> UriSafeAttributes = FrozenSet.Create(StringComparer.Ordinal,
		"alt", "class", "for", "id", "label", "name", "pattern", "placeholder", "role", "summary", "title", "value", "style", "xmlns");
}
