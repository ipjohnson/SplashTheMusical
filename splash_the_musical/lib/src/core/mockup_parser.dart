// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupParser {
	static final List<String?> UseAttributes = MockupParser.buildUseAttributes();
	static const String Auto = "auto";
	static const int MaxSeed = 1000000;
	static final List<(String, String, String)?> BodyKeyTable = MockupParser.buildBodyKeyTable();
	static final List<String?> BodyKeys = MockupParser.buildBodyKeys();
	static final List<(List<String?>, String)?> TagGroups = MockupParser.buildTagGroups();
	static final List<String?> Tags = MockupParser.flatten(MockupParser.TagGroups);
	static final List<(String, List<String?>, String)?> AttributeTable = MockupParser.buildAttributeTable();
	static final List<String?> Attributes = MockupParser.buildAttributes();
	static final List<String?> NotBuiltAttributes = MockupParser.buildNotBuiltAttributes();
	static final List<String?> ReadForEachRow = MockupParser.buildReadForEachRow();
	static const int MaxColumnSpan = 1000;
	late Uint16List source_a;
	int _source_o = 0;
	int _source_n = 0;
	late MockupParseContext _context;
	late YamlSpans _spans;
	late Set<String> _ids;
	late List<(MockupElement, List<(String, int, int)>)> _ins;
	int _elements = 0;
	bool _failed = false;
	late List<(MockupDataSet, MockupRow)> _rows;
	Set<(int, int)>? _onePerPlace = null;
	int _drawn = 0;
	MockupDocument? _document = null;
	late List<MockupElement> _ancestors;
	String? _prefix = null;
	MockupComponent? _reading = null;
	MockupUseScope? _scope = null;
	static const String SelectText = "'select' holds no text. It shows its value, such as '- select: { value: Monthly }', or its options, such as '- select:' with '- option: Monthly' under it.";

	MockupParser.ofCharSpanMockupParseContext(Uint16List source_a, int source_o, int source_n, MockupParseContext context) {
		this._spans = YamlSpans(0);
		this._ids = <String>{};
		this._ins = <(MockupElement, List<(String, int, int)>)>[];
		this._rows = <(MockupDataSet, MockupRow)>[];
		this._ancestors = <MockupElement>[];
		int t19663_o = source_o;
		int t19664_n = source_n;
		this.source_a = source_a;
		this._source_o = t19663_o;
		this._source_n = t19664_n;
		this._context = context;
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
			String t19506_s = pair.$1;
			if (t19506_s == "props") {
				this.readProps(component, pair.$2, valueSpan);
			} else if (t19506_s == "body") {
				hasBody = true;
				this.readComponentBody(component, pair.$2, valueSpan);
			} else if (t19506_s == "style") {
				this.failStringStringIntIntInt("NotBuilt", "A component's own 'style' is not built yet. Style ${component.name} from the source's 'style', such as '.card h3 { font-size: 15px }'.", keySpan.line, keySpan.column, 0);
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
			int t19507_p;
			if (!(((t19507_p = pair.$2.kind) == 3) || (t19507_p == 0))) {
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
		int t19508_s = value.kind;
		if (t19508_s == 3) {
			MockupRawAttribute t19509_new = MockupRawAttribute("text", value.string);
			t19509_new.keyAt = span;
			t19509_new.valueAt = span;
			use.props = <MockupRawAttribute>[t19509_new];
		} else if (t19508_s == 4) {
			this.readChildren(value, span, use.children, key);
		} else if (t19508_s == 5) {
			for (int i = 0; i < value.entries.length; i++) {
				(String, MermaidValue) pair = value.entryAt(i);
				String name = pair.$1;
				YamlSpan keySpan = this._spans.key(value, i);
				YamlSpan valueSpan = this._spans.value(value, i);
				if (ArrayIndexOf.indexOfStringArrayString(MockupParser.UseAttributes, name) < 0) {
					int t19510_p;
					if (!(((t19510_p = pair.$2.kind) == 3) || (t19510_p == 0))) {
						this.failStringStringIntIntInt("InvalidValue", "A prop's value is a text, such as '${name}: Ship the editor'.", valueSpan.line, valueSpan.column, 0);
						continue;
					}
					use.props = use.props ?? (<MockupRawAttribute>[]);
					MockupRawAttribute t19511_new = MockupRawAttribute(name, (pair.$2.kind == 3) ? pair.$2.string : "");
					t19511_new.keyAt = keySpan;
					t19511_new.valueAt = valueSpan;
					use.props!.add(t19511_new);
					continue;
				}
				if (((pair.$2.kind == 3) && pair.$2.string.contains(String.fromCharCode(36))) && (((name == "class") || (name == "style")) || (name == "in"))) {
					use.raw = use.raw ?? (<MockupRawAttribute>[]);
					MockupRawAttribute t19512_new = MockupRawAttribute(name, pair.$2.string);
					t19512_new.keyAt = keySpan;
					t19512_new.valueAt = valueSpan;
					use.raw!.add(t19512_new);
					continue;
				}
				this.readAttribute(use, key, name, pair.$2, keySpan, valueSpan);
			}
		}
	}

	void checkUsesMockupDocument(MockupDocument document) {
		this.checkUsesMockupDocumentListMockupElement(document, document.body, null);
		List<MockupComponent> t19513_l = document.components;
		int t19514_n = t19513_l.length;
		for (int t19515_i = 0; t19515_i < t19514_n; t19515_i++) {
			MockupComponent component = t19513_l[t19515_i];
			{
				MockupElement? root = null;
				if ((root = component.root) != null) {
					this.checkUsesMockupDocumentListMockupElement(document, <MockupElement>[root!], null);
				}
			}
		}
		Set<String> done = <String>{};
		List<MockupComponent> path = <MockupComponent>[];
		List<MockupComponent> t19517_l = document.components;
		int t19518_n = t19517_l.length;
		for (int t19519_i = 0; t19519_i < t19518_n; t19519_i++) {
			MockupComponent component = t19517_l[t19519_i];
			{
				this.checkCycles(document, component, path, done);
			}
		}
	}

	void checkUsesMockupDocumentListMockupElement(MockupDocument document, List<MockupElement> elements, MockupElement? parent) {
		List<MockupElement> t19520_l = elements;
		int t19521_n = t19520_l.length;
		for (int t19522_i = 0; t19522_i < t19521_n; t19522_i++) {
			MockupElement element = t19520_l[t19522_i];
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
		if ((component = MockupParser.componentOf(document, use.tag)) == null) {
			List<String> names = document.components.map((MockupComponent c) => c.name).toList();
			String t19527_c;
			if (names.length == 0) {
				t19527_c = "'${use.tag}' is not a component, and the source defines none. Define it under 'components', with its props and a body of one element, such as 'components:' with '  ${use.tag}:' and '    body: [.card: \$text]' under it.";
			} else {
				List<String?> t19526_a = List<String?>.of(<String?>[...names], growable: false);
				t19527_c = "'${use.tag}' is not a component. The components are ${MockupProblems.list(t19526_a, 0, t19526_a.length, "and")}.";
			}
			this.failStringStringIntIntInt("UnknownComponent", t19527_c, use.line, use.column, 0);
			return;
		}
		List<MockupRawAttribute> t19528_l = use.props ?? (<MockupRawAttribute>[]);
		int t19529_n = t19528_l.length;
		for (int t19530_i = 0; t19530_i < t19529_n; t19530_i++) {
			MockupRawAttribute given = t19528_l[t19530_i];
			{
				if (component!.propNamed(given.name) == null) {
					String scalar = (given.keyAt == given.valueAt) ? " The text after '${use.tag}:' gives the prop text." : "";
					this.failStringStringIntIntInt("UnknownProp", "'${given.name}' is not a prop of ${component!.name}.${scalar} ${MockupParser.propsOf(component!)}", given.keyAt.line, given.keyAt.column, 0);
				}
			}
		}
		List<MockupProp> t19531_l = component!.props;
		int t19532_n = t19531_l.length;
		for (int t19533_i = 0; t19533_i < t19532_n; t19533_i++) {
			MockupProp prop = t19531_l[t19533_i];
			{
				if ((prop.default_ == null) && (MockupParser.given(use, prop.name) == null)) {
					this.failStringStringIntIntInt("MissingProp", "${component!.name} needs the prop '${prop.name}', which has no default. Give it on the use, as '- ${use.tag}: { ${prop.name}: ... }', or give the prop a default.", use.line, use.column, 0);
				}
			}
		}
		if (component!.root == null) {
			return;
		}
		List<MockupElement> t19534_l = use.children;
		int t19535_n = t19534_l.length;
		for (int t19536_i = 0; t19536_i < t19535_n; t19536_i++) {
			MockupElement child = t19534_l[t19536_i];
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
		List<MockupElement> t19538_l = uses;
		int t19539_n = t19538_l.length;
		for (int t19540_i = 0; t19540_i < t19539_n; t19540_i++) {
			MockupElement use = t19538_l[t19540_i];
			{
				MockupComponent? used = null;
				if ((used = MockupParser.componentOf(document, use.tag)) == null) {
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
				String t19543_c;
				if (through.length == 0) {
					t19543_c = "${used!.name} uses itself, and a component may not, because its drawing would never end. Draw the inner part with its own elements, or with another component.";
				} else {
					List<String?> t19542_a = List<String?>.of(<String?>[...through], growable: false);
					t19543_c = "${used!.name} uses itself through ${MockupProblems.list(t19542_a, 0, t19542_a.length, "and")}, and a component may not, because its drawing would never end. Draw the inner part with its own elements, or with another component.";
				}
				this.failStringStringIntIntInt("InvalidElement", t19543_c, use.line, use.column, 0);
			}
		}
		path.removeAt(path.length - 1);
		done.add(component.name);
	}

	static void usesUnder(MockupElement element, List<MockupElement> into) {
		if (element.isUse) {
			into.add(element);
		}
		List<MockupElement> t19544_l = element.children;
		int t19545_n = t19544_l.length;
		for (int t19546_i = 0; t19546_i < t19545_n; t19546_i++) {
			MockupElement child = t19544_l[t19546_i];
			{
				MockupParser.usesUnder(child, into);
			}
		}
	}

	static MockupComponent? componentOf(MockupDocument document, String name) {
		List<MockupComponent> t19547_l = document.components;
		int t19548_n = t19547_l.length;
		for (int t19549_i = 0; t19549_i < t19548_n; t19549_i++) {
			MockupComponent component = t19547_l[t19549_i];
			{
				if (component.name == name) {
					return component;
				}
			}
		}
		return null;
	}

	static MockupRawAttribute? given(MockupElement use, String prop) {
		List<MockupRawAttribute> t19550_l = use.props ?? (<MockupRawAttribute>[]);
		int t19551_n = t19550_l.length;
		for (int t19552_i = 0; t19552_i < t19551_n; t19552_i++) {
			MockupRawAttribute given = t19550_l[t19552_i];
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
		if (!(((component = MockupParser.componentOf(document, use.tag)) != null) && ((root = component!.root) != null))) {
			return;
		}
		for (MockupUseScope? scope = this._scope; scope != null; scope = scope!.outer) {
			if (scope!.component == component!) {
				return;
			}
		}
		MockupRow props = MockupRow();
		List<MockupProp> t19555_l = component!.props;
		int t19556_n = t19555_l.length;
		for (int t19557_i = 0; t19557_i < t19556_n; t19557_i++) {
			MockupProp prop = t19555_l[t19557_i];
			{
				props.fields.add(prop.name);
				MockupRawAttribute? given = null;
				props.values.add(((given = MockupParser.given(use, prop.name)) != null) ? this.fill(given!.text, given!.valueAt.line, given!.valueAt.column) : (prop.default_ ?? ""));
			}
		}
		int before = into.length;
		this._scope = MockupUseScope(component!, props, use, this._scope);
		if (this.shown(root!)) {
			this.drawOne(document, root!, into);
		}
		this._scope = this._scope!.outer;
		if (into.length > before) {
			this.onRoot(use, into[into.length - 1]);
		}
	}

	void onRoot(MockupElement use, MockupElement root) {
		root.id = root.id ?? use.id;
		listAddRange(root.classes, use.classes);
		listAddRange(root.style, use.style);
		root.styleText = MockupParser.joined(root.styleText, use.styleText);
		List<String>? states = null;
		if ((states = use.in_) != null) {
			List<String>? own = null;
			root.in_ = ((own = root.in_) != null) ? own!.where((String t19561_v) => states!.contains(t19561_v)).toList() : states!;
		}
		List<MockupRawAttribute> t19562_l = use.raw ?? (<MockupRawAttribute>[]);
		int t19563_n = t19562_l.length;
		for (int t19564_i = 0; t19564_i < t19563_n; t19564_i++) {
			MockupRawAttribute attribute = t19562_l[t19564_i];
			{
				String? text = null;
				if ((text = this.fill(attribute.text, attribute.valueAt.line, attribute.valueAt.column)) != null) {
					String? style = root.styleText;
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
		this._scope = scope.outer;
		List<MockupElement> t19566_l = scope.use.children;
		int t19567_n = t19566_l.length;
		for (int t19568_i = 0; t19568_i < t19567_n; t19568_i++) {
			MockupElement child = t19566_l[t19568_i];
			{
				if ((child.slot ?? "") == name) {
					this.drawElement(document, child, into);
				}
			}
		}
		this._scope = scope;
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
		int t19570_s = rows.kind;
		if (t19570_s == 0) {
			return set;
		} else if (t19570_s == 4) {
		} else if (t19570_s == 5) {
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
			int t19571_p = 0;
			if (((pair.$2.kind != 3) || (!IntParse.tryParseStringIntOutInt(pair.$2.string, 0, seed))) || (((t19571_p = seed[0]) < 1) || (t19571_p > 1000000))) {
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
			int t19572_p;
			if (!(((t19572_p = field.$2.kind) == 3) || (t19572_p == 0))) {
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
		Uint16List t19573_a = name_a;
		int t19574_o = name_o;
		int t19575_n = name_n;
		for (int t19576_i = 0; t19576_i < t19575_n; t19576_i++) {
			int c = t19573_a[t19574_o + t19576_i];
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
		List<MockupElement> t19577_l = elements;
		int t19578_n = t19577_l.length;
		for (int t19579_i = 0; t19579_i < t19578_n; t19579_i++) {
			MockupElement element = t19577_l[t19579_i];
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
		List<MockupElement> t19581_l = elements;
		int t19582_n = t19581_l.length;
		for (int t19583_i = 0; t19583_i < t19582_n; t19583_i++) {
			MockupElement element = t19581_l[t19583_i];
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
		List<MockupRun> t19585_l = runs;
		int t19586_n = t19585_l.length;
		for (int t19587_i = 0; t19587_i < t19586_n; t19587_i++) {
			MockupRun run = t19585_l[t19587_i];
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
		List<MockupElement> t19590_l = elements;
		int t19591_n = t19590_l.length;
		for (int t19592_i = 0; t19592_i < t19591_n; t19592_i++) {
			MockupElement element = t19590_l[t19592_i];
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
			String t19596_c;
			if (sets.length == 0) {
				t19596_c = "'${name!}' is not a set, and the source has no 'data'. Write its rows under 'data', such as 'data:' with '  ${name!}:' and '    - { name: Ship the editor }' under it.";
			} else {
				List<String?> t19595_a = List<String?>.of(<String?>[...sets], growable: false);
				t19596_c = "'${name!}' is not a set of 'data'. The sets are ${MockupProblems.list(t19595_a, 0, t19595_a.length, "and")}.";
			}
			this.failStringStringIntIntInt("UnknownSet", t19596_c, element.eachAt.line, element.eachAt.column, 0);
			return;
		}
		if (set!.record != null) {
			this.failStringStringIntIntInt("InvalidValue", "'${name!}' is one record and not a list of rows, so 'each' has no rows to draw. Read its fields anywhere, such as '\$${name!}.${(set!.record!.fields.length > 0) ? set!.record!.fields[0] : "name"}', or write it as a list of rows.", element.eachAt.line, element.eachAt.column, 0);
			return;
		}
		int count = set!.count ?? set!.rows.length;
		for (int r = 0; r < count; r++) {
			MockupRow t19597_c;
			if (set!.count == null) {
				t19597_c = set!.rows[r];
			} else {
				MockupRow t19598_new = MockupRow();
				t19598_new.number = r + 1;
				t19598_new.seed = document.seed;
				t19597_c = t19598_new;
			}
			MockupRow row = t19597_c;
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
		String t19599_p;
		if ((((((t19599_p = copy.tag) == "input") || (t19599_p == "select")) || (t19599_p == "textarea")) && (!copy.isToggle)) && ((copy.value == "auto") || (((this._document!.fillSeed != null) && (copy.value == null)) && (!((copy.tag == "select") && (copy.children.length > 0)))))) {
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
			List<String> t19600_l = control.classes;
			int t19601_n = t19600_l.length;
			for (int t19602_i = 0; t19602_i < t19601_n; t19602_i++) {
				String name = t19600_l[t19602_i];
				{
					((words..writeCharCode(32))..write(name ?? ""));
				}
			}
			Uint16List t19603_a = chars(words.toString());
			kind = MockupMadeUp.ofWords(t19603_a, 0, t19603_a.length);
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
			String t19605_p;
			if ((((t19605_p = sibling.tag) == "input") || (t19605_p == "select")) || (t19605_p == "textarea")) {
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
		List<MockupElement> t19608_l = element.children;
		int t19609_n = t19608_l.length;
		for (int t19610_i = 0; t19610_i < t19609_n; t19610_i++) {
			MockupElement child = t19608_l[t19610_i];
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
		List<MockupRun> t19612_l = runs;
		int t19613_n = t19612_l.length;
		for (int t19614_i = 0; t19614_i < t19613_n; t19614_i++) {
			MockupRun run = t19612_l[t19614_i];
			{
				String? text = null;
				if ((text = run.text) != null) {
					(((into..write(((into.length == 0) ? "" : " ") ?? "")))..write(text! ?? ""));
				} else {
					String? inner = null;
					MockupElement? t19616_p;
					if (((t19616_p = run.element) != null) && ((inner = t19616_p!.text) != null)) {
						(((into..write(((into.length == 0) ? "" : " ") ?? "")))..write(inner! ?? ""));
					} else {
						List<MockupRun>? nested = null;
						MockupElement? t19618_p;
						if (((t19618_p = run.element) != null) && ((nested = t19618_p!.runs) != null)) {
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
			String? t19622_p;
			return (!((((t19622_p = prop[0]) == null) || (t19622_p == "")) || (t19622_p == "false"))) != negated;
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
		String? t19623_p;
		return (!((((t19623_p = value[0]) == null) || (t19623_p == "")) || (t19623_p == "false"))) != negated;
	}

	MockupElement copyOf(MockupDocument document, MockupElement element) {
		this._context.checkpoint.check(0, 0);
		this.count(element);
		MockupElement copy = MockupElement();
		copy.tag = element.tag;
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
			List<MockupRawAttribute> t19626_l = raw!;
			int t19627_n = t19626_l.length;
			for (int t19628_i = 0; t19628_i < t19627_n; t19628_i++) {
				MockupRawAttribute attribute = t19626_l[t19628_i];
				{
					String? text = null;
					if ((text = this.fill(attribute.text, attribute.valueAt.line, attribute.valueAt.column)) != null) {
						int read = this.readAttribute(copy, element.tag, attribute.name, MermaidValue.fromString(text!), attribute.keyAt, attribute.valueAt);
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
		List<MockupRun> t19630_l = runs;
		int t19631_n = t19630_l.length;
		for (int t19632_i = 0; t19632_i < t19631_n; t19632_i++) {
			MockupRun run = t19630_l[t19632_i];
			{
				MockupElement? element = null;
				if ((element = run.element) == null) {
					filled.add(MockupRun(this.fill(run.text, owner.line, owner.column), null));
					continue;
				}
				this.count(element!);
				MockupElement copy = MockupElement();
				copy.tag = element!.tag;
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
		int t19635_b = text!.length;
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
				int t19636_o = inside_o;
				int t19637_n = inside_n;
				field_a = inside_a;
				field_o = t19636_o;
				field_n = t19637_n;
				end = close + 1;
			} else {
				while ((end < text!.length) && MockupParser.isFieldPart(text!.codeUnitAt(end))) {
					end++;
				}
				int t19638_o = i + 1;
				int t19639_n = (end - i) - 1;
				field_a = chars(text!);
				field_o = t19638_o;
				field_n = t19639_n;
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
		List<MockupDataSet> t19640_l = this._document!.data;
		int t19641_n = t19640_l.length;
		for (int t19642_i = 0; t19642_i < t19641_n; t19642_i++) {
			MockupDataSet set = t19640_l[t19642_i];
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
		List<MockupDataSet> t19643_l = this._document!.data;
		int t19644_n = t19643_l.length;
		for (int t19645_i = 0; t19645_i < t19644_n; t19645_i++) {
			MockupDataSet each = t19643_l[t19645_i];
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
		String t19648_c;
		if (record!.fields.length == 0) {
			t19648_c = "It has no fields.";
		} else {
			List<String?> t19647_a = List<String?>.of(<String?>[...record!.fields], growable: false);
			t19648_c = "Its fields are ${MockupProblems.list(t19647_a, 0, t19647_a.length, "and")}.";
		}
		this.failStringStringIntIntInt("UnknownField", "'${written}' is not a field of the set '${set!.name}'. ${t19648_c}", line, column, 0);
		return null;
	}

	static String records(List<String> records) {
		String t19650_c;
		if (records.length == 0) {
			t19650_c = "The source has no set that is one record.";
		} else {
			List<String?> t19649_a = List<String?>.of(<String?>[...records], growable: false);
			t19650_c = "The sets that are one record are ${MockupProblems.list(t19649_a, 0, t19649_a.length, "and")}.";
		}
		return t19650_c;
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
			List<MockupDataSet> t19653_l = (this._document == null) ? (<MockupDataSet>[]) : this._document!.data;
			int t19654_n = t19653_l.length;
			for (int t19655_i = 0; t19655_i < t19654_n; t19655_i++) {
				MockupDataSet set = t19653_l[t19655_i];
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
			(MockupDataSet, MockupRow) t19656_t = this._rows[i];
			MockupDataSet? set = t19656_t.$1;
			MockupRow? row = t19656_t.$2;
			(((((text..write(((i == (this._rows.length - 1)) ? "The row of '" : ((i == 0) ? ", and the row of '" : ", the row of '")) ?? "")))..write(set!.name ?? "")))..write("' has " ?? ""));
			String t19658_c;
			if (row!.fields.length == 0) {
				t19658_c = "no fields";
			} else {
				List<String?> t19657_a = List<String?>.of(<String?>[...row!.fields], growable: false);
				t19658_c = MockupProblems.list(t19657_a, 0, t19657_a.length, "and");
			}
			(text..write(t19658_c ?? ""));
		}
		return (text..writeCharCode(46)).toString();
	}

	static List<(String, String, String)?> buildBodyKeyTable() {
		return <(String, String, String)?>[("body", "body:\n  - p.note: No plans yet.", "The element tree, a list. Needed"), ("style", "style: |\n  .note { color: var(--muted) }", "CSS text, in a '|' block"), ("preset", "preset: clean", "${MockupProblems.list(MockupPresets.names.$1, MockupPresets.names.$2, MockupPresets.names.$3, "or")}. wireframe when left out"), ("canvas", "canvas: { width: 480 }", "In px. 800 wide, and as tall as the content, when left out"), ("states", "states: [Empty, List]", "The screen's states. The first is the default"), ("data", "data: { people: 5 }", "Named sets: rows for 'each', a record for \$user.name, or a number of rows made up"), ("fill", "fill: auto", "Makes up a value for each empty input, select and textarea. { seed: 2 } gives others"), ("components", "components: { Chip: { props: { text: x }, body: [span.chip: \$text] } }", "Parts used as tags: '- Chip: Blocked'")];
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

	static List<String?> buildNotBuiltAttributes() {
		return <String?>[];
	}

	static List<String?> buildReadForEachRow() {
		return <String?>["style", "class", "in", "colspan", "value", "type", "checked", "selected", "max", "open"];
	}

	static List<String?> flatten(List<(List<String?>, String)?> groups) {
		List<String> all = <String>[];
		List<(List<String?>, String)?> t19659_l = groups;
		int t19660_n = t19659_l.length;
		for (int t19661_i = 0; t19661_i < t19660_n; t19661_i++) {
			(List<String?>, String) t19662_e = t19659_l[t19661_i]!;
			List<String?> tags = t19662_e.$1;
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
		int start = this._context.bodyStart + "mockup".length;
		int lineEnd = SpanIndexOf.indexOfCharSpanChar(this.source_a, this._source_o + start, this._source_n - start, 10);
		int yamlStart = (lineEnd < 0) ? this._source_n : ((start + lineEnd) + 1);
		(int, int) t19665_t = this.placeOf(start);
		int line = t19665_t.$1;
		int column = t19665_t.$2;
		int t19666_s = (lineEnd < 0) ? this._source_n : (start + lineEnd);
		int t19667_p = CharSpan.trimCharSpan(this.source_a, this._source_o + start, t19666_s - start);
		int t19668_o = t19667_p ~/ 67108864;
		int t19669_n = t19667_p % 67108864;
		Uint16List rest_a = this.source_a;
		int rest_o = t19668_o;
		int rest_n = t19669_n;
		if ((rest_n > 0) && (rest_a[rest_o] != 35)) {
			return this.failStringStringIntIntInt("Yaml", "The keyword line holds only 'mockup'. The body starts on the next line.", line, column, 0);
		}
		List<MermaidDiagnostic> problems = <MermaidDiagnostic>[];
		MermaidValue? value = YamlReader.read(this.source_a, this._source_o + yamlStart, this._source_n - yamlStart, problems, this._context.limits, line + 1, 1, this._context.checkpoint, this._spans, true);
		List<MermaidDiagnostic> t19670_l = problems;
		int t19671_n = t19670_l.length;
		for (int t19672_i = 0; t19672_i < t19671_n; t19672_i++) {
			MermaidDiagnostic problem = t19670_l[t19672_i];
			{
				MermaidDiagnostic? t19673_p;
				if ((t19673_p = this.unquoted(problem)) != null) {
					this._context.add(t19673_p!);
				} else {
					MermaidDiagnostic t19674_new = problem.copy();
					t19674_new.code = "Yaml";
					this._context.add(t19674_new);
				}
			}
		}
		if (value == null) {
			return null;
		}
		if (value!.kind == 0) {
			return this.failStringStringIntIntInt("Yaml", "A mockup needs the key 'body' with its elements.", line + 1, 1, 0);
		}
		if (value!.kind != 5) {
			return this.failStringStringIntIntInt("Yaml", "A mockup's body is a mapping with the key 'body', such as 'body:' and under it '  - h1: Plans'.", line + 1, 1, 0);
		}
		MockupDocument document = MockupDocument();
		bool hasBody = false;
		for (int i = 0; i < value!.entries.length; i++) {
			(String, MermaidValue) pair = value!.entryAt(i);
			String key = pair.$1;
			MermaidValue entry = pair.$2;
			YamlSpan keySpan = this._spans.key(value!, i);
			YamlSpan valueSpan = this._spans.value(value!, i);
			if (key == "body") {
				hasBody = true;
				this.readChildren(entry, valueSpan, document.body, "body");
			} else if (key == "style") {
				String? css = null;
				if ((css = this.text(entry, "style", valueSpan)) != null) {
					document.styleText = css!;
					MockupCssReader.readRules(chars(css!), 0, css!.length, this.textPlace(valueSpan), document.rules, this._context.add);
				}
			} else if (key == "preset") {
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
				this.failStringStringYamlSpan("NotBuilt", "'${key}' is not built yet. This version reads ${MockupProblems.list(MockupParser.BodyKeys, 0, MockupParser.BodyKeys.length, "and")}.", keySpan);
			} else {
				this.failStringStringYamlSpan("UnknownKey", "'${key}' is not a key of a mockup. The keys are ${MockupProblems.list(MockupParser.BodyKeys, 0, MockupParser.BodyKeys.length, "and")}.", keySpan);
			}
		}
		if (!hasBody) {
			this.failStringStringIntIntInt("Yaml", "A mockup needs the key 'body' with its elements.", line + 1, 1, 0);
		}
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
		List<MermaidDiagnostic> t19676_l = this._context.diagnostics;
		int t19677_n = t19676_l.length;
		for (int t19678_i = 0; t19678_i < t19677_n; t19678_i++) {
			MermaidDiagnostic diagnostic = t19676_l[t19678_i];
			{
				if (diagnostic.severity == 0) {
					return null;
				}
			}
		}
		return this._failed ? null : document;
	}

	void drawAndCheck(MockupDocument document, bool placed) {
		int resolved = this._ins.length;
		this.draw(document);
		if (!(identical(document.drawn, document.body))) {
			if (placed) {
				this._onePerPlace = <(int, int)>{};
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
		MermaidValue? value = YamlReader.read(this.source_a, this._source_o, this._source_n, problems, this._context.limits, 1, 1, this._context.checkpoint, this._spans, true);
		List<MermaidDiagnostic> t19679_l = problems;
		int t19680_n = t19679_l.length;
		for (int t19681_i = 0; t19681_i < t19680_n; t19681_i++) {
			MermaidDiagnostic problem = t19679_l[t19681_i];
			{
				this.failStringStringIntIntInt("Yaml", problem.message, problem.line, problem.column, problem.length);
			}
		}
		MockupDataSet? set = (value == null) ? null : this.readSet(name, value!, YamlSpan.ofIntIntInt(1, 1, 0));
		return this._failed ? null : set;
	}

	static MockupDocument? redraw(MockupDocument written, List<MockupDataSet> data, MockupParseContext context) {
		MockupDocument t19682_new = MockupDocument();
		t19682_new.body = written.body;
		t19682_new.components = written.components;
		t19682_new.data = data;
		t19682_new.rules = written.rules;
		t19682_new.states = written.states;
		MockupDocument document = written.copyPreambleTo<MockupDocument>(t19682_new);
		document.styleText = written.styleText;
		document.preset = written.preset;
		document.canvasWidth = written.canvasWidth;
		document.canvasHeight = written.canvasHeight;
		document.fillSeed = written.fillSeed;
		document.source = written.source;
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
		this._ins.add((element, names));
	}

	void resolveStates(MockupDocument document) {
		String states = this.resolveIns(document, 0);
		List<MockupRule> t19684_l = document.rules;
		int t19685_n = t19684_l.length;
		for (int t19686_i = 0; t19686_i < t19685_n; t19686_i++) {
			MockupRule rule = t19684_l[t19686_i];
			{
				List<MockupSelector> t19687_l = rule.selectors;
				int t19688_n = t19687_l.length;
				for (int t19689_i = 0; t19689_i < t19688_n; t19689_i++) {
					MockupSelector selector = t19687_l[t19689_i];
					{
						List<MockupCompound> t19690_l = selector.compounds;
						int t19691_n = t19690_l.length;
						for (int t19692_i = 0; t19692_i < t19691_n; t19692_i++) {
							MockupCompound compound = t19690_l[t19692_i];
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
			(MockupElement, List<(String, int, int)>) t19693_t = this._ins[i];
			MockupElement? element = t19693_t.$1;
			List<(String, int, int)>? written = t19693_t.$2;
			element!.in_ = <String>[];
			List<(String, int, int)> t19694_l = written!;
			int t19695_n = t19694_l.length;
			for (int t19696_i = 0; t19696_i < t19695_n; t19696_i++) {
				(String, int, int) t19697_e = t19694_l[t19696_i];
				String name = t19697_e.$1;
				int line = t19697_e.$2;
				int column = t19697_e.$3;
				{
					MockupState? state = null;
					if ((state = ListMembers.find<MockupState>(document.states, (MockupState s) => s.name == name!)) != null) {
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
		List<String> t19699_l = compound.classes;
		int t19700_n = t19699_l.length;
		for (int t19701_i = 0; t19701_i < t19700_n; t19701_i++) {
			String name = t19699_l[t19701_i];
			{
				if (name.startsWith("state-") && (ListMembers.find<MockupState>(document.states, (MockupState s) => s.class_ == name) == null)) {
					this.failStringStringIntIntInt("UnknownState", "The class '.${name}' names no state. ${states}", rule.line, rule.column, 0);
				}
			}
		}
		List<MockupCompound> t19702_l = compound.not;
		int t19703_n = t19702_l.length;
		for (int t19704_i = 0; t19704_i < t19703_n; t19704_i++) {
			MockupCompound not = t19702_l[t19704_i];
			{
				this.checkStateClasses(not, document, rule, states);
			}
		}
	}

	void checkParents(List<MockupElement> elements, MockupElement? parent) {
		bool rowsSeen = false;
		bool footSeen = false;
		for (int index = 0; index < elements.length; index++) {
			MockupElement element = elements[index];
			String tag = element.tag;
			if (element.isUse || ((parent != null) && (parent!.isUse == true))) {
				this.checkParents(element.children, element);
				continue;
			}
			String? owner = null;
			if (((owner = MockupParser.firstChildOf(tag)) != null) && ((((parent == null) ? null : parent!.tag) != owner!) || (index != 0))) {
				this.failStringStringIntIntInt("InvalidElement", "${MockupParser.firstChildReason(tag)}, so it is the first child of a ${owner!}, and its parent is ${MockupParser.parent(parent)}. Put it first under a ${owner!}, such as '- ${owner!}:' with '- ${tag}: ${element.text ?? MockupParser.firstChildExample(tag)}' under it.", element.line, element.column, 0);
			}
			MockupElement t19708_p;
			List<MockupElement> t19707_p;
			if (((tag == "details") && ((element.children.length == 0) || (element.children[0].tag != "summary"))) && (!(((t19707_p = element.children) != null) && ((t19707_p.length >= 1) && (((t19708_p = t19707_p[0]) != null) && (t19708_p.isUse == true)))))) {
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
			String? t19710_p = null;
			if ((tag == "tr") && (!(((((t19710_p = (parent == null) ? null : parent!.tag) == "table") || (t19710_p == "thead")) || (t19710_p == "tbody")) || (t19710_p == "tfoot")))) {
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
			String? t19711_p = null;
			if ((tag == "li") && (!(((t19711_p = (parent == null) ? null : parent!.tag) == "ul") || (t19711_p == "ol")))) {
				this.failStringStringIntIntInt("InvalidElement", "An 'li' is an item of a list, and its parent is ${MockupParser.parent(parent)}. Put it under a list, such as '- ul:' with '- li: ${element.text ?? "Plan"}' under it.", element.line, element.column, 0);
			} else {
				String? t19712_p;
				if ((((t19712_p = (parent == null) ? null : parent!.tag) == "ul") || (t19712_p == "ol")) && (tag != "li")) {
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
		List<MockupElement> t19713_l = select.children;
		int t19714_n = t19713_l.length;
		for (int t19715_i = 0; t19715_i < t19714_n; t19715_i++) {
			MockupElement option = t19713_l[t19715_i];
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
		if (!MockupPresets.has(name!)) {
			(List<String?>, int, int) t19720_r = MockupPresets.names;
			List<String?> t19717_a = t19720_r.$1;
			int t19718_o = t19720_r.$2;
			int t19719_n = t19720_r.$3;
			this.failStringStringYamlSpan("UnknownPreset", "'${name!}' is not a preset. The presets are ${MockupProblems.list(t19717_a, t19718_o, t19719_n, "and")}.", span);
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
		int t19724_s = value.kind;
		if (t19724_s == 0) {
		} else if ((t19724_s == 3) && (element!.tag == "icon")) {
			element!.name = value.string;
		} else if ((t19724_s == 3) && (element!.tag == "select")) {
			this.failStringStringYamlSpan("InvalidElement", "'select' holds no text. It shows its value, such as '- select: { value: Monthly }', or its options, such as '- select:' with '- option: Monthly' under it.", valueSpan);
		} else if (((t19724_s == 3) && element!.holdsNothing) || ((t19724_s == 4) && element!.holdsNothing)) {
			this.failStringStringYamlSpan("InvalidElement", MockupParser.holdsNothing(element!.tag), valueSpan);
		} else if (t19724_s == 3) {
			element!.text = value.string;
		} else if ((t19724_s == 4) && MockupParser.isRuns(element!.tag, value)) {
			element!.runs = <MockupRun>[];
			this.readRuns(value, valueSpan, element!.runs!);
		} else if (t19724_s == 4) {
			this.readChildren(value, valueSpan, element!.children, key);
		} else if (t19724_s == 5) {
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
		List<MermaidValue> t19725_l = list.items;
		int t19726_n = t19725_l.length;
		for (int t19727_i = 0; t19727_i < t19726_n; t19727_i++) {
			MermaidValue item = t19725_l[t19727_i];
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
		int t19730_s = value.kind;
		if (t19730_s == 3) {
			run!.text = value.string;
		} else if (t19730_s == 4) {
			run!.runs = <MockupRun>[];
			this.readRuns(value, valueSpan, run!.runs!);
		} else if (t19730_s == 5) {
			for (int i = 0; i < value.entries.length; i++) {
				(String, MermaidValue) pair = value.entryAt(i);
				YamlSpan place = this._spans.key(value, i);
				YamlSpan span = this._spans.value(value, i);
				String t19731_p;
				if ((run!.tag != "a") || (!(((t19731_p = pair.$1) == "text") || (t19731_p == "href")))) {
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
			int row = ArrayIndexOf.indexOfStringArrayString(MockupParser.Attributes, name);
			if (row < 0) {
				if (ArrayIndexOf.indexOfStringArrayString(MockupParser.NotBuiltAttributes, name) >= 0) {
					this.failStringStringYamlSpan("NotBuilt", "The attribute '${name}' is not built yet. This version reads ${MockupProblems.list(MockupParser.Attributes, 0, MockupParser.Attributes.length, "and")}.", keySpan);
				} else if (name == "rowspan") {
					this.failStringStringYamlSpan("UnknownAttribute", "'rowspan' is not supported. A cell spans one row, so write a cell in each row it would span, and leave the ones under the first empty.", keySpan);
				} else {
					this.failStringStringYamlSpan("UnknownAttribute", "'${name}' is not an attribute. The attributes are ${MockupProblems.list(MockupParser.Attributes, 0, MockupParser.Attributes.length, "and")}.", keySpan);
				}
				continue;
			}
			List<String?> owners = MockupParser.AttributeTable[row]!.$2;
			if ((owners.length > 0) && (ArrayIndexOf.indexOfStringArrayString(owners, element.tag) < 0)) {
				this.failStringStringYamlSpan("InvalidElement", "'${name}' is an attribute of ${MockupProblems.list(owners, 0, owners.length, "and")}, and not of '${element.tag}'.", keySpan);
				continue;
			}
			if ((((value.kind == 3) && value.string.contains(String.fromCharCode(36))) && (ArrayIndexOf.indexOfStringArrayString(MockupParser.ReadForEachRow, name) >= 0)) && ((name != "value") || (element.tag == "progress"))) {
				MockupRawAttribute raw = MockupRawAttribute(name, value.string);
				raw.keyAt = keySpan;
				raw.valueAt = valueSpan;
				element.raw = element.raw ?? (<MockupRawAttribute>[]);
				element.raw!.add(raw);
				continue;
			}
			int read = this.readAttribute(element, elementKey, name, value, keySpan, valueSpan);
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

	void checkToggle(MockupElement element, YamlSpan? shown, YamlSpan? toggled) {
		if (element.isToggle && (shown != null)) {
			this.failStringStringYamlSpan("InvalidElement", "An input of type ${element.type ?? ""} shows no text. Put its label in an element beside it, such as '- p: Remember me'.", shown!);
		}
		if ((toggled != null) && (!element.isToggle)) {
			this.failStringStringYamlSpan("InvalidElement", "'checked' is for an input of type checkbox or radio, such as '- input: { type: checkbox, checked: true }'.", toggled!);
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
				int t19734_p = 0;
				if (IntParse.tryParseStringIntOutInt(span!, 0, columns) && (((t19734_p = columns[0]) >= 1) && (t19734_p <= 1000))) {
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
				MockupCssReader.readDeclarations(chars(css!), 0, css!.length, this.textPlace(valueSpan), element.style, this._context.add);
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
				int t19738_s = field!.startsWith(String.fromCharCode(33)) ? 1 : 0;
				if (MockupParser.isField(chars(field!), t19738_s, field!.length - t19738_s)) {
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
				Uint16List t19741_a = chars(classes!);
				int t19742_o = 0;
				int t19743_n = classes!.length;
				int t19744_c = 32;
				int t19745_s = 0;
				int t19746_e = CharSpan.splitEnd(t19741_a, t19742_o, t19743_n, t19745_s, t19744_c);
				for (; t19745_s <= t19743_n; t19745_s = t19746_e + 1, t19746_e = CharSpan.splitEnd(t19741_a, t19742_o, t19743_n, t19745_s, t19744_c)) {
					{
						Uint16List one_a = chars(classes!);
						int one_o = t19745_s;
						int one_n = t19746_e - t19745_s;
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
		int t19749_p = CharSpan.trimEndCharSpan(rest_a, rest_o, (lineEnd < 0) ? rest_n : lineEnd);
		int t19750_o = t19749_p ~/ 67108864;
		int t19751_n = t19749_p % 67108864;
		Uint16List line_a = rest_a;
		int line_o = t19750_o;
		int line_n = t19751_n;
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
			int t19752_p = 0;
			if ((item && (at < line_n)) && ((((((((t19752_p = line_a[line_o + at]) == 44) || (t19752_p == 33)) || (t19752_p == 37)) || (t19752_p == 64)) || (t19752_p == 96)) || (t19752_p == 38)) || (t19752_p == 42))) {
				start = at;
			} else {
				return null;
			}
		}
		Uint16List value_a = line_a;
		int value_o = line_o + start;
		int value_n = line_n - start;
		int comment = CharSpan.indexOf(value_a, value_o, value_n, chars(" #"), 0, 2);
		int t19753_p = CharSpan.trimEndCharSpan(value_a, value_o, (comment < 0) ? value_n : comment);
		int t19754_o = t19753_p ~/ 67108864;
		int t19755_n = t19753_p % 67108864;
		int t19756_o = t19754_o;
		int t19757_n = t19755_n;
		value_a = value_a;
		value_o = t19756_o;
		value_n = t19757_n;
		if ((value_n == 0) || (problem.column < (start + 1))) {
			return null;
		}
		String text = String.fromCharCodes(value_a, value_o, value_o + value_n);
		String? reason = MockupParser.unquotedReason(value_a, value_o, value_n);
		return (reason == null) ? null : MockupProblems.error("Yaml", "The text '${text}' ${reason!}, so it needs quotes. Write ${MockupParser.quoted(text)}.", problem.line, start + 1, text.length);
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
			int t19758_p;
			while ((header < value_n) && ((((t19758_p = value_a[value_o + header]) == 43) || (t19758_p == 45)) || CharIsAscii.isAsciiDigit(value_a[value_o + header]))) {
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
		int offset = this.offsetOf(span.line, span.column);
		if (offset >= this._source_n) {
			return MockupTextPlace.ofIntIntInt(span.line, span.column, 0);
		}
		int t19759_p;
		if (((t19759_p = this.source_a[this._source_o + offset]) == 34) || (t19759_p == 39)) {
			return MockupTextPlace.ofIntIntInt(span.line, span.column + 1, 0);
		}
		int t19760_p;
		if (!(((t19760_p = this.source_a[this._source_o + offset]) == 124) || (t19760_p == 62))) {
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
		this._failed = true;
		if ((this._onePerPlace != null) && (!this._onePerPlace!.add((line, column)))) {
			return null;
		}
		this._context.add(MockupProblems.error(code, "${this._prefix ?? ""}${message}", line, column, length));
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
