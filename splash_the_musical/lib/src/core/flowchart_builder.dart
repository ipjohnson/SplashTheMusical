// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartBuilder {
	final FlowchartDocument _document = FlowchartDocument();
	final Map<String, FlowchartNode> _nodes = <String, FlowchartNode>{};
	final Map<String, FlowchartEdge> _edges = <String, FlowchartEdge>{};
	final Map<String, FlowchartSubgraph> _subgraphs = <String, FlowchartSubgraph>{};
	final Map<String, FlowchartClass> _classes = <String, FlowchartClass>{};
	final Set<String> _held = <String>{};
	final List<String> _roots = <String>[];

	FlowchartBuilder(String direction) {
		if (direction == null) {
			throw ArgumentError("ArgumentNullException: direction");
		}
		this._document.direction = ((direction == "TB") || (direction == "TD")) ? "TB" : ((((direction == "BT") || (direction == "LR")) || (direction == "RL")) ? direction : (throw ArgumentError("ArgumentException")));
	}

	FlowchartBuilder node(String id, String? label, String? shape) {
		FlowchartNode node = this.addNode(id);
		if (shape != null) {
			if (!FlowchartBuilder.isShape(shape!)) {
				throw ArgumentError("ArgumentException");
			}
			node.shape = shape!;
		}
		if (label != null) {
			node.label = label!;
			node.labelType = FlowchartBuilder.labelTypeOf(label!);
			node.shape = node.shape ?? "square";
		}
		return this;
	}

	FlowchartBuilder edge(String start, String end, String? label, int type, int stroke, int length, String? id) {
		if ((type == 7) || (stroke == 4)) {
			throw ArgumentError("ArgumentException: An edge built here has a valid type and stroke.");
		}
		if ((stroke == 3) && (type != 0)) {
			throw ArgumentError("ArgumentException: An invisible edge has no arrowheads.");
		}
		if (length < 1) {
			throw ArgumentError("ArgumentOutOfRangeException: length");
		}
		if (length > 10) {
			throw ArgumentError("ArgumentOutOfRangeException: length");
		}
		this.addNode(start);
		this.addNode(end);
		bool userDefined = (!((id ?? "").isEmpty)) && (!this._edges.containsKey(id!));
		if (!userDefined) {
			int existing = 0;
			List<FlowchartEdge> t9251_l = this._document.edges;
			int t9252_n = t9251_l.length;
			for (int t9253_i = 0; t9253_i < t9252_n; t9253_i++) {
				FlowchartEdge edge = t9251_l[t9253_i];
				{
					if ((edge.start == start) && (edge.end == end)) {
						existing++;
					}
				}
			}
			id = "L_${start}_${end}_${(existing == 0) ? 0 : (existing + 1)}";
		}
		FlowchartEdge added = FlowchartEdge(start, end, id!);
		added.isUserDefinedId = userDefined;
		added.type = type;
		added.stroke = stroke;
		added.length = length;
		added.label = label ?? "";
		added.labelType = (label == null) ? 0 : FlowchartBuilder.labelTypeOf(label!);
		this._document.edges.add(added);
		dictionaryTryAdd(this._edges, added.id, added);
		return this;
	}

	FlowchartBuilder subgraph(String id, String title, List<String> members) {
		if (id == null) {
			throw ArgumentError("ArgumentNullException: id");
		}
		if (CharIsWhiteSpace.isNullOrWhiteSpace(id)) {
			throw ArgumentError("ArgumentException: id");
		}
		if (title == null) {
			throw ArgumentError("ArgumentNullException: title");
		}
		if (members == null) {
			throw ArgumentError("ArgumentNullException: members");
		}
		if (((title.length > 0) && (!FlowchartWriter.isPlainTextString(title))) && (!FlowchartWriter.isStringText(title))) {
			throw ArgumentError("ArgumentException: A subgraph title is empty, plain text or the text of a string, which holds no '\"' or '\\r' and no space at either end.");
		}
		if (this._subgraphs.containsKey(id)) {
			throw ArgumentError("ArgumentException");
		}
		List<String> list = List.of(members);
		List<String> nested = <String>[];
		Set<String> distinct = <String>{};
		List<String> t9254_l = list;
		int t9255_n = t9254_l.length;
		for (int t9256_i = 0; t9256_i < t9255_n; t9256_i++) {
			String member = t9254_l[t9256_i];
			{
				if ((this._subgraphs.containsKey(member) && (!this._nodes.containsKey(member))) && distinct.add(member)) {
					nested.add(member);
				}
			}
		}
		if ((nested.length > this._roots.length) || (!FlowchartWriter.endsWith(this._roots, nested))) {
			throw ArgumentError("ArgumentException: The subgraphs a subgraph holds are the last ones added that no subgraph holds yet, in the order they were added.");
		}
		FlowchartSubgraph subgraph = FlowchartSubgraph(id, title);
		subgraph.labelType = FlowchartBuilder.labelTypeOf(title);
		Set<String> seen = <String>{};
		List<String> t9257_l = list;
		int t9258_n = t9257_l.length;
		for (int t9259_i = 0; t9259_i < t9258_n; t9259_i++) {
			String member = t9257_l[t9259_i];
			{
				if (!this._subgraphs.containsKey(member)) {
					this.addNode(member);
				}
				if ((seen.add(member) && (member != id)) && (!this._held.contains(member))) {
					subgraph.nodes.add(member);
				}
			}
		}
		List<String> t9260_l = subgraph.nodes;
		int t9261_n = t9260_l.length;
		for (int t9262_i = 0; t9262_i < t9261_n; t9262_i++) {
			String member = t9260_l[t9262_i];
			{
				this._held.add(member);
			}
		}
		ListMembers.removeRange<String>(this._roots, this._roots.length - nested.length, nested.length);
		this._roots.add(id);
		this._document.subgraphs.add(subgraph);
		dictionaryAdd(this._subgraphs, id, subgraph);
		return this;
	}

	FlowchartBuilder classDef(String id, List<String> styles) {
		if (id == null) {
			throw ArgumentError("ArgumentNullException: id");
		}
		if (CharIsWhiteSpace.isNullOrWhiteSpace(id)) {
			throw ArgumentError("ArgumentException: id");
		}
		if (styles == null) {
			throw ArgumentError("ArgumentNullException: styles");
		}
		List<FlowchartClass?> definition = List<FlowchartClass?>.filled(1, null);
		if (!(dictionaryTryGetValue<String, FlowchartClass>(this._classes, id, definition, null))) {
			definition[0] = FlowchartClass(id);
			dictionaryAdd(this._classes, id, definition[0]!);
			this._document.classes.add(definition[0]!);
		}
		List<String> t9263_l = styles;
		int t9264_n = t9263_l.length;
		for (int t9265_i = 0; t9265_i < t9264_n; t9265_i++) {
			String style = t9263_l[t9265_i];
			{
				FlowchartBuilder.checkStyle(style, "styles");
				if (style.contains("color")) {
					int fill = style.indexOf("fill");
					definition[0]!.textStyles.add((fill < 0) ? style : "${style.substring(0, 0 + fill)}bgFill${style.substring(fill + 4)}");
				}
				definition[0]!.styles.add(style);
			}
		}
		return this;
	}

	FlowchartBuilder class_(String id, String className) {
		if (id == null) {
			throw ArgumentError("ArgumentNullException: id");
		}
		if (CharIsWhiteSpace.isNullOrWhiteSpace(id)) {
			throw ArgumentError("ArgumentException: id");
		}
		if (className == null) {
			throw ArgumentError("ArgumentNullException: className");
		}
		if (CharIsWhiteSpace.isNullOrWhiteSpace(className)) {
			throw ArgumentError("ArgumentException: className");
		}
		FlowchartNode? node = this._nodes[id];
		if (node != null) {
			node!.classes.add(className);
		}
		FlowchartEdge? edge = this._edges[id];
		if (edge != null) {
			edge!.classes.add(className);
		}
		FlowchartSubgraph? subgraph = this._subgraphs[id];
		if (subgraph != null) {
			subgraph!.classes.add(className);
		}
		return this;
	}

	FlowchartBuilder style(String id, List<String> styles) {
		if (styles == null) {
			throw ArgumentError("ArgumentNullException: styles");
		}
		FlowchartNode node = this.addNode(id);
		List<String> t9266_l = styles;
		int t9267_n = t9266_l.length;
		for (int t9268_i = 0; t9268_i < t9267_n; t9268_i++) {
			String style = t9266_l[t9268_i];
			{
				FlowchartBuilder.checkStyle(style, "styles");
				if (style.contains(String.fromCharCode(44))) {
					throw ArgumentError("ArgumentException: A style statement splits its declarations at commas.");
				}
				node.styles.add(style);
			}
		}
		return this;
	}

	FlowchartDocument build() {
		return this._document;
	}

	FlowchartNode addNode(String id) {
		if (id == null) {
			throw ArgumentError("ArgumentNullException: id");
		}
		if (CharIsWhiteSpace.isNullOrWhiteSpace(id)) {
			throw ArgumentError("ArgumentException: id");
		}
		List<FlowchartNode?> node = List<FlowchartNode?>.filled(1, null);
		if (!(dictionaryTryGetValue<String, FlowchartNode>(this._nodes, id, node, null))) {
			node[0] = FlowchartNode(id);
			dictionaryAdd(this._nodes, id, node[0]!);
			this._document.nodes.add(node[0]!);
		}
		return node[0]!;
	}

	static int labelTypeOf(String label) {
		return (FlowchartWriter.isPlainTextString(label) || (!FlowchartWriter.isStringText(label))) ? 0 : 1;
	}

	static bool isShape(String shape) {
		return ((((((((((((((shape == "square") || (shape == "round")) || (shape == "circle")) || (shape == "doublecircle")) || (shape == "stadium")) || (shape == "subroutine")) || (shape == "cylinder")) || (shape == "diamond")) || (shape == "hexagon")) || (shape == "odd")) || (shape == "trapezoid")) || (shape == "inv_trapezoid")) || (shape == "lean_right")) || (shape == "lean_left")) || ((FlowchartShapes.isValid(chars(shape), 0, shape.length) && (!shape.contains(String.fromCharCode(95)))) && (shape == InvariantCase.toLowerInvariantString(shape)));
	}

	static void checkStyle(String style, String parameter) {
		if (style == null) {
			throw ArgumentError("ArgumentNullException");
		}
		if (CharIsWhiteSpace.isNullOrWhiteSpace(style)) {
			throw ArgumentError("ArgumentException");
		}
		if (CharSpan.indexOfAnyCharSpanCharSpan(chars(style), 0, style.length, chars(";\n\r"), 0, 3) >= 0) {
			throw ArgumentError("ArgumentException: A style is one declaration, without ';' or a line break.");
		}
	}
}
