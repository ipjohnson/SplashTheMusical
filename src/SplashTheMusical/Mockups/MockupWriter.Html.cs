using System.Globalization;
using System.Text;

namespace SplashTheMusical.Mockups;

/// <summary>
/// The html form of the canonical source: <c>html</c> in place of <c>body</c>, a <c>|</c> block of a
/// <c>&lt;style&gt;</c> block with the text of <c>style</c> and then the element tree as HTML, which
/// <see cref="MockupParser"/> reads back as the same document.
/// </summary>
internal static partial class MockupWriter
{
	private static void WriteHtml(StringBuilder output, MockupDocument document)
	{
		var html = new StringBuilder();
		var styleInHtml = document.StyleText.Length > 0 && !document.StyleText.Contains("</style", StringComparison.OrdinalIgnoreCase);
		if (styleInHtml)
		{
			html.Append("<style>\n").Append(document.StyleText).Append("</style>\n");
		}

		foreach (var element in document.Body)
		{
			WriteHtmlElement(html, element, document, "");
		}

		output.Append("html:");
		if (html.Length == 0)
		{
			output.Append(" \"\"\n");
		}
		else
		{
			WriteBlockText(output, html.ToString(), Indent);
		}

		if (document.StyleText.Length > 0 && !styleInHtml)
		{
			output.Append("style:");
			WriteBlockText(output, document.StyleText, Indent);
		}
	}

	/// <summary>
	/// An element at <paramref name="indent"/>: a void element alone, an element and its text or its runs on one line, or
	/// its start tag, its children each on a line of their own one step in, and its end tag.
	/// </summary>
	private static void WriteHtmlElement(StringBuilder html, MockupElement element, MockupDocument document, string indent)
	{
		html.Append(indent);
		WriteStartTag(html, element, document);
		if (element.Tag is "input" or "img" or "hr")
		{
			html.Append('\n');
			return;
		}

		if (element.Tag == "textarea" && element.Value is { } value)
		{
			// HTML drops a line break just after the start tag of a textarea and a pre.
			html.Append(value.StartsWith('\n') ? "\n" : "");
			Escape(html, value, attribute: false);
		}
		else if (element.Runs is { } runs)
		{
			WriteHtmlRuns(html, runs);
		}
		else if (element.Text is { } text)
		{
			html.Append(element.Tag == "pre" && text.StartsWith('\n') ? "\n" : "");
			Escape(html, text, attribute: false);
		}
		else if (element.Children.Count > 0)
		{
			html.Append('\n');
			foreach (var child in element.Children)
			{
				WriteHtmlElement(html, child, document, indent + Indent);
			}

			html.Append(indent);
		}

		html.Append("</").Append(element.Tag).Append(">\n");
	}

	/// <summary>The start tag: the id, the classes, a use's props, and the attributes in the order of docs/mockup.md's table.</summary>
	private static void WriteStartTag(StringBuilder html, MockupElement element, MockupDocument document)
	{
		html.Append('<').Append(element.Tag);
		WriteHtmlAttribute(html, "id", element.Id);
		var classes = string.Join(' ', element.Classes);
		if (RawOr(element, "class", null) is { } raw)
		{
			classes = classes.Length == 0 ? raw : classes + " " + raw;
		}

		WriteHtmlAttribute(html, "class", classes.Length == 0 ? null : classes);
		foreach (var prop in element.Props ?? [])
		{
			WriteHtmlAttribute(html, prop.Name, prop.Text);
		}

		WriteHtmlAttribute(html, "style", RawOr(element, "style", element.StyleText));
		WriteHtmlAttribute(html, "in", RawOr(element, "in", null) ?? StateWords(document, element.In));
		WriteHtmlAttribute(html, "each", element.Each);
		WriteHtmlAttribute(html, "if", element.If);
		WriteHtmlAttribute(html, "slot", element.Slot);
		WriteHtmlAttribute(html, "colspan", RawOr(element, "colspan", element.ColumnSpan?.ToString(CultureInfo.InvariantCulture)));
		WriteHtmlAttribute(html, "value", element.Tag == "textarea" ? null : RawOr(element, "value", element.Value));
		WriteHtmlAttribute(html, "placeholder", element.Placeholder);
		WriteHtmlAttribute(html, "type", RawOr(element, "type", element.Type));
		WriteHtmlFlag(html, "checked", RawOr(element, "checked", null), element.Checked);
		WriteHtmlFlag(html, "selected", RawOr(element, "selected", null), element.Selected);
		WriteHtmlAttribute(html, "max", RawOr(element, "max", element.Max));
		WriteHtmlFlag(html, "open", RawOr(element, "open", null), element.Open);
		WriteHtmlAttribute(html, "name", element.Name);
		WriteHtmlAttribute(html, "alt", element.Alt);
		WriteHtmlAttribute(html, "href", element.Href);
		html.Append('>');
	}

	/// <summary>
	/// The states of <c>in</c>, separated by spaces: each by its name, or by the slug of its class when its name has a
	/// space, which separates two names.
	/// </summary>
	private static string? StateWords(MockupDocument document, List<string>? slugs)
	{
		if (slugs is null)
		{
			return null;
		}

		var words = new StringBuilder();
		foreach (var slug in slugs)
		{
			var name = StateName(document, slug);
			words.Append(words.Length == 0 ? "" : " ").Append(name.Length == 0 || name.AsSpan().IndexOfAny(" \t\n\r\f") >= 0 ? slug : name);
		}

		return words.ToString();
	}

	/// <summary>
	/// A line of runs: each text, each run in its tag, and each br, with a space between two runs where
	/// <see cref="MockupRun.Spaced"/> puts one.
	/// </summary>
	private static void WriteHtmlRuns(StringBuilder html, List<MockupRun> runs)
	{
		MockupRun? previous = null;
		foreach (var run in runs)
		{
			if (previous is not null && !previous.IsBreak && !run.IsBreak && MockupRun.Spaced(previous, run))
			{
				html.Append(' ');
			}

			previous = run;
			if (run.Element is not { } element)
			{
				Escape(html, run.Text ?? "", attribute: false);
				continue;
			}

			html.Append('<').Append(element.Tag);
			WriteHtmlAttribute(html, "class", element.Classes.Count == 0 ? null : string.Join(' ', element.Classes));
			WriteHtmlAttribute(html, "href", element.Href);
			html.Append('>');
			if (element.Tag == "br")
			{
				continue;
			}

			if (element.Runs is { } inner)
			{
				WriteHtmlRuns(html, inner);
			}
			else
			{
				Escape(html, element.Text ?? "", attribute: false);
			}

			html.Append("</").Append(element.Tag).Append('>');
		}
	}

	private static void WriteHtmlAttribute(StringBuilder html, string name, string? value)
	{
		if (value is null)
		{
			return;
		}

		html.Append(' ').Append(name).Append("=\"");
		Escape(html, value, attribute: true);
		html.Append('"');
	}

	/// <summary>A flag as its name alone when it is on, or its value as written when it holds a <c>$</c>.</summary>
	private static void WriteHtmlFlag(StringBuilder html, string name, string? raw, bool on)
	{
		if (raw is not null)
		{
			WriteHtmlAttribute(html, name, raw);
		}
		else if (on)
		{
			html.Append(' ').Append(name);
		}
	}

	/// <summary>The text with <c>&amp;</c>, <c>&lt;</c> and <c>&gt;</c> as character references, and in an attribute's value <c>"</c>.</summary>
	private static void Escape(StringBuilder html, string text, bool attribute)
	{
		foreach (var c in text)
		{
			if (c == '&')
			{
				html.Append("&amp;");
			}
			else if (c == '<')
			{
				html.Append("&lt;");
			}
			else if (c == '>')
			{
				html.Append("&gt;");
			}
			else if (c == '"' && attribute)
			{
				html.Append("&quot;");
			}
			else
			{
				html.Append(c);
			}
		}
	}
}
