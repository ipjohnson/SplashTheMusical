using System.Globalization;
using System.Text;
using SplashTheMusical.Writing;

namespace SplashTheMusical.Mockups;

/// <summary>
/// Writes a mockup as one canonical source, the inverse of <see cref="MockupParser"/>. The keyword line comes first,
/// then <c>body</c>, or <c>html</c> for a source that wrote its tree as HTML, <c>style</c>, <c>preset</c>, <c>canvas</c>, <c>states</c>, <c>data</c>, <c>fill</c>, <c>components</c> and <c>use</c> in the order of docs/mockup.md's
/// table of the body, each left out where it holds its default. An element without children is one line. A text is
/// plain where <c>YamlReader</c> reads it back as the same text, and double-quoted otherwise.
/// </summary>
internal static partial class MockupWriter
{
	private const string Indent = "  ";

	public static void Write(MockupDocument document, StringBuilder output)
	{
		output.Append(MockupDocument.Type).Append('\n');
		if (document.HtmlForm)
		{
			WriteHtml(output, document);
		}
		else
		{
			WriteBody(output, document);
		}

		if (document.Preset != document.DefaultPreset)
		{
			output.Append("preset: ");
			WriteText(output, document.Preset, flow: false);
			output.Append('\n');
		}

		if (document.CanvasWidth != MockupDocument.DefaultCanvasWidth || document.CanvasHeight is not null)
		{
			output.Append("canvas: { width: ").Append(Pixels(document.CanvasWidth));
			if (document.CanvasHeight is { } height)
			{
				output.Append(", height: ").Append(Pixels(height));
			}

			output.Append(" }\n");
		}

		if (document.States.Count > 0)
		{
			output.Append("states: [");
			for (var i = 0; i < document.States.Count; i++)
			{
				output.Append(i == 0 ? "" : ", ");
				WriteText(output, document.States[i].Name, flow: true);
			}

			output.Append("]\n");
		}

		if (document.Data.Count > 0)
		{
			output.Append("data:\n");
			foreach (var set in document.Data)
			{
				WriteSet(output, set);
			}
		}

		if (document.FillSeed is { } seed)
		{
			output.Append(seed == 1 ? "fill: auto\n" : $"fill: {{ seed: {seed.ToString(CultureInfo.InvariantCulture)} }}\n");
		}

		if (document.Components.Count > 0)
		{
			output.Append("components:\n");
			foreach (var component in document.Components)
			{
				WriteComponent(output, component, document);
			}
		}

		if (document.Uses.Count > 0)
		{
			output.Append("use: [");
			for (var i = 0; i < document.Uses.Count; i++)
			{
				output.Append(i == 0 ? "" : ", ");
				WriteText(output, document.Uses[i].Name, flow: true);
			}

			output.Append("]\n");
		}
	}

	/// <summary><c>body</c>, a list of elements, and <c>style</c>.</summary>
	private static void WriteBody(StringBuilder output, MockupDocument document)
	{
		if (document.Body.Count == 0)
		{
			output.Append("body: []\n");
		}
		else
		{
			output.Append("body:\n");
			foreach (var element in document.Body)
			{
				WriteElement(output, element, document, Indent);
			}
		}

		if (document.StyleText.Length > 0)
		{
			output.Append("style:");
			WriteBlockText(output, document.StyleText, Indent);
		}
	}

	/// <summary>A component under <c>components</c>: its name, its props one on each line, its <c>style</c> and its body.</summary>
	private static void WriteComponent(StringBuilder output, MockupComponent component, MockupDocument document)
	{
		output.Append(Indent).Append(component.Name).Append(":\n");
		if (component.Props.Count > 0)
		{
			output.Append(Indent).Append(Indent).Append("props:\n");
			foreach (var prop in component.Props)
			{
				output.Append(Indent).Append(Indent).Append(Indent).Append(prop.Name).Append(':');
				if (prop.Default is { } value)
				{
					output.Append(' ');
					WriteText(output, value, flow: false);
				}

				output.Append('\n');
			}
		}

		if (component.StyleText is { Length: > 0 } style)
		{
			output.Append(Indent).Append(Indent).Append("style:");
			WriteBlockText(output, style, Indent + Indent + Indent);
		}

		if (component.Root is { } root)
		{
			output.Append(Indent).Append(Indent).Append("body:\n");
			WriteElement(output, root, document, Indent + Indent + Indent);
		}
	}

	/// <summary>
	/// A set under <c>data</c>: its name, and its number of rows to make up, its record, or each row, a record and a row in
	/// the flow style, or in the block style when a field holds nothing, which a flow mapping cannot write.
	/// </summary>
	private static void WriteSet(StringBuilder output, MockupDataSet set)
	{
		output.Append(Indent);
		WriteText(output, set.Name, flow: false);
		output.Append(':');
		if (set.Count is { } count)
		{
			output.Append(' ').Append(count.ToString(CultureInfo.InvariantCulture)).Append('\n');
			return;
		}

		if (set.Record is { } record)
		{
			if (record.Values.Contains(null))
			{
				output.Append('\n');
				WriteRow(output, record, Indent + Indent, Indent + Indent);
			}
			else
			{
				output.Append(' ');
				WriteRow(output, record, "", "");
			}

			return;
		}

		if (set.Rows.Count == 0)
		{
			output.Append(" []\n");
			return;
		}

		output.Append('\n');
		foreach (var row in set.Rows)
		{
			output.Append(Indent).Append(Indent).Append("- ");
			WriteRow(output, row, "", Indent + Indent + Indent);
		}
	}

	/// <summary>
	/// A row's fields after <paramref name="first"/>: in the flow style, or one on each line, each after the first at
	/// <paramref name="indent"/>, when a field holds nothing.
	/// </summary>
	private static void WriteRow(StringBuilder output, MockupRow row, string first, string indent)
	{
		if (row.Values.Contains(null))
		{
			for (var i = 0; i < row.Fields.Count; i++)
			{
				output.Append(i == 0 ? first : indent).Append(row.Fields[i]).Append(':');
				if (row.Values[i] is { } value)
				{
					output.Append(' ');
					WriteText(output, value, flow: false);
				}

				output.Append('\n');
			}

			return;
		}

		output.Append(first).Append('{');
		for (var i = 0; i < row.Fields.Count; i++)
		{
			output.Append(i == 0 ? " " : ", ").Append(row.Fields[i]).Append(": ");
			WriteText(output, row.Values[i]!, flow: true);
		}

		output.Append(row.Fields.Count == 0 ? "}\n" : " }\n");
	}

	/// <summary>
	/// An element as an entry of a list at <paramref name="indent"/>: its key alone, its key and its text, which is a block
	/// scalar when it has a line break, its key and its attributes in the flow style, or, when it has children, its key with its attributes and children on the lines below.
	/// </summary>
	private static void WriteElement(StringBuilder output, MockupElement element, MockupDocument document, string indent)
	{
		output.Append(indent).Append("- ");
		WriteKey(output, element);
		output.Append(':');
		if (element.Tag == "slot")
		{
			output.Append(element.Slot is { Length: > 0 } slot ? $" {slot}\n" : "\n");
			return;
		}

		var attributes = AttributeCount(element);
		if (element.Runs is { } runs && attributes == 1 && ReadsAsRuns(element.Tag, runs))
		{
			output.Append('\n');
			WriteRuns(output, runs, indent + Indent + Indent);
			return;
		}

		if (element.Children.Count == 0 && element.Runs is null)
		{
			if (attributes == 0)
			{
				output.Append('\n');
			}
			else if (attributes == 1 && element.Text is { } lines && lines.Contains('\n'))
			{
				WriteBlockText(output, lines, indent + Indent + Indent);
			}
			else if (attributes == 1 && (element.Text ?? (element.Tag == "icon" ? element.Name : null) ?? (element.Props is [{ Name: "text" } text] ? text.Text : null)) is { } scalar)
			{
				output.Append(' ');
				WriteText(output, scalar, flow: false);
				output.Append('\n');
			}
			else
			{
				output.Append(" { ");
				WriteAttributes(output, element, document, flow: true, "");
				output.Append(" }\n");
			}

			return;
		}

		output.Append('\n');
		var inner = indent + Indent + Indent;
		if (element.Runs is not null)
		{
			WriteAttributes(output, element, document, flow: false, inner);
			return;
		}

		// The list under a p's or a heading's key is runs, so its children take the key children.
		if (attributes > 0 || TakesRuns(element.Tag))
		{
			WriteAttributes(output, element, document, flow: false, inner);
			output.Append(inner).Append("children:\n");
			inner += Indent;
		}

		foreach (var child in element.Children)
		{
			WriteElement(output, child, document, inner);
		}
	}

	/// <summary><c>tag#id.class.class</c>, with the tag left out of a <c>div</c> that has classes and no id.</summary>
	internal static void WriteKey(StringBuilder output, MockupElement element)
	{
		if (element.Tag != "div" || element.Id is not null || element.Classes.Count == 0)
		{
			output.Append(element.Tag);
		}

		if (element.Id is { } id)
		{
			output.Append('#').Append(id);
		}

		foreach (var name in element.Classes)
		{
			output.Append('.').Append(name);
		}
	}

	/// <summary>The attributes <see cref="WriteAttributes"/> writes. The classes are in the key, and the children after them.</summary>
	private static int AttributeCount(MockupElement element)
	{
		var count = 0;
		count += element.Text is null && element.Runs is null ? 0 : 1;
		count += element.StyleText is null ? 0 : 1;
		count += element.In is null ? 0 : 1;
		count += element.ColumnSpan is null ? 0 : 1;
		count += element.Value is null ? 0 : 1;
		count += element.Placeholder is null ? 0 : 1;
		count += element.Type is null ? 0 : 1;
		count += element.Checked ? 1 : 0;
		count += element.Selected ? 1 : 0;
		count += element.Max is null ? 0 : 1;
		count += element.Open ? 1 : 0;
		count += element.Name is null ? 0 : 1;
		count += element.Alt is null ? 0 : 1;
		count += element.Href is null ? 0 : 1;
		count += element.Each is null ? 0 : 1;
		count += element.If is null ? 0 : 1;
		count += element.Raw?.Count ?? 0;
		count += element.Props?.Count ?? 0;
		count += element.Slot is null ? 0 : 1;
		return count;
	}

	/// <summary>
	/// The attributes in the order of docs/mockup.md's table: in the flow style, separated by commas, or each on a line
	/// of its own at <paramref name="indent"/>.
	/// </summary>
	private static void WriteAttributes(StringBuilder output, MockupElement element, MockupDocument document, bool flow, string indent)
	{
		var first = true;
		if (element.Runs is { } runs)
		{
			output.Append(indent).Append("text:\n");
			WriteRuns(output, runs, indent + Indent);
			first = false;
		}

		WriteAttribute(output, "text", element.Text, flow, indent, ref first);
		foreach (var prop in element.Props ?? [])
		{
			WriteAttribute(output, prop.Name, prop.Text, flow, indent, ref first);
		}

		WriteAttribute(output, "style", RawOr(element, "style", element.StyleText), flow, indent, ref first);
		WriteAttribute(output, "class", RawOr(element, "class", null), flow, indent, ref first);
		WriteAttribute(output, "in", RawOr(element, "in", null), flow, indent, ref first);
		if (element.In is { } states)
		{
			Key(output, "in", flow, indent, ref first);
			if (states.Count == 1)
			{
				WriteText(output, StateName(document, states[0]), flow);
			}
			else
			{
				output.Append('[');
				for (var i = 0; i < states.Count; i++)
				{
					output.Append(i == 0 ? "" : ", ");
					WriteText(output, StateName(document, states[i]), flow: true);
				}

				output.Append(']');
			}

			output.Append(flow ? "" : "\n");
		}

		WriteAttribute(output, "each", element.Each, flow, indent, ref first);
		WriteAttribute(output, "if", element.If, flow, indent, ref first);
		WriteAttribute(output, "slot", element.Slot, flow, indent, ref first);
		WriteAttribute(output, "colspan", RawOr(element, "colspan", element.ColumnSpan?.ToString(CultureInfo.InvariantCulture)), flow, indent, ref first);
		WriteAttribute(output, "value", RawOr(element, "value", element.Value), flow, indent, ref first);
		WriteAttribute(output, "placeholder", element.Placeholder, flow, indent, ref first);
		WriteAttribute(output, "type", RawOr(element, "type", element.Type), flow, indent, ref first);
		WriteAttribute(output, "checked", RawOr(element, "checked", element.Checked ? "true" : null), flow, indent, ref first);
		WriteAttribute(output, "selected", RawOr(element, "selected", element.Selected ? "true" : null), flow, indent, ref first);
		WriteAttribute(output, "max", RawOr(element, "max", element.Max), flow, indent, ref first);
		WriteAttribute(output, "open", RawOr(element, "open", element.Open ? "true" : null), flow, indent, ref first);
		WriteAttribute(output, "name", element.Name, flow, indent, ref first);
		WriteAttribute(output, "alt", element.Alt, flow, indent, ref first);
		WriteAttribute(output, "href", element.Href, flow, indent, ref first);
	}

	/// <summary>The attribute's text as written when it is read for each row, or else <paramref name="value"/>.</summary>
	private static string? RawOr(MockupElement element, string name, string? value)
	{
		if (element.Raw is { } raw)
		{
			foreach (var attribute in raw)
			{
				if (attribute.Name == name)
				{
					return attribute.Text;
				}
			}
		}

		return value;
	}

	/// <summary>Whether the parser reads a list written under an element's key as these runs: always for a <c>p</c> and a heading, and else when a run is a text.</summary>
	private static bool ReadsAsRuns(string tag, List<MockupRun> runs)
	{
		if (TakesRuns(tag))
		{
			return true;
		}

		foreach (var run in runs)
		{
			if (run.Element is null)
			{
				return true;
			}
		}

		return false;
	}

	/// <summary>Whether the parser reads the list under the tag's key as runs whatever it holds.</summary>
	private static bool TakesRuns(string tag) => tag is "p" or "h1" or "h2" or "h3" or "h4" or "h5" or "h6";

	/// <summary>
	/// Runs as a block list at <paramref name="indent"/>, one on each line: a text, or a run's key with its text, its
	/// runs on the lines below, or an a's text and href in the flow style.
	/// </summary>
	private static void WriteRuns(StringBuilder output, List<MockupRun> runs, string indent)
	{
		foreach (var run in runs)
		{
			output.Append(indent).Append("- ");
			if (run.Element is not { } element)
			{
				WriteText(output, run.Text ?? "", flow: false);
				output.Append('\n');
				continue;
			}

			WriteKey(output, element);
			output.Append(':');
			if (element.Runs is { } inner)
			{
				output.Append('\n');
				if (element.Href is null)
				{
					WriteRuns(output, inner, indent + Indent + Indent);
					continue;
				}

				output.Append(indent).Append(Indent).Append(Indent).Append("text:\n");
				WriteRuns(output, inner, indent + Indent + Indent + Indent);
				output.Append(indent).Append(Indent).Append(Indent).Append("href: ");
				WriteText(output, element.Href, flow: false);
				output.Append('\n');
				continue;
			}

			if (element.Href is not null)
			{
				var first = true;
				output.Append(" { ");
				WriteAttribute(output, "text", element.Text, flow: true, "", ref first);
				WriteAttribute(output, "href", element.Href, flow: true, "", ref first);
				output.Append(" }\n");
				continue;
			}

			if (element.Text is { } text)
			{
				output.Append(' ');
				WriteText(output, text, flow: false);
			}

			output.Append('\n');
		}
	}

	private static void WriteAttribute(StringBuilder output, string name, string? value, bool flow, string indent, ref bool first)
	{
		if (value is null)
		{
			return;
		}

		Key(output, name, flow, indent, ref first);
		WriteText(output, value, flow);
		output.Append(flow ? "" : "\n");
	}

	private static void Key(StringBuilder output, string name, bool flow, string indent, ref bool first)
	{
		output.Append(flow ? first ? "" : ", " : indent).Append(name).Append(": ");
		first = false;
	}

	/// <summary>The name of the state whose class ends in <paramref name="slug"/>, as <c>states</c> writes it.</summary>
	private static string StateName(MockupDocument document, string slug)
	{
		foreach (var state in document.States)
		{
			if (state.Slug == slug)
			{
				return state.Name;
			}
		}

		throw new ArgumentException($"An element is drawn in the state '{slug}', which is not one of the document's states.", nameof(document));
	}

	/// <summary>A text after <c>key: </c>, plain or double-quoted.</summary>
	private static void WriteText(StringBuilder output, string text, bool flow)
	{
		if (IsPlain(text, flow))
		{
			output.Append(text);
		}
		else
		{
			PreambleWriter.WriteQuoted(output, text, escapeDirectiveCharacters: false);
		}
	}

	/// <summary>
	/// Whether <c>YamlReader</c>, in the mode that keeps a plain scalar as its text, reads <paramref name="text"/> written
	/// plain as the same text. These are the four cases of docs/mockup.md's Text in YAML, and the texts with a space at
	/// either end, a control character, a <c>%%{</c> that would read as a directive or, in the flow style, a flow
	/// indicator.
	/// </summary>
	internal static bool IsPlain(ReadOnlySpan<char> text, bool flow)
	{
		if (text.IsEmpty || text[^1] is ' ' or ':' || text.IndexOf("%%{") >= 0)
		{
			return false;
		}

		switch (text[0])
		{
			case ' ' or ',' or '[' or ']' or '{' or '}' or '#' or '&' or '*' or '!' or '|' or '>' or '\'' or '"' or '%' or '@' or '`':
				return false;
			case '-' or '?' or ':' when text.Length == 1 || text[1] == ' ':
				return false;
		}

		for (var i = 0; i < text.Length; i++)
		{
			var c = text[i];
			if (PreambleWriter.NeedsEscape(c, escapeDirectiveCharacters: false)
				|| (c == ':' && text[i + 1] == ' ')
				|| (c == '#' && i > 0 && text[i - 1] == ' ')
				|| (flow && c is ',' or '[' or ']' or '{' or '}'))
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>
	/// A text after <c>key:</c> as a literal block scalar with its lines at <paramref name="indent"/>, with the chomping
	/// indicator that keeps its line breaks at the end, or double-quoted when a block scalar would not read back as the
	/// same text.
	/// </summary>
	private static void WriteBlockText(StringBuilder output, string text, string indent)
	{
		var end = text.Length;
		while (end > 0 && text[end - 1] == '\n')
		{
			end--;
		}

		var body = text.AsSpan(0, end);
		if (!IsBlockSafe(body))
		{
			output.Append(' ');
			PreambleWriter.WriteQuoted(output, text, escapeDirectiveCharacters: false);
			output.Append('\n');
			return;
		}

		var breaks = text.Length - end;
		output.Append(breaks == 0 ? " |-\n" : breaks == 1 ? " |\n" : " |+\n");
		foreach (var range in body.Split('\n'))
		{
			var line = body[range];
			if (line.Length > 0)
			{
				output.Append(indent).Append(line);
			}

			output.Append('\n');
		}

		output.Append('\n', breaks > 1 ? breaks - 1 : 0);
	}

	/// <summary>
	/// Whether the lines of <paramref name="body"/> read back from a block scalar as written: the first sets the
	/// indentation, so it starts with neither a space nor a line break, a line of spaces alone would read as empty, and a
	/// <c>%%{</c> would read as a directive.
	/// </summary>
	private static bool IsBlockSafe(ReadOnlySpan<char> body)
	{
		if (body.IsEmpty || body[0] is ' ' or '\n' || body.IndexOf("%%{") >= 0)
		{
			return false;
		}

		foreach (var c in body)
		{
			if (c is not ('\n' or '\t') && PreambleWriter.NeedsEscape(c, escapeDirectiveCharacters: false))
			{
				return false;
			}
		}

		foreach (var range in body.Split('\n'))
		{
			var line = body[range];
			if (line.Length > 0 && line.IndexOfAnyExcept(' ') < 0)
			{
				return false;
			}
		}

		return true;
	}

	/// <summary>A number of pixels as the parser reads it: digits and at most one decimal point, with no exponent.</summary>
	private static string Pixels(double value)
	{
		var text = value.ToString("R", CultureInfo.InvariantCulture);
		var e = text.IndexOf('E', StringComparison.Ordinal);
		if (e < 0)
		{
			return text;
		}

		var digits = text[..e].Replace(".", "", StringComparison.Ordinal);
		var exponent = int.Parse(text.AsSpan(e + 1), NumberStyles.AllowLeadingSign, CultureInfo.InvariantCulture);
		return exponent < 0
			? "0." + new string('0', -exponent - 1) + digits
			: digits + new string('0', exponent - (digits.Length - 1));
	}
}
