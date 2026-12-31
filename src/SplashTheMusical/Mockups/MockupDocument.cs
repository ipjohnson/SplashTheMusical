using SplashTheMusical.Parsing;

namespace SplashTheMusical.Mockups;

/// <summary>A parsed mockup: the element tree of <c>body</c>, the rules of <c>style</c>, the preset's name and the canvas.</summary>
internal sealed class MockupDocument : MermaidDocument
{
	public const string Type = "mockup";

	public const double DefaultCanvasWidth = 800;

	public override string DiagramType => Type;

	/// <summary>Whether the text starts with the keyword <c>mockup</c> and then a space or its end.</summary>
	public static bool StartsWithType(ReadOnlySpan<char> text) =>
		text.StartsWith(Type, StringComparison.Ordinal) && (text.Length == Type.Length || char.IsWhiteSpace(text[Type.Length]));

	/// <summary>The element tree of <c>body</c> as written, with each repeat once and each <c>$field</c> as it is.</summary>
	public List<MockupElement> Body { get; init; } = [];

	/// <summary>
	/// The elements drawn: <see cref="Body"/> with each repeat drawn once for each row of its set and each field
	/// replaced by its row's value. A source without a repeat or a <c>$</c> draws <see cref="Body"/> itself.
	/// </summary>
	internal List<MockupElement> Drawn
	{
		get => _drawn ?? Body;
		set => _drawn = value;
	}

	private List<MockupElement>? _drawn;

	/// <summary>The named sets of <c>data</c>, in the order the source writes them.</summary>
	public List<MockupDataSet> Data { get; init; } = [];

	/// <summary>The components of <c>components</c>, in the order the source writes them.</summary>
	public List<MockupComponent> Components { get; init; } = [];

	/// <summary>
	/// The seed of <c>fill</c>, 1 for <c>fill: auto</c>, or <c>null</c> without the key, when no control is filled for it
	/// and the values STM makes up take the seed 1.
	/// </summary>
	public int? FillSeed { get; set; }

	/// <summary>The seed every value STM makes up is chosen with: <see cref="FillSeed"/>, or 1.</summary>
	public int Seed => FillSeed ?? 1;

	/// <summary>
	/// The source the document was parsed from, kept when it has data, so that a render given other sets draws the tree
	/// again and places a problem of it in the source. <c>null</c> for a document without data.
	/// </summary>
	internal string? Source { get; set; }

	public List<MockupRule> Rules { get; init; } = [];

	/// <summary>The text of <c>style</c> as written, which <see cref="Rules"/> were read from.</summary>
	public string StyleText { get; set; } = "";

	/// <summary>Whether the source wrote the element tree as HTML in <c>html</c>, which <see cref="MockupWriter"/> writes back.</summary>
	public bool HtmlForm { get; set; }

	/// <summary>The states of <c>states</c>, in tab order. A source without the key has none, and is drawn once.</summary>
	public List<MockupState> States { get; init; } = [];

	public string Preset { get; set; } = MockupPresets.Default;

	/// <summary>The preset of a source that names none, which <see cref="MockupWriter"/> leaves out.</summary>
	public string DefaultPreset { get; set; } = MockupPresets.Default;

	/// <summary>
	/// The preset <see cref="Preset"/> names, as the registry the source was parsed with holds it, or <c>null</c> for
	/// a document no parse made, which takes STM's own preset of that name.
	/// </summary>
	internal MockupFile? PresetFile { get; set; }

	/// <summary>The names of <c>use</c>, the libraries the source names, in the order it writes them.</summary>
	public List<MockupNamed> Uses { get; init; } = [];

	/// <summary>The presets and libraries the source was parsed with, whose components a use in a library's body names.</summary>
	internal MockupFiles? Files { get; set; }

	/// <summary>
	/// The libraries whose rules reach the drawing, the libraries a library uses before it, each once: the default
	/// libraries and then those of <see cref="Uses"/>.
	/// </summary>
	internal List<MockupFile> Libraries { get; init; } = [];

	/// <summary>The components of <see cref="Libraries"/> a use in the source names, by name, after the later library wins.</summary>
	internal Dictionary<string, MockupComponent> Visible { get; init; } = new(StringComparer.Ordinal);

	/// <summary>The warnings of a name two libraries define, which a render gives with its picture.</summary>
	internal List<MermaidDiagnostic> Shadowed { get; init; } = [];

	/// <summary>The components of <see cref="Libraries"/> the drawn tree holds a use of, whose rules the cascade adds.</summary>
	internal HashSet<MockupComponent> Drawing { get; init; } = [];

	public double CanvasWidth { get; set; } = DefaultCanvasWidth;

	public double? CanvasHeight { get; set; }

	/// <summary>
	/// What the animation id of a box of <paramref name="state"/> starts with: nothing in the default state, and else its
	/// frame's id and <c>/</c>, such as <c>state:dialog/confirm</c>. Neither an id nor a tag holds a <c>/</c>.
	/// </summary>
	public string PrefixOf(MockupState? state) =>
		state is null || States.Count == 0 || ReferenceEquals(States[0], state) ? "" : state.FrameId + "/";
}

/// <summary>A state of the screen: its name as written, and the class the canvas has in it, <c>state-</c> and <see cref="Slug"/>.</summary>
internal sealed class MockupState(string name, string slug)
{
	public string Name { get; } = name;

	public string Slug { get; } = slug;

	public string Class => "state-" + Slug;

	/// <summary>The animation id of the state's frame, its canvas's own drawing, such as <c>state:dialog</c>.</summary>
	public string FrameId => "state:" + Slug;

	/// <summary>The name in lower case with each run of characters that are not letters or digits as one <c>-</c>.</summary>
	public static string SlugOf(string name)
	{
		var slug = new System.Text.StringBuilder();
		foreach (var c in name.Trim())
		{
			if (char.IsLetterOrDigit(c))
			{
				slug.Append(char.ToLowerInvariant(c));
			}
			else if (slug.Length > 0 && slug[^1] != '-')
			{
				slug.Append('-');
			}
		}

		return slug.ToString().TrimEnd('-');
	}
}

/// <summary>A name the source writes in a list, such as a library of <c>use</c>, with its place.</summary>
internal readonly struct MockupNamed(string name, int line, int column)
{
	public string Name { get; } = name;

	public int Line { get; } = line;

	public int Column { get; } = column;
}

/// <summary>One element of the tree, with the place of its key in the source.</summary>
internal sealed class MockupElement
{
	public required string Tag { get; init; }

	/// <summary>The name of the library whose component's body holds the element, or <c>null</c> for the source.</summary>
	public string? File { get; init; }

	public string? Id { get; set; }

	public List<string> Classes { get; init; } = [];

	public string? Text { get; set; }

	/// <summary>The element's text as runs, when a line of it holds a bold word, a link or code, or <c>null</c>.</summary>
	public List<MockupRun>? Runs { get; set; }

	public List<MockupElement> Children { get; init; } = [];

	/// <summary>The declarations of the element's <c>style</c> attribute.</summary>
	public List<MockupDeclaration> Style { get; init; } = [];

	/// <summary>The text of the <c>style</c> attribute as written.</summary>
	public string? StyleText { get; set; }

	/// <summary>The slugs of the states <c>in</c> names, the only ones the element is drawn in, or <c>null</c> for every state.</summary>
	public List<string>? In { get; set; }

	/// <summary>The name of the set <c>each</c> draws the element for, once for each row, or <c>null</c>.</summary>
	public string? Each { get; set; }

	/// <summary>The field <c>if</c> names as written, with a <c>!</c> before it for the opposite, or <c>null</c>.</summary>
	public string? If { get; set; }

	/// <summary>
	/// The attributes whose value holds a <c>$</c>, as written, which are read for each row when a repeat draws the
	/// element, because their value is known only then. Each is left out of the property it sets. <c>null</c> for none.
	/// </summary>
	public List<MockupRawAttribute>? Raw { get; set; }

	internal YamlSpan EachAt { get; set; }

	internal YamlSpan IfAt { get; set; }

	/// <summary>
	/// On a <c>slot</c> of a component's body, the slot's name, empty for the default slot. On a child of a use, the slot
	/// <c>slot</c> sends it to. <c>null</c> otherwise.
	/// </summary>
	public string? Slot { get; set; }

	internal YamlSpan SlotAt { get; set; }

	/// <summary>
	/// On a drawn element, the components a use of which drew it as its root, the innermost first, whose rules reach it
	/// and what is under it. A source's component and a library's of the same name are two. <c>null</c> for none.
	/// </summary>
	public List<MockupComponent>? Components { get; set; }

	/// <summary>The props a use of a component gives, each as written, in the order the source writes them. <c>null</c> for none.</summary>
	public List<MockupRawAttribute>? Props { get; set; }

	/// <summary>Whether the element is a use of a component, whose tag is the component's name.</summary>
	public bool IsUse => MockupComponent.IsName(Tag);

	/// <summary>A cell's <c>colspan</c> as written, or <c>null</c> for one column.</summary>
	public int? ColumnSpan { get; set; }

	/// <summary>The text a control shows, its <c>value</c>.</summary>
	public string? Value { get; set; }

	/// <summary>The text a control shows dimmed when it has no value.</summary>
	public string? Placeholder { get; set; }

	/// <summary>An input's <c>type</c> as written, one of <see cref="InputTypes"/>, or <c>null</c> for <c>text</c>.</summary>
	public string? Type { get; set; }

	/// <summary>The types an input takes. Every type but <c>checkbox</c> and <c>radio</c> is drawn as a text field.</summary>
	public static readonly string[] InputTypes = BuildInputTypes();

	private static string[] BuildInputTypes() => ["text", "password", "email", "search", "url", "tel", "number", "date", "checkbox", "radio"];

	public static bool IsInputType(string type) => Array.IndexOf(InputTypes, type) >= 0;

	/// <summary>Whether a check box or a radio is on.</summary>
	public bool Checked { get; set; }

	/// <summary>Whether an option is the one its select shows.</summary>
	public bool Selected { get; set; }

	/// <summary>A progress bar's <c>max</c> as written, a number above 0, or <c>null</c> for 1.</summary>
	public string? Max { get; set; }

	/// <summary>Whether a details shows what it holds, and whether a dialog is drawn.</summary>
	public bool Open { get; set; }

	/// <summary>An icon's name, as the host's icon provider knows it.</summary>
	public string? Name { get; set; }

	/// <summary>The words an img's placeholder shows.</summary>
	public string? Alt { get; set; }

	/// <summary>Where an <c>a</c> links to. It is kept and written back, and draws nothing.</summary>
	public string? Href { get; set; }

	/// <summary>Whether the element is an input of type <c>checkbox</c> or <c>radio</c>.</summary>
	public bool IsToggle => Tag == "input" && Type is "checkbox" or "radio";

	/// <summary>
	/// Whether the element draws a part of its own inside its box and holds no text: a control, a progress bar, an img,
	/// an icon or an hr. A select holds its options, and the others hold nothing.
	/// </summary>
	public bool DrawsPart => Tag is "input" or "select" or "textarea" or "progress" or "img" or "icon" or "hr";

	/// <summary>Whether a control shows a value, its own or a select's option, and not its placeholder.</summary>
	public bool ShowsValue => !string.IsNullOrEmpty(Value) || (Tag == "select" && Children.Count > 0);

	/// <summary>Whether the element holds neither text nor children.</summary>
	public bool HoldsNothing => DrawsPart && Tag != "select";

	/// <summary>The part of a progress bar that is filled, its value over its max between 0 and 1, or 0 without a value.</summary>
	public double Filled
	{
		get
		{
			if (!TryNumber(Value, out var value))
			{
				return 0;
			}

			var max = TryNumber(Max, out var written) ? written : 1;
			return Math.Clamp(value / max, 0, 1);
		}
	}

	/// <summary>A number as a progress bar's <c>value</c> and <c>max</c> take it: digits with at most one decimal point.</summary>
	public static bool TryNumber(string? text, out double number)
	{
		number = 0;
		return text is { Length: > 0 }
			&& double.TryParse(text, System.Globalization.NumberStyles.AllowDecimalPoint, System.Globalization.CultureInfo.InvariantCulture, out number)
			&& double.IsFinite(number);
	}

	public int Line { get; init; }

	public int Column { get; init; }
}

/// <summary>An attribute whose value holds a <c>$</c>, kept as written with the places of its key and its value.</summary>
internal sealed class MockupRawAttribute(string name, string text)
{
	public string Name { get; } = name;

	public string Text { get; } = text;

	internal YamlSpan KeyAt { get; init; }

	internal YamlSpan ValueAt { get; init; }

	/// <summary>Whether the attribute is of the html form, whose <c>in</c> holds names separated by spaces.</summary>
	internal bool Html { get; init; }
}

/// <summary>A component of <c>components</c>: its props, its slots and its root, which each use draws.</summary>
internal sealed class MockupComponent(string name)
{
	public string Name { get; } = name;

	/// <summary>The name of the library that defines it, or <c>null</c> for a component of the source.</summary>
	public string? File { get; init; }

	/// <summary>The props in the order the source writes them.</summary>
	public List<MockupProp> Props { get; init; } = [];

	/// <summary>The names of the slots of its body, in the order they come, with the default slot as the empty name.</summary>
	public List<string> Slots { get; init; } = [];

	/// <summary>The one element of <c>body</c>, or <c>null</c> when the body was refused.</summary>
	public MockupElement? Root { get; set; }

	/// <summary>The rules of its own <c>style</c>, which reach only the root of each use and what is under it.</summary>
	public List<MockupRule> Rules { get; init; } = [];

	/// <summary>The text of its <c>style</c> as written, which <see cref="Rules"/> were read from, or <c>null</c> without one.</summary>
	public string? StyleText { get; set; }

	public int Line { get; init; }

	public int Column { get; init; }

	/// <summary>Whether a key's tag names a component: it starts with a capital letter or holds a hyphen, which no tag does.</summary>
	public static bool IsName(string tag) => tag.Length > 0 && (char.IsAsciiLetterUpper(tag[0]) || tag.Contains('-', StringComparison.Ordinal));

	/// <summary>The prop of that name, or <c>null</c>.</summary>
	public MockupProp? PropNamed(string name)
	{
		foreach (var prop in Props)
		{
			if (prop.Name == name)
			{
				return prop;
			}
		}

		return null;
	}
}

/// <summary>A prop of a component, with its default, or <c>null</c> for a prop each use must give.</summary>
internal sealed class MockupProp(string name, string? @default)
{
	public string Name { get; } = name;

	public string? Default { get; } = @default;
}

/// <summary>
/// A named set of <c>data</c>: its rows in order, one record that <c>$set.field</c> reads, or a number of rows STM makes
/// up.
/// </summary>
internal sealed class MockupDataSet(string name)
{
	public string Name { get; } = name;

	public List<MockupRow> Rows { get; init; } = [];

	/// <summary>The record of a set written as a mapping, or <c>null</c> for a set of rows.</summary>
	public MockupRow? Record { get; set; }

	/// <summary>The number of rows of a set written as a number, which STM makes up, or <c>null</c>.</summary>
	public int? Count { get; set; }
}

/// <summary>
/// A row of a set: its fields in the order the source writes them, each a text or <c>null</c> for nothing. A row STM
/// makes up has no fields written and every field: its <c>id</c> is its <see cref="Number"/>, and any other field a
/// value of the field's kind.
/// </summary>
internal sealed class MockupRow
{
	public List<string> Fields { get; init; } = [];

	public List<string?> Values { get; init; } = [];

	/// <summary>The row's place in its set, from 1, which is the number of its made-up person.</summary>
	public int Number { get; init; } = 1;

	/// <summary>The seed of a row STM makes up, or <c>null</c> for a row the source or the host writes.</summary>
	public int? Seed { get; init; }

	/// <summary>Whether the row has <paramref name="field"/>, with its value.</summary>
	public bool TryGet(ReadOnlySpan<char> field, out string? value)
	{
		if (Seed is { } seed)
		{
			value = field.SequenceEqual("id") ? Number.ToString(System.Globalization.CultureInfo.InvariantCulture) : MockupMadeUp.Field(field, Number, seed);
			return true;
		}

		for (var i = 0; i < Fields.Count; i++)
		{
			if (field.SequenceEqual(Fields[i]))
			{
				value = Values[i];
				return true;
			}
		}

		value = null;
		return false;
	}
}

/// <summary>
/// One run of a line of text: a text in the style of the element or the run that holds it, an inline element with its
/// own text or runs, or a <c>br</c>, which ends the line.
/// </summary>
internal sealed class MockupRun(string? text, MockupElement? element)
{
	public string? Text { get; } = text;

	public MockupElement? Element { get; } = element;

	/// <summary>The tags a run may have, but <c>br</c>, which is a line break and not a run of text.</summary>
	public static bool IsRunTag(string tag) =>
		tag is "span" or "strong" or "b" or "em" or "i" or "u" or "s" or "mark" or "a" or "small" or "code" or "kbd";

	/// <summary>Whether the run is a <c>br</c>, which ends its line.</summary>
	public bool IsBreak => Element?.Tag == "br";

	/// <summary>
	/// Whether one space joins two runs that follow each other, because YAML drops the spaces at either end of a plain
	/// scalar: not before a run that starts with <c>.</c>, <c>,</c>, <c>;</c>, <c>:</c>, <c>!</c>, <c>?</c> or <c>)</c>,
	/// and not after one that ends with <c>(</c>.
	/// </summary>
	public static bool Spaced(MockupRun previous, MockupRun next) =>
		Last(previous) != '(' && First(next) is not ('.' or ',' or ';' or ':' or '!' or '?' or ')');

	/// <summary>The first character of a run's text that is not white space, or <c>'\0'</c> for a run with none.</summary>
	public static char First(MockupRun run)
	{
		if (run.Element is not { } element)
		{
			var text = (run.Text ?? "").AsSpan().TrimStart();
			return text.IsEmpty ? '\0' : text[0];
		}

		if (element.Runs is { } runs)
		{
			foreach (var inner in runs)
			{
				if (First(inner) is not '\0' and var first)
				{
					return first;
				}
			}

			return '\0';
		}

		return First(new MockupRun(element.Text, null));
	}

	/// <summary>The last character of a run's text that is not white space, or <c>'\0'</c> for a run with none.</summary>
	public static char Last(MockupRun run)
	{
		if (run.Element is not { } element)
		{
			var text = (run.Text ?? "").AsSpan().TrimEnd();
			return text.IsEmpty ? '\0' : text[^1];
		}

		if (element.Runs is { } runs)
		{
			for (var i = runs.Count - 1; i >= 0; i--)
			{
				if (Last(runs[i]) is not '\0' and var last)
				{
					return last;
				}
			}

			return '\0';
		}

		return Last(new MockupRun(element.Text, null));
	}
}

/// <summary>
/// One <c>property: value</c> of a rule or of a <c>style</c> attribute, as written, with its place in the source and
/// the length of its text there.
/// </summary>
internal sealed record MockupDeclaration(string Property, string Value, int Line, int Column, int Length = 0)
{
	/// <summary>The name of the preset or library the declaration is in, or <c>null</c> for the source.</summary>
	public string? File { get; init; }

	/// <summary>The declaration in the preset or library <paramref name="file"/>.</summary>
	public MockupDeclaration In(string file) => new(Property, Value, Line, Column, Length) { File = file };
}

/// <summary>One rule of a stylesheet: its selectors and its declarations.</summary>
internal sealed class MockupRule
{
	public List<MockupSelector> Selectors { get; init; } = [];

	public List<MockupDeclaration> Declarations { get; init; } = [];

	public int Line { get; init; }

	public int Column { get; init; }
}

/// <summary>
/// Where a text that was a YAML scalar starts in the source, so a problem inside it has a line and a column. A block
/// scalar's lines each start at <see cref="Indent"/>.
/// </summary>
internal readonly struct MockupTextPlace(int line, int column, int indent)
{
	public int Line { get; } = line;

	public int Column { get; } = column;

	public int Indent { get; } = indent;

	public (int Line, int Column) At(ReadOnlySpan<char> text, int offset)
	{
		var lines = 0;
		var lineStart = 0;
		for (var i = 0; i < offset && i < text.Length; i++)
		{
			if (text[i] == '\n')
			{
				lines++;
				lineStart = i + 1;
			}
		}

		return lines == 0 ? (Line, Column + offset) : (Line + lines, Indent + 1 + offset - lineStart);
	}
}
