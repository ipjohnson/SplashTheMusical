using System.Text;

namespace SplashTheMusical.Mockups;

/// <summary>
/// The format of a mockup on one page, which <c>stm mockup --reference</c> prints for an agent. Its keys, tags,
/// attributes, selectors, properties, classes and custom properties are the tables the parser and the presets read, so
/// it names what the parser takes and nothing else.
/// </summary>
internal static class MockupReference
{
	/// <summary>The widest a line of the page is.</summary>
	internal const int Width = 118;

	/// <summary>The worked example of an icon beside a label, a whole source.</summary>
	internal const string Example = """
		mockup
		body:
		  - .toolbar:
		      - h3: Plans
		      - .spacer:
		      - .row.search:
		          - icon: material-symbols:search
		          - span.muted: Search plans
		      - button.primary:
		          - icon: material-symbols:add
		          - span: New
		style: |
		  .search { width: 220px; height: 32px; padding: 0 8px; gap: 6px; border: 1px solid var(--border) }
		  button { gap: 4px }
		canvas: { width: 480 }
		""";

	/// <summary>The defaults a table of properties does not show. A test holds each number to the cascade.</summary>
	internal const string Defaults = """
		Text      14px with a line-height of 1.4 in wireframe and 1.5 in clean, and 16px with line-height normal in none.
		          h1 28px, h2 22px, h3 17px, h4 15px, h5 14px and h6 12px, all bold, with a line-height of 1.25 in
		          wireframe and 1.3 in clean. small is 12px. strong and th are bold, and em is italic.
		Colour    Text is var(--text) on the canvas's var(--bg). a is var(--accent) and underlined, .muted var(--muted).
		Wrapping  A box in a column is stretched across it, and a text wraps at its box's width. An item of a row is as
		          wide as its content, and shrinks to its longest word before the row overflows. white-space: nowrap
		          keeps a text on one line, as a button's is in wireframe and clean, and white-space: pre keeps its spaces.
		Ellipsis  Needs text-overflow: ellipsis, overflow: hidden and white-space: nowrap, all on the element that holds
		          the text, and a box narrower than the text: a width, a max-width, flex: 1 in a row, or a column.
		Controls  input and select are 200 x 32px, textarea 300 x 80px, a checkbox or a radio 16 x 16px, and img
		          160 x 120px. Neither a value nor an alt sizes one. A width, or flex: 1 in a row, changes it.
		Icons     20 x 20px with flex: none, in the text's colour. width and height size one, and font-size does not.
		Buttons   A row that centres its content, with a padding of 6px 12px in wireframe and 8px 14px in clean.
		Lists     ul and ol have a padding-left of 24px, where the markers stand: disc for ul and decimal for ol.
		Absolute  position: absolute places a box against the padding box of its nearest ancestor that is not static,
		          or the canvas, and it takes no space. Without offsets it stands where its parent's alignment puts it.
		""";

	public static string Text { get; } = Build();

	private static string Build()
	{
		var page = new StringBuilder();
		Lines(page, "", """
			mockup: the .mockup format on one page

			A mockup is a picture of a screen: a tree of HTML-like elements in YAML, styled with a subset of CSS. This page
			names everything the format takes, and anything else is an error. 'stm render plans.mockup -o plans.svg' draws
			a file, and 'stm mockup --check plans.mockup' prints each problem with its line, its column and what to write.
			""");

		Heading(page, "FILE  after an optional front matter between '---' lines, such as 'title: Plans'");
		Row(page, "mockup", 32, "The keyword, alone on its line. The body under it is one YAML mapping");
		foreach (var (_, example, holds) in MockupParser.BodyKeyTable)
		{
			var lines = example.Split('\n');
			Row(page, lines[0], 32, holds);
			for (var i = 1; i < lines.Length; i++)
			{
				Row(page, lines[i], 32, "");
			}
		}

		Heading(page, "ELEMENTS");
		Lines(page, "  ", """
			An element is a list item with one key: a tag, at most one #id, then any number of .class, as div#main.card.
			A key that starts with '.' is a div, as '.card'. An id names one element.
			""");
		Row(page, "- p: Ship the editor", 32, "A scalar is its text");
		Row(page, "- div.card:", 32, "A list is its children");
		Row(page, "    - h3: Draft", 32, "");
		Row(page, "- input: { placeholder: Name }", 32, "A mapping is its attributes");
		Row(page, "- hr:", 32, "Nothing is an empty element");
		Lines(page, "  ", """
			An element has text or children, never both. A text is shown as written, so 1.50 stays 1.50. Quote a text
			that has ': ' or ' #' in it, ends in ':', or starts with [ ] { } , * & ! | > % @ ` '- ' '? ' or a quote.
			""");

		Heading(page, "HTML  'html: |' with the tree as HTML under it, in place of body");
		Lines(page, "  ", """
			The tags, attributes and CSS are those of this page. id and class are attributes, and checked, selected or open
			alone is true. in="List in-review" names states by name or slug. <style> joins style. Text beside inline tags is
			runs, and beside boxes a span. A textarea's text is its value. A use keeps its case, as <PlanCard title="Ship">,
			and its text is the prop text. End tags HTML lets an author leave out may be left out. No script or template.
			""");

		Heading(page, "TAGS");
		foreach (var (tags, what) in MockupParser.TagGroups)
		{
			Row(page, string.Join(" ", tags), 26, what);
		}

		Heading(page, "ATTRIBUTES  as '- input: { type: checkbox, checked: true }'");
		foreach (var (name, on, what) in MockupParser.AttributeTable)
		{
			Row(page, name.PadRight(13) + (on.Length == 0 ? "any" : string.Join(", ", on)), 40, what);
		}

		Heading(page, "SELECTORS");
		foreach (var (form, example) in MockupSelector.Forms)
		{
			Row(page, example, 34, form);
		}

		Lines(page, "  ", """
			A rule is selectors and declarations in braces, with /* comments */. The cascade and specificity are CSS's,
			and the source's rules come after the preset's. There is no *, +, ~, @media or !important.
			""");

		Heading(page, "PROPERTIES");
		Lines(page, "  ", """
			Every box is a flex column, sized by its border box, and margins do not collapse. <length> is 0 or a number
			of px, em or rem, and 1rem is 14px in wireframe and clean. <%> is a percentage. <n> is a number.
			<color> is hex, rgb(), rgba(), a CSS colour name, transparent or currentColor. <style> is solid, dashed,
			dotted or none. {1,4} is one to four of the value before it. <any> is any value. A value may be var(--name).
			A blur is dropped, an inset shadow is not drawn, and only the first of several shadows is. Each value drawn as near
			as the subset can, and each property not drawn, comes with the warning Approximated.
			""");
		var group = "";
		var entries = new List<string>();
		foreach (var (name, names, values, note) in MockupProperties.Table)
		{
			if (name != group && entries.Count > 0)
			{
				Pack(page, group, entries);
				entries.Clear();
			}

			group = name;
			entries.Add($"{string.Join(", ", names)}: {values}{(note.Length == 0 ? "" : $" ({note})")}");
		}

		Pack(page, group, entries);

		Heading(page, "DEFAULTS");
		Lines(page, "  ", Defaults);

		Heading(page, "PRESET CLASSES  wireframe and clean give these, and none gives none of them");
		foreach (var (classes, are) in MockupPresets.ClassGroups)
		{
			var names = new string[classes.Length];
			for (var i = 0; i < classes.Length; i++)
			{
				names[i] = "." + classes[i];
			}

			page.Append("  ").Append(string.Join(" ", names)).Append(": ").Append(are).Append('\n');
		}

		Heading(page, "COLOURS  the preset and the look give the canvas these, in light or dark");
		var reads = new List<string>();
		foreach (var variable in MockupPresets.VariableNames())
		{
			reads.Add($"var({variable})");
		}

		Wrap(page, "  ", reads, " ", "  ");
		Lines(page, "  ", """
			A rule may set its own, as ':root { --brand: #6750a4 }', and read it as var(--brand) or var(--brand, #333).
			""");

		Heading(page, "STATES, DATA AND COMPONENTS");
		Lines(page, "  ", """
			'states: [Empty, List]' names the screen's states, and each puts its class on the canvas: Empty gives
			.state-empty, so '.state-empty table { display: none }' hides the table in it. 'in: List' on an element draws
			it only in List. stm render draws every state in a row, each with its name under it.
			'data' holds rows, a record as 'user: { name: Alex }', or a number of rows made up, each with an id. 'each: plans'
			draws an element for each row, and $name in its text or any attribute, as 'class: $status', is its value, $user.name
			a record's. ${name} is $name before a letter, $$ is $. 'if: late' draws it when late is set, 'if: "!late"' when not.
			'components' names parts, each with props, as 'title:', which a use must give, or 'tone: info', and a body of one
			element. In it $title reads a prop, 'if: title' tests one, '- slot:' takes a use's children, and '- slot: actions'
			those with 'slot: actions'. A body has no each and no id. A name starts with a capital or holds a '-', as PlanCard:
			'- PlanCard.wide: { title: Ship }' uses it with the class wide on its root, and class, style and in go there too.
			The components below are built in with no use, and a component of the same name replaces one.
			""");

		Heading(page, "BUILT-IN COMPONENTS  name* is a prop a use must give, and name=x one whose default is x and not empty");
		Lines(page, "  ", """
			Each takes its props, its slots and the default slot, children, then the classes a use gives it, as
			'- Button.filled: { icon: add, text: New plan }'. An icon with no prefix is Material Symbols', as add.
			""");
		foreach (var component in MockupFiles.Own.Library(MockupStandard.Name)!.File.Components)
		{
			Component(page, component);
		}

		Heading(page, "EXAMPLE  an icon beside a label");
		Lines(page, "  ", Example);
		Lines(page, "  ", """
			.row lines the icon and its label up and centres them. An icon's name is its pack's prefix and its own: stm
			carries Material Symbols, as material-symbols:search, and Font Awesome, as fa:house. A host gives its own.
			""");
		return page.ToString();
	}

	/// <summary>A built-in component on lines from the page's column 25: its props, its slots and its classes.</summary>
	private static void Component(StringBuilder page, MockupComponent component)
	{
		var words = new List<string>();
		var parts = new List<string>();
		foreach (var prop in component.Props)
		{
			parts.Add(prop.Default is null ? prop.Name + "*" : prop.Default.Length == 0 ? prop.Name : $"{prop.Name}={prop.Default}");
		}

		foreach (var slot in component.Slots)
		{
			parts.Add(slot.Length == 0 ? "children" : "slot " + slot);
		}

		for (var i = 0; i < parts.Count; i++)
		{
			words.AddRange((i < parts.Count - 1 ? parts[i] + "," : parts[i]).Split(' '));
		}

		foreach (var (name, classes) in MockupStandard.UseClasses)
		{
			if (name != component.Name)
			{
				continue;
			}

			if (words.Count > 0 && classes.Length > 0)
			{
				words[^1] += ";";
			}

			foreach (var value in classes)
			{
				words.Add("." + value);
			}
		}

		Wrap(page, "  " + component.Name.PadRight(23), words, " ", new string(' ', 25));
	}

	internal static void Heading(StringBuilder page, string title) => page.Append('\n').Append(title).Append('\n');

	/// <summary>Each line of <paramref name="text"/> after <paramref name="indent"/>.</summary>
	internal static void Lines(StringBuilder page, string indent, string text)
	{
		foreach (var line in text.Replace("\r\n", "\n", StringComparison.Ordinal).TrimEnd('\n').Split('\n'))
		{
			if (line.Length > 0)
			{
				page.Append(indent);
			}

			page.Append(line).Append('\n');
		}
	}

	/// <summary><paramref name="left"/> indented by two, and <paramref name="right"/> from <paramref name="column"/>, or two spaces after a longer left.</summary>
	internal static void Row(StringBuilder page, string left, int column, string right)
	{
		page.Append("  ").Append(left);
		if (right.Length > 0)
		{
			page.Append(' ', Math.Max(2, column - 2 - left.Length)).Append(right);
		}

		page.Append('\n');
	}

	/// <summary>A group of properties: its name, then its entries separated by <c>; </c> in lines no wider than the page.</summary>
	private static void Pack(StringBuilder page, string group, List<string> entries)
	{
		var items = new List<string>();
		for (var i = 0; i < entries.Count; i++)
		{
			items.Add(i < entries.Count - 1 ? entries[i] + ";" : entries[i]);
		}

		Wrap(page, "  " + group.PadRight(16), items, " ", new string(' ', 18));
	}

	/// <summary><paramref name="first"/>, then the items separated by <paramref name="separator"/>, wrapped at the page's width.</summary>
	private static void Wrap(StringBuilder page, string first, List<string> items, string separator, string indent)
	{
		var line = new StringBuilder(first);
		var empty = true;
		foreach (var item in items)
		{
			var gap = empty && first.EndsWith(' ') ? "" : separator;
			if (!empty && line.Length + gap.Length + item.Length > Width)
			{
				page.Append(line).Append('\n');
				line.Clear().Append(indent);
				gap = "";
			}

			line.Append(gap).Append(item);
			empty = false;
		}

		page.Append(line).Append('\n');
	}
}
