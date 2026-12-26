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
		List<UsecaseDbActor> t16707_l = db.actors;
		int t16708_n = t16707_l.length;
		for (int t16709_i = 0; t16709_i < t16708_n; t16709_i++) {
			UsecaseDbActor actor = t16707_l[t16709_i];
			{
				String? stereotype = null;
				FlowNode t16710_new = FlowNode();
				t16710_new.id = actor.id;
				t16710_new.domId = UsecaseData.domId(actor.id);
				t16710_new.label = UsecaseData.label(actor.label);
				t16710_new.labelType = UsecaseData.type(actor.label);
				String t16711_s;
				t16710_new.shape = ((t16711_s = actor.type) == "hollow") ? "usecaseActorHollow" : ((t16711_s == "awesome") ? "usecaseActorAwesome" : ((t16711_s == "icon") ? "usecaseActorIcon" : "usecaseActor"));
				t16710_new.padding = 10.0;
				t16710_new.colorIndex = colorIndex++;
				t16710_new.classes = UsecaseData.classes(<String?>["default", "usecase-actor", "usecase-actor-${actor.type}", actor.business ? "usecase-business" : null], actor.classes);
				t16710_new.cssStyles = <String>[...actor.styles];
				t16710_new.cssCompiledStyles = UsecaseData.compiledStyles(db, actor.classes);
				t16710_new.parentId = actor.parentId;
				t16710_new.labelFont = actorFont;
				t16710_new.usecase = UsecaseNodeContent(0, actor.type, actor.business, ((stereotype = actor.stereotype) != null) ? UsecaseData.escape(stereotype!) : null, null, null, (actor.type == "icon") ? UsecaseData.iconName(actor.icon) : null);
				nodes.add(t16710_new);
			}
		}
		List<UsecaseDbUseCase> t16713_l = db.useCases;
		int t16714_n = t16713_l.length;
		for (int t16715_i = 0; t16715_i < t16714_n; t16715_i++) {
			UsecaseDbUseCase useCase = t16713_l[t16715_i];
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
				FlowNode t16717_new = FlowNode();
				t16717_new.id = useCase.id;
				t16717_new.domId = UsecaseData.domId(useCase.id);
				t16717_new.label = label;
				t16717_new.labelType = type;
				t16717_new.shape = business ? "usecaseBusiness" : (ellipse ? "usecaseEllipse" : useCase.shape);
				t16717_new.padding = (ellipse ? 20 : 10).toDouble();
				t16717_new.colorIndex = colorIndex++;
				t16717_new.classes = UsecaseData.classes(<String?>["default", "usecase-element", "usecase-${useCase.shape}", useCase.business ? "usecase-business" : null], useCase.classes);
				t16717_new.cssStyles = <String>[...useCase.styles];
				t16717_new.cssCompiledStyles = UsecaseData.compiledStyles(db, useCase.classes);
				t16717_new.parentId = useCase.parentId;
				t16717_new.labelFont = usecaseFont;
				t16717_new.spreadPorts = ellipse;
				t16717_new.usecase = ellipse ? (UsecaseNodeContent(business ? 2 : 1, "normal", business, stereotype, null, null, null)) : null;
				nodes.add(t16717_new);
			}
		}
		List<UsecaseDbNote> t16718_l = db.notes;
		int t16719_n = t16718_l.length;
		for (int t16720_i = 0; t16720_i < t16719_n; t16720_i++) {
			UsecaseDbNote note = t16718_l[t16720_i];
			{
				FlowNode t16721_new = FlowNode();
				t16721_new.id = note.id;
				t16721_new.domId = UsecaseData.domId(note.id);
				t16721_new.label = UsecaseData.label(note.label);
				t16721_new.labelType = UsecaseData.type(note.label);
				t16721_new.shape = "note";
				t16721_new.padding = 10.0;
				t16721_new.classes = "default usecase-note";
				nodes.add(t16721_new);
			}
		}
		List<UsecaseDbJson> t16722_l = db.jsonNodes;
		int t16723_n = t16722_l.length;
		for (int t16724_i = 0; t16724_i < t16723_n; t16724_i++) {
			UsecaseDbJson json = t16722_l[t16724_i];
			{
				UsecaseNodeContent content = UsecaseNodeContent(3, "normal", false, null, UsecaseData.escapedRows(json.rows), null, null);
				content.cellWrapWidth = (((cellWrapWidth != null) && (cellWrapWidth! != 0.0)) && (!cellWrapWidth!.isNaN)) ? cellWrapWidth! : 200.0;
				FlowNode t16725_new = FlowNode();
				t16725_new.id = json.id;
				t16725_new.domId = UsecaseData.domId(json.id);
				t16725_new.label = UsecaseData.escape(json.id);
				t16725_new.labelType = 1;
				t16725_new.shape = "usecaseJsonTable";
				t16725_new.padding = 10.0;
				t16725_new.classes = UsecaseData.classes(<String?>["default", "usecase-json-table"], json.classes);
				t16725_new.cssStyles = <String>[...json.styles];
				t16725_new.cssCompiledStyles = UsecaseData.compiledStyles(db, json.classes);
				t16725_new.usecase = content;
				nodes.add(t16725_new);
			}
		}
		List<UsecaseDbBoundary> t16726_l = db.boundaries;
		int t16727_n = t16726_l.length;
		for (int t16728_i = 0; t16728_i < t16727_n; t16728_i++) {
			UsecaseDbBoundary boundary = t16726_l[t16728_i];
			{
				FlowNode t16729_new = FlowNode();
				t16729_new.id = boundary.id;
				t16729_new.domId = UsecaseData.domId(boundary.id);
				t16729_new.isGroup = true;
				t16729_new.label = UsecaseData.label(boundary.label);
				t16729_new.labelType = UsecaseData.type(boundary.label);
				t16729_new.shape = "usecaseSystemBoundary";
				t16729_new.padding = 20.0;
				t16729_new.colorIndex = boundaryColorIndex++;
				t16729_new.classes = UsecaseData.classes(<String?>["default", "system-boundary", "system-boundary-${boundary.type}"], boundary.classes);
				t16729_new.cssStyles = <String>[...boundary.styles];
				t16729_new.cssCompiledStyles = UsecaseData.compiledStyles(db, boundary.classes);
				t16729_new.usecase = UsecaseNodeContent(4, "normal", false, null, null, boundary.type, null);
				nodes.add(t16729_new);
			}
		}
		List<FlowEdge> edges = <FlowEdge>[];
		List<UsecaseDbRelationship> t16730_l = db.relationships;
		int t16731_n = t16730_l.length;
		for (int t16732_i = 0; t16732_i < t16731_n; t16732_i++) {
			UsecaseDbRelationship relationship = t16730_l[t16732_i];
			{
				int t16733_s;
				(String, String) t16734_t = (((t16733_s = relationship.type) == 1) || (t16733_s == 2)) ? ("none", "arrow_point") : ((t16733_s == 3) ? ("none", "extension") : UsecaseData.markers(relationship.arrow));
				String? start = t16734_t.$1;
				String? end = t16734_t.$2;
				int t16735_s;
				UsecaseText? labelText = ((t16735_s = relationship.type) == 1) ? (UsecaseText("\u00abinclude\u00bb", false)) : ((t16735_s == 2) ? (UsecaseText("\u00abextend\u00bb", false)) : ((t16735_s == 0) ? relationship.label : null));
				String type = UsecaseData.typeName(relationship.type);
				bool animated = relationship.animate || (relationship.animation != null);
				String? animation = animated ? "edge-animation-${relationship.animation ?? "fast"}" : null;
				FlowEdge t16736_new = FlowEdge();
				t16736_new.id = relationship.id;
				t16736_new.index = edges.length;
				t16736_new.start = relationship.source;
				t16736_new.end = relationship.target;
				t16736_new.label = (labelText == null) ? "" : UsecaseData.label(labelText!);
				t16736_new.labelType = (labelText == null) ? 1 : UsecaseData.type(labelText!);
				t16736_new.minLen = relationship.minlen.toDouble();
				t16736_new.arrowTypeStart = start!;
				t16736_new.arrowTypeEnd = end!;
				int t16737_p;
				t16736_new.pattern = (((t16737_p = relationship.type) == 1) || (t16737_p == 2)) ? "dotted" : "solid";
				t16736_new.classes = UsecaseData.classes(<String?>["default", "relationship", "relationship-${type}"], <String>[...relationship.classes, ...((animation == null) ? (<String?>[]) : (<String?>[animation!])).cast<String>()]);
				t16736_new.styles = <String>[...relationship.styles];
				t16736_new.cssCompiledStyles = UsecaseData.compiledStyles(db, relationship.classes);
				t16736_new.animated = animated;
				t16736_new.animationClass = animation;
				edges.add(t16736_new);
			}
		}
		List<UsecaseDbNote> t16738_l = db.notes;
		int t16739_n = t16738_l.length;
		for (int t16740_i = 0; t16740_i < t16739_n; t16740_i++) {
			UsecaseDbNote note = t16738_l[t16740_i];
			{
				FlowEdge t16741_new = FlowEdge();
				t16741_new.id = "${note.id}-edge";
				t16741_new.index = edges.length;
				t16741_new.start = note.id;
				t16741_new.end = note.target;
				t16741_new.arrowTypeStart = "none";
				t16741_new.arrowTypeEnd = "none";
				t16741_new.pattern = "dotted";
				t16741_new.classes = "default relationship relationship-note";
				t16741_new.cssCompiledStyles = UsecaseData.compiledStyles(db, <String>[]);
				edges.add(t16741_new);
			}
		}
		return (nodes, edges);
	}

	static String domId(String id) {
		int t16742_b = id.length;
		StringBuffer text = StringBuffer();
		bool inRun = false;
		String t16743_l = id;
		int t16744_n = t16743_l.length;
		for (int t16745_i = 0; t16745_i < t16744_n; t16745_i++) {
			int c = t16743_l.codeUnitAt(t16745_i);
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
		int t16746_b = text.length + 4;
		StringBuffer output = StringBuffer();
		String t16747_l = text;
		int t16748_n = t16747_l.length;
		for (int t16749_i = 0; t16749_i < t16748_n; t16749_i++) {
			int c = t16747_l.codeUnitAt(t16749_i);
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
		List<String?> t16751_a = names;
		int t16752_o = 0;
		int t16753_n = names.length;
		for (int t16754_i = 0; t16754_i < t16753_n; t16754_i++) {
			String? name = t16751_a[t16752_o + t16754_i];
			{
				if (!((name ?? "").isEmpty)) {
					joined.add(name!);
				}
			}
		}
		List<String> t16755_l = classes;
		int t16756_n = t16755_l.length;
		for (int t16757_i = 0; t16757_i < t16756_n; t16757_i++) {
			String name = t16755_l[t16757_i];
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
		List<UsecaseJsonRow> t16758_l = rows;
		int t16759_n = t16758_l.length;
		for (int t16760_i = 0; t16760_i < t16759_n; t16760_i++) {
			UsecaseJsonRow row = t16758_l[t16760_i];
			{
				escaped.add(UsecaseJsonRow.ofStringString(UsecaseData.escape(row.key), UsecaseData.escape(row.value)));
			}
		}
		return escaped;
	}

	static List<String> compiledStyles(UsecaseDb db, List<String> classes) {
		Map<String, String> compiled = <String, String>{};
		UsecaseData.compile(db, compiled, "default");
		List<String> t16761_l = classes;
		int t16762_n = t16761_l.length;
		for (int t16763_i = 0; t16763_i < t16762_n; t16763_i++) {
			String name = t16761_l[t16763_i];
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
		List<String> t16764_l = styles[0]!;
		int t16765_n = t16764_l.length;
		for (int t16766_i = 0; t16766_i < t16765_n; t16766_i++) {
			String raw = t16764_l[t16766_i];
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
