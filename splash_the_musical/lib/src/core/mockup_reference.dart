// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class MockupReference {
	static const int Width = 118;
	static const String Example = "mockup\nbody:\n  - .toolbar:\n      - h3: Plans\n      - .spacer:\n      - .row.search:\n          - icon: material-symbols:search\n          - span.muted: Search plans\n      - button.primary:\n          - icon: material-symbols:add\n          - span: New\nstyle: |\n  .search { width: 220px; height: 32px; padding: 0 8px; gap: 6px; border: 1px solid var(--border) }\n  button { gap: 4px }\ncanvas: { width: 480 }";
	static const String Defaults = "Text      14px with a line-height of 1.4 in wireframe and 1.5 in clean, and 16px with line-height normal in none.\n          h1 28px, h2 22px, h3 17px, h4 15px, h5 14px and h6 12px, all bold, with a line-height of 1.25 in\n          wireframe and 1.3 in clean. small is 12px. strong and th are bold, and em is italic.\nColour    Text is var(--text) on the canvas's var(--bg). a is var(--accent) and underlined, .muted var(--muted).\nWrapping  A box in a column is stretched across it, and a text wraps at its box's width. An item of a row is as\n          wide as its content, and shrinks to its longest word before the row overflows. white-space: nowrap\n          keeps a text on one line, as a button's is in wireframe and clean, and white-space: pre keeps its spaces.\nEllipsis  Needs text-overflow: ellipsis, overflow: hidden and white-space: nowrap, all on the element that holds\n          the text, and a box narrower than the text: a width, a max-width, flex: 1 in a row, or a column.\nControls  input and select are 200 x 32px, textarea 300 x 80px, a checkbox or a radio 16 x 16px, and img\n          160 x 120px. Neither a value nor an alt sizes one. A width, or flex: 1 in a row, changes it.\nIcons     20 x 20px with flex: none, in the text's colour. width and height size one, and font-size does not.\nButtons   A row that centres its content, with a padding of 6px 12px in wireframe and 8px 14px in clean.\nLists     ul and ol have a padding-left of 24px, where the markers stand: disc for ul and decimal for ol.\nAbsolute  position: absolute places a box against the padding box of its nearest ancestor that is not static,\n          or the canvas, and it takes no space. Without offsets it stands where its parent's alignment puts it.";
	static final String text = MockupReference.build();

	static String build() {
		StringBuffer page = StringBuffer();
		MockupReference.lines(page, "", "mockup: the .mockup format on one page\n\nA mockup is a picture of a screen: a tree of HTML-like elements in YAML, styled with a subset of CSS. This page\nnames everything the format takes, and anything else is an error. 'stm render plans.mockup -o plans.svg' draws\na file, and 'stm mockup --check plans.mockup' prints each problem with its line, its column and what to write.");
		MockupReference.heading(page, "FILE  after an optional front matter between '---' lines, such as 'title: Plans'");
		MockupReference.row(page, "mockup", 32, "The keyword, alone on its line. The body under it is one YAML mapping");
		List<(String, String, String)?> t19852_l = MockupParser.BodyKeyTable;
		int t19853_n = t19852_l.length;
		for (int t19854_i = 0; t19854_i < t19853_n; t19854_i++) {
			(String, String, String) t19855_e = t19852_l[t19854_i]!;
			String example = t19855_e.$2;
			String holds = t19855_e.$3;
			{
				List<String?> lines = example!.split(String.fromCharCode(10));
				MockupReference.row(page, lines[0]!, 32, holds!);
				for (int i = 1; i < lines.length; i++) {
					MockupReference.row(page, lines[i]!, 32, "");
				}
			}
		}
		MockupReference.heading(page, "ELEMENTS");
		MockupReference.lines(page, "  ", "An element is a list item with one key: a tag, at most one #id, then any number of .class, as div#main.card.\nA key that starts with '.' is a div, as '.card'. An id names one element.");
		MockupReference.row(page, "- p: Ship the editor", 32, "A scalar is its text");
		MockupReference.row(page, "- div.card:", 32, "A list is its children");
		MockupReference.row(page, "    - h3: Draft", 32, "");
		MockupReference.row(page, "- input: { placeholder: Name }", 32, "A mapping is its attributes");
		MockupReference.row(page, "- hr:", 32, "Nothing is an empty element");
		MockupReference.lines(page, "  ", "An element has text or children, never both. A text is shown as written, so 1.50 stays 1.50. Quote a text\nthat has ': ' or ' #' in it, ends in ':', or starts with [ ] { } , * & ! | > % @ ` '- ' '? ' or a quote.");
		MockupReference.heading(page, "TAGS");
		List<(List<String?>, String)?> t19856_l = MockupParser.TagGroups;
		int t19857_n = t19856_l.length;
		for (int t19858_i = 0; t19858_i < t19857_n; t19858_i++) {
			(List<String?>, String) t19859_e = t19856_l[t19858_i]!;
			List<String?> tags = t19859_e.$1;
			String what = t19859_e.$2;
			{
				MockupReference.row(page, StringJoin.joinStringStringArray(" ", tags!), 26, what!);
			}
		}
		MockupReference.heading(page, "ATTRIBUTES  as '- input: { type: checkbox, checked: true }'");
		List<(String, List<String?>, String)?> t19860_l = MockupParser.AttributeTable;
		int t19861_n = t19860_l.length;
		for (int t19862_i = 0; t19862_i < t19861_n; t19862_i++) {
			(String, List<String?>, String) t19863_e = t19860_l[t19862_i]!;
			String name = t19863_e.$1;
			List<String?> on = t19863_e.$2;
			String what = t19863_e.$3;
			{
				MockupReference.row(page, "${StringPad.padRightStringInt(name!, 13)}${(on!.length == 0) ? "any" : StringJoin.joinStringStringArray(", ", on!)}", 40, what!);
			}
		}
		MockupReference.heading(page, "SELECTORS");
		List<(String, String)?> t19864_l = MockupSelector.Forms;
		int t19865_n = t19864_l.length;
		for (int t19866_i = 0; t19866_i < t19865_n; t19866_i++) {
			(String, String) t19867_e = t19864_l[t19866_i]!;
			String form = t19867_e.$1;
			String example = t19867_e.$2;
			{
				MockupReference.row(page, example!, 34, form!);
			}
		}
		MockupReference.lines(page, "  ", "A rule is selectors and declarations in braces, with /* comments */. The cascade and specificity are CSS's,\nand the source's rules come after the preset's. There is no *, +, ~, @media or !important.");
		MockupReference.heading(page, "PROPERTIES");
		MockupReference.lines(page, "  ", "Every box is a flex column, sized by its border box, and margins do not collapse. <length> is 0 or a number\nof px, em or rem, and 1rem is 14px in wireframe and clean. <%> is a percentage. <n> is a number.\n<color> is hex, rgb(), rgba(), a CSS colour name, transparent or currentColor. <style> is solid, dashed,\ndotted or none. {1,4} is one to four of the value before it. <any> is any value. A value may be var(--name).\nA blur is dropped, an inset shadow is not drawn, and only the first of several shadows is. Each value drawn as near\nas the subset can, and each property not drawn, comes with the warning Approximated.");
		String group = "";
		List<String> entries = <String>[];
		List<(String, List<String?>, String, String)?> t19868_l = MockupProperties.Table;
		int t19869_n = t19868_l.length;
		for (int t19870_i = 0; t19870_i < t19869_n; t19870_i++) {
			(String, List<String?>, String, String) t19871_e = t19868_l[t19870_i]!;
			String name = t19871_e.$1;
			List<String?> names = t19871_e.$2;
			String values = t19871_e.$3;
			String note = t19871_e.$4;
			{
				if ((name! != group) && (entries.length > 0)) {
					MockupReference.pack(page, group, entries);
					entries.clear();
				}
				group = name!;
				entries.add("${StringJoin.joinStringStringArray(", ", names!)}: ${values!}${(note!.length == 0) ? "" : " (${note!})"}");
			}
		}
		MockupReference.pack(page, group, entries);
		MockupReference.heading(page, "DEFAULTS");
		MockupReference.lines(page, "  ", "Text      14px with a line-height of 1.4 in wireframe and 1.5 in clean, and 16px with line-height normal in none.\n          h1 28px, h2 22px, h3 17px, h4 15px, h5 14px and h6 12px, all bold, with a line-height of 1.25 in\n          wireframe and 1.3 in clean. small is 12px. strong and th are bold, and em is italic.\nColour    Text is var(--text) on the canvas's var(--bg). a is var(--accent) and underlined, .muted var(--muted).\nWrapping  A box in a column is stretched across it, and a text wraps at its box's width. An item of a row is as\n          wide as its content, and shrinks to its longest word before the row overflows. white-space: nowrap\n          keeps a text on one line, as a button's is in wireframe and clean, and white-space: pre keeps its spaces.\nEllipsis  Needs text-overflow: ellipsis, overflow: hidden and white-space: nowrap, all on the element that holds\n          the text, and a box narrower than the text: a width, a max-width, flex: 1 in a row, or a column.\nControls  input and select are 200 x 32px, textarea 300 x 80px, a checkbox or a radio 16 x 16px, and img\n          160 x 120px. Neither a value nor an alt sizes one. A width, or flex: 1 in a row, changes it.\nIcons     20 x 20px with flex: none, in the text's colour. width and height size one, and font-size does not.\nButtons   A row that centres its content, with a padding of 6px 12px in wireframe and 8px 14px in clean.\nLists     ul and ol have a padding-left of 24px, where the markers stand: disc for ul and decimal for ol.\nAbsolute  position: absolute places a box against the padding box of its nearest ancestor that is not static,\n          or the canvas, and it takes no space. Without offsets it stands where its parent's alignment puts it.");
		MockupReference.heading(page, "PRESET CLASSES  wireframe and clean give these, and none gives none of them");
		List<(List<String?>, String)?> t19872_l = MockupPresets.ClassGroups;
		int t19873_n = t19872_l.length;
		for (int t19874_i = 0; t19874_i < t19873_n; t19874_i++) {
			(List<String?>, String) t19875_e = t19872_l[t19874_i]!;
			List<String?> classes = t19875_e.$1;
			String are = t19875_e.$2;
			{
				List<String?> names = List<String?>.filled(classes!.length, null);
				for (int i = 0; i < classes!.length; i++) {
					names[i] = ".${classes![i]!}";
				}
				(((((((((page..write("  " ?? "")))..write(StringJoin.joinStringStringArray(" ", names) ?? "")))..write(": " ?? "")))..write(are! ?? "")))..writeCharCode(10));
			}
		}
		MockupReference.heading(page, "COLOURS  the preset and the look give the canvas these, in light or dark");
		List<String> reads = <String>[];
		List<String?> t19876_a = MockupPresets.variableNames();
		int t19877_o = 0;
		int t19878_n = t19876_a.length;
		for (int t19879_i = 0; t19879_i < t19878_n; t19879_i++) {
			String variable = t19876_a[t19877_o + t19879_i]!;
			{
				reads.add("var(${variable})");
			}
		}
		MockupReference.wrap(page, "  ", reads, " ", "  ");
		MockupReference.lines(page, "  ", "A rule may set its own, as ':root { --brand: #6750a4 }', and read it as var(--brand) or var(--brand, #333).");
		MockupReference.heading(page, "STATES, DATA AND COMPONENTS");
		MockupReference.lines(page, "  ", "'states: [Empty, List]' names the screen's states, and each puts its class on the canvas: Empty gives\n.state-empty, so '.state-empty table { display: none }' hides the table in it. 'in: List' on an element draws\nit only in List. stm render draws every state in a row, each with its name under it.\n'data' holds rows, a record as 'user: { name: Alex }', or a number of rows made up, each with an id. 'each: plans'\ndraws an element for each row, and \$name in its text or any attribute, as 'class: \$status', is its value, \$user.name\na record's. \${name} is \$name before a letter, \$\$ is \$. 'if: late' draws it when late is set, 'if: \"!late\"' when not.\n'components' names parts, each with props, as 'title:', which a use must give, or 'tone: info', and a body of one\nelement. In it \$title reads a prop, 'if: title' tests one, '- slot:' takes a use's children, and '- slot: actions'\nthose with 'slot: actions'. A body has no each and no id. A name starts with a capital or holds a '-', as PlanCard:\n'- PlanCard.wide: { title: Ship }' uses it with the class wide on its root, and class, style and in go there too.");
		MockupReference.heading(page, "EXAMPLE  an icon beside a label");
		MockupReference.lines(page, "  ", "mockup\nbody:\n  - .toolbar:\n      - h3: Plans\n      - .spacer:\n      - .row.search:\n          - icon: material-symbols:search\n          - span.muted: Search plans\n      - button.primary:\n          - icon: material-symbols:add\n          - span: New\nstyle: |\n  .search { width: 220px; height: 32px; padding: 0 8px; gap: 6px; border: 1px solid var(--border) }\n  button { gap: 4px }\ncanvas: { width: 480 }");
		MockupReference.lines(page, "  ", ".row lines the icon and its label up and centres them. An icon's name is its pack's prefix and its own: stm\ncarries Material Symbols, as material-symbols:search, and Font Awesome, as fa:house. A host gives its own.");
		return page.toString();
	}

	static void heading(StringBuffer page, String title) {
		((((page..writeCharCode(10))..write(title ?? "")))..writeCharCode(10));
	}

	static void lines(StringBuffer page, String indent, String text) {
		List<String?> t19880_a = StringTrim.trimEndStringChar(StringReplace.replaceStringStringString(text, "\r\n", "\n"), 10).split(String.fromCharCode(10));
		int t19881_o = 0;
		int t19882_n = t19880_a.length;
		for (int t19883_i = 0; t19883_i < t19882_n; t19883_i++) {
			String line = t19880_a[t19881_o + t19883_i]!;
			{
				if (line.length > 0) {
					(page..write(indent ?? ""));
				}
				(((page..write(line ?? "")))..writeCharCode(10));
			}
		}
	}

	static void row(StringBuffer page, String left, int column, String right) {
		(((page..write("  " ?? "")))..write(left ?? ""));
		if (right.length > 0) {
			(StringBuilderAppend.append(page, 32, math.max(2, (column - 2) - left.length))..write(right ?? ""));
		}
		(page..writeCharCode(10));
	}

	static void pack(StringBuffer page, String group, List<String> entries) {
		List<String> items = <String>[];
		for (int i = 0; i < entries.length; i++) {
			items.add((i < (entries.length - 1)) ? "${entries[i]};" : entries[i]);
		}
		MockupReference.wrap(page, "  ${StringPad.padRightStringInt(group, 16)}", items, " ", StringRepeat.repeat(32, 18));
	}

	static void wrap(StringBuffer page, String first, List<String> items, String separator, String indent) {
		StringBuffer line = StringBuffer(first ?? "");
		bool empty = true;
		List<String> t19884_l = items;
		int t19885_n = t19884_l.length;
		for (int t19886_i = 0; t19886_i < t19885_n; t19886_i++) {
			String item = t19884_l[t19886_i];
			{
				String gap = (empty && first.endsWith(String.fromCharCode(32))) ? "" : separator;
				if ((!empty) && (((line.length + gap.length) + item.length) > 118)) {
					(((page..write(line ?? "")))..writeCharCode(10));
					((line..clear())..write(indent ?? ""));
					gap = "";
				}
				(((line..write(gap ?? "")))..write(item ?? ""));
				empty = false;
			}
		}
		(((page..write(line ?? "")))..writeCharCode(10));
	}
}
