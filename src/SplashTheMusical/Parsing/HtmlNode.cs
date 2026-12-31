namespace SplashTheMusical.Parsing;

/// <summary>
/// A node of the tree <see cref="HtmlReader"/> builds: an <see cref="HtmlElement"/> or an <see cref="HtmlText"/>.
/// <see cref="Line"/> and <see cref="Column"/> are 1-based, in the source the reader was given its place in.
/// </summary>
internal abstract class HtmlNode
{
	protected HtmlNode(int line, int column, int length)
	{
		Line = line;
		Column = column;
		Length = length;
	}

	public int Line { get; }

	public int Column { get; }

	/// <summary>The length in the source: an element's start tag, or a text's characters before decoding.</summary>
	public int Length { get; internal set; }
}

/// <summary>An element, at the <c>&lt;</c> of its start tag.</summary>
internal sealed class HtmlElement : HtmlNode
{
	public HtmlElement(string name, int line, int column, int length)
		: base(line, column, length) => Name = name;

	/// <summary>The tag name in the source's case. Compare it with <see cref="Is"/> where case does not matter.</summary>
	public string Name { get; }

	/// <summary>The attributes in source order. A repeated name keeps only its first, as HTML does.</summary>
	public List<HtmlAttribute> Attributes { get; } = [];

	/// <summary>The elements and texts in source order. A void element, and one written as <c>&lt;x /&gt;</c>, has none.</summary>
	public List<HtmlNode> Children { get; } = [];

	/// <summary>Whether the tag name is <paramref name="name"/>, in any case.</summary>
	public bool Is(string name) => string.Equals(Name, name, StringComparison.OrdinalIgnoreCase);

	/// <summary>The attribute named <paramref name="name"/> in any case, or <c>null</c>.</summary>
	public HtmlAttribute? Attribute(string name)
	{
		foreach (var attribute in Attributes)
		{
			if (string.Equals(attribute.Name, name, StringComparison.OrdinalIgnoreCase))
			{
				return attribute;
			}
		}

		return null;
	}
}

/// <summary>
/// A run of text between tags, at its first character. Entities are decoded, except in <c>script</c> and
/// <c>style</c>, whose text is as written. Whitespace is as written, and a reader of the tree collapses it.
/// </summary>
internal sealed class HtmlText : HtmlNode
{
	public HtmlText(string text, int line, int column, int length)
		: base(line, column, length) => Text = text;

	public string Text { get; }
}

/// <summary>
/// An attribute of an <see cref="HtmlElement"/>, at the first character of its name. <see cref="Value"/> is decoded, and
/// is <c>""</c> for an attribute written without one. <see cref="ValueLine"/> and <see cref="ValueColumn"/> are the
/// place of the value's first character, inside its quotes, or the end of the name when it has no value.
/// </summary>
internal sealed class HtmlAttribute(string name, string value, int line, int column, int valueLine, int valueColumn)
{
	public string Name { get; } = name;

	public string Value { get; } = value;

	public int Line { get; } = line;

	public int Column { get; } = column;

	public int ValueLine { get; } = valueLine;

	public int ValueColumn { get; } = valueColumn;

	/// <summary>Whether the attribute was written with <c>=</c> and a value, which may be empty.</summary>
	public bool HasValue { get; init; }

	/// <summary>The value's length in the source, without its quotes, before decoding.</summary>
	public int ValueLength { get; init; }

	/// <summary>The attribute at the same places in the source with another name and value.</summary>
	public HtmlAttribute With(string name, string value, bool hasValue) =>
		new(name, value, Line, Column, ValueLine, ValueColumn) { HasValue = hasValue, ValueLength = ValueLength };
}
