// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartWriterWriter {
	late FlowchartDocument document;
	late StringBuffer output;
	final Map<String, FlowchartNode> _nodes = <String, FlowchartNode>{};
	final Map<String, FlowchartEdge> _edges = <String, FlowchartEdge>{};
	final Map<String, FlowchartSubgraph> _subgraphs = <String, FlowchartSubgraph>{};
	final Map<FlowchartNode, Queue<bool>> _clicks = <FlowchartNode, Queue<bool>>{};
	int _subgraphStatements = 0;

	FlowchartWriterWriter(FlowchartDocument document, StringBuffer output) {
		this.document = document;
		this.output = output;
	}

	void write() {
		List<FlowchartNode> t11375_l = this.document.nodes;
		int t11376_n = t11375_l.length;
		for (int t11377_i = 0; t11377_i < t11376_n; t11377_i++) {
			FlowchartNode node = t11375_l[t11377_i];
			{
				dictionaryTryAdd(this._nodes, node.id, node);
			}
		}
		List<FlowchartEdge> t11378_l = this.document.edges;
		int t11379_n = t11378_l.length;
		for (int t11380_i = 0; t11380_i < t11379_n; t11380_i++) {
			FlowchartEdge edge = t11378_l[t11380_i];
			{
				dictionaryTryAdd(this._edges, edge.id, edge);
			}
		}
		List<FlowchartSubgraph> t11381_l = this.document.subgraphs;
		int t11382_n = t11381_l.length;
		for (int t11383_i = 0; t11383_i < t11382_n; t11383_i++) {
			FlowchartSubgraph subgraph = t11381_l[t11383_i];
			{
				dictionaryTryAdd(this._subgraphs, subgraph.id, subgraph);
			}
		}
		((((((this.output..write(this.document.keyword ?? "")))..writeCharCode(32))..write(this.document.direction ?? "")))..writeCharCode(10));
		PreambleWriter.writeAccessibility(this.output, this.document, "    ");
		this.writeLooseTooltips();
		this.writeNodes();
		this.writeEdges();
		this.writeSubgraphs();
		this.writeClassDefs();
	}

	StringBuffer line(int depth) {
		return StringBuilderAppend.append((this.output..write("    " ?? "")), 32, depth * "    ".length);
	}

	void writeLooseTooltips() {
		List<FlowchartNode> t11384_l = this.document.nodes;
		int t11385_n = t11384_l.length;
		for (int t11386_i = 0; t11386_i < t11385_n; t11386_i++) {
			FlowchartNode node = t11384_l[t11386_i];
			{
				String? tooltip = null;
				if (((((tooltip = node.tooltip) != null) && (node.link == null)) && (node.callback == null)) && ((dictionaryGet<String, FlowchartNode>(this._nodes, node.id)) == node)) {
					(((((((((this.line(0)..write("click " ?? "")))..write(node.id ?? "")))..write(" href \"#\" \"" ?? "")))..write(tooltip! ?? "")))..write("\"\n" ?? ""));
				}
			}
		}
	}

	void writeNodes() {
		List<FlowchartNode> t11388_l = this.document.nodes;
		int t11389_n = t11388_l.length;
		for (int t11390_i = 0; t11390_i < t11389_n; t11390_i++) {
			FlowchartNode node = t11388_l[t11390_i];
			{
				this.writeNode(node);
				Queue<bool> clicks = Queue<bool>();
				if (node.link != null) {
					clicks.enqueue(true);
				}
				if (node.callback != null) {
					clicks.enqueue(false);
				}
				dictionaryTryAdd(this._clicks, node, clicks);
			}
		}
		List<FlowchartNode> t11391_l = this.document.nodes;
		int t11392_n = t11391_l.length;
		for (int t11393_i = 0; t11393_i < t11392_n; t11393_i++) {
			FlowchartNode node = t11391_l[t11393_i];
			{
				if (node.styles.length > 0) {
					(StringBuilderMembers.appendJoinStringBuilderCharIEnumerable((((((this.line(0)..write("style " ?? "")))..write(node.id ?? "")))..writeCharCode(32)), 44, node.styles)..writeCharCode(10));
				}
			}
		}
		List<FlowchartNode> t11394_l = this.document.nodes;
		int t11395_n = t11394_l.length;
		for (int t11396_i = 0; t11396_i < t11395_n; t11396_i++) {
			FlowchartNode node = t11394_l[t11396_i];
			{
				if ((dictionaryGet<String, FlowchartNode>(this._nodes, node.id)) == node) {
					this.writeClasses(node.id, node.classes, this.later(node.id, true, true));
				}
			}
		}
	}

	void writeNode(FlowchartNode node) {
		StringBuffer line = (this.line(0)..write(node.id ?? ""));
		bool hasAsset = (node.icon != null) || (node.image != null);
		bool labelWritten = false;
		bool shapeWritten = node.shape == null;
		(String, String)? t11397_p;
		if ((t11397_p = node.property) != null) {
			String? label = (((node.labelType == 0) && FlowchartWriter.isPlainTextString(node.label)) && (!node.label.contains(String.fromCharCode(64)))) ? node.label : null;
			(((((((((((line..write("[|" ?? "")))..write(t11397_p!.$1 ?? "")))..writeCharCode(58))..write(t11397_p!.$2 ?? "")))..writeCharCode(124))..write((label ?? "\"_\"") ?? "")))..writeCharCode(93));
			labelWritten = label != null;
			shapeWritten = node.shape == "rect";
		} else {
			(String, String)? t11398_p;
			if ((t11398_p = FlowchartWriter.brackets(node.shape)) != null) {
				String? t11399_p = null;
				String? label = ((node.labelType == 0) && node.label.contains(String.fromCharCode(64))) ? null : FlowchartWriter.encode(node.label, node.labelType, ((((t11399_p = node.shape) == "trapezoid") || (t11399_p == "inv_trapezoid")) || (t11399_p == "lean_right")) || (t11399_p == "lean_left"));
				(((((line..write(t11398_p!.$1 ?? "")))..write((label ?? "\"_\"") ?? "")))..write(t11398_p!.$2 ?? ""));
				labelWritten = label != null;
				shapeWritten = true;
			} else {
				labelWritten = hasAsset ? (node.label.length == 0) : ((node.labelType == 0) && (node.label == node.id));
			}
		}
		if (hasAsset && (node.label.length > 0)) {
			labelWritten = false;
		}
		StringBuffer data = StringBuffer();
		if (!shapeWritten) {
			(FlowchartWriterWriter.entry(data, "shape")..write(node.shape ?? ""));
		}
		if ((!labelWritten) && (node.label.length > 0)) {
			FlowchartWriter.appendYamlString(FlowchartWriterWriter.entry(data, "label"), node.label);
			int t11400_s;
			(FlowchartWriterWriter.entry(data, "labelType")..write((((t11400_s = node.labelType) == 1) ? "string" : ((t11400_s == 0) ? "text" : "markdown")) ?? ""));
		}
		FlowchartWriterWriter.appendData(data, "icon", node.icon);
		FlowchartWriterWriter.appendData(data, "form", node.form);
		FlowchartWriterWriter.appendData(data, "pos", node.labelPosition);
		FlowchartWriterWriter.appendData(data, "img", node.image);
		FlowchartWriterWriter.appendData(data, "constraint", node.constraint);
		double? t11401_p;
		FlowchartWriterWriter.appendData(data, "w", ((t11401_p = node.assetWidth) != null) ? JsNumber.toString_(t11401_p!) : null);
		double? t11402_p;
		FlowchartWriterWriter.appendData(data, "h", ((t11402_p = node.assetHeight) != null) ? JsNumber.toString_(t11402_p!) : null);
		if (data.length > 0) {
			(((((line..write("@{ " ?? "")))..write(data ?? "")))..write(" }" ?? ""));
		}
		(line..writeCharCode(10));
	}

	static StringBuffer entry(StringBuffer data, String key) {
		return (((((data..write(((data.length > 0) ? ", " : "") ?? "")))..write(key ?? "")))..write(": " ?? ""));
	}

	static void appendData(StringBuffer data, String key, String? value) {
		if (!((value ?? "").isEmpty)) {
			FlowchartWriter.appendYamlString(FlowchartWriterWriter.entry(data, key), value!);
		}
	}

	void writeEdges() {
		List<FlowchartEdge> t11403_l = this.document.edges;
		int t11404_n = t11403_l.length;
		for (int t11405_i = 0; t11405_i < t11404_n; t11405_i++) {
			FlowchartEdge edge = t11403_l[t11405_i];
			{
				this.writeEdge(edge);
			}
		}
		String? curve = null;
		if ((curve = this.document.defaultInterpolate) != null) {
			(((((this.line(0)..write("linkStyle default interpolate " ?? "")))..write(curve! ?? "")))..writeCharCode(10));
		}
		List<String>? defaultStyles = null;
		if (((defaultStyles = this.document.defaultEdgeStyles) != null) && (defaultStyles!.length > 0)) {
			(StringBuilderMembers.appendJoinStringBuilderCharIEnumerable((this.line(0)..write("linkStyle default " ?? "")), 44, defaultStyles!)..writeCharCode(10));
		}
		for (int i = 0; i < this.document.edges.length; i++) {
			FlowchartEdge edge = this.document.edges[i];
			bool first = (dictionaryGet<String, FlowchartEdge>(this._edges, edge.id)) == edge;
			String? interpolate = null;
			if (((interpolate = edge.interpolate) != null) && (FlowchartWriter.isIdText(interpolate!) || (!first))) {
				(((((((((this.line(0)..write("linkStyle " ?? "")))..write(i.toString() ?? "")))..write(" interpolate " ?? "")))..write(interpolate! ?? "")))..writeCharCode(10));
			}
			List<String>? styles = null;
			if (((styles = edge.styles) != null) && (styles!.length > 0)) {
				(StringBuilderMembers.appendJoinStringBuilderCharIEnumerable((((((this.line(0)..write("linkStyle " ?? "")))..write(i.toString() ?? "")))..writeCharCode(32)), 44, styles!)..writeCharCode(10));
			}
			if (first) {
				this.writeEdgeData(edge);
			}
		}
		List<FlowchartEdge> t11412_l = this.document.edges;
		int t11413_n = t11412_l.length;
		for (int t11414_i = 0; t11414_i < t11413_n; t11414_i++) {
			FlowchartEdge edge = t11412_l[t11414_i];
			{
				if ((dictionaryGet<String, FlowchartEdge>(this._edges, edge.id)) == edge) {
					this.writeClasses(edge.id, edge.classes, this.later(edge.id, false, true));
				}
			}
		}
	}

	void writeEdge(FlowchartEdge edge) {
		StringBuffer line = (((this.line(0)..write(edge.start ?? "")))..writeCharCode(32));
		if (edge.isUserDefinedId) {
			(((line..write(edge.id ?? "")))..writeCharCode(64));
		}
		String label = edge.label;
		if ((edge.type == 7) || (edge.stroke == 4)) {
			(((((line..write("x-- " ?? "")))..write((FlowchartWriter.encode(label, edge.labelType, false) ?? label) ?? "")))..write(" -->" ?? ""));
		} else if (label.length == 0) {
			(line..write(FlowchartWriter.linkText(edge.type, edge.stroke, edge.length) ?? ""));
		} else {
			String? encoded = null;
			if ((encoded = FlowchartWriter.encode(label, edge.labelType, false)) != null) {
				((((((line..write(FlowchartWriter.linkText(edge.type, edge.stroke, edge.length) ?? "")))..writeCharCode(124))..write(encoded! ?? "")))..writeCharCode(124));
			} else if (((edge.labelType == 0) && (edge.stroke != 3)) && FlowchartWriter.isEdgeText(label, edge.stroke)) {
				(((((((line..write(FlowchartWriter.startLinkText(edge.type, edge.stroke) ?? "")))..writeCharCode(32))..write(label ?? "")))..writeCharCode(32))..write(FlowchartWriter.linkText(FlowchartWriter.singleEnded(edge.type), edge.stroke, edge.length) ?? ""));
			} else {
				((((((line..write(FlowchartWriter.linkText(edge.type, edge.stroke, edge.length) ?? "")))..writeCharCode(124))..write(label ?? "")))..writeCharCode(124));
			}
		}
		((((line..writeCharCode(32))..write(edge.end ?? "")))..writeCharCode(10));
	}

	void writeEdgeData(FlowchartEdge edge) {
		StringBuffer data = StringBuffer();
		bool? t11416_p;
		if ((t11416_p = edge.animate) != null) {
			(FlowchartWriterWriter.entry(data, "animate")..write((t11416_p! ? "true" : "false") ?? ""));
		}
		FlowchartWriterWriter.appendData(data, "animation", edge.animation);
		String? curve = null;
		if (((curve = edge.interpolate) != null) && (!FlowchartWriter.isIdText(curve!))) {
			FlowchartWriterWriter.appendData(data, "curve", curve!);
		}
		int? t11418_p;
		if ((t11418_p = edge.step) != null) {
			(FlowchartWriterWriter.entry(data, "step")..write(t11418_p!.toString() ?? ""));
		}
		if (data.length > 0) {
			(((((((this.line(0)..write(edge.id ?? "")))..write("@{ " ?? "")))..write(data ?? "")))..write(" }\n" ?? ""));
		}
	}

	void writeSubgraphs() {
		Map<FlowchartSubgraph, int> index = <FlowchartSubgraph, int>{};
		for (int i = 0; i < this.document.subgraphs.length; i++) {
			index[this.document.subgraphs[i]] = i;
		}
		List<FlowchartWriterWriterBlock> roots = <FlowchartWriterWriterBlock>[];
		Map<String, FlowchartSubgraph> continued = <String, FlowchartSubgraph>{};
		List<FlowchartSubgraph> t11419_l = this.document.subgraphs;
		int t11420_n = t11419_l.length;
		for (int t11421_i = 0; t11421_i < t11420_n; t11421_i++) {
			FlowchartSubgraph subgraph = t11419_l[t11421_i];
			{
				Set<String> members = Set.of(subgraph.nodes);
				FlowchartWriterWriterBlock block = FlowchartWriterWriterBlock(subgraph, false, <FlowchartWriterWriterBlock>[]);
				while ((((roots.length > 0) && members.contains(roots[roots.length - 1].subgraph.id)) && (roots[roots.length - 1].subgraph.id != subgraph.id)) && (!roots[roots.length - 1].continuation)) {
					block.children.insert(0, roots[roots.length - 1]);
					roots.removeAt(roots.length - 1);
				}
				roots.add(block);
				FlowchartSubgraph? holder = this.holder(subgraph, index);
				if (holder != null) {
					roots.removeAt(roots.length - 1);
					continued[subgraph.id] = holder!;
					if (((roots.length > 0) && roots[roots.length - 1].continuation) && (roots[roots.length - 1].subgraph == holder!)) {
						roots[roots.length - 1].children.add(block);
					} else {
						roots.add(FlowchartWriterWriterBlock(holder!, true, <FlowchartWriterWriterBlock>[block]));
					}
				}
			}
		}
		List<FlowchartWriterWriterBlock> t11422_l = roots;
		int t11423_n = t11422_l.length;
		for (int t11424_i = 0; t11424_i < t11423_n; t11424_i++) {
			FlowchartWriterWriterBlock root = t11422_l[t11424_i];
			{
				this.writeSubgraph(root, 0, continued);
			}
		}
		List<FlowchartSubgraph> t11425_l = this.document.subgraphs;
		int t11426_n = t11425_l.length;
		for (int t11427_i = 0; t11427_i < t11426_n; t11427_i++) {
			FlowchartSubgraph subgraph = t11425_l[t11427_i];
			{
				MermaidValue? metadata = null;
				if ((((metadata = subgraph.metadata) != null) && (metadata!.kind == 5)) && (metadata!.entries.length > 0)) {
					StringBuffer line = (((this.line(0)..write(subgraph.id ?? "")))..write("@{ " ?? ""));
					bool first = true;
					for (final MapEntry(key: key, value: value) in metadata!.entries.entries) {
						{
							(line..write((first ? "" : ", ") ?? ""));
							first = false;
							FlowchartWriter.appendYamlString(line, key);
							(line..write(": " ?? ""));
							FlowchartWriter.appendYamlValue(line, value);
						}
					}
					(line..write(" }\n" ?? ""));
				}
			}
		}
		List<FlowchartSubgraph> t11431_l = this.document.subgraphs;
		int t11432_n = t11431_l.length;
		for (int t11433_i = 0; t11433_i < t11432_n; t11433_i++) {
			FlowchartSubgraph subgraph = t11431_l[t11433_i];
			{
				this.writeClasses(subgraph.id, subgraph.classes, null);
			}
		}
		List<FlowchartNode> t11434_l = this.document.nodes;
		int t11435_n = t11434_l.length;
		for (int t11436_i = 0; t11436_i < t11435_n; t11436_i++) {
			FlowchartNode node = t11434_l[t11436_i];
			{
				List<Queue<bool>?> clicks = List<Queue<bool>?>.filled(1, null);
				if (dictionaryTryGetValue<FlowchartNode, Queue<bool>>(this._clicks, node, clicks, null)) {
					while (clicks[0]!.count > 0) {
						this.writeClick(node, clicks[0]!.dequeue());
					}
				}
			}
		}
	}

	FlowchartSubgraph? holder(FlowchartSubgraph subgraph, Map<FlowchartSubgraph, int> index) {
		if (this._nodes.containsKey(subgraph.id)) {
			return null;
		}
		for (int i = (dictionaryGet<FlowchartSubgraph, int>(index, subgraph)) - 1; i >= 0; i--) {
			FlowchartSubgraph candidate = this.document.subgraphs[i];
			if ((candidate.id != subgraph.id) && candidate.nodes.contains(subgraph.id)) {
				return candidate;
			}
		}
		return null;
	}

	void writeSubgraph(FlowchartWriterWriterBlock block, int depth, Map<String, FlowchartSubgraph> continued) {
		FlowchartSubgraph subgraph = block.subgraph;
		StringBuffer line = (this.line(depth)..write("subgraph " ?? ""));
		if (((subgraph.labelType == 0) && (subgraph.title == subgraph.id)) && FlowchartWriter.isIdText(subgraph.id)) {
			(line..write(subgraph.id ?? ""));
		} else {
			String? encoded = null;
			if ((encoded = FlowchartWriter.encode(subgraph.title, subgraph.labelType, false)) != null) {
				((((((line..write(subgraph.id ?? "")))..writeCharCode(91))..write(encoded! ?? "")))..writeCharCode(93));
			} else if ((subgraph.title.length == 0) && (subgraph.labelType != 0)) {
				(((line..write(subgraph.id ?? "")))..write(((subgraph.labelType == 1) ? "[\" \"]" : "[\"` `\"]") ?? ""));
			} else {
				String? bare = null;
				if ((bare = FlowchartWriterWriter.bareTitle(subgraph, this._subgraphStatements + FlowchartWriterWriter.count(block.children))) != null) {
					(line..write(bare! ?? ""));
				} else {
					throw ArgumentError("ArgumentException");
				}
			}
		}
		(line..writeCharCode(10));
		String? direction = null;
		if (((direction = subgraph.direction) != null) && (!block.continuation)) {
			(((((this.line(depth + 1)..write("direction " ?? "")))..write(direction! ?? "")))..writeCharCode(10));
		}
		List<String> t11440_l = subgraph.nodes;
		int t11441_n = t11440_l.length;
		for (int t11442_i = 0; t11442_i < t11441_n; t11442_i++) {
			String member = t11440_l[t11442_i];
			{
				FlowchartWriterWriterBlock? child = null;
				if ((child = ListMembers.find<FlowchartWriterWriterBlock>(block.children, (FlowchartWriterWriterBlock child) => child.subgraph.id == member)) != null) {
					this.writeSubgraph(child!, depth + 1, continued);
				} else {
					List<FlowchartSubgraph?> holder = List<FlowchartSubgraph?>.filled(1, null);
					if (block.continuation || ((dictionaryTryGetValue<String, FlowchartSubgraph>(continued, member, holder, null)) && (holder[0]! == subgraph))) {
					} else if ((this._nodes.containsKey(member) || this._edges.containsKey(member)) || this._subgraphs.containsKey(member)) {
						(((this.line(depth + 1)..write(member ?? "")))..writeCharCode(10));
					} else if (member == this.document.accessibilityTitle) {
						(((((this.line(depth + 1)..write("accTitle: " ?? "")))..write(member ?? "")))..writeCharCode(10));
					} else if (member == this.document.accessibilityDescription) {
						bool single = CharSpan.indexOfAnyCharSpanCharChar(chars(member), 0, member.length, 13, 10) < 0;
						(((((this.line(depth + 1)..write((single ? "accDescr: " : "accDescr {\n") ?? "")))..write(member ?? "")))..write((single ? "\n" : "\n}\n") ?? ""));
					} else {
						(((this.line(depth + 1)..write(member ?? "")))..writeCharCode(10));
					}
				}
			}
		}
		if ((!block.continuation) && (this.document.droppedSubgraphMembers.length > 0)) {
			Set<String> dropped = <String>{};
			List<FlowchartDroppedMember> t11444_l = this.document.droppedSubgraphMembers;
			int t11445_n = t11444_l.length;
			for (int t11446_i = 0; t11446_i < t11445_n; t11446_i++) {
				FlowchartDroppedMember member = t11444_l[t11446_i];
				{
					if ((member.droppedFrom == subgraph.id) && dropped.add(member.node)) {
						(((this.line(depth + 1)..write(member.node ?? "")))..writeCharCode(10));
					}
				}
			}
		}
		(this.line(depth)..write("end\n" ?? ""));
		this._subgraphStatements++;
	}

	static int count(List<FlowchartWriterWriterBlock> blocks) {
		int count = blocks.length;
		List<FlowchartWriterWriterBlock> t11447_l = blocks;
		int t11448_n = t11447_l.length;
		for (int t11449_i = 0; t11449_i < t11448_n; t11449_i++) {
			FlowchartWriterWriterBlock block = t11447_l[t11449_i];
			{
				count += FlowchartWriterWriter.count(block.children);
			}
		}
		return count;
	}

	static String? bareTitle(FlowchartSubgraph subgraph, int statement) {
		String title = subgraph.title;
		String id = FlowchartWriterWriter.hasSpace(title) ? "subGraph${statement}" : title;
		if (subgraph.id != id) {
			return null;
		}
		int t11450_s;
		return (((t11450_s = subgraph.labelType) == 0) && FlowchartWriter.isStringText(title)) ? "\"${title}\"" : (((t11450_s == 2) && FlowchartWriter.isMarkdownText(title)) ? "\"`${title}`\"" : null);
	}

	static bool hasSpace(String title) {
		String t11451_l = title;
		int t11452_n = t11451_l.length;
		for (int t11453_i = 0; t11453_i < t11452_n; t11453_i++) {
			int c = t11451_l.codeUnitAt(t11453_i);
			{
				if (PreambleParser.isSpace(c)) {
					return true;
				}
			}
		}
		return false;
	}

	List<String>? later(String id, bool edge, bool subgraph) {
		List<FlowchartEdge?> laterEdge = List<FlowchartEdge?>.filled(1, null);
		List<FlowchartSubgraph?> laterSubgraph = List<FlowchartSubgraph?>.filled(1, null);
		return (edge && (dictionaryTryGetValue<String, FlowchartEdge>(this._edges, id, laterEdge, null))) ? laterEdge[0]!.classes : ((subgraph && (dictionaryTryGetValue<String, FlowchartSubgraph>(this._subgraphs, id, laterSubgraph, null))) ? laterSubgraph[0]!.classes : null);
	}

	void writeClasses(String id, List<String> classes, List<String>? later) {
		int count = classes.length;
		if (((later != null) && (later!.length <= count)) && FlowchartWriter.endsWith(classes, later!)) {
			count -= later!.length;
		}
		for (int i = 0; i < count; i++) {
			String className = classes[i];
			List<FlowchartNode?> node = List<FlowchartNode?>.filled(1, null);
			List<Queue<bool>?> clicks = List<Queue<bool>?>.filled(1, null);
			if ((((className == "clickable") && (dictionaryTryGetValue<String, FlowchartNode>(this._nodes, id, node, null))) && (dictionaryTryGetValue<FlowchartNode, Queue<bool>>(this._clicks, node[0]!, clicks, null))) && (clicks[0]!.count > 0)) {
				this.writeClick(node[0]!, clicks[0]!.dequeue());
			} else {
				((((((((this.line(0)..write("class " ?? "")))..write(id ?? "")))..writeCharCode(32))..write(className ?? "")))..writeCharCode(10));
			}
		}
	}

	void writeClick(FlowchartNode node, bool link) {
		StringBuffer line = (((((this.line(0)..write("click " ?? "")))..write(node.id ?? "")))..writeCharCode(32));
		if (link) {
			(((((line..write("href \"" ?? "")))..write(node.link ?? "")))..writeCharCode(34));
		} else {
			((((((((line..write("call " ?? "")))..write(node.callback ?? "")))..writeCharCode(40))..write(node.callbackArguments ?? "")))..writeCharCode(41));
		}
		String? tooltip = null;
		if (((tooltip = node.tooltip) != null) && (link || (node.link == null))) {
			(((((line..write(" \"" ?? "")))..write(tooltip! ?? "")))..writeCharCode(34));
		}
		String? target = null;
		if (link && ((target = node.linkTarget) != null)) {
			((line..writeCharCode(32))..write(target! ?? ""));
		}
		(line..writeCharCode(10));
	}

	void writeClassDefs() {
		List<FlowchartClass> t11456_l = this.document.classes;
		int t11457_n = t11456_l.length;
		for (int t11458_i = 0; t11458_i < t11457_n; t11458_i++) {
			FlowchartClass definition = t11456_l[t11458_i];
			{
				if (definition.styles.length == 0) {
					continue;
				}
				StringBuffer line = (((((this.line(0)..write("classDef " ?? "")))..write(definition.id ?? "")))..writeCharCode(32));
				for (int i = 0; i < definition.styles.length; i++) {
					(((line..write(((i > 0) ? "," : "") ?? "")))..write(StringReplace.replaceStringStringString(definition.styles[i], ",", "\\,") ?? ""));
				}
				(line..writeCharCode(10));
			}
		}
	}
}
