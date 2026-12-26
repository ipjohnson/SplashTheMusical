// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupParser {
	static final List<String?> UseAttributes = MockupParser.buildUseAttributes();
	static const String Auto = "auto";
	static const int MaxSeed = 1000000;
	static const String HtmlKey = "html";
	static final List<(String, String, String)?> BodyKeyTable = MockupParser.buildBodyKeyTable();
	static final List<String?> BodyKeys = MockupParser.buildBodyKeys();
	static final List<(List<String?>, String)?> TagGroups = MockupParser.buildTagGroups();
	static final List<String?> Tags = MockupParser.flatten(MockupParser.TagGroups);
	static final List<(String, List<String?>, String)?> AttributeTable = MockupParser.buildAttributeTable();
	static final List<String?> Attributes = MockupParser.buildAttributes();
	static final List<String?> ReadForEachRow = MockupParser.buildReadForEachRow();
	static const int MaxColumnSpan = 1000;
	late Uint16List source_a;
	int _source_o = 0;
	int _source_n = 0;
	late MockupParseContext _context;
	late YamlSpans _spans;
	late Set<String> _ids;
	late List<(MockupElement, List<(String, int, int)>, bool)> _ins;
	int _elements = 0;
	bool _failed = false;
	late List<(MockupDataSet, MockupRow)> _rows;
	Set<(String?, int, int)>? _onePerPlace = null;
	int _drawn = 0;
	MockupDocument? _document = null;
	late List<MockupElement> _ancestors;
	String? _prefix = null;
	MockupComponent? _reading = null;
	MockupUseScope? _scope = null;
	String? _fileName = null;
	MockupLibrary? _library = null;
	int _htmlIndent = 0;
	MockupFromHtml? _converter = null;
	static const String SelectText = "'select' holds no text. It shows its value, such as '- select: { value: Monthly }', or its options, such as '- select:' with '- option: Monthly' under it.";

	MockupParser.ofCharSpanMockupParseContext(Uint16List source_a, int source_o, int source_n, MockupParseContext context) {
		this._spans = YamlSpans(0);
		this._ids = <String>{};
		this._ins = <(MockupElement, List<(String, int, int)>, bool)>[];
		this._rows = <(MockupDataSet, MockupRow)>[];
		this._ancestors = <MockupElement>[];
		int t20340_o = source_o;
		int t20341_n = source_n;
		this.source_a = source_a;
		this._source_o = t20340_o;
		this._source_n = t20341_n;
		this._context = context;
		this._htmlIndent = -1;
	}

	MockupParser();

	MockupParser._copy(MockupParser other) {
		this.source_a = other.source_a;
		this._source_o = other._source_o;
		this._source_n = other._source_n;
		this._context = other._context;
		this._spans = other._spans;
		this._ids = other._ids;
		this._ins = other._ins;
		this._elements = other._elements;
		this._failed = other._failed;
		this._rows = other._rows;
		this._onePerPlace = other._onePerPlace;
		this._drawn = other._drawn;
		this._document = other._document;
		this._ancestors = other._ancestors;
		this._prefix = other._prefix;
		this._reading = other._reading;
		this._scope = other._scope;
		this._fileName = other._fileName;
		this._library = other._library;
		this._htmlIndent = other._htmlIndent;
		this._converter = other._converter;
	}

	MockupParser copy() {
		return MockupParser._copy(this);
	}

	static List<String?> buildUseAttributes() {
		return <String?>["class", "style", "in", "each", "if", "children", "slot"];
	}

	void readComponents(MermaidValue entry, YamlSpan span, MockupDocument document) {
		if (entry.kind == 0) {
			return;
		}
		if (entry.kind != 5) {
			this.failStringStringIntIntInt("InvalidValue", "'components' maps each component's name to its props and its body, such as 'components:' with '  Chip:' under it, and under that '    props: { text: Draft }' and '    body: [span.badge: \$text]'.", span.line, span.column, 0);
			return;
		}
		for (int i = 0; i < entry.entries.length; i++) {
			this._context.checkpoint.check(0, 0);
			(String, MermaidValue) pair = entry.entryAt(i);
			YamlSpan keySpan = this._spans.key(entry, i);
			String name = pair.$1;
			if ((!MockupComponent.isName(name)) || (!CssText.isIdentifier(chars(name), 0, name.length))) {
				this.failStringStringIntIntInt("InvalidValue", "'${name}' is not a component's name. A name starts with a capital letter, as PlanCard, or holds a hyphen, as plan-card, so that it is never a tag.", keySpan.line, keySpan.column, 0);
				continue;
			}
			MockupComponent component = MockupComponent(name);
			component.line = keySpan.line;
			component.column = keySpan.column;
			component.file = this._fileName;
			if (this.readComponent(component, pair.$2, this._spans.value(entry, i))) {
				document.components.add(component);
			}
		}
	}

	bool readComponent(MockupComponent component, MermaidValue definition, YamlSpan span) {
		if (definition.kind != 5) {
			this.failStringStringIntIntInt("InvalidValue", "The component ${component.name} is a mapping of its props and its body, such as 'props: { text: Draft }' and 'body: [span.badge: \$text]' under '${component.name}:'.", span.line, span.column, 0);
			return false;
		}
		bool hasBody = false;
		for (int i = 0; i < definition.entries.length; i++) {
			(String, MermaidValue) pair = definition.entryAt(i);
			YamlSpan keySpan = this._spans.key(definition, i);
			YamlSpan valueSpan = this._spans.value(definition, i);
			String t20039_s = pair.$1;
			if (t20039_s == "props") {
				this.readProps(component, pair.$2, valueSpan);
			} else if (t20039_s == "body") {
				hasBody = true;
				this.readComponentBody(component, pair.$2, valueSpan);
			} else if (t20039_s == "style") {
				String? css = null;
				if ((css = this.text(pair.$2, "style", valueSpan)) != null) {
					component.styleText = css!;
					MockupCssReader.readRules(chars(css!), 0, css!.length, this.textPlace(valueSpan), component.rules, this._context.add, component.name);
				}
			} else {
				this.failStringStringIntIntInt("UnknownKey", "'${pair.$1}' is not a key of a component. The keys are props, style and body.", keySpan.line, keySpan.column, 0);
			}
		}
		if (!hasBody) {
			this.failStringStringIntIntInt("InvalidElement", "The component ${component.name} needs a 'body' of one element, its root, such as 'body:' with '  - .card: \$title' under it.", component.line, component.column, 0);
		}
		return true;
	}

	void readProps(MockupComponent component, MermaidValue props, YamlSpan span) {
		if (props.kind == 0) {
			return;
		}
		if (props.kind != 5) {
			this.failStringStringIntIntInt("InvalidValue", "'props' maps each prop to its default, such as 'props:' with '  title:' and '  status: info' under it. A prop with no default is one each use gives.", span.line, span.column, 0);
			return;
		}
		for (int i = 0; i < props.entries.length; i++) {
			(String, MermaidValue) pair = props.entryAt(i);
			YamlSpan keySpan = this._spans.key(props, i);
			String name = pair.$1;
			if (ArrayIndexOf.indexOfStringArrayString(MockupParser.UseAttributes, name) >= 0) {
				this.failStringStringIntIntInt("InvalidValue", "'${name}' keeps its meaning on a use, so it is never a prop. Name the prop otherwise, such as 'tone'.", keySpan.line, keySpan.column, 0);
				continue;
			}
			if (!MockupParser.isField(chars(name), 0, name.length)) {
				this.failStringStringIntIntInt("InvalidValue", "The prop '${name}' cannot be read as \$${name}. A prop's name is letters, digits and '_', and starts with a letter or '_', such as 'due_date'.", keySpan.line, keySpan.column, 0);
				continue;
			}
			int t20041_p;
			if (!(((t20041_p = pair.$2.kind) == 3) || (t20041_p == 0))) {
				YamlSpan valueSpan = this._spans.value(props, i);
				this.failStringStringIntIntInt("InvalidValue", "A prop's default is a text, such as '${name}: info', or nothing for a prop each use gives, as '${name}:'.", valueSpan.line, valueSpan.column, 0);
				continue;
			}
			component.props.add(MockupProp(name, (pair.$2.kind == 3) ? pair.$2.string : null));
		}
	}

	void readComponentBody(MockupComponent component, MermaidValue body, YamlSpan span) {
		if ((body.kind != 4) || (body.items.length != 1)) {
			int count = (body.kind == 4) ? body.items.length : 0;
			this.failStringStringIntIntInt("InvalidElement", "The body of ${component.name} is one element, its root, and it has ${(count == 0) ? "none" : count.toString()}. Write it as 'body:' with one '- .card:' under it, and the rest under that.", span.line, span.column, 0);
			return;
		}
		List<MockupElement> root = <MockupElement>[];
		this._reading = component;
		this.readChildren(body, span, root, component.name);
		this._reading = null;
		if (root.length == 0) {
			return;
		}
		if (root[0].tag == "slot") {
			this.failStringStringIntIntInt("InvalidElement", "The root of ${component.name} is a slot, and a root is an element. Put the slot in one, such as '- div:' with '- slot:' under it.", root[0].line, root[0].column, 0);
			return;
		}
		component.root = root[0];
	}

	void readSlot(MockupElement slot, MermaidValue value, YamlSpan span) {
		String name = "";
		if (value.kind == 3) {
			name = StringTrim.trimString(value.string);
			if (!CssText.isIdentifier(chars(name), 0, name.length)) {
				this.failStringStringIntIntInt("InvalidValue", "'${name}' is not a slot's name. A slot is '- slot:' for the default slot, or '- slot: actions' for one named actions.", span.line, span.column, 0);
				return;
			}
		} else if (value.kind != 0) {
			this.failStringStringIntIntInt("InvalidElement", "A slot holds nothing, because a use gives what it draws. Write '- slot:' for the default slot, or '- slot: actions' for one named actions.", span.line, span.column, 0);
			return;
		}
		MockupComponent component = this._reading!;
		if (component.slots.contains(name)) {
			this.failStringStringIntIntInt("InvalidElement", "${MockupParser.slotName(name, true)} is in the body of ${component.name} twice. A slot draws what a use gives it, so give each slot one place.", slot.line, slot.column, 0);
			return;
		}
		component.slots.add(name);
		slot.slot = name;
	}

	void readUse(MockupElement use, String key, MermaidValue value, YamlSpan span) {
		int t20042_s = value.kind;
		if (t20042_s == 3) {
			MockupRawAttribute t20043_new = MockupRawAttribute("text", value.string);
			t20043_new.keyAt = span;
			t20043_new.valueAt = span;
			use.props = <MockupRawAttribute>[t20043_new];
		} else if (t20042_s == 4) {
			this.readChildren(value, span, use.children, key);
		} else if (t20042_s == 5) {
			for (int i = 0; i < value.entries.length; i++) {
				(String, MermaidValue) pair = value.entryAt(i);
				String name = pair.$1;
				YamlSpan keySpan = this._spans.key(value, i);
				YamlSpan valueSpan = this._spans.value(value, i);
				if (ArrayIndexOf.indexOfStringArrayString(MockupParser.UseAttributes, name) < 0) {
					int t20044_p;
					if (!(((t20044_p = pair.$2.kind) == 3) || (t20044_p == 0))) {
						this.failStringStringIntIntInt("InvalidValue", "A prop's value is a text, such as '${name}: Ship the editor'.", valueSpan.line, valueSpan.column, 0);
						continue;
					}
					use.props = use.props ?? (<MockupRawAttribute>[]);
					MockupRawAttribute t20045_new = MockupRawAttribute(name, (pair.$2.kind == 3) ? pair.$2.string : "");
					t20045_new.keyAt = keySpan;
					t20045_new.valueAt = valueSpan;
					use.props!.add(t20045_new);
					continue;
				}
				if (((pair.$2.kind == 3) && pair.$2.string.contains(String.fromCharCode(36))) && (((name == "class") || (name == "style")) || (name == "in"))) {
					use.raw = use.raw ?? (<MockupRawAttribute>[]);
					MockupRawAttribute t20046_new = MockupRawAttribute(name, pair.$2.string);
					t20046_new.keyAt = keySpan;
					t20046_new.valueAt = valueSpan;
					use.raw!.add(t20046_new);
					continue;
				}
				this.readAttribute(use, key, name, pair.$2, keySpan, valueSpan);
			}
		}
	}

	void checkUsesMockupDocument(MockupDocument document) {
		this.checkUsesMockupDocumentListMockupElement(document, document.body, null);
		List<MockupComponent> t20047_l = document.components;
		int t20048_n = t20047_l.length;
		for (int t20049_i = 0; t20049_i < t20048_n; t20049_i++) {
			MockupComponent component = t20047_l[t20049_i];
			{
				MockupElement? root = null;
				if ((root = component.root) != null) {
					this.checkUsesMockupDocumentListMockupElement(document, <MockupElement>[root!], null);
				}
			}
		}
		Set<String> done = <String>{};
		List<MockupComponent> path = <MockupComponent>[];
		List<MockupComponent> t20051_l = document.components;
		int t20052_n = t20051_l.length;
		for (int t20053_i = 0; t20053_i < t20052_n; t20053_i++) {
			MockupComponent component = t20051_l[t20053_i];
			{
				this.checkCycles(document, component, path, done);
			}
		}
	}

	void checkUsesMockupDocumentListMockupElement(MockupDocument document, List<MockupElement> elements, MockupElement? parent) {
		List<MockupElement> t20054_l = elements;
		int t20055_n = t20054_l.length;
		for (int t20056_i = 0; t20056_i < t20055_n; t20056_i++) {
			MockupElement element = t20054_l[t20056_i];
			{
				String? slot = null;
				if ((((slot = element.slot) != null) && (element.tag != "slot")) && (!((parent != null) && (parent!.isUse == true)))) {
					this.failStringStringIntIntInt("InvalidElement", "'slot: ${slot!}' sends a child of a component's use to a slot, and its parent is ${MockupParser.parent(parent)}. Put it under a use, such as '- PlanCard:' with the '${element.tag}' under it.", element.slotAt.line, element.slotAt.column, 0);
				}
				if (element.isUse) {
					this.checkUse(document, element);
				}
				this.checkUsesMockupDocumentListMockupElement(document, element.children, element);
			}
		}
	}

	void checkUse(MockupDocument document, MockupElement use) {
		MockupComponent? component = null;
		if ((component = this.componentOf(document, use.tag)) == null) {
			(List<String>, List<String>) t20060_t = this.componentNames(document);
			List<String>? names = t20060_t.$1;
			List<String>? builtIn = t20060_t.$2;
			String t20062_c;
			if (builtIn!.length == 0) {
				t20062_c = "";
			} else {
				List<String?> t20061_a = List<String?>.of(<String?>[...builtIn!], growable: false);
				t20062_c = " The built-in components are ${MockupProblems.list(t20061_a, 0, t20061_a.length, "and")}.";
			}
			String builtInSentence = t20062_c;
			String t20064_c;
			if (names!.length == 0) {
				t20064_c = "'${use.tag}' is not a component, and the source defines none. Define it under 'components', with its props and a body of one element, such as 'components:' with '  ${use.tag}:' and '    body: [.card: \$text]' under it.${builtInSentence}";
			} else {
				List<String?> t20063_a = List<String?>.of(<String?>[...names!], growable: false);
				t20064_c = "'${use.tag}' is not a component. The components are ${MockupProblems.list(t20063_a, 0, t20063_a.length, "and")}.${builtInSentence}";
			}
			this.failStringStringIntIntInt("UnknownComponent", t20064_c, use.line, use.column, 0);
			return;
		}
		List<MockupRawAttribute> t20065_l = use.props ?? (<MockupRawAttribute>[]);
		int t20066_n = t20065_l.length;
		for (int t20067_i = 0; t20067_i < t20066_n; t20067_i++) {
			MockupRawAttribute given = t20065_l[t20067_i];
			{
				if (component!.propNamed(given.name) == null) {
					String scalar = (given.keyAt == given.valueAt) ? " The text after '${use.tag}:' gives the prop text." : "";
					this.failStringStringIntIntInt("UnknownProp", "'${given.name}' is not a prop of ${component!.name}.${scalar} ${MockupParser.propsOf(component!)}", given.keyAt.line, given.keyAt.column, 0);
				}
			}
		}
		List<MockupProp> t20068_l = component!.props;
		int t20069_n = t20068_l.length;
		for (int t20070_i = 0; t20070_i < t20069_n; t20070_i++) {
			MockupProp prop = t20068_l[t20070_i];
			{
				if ((prop.default_ == null) && (MockupParser.given(use, prop.name) == null)) {
					this.failStringStringIntIntInt("MissingProp", "${component!.name} needs the prop '${prop.name}', which has no default. Give it on the use, as '- ${use.tag}: { ${prop.name}: ... }', or give the prop a default.", use.line, use.column, 0);
				}
			}
		}
		if (component!.root == null) {
			return;
		}
		List<MockupElement> t20071_l = use.children;
		int t20072_n = t20071_l.length;
		for (int t20073_i = 0; t20073_i < t20072_n; t20073_i++) {
			MockupElement child = t20071_l[t20073_i];
			{
				String slot = child.slot ?? "";
				if (!component!.slots.contains(slot)) {
					if (child.slot == null) {
						String send = (component!.slots.length > 0) ? "Send it to a slot, as 'slot: ${component!.slots[0]}', or put" : "Put";
						this.failStringStringIntIntInt("UnknownSlot", "${component!.name} has no default slot, so a child without 'slot' is drawn nowhere. ${MockupParser.slotsOf(component!)} ${send} '- slot:' in the body of ${component!.name}.", child.line, child.column, 0);
					} else {
						this.failStringStringIntIntInt("UnknownSlot", "'${slot}' is not a slot of ${component!.name}. ${MockupParser.slotsOf(component!)}", child.slotAt.line, child.slotAt.column, 0);
					}
				}
			}
		}
	}

	void checkCycles(MockupDocument document, MockupComponent component, List<MockupComponent> path, Set<String> done) {
		MockupElement? root = null;
		if (done.contains(component.name) || ((root = component.root) == null)) {
			return;
		}
		path.add(component);
		List<MockupElement> uses = <MockupElement>[];
		MockupParser.usesUnder(root!, uses);
		List<MockupElement> t20075_l = uses;
		int t20076_n = t20075_l.length;
		for (int t20077_i = 0; t20077_i < t20076_n; t20077_i++) {
			MockupElement use = t20075_l[t20077_i];
			{
				MockupComponent? used = null;
				if (((used = this.componentOf(document, use.tag)) == null) || (used!.file != this._fileName)) {
					continue;
				}
				int at = path.indexOf(used!);
				if (at < 0) {
					this.checkCycles(document, used!, path, done);
					continue;
				}
				List<String> through = <String>[];
				for (int i = at + 1; i < path.length; i++) {
					through.add(path[i].name);
				}
				String t20080_c;
				if (through.length == 0) {
					t20080_c = "${used!.name} uses itself, and a component may not, because its drawing would never end. Draw the inner part with its own elements, or with another component.";
				} else {
					List<String?> t20079_a = List<String?>.of(<String?>[...through], growable: false);
					t20080_c = "${used!.name} uses itself through ${MockupProblems.list(t20079_a, 0, t20079_a.length, "and")}, and a component may not, because its drawing would never end. Draw the inner part with its own elements, or with another component.";
				}
				this.failStringStringIntIntInt("InvalidElement", t20080_c, use.line, use.column, 0);
			}
		}
		path.removeAt(path.length - 1);
		done.add(component.name);
	}

	static void usesUnder(MockupElement element, List<MockupElement> into) {
		if (element.isUse) {
			into.add(element);
		}
		List<MockupElement> t20081_l = element.children;
		int t20082_n = t20081_l.length;
		for (int t20083_i = 0; t20083_i < t20082_n; t20083_i++) {
			MockupElement child = t20081_l[t20083_i];
			{
				MockupParser.usesUnder(child, into);
			}
		}
	}

	MockupComponent? componentOf(MockupDocument document, String name) {
		MockupLibrary? library_ = null;
		if ((library_ = this._library) != null) {
			return library_!.find(name);
		}
		String? file = null;
		MockupFiles? files = null;
		MockupLibrary? home = null;
		MockupComponent t20086_p;
		MockupUseScope? t20085_p;
		if (((((t20085_p = this._scope) != null) && (((t20086_p = t20085_p!.component) != null) && ((file = t20086_p.file) != null))) && ((files = document.files) != null)) && ((home = files!.library(file!)) != null)) {
			return home!.find(name);
		}
		List<MockupComponent> t20090_l = document.components;
		int t20091_n = t20090_l.length;
		for (int t20092_i = 0; t20092_i < t20091_n; t20092_i++) {
			MockupComponent component = t20090_l[t20092_i];
			{
				if (component.name == name) {
					return component;
				}
			}
		}
		List<MockupComponent?> visible = List<MockupComponent?>.filled(1, null);
		if (dictionaryTryGetValue<String, MockupComponent>(document.visible, name, visible, null)) {
			return visible[0]!;
		}
		MockupLibrary? standard = null;
		return ((standard = (document.files == null) ? null : document.files!.library("standard")) != null) ? standard!.find(name) : null;
	}

	(List<String>, List<String>) componentNames(MockupDocument document) {
		List<String> names;
		MockupLibrary? standard;
		MockupLibrary? library_ = null;
		if ((library_ = this._library) != null) {
			names = <String>[...library_!.names];
			standard = library_!.builtIn;
		} else {
			names = document.components.map((MockupComponent c) => c.name).toList();
			for (final MapEntry(key: name) in document.visible.entries) {
				{
					if (!names.contains(name)) {
						names.add(name);
					}
				}
			}
			standard = (document.files == null) ? null : document.files!.library("standard");
		}
		List<String> builtIn = <String>[];
		List<String> t20096_l = (standard == null) ? (<String>[]) : standard!.names;
		int t20097_n = t20096_l.length;
		for (int t20098_i = 0; t20098_i < t20097_n; t20098_i++) {
			String name = t20096_l[t20098_i];
			{
				if (!names.contains(name)) {
					builtIn.add(name);
				}
			}
		}
		return (names, builtIn);
	}

	static MockupRawAttribute? given(MockupElement use, String prop) {
		List<MockupRawAttribute> t20099_l = use.props ?? (<MockupRawAttribute>[]);
		int t20100_n = t20099_l.length;
		for (int t20101_i = 0; t20101_i < t20100_n; t20101_i++) {
			MockupRawAttribute given = t20099_l[t20101_i];
			{
				if (given.name == prop) {
					return given;
				}
			}
		}
		return null;
	}

	static String propsOf(MockupComponent component) {
		if (component.props.length == 0) {
			return "${component.name} has no props.";
		}
		List<String?> names = List<String?>.filled(component.props.length, null);
		for (int i = 0; i < names.length; i++) {
			names[i] = component.props[i].name;
		}
		return "Its props are ${MockupProblems.list(names, 0, names.length, "and")}.";
	}

	static String slotsOf(MockupComponent component) {
		if (component.slots.length == 0) {
			return "${component.name} has no slots, so a use gives it no children.";
		}
		List<String?> names = List<String?>.filled(component.slots.length, null);
		for (int i = 0; i < names.length; i++) {
			names[i] = MockupParser.slotName(component.slots[i], false);
		}
		return "Its slots are ${MockupProblems.list(names, 0, names.length, "and")}.";
	}

	static String slotName(String name, bool capital) {
		return (name.length > 0) ? "'${name}'" : (capital ? "The default slot" : "the default slot");
	}

	void drawUse(MockupDocument document, MockupElement use, List<MockupElement> into) {
		MockupElement? root = null;
		MockupComponent? component = null;
		if (!(((component = this.componentOf(document, use.tag)) != null) && ((root = component!.root) != null))) {
			return;
		}
		for (MockupUseScope? scope = this._scope; scope != null; scope = scope!.outer) {
			if (scope!.component == component!) {
				return;
			}
		}
		MockupRow props = MockupRow();
		List<MockupProp> t20104_l = component!.props;
		int t20105_n = t20104_l.length;
		for (int t20106_i = 0; t20106_i < t20105_n; t20106_i++) {
			MockupProp prop = t20104_l[t20106_i];
			{
				props.fields.add(prop.name);
				MockupRawAttribute? given = null;
				props.values.add(((given = MockupParser.given(use, prop.name)) != null) ? this.fill(given!.text, given!.valueAt.line, given!.valueAt.column) : (prop.default_ ?? ""));
			}
		}
		int before = into.length;
		String? file = this._fileName;
		this._scope = MockupUseScope(component!, props, use, this._scope);
		this._fileName = component!.file;
		if (component!.file != null) {
			document.drawing.add(component!);
		}
		if (this.shown(root!)) {
			this.drawOne(document, root!, into);
		}
		this._scope = this._scope!.outer;
		this._fileName = file;
		if (into.length > before) {
			this.onRoot(component!, use, into[into.length - 1]);
		}
	}

	void onRoot(MockupComponent component, MockupElement use, MockupElement root) {
		(root.components = root.components ?? (<MockupComponent>[])).add(component);
		root.id = root.id ?? use.id;
		listAddRange(root.classes, use.classes);
		listAddRange(root.style, use.style);
		root.styleText = MockupParser.joined(root.styleText, use.styleText);
		List<String>? states = null;
		if ((states = use.in_) != null) {
			List<String>? own = null;
			root.in_ = ((own = root.in_) != null) ? own!.where((String t20110_v) => states!.contains(t20110_v)).toList() : states!;
		}
		List<MockupRawAttribute> t20111_l = use.raw ?? (<MockupRawAttribute>[]);
		int t20112_n = t20111_l.length;
		for (int t20113_i = 0; t20113_i < t20112_n; t20113_i++) {
			MockupRawAttribute attribute = t20111_l[t20113_i];
			{
				String? text = null;
				if ((text = this.fill(attribute.text, attribute.valueAt.line, attribute.valueAt.column)) != null) {
					String? style = root.styleText;
					if (attribute.html && (attribute.name == "in")) {
						this.readInWords(root, text!, attribute.valueAt);
						continue;
					}
					this.readAttribute(root, use.tag, attribute.name, MermaidValue.fromString(text!), attribute.keyAt, attribute.valueAt);
					if (attribute.name == "style") {
						root.styleText = MockupParser.joined(style, text!);
					}
				}
			}
		}
	}

	static String? joined(String? first, String? second) {
		return (first == null) ? second : ((second == null) ? first! : "${first!}; ${second!}");
	}

	void drawSlot(MockupDocument document, MockupElement slot, List<MockupElement> into) {
		MockupUseScope scope = this._scope!;
		String name = slot.slot ?? "";
		String? file = this._fileName;
		this._scope = scope.outer;
		this._fileName = (scope.outer == null) ? null : scope.outer!.component.file;
		List<MockupElement> t20115_l = scope.use.children;
		int t20116_n = t20115_l.length;
		for (int t20117_i = 0; t20117_i < t20116_n; t20117_i++) {
			MockupElement child = t20115_l[t20117_i];
			{
				if ((child.slot ?? "") == name) {
					this.drawElement(document, child, into);
				}
			}
		}
		this._scope = scope;
		this._fileName = file;
	}

	void readData(MermaidValue entry, YamlSpan span, MockupDocument document) {
		if (entry.kind == 0) {
			return;
		}
		if (entry.kind != 5) {
			this.failStringStringYamlSpan("InvalidValue", "'data' holds named sets, each a list of rows, such as 'data:' with '  plans:' and '    - { name: Ship the editor, status: ok }' under it.", span);
			return;
		}
		for (int i = 0; i < entry.entries.length; i++) {
			(String, MermaidValue) pair = entry.entryAt(i);
			MockupDataSet? set = null;
			if ((set = this.readSet(pair.$1, pair.$2, this._spans.value(entry, i))) != null) {
				document.data.add(set!);
			}
		}
	}

	MockupDataSet? readSet(String name, MermaidValue rows, YamlSpan valueSpan) {
		MockupDataSet set = MockupDataSet(name);
		int t20119_s = rows.kind;
		if (t20119_s == 0) {
			return set;
		} else if (t20119_s == 4) {
		} else if (t20119_s == 5) {
			set.record = this.readRow(rows, 1);
			return set;
		} else {
			Uint16List text_a = chars(rows.string);
			int text_o = 0;
			int text_n = text_a.length;
			if ((text_n == 0) || (CharSpan.indexOfAnyExceptInRange(text_a, text_o, text_n, 48, 57) >= 0)) {
				this.failStringStringYamlSpan("InvalidValue", "The set '${name}' is a list of rows, such as '- { name: Ship the editor, status: ok }' under '${name}:', one record, such as '${name}: { name: Alex Morgan }', or a number of rows to make up, such as '${name}: 5'.", valueSpan);
				return null;
			}
			Int32List count = Int32List(1);
			if ((!IntParse.tryParseCharSpanIntOutInt(text_a, text_o, text_n, 0, count)) || (count[0] > this._context.limits.maxElements)) {
				this.failStringStringYamlSpan("InvalidValue", "The set '${name}' is ${rows.string} rows to make up, and a mockup draws at most ${this._context.limits.maxElements} elements. Give it fewer rows.", valueSpan);
				return null;
			}
			set.count = count[0];
			return set;
		}
		for (int r = 0; r < rows.items.length; r++) {
			MermaidValue item = rows.items[r];
			YamlSpan itemSpan = this._spans.item(rows, r);
			if (item.kind != 5) {
				this.failStringStringYamlSpan("InvalidValue", "A row of the set '${name}' is a mapping of fields, such as '- { name: Ship the editor, status: ok }'.", itemSpan);
				continue;
			}
			set.rows.add(this.readRow(item, set.rows.length + 1));
		}
		return set;
	}

	void readFill(MermaidValue entry, YamlSpan span, MockupDocument document) {
		String Form = "'fill' is 'auto', which gives every input, select and textarea with no value a made-up value, or '{ seed: 2 }', which does the same with other values.";
		if ((entry.kind == 3) && (entry.string == "auto")) {
			document.fillSeed = 1;
			return;
		}
		if ((entry.kind != 5) || (entry.entries.length == 0)) {
			this.failStringStringYamlSpan("InvalidValue", "'fill' is 'auto', which gives every input, select and textarea with no value a made-up value, or '{ seed: 2 }', which does the same with other values.", span);
			return;
		}
		for (int i = 0; i < entry.entries.length; i++) {
			(String, MermaidValue) pair = entry.entryAt(i);
			if (pair.$1 != "seed") {
				YamlSpan keySpan = this._spans.key(entry, i);
				this.failStringStringYamlSpan("UnknownKey", "'${pair.$1}' is not a key of 'fill'. Its one key is seed, as 'fill: { seed: 2 }'.", keySpan);
				continue;
			}
			YamlSpan valueSpan = this._spans.value(entry, i);
			Int32List seed = Int32List(1);
			int t20120_p = 0;
			if (((pair.$2.kind != 3) || (!IntParse.tryParseStringIntOutInt(pair.$2.string, 0, seed))) || (((t20120_p = seed[0]) < 1) || (t20120_p > 1000000))) {
				this.failStringStringYamlSpan("InvalidValue", "A seed is a whole number from 1 to 1000000, such as 'fill: { seed: 2 }'.", valueSpan);
				continue;
			}
			document.fillSeed = seed[0];
		}
	}

	MockupRow readRow(MermaidValue item, int number) {
		MockupRow row = MockupRow();
		row.number = number;
		for (int f = 0; f < item.entries.length; f++) {
			(String, MermaidValue) field = item.entryAt(f);
			YamlSpan keySpan = this._spans.key(item, f);
			if (!MockupParser.isField(chars(field.$1), 0, field.$1.length)) {
				this.failStringStringYamlSpan("InvalidValue", "The field '${field.$1}' cannot be read as \$field. A field's name is letters, digits and '_', and starts with a letter or '_', such as 'due_date'.", keySpan);
				continue;
			}
			int t20121_p;
			if (!(((t20121_p = field.$2.kind) == 3) || (t20121_p == 0))) {
				YamlSpan valueSpan = this._spans.value(item, f);
				this.failStringStringYamlSpan("InvalidValue", "A row's values are texts, and the field '${field.$1}' holds a ${(field.$2.kind == 4) ? "list" : "mapping"}. Write it as a text, such as '${field.$1}: 12 of 14'.", valueSpan);
				continue;
			}
			row.fields.add(field.$1);
			row.values.add((field.$2.kind == 3) ? field.$2.string : null);
		}
		return row;
	}

	static bool isField(Uint16List name_a, int name_o, int name_n) {
		if ((name_n == 0) || (!MockupParser.isFieldStart(name_a[name_o]))) {
			return false;
		}
		Uint16List t20122_a = name_a;
		int t20123_o = name_o;
		int t20124_n = name_n;
		for (int t20125_i = 0; t20125_i < t20124_n; t20125_i++) {
			int c = t20122_a[t20123_o + t20125_i];
			{
				if (!MockupParser.isFieldPart(c)) {
					return false;
				}
			}
		}
		return true;
	}

	static bool isFieldStart(int c) {
		return CharCategory.isLetter(c) || (c == 95);
	}

	static bool isFieldPart(int c) {
		return CharCategory.isLetterOrDigit(c) || (c == 95);
	}

	void checkRepeatIds(List<MockupElement> elements, bool repeated) {
		List<MockupElement> t20126_l = elements;
		int t20127_n = t20126_l.length;
		for (int t20128_i = 0; t20128_i < t20127_n; t20128_i++) {
			MockupElement element = t20126_l[t20128_i];
			{
				bool under = repeated || (element.each != null);
				String? id = null;
				if (under && ((id = element.id) != null)) {
					this.failStringStringIntIntInt("InvalidElement", "The id '${id!}' is on an element that a repeat draws for each row, and an id names one element. Write a class, such as '${element.tag}.${id!}'.", element.line, element.column, 0);
				}
				this.checkRepeatIds(element.children, under);
			}
		}
	}

	void draw(MockupDocument document) {
		if ((document.fillSeed == null) && (!MockupParser.needsDrawing(document.body))) {
			return;
		}
		this._document = document;
		List<MockupElement> drawn = <MockupElement>[];
		this.drawAll(document, document.body, drawn);
		document.drawn = drawn;
	}

	static bool needsDrawing(List<MockupElement> elements) {
		List<MockupElement> t20130_l = elements;
		int t20131_n = t20130_l.length;
		for (int t20132_i = 0; t20132_i < t20131_n; t20132_i++) {
			MockupElement element = t20130_l[t20132_i];
			{
				List<MockupRun>? runs = null;
				if (((((((((((((element.each != null) || element.isUse) || (element.if_ != null)) || (element.raw != null)) || MockupParser.hasDollar(element.text)) || MockupParser.hasDollar(element.value)) || (element.value == "auto")) || MockupParser.hasDollar(element.placeholder)) || MockupParser.hasDollar(element.name)) || MockupParser.hasDollar(element.alt)) || MockupParser.hasDollar(element.href)) || (((runs = element.runs) != null) && MockupParser.runsHaveDollar(runs!))) || MockupParser.needsDrawing(element.children)) {
					return true;
				}
			}
		}
		return false;
	}

	static bool hasDollar(String? text) {
		return (text != null) && text!.contains(String.fromCharCode(36));
	}

	static bool runsHaveDollar(List<MockupRun> runs) {
		List<MockupRun> t20134_l = runs;
		int t20135_n = t20134_l.length;
		for (int t20136_i = 0; t20136_i < t20135_n; t20136_i++) {
			MockupRun run = t20134_l[t20136_i];
			{
				MockupElement? element = null;
				List<MockupRun>? inner = null;
				if (MockupParser.hasDollar(run.text) || (((element = run.element) != null) && ((MockupParser.hasDollar(element!.text) || MockupParser.hasDollar(element!.href)) || (((inner = element!.runs) != null) && MockupParser.runsHaveDollar(inner!))))) {
					return true;
				}
			}
		}
		return false;
	}

	void drawAll(MockupDocument document, List<MockupElement> elements, List<MockupElement> into) {
		List<MockupElement> t20139_l = elements;
		int t20140_n = t20139_l.length;
		for (int t20141_i = 0; t20141_i < t20140_n; t20141_i++) {
			MockupElement element = t20139_l[t20141_i];
			{
				this.drawElement(document, element, into);
			}
		}
	}

	void drawElement(MockupDocument document, MockupElement element, List<MockupElement> into) {
		String? name = null;
		if ((name = element.each) == null) {
			if (this.shown(element)) {
				this.drawOne(document, element, into);
			}
			return;
		}
		if (this._scope != null) {
			return;
		}
		MockupDataSet? set = null;
		if ((set = ListMembers.find<MockupDataSet>(document.data, (MockupDataSet set) => set.name == name!)) == null) {
			List<String> sets = document.data.map((MockupDataSet set) => set.name).toList();
			String t20145_c;
			if (sets.length == 0) {
				t20145_c = "'${name!}' is not a set, and the source has no 'data'. Write its rows under 'data', such as 'data:' with '  ${name!}:' and '    - { name: Ship the editor }' under it.";
			} else {
				List<String?> t20144_a = List<String?>.of(<String?>[...sets], growable: false);
				t20145_c = "'${name!}' is not a set of 'data'. The sets are ${MockupProblems.list(t20144_a, 0, t20144_a.length, "and")}.";
			}
			this.failStringStringIntIntInt("UnknownSet", t20145_c, element.eachAt.line, element.eachAt.column, 0);
			return;
		}
		if (set!.record != null) {
			this.failStringStringIntIntInt("InvalidValue", "'${name!}' is one record and not a list of rows, so 'each' has no rows to draw. Read its fields anywhere, such as '\$${name!}.${(set!.record!.fields.length > 0) ? set!.record!.fields[0] : "name"}', or write it as a list of rows.", element.eachAt.line, element.eachAt.column, 0);
			return;
		}
		int count = set!.count ?? set!.rows.length;
		for (int r = 0; r < count; r++) {
			MockupRow t20146_c;
			if (set!.count == null) {
				t20146_c = set!.rows[r];
			} else {
				MockupRow t20147_new = MockupRow();
				t20147_new.number = r + 1;
				t20147_new.seed = document.seed;
				t20146_c = t20147_new;
			}
			MockupRow row = t20146_c;
			this._rows.add((set!, row));
			if (this.shown(element)) {
				this.drawOne(document, element, into);
			}
			this._rows.removeAt(this._rows.length - 1);
		}
	}

	void drawOne(MockupDocument document, MockupElement element, List<MockupElement> into) {
		if (element.isUse) {
			this.drawUse(document, element, into);
		} else if (element.tag == "slot") {
			this.drawSlot(document, element, into);
		} else {
			this.add(this.copyOf(document, element), into);
		}
	}

	void add(MockupElement copy, List<MockupElement> into) {
		String t20148_p;
		if ((((((t20148_p = copy.tag) == "input") || (t20148_p == "select")) || (t20148_p == "textarea")) && (!copy.isToggle)) && ((copy.value == "auto") || (((this._document!.fillSeed != null) && (copy.value == null)) && (!((copy.tag == "select") && (copy.children.length > 0)))))) {
			copy.value = this.madeUp(copy, into);
		}
		into.add(copy);
	}

	String madeUp(MockupElement control, List<MockupElement> siblings) {
		int person = (this._rows.length == 0) ? 1 : this._rows[this._rows.length - 1].$2.number;
		int seed = this._document!.seed;
		String? label = this.labelOf(siblings);
		int kind = MockupMadeUp.ofType((control.tag == "input") ? control.type : null);
		if (kind == 0) {
			StringBuffer words = StringBuffer((control.id ?? "") ?? "");
			List<String> t20149_l = control.classes;
			int t20150_n = t20149_l.length;
			for (int t20151_i = 0; t20151_i < t20150_n; t20151_i++) {
				String name = t20149_l[t20151_i];
				{
					((words..writeCharCode(32))..write(name ?? ""));
				}
			}
			Uint16List t20152_a = chars(words.toString());
			kind = MockupMadeUp.ofWords(t20152_a, 0, t20152_a.length);
		}
		if ((kind == 0) && (label != null)) {
			kind = MockupMadeUp.ofWords(chars(label!), 0, label!.length);
		}
		String? placeholder = null;
		if ((kind == 0) && ((placeholder = control.placeholder) != null)) {
			kind = MockupMadeUp.ofWords(chars(placeholder!), 0, placeholder!.length);
		}
		return (kind == 0) ? MockupMadeUp.unknown(StringTrim.trimString(label ?? (control.placeholder ?? "")), person) : MockupMadeUp.value(kind, person, seed);
	}

	String? labelOf(List<MockupElement> siblings) {
		for (int i = siblings.length - 1; i >= 0; i--) {
			MockupElement sibling = siblings[i];
			if (sibling.tag == "label") {
				return MockupParser.textOf(sibling);
			}
			String t20154_p;
			if ((((t20154_p = sibling.tag) == "input") || (t20154_p == "select")) || (t20154_p == "textarea")) {
				break;
			}
		}
		for (int i = this._ancestors.length - 1; i >= 0; i--) {
			if (this._ancestors[i].tag == "label") {
				return MockupParser.textOf(this._ancestors[i]);
			}
		}
		return null;
	}

	static String? textOf(MockupElement element) {
		String? text = null;
		if ((text = element.text) != null) {
			return text!;
		}
		List<MockupRun>? runs = null;
		if ((runs = element.runs) != null) {
			StringBuffer joined = StringBuffer();
			MockupParser.appendRuns(runs!, joined);
			return joined.toString();
		}
		List<MockupElement> t20157_l = element.children;
		int t20158_n = t20157_l.length;
		for (int t20159_i = 0; t20159_i < t20158_n; t20159_i++) {
			MockupElement child = t20157_l[t20159_i];
			{
				String? inner = null;
				if ((inner = MockupParser.textOf(child)) != null) {
					return inner!;
				}
			}
		}
		return null;
	}

	static void appendRuns(List<MockupRun> runs, StringBuffer into) {
		List<MockupRun> t20161_l = runs;
		int t20162_n = t20161_l.length;
		for (int t20163_i = 0; t20163_i < t20162_n; t20163_i++) {
			MockupRun run = t20161_l[t20163_i];
			{
				String? text = null;
				if ((text = run.text) != null) {
					(((into..write(((into.length == 0) ? "" : " ") ?? "")))..write(text! ?? ""));
				} else {
					String? inner = null;
					MockupElement? t20165_p;
					if (((t20165_p = run.element) != null) && ((inner = t20165_p!.text) != null)) {
						(((into..write(((into.length == 0) ? "" : " ") ?? "")))..write(inner! ?? ""));
					} else {
						List<MockupRun>? nested = null;
						MockupElement? t20167_p;
						if (((t20167_p = run.element) != null) && ((nested = t20167_p!.runs) != null)) {
							MockupParser.appendRuns(nested!, into);
						}
					}
				}
			}
		}
	}

	bool shown(MockupElement element) {
		String? written = null;
		if ((written = element.if_) == null) {
			return true;
		}
		bool negated = written!.startsWith(String.fromCharCode(33));
		Uint16List field_a = negated ? chars(written!) : chars(written!);
		int field_o = negated ? 1 : 0;
		int field_n = negated ? (written!.length - 1) : written!.length;
		MockupUseScope? scope = null;
		if ((scope = this._scope) != null) {
			List<String?> prop = List<String?>.filled(1, null);
			if (!scope!.props.tryGet(field_a, field_o, field_n, prop)) {
				this.failStringStringIntIntInt("UnknownProp", "'if: ${written!}' names no prop of ${scope!.component.name}, and a component's 'if' reads its props. ${MockupParser.propsOf(scope!.component)}", element.ifAt.line, element.ifAt.column, 0);
				return false;
			}
			String? t20171_p;
			return (!((((t20171_p = prop[0]) == null) || (t20171_p == "")) || (t20171_p == "false"))) != negated;
		}
		if (this._rows.length == 0) {
			this.failStringStringIntIntInt("UnknownField", "'if: ${written!}' reads a field of a row, and the element is under no repeat. Put it under an element with 'each', such as 'each: plans'.", element.ifAt.line, element.ifAt.column, 0);
			return false;
		}
		List<String?> value = List<String?>.filled(1, null);
		if (!this.tryField(field_a, field_o, field_n, value)) {
			this.failStringStringIntIntInt("UnknownField", "'if: ${written!}' names no field of the row. ${this.rowFields()}", element.ifAt.line, element.ifAt.column, 0);
			return false;
		}
		String? t20172_p;
		return (!((((t20172_p = value[0]) == null) || (t20172_p == "")) || (t20172_p == "false"))) != negated;
	}

	MockupElement copyOf(MockupDocument document, MockupElement element) {
		this._context.checkpoint.check(0, 0);
		this.count(element);
		MockupElement copy = MockupElement();
		copy.tag = element.tag;
		copy.file = element.file;
		copy.id = element.id;
		copy.classes = <String>[...element.classes];
		copy.style = <MockupDeclaration>[...element.style];
		copy.line = element.line;
		copy.column = element.column;
		copy.styleText = element.styleText;
		copy.in_ = element.in_;
		copy.columnSpan = element.columnSpan;
		copy.value = this.fill(element.value, element.line, element.column);
		copy.type = element.type;
		copy.checked_ = element.checked_;
		copy.selected = element.selected;
		copy.max = element.max;
		copy.open = element.open;
		copy.text = this.fill(element.text, element.line, element.column);
		copy.placeholder = this.fill(element.placeholder, element.line, element.column);
		copy.name = this.fill(element.name, element.line, element.column);
		copy.alt = this.fill(element.alt, element.line, element.column);
		copy.href = this.fill(element.href, element.line, element.column);
		List<MockupRun>? runs = null;
		if ((runs = element.runs) != null) {
			copy.runs = this.fillRuns(runs!, element);
		}
		List<MockupRawAttribute>? raw = null;
		if ((raw = element.raw) != null) {
			YamlSpan? shown = null;
			YamlSpan? toggled = null;
			List<MockupRawAttribute> t20175_l = raw!;
			int t20176_n = t20175_l.length;
			for (int t20177_i = 0; t20177_i < t20176_n; t20177_i++) {
				MockupRawAttribute attribute = t20175_l[t20177_i];
				{
					String? text = null;
					if ((text = this.fill(attribute.text, attribute.valueAt.line, attribute.valueAt.column)) != null) {
						int read = 0;
						if (attribute.html && (attribute.name == "in")) {
							this.readInWords(copy, text!, attribute.valueAt);
						} else {
							read = this.readAttribute(copy, element.tag, attribute.name, MermaidValue.fromString(text!), attribute.keyAt, attribute.valueAt);
						}
						if (read == 1) {
							shown = shown ?? attribute.keyAt;
						} else if (read == 2) {
							toggled = attribute.keyAt;
						}
					}
				}
			}
			YamlSpan place = YamlSpan.ofIntIntInt(copy.line, copy.column, 0);
			this.checkToggle(copy, shown ?? (((copy.value != null) || (copy.placeholder != null)) ? place : null), toggled ?? (copy.checked_ ? place : null));
		}
		this._ancestors.add(copy);
		this.drawAll(document, element.children, copy.children);
		this._ancestors.removeAt(this._ancestors.length - 1);
		return copy;
	}

	void count(MockupElement element) {
		if ((++this._drawn) > this._context.limits.maxElements) {
			throw MermaidResourceLimitException("MaxElements", this._drawn, this._context.limits.maxElements, element.line, element.column);
		}
	}

	List<MockupRun> fillRuns(List<MockupRun> runs, MockupElement owner) {
		List<MockupRun> filled = <MockupRun>[];
		List<MockupRun> t20179_l = runs;
		int t20180_n = t20179_l.length;
		for (int t20181_i = 0; t20181_i < t20180_n; t20181_i++) {
			MockupRun run = t20179_l[t20181_i];
			{
				MockupElement? element = null;
				if ((element = run.element) == null) {
					filled.add(MockupRun(this.fill(run.text, owner.line, owner.column), null));
					continue;
				}
				this.count(element!);
				MockupElement copy = MockupElement();
				copy.tag = element!.tag;
				copy.file = element!.file;
				copy.classes = <String>[...element!.classes];
				copy.line = element!.line;
				copy.column = element!.column;
				copy.text = this.fill(element!.text, element!.line, element!.column);
				copy.href = this.fill(element!.href, element!.line, element!.column);
				List<MockupRun>? inner = null;
				if ((inner = element!.runs) != null) {
					copy.runs = this.fillRuns(inner!, element!);
				}
				filled.add(MockupRun(null, copy));
			}
		}
		return filled;
	}

	String? fill(String? text, int line, int column) {
		if ((text == null) || (!text!.contains(String.fromCharCode(36)))) {
			return text;
		}
		int t20184_b = text!.length;
		StringBuffer filled = StringBuffer();
		for (int i = 0; i < text!.length; i++) {
			int c = text!.codeUnitAt(i);
			int next = ((i + 1) < text!.length) ? text!.codeUnitAt(i + 1) : 0;
			if ((c != 36) || (!(((next == 36) || (next == 123)) || MockupParser.isFieldStart(next)))) {
				(filled..writeCharCode(c));
				continue;
			}
			if (next == 36) {
				(filled..writeCharCode(36));
				i++;
				continue;
			}
			Uint16List field_a = emptyU16;
			int field_o = 0;
			int field_n = 0;
			int end = i + 1;
			if (next == 123) {
				int close = text!.indexOf(String.fromCharCode(125), i + 2);
				Uint16List inside_a = (close < 0) ? emptyU16 : chars(text!);
				int inside_o = (close < 0) ? 0 : (i + 2);
				int inside_n = (close < 0) ? 0 : ((close - i) - 2);
				int dot = SpanIndexOf.indexOfCharSpanChar(inside_a, inside_o, inside_n, 46);
				if ((((dot > 0) && MockupParser.isField(inside_a, inside_o, dot)) && MockupParser.isField(inside_a, inside_o + (dot + 1), inside_n - (dot + 1))) && this.isSet(inside_a, inside_o, dot)) {
					(filled..write(this.setField(inside_a, inside_o, dot, inside_a, inside_o + (dot + 1), inside_n - (dot + 1), line, column) ?? ""));
					i = close;
					continue;
				}
				if ((((dot > 0) && (this._scope != null)) && MockupParser.isField(inside_a, inside_o, dot)) && MockupParser.isField(inside_a, inside_o + (dot + 1), inside_n - (dot + 1))) {
					this.unknown(inside_a, inside_o, dot, inside_a, inside_o + dot, inside_n - dot, line, column);
					i = close;
					continue;
				}
				if ((close < 0) || (!MockupParser.isField(inside_a, inside_o, inside_n))) {
					this.failStringStringIntIntInt("InvalidValue", "The text '${text!}' has '\${' with no field and '}' after it. Write \${field}, such as '\${name}', or '\$\$' for a dollar sign.", line, column, 0);
					(filled..writeCharCode(c));
					continue;
				}
				int t20185_o = inside_o;
				int t20186_n = inside_n;
				field_a = inside_a;
				field_o = t20185_o;
				field_n = t20186_n;
				end = close + 1;
			} else {
				while ((end < text!.length) && MockupParser.isFieldPart(text!.codeUnitAt(end))) {
					end++;
				}
				int t20187_o = i + 1;
				int t20188_n = (end - i) - 1;
				field_a = chars(text!);
				field_o = t20187_o;
				field_n = t20188_n;
				if (((((end + 1) < text!.length) && (text!.codeUnitAt(end) == 46)) && MockupParser.isFieldStart(text!.codeUnitAt(end + 1))) && this.isSet(field_a, field_o, field_n)) {
					int memberEnd = end + 1;
					while ((memberEnd < text!.length) && MockupParser.isFieldPart(text!.codeUnitAt(memberEnd))) {
						memberEnd++;
					}
					(filled..write(this.setField(field_a, field_o, field_n, chars(text!), end + 1, (memberEnd - end) - 1, line, column) ?? ""));
					i = memberEnd - 1;
					continue;
				}
			}
			List<String?> value = List<String?>.filled(1, null);
			if (this.tryField(field_a, field_o, field_n, value)) {
				(filled..write(value[0] ?? ""));
			} else {
				this.unknown(field_a, field_o, field_n, chars(text!), end, text!.length - end, line, column);
			}
			i = end - 1;
		}
		return filled.toString();
	}

	bool isSet(Uint16List name_a, int name_o, int name_n) {
		if ((this._document == null) || (this._scope != null)) {
			return false;
		}
		List<MockupDataSet> t20189_l = this._document!.data;
		int t20190_n = t20189_l.length;
		for (int t20191_i = 0; t20191_i < t20190_n; t20191_i++) {
			MockupDataSet set = t20189_l[t20191_i];
			{
				if (CharSpan.sequenceEqual(name_a, name_o, name_n, chars(set.name), 0, set.name.length)) {
					return true;
				}
			}
		}
		return false;
	}

	String? setField(Uint16List name_a, int name_o, int name_n, Uint16List field_a, int field_o, int field_n, int line, int column) {
		String written = "\$${String.fromCharCodes(name_a, name_o, name_o + name_n)}.${String.fromCharCodes(field_a, field_o, field_o + field_n)}";
		MockupDataSet? set = null;
		List<String> records = <String>[];
		List<MockupDataSet> t20192_l = this._document!.data;
		int t20193_n = t20192_l.length;
		for (int t20194_i = 0; t20194_i < t20193_n; t20194_i++) {
			MockupDataSet each = t20192_l[t20194_i];
			{
				if (CharSpan.sequenceEqual(name_a, name_o, name_n, chars(each.name), 0, each.name.length)) {
					set = each;
				}
				if (each.record != null) {
					records.add(each.name);
				}
			}
		}
		MockupRow? record = null;
		if ((record = set!.record) == null) {
			this.failStringStringIntIntInt("UnknownField", "'${written}' reads a field of the set '${set!.name}', which is ${(set!.count == null) ? "a list of rows" : "a number of rows to make up"} and not one record. Read a row's field under an element with 'each: ${set!.name}', as '\$${String.fromCharCodes(field_a, field_o, field_o + field_n)}'. ${MockupParser.records(records)}", line, column, 0);
			return null;
		}
		List<String?> value = List<String?>.filled(1, null);
		if (record!.tryGet(field_a, field_o, field_n, value)) {
			return value[0];
		}
		String t20197_c;
		if (record!.fields.length == 0) {
			t20197_c = "It has no fields.";
		} else {
			List<String?> t20196_a = List<String?>.of(<String?>[...record!.fields], growable: false);
			t20197_c = "Its fields are ${MockupProblems.list(t20196_a, 0, t20196_a.length, "and")}.";
		}
		this.failStringStringIntIntInt("UnknownField", "'${written}' is not a field of the set '${set!.name}'. ${t20197_c}", line, column, 0);
		return null;
	}

	static String records(List<String> records) {
		String t20199_c;
		if (records.length == 0) {
			t20199_c = "The source has no set that is one record.";
		} else {
			List<String?> t20198_a = List<String?>.of(<String?>[...records], growable: false);
			t20199_c = "The sets that are one record are ${MockupProblems.list(t20198_a, 0, t20198_a.length, "and")}.";
		}
		return t20199_c;
	}

	bool tryField(Uint16List field_a, int field_o, int field_n, List<String?> value) {
		MockupUseScope? scope = null;
		if ((scope = this._scope) != null) {
			return scope!.props.tryGet(field_a, field_o, field_n, value);
		}
		for (int i = this._rows.length - 1; i >= 0; i--) {
			if (this._rows[i].$2.tryGet(field_a, field_o, field_n, value)) {
				return true;
			}
		}
		value[0] = null;
		return false;
	}

	void unknown(Uint16List field_a, int field_o, int field_n, Uint16List after_a, int after_o, int after_n, int line, int column) {
		String name = String.fromCharCodes(field_a, field_o, field_o + field_n);
		int member = 0;
		if (((after_n > 1) && (after_a[after_o] == 46)) && MockupParser.isFieldStart(after_a[after_o + 1])) {
			member = 2;
			while ((member < after_n) && MockupParser.isFieldPart(after_a[after_o + member])) {
				member++;
			}
		}
		MockupUseScope? scope = null;
		if ((scope = this._scope) != null) {
			String read = (member > 0) ? "'\$${name}${String.fromCharCodes(after_a, after_o, after_o + member)}' reads a set, and a component sees its props and nothing else. Give the value to a prop on the use, as 'title: \$${name}${String.fromCharCodes(after_a, after_o, after_o + member)}'." : "'\$${name}' is not a prop of ${scope!.component.name}, and a component sees its props and nothing else.";
			this.failStringStringIntIntInt("UnknownProp", "${read} ${MockupParser.propsOf(scope!.component)}", line, column, 0);
		} else if (member > 0) {
			List<String> records = <String>[];
			List<MockupDataSet> t20202_l = (this._document == null) ? (<MockupDataSet>[]) : this._document!.data;
			int t20203_n = t20202_l.length;
			for (int t20204_i = 0; t20204_i < t20203_n; t20204_i++) {
				MockupDataSet set = t20202_l[t20204_i];
				{
					if (set.record != null) {
						records.add(set.name);
					}
				}
			}
			this.failStringStringIntIntInt("UnknownSet", "'\$${name}${String.fromCharCodes(after_a, after_o, after_o + member)}' reads a field of the set '${name}', and the source has no set of that name. ${MockupParser.records(records)}", line, column, 0);
		} else if (this._rows.length == 0) {
			this.failStringStringIntIntInt("UnknownField", "'\$${name}' is outside a repeat, so it has no row to read. Put it under an element with 'each', such as 'each: plans', or write '\$\$${name}' for a dollar sign and the word.", line, column, 0);
		} else {
			this.failStringStringIntIntInt("UnknownField", "'\$${name}' is not a field of the row. ${this.rowFields()}", line, column, 0);
		}
	}

	String rowFields() {
		StringBuffer text = StringBuffer();
		for (int i = this._rows.length - 1; i >= 0; i--) {
			(MockupDataSet, MockupRow) t20205_t = this._rows[i];
			MockupDataSet? set = t20205_t.$1;
			MockupRow? row = t20205_t.$2;
			(((((text..write(((i == (this._rows.length - 1)) ? "The row of '" : ((i == 0) ? ", and the row of '" : ", the row of '")) ?? "")))..write(set!.name ?? "")))..write("' has " ?? ""));
			String t20207_c;
			if (row!.fields.length == 0) {
				t20207_c = "no fields";
			} else {
				List<String?> t20206_a = List<String?>.of(<String?>[...row!.fields], growable: false);
				t20207_c = MockupProblems.list(t20206_a, 0, t20206_a.length, "and");
			}
			(text..write(t20207_c ?? ""));
		}
		return (text..writeCharCode(46)).toString();
	}

	static MockupFile? parseFile(String name, String text, int kind, MockupParseContext context) {
		MockupParser parser = MockupParser.ofCharSpanMockupParseContext(chars(text), 0, text.length, context);
		parser._fileName = name;
		return parser.readFile(name, text, kind);
	}

	MockupFile? readFile(String name, String text, int kind) {
		Int32List line = Int32List(1);
		MermaidValue? value = null;
		if ((value = this.readYaml(line)) == null) {
			return null;
		}
		String kindName = MockupFiles.kindName(kind);
		String keys = (kind == 0) ? "style" : "style, components and use";
		int t20209_p;
		if (!(((t20209_p = value!.kind) == 0) || (t20209_p == 5))) {
			this.failStringStringIntIntInt("Yaml", "A ${kindName}'s body is a mapping of ${keys}, such as 'style: |' with '  .card { padding: 16px }' under it.", line[0] + 1, 1, 0);
			return null;
		}
		MockupFile file = MockupFile(name, text, kind);
		file.palette = "wireframe";
		MockupDocument scratch = MockupDocument();
		int styleLine = line[0];
		int styleColumn = 1;
		for (int i = 0; (value!.kind == 5) && (i < value!.entries.length); i++) {
			(String, MermaidValue) pair = value!.entryAt(i);
			String key = pair.$1;
			MermaidValue entry = pair.$2;
			YamlSpan keySpan = this._spans.key(value!, i);
			YamlSpan valueSpan = this._spans.value(value!, i);
			if (key == "style") {
				int t20210_d = keySpan.line;
				int t20211_d = keySpan.column;
				styleLine = t20210_d;
				styleColumn = t20211_d;
				String? css = null;
				if ((css = this.text(entry, "style", valueSpan)) != null) {
					MockupCssReader.readRules(chars(css!), 0, css!.length, this.textPlace(valueSpan), file.rules, this._context.add, null);
				}
			} else if ((key == "components") && (kind == 1)) {
				this.readComponents(entry, valueSpan, scratch);
			} else if ((key == "use") && (kind == 1)) {
				this.readUses(entry, valueSpan, file.uses);
			} else if (key == "components") {
				this.failStringStringYamlSpan("UnknownKey", "A preset styles the tags and the classes, and defines no components. Put them in a library, which a source names in 'use'.", keySpan);
			} else if (key == "use") {
				this.failStringStringYamlSpan("UnknownKey", "A preset styles the tags and the classes, and uses no library. A source names its libraries in 'use'.", keySpan);
			} else if ((key == "body") || (key == "html")) {
				this.failStringStringYamlSpan("UnknownKey", (kind == 0) ? "A preset styles the tags and the classes, and draws nothing by itself, so it has no '${key}'." : "A library draws nothing by itself, so it has no '${key}'. A source that names it in 'use' draws its components.", keySpan);
			} else {
				String ofSource = (ArrayIndexOf.indexOfStringArrayString(MockupParser.BodyKeys, key) >= 0) ? "'${key}' is a key of a source" : "'${key}' is not a key of a mockup";
				this.failStringStringYamlSpan("UnknownKey", "${ofSource}, and a ${kindName} holds ${keys}.", keySpan);
			}
		}
		List<(MockupElement, List<(String, int, int)>, bool)> t20213_l = this._ins;
		int t20214_n = t20213_l.length;
		for (int t20215_i = 0; t20215_i < t20214_n; t20215_i++) {
			(MockupElement, List<(String, int, int)>, bool) t20216_e = t20213_l[t20215_i];
			List<(String, int, int)> names = t20216_e.$2;
			{
				(String, int, int) t20217_t = names![0];
				String? state = t20217_t.$1;
				int inLine = t20217_t.$2;
				int inColumn = t20217_t.$3;
				this.failStringStringIntIntInt("UnknownState", "'in: ${state!}' names a state of a source, and a library has no states, so the body of its component takes no 'in'. Give 'in' to the use, as '- PlanCard: { in: ${state!} }'.", inLine, inColumn, 0);
			}
		}
		if (kind == 0) {
			this.checkClasses(file, styleLine, styleColumn);
		}
		bool problem = this._failed;
		List<MermaidDiagnostic> t20218_l = this._context.diagnostics;
		int t20219_n = t20218_l.length;
		for (int t20220_i = 0; t20220_i < t20219_n; t20220_i++) {
			MermaidDiagnostic diagnostic = t20218_l[t20220_i];
			{
				problem |= diagnostic.severity == 0;
			}
		}
		if (problem) {
			return null;
		}
		MockupParser.setFileOfRules(file.rules, name);
		List<MockupComponent> t20221_l = scratch.components;
		int t20222_n = t20221_l.length;
		for (int t20223_i = 0; t20223_i < t20222_n; t20223_i++) {
			MockupComponent component = t20221_l[t20223_i];
			{
				MockupParser.setFileOfRules(component.rules, name);
				MockupElement? root = null;
				if ((root = component.root) != null) {
					MockupParser.setFileOfElement(root!, name);
				}
				file.components.add(component);
			}
		}
		return file;
	}

	void checkClasses(MockupFile file, int line, int column) {
		Set<String> named = <String>{};
		List<MockupRule> t20225_l = file.rules;
		int t20226_n = t20225_l.length;
		for (int t20227_i = 0; t20227_i < t20226_n; t20227_i++) {
			MockupRule rule = t20225_l[t20227_i];
			{
				List<MockupSelector> t20228_l = rule.selectors;
				int t20229_n = t20228_l.length;
				for (int t20230_i = 0; t20230_i < t20229_n; t20230_i++) {
					MockupSelector selector = t20228_l[t20230_i];
					{
						List<MockupCompound> t20231_l = selector.compounds;
						int t20232_n = t20231_l.length;
						for (int t20233_i = 0; t20233_i < t20232_n; t20233_i++) {
							MockupCompound compound = t20231_l[t20233_i];
							{
								List<String> t20234_b = compound.classes;
								named.addAll(t20234_b);
							}
						}
					}
				}
			}
		}
		List<String> missing = <String>[];
		List<(List<String?>, String)?> t20235_l = MockupPresets.ClassGroups;
		int t20236_n = t20235_l.length;
		for (int t20237_i = 0; t20237_i < t20236_n; t20237_i++) {
			(List<String?>, String) t20238_e = t20235_l[t20237_i]!;
			List<String?> classes = t20238_e.$1;
			{
				List<String?> t20239_a = classes!;
				int t20240_o = 0;
				int t20241_n = classes!.length;
				for (int t20242_i = 0; t20242_i < t20241_n; t20242_i++) {
					String name = t20239_a[t20240_o + t20242_i]!;
					{
						if (!named.contains(name)) {
							missing.add(".${name}");
						}
					}
				}
			}
		}
		if (missing.length > 0) {
			List<String?> t20243_a = List<String?>.of(<String?>[...missing], growable: false);
			this.failStringStringIntIntInt("InvalidValue", "A preset styles every class a source may use, so a source changes its preset without changing its tree, and this one has no rule for ${MockupProblems.list(t20243_a, 0, t20243_a.length, "and")}. Give each a rule in 'style', such as '${missing[0]} { padding: 4px }'.", line, column, 0);
		}
	}

	static void setFileOfRules(List<MockupRule> rules, String name) {
		List<MockupRule> t20244_l = rules;
		int t20245_n = t20244_l.length;
		for (int t20246_i = 0; t20246_i < t20245_n; t20246_i++) {
			MockupRule rule = t20244_l[t20246_i];
			{
				MockupParser.setFileOfDeclarations(rule.declarations, name);
			}
		}
	}

	static void setFileOfDeclarations(List<MockupDeclaration> declarations, String name) {
		for (int i = 0; i < declarations.length; i++) {
			MockupDeclaration declaration = declarations[i];
			declarations[i] = declaration.in_(name);
		}
	}

	static void setFileOfElement(MockupElement element, String name) {
		MockupParser.setFileOfDeclarations(element.style, name);
		List<MockupElement> t20247_l = element.children;
		int t20248_n = t20247_l.length;
		for (int t20249_i = 0; t20249_i < t20248_n; t20249_i++) {
			MockupElement child = t20247_l[t20249_i];
			{
				MockupParser.setFileOfElement(child, name);
			}
		}
	}

	void readUses(MermaidValue entry, YamlSpan span, List<MockupNamed> into) {
		if (entry.kind == 3) {
			this.addUse(StringTrim.trimString(entry.string), span, into);
			return;
		}
		if (entry.kind == 0) {
			return;
		}
		if (entry.kind != 4) {
			this.failStringStringYamlSpan("InvalidValue", "'use' is a list of the names of libraries, such as 'use: [app]'.", span);
			return;
		}
		for (int i = 0; i < entry.items.length; i++) {
			YamlSpan place = this._spans.item(entry, i);
			if (entry.items[i].kind != 3) {
				this.failStringStringYamlSpan("InvalidValue", "A library of 'use' is a name, such as 'app'.", place);
				continue;
			}
			this.addUse(StringTrim.trimString(entry.items[i].string), place, into);
		}
	}

	void addUse(String name, YamlSpan place, List<MockupNamed> into) {
		if (!CssText.isIdentifier(chars(name), 0, name.length)) {
			this.failStringStringYamlSpan("InvalidValue", "'${name}' is not a library's name. 'use' names libraries the host gives, such as 'use: [app]', and never a path.", place);
			return;
		}
		if (into.any((MockupNamed use) => use.name == name)) {
			this.failStringStringYamlSpan("InvalidValue", "'use' names the library '${name}' twice. Name each library once.", place);
			return;
		}
		into.add(MockupNamed.ofStringIntInt(name, place.line, place.column));
	}

	void resolveFiles(MockupDocument document, bool presetWritten) {
		MockupFiles files = this._context.files;
		document.files = files;
		document.defaultPreset = files.defaultPreset;
		if (!presetWritten) {
			document.preset = files.defaultPreset;
		}
		document.presetFile = files.preset(document.preset);
		List<String> names = <String>[];
		MockupLibrary? standard = null;
		if ((standard = files.library("standard")) != null) {
			document.libraries.add(standard!.file);
		}
		List<String?> t20251_a = files.defaultLibraries;
		int t20252_o = 0;
		int t20253_n = files.defaultLibraries.length;
		for (int t20254_i = 0; t20254_i < t20253_n; t20254_i++) {
			String name = t20251_a[t20252_o + t20254_i]!;
			{
				MockupLibrary? library_ = null;
				if ((library_ = files.library(name)) != null) {
					MockupFiles.merge(library_!, document.libraries, document.visible, names, null, MockupNamed(), document.shadowed);
				}
			}
		}
		List<MockupNamed> t20256_l = document.uses;
		int t20257_n = t20256_l.length;
		for (int t20258_i = 0; t20258_i < t20257_n; t20258_i++) {
			MockupNamed use = t20256_l[t20258_i];
			{
				if (ArrayIndexOf.indexOfStringArrayString(files.defaultLibraries, use.name) >= 0) {
					continue;
				}
				MockupLibrary? library_ = null;
				if ((library_ = files.library(use.name)) == null) {
					this.failStringStringIntIntInt("UnknownLibrary", "'${use.name}' is not a library. ${MockupFiles.librariesSentence(files.libraryNames())}", use.line, use.column, 0);
					continue;
				}
				MockupFiles.merge(library_!, document.libraries, document.visible, names, null, use, document.shadowed);
			}
		}
	}

	static void checkLibrary(MockupLibrary library_, MockupParseContext context) {
		MockupParser parser = MockupParser.ofCharSpanMockupParseContext(chars(library_.file.text), 0, library_.file.text.length, context);
		parser._fileName = library_.file.name;
		parser._library = library_;
		parser.checkFile(library_.file);
	}

	void checkFile(MockupFile file) {
		MockupDocument document = MockupDocument();
		document.components = file.components;
		this.checkUsesMockupDocument(document);
		List<MockupComponent> t20260_l = file.components;
		int t20261_n = t20260_l.length;
		for (int t20262_i = 0; t20262_i < t20261_n; t20262_i++) {
			MockupComponent component = t20260_l[t20262_i];
			{
				MockupElement? root = null;
				if ((root = component.root) == null) {
					continue;
				}
				MockupRow props = MockupRow();
				List<MockupProp> t20264_l = component.props;
				int t20265_n = t20264_l.length;
				for (int t20266_i = 0; t20266_i < t20265_n; t20266_i++) {
					MockupProp prop = t20264_l[t20266_i];
					{
						props.fields.add(prop.name);
						props.values.add("");
					}
				}
				this._scope = MockupUseScope(component, props, root!, null);
				this.checkReadsMockupElement(root!);
				this._scope = null;
			}
		}
	}

	void checkReadsMockupElement(MockupElement element) {
		this._context.checkpoint.check(0, 0);
		this.shown(element);
		this.fill(element.text, element.line, element.column);
		this.fill(element.value, element.line, element.column);
		this.fill(element.placeholder, element.line, element.column);
		this.fill(element.name, element.line, element.column);
		this.fill(element.alt, element.line, element.column);
		this.fill(element.href, element.line, element.column);
		List<MockupRawAttribute> t20267_l = element.raw ?? (<MockupRawAttribute>[]);
		int t20268_n = t20267_l.length;
		for (int t20269_i = 0; t20269_i < t20268_n; t20269_i++) {
			MockupRawAttribute attribute = t20267_l[t20269_i];
			{
				this.fill(attribute.text, attribute.valueAt.line, attribute.valueAt.column);
			}
		}
		List<MockupRawAttribute> t20270_l = element.props ?? (<MockupRawAttribute>[]);
		int t20271_n = t20270_l.length;
		for (int t20272_i = 0; t20272_i < t20271_n; t20272_i++) {
			MockupRawAttribute given = t20270_l[t20272_i];
			{
				this.fill(given.text, given.valueAt.line, given.valueAt.column);
			}
		}
		List<MockupRun>? runs = null;
		if ((runs = element.runs) != null) {
			this.checkReadsListMockupElement(runs!, element);
		}
		List<MockupElement> t20274_l = element.children;
		int t20275_n = t20274_l.length;
		for (int t20276_i = 0; t20276_i < t20275_n; t20276_i++) {
			MockupElement child = t20274_l[t20276_i];
			{
				this.checkReadsMockupElement(child);
			}
		}
	}

	void checkReadsListMockupElement(List<MockupRun> runs, MockupElement owner) {
		List<MockupRun> t20277_l = runs;
		int t20278_n = t20277_l.length;
		for (int t20279_i = 0; t20279_i < t20278_n; t20279_i++) {
			MockupRun run = t20277_l[t20279_i];
			{
				MockupElement? element = null;
				if ((element = run.element) == null) {
					this.fill(run.text, owner.line, owner.column);
					continue;
				}
				this.fill(element!.text, element!.line, element!.column);
				this.fill(element!.href, element!.line, element!.column);
				List<MockupRun>? inner = null;
				if ((inner = element!.runs) != null) {
					this.checkReadsListMockupElement(inner!, element!);
				}
			}
		}
	}

	void readHtml(MermaidValue entry, YamlSpan span, MockupDocument document) {
		if (entry.kind != 3) {
			this.failStringStringYamlSpan("InvalidValue", "'html' is the element tree as HTML text, in a '|' block, such as 'html: |' with '  <h1>Plans</h1>' under it.", span);
			return;
		}
		document.htmlForm = true;
		MockupTextPlace place = this.textPlace(span);
		List<MermaidDiagnostic> problems = <MermaidDiagnostic>[];
		List<HtmlNode> nodes = HtmlReader.read(chars(entry.string), 0, entry.string.length, problems, this._context.limits, place.line, place.column, place.indent, this._context.checkpoint);
		List<MermaidDiagnostic> t20282_l = problems;
		int t20283_n = t20282_l.length;
		for (int t20284_i = 0; t20284_i < t20283_n; t20284_i++) {
			MermaidDiagnostic problem = t20282_l[t20284_i];
			{
				MermaidDiagnostic t20285_new = problem.copy();
				t20285_new.code = "Html";
				this._context.add(t20285_new);
			}
		}
		this._htmlIndent = place.indent;
		this.readHtmlStyles(nodes, document);
		this.readHtmlChildren(this.visible(nodes), document.body, false);
		this._htmlIndent = -1;
	}

	static void readConverted(List<HtmlNode> nodes, List<MockupElement> body, MockupParseContext context, MockupFromHtml converter) {
		MockupParser parser = MockupParser.ofCharSpanMockupParseContext(Uint16List.fromList([]), 0, 0, context);
		parser._converter = converter;
		parser._htmlIndent = 0;
		parser.readHtmlChildren(nodes, body, false);
	}

	void readHtmlStyles(List<HtmlNode> nodes, MockupDocument document) {
		List<HtmlNode> t20286_l = nodes;
		int t20287_n = t20286_l.length;
		for (int t20288_i = 0; t20288_i < t20287_n; t20288_i++) {
			HtmlNode node = t20286_l[t20288_i];
			{
				HtmlElement? element = null;
				if ((element = node is HtmlElement ? node as HtmlElement : null) == null) {
					continue;
				}
				if (!element!.is_("style")) {
					this.readHtmlStyles(element!.children, document);
					continue;
				}
				if (element!.attributes.length > 0) {
					HtmlAttribute attribute = element!.attributes[0];
					this.failStringStringYamlSpan("UnknownAttribute", "A <style> block takes no attribute, and '${attribute.name}' is one. Write its rules alone between <style> and </style>.", MockupParser.keyOf(attribute));
				}
				HtmlText? text = null;
				HtmlNode t20290_p;
				List<HtmlNode> t20289_p;
				if (!(((t20289_p = element!.children) != null) && ((t20289_p.length == 1) && ((text = ((t20290_p = t20289_p[0]) is HtmlText) ? (t20290_p as HtmlText?) : null) != null)))) {
					continue;
				}
				String css = text!.text;
				int line = text!.line;
				int column = text!.column;
				int lineBreak = css.startsWith("\r\n") ? 2 : (css.startsWith(String.fromCharCode(10)) ? 1 : 0);
				if (lineBreak > 0) {
					css = css.substring(lineBreak, css.length);
					line++;
					column = this._htmlIndent + 1;
				}
				int end = css.length;
				int t20291_p;
				while ((end > 0) && (((t20291_p = css.codeUnitAt(end - 1)) == 32) || (t20291_p == 9))) {
					end--;
				}
				if ((end == 0) || (css.codeUnitAt(end - 1) == 10)) {
					css = css.substring(0, end);
				}
				if (css.length == 0) {
					continue;
				}
				MockupCssReader.readRules(chars(css), 0, css.length, MockupTextPlace.ofIntIntInt(line, column, this._htmlIndent), document.rules, this._context.add, null);
				document.styleText = ((document.styleText.length == 0) || document.styleText.endsWith(String.fromCharCode(10))) ? "${document.styleText}${css}" : "${document.styleText}\n${css}";
			}
		}
	}

	List<HtmlNode> visible(List<HtmlNode> nodes) {
		List<HtmlNode> visible = <HtmlNode>[];
		List<HtmlNode> t20292_l = nodes;
		int t20293_n = t20292_l.length;
		for (int t20294_i = 0; t20294_i < t20293_n; t20294_i++) {
			HtmlNode node = t20292_l[t20294_i];
			{
				HtmlElement? element = null;
				if (((element = node is HtmlElement ? node as HtmlElement : null) != null) && (((element!.is_("style") || element!.is_("script")) || element!.is_("template")) || element!.is_("noscript"))) {
					if (!element!.is_("style")) {
						this.failStringStringYamlSpan("UnknownTag", "'<${element!.name}>' is not drawn, because a mockup runs no script. Write what the screen shows as elements, and each state it can be in in 'states'.", MockupParser.tagSpan(element!));
					}
					continue;
				}
				visible.add(node);
			}
		}
		return visible;
	}

	void readHtmlChildren(List<HtmlNode> nodes, List<MockupElement> into, bool keep) {
		int start = -1;
		bool hasText = false;
		for (int i = 0; i < nodes.length; i++) {
			HtmlNode node = nodes[i];
			HtmlText? text = null;
			if ((text = node is HtmlText ? node as HtmlText : null) != null) {
				start = (start < 0) ? i : start;
				hasText |= !MockupParser.isBlank(text!.text);
				continue;
			}
			HtmlElement element = node as HtmlElement;
			if (MockupParser.isInline(element)) {
				start = (start < 0) ? i : start;
				continue;
			}
			this.readHtmlGroup(nodes, start, i, hasText, into, keep);
			start = -1;
			hasText = false;
			this.readHtmlElement(element, into, keep);
		}
		this.readHtmlGroup(nodes, start, nodes.length, hasText, into, keep);
	}

	void readHtmlGroup(List<HtmlNode> nodes, int start, int end, bool hasText, List<MockupElement> into, bool keep) {
		if (start < 0) {
			return;
		}
		if (!hasText) {
			for (int i = start; i < end; i++) {
				HtmlElement? element = null;
				HtmlNode t20295_p;
				if ((element = ((t20295_p = nodes[i]) is HtmlElement) ? (t20295_p as HtmlElement?) : null) != null) {
					this.readHtmlElement(element!, into, keep);
				}
			}
			return;
		}
		int first = start;
		HtmlText? blank = null;
		HtmlNode t20296_p;
		while (((blank = ((t20296_p = nodes[first]) is HtmlText) ? (t20296_p as HtmlText?) : null) != null) && MockupParser.isBlank(blank!.text)) {
			first++;
		}
		HtmlNode place = nodes[first];
		this.countHtmlElement(place.line, place.column);
		MockupElement span = MockupElement();
		span.tag = "span";
		span.line = place.line;
		span.column = place.column;
		span.file = this._fileName;
		bool inline = false;
		for (int i = start; i < end; i++) {
			inline |= nodes[i] is HtmlElement;
		}
		if (inline) {
			span.runs = this.readHtmlRuns(nodes, start, end);
		} else {
			span.text = MockupParser.collapse(MockupParser.joinedText(ListMembers.getRange<HtmlNode>(nodes, start, end - start)));
		}
		into.add(span);
	}

	void readHtmlElement(HtmlElement html, List<MockupElement> into, bool keep) {
		this._context.checkpoint.check(0, 0);
		this.countHtmlElement(html.line, html.column);
		YamlSpan tagSpan = MockupParser.tagSpan(html);
		MockupElement? element = null;
		if ((element = this.readHtmlKey(html, false)) == null) {
			return;
		}
		List<HtmlNode> nodes = this.visible(html.children);
		if (element!.isUse) {
			this.readHtmlUse(html, element!, nodes, keep);
			into.add(element!);
			return;
		}
		YamlSpan? shown = null;
		YamlSpan? toggled = null;
		List<HtmlAttribute> t20299_l = html.attributes;
		int t20300_n = t20299_l.length;
		for (int t20301_i = 0; t20301_i < t20300_n; t20301_i++) {
			HtmlAttribute attribute = t20299_l[t20301_i];
			{
				String name = InvariantCase.toLowerInvariantString(attribute.name);
				YamlSpan keySpan = MockupParser.keyOf(attribute);
				if (name == "id") {
					this.readHtmlId(element!, attribute);
					continue;
				}
				if ((name == "text") || (name == "children")) {
					this.failStringStringYamlSpan("UnknownAttribute", "'${name}' is not an attribute of the html form. Write the element's ${name} between its start tag and its end tag.", keySpan);
					continue;
				}
				int read = this.readCheckedAttribute(element!, element!.tag, name, MermaidValue.fromString(MockupParser.htmlValue(name, attribute)), keySpan, MockupParser.valueOf(attribute));
				if (read == 1) {
					shown = shown ?? keySpan;
				} else if (read == 2) {
					toggled = keySpan;
				}
			}
		}
		this.readHtmlContent(element!, nodes, keep || (element!.tag == "pre"));
		if ((element!.tag == "icon") && CharIsWhiteSpace.isNullOrWhiteSpace(element!.name)) {
			this.failStringStringYamlSpan("InvalidElement", "An icon needs its name, such as '<icon name=\"search\"></icon>'.", tagSpan);
		}
		if (element!.raw == null) {
			this.checkToggle(element!, shown, toggled);
		}
		if (this._converter != null) {
			this._converter!.mapped(html, element!);
		}
		into.add(element!);
	}

	void readHtmlContent(MockupElement element, List<HtmlNode> nodes, bool keep) {
		bool hasText = false;
		bool hasElement = false;
		bool hasBlock = false;
		HtmlNode? place = null;
		List<HtmlNode> t20302_l = nodes;
		int t20303_n = t20302_l.length;
		for (int t20304_i = 0; t20304_i < t20303_n; t20304_i++) {
			HtmlNode node = t20302_l[t20304_i];
			{
				HtmlText? text = null;
				if ((text = node is HtmlText ? node as HtmlText : null) != null) {
					if (!MockupParser.isBlank(text!.text)) {
						hasText = true;
						place = place ?? node;
					}
					continue;
				}
				hasElement = true;
				hasBlock |= !MockupParser.isInline(node as HtmlElement);
				place = place ?? node;
			}
		}
		if (place == null) {
			return;
		}
		YamlSpan at = YamlSpan.ofIntIntInt(place!.line, place!.column, 0);
		if ((element.tag == "textarea") && (!hasElement)) {
			if (element.value != null) {
				this.failStringStringYamlSpan("InvalidElement", "A textarea's value is its text or its 'value' attribute, and this one has both. Keep one.", at);
				return;
			}
			this.readAttribute(element, element.tag, "value", MermaidValue.fromString(MockupParser.joinedText(nodes)), at, at);
			return;
		}
		if ((element.tag == "icon") && (!hasElement)) {
			if (element.name != null) {
				this.failStringStringYamlSpan("InvalidElement", "An icon's name is its text or its 'name' attribute, and this one has both. Keep one.", at);
				return;
			}
			element.name = MockupParser.collapse(MockupParser.joinedText(nodes));
			return;
		}
		if ((element.tag == "select") && hasText) {
			this.failStringStringYamlSpan("InvalidElement", "'select' holds no text. It shows its value, such as '<select value=\"Monthly\"></select>', or its options, such as '<select><option>Monthly</option></select>'.", at);
			return;
		}
		if (element.holdsNothing) {
			this.failStringStringYamlSpan("InvalidElement", MockupParser.htmlHoldsNothing(element.tag), at);
			return;
		}
		if (!hasElement) {
			String text = keep ? MockupParser.joinedText(nodes) : MockupParser.collapse(MockupParser.joinedText(nodes));
			element.text = (text.length == 0) ? null : text;
		} else {
			String t20305_p;
			if ((!hasBlock) && (hasText || ((((((((t20305_p = element.tag) == "p") || (t20305_p == "h1")) || (t20305_p == "h2")) || (t20305_p == "h3")) || (t20305_p == "h4")) || (t20305_p == "h5")) || (t20305_p == "h6")))) {
				element.runs = this.readHtmlRuns(nodes, 0, nodes.length);
			} else {
				this.readHtmlChildren(nodes, element.children, keep);
			}
		}
	}

	static String htmlHoldsNothing(String tag) {
		return (tag == "input") ? "'input' holds no text and no children. It shows its value or its placeholder, such as '<input placeholder=\"Name\">'." : ((tag == "img") ? "'img' holds no text and no children. It shows its alt, such as '<img alt=\"Logo\">'." : ((tag == "progress") ? "'progress' holds no text and no children. It is filled to its value over its max, such as '<progress value=\"3\" max=\"10\"></progress>'." : "'${tag}' holds no text and no children."));
	}

	void readHtmlUse(HtmlElement html, MockupElement use, List<HtmlNode> nodes, bool keep) {
		List<HtmlAttribute> t20306_l = html.attributes;
		int t20307_n = t20306_l.length;
		for (int t20308_i = 0; t20308_i < t20307_n; t20308_i++) {
			HtmlAttribute attribute = t20306_l[t20308_i];
			{
				String name = InvariantCase.toLowerInvariantString(attribute.name);
				YamlSpan keySpan = MockupParser.keyOf(attribute);
				YamlSpan valueSpan = MockupParser.valueOf(attribute);
				if (name == "id") {
					this.readHtmlId(use, attribute);
					continue;
				}
				if (name == "children") {
					this.failStringStringYamlSpan("UnknownAttribute", "'children' is not an attribute of the html form. Write the use's children between its start tag and its end tag.", keySpan);
					continue;
				}
				if (ArrayIndexOf.indexOfStringArrayString(MockupParser.UseAttributes, name) < 0) {
					use.props = use.props ?? (<MockupRawAttribute>[]);
					MockupRawAttribute t20309_new = MockupRawAttribute(attribute.name, attribute.value);
					t20309_new.keyAt = keySpan;
					t20309_new.valueAt = valueSpan;
					use.props!.add(t20309_new);
					continue;
				}
				if (attribute.value.contains(String.fromCharCode(36)) && (((name == "class") || (name == "style")) || (name == "in"))) {
					use.raw = use.raw ?? (<MockupRawAttribute>[]);
					MockupRawAttribute t20310_new = MockupRawAttribute(name, attribute.value);
					t20310_new.keyAt = keySpan;
					t20310_new.valueAt = valueSpan;
					t20310_new.html = true;
					use.raw!.add(t20310_new);
					continue;
				}
				this.readAttribute(use, use.tag, name, MermaidValue.fromString(attribute.value), keySpan, valueSpan);
			}
		}
		HtmlNode? text = null;
		List<HtmlNode> t20311_l = nodes;
		int t20312_n = t20311_l.length;
		for (int t20313_i = 0; t20313_i < t20312_n; t20313_i++) {
			HtmlNode node = t20311_l[t20313_i];
			{
				if (node is HtmlElement) {
					this.readHtmlChildren(nodes, use.children, keep);
					return;
				}
				text = text ?? (MockupParser.isBlank((node as HtmlText).text) ? null : node);
			}
		}
		if (text == null) {
			return;
		}
		YamlSpan at = YamlSpan.ofIntIntInt(text!.line, text!.column, 0);
		if (MockupParser.given(use, "text") != null) {
			this.failStringStringYamlSpan("InvalidElement", "The use of ${use.tag} gives the prop 'text' twice, as an attribute and as its text. Keep one.", at);
			return;
		}
		use.props = use.props ?? (<MockupRawAttribute>[]);
		MockupRawAttribute t20314_new = MockupRawAttribute("text", MockupParser.collapse(MockupParser.joinedText(nodes)));
		t20314_new.keyAt = at;
		t20314_new.valueAt = at;
		use.props!.add(t20314_new);
	}

	List<MockupRun> readHtmlRuns(List<HtmlNode> nodes, int start, int end) {
		List<MockupRun> runs = <MockupRun>[];
		for (int i = start; i < end; i++) {
			HtmlText? text = null;
			HtmlNode t20315_p;
			if ((text = ((t20315_p = nodes[i]) is HtmlText) ? (t20315_p as HtmlText?) : null) != null) {
				String words = MockupParser.collapse(text!.text);
				if (words.length > 0) {
					runs.add(MockupRun(words, null));
				}
			} else {
				MockupElement? run = null;
				if ((run = this.readHtmlRun(nodes[i] as HtmlElement)) != null) {
					runs.add(MockupRun(null, run!));
				}
			}
		}
		return runs;
	}

	MockupElement? readHtmlRun(HtmlElement html) {
		this.countHtmlElement(html.line, html.column);
		YamlSpan tagSpan = MockupParser.tagSpan(html);
		MockupElement? run = null;
		if ((run = this.readHtmlKey(html, true)) == null) {
			return null;
		}
		if ((run!.tag != "br") && (!MockupRun.isRunTag(run!.tag))) {
			return this.noElementStringStringYamlSpan("InvalidElement", "'${run!.tag}' is a box, and a box is not drawn inside a line of text. A run is span, strong, b, em, i, u, s, mark, a, small, code or kbd, and br breaks the line. Give the '${run!.tag}' a line of its own, or make the parent a '.row' to put boxes side by side.", tagSpan);
		}
		List<HtmlAttribute> t20318_l = html.attributes;
		int t20319_n = t20318_l.length;
		for (int t20320_i = 0; t20320_i < t20319_n; t20320_i++) {
			HtmlAttribute attribute = t20318_l[t20320_i];
			{
				String name = InvariantCase.toLowerInvariantString(attribute.name);
				YamlSpan keySpan = MockupParser.keyOf(attribute);
				if (name == "class") {
					this.readAttribute(run!, run!.tag, name, MermaidValue.fromString(attribute.value), keySpan, MockupParser.valueOf(attribute));
				} else if ((name == "href") && (run!.tag == "a")) {
					run!.href = attribute.value;
				} else if (name == "id") {
					this.failStringStringYamlSpan("InvalidElement", "A run has no id, because an animation's target is a box. Give it a class, such as '<${run!.tag} class=\"${attribute.value}\">'.", keySpan);
				} else {
					this.failStringStringYamlSpan("InvalidElement", (run!.tag == "a") ? "A run takes no attribute but class and an a's href, and '${name}' is not one. Style a run with a rule, such as 'p a { color: red }'." : "A run takes no attribute but class, and '${name}' is one. Style it with a rule, such as 'p ${run!.tag} { color: red }'.", keySpan);
				}
			}
		}
		List<HtmlNode> nodes = this.visible(html.children);
		bool inline = false;
		List<HtmlNode> t20321_l = nodes;
		int t20322_n = t20321_l.length;
		for (int t20323_i = 0; t20323_i < t20322_n; t20323_i++) {
			HtmlNode node = t20321_l[t20323_i];
			{
				inline |= node is HtmlElement;
			}
		}
		if (inline) {
			run!.runs = this.readHtmlRuns(nodes, 0, nodes.length);
		} else {
			String? text = null;
			if (((text = MockupParser.collapse(MockupParser.joinedText(nodes))) != null) && (text!.length > 0)) {
				run!.text = text!;
			}
		}
		return run!;
	}

	MockupElement? readHtmlKey(HtmlElement html, bool inLine) {
		YamlSpan span = MockupParser.tagSpan(html);
		if (CharSpan.indexOfAnyCharSpanCharChar(chars(html.name), 0, html.name.length, 35, 46) >= 0) {
			return this.noElementStringStringYamlSpan("UnknownTag", "'${html.name}' is not a tag. In HTML an id and classes are attributes, such as '<div id=\"main\" class=\"card\">'.", span);
		}
		return this.readKey(MockupParser.tagOf(html.name), span, inLine);
	}

	void readHtmlId(MockupElement element, HtmlAttribute attribute) {
		YamlSpan span = MockupParser.valueOf(attribute);
		if (!CssText.isIdentifier(chars(attribute.value), 0, attribute.value.length)) {
			this.failStringStringYamlSpan("InvalidValue", "'${attribute.value}' is not an id. An id is a CSS identifier, such as 'main'.", span);
			return;
		}
		if (!this._ids.add(attribute.value)) {
			this.failStringStringYamlSpan("DuplicateId", "The id '${attribute.value}' is used twice. An id names one element, so use a class for several.", span);
			return;
		}
		element.id = attribute.value;
	}

	void readInWords(MockupElement element, String text, YamlSpan span) {
		List<(String, int, int)> names = <(String, int, int)>[];
		int at = 0;
		while (at < text.length) {
			if (MockupParser.isHtmlSpace(text.codeUnitAt(at))) {
				at++;
				continue;
			}
			int end = at;
			while ((end < text.length) && (!MockupParser.isHtmlSpace(text.codeUnitAt(end)))) {
				end++;
			}
			names.add((text.substring(at, end), span.line, span.column + at));
			at = end;
		}
		if (names.length == 0) {
			this.failStringStringYamlSpan("InvalidValue", "'in' is the names of the states the element is drawn in, separated by spaces, such as in=\"List Dialog\".", span);
			return;
		}
		this._ins.add((element, names, true));
	}

	static String tagOf(String name) {
		String lower = InvariantCase.toLowerInvariantString(name);
		if (!MockupComponent.isName(name)) {
			return lower;
		}
		return ((name == InvariantCase.toUpperInvariantString(name)) && ((ArrayIndexOf.indexOfStringArrayString(MockupParser.Tags, lower) >= 0) || ((lower == "br") || (lower == "slot")))) ? lower : name;
	}

	static bool isInline(HtmlElement element) {
		String tag = MockupParser.tagOf(element.name);
		return (tag == "br") || MockupRun.isRunTag(tag);
	}

	static String htmlValue(String name, HtmlAttribute attribute) {
		return ((((name == "checked") || (name == "selected")) || (name == "open")) && (((!attribute.hasValue) || (attribute.value.length == 0)) || StringIgnoreCase.equalsIgnoreCase(attribute.value, name))) ? "true" : attribute.value;
	}

	void countHtmlElement(int line, int column) {
		if ((++this._elements) > this._context.limits.maxElements) {
			throw MermaidResourceLimitException("MaxElements", this._elements, this._context.limits.maxElements, line, column);
		}
	}

	static String joinedText(List<HtmlNode> nodes) {
		String joined = "";
		List<HtmlNode> t20326_l = nodes;
		int t20327_n = t20326_l.length;
		for (int t20328_i = 0; t20328_i < t20327_n; t20328_i++) {
			HtmlNode node = t20326_l[t20328_i];
			{
				HtmlText? text = null;
				if ((text = node is HtmlText ? node as HtmlText : null) != null) {
					joined = "${joined}${text!.text}";
				}
			}
		}
		return joined;
	}

	static String collapse(String text) {
		int t20329_b = text.length;
		StringBuffer builder = StringBuffer();
		bool space = false;
		String t20330_l = text;
		int t20331_n = t20330_l.length;
		for (int t20332_i = 0; t20332_i < t20331_n; t20332_i++) {
			int c = t20330_l.codeUnitAt(t20332_i);
			{
				if (MockupParser.isHtmlSpace(c)) {
					space = builder.length > 0;
					continue;
				}
				if (space) {
					(builder..writeCharCode(32));
					space = false;
				}
				(builder..writeCharCode(c));
			}
		}
		return builder.toString();
	}

	static bool isBlank(String text) {
		String t20333_l = text;
		int t20334_n = t20333_l.length;
		for (int t20335_i = 0; t20335_i < t20334_n; t20335_i++) {
			int c = t20333_l.codeUnitAt(t20335_i);
			{
				if (!MockupParser.isHtmlSpace(c)) {
					return false;
				}
			}
		}
		return true;
	}

	static bool isHtmlSpace(int c) {
		return ((((c == 32) || (c == 9)) || (c == 10)) || (c == 13)) || (c == 12);
	}

	static YamlSpan tagSpan(HtmlElement element) {
		return YamlSpan.ofIntIntInt(element.line, element.column, element.name.length + 1);
	}

	static YamlSpan keyOf(HtmlAttribute attribute) {
		return YamlSpan.ofIntIntInt(attribute.line, attribute.column, attribute.name.length);
	}

	static YamlSpan valueOf(HtmlAttribute attribute) {
		return YamlSpan.ofIntIntInt(attribute.valueLine, attribute.valueColumn, attribute.valueLength);
	}

	static List<(String, String, String)?> buildBodyKeyTable() {
		return <(String, String, String)?>[("body", "body:\n  - p.note: No plans yet.", "The element tree, a list. Needed, or html"), ("html", "html: |\n  <p class=\"note\">No plans yet.</p>", "The element tree as HTML, in place of body"), ("style", "style: |\n  .note { color: var(--muted) }", "CSS text, in a '|' block"), ("preset", "preset: clean", "${MockupProblems.list(MockupPresets.names.$1, MockupPresets.names.$2, MockupPresets.names.$3, "or")}, or the host's own. wireframe when left out"), ("canvas", "canvas: { width: 480 }", "In px. 800 wide, and as tall as the content, when left out"), ("states", "states: [Empty, List]", "The screen's states. The first is the default"), ("data", "data: { people: 5 }", "Named sets: rows for 'each', a record for \$user.name, or a number of rows made up"), ("fill", "fill: auto", "Makes up a value for each empty input, select and textarea. { seed: 2 } gives others"), ("components", "components: { Chip: { props: { text: x }, body: [span.chip: \$text] } }", "Parts used as tags: '- Chip: Blocked'"), ("use", "use: [app]", "The libraries of components the host gives, by name")];
	}

	static List<String?> buildBodyKeys() {
		List<String?> keys = List<String?>.filled(MockupParser.BodyKeyTable.length, null);
		for (int i = 0; i < keys.length; i++) {
			keys[i] = MockupParser.BodyKeyTable[i]!.$1;
		}
		return keys;
	}

	static List<(List<String?>, String)?> buildTagGroups() {
		return <(List<String?>, String)?>[(<String?>["div"], "A box. It holds text or children"), (<String?>["p", "h1", "h2", "h3", "h4", "h5", "h6", "pre"], "A box of text, wrapped to its width. A heading is bold. pre keeps its lines, in --mono"), (<String?>["header", "nav", "main", "section", "aside", "footer", "article"], "A box, as div"), (<String?>["ul", "ol"], "A list. It holds only li, and draws their markers in its left padding"), (<String?>["li"], "An item of a list, only in a ul or an ol. It holds text or children"), (<String?>["label", "span", "a", "strong", "em", "small"], "A box, as div, in HTML's style: a is a link, strong bold, em italic"), (<String?>["button"], "A box that holds text or children, as a row with its content centred"), (<String?>["input", "select", "textarea"], "A control. It shows its value or its placeholder, and holds nothing"), (<String?>["img"], "A placeholder with crossed lines and its alt. STM never fetches an image"), (<String?>["icon"], "An icon by name, in the text's colour, as '- icon: material-symbols:search'"), (<String?>["hr"], "A line across its parent"), (<String?>["table", "tr", "th", "td"], "A table holds tr, a tr holds th and td, and a cell holds text or children"), (<String?>["b", "i", "u", "s", "mark", "kbd", "code"], "A box, as span: b bold, i italic, u underlined, s struck, mark marked, kbd and code --mono"), (<String?>["blockquote", "figure"], "A box, as div, with a margin of 1em 40px"), (<String?>["figcaption", "form"], "A box, as div. A form submits nothing"), (<String?>["thead", "tbody", "tfoot"], "A group of a table's rows. It holds only tr. A thead comes first and a tfoot last"), (<String?>["fieldset"], "A box with a border, whose first child may be its legend"), (<String?>["legend"], "The title of a fieldset, its first child, drawn on its top border"), (<String?>["option"], "A choice of a select, which holds only options. It holds its text alone"), (<String?>["caption"], "The title of a table, its first child, drawn above its rows"), (<String?>["progress"], "A bar filled to its value over its max, as '- progress: { value: 3, max: 10 }'"), (<String?>["details"], "A box whose first child is its summary. It shows the rest when it is open"), (<String?>["summary"], "The line a details shows when it is closed, its first child"), (<String?>["dialog"], "A box drawn only when it is open")];
	}

	static List<(String, List<String?>, String)?> buildAttributeTable() {
		return <(String, List<String?>, String)?>[("text", <String?>[], "The text, when the element also needs another attribute"), ("children", <String?>[], "The children, when the element also needs another attribute"), ("style", <String?>[], "Declarations for this element alone, as \"width: 120px; color: red\""), ("class", <String?>[], "More classes, separated by spaces"), ("in", <String?>[], "The states it is drawn in, a name or a list, as 'in: [List, Dialog]'"), ("each", <String?>[], "Draws it once for each row of a set of data, as 'each: plans'"), ("if", <String?>[], "Draws it only when the row's field has a value, as 'if: late'"), ("slot", <String?>[], "The slot of the component's use it goes to, as 'slot: actions'"), ("colspan", <String?>["th", "td"], "The number of columns the cell spans"), ("value", <String?>["input", "select", "textarea", "progress"], "What it shows, 'auto' to make one up, or a progress bar's number"), ("placeholder", <String?>["input", "select", "textarea"], "The text it shows dimmed when it has no value"), ("type", <String?>["input"], MockupProblems.list(MockupElement.InputTypes, 0, MockupElement.InputTypes.length, "or")), ("checked", <String?>["input"], "true or false, on a checkbox or a radio"), ("selected", <String?>["option"], "true or false. The option its select shows"), ("max", <String?>["progress"], "A number above 0, 1 by default"), ("open", <String?>["details", "dialog"], "true or false"), ("name", <String?>["icon"], "The icon's name. '- icon: material-symbols:search' gives it too"), ("alt", <String?>["img"], "The words the placeholder shows"), ("href", <String?>["a"], "Where the link goes. It is kept, and draws nothing")];
	}

	static List<String?> buildAttributes() {
		List<String?> names = List<String?>.filled(MockupParser.AttributeTable.length, null);
		for (int i = 0; i < names.length; i++) {
			names[i] = MockupParser.AttributeTable[i]!.$1;
		}
		return names;
	}

	static List<String?> buildReadForEachRow() {
		return <String?>["style", "class", "in", "colspan", "value", "type", "checked", "selected", "max", "open"];
	}

	static List<String?> flatten(List<(List<String?>, String)?> groups) {
		List<String> all = <String>[];
		List<(List<String?>, String)?> t20336_l = groups;
		int t20337_n = t20336_l.length;
		for (int t20338_i = 0; t20338_i < t20337_n; t20338_i++) {
			(List<String?>, String) t20339_e = t20336_l[t20338_i]!;
			List<String?> tags = t20339_e.$1;
			{
				listAddRange(all, tags!.cast<String>());
			}
		}
		return List<String?>.of(<String?>[...all], growable: false);
	}

	static MockupDocument? parse(Uint16List source_a, int source_o, int source_n, MockupParseContext context) {
		MockupParser parser = MockupParser.ofCharSpanMockupParseContext(source_a, source_o, source_n, context);
		return parser.read();
	}

	MockupDocument? read() {
		Int32List line = Int32List(1);
		MermaidValue? value = null;
		if ((value = this.readYaml(line)) == null) {
			return null;
		}
		if (value!.kind == 0) {
			return this.failStringStringIntIntInt("Yaml", "A mockup needs the key 'body' with its elements, or 'html' with them as HTML.", line[0] + 1, 1, 0);
		}
		if (value!.kind != 5) {
			return this.failStringStringIntIntInt("Yaml", "A mockup's body is a mapping with the key 'body', such as 'body:' and under it '  - h1: Plans'.", line[0] + 1, 1, 0);
		}
		MockupDocument document = MockupDocument();
		bool hasBody = false;
		bool presetWritten = false;
		MermaidValue? html = null;
		YamlSpan htmlSpan = YamlSpan();
		for (int i = 0; i < value!.entries.length; i++) {
			(String, MermaidValue) pair = value!.entryAt(i);
			String key = pair.$1;
			MermaidValue entry = pair.$2;
			YamlSpan keySpan = this._spans.key(value!, i);
			YamlSpan valueSpan = this._spans.value(value!, i);
			if (((key == "body") || (key == "html")) && hasBody) {
				this.failStringStringYamlSpan("Yaml", "A mockup's element tree is 'body' or 'html', and this one has both. Keep one.", keySpan);
			} else if (key == "body") {
				hasBody = true;
				this.readChildren(entry, valueSpan, document.body, "body");
			} else if (key == "html") {
				hasBody = true;
				html = entry;
				htmlSpan = valueSpan;
			} else if (key == "style") {
				String? css = null;
				if ((css = this.text(entry, "style", valueSpan)) != null) {
					document.styleText = css!;
					MockupCssReader.readRules(chars(css!), 0, css!.length, this.textPlace(valueSpan), document.rules, this._context.add, null);
				}
			} else if (key == "preset") {
				presetWritten = true;
				this.readPreset(entry, valueSpan, document);
			} else if (key == "canvas") {
				this.readCanvas(entry, valueSpan, document);
			} else if (key == "states") {
				this.readStates(entry, valueSpan, document);
			} else if (key == "data") {
				this.readData(entry, valueSpan, document);
			} else if (key == "fill") {
				this.readFill(entry, valueSpan, document);
			} else if (key == "components") {
				this.readComponents(entry, valueSpan, document);
			} else if (key == "use") {
				this.readUses(entry, valueSpan, document.uses);
			} else {
				this.failStringStringYamlSpan("UnknownKey", "'${key}' is not a key of a mockup. The keys are ${MockupProblems.list(MockupParser.BodyKeys, 0, MockupParser.BodyKeys.length, "and")}.", keySpan);
			}
		}
		MermaidValue? tree = null;
		if ((tree = html) != null) {
			this.readHtml(tree!, htmlSpan, document);
		} else if (!hasBody) {
			this.failStringStringIntIntInt("Yaml", "A mockup needs the key 'body' with its elements, or 'html' with them as HTML.", line[0] + 1, 1, 0);
		}
		this.resolveFiles(document, presetWritten);
		this.checkUsesMockupDocument(document);
		this.checkRepeatIds(document.body, false);
		int found = this._context.diagnostics.length;
		this.checkParents(document.body, null);
		bool placed = this._context.diagnostics.length == found;
		this.resolveStates(document);
		this.drawAndCheck(document, placed);
		if (document.data.length > 0) {
			document.source = String.fromCharCodes(this.source_a, this._source_o, this._source_o + this._source_n);
		}
		List<MermaidDiagnostic> t20345_l = this._context.diagnostics;
		int t20346_n = t20345_l.length;
		for (int t20347_i = 0; t20347_i < t20346_n; t20347_i++) {
			MermaidDiagnostic diagnostic = t20345_l[t20347_i];
			{
				if (diagnostic.severity == 0) {
					return null;
				}
			}
		}
		return this._failed ? null : document;
	}

	MermaidValue? readYaml(Int32List line) {
		int start = this._context.bodyStart + "mockup".length;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.source_a, this._source_o + start, this._source_n - start, 10);
		int yamlStart = (lineEnd < 0) ? this._source_n : ((start + lineEnd) + 1);
		(int, int) t20348_t = this.placeOf(start);
		int place_1 = t20348_t.$1;
		int place_2 = t20348_t.$2;
		line[0] = place_1;
		int column = place_2;
		int t20349_s = (lineEnd < 0) ? this._source_n : (start + lineEnd);
		int t20350_p = CharSpan.trimCharSpan(this.source_a, this._source_o + start, t20349_s - start);
		int t20351_o = t20350_p ~/ 67108864;
		int t20352_n = t20350_p % 67108864;
		Uint16List rest_a = this.source_a;
		int rest_o = t20351_o;
		int rest_n = t20352_n;
		if ((rest_n > 0) && (rest_a[rest_o] != 35)) {
			this.failStringStringIntIntInt("Yaml", "The keyword line holds only 'mockup'. The body starts on the next line.", line[0], column, 0);
			return null;
		}
		List<MermaidDiagnostic> problems = <MermaidDiagnostic>[];
		MermaidValue? value = YamlReader.read(this.source_a, this._source_o + yamlStart, this._source_n - yamlStart, problems, this._context.limits, line[0] + 1, 1, this._context.checkpoint, this._spans, true, null);
		List<MermaidDiagnostic> t20353_l = problems;
		int t20354_n = t20353_l.length;
		for (int t20355_i = 0; t20355_i < t20354_n; t20355_i++) {
			MermaidDiagnostic problem = t20353_l[t20355_i];
			{
				MermaidDiagnostic? t20356_p;
				if ((t20356_p = this.unquoted(problem)) != null) {
					this._context.add(t20356_p!);
				} else {
					MermaidDiagnostic t20357_new = problem.copy();
					t20357_new.code = "Yaml";
					this._context.add(t20357_new);
				}
			}
		}
		return value;
	}

	void drawAndCheck(MockupDocument document, bool placed) {
		int resolved = this._ins.length;
		this.draw(document);
		if (!(identical(document.drawn, document.body))) {
			if (placed) {
				this._onePerPlace = <(String?, int, int)>{};
				this.checkParents(document.drawn, null);
				this._onePerPlace = null;
			}
			this.resolveIns(document, resolved);
		}
	}

	static MockupDataSet? readGiven(String name, String text, MockupParseContext context) {
		MockupParser parser = MockupParser.ofCharSpanMockupParseContext(chars(text), 0, text.length, context);
		parser._prefix = "In the set '${name}' the host gives: ";
		return parser.readGivenSet(name);
	}

	MockupDataSet? readGivenSet(String name) {
		List<MermaidDiagnostic> problems = <MermaidDiagnostic>[];
		MermaidValue? value = YamlReader.read(this.source_a, this._source_o, this._source_n, problems, this._context.limits, 1, 1, this._context.checkpoint, this._spans, true, null);
		List<MermaidDiagnostic> t20358_l = problems;
		int t20359_n = t20358_l.length;
		for (int t20360_i = 0; t20360_i < t20359_n; t20360_i++) {
			MermaidDiagnostic problem = t20358_l[t20360_i];
			{
				this.failStringStringIntIntInt("Yaml", problem.message, problem.line, problem.column, problem.length);
			}
		}
		MockupDataSet? set = (value == null) ? null : this.readSet(name, value!, YamlSpan.ofIntIntInt(1, 1, 0));
		return this._failed ? null : set;
	}

	static MockupDocument? redraw(MockupDocument written, List<MockupDataSet> data, MockupParseContext context) {
		MockupDocument t20361_new = MockupDocument();
		t20361_new.body = written.body;
		t20361_new.components = written.components;
		t20361_new.data = data;
		t20361_new.rules = written.rules;
		t20361_new.states = written.states;
		t20361_new.uses = written.uses;
		t20361_new.libraries = written.libraries;
		t20361_new.visible = written.visible;
		t20361_new.shadowed = written.shadowed;
		MockupDocument document = written.copyPreambleTo<MockupDocument>(t20361_new);
		document.styleText = written.styleText;
		document.preset = written.preset;
		document.defaultPreset = written.defaultPreset;
		document.presetFile = written.presetFile;
		document.files = written.files;
		document.canvasWidth = written.canvasWidth;
		document.canvasHeight = written.canvasHeight;
		document.fillSeed = written.fillSeed;
		document.source = written.source;
		document.htmlForm = written.htmlForm;
		MockupParser parser = MockupParser.ofCharSpanMockupParseContext(chars(written.source ?? ""), 0, (written.source ?? "").length, context);
		parser.drawAndCheck(document, true);
		return parser._failed ? null : document;
	}

	void readStates(MermaidValue entry, YamlSpan span, MockupDocument document) {
		if ((entry.kind != 4) || (entry.items.length == 0)) {
			this.failStringStringYamlSpan("InvalidValue", "'states' is a list of names, such as 'states: [Empty, List]'.", span);
			return;
		}
		for (int i = 0; i < entry.items.length; i++) {
			YamlSpan place = this._spans.item(entry, i);
			String name = (entry.items[i].kind == 3) ? StringTrim.trimString(entry.items[i].string) : "";
			String slug = MockupState.slugOf(name);
			if (slug.length == 0) {
				this.failStringStringYamlSpan("InvalidValue", "A state's name has a letter or a digit, such as Empty.", place);
				continue;
			}
			MockupState? same = null;
			if ((same = ListMembers.find<MockupState>(document.states, (MockupState s) => s.slug == slug)) != null) {
				this.failStringStringYamlSpan("InvalidValue", "The states '${same!.name}' and '${name}' give the same class, state-${slug}. Rename one.", place);
				continue;
			}
			document.states.add(MockupState(name, slug));
		}
	}

	void readIn(MockupElement element, MermaidValue value, YamlSpan span) {
		if ((this._htmlIndent >= 0) && (value.kind == 3)) {
			this.readInWords(element, value.string, span);
			return;
		}
		List<(String, int, int)> names = <(String, int, int)>[];
		if (value.kind == 3) {
			names.add((StringTrim.trimString(value.string), span.line, span.column));
		} else if (value.kind == 4) {
			for (int i = 0; i < value.items.length; i++) {
				YamlSpan place = this._spans.item(value, i);
				names.add(((value.items[i].kind == 3) ? StringTrim.trimString(value.items[i].string) : "", place.line, place.column));
			}
		}
		if (names.length == 0) {
			this.failStringStringYamlSpan("InvalidValue", "'in' is a state's name or a list of them, such as 'in: Dialog' or 'in: [List, Dialog]'.", span);
			return;
		}
		this._ins.add((element, names, false));
	}

	void resolveStates(MockupDocument document) {
		String states = this.resolveIns(document, 0);
		List<MockupRule> t20363_l = document.rules;
		int t20364_n = t20363_l.length;
		for (int t20365_i = 0; t20365_i < t20364_n; t20365_i++) {
			MockupRule rule = t20363_l[t20365_i];
			{
				List<MockupSelector> t20366_l = rule.selectors;
				int t20367_n = t20366_l.length;
				for (int t20368_i = 0; t20368_i < t20367_n; t20368_i++) {
					MockupSelector selector = t20366_l[t20368_i];
					{
						List<MockupCompound> t20369_l = selector.compounds;
						int t20370_n = t20369_l.length;
						for (int t20371_i = 0; t20371_i < t20370_n; t20371_i++) {
							MockupCompound compound = t20369_l[t20371_i];
							{
								this.checkStateClasses(compound, document, rule, states);
							}
						}
					}
				}
			}
		}
	}

	String resolveIns(MockupDocument document, int from) {
		List<String?> names = List<String?>.of(<String?>[...document.states.map((MockupState s) => s.name).toList()], growable: false);
		String states = (names.length == 0) ? "The source has no states. List them in 'states', such as 'states: [Empty, List]'." : "The states are ${MockupProblems.list(names, 0, names.length, "and")}.";
		for (int i = from; i < this._ins.length; i++) {
			(MockupElement, List<(String, int, int)>, bool) t20372_t = this._ins[i];
			MockupElement? element = t20372_t.$1;
			List<(String, int, int)>? written = t20372_t.$2;
			bool html = t20372_t.$3;
			element!.in_ = <String>[];
			List<(String, int, int)> t20373_l = written!;
			int t20374_n = t20373_l.length;
			for (int t20375_i = 0; t20375_i < t20374_n; t20375_i++) {
				(String, int, int) t20376_e = t20373_l[t20375_i];
				String name = t20376_e.$1;
				int line = t20376_e.$2;
				int column = t20376_e.$3;
				{
					MockupState? state = null;
					if ((state = ListMembers.find<MockupState>(document.states, (MockupState s) => s.name == name!) ?? (html ? ListMembers.find<MockupState>(document.states, (MockupState s) => s.slug == name!) : null)) != null) {
						element!.in_!.add(state!.slug);
					} else {
						this.failStringStringIntIntInt("UnknownState", "'${name!}' is not a state. ${states}", line, column, 0);
					}
				}
			}
		}
		return states;
	}

	void checkStateClasses(MockupCompound compound, MockupDocument document, MockupRule rule, String states) {
		List<String> t20378_l = compound.classes;
		int t20379_n = t20378_l.length;
		for (int t20380_i = 0; t20380_i < t20379_n; t20380_i++) {
			String name = t20378_l[t20380_i];
			{
				if (name.startsWith("state-") && (ListMembers.find<MockupState>(document.states, (MockupState s) => s.class_ == name) == null)) {
					this.failStringStringIntIntInt("UnknownState", "The class '.${name}' names no state. ${states}", rule.line, rule.column, 0);
				}
			}
		}
		List<MockupCompound> t20381_l = compound.not;
		int t20382_n = t20381_l.length;
		for (int t20383_i = 0; t20383_i < t20382_n; t20383_i++) {
			MockupCompound not = t20381_l[t20383_i];
			{
				this.checkStateClasses(not, document, rule, states);
			}
		}
	}

	void checkParents(List<MockupElement> elements, MockupElement? parent) {
		bool rowsSeen = false;
		bool footSeen = false;
		String? file = this._fileName;
		for (int index = 0; index < elements.length; index++) {
			MockupElement element = elements[index];
			String tag = element.tag;
			this._fileName = element.file;
			if (element.isUse || ((parent != null) && (parent!.isUse == true))) {
				this.checkParents(element.children, element);
				continue;
			}
			String? owner = null;
			if (((owner = MockupParser.firstChildOf(tag)) != null) && ((((parent == null) ? null : parent!.tag) != owner!) || (index != 0))) {
				this.failStringStringIntIntInt("InvalidElement", "${MockupParser.firstChildReason(tag)}, so it is the first child of a ${owner!}, and its parent is ${MockupParser.parent(parent)}. Put it first under a ${owner!}, such as '- ${owner!}:' with '- ${tag}: ${element.text ?? MockupParser.firstChildExample(tag)}' under it.", element.line, element.column, 0);
			}
			MockupElement t20387_p;
			List<MockupElement> t20386_p;
			if (((tag == "details") && ((element.children.length == 0) || (element.children[0].tag != "summary"))) && (!(((t20386_p = element.children) != null) && ((t20386_p.length >= 1) && (((t20387_p = t20386_p[0]) != null) && (t20387_p.isUse == true)))))) {
				this.failStringStringIntIntInt("InvalidElement", "A details needs a 'summary' as its first child, the line it shows when it is closed, such as '- summary: Advanced'. What it shows when it is open comes after.", element.line, element.column, 0);
			}
			if ((tag == "option") && (((parent == null) ? null : parent!.tag) != "select")) {
				this.failStringStringIntIntInt("InvalidElement", "An 'option' is a choice of a select, and its parent is ${MockupParser.parent(parent)}. Put it under a select, such as '- select:' with '- option: ${element.text ?? "Monthly"}' under it.", element.line, element.column, 0);
			} else if ((((parent == null) ? null : parent!.tag) == "select") && (tag != "option")) {
				this.failStringStringIntIntInt("InvalidElement", "A select holds only 'option' children, and '${tag}' is not one. Put it beside the select.", element.line, element.column, 0);
			}
			if ((tag == "option") && (element.children.length > 0)) {
				this.failStringStringIntIntInt("InvalidElement", "An 'option' holds its text alone, which is the value its select shows, such as '- option: Monthly'.", element.line, element.column, 0);
			}
			if ((tag == "select") && (element.children.length > 0)) {
				this.checkOptions(element);
			}
			String? t20389_p = null;
			if ((tag == "tr") && (!(((((t20389_p = (parent == null) ? null : parent!.tag) == "table") || (t20389_p == "thead")) || (t20389_p == "tbody")) || (t20389_p == "tfoot")))) {
				this.failStringStringIntIntInt("InvalidElement", "A 'tr' is a row of a table, and its parent is ${MockupParser.parent(parent)}. Put it under a table, such as '- table:' with '- tr:' under it.", element.line, element.column, 0);
			} else if (MockupParser.isRowGroup(tag) && (((parent == null) ? null : parent!.tag) != "table")) {
				this.failStringStringIntIntInt("InvalidElement", "A '${tag}' groups the rows of a table, and its parent is ${MockupParser.parent(parent)}. Put it under a table, such as '- table:' with '- ${tag}:' under it.", element.line, element.column, 0);
			} else if (((tag == "th") || (tag == "td")) && (((parent == null) ? null : parent!.tag) != "tr")) {
				this.failStringStringIntIntInt("InvalidElement", "A '${tag}' is a cell of a row, and its parent is ${MockupParser.parent(parent)}. Put it under a row, such as '- tr:' with '- ${tag}: Plan' under it.", element.line, element.column, 0);
			} else if ((((((parent == null) ? null : parent!.tag) == "table") && (tag != "tr")) && (tag != "caption")) && (!MockupParser.isRowGroup(tag))) {
				this.failStringStringIntIntInt("InvalidElement", "A table holds only a 'caption', 'tr' rows and the groups 'thead', 'tbody' and 'tfoot', and '${tag}' is not one. Put it in a cell, such as '- tr:' with '- td:' under it and the '${tag}' under that.", element.line, element.column, 0);
			} else if (MockupParser.isRowGroup((parent == null) ? null : parent!.tag) && (tag != "tr")) {
				this.failStringStringIntIntInt("InvalidElement", "A '${parent!.tag}' holds only 'tr' rows, and '${tag}' is not one. Put it in a cell, such as '- tr:' with '- td:' under it and the '${tag}' under that.", element.line, element.column, 0);
			} else if ((((parent == null) ? null : parent!.tag) == "tr") && (!((tag == "th") || (tag == "td")))) {
				this.failStringStringIntIntInt("InvalidElement", "A row holds only 'th' and 'td' cells, and '${tag}' is not one. Put it in a cell, such as '- td:' with the '${tag}' under it.", element.line, element.column, 0);
			} else if (((((parent == null) ? null : parent!.tag) == "table") && (tag == "thead")) && rowsSeen) {
				this.failStringStringIntIntInt("InvalidElement", "A 'thead' is drawn at the top of its table, so it comes first. Move it above the table's rows and groups.", element.line, element.column, 0);
			} else if ((((parent == null) ? null : parent!.tag) == "table") && footSeen) {
				this.failStringStringIntIntInt("InvalidElement", "A 'tfoot' is drawn at the bottom of its table, so it comes last. Move it below the table's rows and groups.", element.line, element.column, 0);
			}
			if ((((parent == null) ? null : parent!.tag) == "table") && (tag != "caption")) {
				rowsSeen = true;
				footSeen |= tag == "tfoot";
			}
			String? t20390_p = null;
			if ((tag == "li") && (!(((t20390_p = (parent == null) ? null : parent!.tag) == "ul") || (t20390_p == "ol")))) {
				this.failStringStringIntIntInt("InvalidElement", "An 'li' is an item of a list, and its parent is ${MockupParser.parent(parent)}. Put it under a list, such as '- ul:' with '- li: ${element.text ?? "Plan"}' under it.", element.line, element.column, 0);
			} else {
				String? t20391_p;
				if ((((t20391_p = (parent == null) ? null : parent!.tag) == "ul") || (t20391_p == "ol")) && (tag != "li")) {
					this.failStringStringIntIntInt("InvalidElement", "A list holds only 'li' items, and '${tag}' is not one. Put it in an item, such as '- li:' with the '${tag}' under it.", element.line, element.column, 0);
				}
			}
			if ((((tag == "table") || (tag == "tr")) || MockupParser.isRowGroup(tag)) && ((element.text != null) || (element.runs != null))) {
				this.failStringStringIntIntInt("InvalidElement", "A '${tag}' holds no text. Put the text in a cell, such as '- td: ${element.text ?? "Plan"}'.", element.line, element.column, 0);
			} else if (((tag == "ul") || (tag == "ol")) && ((element.text != null) || (element.runs != null))) {
				this.failStringStringIntIntInt("InvalidElement", "A '${tag}' holds no text. Put the text in an item, such as '- li: ${element.text ?? "Plan"}'.", element.line, element.column, 0);
			}
			this.checkParents(element.children, element);
		}
		this._fileName = file;
	}

	static String? firstChildOf(String tag) {
		return (tag == "caption") ? "table" : ((tag == "legend") ? "fieldset" : ((tag == "summary") ? "details" : null));
	}

	static String firstChildReason(String tag) {
		return (tag == "caption") ? "A 'caption' is the title of a table, drawn above its rows" : ((tag == "legend") ? "A 'legend' is the title of a fieldset, drawn on its top border" : "A 'summary' is the line a details shows when it is closed");
	}

	static String firstChildExample(String tag) {
		return (tag == "caption") ? "Plans" : ((tag == "legend") ? "Account" : "Advanced");
	}

	void checkOptions(MockupElement select) {
		if ((select.value != null) || (select.placeholder != null)) {
			String attribute = (select.value != null) ? "value" : "placeholder";
			this.failStringStringIntIntInt("InvalidElement", "A select with options shows the selected one, and this one has a ${attribute} too. Pick one: drop the ${attribute} and write 'selected: true' on the option to show, or drop the options.", select.line, select.column, 0);
		}
		bool selected = false;
		List<MockupElement> t20392_l = select.children;
		int t20393_n = t20392_l.length;
		for (int t20394_i = 0; t20394_i < t20393_n; t20394_i++) {
			MockupElement option = t20392_l[t20394_i];
			{
				if (option.selected && selected) {
					this.failStringStringIntIntInt("InvalidElement", "A select shows one option, and a second one is selected. Write 'selected: true' on one option only.", option.line, option.column, 0);
				}
				selected |= option.selected;
			}
		}
	}

	static bool isRowGroup(String? tag) {
		return ((tag == "thead") || (tag == "tbody")) || (tag == "tfoot");
	}

	static String parent(MockupElement? parent) {
		return (parent == null) ? "the canvas" : "'${parent!.tag}'";
	}

	void readPreset(MermaidValue entry, YamlSpan span, MockupDocument document) {
		String? name = null;
		if ((name = this.text(entry, "preset", span)) == null) {
			return;
		}
		if (this._context.files.preset(name!) == null) {
			List<String?> t20396_a = this._context.files.presetNames();
			this.failStringStringYamlSpan("UnknownPreset", "'${name!}' is not a preset. The presets are ${MockupProblems.list(t20396_a, 0, t20396_a.length, "and")}.", span);
			return;
		}
		document.preset = name!;
	}

	void readCanvas(MermaidValue entry, YamlSpan span, MockupDocument document) {
		if (entry.kind != 5) {
			this.failStringStringYamlSpan("InvalidValue", "'canvas' is a mapping, such as 'canvas: { width: 720 }'.", span);
			return;
		}
		for (int i = 0; i < entry.entries.length; i++) {
			(String, MermaidValue) pair = entry.entryAt(i);
			String key = pair.$1;
			MermaidValue value = pair.$2;
			YamlSpan keySpan = this._spans.key(entry, i);
			YamlSpan valueSpan = this._spans.value(entry, i);
			if (!((key == "width") || (key == "height"))) {
				this.failStringStringYamlSpan("UnknownKey", "'${key}' is not a key of 'canvas'. The keys are width and height.", keySpan);
				continue;
			}
			Float64List pixels = Float64List(1);
			if ((((value.kind != 3) || (!(doubleTryParse(value.string, 32, pixels)))) || (pixels[0] <= 0.0)) || (pixels[0] > 100000.0)) {
				this.failStringStringYamlSpan("InvalidValue", "The canvas's ${key} is a number of pixels above 0, such as 720.", valueSpan);
				continue;
			}
			if (key == "width") {
				document.canvasWidth = pixels[0];
			} else {
				document.canvasHeight = pixels[0];
			}
		}
	}

	void readChildren(MermaidValue list, YamlSpan span, List<MockupElement> into, String owner) {
		if (list.kind == 0) {
			return;
		}
		if (list.kind != 4) {
			this.failStringStringYamlSpan("InvalidElement", "The children of '${owner}' are a list, with one '- tag: ...' line for each element.", span);
			return;
		}
		for (int i = 0; i < list.items.length; i++) {
			this._context.checkpoint.check(0, 0);
			MermaidValue item = list.items[i];
			YamlSpan itemSpan = this._spans.item(list, i);
			if (item.kind == 3) {
				MockupElement? bare = null;
				if ((bare = this.readElement(item.string, MermaidValue.null_, itemSpan, itemSpan)) != null) {
					into.add(bare!);
				}
				continue;
			}
			if ((item.kind != 5) || (item.entries.length != 1)) {
				this.failStringStringYamlSpan("InvalidElement", "An element is one key and its value, such as '- div.card: Draft the plan'. Its attributes and children are indented under the key.", itemSpan);
				continue;
			}
			(String, MermaidValue) pair = item.entryAt(0);
			String key = pair.$1;
			MermaidValue value = pair.$2;
			MockupElement? element = null;
			if ((element = this.readElement(key, value, this._spans.key(item, 0), this._spans.value(item, 0))) != null) {
				into.add(element!);
			}
		}
	}

	MockupElement? readElement(String key, MermaidValue value, YamlSpan keySpan, YamlSpan valueSpan) {
		if ((++this._elements) > this._context.limits.maxElements) {
			throw MermaidResourceLimitException("MaxElements", this._elements, this._context.limits.maxElements, keySpan.line, keySpan.column);
		}
		MockupElement? element = null;
		if ((element = this.readKey(key, keySpan, false)) == null) {
			return null;
		}
		if (element!.tag == "slot") {
			this.readSlot(element!, value, valueSpan);
			return element!;
		}
		if (element!.isUse) {
			this.readUse(element!, key, value, valueSpan);
			return element!;
		}
		int t20400_s = value.kind;
		if (t20400_s == 0) {
		} else if ((t20400_s == 3) && (element!.tag == "icon")) {
			element!.name = value.string;
		} else if ((t20400_s == 3) && (element!.tag == "select")) {
			this.failStringStringYamlSpan("InvalidElement", "'select' holds no text. It shows its value, such as '- select: { value: Monthly }', or its options, such as '- select:' with '- option: Monthly' under it.", valueSpan);
		} else if (((t20400_s == 3) && element!.holdsNothing) || ((t20400_s == 4) && element!.holdsNothing)) {
			this.failStringStringYamlSpan("InvalidElement", MockupParser.holdsNothing(element!.tag), valueSpan);
		} else if (t20400_s == 3) {
			element!.text = value.string;
		} else if ((t20400_s == 4) && MockupParser.isRuns(element!.tag, value)) {
			element!.runs = <MockupRun>[];
			this.readRuns(value, valueSpan, element!.runs!);
		} else if (t20400_s == 4) {
			this.readChildren(value, valueSpan, element!.children, key);
		} else if (t20400_s == 5) {
			this.readAttributes(element!, key, value);
		}
		if ((element!.tag == "icon") && CharIsWhiteSpace.isNullOrWhiteSpace(element!.name)) {
			this.failStringStringYamlSpan("InvalidElement", "An icon needs its name, such as '- icon: search' or '- icon: { name: search }'.", keySpan);
		}
		return element!;
	}

	static bool isRuns(String tag, MermaidValue list) {
		if (((((((tag == "p") || (tag == "h1")) || (tag == "h2")) || (tag == "h3")) || (tag == "h4")) || (tag == "h5")) || (tag == "h6")) {
			return true;
		}
		List<MermaidValue> t20401_l = list.items;
		int t20402_n = t20401_l.length;
		for (int t20403_i = 0; t20403_i < t20402_n; t20403_i++) {
			MermaidValue item = t20401_l[t20403_i];
			{
				if (item.kind == 3) {
					return true;
				}
			}
		}
		return false;
	}

	void readRuns(MermaidValue list, YamlSpan span, List<MockupRun> into) {
		for (int i = 0; i < list.items.length; i++) {
			this._context.checkpoint.check(0, 0);
			MermaidValue item = list.items[i];
			YamlSpan itemSpan = this._spans.item(list, i);
			if (item.kind == 3) {
				into.add(MockupRun(item.string, null));
				continue;
			}
			if ((item.kind != 5) || (item.entries.length != 1)) {
				this.failStringStringIntIntInt("InvalidElement", "A run is a text, such as '- Ship the editor by', or one key and its value, such as '- strong: Friday'.", (itemSpan.line == 0) ? span.line : itemSpan.line, (itemSpan.line == 0) ? span.column : itemSpan.column, 0);
				continue;
			}
			(String, MermaidValue) pair = item.entryAt(0);
			MockupElement? run = null;
			if ((run = this.readRun(pair.$1, pair.$2, this._spans.key(item, 0), this._spans.value(item, 0))) != null) {
				into.add(MockupRun(null, run!));
			}
		}
	}

	MockupElement? readRun(String key, MermaidValue value, YamlSpan keySpan, YamlSpan valueSpan) {
		if ((++this._elements) > this._context.limits.maxElements) {
			throw MermaidResourceLimitException("MaxElements", this._elements, this._context.limits.maxElements, keySpan.line, keySpan.column);
		}
		MockupElement? run = null;
		if ((run = this.readKey(key, keySpan, true)) == null) {
			return null;
		}
		if ((run!.tag != "br") && (!MockupRun.isRunTag(run!.tag))) {
			return this.noElementStringStringYamlSpan("InvalidElement", "'${run!.tag}' is a box, and a box is not drawn inside a line of text. A run is span, strong, b, em, i, u, s, mark, a, small, code or kbd, and br breaks the line. Give the '${run!.tag}' a line of its own, or make the parent a '.row' to put boxes side by side.", keySpan);
		}
		if (run!.id != null) {
			return this.noElementStringStringYamlSpan("InvalidElement", "A run has no id, because an animation's target is a box. Give it a class, such as '${run!.tag}.${run!.id!}'.", keySpan);
		}
		if (run!.tag == "br") {
			if (value.kind != 0) {
				this.failStringStringYamlSpan("InvalidElement", "A 'br' holds nothing, because it only breaks the line. Write it as '- br:', and put the text after it in a run of its own.", valueSpan);
			}
			return run!;
		}
		int t20406_s = value.kind;
		if (t20406_s == 3) {
			run!.text = value.string;
		} else if (t20406_s == 4) {
			run!.runs = <MockupRun>[];
			this.readRuns(value, valueSpan, run!.runs!);
		} else if (t20406_s == 5) {
			for (int i = 0; i < value.entries.length; i++) {
				(String, MermaidValue) pair = value.entryAt(i);
				YamlSpan place = this._spans.key(value, i);
				YamlSpan span = this._spans.value(value, i);
				String t20407_p;
				if ((run!.tag != "a") || (!(((t20407_p = pair.$1) == "text") || (t20407_p == "href")))) {
					this.failStringStringYamlSpan("InvalidElement", (run!.tag == "a") ? "A run takes no attribute but an a's text and href, and '${pair.$1}' is not one. Style a run with a rule, such as 'p a { color: red }'." : "A run takes no attribute, and '${pair.$1}' is one. Write its text after its key, such as '- ${run!.tag}: Friday', and style it with a rule, such as 'p ${run!.tag} { color: red }'.", place);
				} else if (pair.$1 == "href") {
					run!.href = this.text(pair.$2, "href", span);
				} else if (pair.$2.kind == 4) {
					run!.runs = <MockupRun>[];
					this.readRuns(pair.$2, span, run!.runs!);
				} else {
					run!.text = this.text(pair.$2, "text", span);
				}
			}
		}
		return run!;
	}

	static String holdsNothing(String tag) {
		return (((tag == "input") || (tag == "select")) || (tag == "textarea")) ? "'${tag}' holds no text and no children. It shows its value or its placeholder, such as '- ${tag}: { placeholder: Name }'." : ((tag == "img") ? "'img' holds no text and no children. It shows its alt, such as '- img: { alt: Logo }'." : ((tag == "progress") ? "'progress' holds no text and no children. It is filled to its value over its max, such as '- progress: { value: 3, max: 10 }'." : "'${tag}' holds no text and no children."));
	}

	void readAttributes(MockupElement element, String elementKey, MermaidValue attributes) {
		YamlSpan? shown = null;
		YamlSpan? toggled = null;
		for (int i = 0; i < attributes.entries.length; i++) {
			(String, MermaidValue) pair = attributes.entryAt(i);
			String name = pair.$1;
			MermaidValue value = pair.$2;
			YamlSpan keySpan = this._spans.key(attributes, i);
			YamlSpan valueSpan = this._spans.value(attributes, i);
			int read = this.readCheckedAttribute(element, elementKey, name, value, keySpan, valueSpan);
			if (read == 1) {
				shown = shown ?? keySpan;
			} else if (read == 2) {
				toggled = keySpan;
			}
		}
		if (((element.text != null) || (element.runs != null)) && (element.children.length > 0)) {
			this.failStringStringIntIntInt("InvalidElement", "'${elementKey}' has text and children. An element has one or the other, so put the text in a child such as 'p'.", element.line, element.column, 0);
		}
		if (element.raw == null) {
			this.checkToggle(element, shown, toggled);
		}
	}

	int readCheckedAttribute(MockupElement element, String elementKey, String name, MermaidValue value, YamlSpan keySpan, YamlSpan valueSpan) {
		int row = ArrayIndexOf.indexOfStringArrayString(MockupParser.Attributes, name);
		if (row < 0) {
			if (name == "rowspan") {
				this.failStringStringYamlSpan("UnknownAttribute", "'rowspan' is not supported. A cell spans one row, so write a cell in each row it would span, and leave the ones under the first empty.", keySpan);
			} else {
				this.failStringStringYamlSpan("UnknownAttribute", "'${name}' is not an attribute. The attributes are ${MockupProblems.list(MockupParser.Attributes, 0, MockupParser.Attributes.length, "and")}.", keySpan);
			}
			return 0;
		}
		List<String?> owners = MockupParser.AttributeTable[row]!.$2;
		if ((owners.length > 0) && (ArrayIndexOf.indexOfStringArrayString(owners, element.tag) < 0)) {
			this.failStringStringYamlSpan("InvalidElement", "'${name}' is an attribute of ${MockupProblems.list(owners, 0, owners.length, "and")}, and not of '${element.tag}'.", keySpan);
			return 0;
		}
		if (((((value.kind == 3) && (this._converter == null)) && value.string.contains(String.fromCharCode(36))) && (ArrayIndexOf.indexOfStringArrayString(MockupParser.ReadForEachRow, name) >= 0)) && ((name != "value") || (element.tag == "progress"))) {
			element.raw = element.raw ?? (<MockupRawAttribute>[]);
			MockupRawAttribute t20408_new = MockupRawAttribute(name, value.string);
			t20408_new.keyAt = keySpan;
			t20408_new.valueAt = valueSpan;
			t20408_new.html = this._htmlIndent >= 0;
			element.raw!.add(t20408_new);
			return 0;
		}
		return this.readAttribute(element, elementKey, name, value, keySpan, valueSpan);
	}

	void checkToggle(MockupElement element, YamlSpan? shown, YamlSpan? toggled) {
		if (element.isToggle && (shown != null)) {
			this.failStringStringYamlSpan("InvalidElement", "An input of type ${element.type ?? ""} shows no text. Put its label in an element beside it, such as '- p: Remember me'.", shown!);
			element.value = null;
			element.placeholder = null;
		}
		if ((toggled != null) && (!element.isToggle)) {
			this.failStringStringYamlSpan("InvalidElement", "'checked' is for an input of type checkbox or radio, such as '- input: { type: checkbox, checked: true }'.", toggled!);
			element.checked_ = false;
		}
	}

	int readAttribute(MockupElement element, String elementKey, String name, MermaidValue value, YamlSpan keySpan, YamlSpan valueSpan) {
		int read = 0;
		if (((name == "text") || (name == "children")) && element.holdsNothing) {
			this.failStringStringYamlSpan("InvalidElement", MockupParser.holdsNothing(element.tag), keySpan);
		} else if ((name == "text") && (element.tag == "select")) {
			this.failStringStringYamlSpan("InvalidElement", "'select' holds no text. It shows its value, such as '- select: { value: Monthly }', or its options, such as '- select:' with '- option: Monthly' under it.", keySpan);
		} else if ((name == "value") && (element.tag == "progress")) {
			element.value = this.number(value, name, valueSpan, "A progress bar's 'value' is a number from 0, such as 'value: 0.4'.", false);
		} else if (name == "max") {
			element.max = this.number(value, name, valueSpan, "A progress bar's 'max' is a number above 0, such as 'max: 10'.", true);
		} else if (name == "selected") {
			element.selected = this.flag(value, name, valueSpan);
		} else if (name == "open") {
			element.open = this.flag(value, name, valueSpan);
		} else if (name == "value") {
			element.value = this.text(value, name, valueSpan);
			read = 1;
		} else if (name == "placeholder") {
			element.placeholder = this.text(value, name, valueSpan);
			read = 1;
		} else if (name == "name") {
			element.name = this.text(value, name, valueSpan);
		} else if (name == "alt") {
			element.alt = this.text(value, name, valueSpan);
		} else if (name == "href") {
			element.href = this.text(value, name, valueSpan);
		} else if (name == "type") {
			String? type = null;
			if ((type = this.text(value, name, valueSpan)) != null) {
				if (MockupElement.isInputType(type!)) {
					element.type = type!;
				} else {
					this.failStringStringYamlSpan("InvalidValue", "'${type!}' is not an input's type. The types are ${MockupProblems.list(MockupElement.InputTypes, 0, MockupElement.InputTypes.length, "and")}.", valueSpan);
				}
			}
		} else if (name == "checked") {
			element.checked_ = this.flag(value, name, valueSpan);
			read = 2;
		} else if (name == "colspan") {
			String? span = null;
			if ((span = this.text(value, name, valueSpan)) != null) {
				Int32List columns = Int32List(1);
				int t20411_p = 0;
				if (IntParse.tryParseStringIntOutInt(span!, 0, columns) && (((t20411_p = columns[0]) >= 1) && (t20411_p <= 1000))) {
					element.columnSpan = columns[0];
				} else {
					this.failStringStringYamlSpan("InvalidValue", "'colspan' is a whole number of columns from 1 to 1000, such as 'colspan: 2'.", valueSpan);
				}
			}
		} else if ((name == "text") && (value.kind == 4)) {
			element.runs = <MockupRun>[];
			this.readRuns(value, valueSpan, element.runs!);
		} else if (name == "text") {
			element.text = this.text(value, name, valueSpan);
		} else if (name == "children") {
			this.readChildren(value, valueSpan, element.children, elementKey);
		} else if (name == "style") {
			String? css = null;
			if ((css = this.text(value, name, valueSpan)) != null) {
				element.styleText = css!;
				MockupFromHtml? converter = null;
				if ((converter = this._converter) != null) {
					converter!.readDeclarations(css!, this.textPlace(valueSpan), element.style);
				} else {
					String? file = null;
					if ((file = this._fileName) == null) {
						MockupCssReader.readDeclarations(chars(css!), 0, css!.length, this.textPlace(valueSpan), element.style, this._context.add);
					} else {
						int from = element.style.length;
						MockupParseContext context = this._context;
						MockupCssReader.readDeclarations(chars(css!), 0, css!.length, this.textPlace(valueSpan), element.style, (MermaidDiagnostic problem) => context.add(MockupProblems.inFile(problem, file!)));
						for (int i = from; i < element.style.length; i++) {
							MockupDeclaration declaration = element.style[i];
							element.style[i] = declaration.in_(file!);
						}
					}
				}
			}
		} else if (name == "in") {
			this.readIn(element, value, valueSpan);
		} else if ((name == "each") && (this._reading != null)) {
			this.failStringStringIntIntInt("InvalidElement", "'each' is in the body of the component ${this._reading!.name}, and a component sees no data. Put 'each' on the use, such as '- ${this._reading!.name}: { each: plans }', and give each row's values as props.", keySpan.line, keySpan.column, 0);
		} else if (name == "each") {
			String? set = null;
			if ((set = this.text(value, name, valueSpan)) != null) {
				element.each = StringTrim.trimString(set!);
				element.eachAt = valueSpan;
			}
		} else if (name == "if") {
			String? field = null;
			if ((field = this.text(value, name, valueSpan)) != null) {
				field = StringTrim.trimString(field!);
				int t20417_s = field!.startsWith(String.fromCharCode(33)) ? 1 : 0;
				if (MockupParser.isField(chars(field!), t20417_s, field!.length - t20417_s)) {
					element.if_ = field!;
					element.ifAt = valueSpan;
				} else {
					this.failStringStringYamlSpan("InvalidValue", "'if' names a field of the row, such as 'if: late', or the field with '!' before it to draw the element when the field has no value, as 'if: \"!late\"'.", valueSpan);
				}
			}
		} else if (name == "slot") {
			String? slot = null;
			if ((slot = this.text(value, name, valueSpan)) != null) {
				slot = StringTrim.trimString(slot!);
				if (CssText.isIdentifier(chars(slot!), 0, slot!.length)) {
					element.slot = slot!;
					element.slotAt = valueSpan;
				} else {
					this.failStringStringIntIntInt("InvalidValue", "'${slot!}' is not a slot's name. 'slot' names a slot of the component, such as 'slot: actions'.", valueSpan.line, valueSpan.column, 0);
				}
			}
		} else if (name == "class") {
			String? classes = null;
			if ((classes = this.text(value, name, valueSpan)) != null) {
				Uint16List t20420_a = chars(classes!);
				int t20421_o = 0;
				int t20422_n = classes!.length;
				int t20423_c = 32;
				int t20424_s = 0;
				int t20425_e = CharSpan.splitEnd(t20420_a, t20421_o, t20422_n, t20424_s, t20423_c);
				for (; t20424_s <= t20422_n; t20424_s = t20425_e + 1, t20425_e = CharSpan.splitEnd(t20420_a, t20421_o, t20422_n, t20424_s, t20423_c)) {
					{
						Uint16List one_a = chars(classes!);
						int one_o = t20424_s;
						int one_n = t20425_e - t20424_s;
						if (one_n == 0) {
							continue;
						}
						if (!CssText.isIdentifier(one_a, one_o, one_n)) {
							this.failStringStringYamlSpan("InvalidValue", "'${String.fromCharCodes(one_a, one_o, one_o + one_n)}' is not a class name.", valueSpan);
							continue;
						}
						element.classes.add(String.fromCharCodes(one_a, one_o, one_o + one_n));
					}
				}
			}
		}
		return read;
	}

	bool flag(MermaidValue value, String name, YamlSpan span) {
		String? text = null;
		if ((text = this.text(value, name, span)) == null) {
			return false;
		}
		if (!((text! == "true") || (text! == "false"))) {
			this.failStringStringYamlSpan("InvalidValue", "'${name}' is true or false.", span);
		}
		return text! == "true";
	}

	String? number(MermaidValue value, String name, YamlSpan span, String problem, bool above) {
		String? text = null;
		if ((text = this.text(value, name, span)) == null) {
			return null;
		}
		Float64List number = Float64List(1);
		if ((!MockupElement.tryNumber(text!, number)) || (above && (number[0] <= 0.0))) {
			this.failStringStringYamlSpan("InvalidValue", problem, span);
			return null;
		}
		return text!;
	}

	MockupElement? readKey(String key, YamlSpan span, bool inLine) {
		Uint16List text_a = chars(key);
		int text_o = 0;
		int text_n = text_a.length;
		int tagEnd = CharSpan.indexOfAnyCharSpanCharChar(text_a, text_o, text_n, 35, 46);
		String tag = String.fromCharCodes(text_a, text_o, text_o + ((tagEnd < 0) ? text_n : tagEnd));
		if (tag.length == 0) {
			tag = "div";
		}
		YamlSpan tagSpan = span.copy();
		tagSpan.length = math.min(span.length, (tagEnd < 0) ? text_n : tagEnd);
		bool use = MockupComponent.isName(tag);
		if (use && (!CssText.isIdentifier(chars(tag), 0, tag.length))) {
			return this.noElementStringStringYamlSpan("InvalidElement", "'${tag}' is not a component's name. A name is letters, digits, '-' and '_', such as PlanCard or plan-card.", tagSpan);
		}
		if (((tag == "slot") && (this._reading != null)) && (key != "slot")) {
			return this.noElementStringStringYamlSpan("InvalidElement", "'${key}' is not a slot's key. A slot is the key 'slot' alone, as '- slot:' for the default slot or '- slot: actions' for a named one.", span);
		}
		if ((tag == "br") && (!inLine)) {
			return this.noElementStringStringYamlSpan("InvalidElement", "'br' is a line break inside a paragraph of runs, such as '- p: [First line, br:, Second line]'. Outside one, give each line an element of its own, such as '- p: First line'.", tagSpan);
		}
		if (((tag != "br") && (!use)) && ((tag == "slot") ? (this._reading == null) : (ArrayIndexOf.indexOfStringArrayString(MockupParser.Tags, tag) < 0))) {
			return (tag == "slot") ? this.noElementStringStringYamlSpan("InvalidElement", "'slot' is only for a component's body.", tagSpan) : this.noElementStringStringYamlSpan("UnknownTag", "'${tag}' is not a tag. The tags are ${MockupProblems.list(MockupParser.Tags, 0, MockupParser.Tags.length, "and")}.", tagSpan);
		}
		MockupElement element = MockupElement();
		element.tag = tag;
		element.line = span.line;
		element.column = span.column;
		element.file = this._fileName;
		int at = (tagEnd < 0) ? text_n : tagEnd;
		while (at < text_n) {
			int mark = text_a[text_o + at];
			int next = CharSpan.indexOfAnyCharSpanCharChar(text_a, text_o + (at + 1), text_n - (at + 1), 35, 46);
			Uint16List name_a = text_a;
			int name_o = text_o + (at + 1);
			int name_n = (next < 0) ? (text_n - (at + 1)) : next;
			if (!CssText.isIdentifier(name_a, name_o, name_n)) {
				return this.noElementStringStringIntIntInt("InvalidElement", "'${key}' is not an element's key. A key is a tag, then at most one #id, then any number of .class, such as 'div#main.card'.", span.line, span.column + at, 1 + name_n);
			}
			if (mark == 46) {
				element.classes.add(String.fromCharCodes(name_a, name_o, name_o + name_n));
			} else if ((element.id != null) || (element.classes.length > 0)) {
				return this.noElementStringStringIntIntInt("InvalidElement", "'${key}' is not an element's key. The one #id comes before the classes, such as 'div#main.card'.", span.line, span.column + at, 1 + name_n);
			} else if (this._reading != null) {
				this.failStringStringIntIntInt("InvalidElement", "The id '${String.fromCharCodes(name_a, name_o, name_o + name_n)}' is in the body of the component ${this._reading!.name}, which each use draws again, and an id names one element. Write a class, such as '${tag}.${String.fromCharCodes(name_a, name_o, name_o + name_n)}', or give the use an id, as '- ${this._reading!.name}#${String.fromCharCodes(name_a, name_o, name_o + name_n)}:'.", span.line, span.column + at, 1 + name_n);
			} else {
				element.id = String.fromCharCodes(name_a, name_o, name_o + name_n);
				if (!this._ids.add(element.id!)) {
					return this.noElementStringStringIntIntInt("DuplicateId", "The id '${element.id!}' is used twice. An id names one element, so use a class for several.", span.line, span.column + at, 1 + name_n);
				}
			}
			at += 1 + name_n;
		}
		return element;
	}

	MermaidDiagnostic? unquoted(MermaidDiagnostic problem) {
		int lineStart = this.offsetOf(problem.line, 1);
		Uint16List rest_a = this.source_a;
		int rest_o = this._source_o + lineStart;
		int rest_n = this._source_n - lineStart;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 10);
		int t20428_p = CharSpan.trimEndCharSpan(rest_a, rest_o, (lineEnd < 0) ? rest_n : lineEnd);
		int t20429_o = t20428_p ~/ 67108864;
		int t20430_n = t20428_p % 67108864;
		Uint16List line_a = rest_a;
		int line_o = t20429_o;
		int line_n = t20430_n;
		int at = 0;
		bool item = false;
		while (true) {
			while ((at < line_n) && (line_a[line_o + at] == 32)) {
				at++;
			}
			if ((((at + 1) < line_n) && (line_a[line_o + at] == 45)) && (line_a[line_o + (at + 1)] == 32)) {
				at += 2;
				item = true;
				continue;
			}
			break;
		}
		int colon = at;
		while (((colon < line_n) && (line_a[line_o + colon] != 32)) && (!((line_a[line_o + colon] == 58) && (((colon + 1) == line_n) || (line_a[line_o + (colon + 1)] == 32))))) {
			colon++;
		}
		int start;
		if (((colon > at) && (colon < line_n)) && (line_a[line_o + colon] == 58)) {
			start = colon + 1;
			while ((start < line_n) && (line_a[line_o + start] == 32)) {
				start++;
			}
		} else {
			int t20431_p = 0;
			if ((item && (at < line_n)) && ((((((((t20431_p = line_a[line_o + at]) == 44) || (t20431_p == 33)) || (t20431_p == 37)) || (t20431_p == 64)) || (t20431_p == 96)) || (t20431_p == 38)) || (t20431_p == 42))) {
				start = at;
			} else {
				return null;
			}
		}
		Uint16List value_a = line_a;
		int value_o = line_o + start;
		int value_n = line_n - start;
		int comment = CharSpan.indexOf(value_a, value_o, value_n, chars(" #"), 0, 2);
		int t20432_p = CharSpan.trimEndCharSpan(value_a, value_o, (comment < 0) ? value_n : comment);
		int t20433_o = t20432_p ~/ 67108864;
		int t20434_n = t20432_p % 67108864;
		int t20435_o = t20433_o;
		int t20436_n = t20434_n;
		value_a = value_a;
		value_o = t20435_o;
		value_n = t20436_n;
		if ((value_n == 0) || (problem.column < (start + 1))) {
			return null;
		}
		String text = String.fromCharCodes(value_a, value_o, value_o + value_n);
		String? reason = MockupParser.unquotedReason(value_a, value_o, value_n);
		return (reason == null) ? null : MockupProblems.error("Yaml", "The text '${text}' ${reason!}, so it needs quotes. Write ${MockupParser.quoted(text)}.", problem.line, start + 1, text.length, null);
	}

	static String? unquotedReason(Uint16List value_a, int value_o, int value_n) {
		int first = value_a[value_o];
		if ((first == 34) || (first == 39)) {
			int close = SpanIndexOf.indexOfCharSpanChar(value_a, value_o + 1, value_n - 1, first);
			return ((close >= 0) && ((close + 2) == value_n)) ? null : "starts with a quote, which YAML reads as the start of a quoted text";
		} else if ((first == 91) || (first == 123)) {
			return MockupParser.closes(value_a, value_o, value_n) ? null : "starts with '${String.fromCharCode(first)}', which YAML reads as the start of a ${(first == 91) ? "list" : "mapping"}";
		} else if ((first == 124) || (first == 62)) {
			int header = 1;
			int t20437_p;
			while ((header < value_n) && ((((t20437_p = value_a[value_o + header]) == 43) || (t20437_p == 45)) || CharIsAscii.isAsciiDigit(value_a[value_o + header]))) {
				header++;
			}
			return (header == value_n) ? null : "starts with '${String.fromCharCode(first)}', which YAML reads as the start of a block of text";
		} else if (((first == 42) || (first == 38)) || (first == 33)) {
			return "starts with '${String.fromCharCode(first)}', which YAML reads as ${(first == 42) ? "an alias" : ((first == 38) ? "an anchor" : "a tag")}";
		} else if ((((((first == 37) || (first == 64)) || (first == 96)) || (first == 93)) || (first == 125)) || (first == 44)) {
			return "starts with '${String.fromCharCode(first)}', which YAML keeps for itself";
		} else if (((first == 45) || (first == 63)) && ((value_n == 1) || (value_a[value_o + 1] == 32))) {
			return "starts with '${String.fromCharCode(first)} ', which YAML reads as ${(first == 45) ? "a list's item" : "a key"}";
		}
		if (value_a[value_o + (value_n - 1)] == 58) {
			return "ends in ':', which YAML reads as a key";
		}
		return (CharSpan.indexOf(value_a, value_o, value_n, chars(": "), 0, 2) >= 0) ? "has ': ' in it, which YAML reads as a key and its value" : null;
	}

	static bool closes(Uint16List value_a, int value_o, int value_n) {
		int depth = 0;
		int quote = 0;
		for (int i = 0; i < value_n; i++) {
			int c = value_a[value_o + i];
			if (quote != 0) {
				quote = (c == quote) ? 0 : quote;
				continue;
			}
			if ((c == 34) || (c == 39)) {
				quote = c;
			} else if ((c == 91) || (c == 123)) {
				depth++;
			} else if (((c == 93) || (c == 125)) && ((--depth) == 0)) {
				return i == (value_n - 1);
			}
		}
		return true;
	}

	static String quoted(String text) {
		if (!text.contains(String.fromCharCode(34))) {
			return "\"${text}\"";
		}
		return (!text.contains(String.fromCharCode(39))) ? "'${text}'" : "\"${StringReplace.replaceStringStringString(StringReplace.replaceStringStringString(text, "\\", "\\\\"), "\"", "\\\"")}\"";
	}

	String? text(MermaidValue value, String key, YamlSpan span) {
		if (value.kind == 3) {
			return value.string;
		}
		this.failStringStringYamlSpan("InvalidValue", "'${key}' is a text.", span);
		return null;
	}

	MockupTextPlace textPlace(YamlSpan span) {
		if (this._htmlIndent >= 0) {
			return MockupTextPlace.ofIntIntInt(span.line, span.column, this._htmlIndent);
		}
		int offset = this.offsetOf(span.line, span.column);
		if (offset >= this._source_n) {
			return MockupTextPlace.ofIntIntInt(span.line, span.column, 0);
		}
		int t20438_p;
		if (((t20438_p = this.source_a[this._source_o + offset]) == 34) || (t20438_p == 39)) {
			return MockupTextPlace.ofIntIntInt(span.line, span.column + 1, 0);
		}
		int t20439_p;
		if (!(((t20439_p = this.source_a[this._source_o + offset]) == 124) || (t20439_p == 62))) {
			return MockupTextPlace.ofIntIntInt(span.line, span.column, 0);
		}
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.source_a, this._source_o + offset, this._source_n - offset, 10);
		int indent = 0;
		if (lineEnd >= 0) {
			Uint16List next_a = this.source_a;
			int next_o = this._source_o + ((offset + lineEnd) + 1);
			int next_n = this._source_n - ((offset + lineEnd) + 1);
			while ((indent < next_n) && (next_a[next_o + indent] == 32)) {
				indent++;
			}
		}
		return MockupTextPlace.ofIntIntInt(span.line + 1, indent + 1, indent);
	}

	int offsetOf(int line, int column) {
		int offset = 0;
		for (int current = 1; current < line; current++) {
			int end = SpanIndexOf.indexOfCharSpanChar(this.source_a, this._source_o + offset, this._source_n - offset, 10);
			if (end < 0) {
				return this._source_n;
			}
			offset += end + 1;
		}
		return math.min(this._source_n, (offset + column) - 1);
	}

	(int, int) placeOf(int offset) {
		int line = 1;
		int lineStart = 0;
		for (int i = 0; i < offset; i++) {
			if (this.source_a[this._source_o + i] == 10) {
				line++;
				lineStart = i + 1;
			}
		}
		return (line, (offset - lineStart) + 1);
	}

	MockupDocument? failStringStringIntIntInt(String code, String message, int line, int column, int length) {
		if (this._converter != null) {
			this._context.add(MockupProblems.warning(code, message, line, column, length, null));
			return null;
		}
		this._failed = true;
		if ((this._onePerPlace != null) && (!this._onePerPlace!.add((this._fileName, line, column)))) {
			return null;
		}
		this._context.add(MockupProblems.error(code, "${this._prefix ?? ""}${message}", line, column, length, this._fileName));
		return null;
	}

	MockupDocument? failStringStringYamlSpan(String code, String message, YamlSpan span) {
		return this.failStringStringIntIntInt(code, message, span.line, span.column, span.length);
	}

	MockupElement? noElementStringStringIntIntInt(String code, String message, int line, int column, int length) {
		this.failStringStringIntIntInt(code, message, line, column, length);
		return null;
	}

	MockupElement? noElementStringStringYamlSpan(String code, String message, YamlSpan span) {
		return this.noElementStringStringIntIntInt(code, message, span.line, span.column, span.length);
	}
}
