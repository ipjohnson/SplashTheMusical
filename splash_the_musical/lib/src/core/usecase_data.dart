// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class UsecaseData {

	static (List<FlowNode>, List<FlowEdge>) get(UsecaseDb db, FlowchartFont actorFont, FlowchartFont usecaseFont, double? cellWrapWidth) {
		if (db == null) {
			throw ArgumentError("ArgumentNullException: db");
		}
		List<FlowNode> nodes = <FlowNode>[];
		int colorIndex = 0;
		int boundaryColorIndex = 0;
		List<UsecaseDbActor> t16538_l = db.actors;
		int t16539_n = t16538_l.length;
		for (int t16540_i = 0; t16540_i < t16539_n; t16540_i++) {
			UsecaseDbActor actor = t16538_l[t16540_i];
			{
				String? stereotype = null;
				FlowNode t16541_new = FlowNode();
				t16541_new.id = actor.id;
				t16541_new.domId = UsecaseData.domId(actor.id);
				t16541_new.label = UsecaseData.label(actor.label);
				t16541_new.labelType = UsecaseData.type(actor.label);
				String t16542_s;
				t16541_new.shape = ((t16542_s = actor.type) == "hollow") ? "usecaseActorHollow" : ((t16542_s == "awesome") ? "usecaseActorAwesome" : ((t16542_s == "icon") ? "usecaseActorIcon" : "usecaseActor"));
				t16541_new.padding = 10.0;
				t16541_new.colorIndex = colorIndex++;
				t16541_new.classes = UsecaseData.classes(<String?>["default", "usecase-actor", "usecase-actor-${actor.type}", actor.business ? "usecase-business" : null], actor.classes);
				t16541_new.cssStyles = <String>[...actor.styles];
				t16541_new.cssCompiledStyles = UsecaseData.compiledStyles(db, actor.classes);
				t16541_new.parentId = actor.parentId;
				t16541_new.labelFont = actorFont;
				t16541_new.usecase = UsecaseNodeContent(0, actor.type, actor.business, ((stereotype = actor.stereotype) != null) ? UsecaseData.escape(stereotype!) : null, null, null, (actor.type == "icon") ? UsecaseData.iconName(actor.icon) : null);
				nodes.add(t16541_new);
			}
		}
		List<UsecaseDbUseCase> t16544_l = db.useCases;
		int t16545_n = t16544_l.length;
		for (int t16546_i = 0; t16546_i < t16545_n; t16546_i++) {
			UsecaseDbUseCase useCase = t16544_l[t16546_i];
			{
				bool ellipse = useCase.shape == "ellipse";
				bool business = ellipse && useCase.business;
				String label = UsecaseData.label(useCase.label);
				int type = UsecaseData.type(useCase.label);
				String? text = null;
				String? stereotype = ((text = useCase.stereotype) != null) ? UsecaseData.escape(text!) : null;
				if ((stereotype != null) && (!business)) {
					label = "\u00ab${UsecaseData.escapeMarkdown(stereotype!)}\u00bb<br/>${(type == 2) ? label : UsecaseData.escapeMarkdown(label)}";
					type = 2;
					stereotype = null;
				}
				FlowNode t16548_new = FlowNode();
				t16548_new.id = useCase.id;
				t16548_new.domId = UsecaseData.domId(useCase.id);
				t16548_new.label = label;
				t16548_new.labelType = type;
				t16548_new.shape = business ? "usecaseBusiness" : (ellipse ? "usecaseEllipse" : useCase.shape);
				t16548_new.padding = (ellipse ? 20 : 10).toDouble();
				t16548_new.colorIndex = colorIndex++;
				t16548_new.classes = UsecaseData.classes(<String?>["default", "usecase-element", "usecase-${useCase.shape}", useCase.business ? "usecase-business" : null], useCase.classes);
				t16548_new.cssStyles = <String>[...useCase.styles];
				t16548_new.cssCompiledStyles = UsecaseData.compiledStyles(db, useCase.classes);
				t16548_new.parentId = useCase.parentId;
				t16548_new.labelFont = usecaseFont;
				t16548_new.spreadPorts = ellipse;
				t16548_new.usecase = ellipse ? (UsecaseNodeContent(business ? 2 : 1, "normal", business, stereotype, null, null, null)) : null;
				nodes.add(t16548_new);
			}
		}
		List<UsecaseDbNote> t16549_l = db.notes;
		int t16550_n = t16549_l.length;
		for (int t16551_i = 0; t16551_i < t16550_n; t16551_i++) {
			UsecaseDbNote note = t16549_l[t16551_i];
			{
				FlowNode t16552_new = FlowNode();
				t16552_new.id = note.id;
				t16552_new.domId = UsecaseData.domId(note.id);
				t16552_new.label = UsecaseData.label(note.label);
				t16552_new.labelType = UsecaseData.type(note.label);
				t16552_new.shape = "note";
				t16552_new.padding = 10.0;
				t16552_new.classes = "default usecase-note";
				nodes.add(t16552_new);
			}
		}
		List<UsecaseDbJson> t16553_l = db.jsonNodes;
		int t16554_n = t16553_l.length;
		for (int t16555_i = 0; t16555_i < t16554_n; t16555_i++) {
			UsecaseDbJson json = t16553_l[t16555_i];
			{
				UsecaseNodeContent content = UsecaseNodeContent(3, "normal", false, null, UsecaseData.escapedRows(json.rows), null, null);
				content.cellWrapWidth = (((cellWrapWidth != null) && (cellWrapWidth! != 0.0)) && (!cellWrapWidth!.isNaN)) ? cellWrapWidth! : 200.0;
				FlowNode t16556_new = FlowNode();
				t16556_new.id = json.id;
				t16556_new.domId = UsecaseData.domId(json.id);
				t16556_new.label = UsecaseData.escape(json.id);
				t16556_new.labelType = 1;
				t16556_new.shape = "usecaseJsonTable";
				t16556_new.padding = 10.0;
				t16556_new.classes = UsecaseData.classes(<String?>["default", "usecase-json-table"], json.classes);
				t16556_new.cssStyles = <String>[...json.styles];
				t16556_new.cssCompiledStyles = UsecaseData.compiledStyles(db, json.classes);
				t16556_new.usecase = content;
				nodes.add(t16556_new);
			}
		}
		List<UsecaseDbBoundary> t16557_l = db.boundaries;
		int t16558_n = t16557_l.length;
		for (int t16559_i = 0; t16559_i < t16558_n; t16559_i++) {
			UsecaseDbBoundary boundary = t16557_l[t16559_i];
			{
				FlowNode t16560_new = FlowNode();
				t16560_new.id = boundary.id;
				t16560_new.domId = UsecaseData.domId(boundary.id);
				t16560_new.isGroup = true;
				t16560_new.label = UsecaseData.label(boundary.label);
				t16560_new.labelType = UsecaseData.type(boundary.label);
				t16560_new.shape = "usecaseSystemBoundary";
				t16560_new.padding = 20.0;
				t16560_new.colorIndex = boundaryColorIndex++;
				t16560_new.classes = UsecaseData.classes(<String?>["default", "system-boundary", "system-boundary-${boundary.type}"], boundary.classes);
				t16560_new.cssStyles = <String>[...boundary.styles];
				t16560_new.cssCompiledStyles = UsecaseData.compiledStyles(db, boundary.classes);
				t16560_new.usecase = UsecaseNodeContent(4, "normal", false, null, null, boundary.type, null);
				nodes.add(t16560_new);
			}
		}
		List<FlowEdge> edges = <FlowEdge>[];
		List<UsecaseDbRelationship> t16561_l = db.relationships;
		int t16562_n = t16561_l.length;
		for (int t16563_i = 0; t16563_i < t16562_n; t16563_i++) {
			UsecaseDbRelationship relationship = t16561_l[t16563_i];
			{
				int t16564_s;
				(String, String) t16565_t = (((t16564_s = relationship.type) == 1) || (t16564_s == 2)) ? ("none", "arrow_point") : ((t16564_s == 3) ? ("none", "extension") : UsecaseData.markers(relationship.arrow));
				String? start = t16565_t.$1;
				String? end = t16565_t.$2;
				int t16566_s;
				UsecaseText? labelText = ((t16566_s = relationship.type) == 1) ? (UsecaseText("\u00abinclude\u00bb", false)) : ((t16566_s == 2) ? (UsecaseText("\u00abextend\u00bb", false)) : ((t16566_s == 0) ? relationship.label : null));
				String type = UsecaseData.typeName(relationship.type);
				bool animated = relationship.animate || (relationship.animation != null);
				String? animation = animated ? "edge-animation-${relationship.animation ?? "fast"}" : null;
				FlowEdge t16567_new = FlowEdge();
				t16567_new.id = relationship.id;
				t16567_new.index = edges.length;
				t16567_new.start = relationship.source;
				t16567_new.end = relationship.target;
				t16567_new.label = (labelText == null) ? "" : UsecaseData.label(labelText!);
				t16567_new.labelType = (labelText == null) ? 1 : UsecaseData.type(labelText!);
				t16567_new.minLen = relationship.minlen.toDouble();
				t16567_new.arrowTypeStart = start!;
				t16567_new.arrowTypeEnd = end!;
				int t16568_p;
				t16567_new.pattern = (((t16568_p = relationship.type) == 1) || (t16568_p == 2)) ? "dotted" : "solid";
				t16567_new.classes = UsecaseData.classes(<String?>["default", "relationship", "relationship-${type}"], <String>[...relationship.classes, ...((animation == null) ? (<String?>[]) : (<String?>[animation!])).cast<String>()]);
				t16567_new.styles = <String>[...relationship.styles];
				t16567_new.cssCompiledStyles = UsecaseData.compiledStyles(db, relationship.classes);
				t16567_new.animated = animated;
				t16567_new.animationClass = animation;
				edges.add(t16567_new);
			}
		}
		List<UsecaseDbNote> t16569_l = db.notes;
		int t16570_n = t16569_l.length;
		for (int t16571_i = 0; t16571_i < t16570_n; t16571_i++) {
			UsecaseDbNote note = t16569_l[t16571_i];
			{
				FlowEdge t16572_new = FlowEdge();
				t16572_new.id = "${note.id}-edge";
				t16572_new.index = edges.length;
				t16572_new.start = note.id;
				t16572_new.end = note.target;
				t16572_new.arrowTypeStart = "none";
				t16572_new.arrowTypeEnd = "none";
				t16572_new.pattern = "dotted";
				t16572_new.classes = "default relationship relationship-note";
				t16572_new.cssCompiledStyles = UsecaseData.compiledStyles(db, <String>[]);
				edges.add(t16572_new);
			}
		}
		return (nodes, edges);
	}

	static String domId(String id) {
		int t16573_b = id.length;
		StringBuffer text = StringBuffer();
		bool inRun = false;
		String t16574_l = id;
		int t16575_n = t16574_l.length;
		for (int t16576_i = 0; t16576_i < t16575_n; t16576_i++) {
			int c = t16574_l.codeUnitAt(t16576_i);
			{
				if (CharIsAscii.isAsciiLetterOrDigit(c) || ((c == 95) || (c == 45))) {
					(text..writeCharCode(c));
					inRun = false;
				} else if (!inRun) {
					(text..writeCharCode(95));
					inRun = true;
				}
			}
		}
		String trimmed = StringTrim.trimStringChar(text.toString(), 95);
		return "usecase-${(trimmed.length > 0) ? trimmed : "element"}";
	}

	static String iconName(String? icon) {
		return (icon == null) ? "fa:" : (icon!.contains(String.fromCharCode(58)) ? icon! : "fa:${icon!}");
	}

	static String escape(String text) {
		return (StringSearch.indexOfAny(text, Uint16List.fromList([38, 60, 62])) < 0) ? text : StringReplace.replaceStringStringString(StringReplace.replaceStringStringString(StringReplace.replaceStringStringString(text, "&", "&amp;"), "<", "&lt;"), ">", "&gt;");
	}

	static String escapeMarkdown(String text) {
		if (StringSearch.indexOfAny(text, Uint16List.fromList([42, 91, 92, 93, 95, 96])) < 0) {
			return text;
		}
		int t16577_b = text.length + 4;
		StringBuffer output = StringBuffer();
		String t16578_l = text;
		int t16579_n = t16578_l.length;
		for (int t16580_i = 0; t16580_i < t16579_n; t16580_i++) {
			int c = t16578_l.codeUnitAt(t16580_i);
			{
				if ((((((c == 42) || (c == 91)) || (c == 92)) || (c == 93)) || (c == 95)) || (c == 96)) {
					(output..writeCharCode(92));
				}
				(output..writeCharCode(c));
			}
		}
		return output.toString();
	}

	static String label(UsecaseText text) {
		return text.markdown ? text.text : UsecaseData.escape(text.text);
	}

	static int type(UsecaseText text) {
		return text.markdown ? 2 : 1;
	}

	static (String, String) markers(int arrow) {
		return (arrow == 0) ? ("none", "arrow_point") : ((arrow == 1) ? ("arrow_point", "none") : ((arrow == 3) ? ("none", "arrow_circle") : ((arrow == 4) ? ("none", "arrow_cross") : ((arrow == 5) ? ("arrow_circle", "none") : ((arrow == 6) ? ("arrow_cross", "none") : ("none", "none"))))));
	}

	static String typeName(int type) {
		return (type == 1) ? "include" : ((type == 2) ? "extend" : ((type == 3) ? "generalization" : "association"));
	}

	static String classes(List<String?> names, List<String> classes) {
		List<String> joined = <String>[];
		List<String?> t16582_a = names;
		int t16583_o = 0;
		int t16584_n = names.length;
		for (int t16585_i = 0; t16585_i < t16584_n; t16585_i++) {
			String? name = t16582_a[t16583_o + t16585_i];
			{
				if (!((name ?? "").isEmpty)) {
					joined.add(name!);
				}
			}
		}
		List<String> t16586_l = classes;
		int t16587_n = t16586_l.length;
		for (int t16588_i = 0; t16588_i < t16587_n; t16588_i++) {
			String name = t16586_l[t16588_i];
			{
				if (name.length > 0) {
					joined.add(name);
				}
			}
		}
		return StringJoin.joinCharIEnumerable(32, joined);
	}

	static List<UsecaseJsonRow> escapedRows(List<UsecaseJsonRow> rows) {
		List<UsecaseJsonRow> escaped = <UsecaseJsonRow>[];
		List<UsecaseJsonRow> t16589_l = rows;
		int t16590_n = t16589_l.length;
		for (int t16591_i = 0; t16591_i < t16590_n; t16591_i++) {
			UsecaseJsonRow row = t16589_l[t16591_i];
			{
				escaped.add(UsecaseJsonRow.ofStringString(UsecaseData.escape(row.key), UsecaseData.escape(row.value)));
			}
		}
		return escaped;
	}

	static List<String> compiledStyles(UsecaseDb db, List<String> classes) {
		Map<String, String> compiled = <String, String>{};
		UsecaseData.compile(db, compiled, "default");
		List<String> t16592_l = classes;
		int t16593_n = t16592_l.length;
		for (int t16594_i = 0; t16594_i < t16593_n; t16594_i++) {
			String name = t16592_l[t16594_i];
			{
				UsecaseData.compile(db, compiled, name);
			}
		}
		return <String>[...(compiled.values)];
	}

	static void compile(UsecaseDb db, Map<String, String> compiled, String name) {
		List<List<String>?> styles = List<List<String>?>.filled(1, null);
		if (!(dictionaryTryGetValue<String, List<String>>(db.classDefs, name, styles, null))) {
			return;
		}
		List<String> t16595_l = styles[0]!;
		int t16596_n = t16595_l.length;
		for (int t16597_i = 0; t16597_i < t16596_n; t16597_i++) {
			String raw = t16595_l[t16597_i];
			{
				String style = StringTrim.trimString(raw);
				int separator = style.indexOf(String.fromCharCode(58));
				String property = StringTrim.trimString((separator < 0) ? style : style.substring(0, separator));
				if (property.length > 0) {
					compiled[property] = style;
				}
			}
		}
	}
}
