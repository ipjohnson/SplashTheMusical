// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class C4Db {
	final List<C4Value?> _boundaryParseStack = <C4Value?>[C4Value.string("")];
	C4Value _currentBoundaryParse = C4Value.string("global");
	C4Value? _parentBoundaryParse = C4Value.string("");
	int kind = 0;
	late final String title;
	final List<C4DbItem> shapes = <C4DbItem>[];
	final List<C4DbItem> boundaries = <C4DbItem>[];
	final List<C4DbItem> rels = <C4DbItem>[];
	double shapeInRow = 4.0;
	double boundaryInRow = 2.0;
	static final List<String?> ElementStyleFields = C4Db.buildElementStyleFields();

	C4Db(C4Document document) {
		this.kind = document.kind;
		this.title = document.diagramTitle ?? "";
		C4DbItem global = C4DbItem();
		global.setItem("alias", C4Value.string("global"));
		global.setItem("label", C4Value.textObject("global"));
		global.setItem("type", C4Value.textObject("global"));
		global.setItem("parentBoundary", C4Value.string(""));
		this.boundaries.add(global);
	}

	static bool isTextField(String name) {
		return (((name == "label") || (name == "descr")) || (name == "techn")) || (name == "type");
	}

	static C4Db from(C4Document document) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		C4Db db = C4Db(document);
		db.run(document.statements);
		return db;
	}

	C4DbItem? shape(C4Value alias) {
		return C4Db.find(this.shapes, alias) ?? C4Db.find(this.boundaries, alias);
	}

	C4DbItem? relWithUnknownEnd() {
		List<C4DbItem> t7538_l = this.rels;
		int t7539_n = t7538_l.length;
		for (int t7540_i = 0; t7540_i < t7539_n; t7540_i++) {
			C4DbItem rel = t7538_l[t7540_i];
			{
				if ((this.shape(rel.getItem("from") ?? (C4Value())) == null) || (this.shape(rel.getItem("to") ?? (C4Value())) == null)) {
					return rel;
				}
			}
		}
		return null;
	}

	void run(List<C4Statement> statements) {
		List<C4Statement> t7541_l = statements;
		int t7542_n = t7541_l.length;
		for (int t7543_i = 0; t7543_i < t7542_n; t7543_i++) {
			C4Statement statement = t7541_l[t7543_i];
			{
				List<C4Value?> args = C4Db.arguments(statement.arguments_);
				C4Element? element = null;
				C4Boundary? boundary = null;
				C4Relation? relation = null;
				C4Statement t7544_s = statement;
				if ((element = t7544_s is C4Element ? t7544_s as C4Element : null) != null) {
					this.addElement(element!.kind, args);
				} else if ((boundary = t7544_s is C4Boundary ? t7544_s as C4Boundary : null) != null) {
					this.addBoundary(boundary!.kind, args);
					this.run(boundary!.statements);
					this.popBoundaryParseStack();
				} else if ((relation = t7544_s is C4Relation ? t7544_s as C4Relation : null) != null) {
					if ((relation!.kind == 11) && (args.length > 0)) {
						args.removeAt(0);
					}
					this.addRel(C4Db.relType(relation!.kind), args);
				} else if ((t7544_s is C4Update) && ((t7544_s as C4Update).kind == 0)) {
					this.updateElStyle(args);
				} else if ((t7544_s is C4Update) && ((t7544_s as C4Update).kind == 1)) {
					this.updateRelStyle(args);
				} else if (t7544_s is C4Update) {
					this.updateLayoutConfig(args);
				}
			}
		}
	}

	static List<C4Value?> arguments(List<C4Argument> arguments_) {
		List<C4Value?> values = <C4Value?>[];
		List<C4Argument> t7547_l = arguments_;
		int t7548_n = t7547_l.length;
		for (int t7549_i = 0; t7549_i < t7548_n; t7549_i++) {
			C4Argument argument = t7547_l[t7549_i];
			{
				values.add((argument.name == null) ? C4Value.string(argument.value) : C4Value.object(argument));
			}
		}
		return values;
	}

	static C4Value? at(List<C4Value?> args, int index) {
		return (index < args.length) ? args[index] : null;
	}

	static String shapeType(int kind) {
		return (kind == 0) ? "person" : ((kind == 1) ? "external_person" : ((kind == 2) ? "system" : ((kind == 3) ? "system_db" : ((kind == 4) ? "system_queue" : ((kind == 5) ? "external_system" : ((kind == 6) ? "external_system_db" : ((kind == 7) ? "external_system_queue" : ((kind == 8) ? "container" : ((kind == 9) ? "container_db" : ((kind == 10) ? "container_queue" : ((kind == 11) ? "external_container" : ((kind == 12) ? "external_container_db" : ((kind == 13) ? "external_container_queue" : ((kind == 14) ? "component" : ((kind == 15) ? "component_db" : ((kind == 16) ? "component_queue" : ((kind == 17) ? "external_component" : ((kind == 18) ? "external_component_db" : "external_component_queue"))))))))))))))))));
	}

	static String relType(int kind) {
		return (kind == 1) ? "birel" : (((kind == 2) || (kind == 3)) ? "rel_u" : (((kind == 4) || (kind == 5)) ? "rel_d" : (((kind == 6) || (kind == 7)) ? "rel_l" : (((kind == 8) || (kind == 9)) ? "rel_r" : ((kind == 10) ? "rel_b" : "rel")))));
	}

	void addElement(int kind, List<C4Value?> args) {
		C4Value alias = C4Db.at(args, 0) ?? (C4Value());
		C4DbItem? shape = C4Db.find(this.shapes, alias);
		if (shape == null) {
			shape = C4DbItem();
			shape!.setItem("alias", alias);
			this.shapes.add(shape!);
		}
		shape!.setItem("label", C4Value.wrap(C4Db.at(args, 1) ?? C4Value.string("")));
		bool withTechn = kind >= 8;
		int next = 2;
		if (withTechn) {
			C4Db.setText(shape!, "techn", C4Db.at(args, next++));
		}
		C4Db.setText(shape!, "descr", C4Db.at(args, next++));
		C4Db.assignAttribute(shape!, "sprite", C4Db.at(args, next++));
		C4Db.assignAttribute(shape!, "tags", C4Db.at(args, next++));
		C4Db.assignAttribute(shape!, "link", C4Db.at(args, next));
		shape!.setItem("typeC4Shape", C4Value.textObject(C4Db.shapeType(kind)));
		shape!.setItem("parentBoundary", this._currentBoundaryParse);
	}

	void addBoundary(int kind, List<C4Value?> args) {
		String? inserted = (kind == 1) ? "ENTERPRISE" : ((kind == 2) ? "SYSTEM" : ((kind == 3) ? "CONTAINER" : null));
		if (inserted != null) {
			args.insert(math.min(2, args.length), C4Value.string(inserted!));
		}
		C4Value alias = C4Db.at(args, 0) ?? (C4Value());
		C4DbItem? boundary = C4Db.find(this.boundaries, alias);
		if (boundary == null) {
			boundary = C4DbItem();
			boundary!.setItem("alias", alias);
			this.boundaries.add(boundary!);
		}
		boundary!.setItem("label", C4Value.wrap(C4Db.at(args, 1) ?? C4Value.string("")));
		bool node = (((kind == 4) || (kind == 5)) || (kind == 6)) || (kind == 7);
		C4Value? type = C4Db.at(args, 2);
		if (type == null) {
			boundary!.setItem("type", C4Value.textObject((kind == 3) ? "container" : (node ? "node" : "system")));
		} else {
			C4Db.setNamedOr(boundary!, "type", type!);
		}
		if (node) {
			C4Db.setText(boundary!, "descr", C4Db.at(args, 3));
			C4Db.assignAttribute(boundary!, "tags", C4Db.at(args, 5));
			C4Db.assignAttribute(boundary!, "link", C4Db.at(args, 6));
			boundary!.setItem("nodeType", C4Value.string((kind == 6) ? "nodeL" : ((kind == 7) ? "nodeR" : "node")));
		} else {
			C4Db.assignAttribute(boundary!, "tags", C4Db.at(args, 3));
			C4Db.assignAttribute(boundary!, "link", C4Db.at(args, 4));
		}
		boundary!.setItem("parentBoundary", this._currentBoundaryParse);
		this._parentBoundaryParse = this._currentBoundaryParse;
		this._currentBoundaryParse = alias;
		this._boundaryParseStack.add(this._parentBoundaryParse!);
	}

	void popBoundaryParseStack() {
		this._currentBoundaryParse = this._parentBoundaryParse ?? (C4Value());
		this.pop();
		this._parentBoundaryParse = this.pop();
		this._boundaryParseStack.add(this._parentBoundaryParse);
	}

	C4Value? pop() {
		if (this._boundaryParseStack.length == 0) {
			return null;
		}
		C4Value? last = this._boundaryParseStack[this._boundaryParseStack.length - 1];
		this._boundaryParseStack.removeAt(this._boundaryParseStack.length - 1);
		return last;
	}

	void addRel(String type, List<C4Value?> args) {
		C4Value? t7550_p;
		C4Value? t7551_p = null;
		C4Value? t7552_p = null;
		if ((((t7550_p = C4Db.at(args, 0)) == null) || ((t7551_p = C4Db.at(args, 1)) == null)) || ((t7552_p = C4Db.at(args, 2)) == null)) {
			return;
		}
		C4DbItem? rel = null;
		List<C4DbItem> t7553_l = this.rels;
		int t7554_n = t7553_l.length;
		for (int t7555_i = 0; t7555_i < t7554_n; t7555_i++) {
			C4DbItem old = t7553_l[t7555_i];
			{
				if (C4Value.same(old.getItem("from"), t7550_p!) && C4Value.same(old.getItem("to"), t7551_p!)) {
					rel = old;
					break;
				}
			}
		}
		if (rel == null) {
			rel = C4DbItem();
			this.rels.add(rel!);
		}
		rel!.setItem("type", C4Value.string(type));
		rel!.setItem("from", t7550_p!);
		rel!.setItem("to", t7551_p!);
		rel!.setItem("label", C4Value.wrap(t7552_p!));
		C4Db.setText(rel!, "techn", C4Db.at(args, 3));
		C4Db.setText(rel!, "descr", C4Db.at(args, 4));
		C4Db.assignAttribute(rel!, "sprite", C4Db.at(args, 5));
		C4Db.assignAttribute(rel!, "tags", C4Db.at(args, 6));
		C4Db.assignAttribute(rel!, "link", C4Db.at(args, 7));
	}

	static List<String?> buildElementStyleFields() {
		return <String?>["bgColor", "fontColor", "borderColor", "shadowing", "shape", "sprite", "techn", "legendText", "legendSprite"];
	}

	void updateElStyle(List<C4Value?> args) {
		C4Value name = C4Db.at(args, 0) ?? (C4Value());
		C4DbItem? item = C4Db.find(this.shapes, name) ?? C4Db.find(this.boundaries, name);
		if (item == null) {
			return;
		}
		for (int i = 0; i < C4Db.ElementStyleFields.length; i++) {
			C4Value? t7556_p;
			if ((t7556_p = C4Db.at(args, i + 1)) != null) {
				C4Db.setRaw(item!, C4Db.ElementStyleFields[i]!, t7556_p!, false);
			}
		}
	}

	void updateRelStyle(List<C4Value?> args) {
		C4Value from = C4Db.at(args, 0) ?? (C4Value());
		C4Value to = C4Db.at(args, 1) ?? (C4Value());
		C4DbItem? rel = null;
		List<C4DbItem> t7557_l = this.rels;
		int t7558_n = t7557_l.length;
		for (int t7559_i = 0; t7559_i < t7558_n; t7559_i++) {
			C4DbItem old = t7557_l[t7559_i];
			{
				if (C4Value.same(old.getItem("from"), from) && C4Value.same(old.getItem("to"), to)) {
					rel = old;
					break;
				}
			}
		}
		if (rel == null) {
			return;
		}
		C4Value? t7560_p;
		if ((t7560_p = C4Db.at(args, 2)) != null) {
			C4Db.setRaw(rel!, "textColor", t7560_p!, false);
		}
		C4Value? t7561_p;
		if ((t7561_p = C4Db.at(args, 3)) != null) {
			C4Db.setRaw(rel!, "lineColor", t7561_p!, false);
		}
		C4Value? t7562_p;
		if ((t7562_p = C4Db.at(args, 4)) != null) {
			C4Db.setRaw(rel!, "offsetX", t7562_p!, true);
		}
		C4Value? t7563_p;
		if ((t7563_p = C4Db.at(args, 5)) != null) {
			C4Db.setRaw(rel!, "offsetY", t7563_p!, true);
		}
	}

	void updateLayoutConfig(List<C4Value?> args) {
		double shapes = C4Db.parseInt(C4Db.at(args, 0));
		double boundaries = C4Db.parseInt(C4Db.at(args, 1));
		if (shapes >= 1.0) {
			this.shapeInRow = shapes;
		}
		if (boundaries >= 1.0) {
			this.boundaryInRow = boundaries;
		}
	}

	static double parseInt(C4Value? value) {
		if (value == null) {
			return double.nan;
		}
		C4Value given = value!;
		if (given.argument != null) {
			return C4Db.jsParseInt(given.argument!.value);
		}
		return C4Db.jsParseInt(given.text ?? "");
	}

	static void setText(C4DbItem item, String field, C4Value? value) {
		if (value == null) {
			if (item.getItem(field) == null) {
				item.setItem(field, C4Value.textObject(""));
			}
		} else {
			C4Db.setNamedOr(item, field, value!);
		}
	}

	static void setNamedOr(C4DbItem item, String field, C4Value value) {
		C4Argument? argument = null;
		if ((argument = value.argument) != null) {
			item.setItem(argument!.name!, C4Db.isTextField(argument!.name!) ? C4Value.textObject(argument!.value) : C4Value.string(argument!.value));
		} else {
			item.setItem(field, C4Value.wrap(value));
		}
	}

	static void assignAttribute(C4DbItem item, String field, C4Value? value) {
		if (value == null) {
			return;
		}
		C4Argument? argument = null;
		if ((argument = value!.argument) != null) {
			item.setItem(argument!.name!, C4Db.isTextField(argument!.name!) ? C4Value.textObject(argument!.value) : C4Value.string(argument!.value));
		} else {
			item.setItem(field, value!);
		}
	}

	static void setRaw(C4DbItem item, String field, C4Value value, bool number) {
		String name = ((value.argument == null) ? null : value.argument!.name) ?? field;
		String text = (value.argument == null) ? (value.text ?? "") : value.argument!.value;
		item.setItem(name, number ? C4Value.number(C4Db.jsParseInt(text)) : C4Value.string(text));
	}

	static C4DbItem? find(List<C4DbItem> items, C4Value alias) {
		List<C4DbItem> t7566_l = items;
		int t7567_n = t7566_l.length;
		for (int t7568_i = 0; t7568_i < t7567_n; t7568_i++) {
			C4DbItem item = t7566_l[t7568_i];
			{
				if (C4Value.same(item.getItem("alias"), alias)) {
					return item;
				}
			}
		}
		return null;
	}

	static double jsParseInt(String text) {
		int at = 0;
		while ((at < text.length) && PreambleParser.isSpace(text.codeUnitAt(at))) {
			at++;
		}
		double sign = 1.0;
		int t7569_p = 0;
		if ((at < text.length) && (((t7569_p = text.codeUnitAt(at)) == 43) || (t7569_p == 45))) {
			sign = ((text.codeUnitAt(at) == 45) ? (-1) : 1).toDouble();
			at++;
		}
		int t7570_p = 0;
		if ((((at + 1) < text.length) && (text.codeUnitAt(at) == 48)) && (((t7570_p = text.codeUnitAt(at + 1)) == 120) || (t7570_p == 88))) {
			at += 2;
			int start = at;
			double hex = 0.0;
			while ((at < text.length) && CharIsAscii.isAsciiHexDigit(text.codeUnitAt(at))) {
				hex = (hex * 16.0) + ((CharIsAscii.isAsciiDigit(text.codeUnitAt(at)) ? (text.codeUnitAt(at) - 48) : (((text.codeUnitAt(at) | 32) - 97) + 10)).toDouble());
				at++;
			}
			return (at == start) ? double.nan : (sign * hex);
		}
		int digits = at;
		while ((digits < text.length) && CharIsAscii.isAsciiDigit(text.codeUnitAt(digits))) {
			digits++;
		}
		double t7572_c;
		if (digits == at) {
			t7572_c = double.nan;
		} else {
			int t7571_b = digits - at;
			t7572_c = sign * (doubleParse(text.substring(at, at + t7571_b), 0));
		}
		return t7572_c;
	}
}
