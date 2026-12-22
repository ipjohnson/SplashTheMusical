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
		List<FlowchartNode> t11482_l = this.document.nodes;
		int t11483_n = t11482_l.length;
		for (int t11484_i = 0; t11484_i < t11483_n; t11484_i++) {
			FlowchartNode node = t11482_l[t11484_i];
			{
				dictionaryTryAdd(this._nodes, node.id, node);
			}
		}
		List<FlowchartEdge> t11485_l = this.document.edges;
		int t11486_n = t11485_l.length;
		for (int t11487_i = 0; t11487_i < t11486_n; t11487_i++) {
			FlowchartEdge edge = t11485_l[t11487_i];
			{
				dictionaryTryAdd(this._edges, edge.id, edge);
			}
		}
		List<FlowchartSubgraph> t11488_l = this.document.subgraphs;
		int t11489_n = t11488_l.length;
		for (int t11490_i = 0; t11490_i < t11489_n; t11490_i++) {
			FlowchartSubgraph subgraph = t11488_l[t11490_i];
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
		List<FlowchartNode> t11491_l = this.document.nodes;
		int t11492_n = t11491_l.length;
		for (int t11493_i = 0; t11493_i < t11492_n; t11493_i++) {
			FlowchartNode node = t11491_l[t11493_i];
			{
				String? tooltip = null;
				if (((((tooltip = node.tooltip) != null) && (node.link == null)) && (node.callback == null)) && ((dictionaryGet<String, FlowchartNode>(this._nodes, node.id)) == node)) {
					(((((((((this.line(0)..write("click " ?? "")))..write(node.id ?? "")))..write(" href \"#\" \"" ?? "")))..write(tooltip! ?? "")))..write("\"\n" ?? ""));
				}
			}
		}
	}

	void writeNodes() {
		List<FlowchartNode> t11495_l = this.document.nodes;
		int t11496_n = t11495_l.length;
		for (int t11497_i = 0; t11497_i < t11496_n; t11497_i++) {
			FlowchartNode node = t11495_l[t11497_i];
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
		List<FlowchartNode> t11498_l = this.document.nodes;
		int t11499_n = t11498_l.length;
		for (int t11500_i = 0; t11500_i < t11499_n; t11500_i++) {
			FlowchartNode node = t11498_l[t11500_i];
			{
				if (node.styles.length > 0) {
					(StringBuilderMembers.appendJoinStringBuilderCharIEnumerable((((((this.line(0)..write("style " ?? "")))..write(node.id ?? "")))..writeCharCode(32)), 44, node.styles)..writeCharCode(10));
				}
			}
		}
		List<FlowchartNode> t11501_l = this.document.nodes;
		int t11502_n = t11501_l.length;
		for (int t11503_i = 0; t11503_i < t11502_n; t11503_i++) {
			FlowchartNode node = t11501_l[t11503_i];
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
		(String, String)? t11504_p;
		if ((t11504_p = node.property) != null) {
			String? label = (((node.labelType == 0) && FlowchartWriter.isPlainTextString(node.label)) && (!node.label.contains(String.fromCharCode(64)))) ? node.label : null;
			(((((((((((line..write("[|" ?? "")))..write(t11504_p!.$1 ?? "")))..writeCharCode(58))..write(t11504_p!.$2 ?? "")))..writeCharCode(124))..write((label ?? "\"_\"") ?? "")))..writeCharCode(93));
			labelWritten = label != null;
			shapeWritten = node.shape == "rect";
		} else {
			(String, String)? t11505_p;
			if ((t11505_p = FlowchartWriter.brackets(node.shape)) != null) {
				String? t11506_p = null;
				String? label = ((node.labelType == 0) && node.label.contains(String.fromCharCode(64))) ? null : FlowchartWriter.encode(node.label, node.labelType, ((((t11506_p = node.shape) == "trapezoid") || (t11506_p == "inv_trapezoid")) || (t11506_p == "lean_right")) || (t11506_p == "lean_left"));
				(((((line..write(t11505_p!.$1 ?? "")))..write((label ?? "\"_\"") ?? "")))..write(t11505_p!.$2 ?? ""));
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
			int t11507_s;
			(FlowchartWriterWriter.entry(data, "labelType")..write((((t11507_s = node.labelType) == 1) ? "string" : ((t11507_s == 0) ? "text" : "markdown")) ?? ""));
		}
		FlowchartWriterWriter.appendData(data, "icon", node.icon);
		FlowchartWriterWriter.appendData(data, "form", node.form);
		FlowchartWriterWriter.appendData(data, "pos", node.labelPosition);
		FlowchartWriterWriter.appendData(data, "img", node.image);
		FlowchartWriterWriter.appendData(data, "constraint", node.constraint);
		double? t11508_p;
		FlowchartWriterWriter.appendData(data, "w", ((t11508_p = node.assetWidth) != null) ? JsNumber.toString_(t11508_p!) : null);
		double? t11509_p;
		FlowchartWriterWriter.appendData(data, "h", ((t11509_p = node.assetHeight) != null) ? JsNumber.toString_(t11509_p!) : null);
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
		List<FlowchartEdge> t11510_l = this.document.edges;
		int t11511_n = t11510_l.length;
		for (int t11512_i = 0; t11512_i < t11511_n; t11512_i++) {
			FlowchartEdge edge = t11510_l[t11512_i];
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
		List<FlowchartEdge> t11519_l = this.document.edges;
		int t11520_n = t11519_l.length;
		for (int t11521_i = 0; t11521_i < t11520_n; t11521_i++) {
			FlowchartEdge edge = t11519_l[t11521_i];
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
		bool? t11523_p;
		if ((t11523_p = edge.animate) != null) {
			(FlowchartWriterWriter.entry(data, "animate")..write((t11523_p! ? "true" : "false") ?? ""));
		}
		FlowchartWriterWriter.appendData(data, "animation", edge.animation);
		String? curve = null;
		if (((curve = edge.interpolate) != null) && (!FlowchartWriter.isIdText(curve!))) {
			FlowchartWriterWriter.appendData(data, "curve", curve!);
		}
		int? t11525_p;
		if ((t11525_p = edge.step) != null) {
			(FlowchartWriterWriter.entry(data, "step")..write(t11525_p!.toString() ?? ""));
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
		List<FlowchartSubgraph> t11526_l = this.document.subgraphs;
		int t11527_n = t11526_l.length;
		for (int t11528_i = 0; t11528_i < t11527_n; t11528_i++) {
			FlowchartSubgraph subgraph = t11526_l[t11528_i];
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
		List<FlowchartWriterWriterBlock> t11529_l = roots;
		int t11530_n = t11529_l.length;
		for (int t11531_i = 0; t11531_i < t11530_n; t11531_i++) {
			FlowchartWriterWriterBlock root = t11529_l[t11531_i];
			{
				this.writeSubgraph(root, 0, continued);
			}
		}
		List<FlowchartSubgraph> t11532_l = this.document.subgraphs;
		int t11533_n = t11532_l.length;
		for (int t11534_i = 0; t11534_i < t11533_n; t11534_i++) {
			FlowchartSubgraph subgraph = t11532_l[t11534_i];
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
		List<FlowchartSubgraph> t11538_l = this.document.subgraphs;
		int t11539_n = t11538_l.length;
		for (int t11540_i = 0; t11540_i < t11539_n; t11540_i++) {
			FlowchartSubgraph subgraph = t11538_l[t11540_i];
			{
				this.writeClasses(subgraph.id, subgraph.classes, null);
			}
		}
		List<FlowchartNode> t11541_l = this.document.nodes;
		int t11542_n = t11541_l.length;
		for (int t11543_i = 0; t11543_i < t11542_n; t11543_i++) {
			FlowchartNode node = t11541_l[t11543_i];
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
		List<String> t11547_l = subgraph.nodes;
		int t11548_n = t11547_l.length;
		for (int t11549_i = 0; t11549_i < t11548_n; t11549_i++) {
			String member = t11547_l[t11549_i];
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
			List<FlowchartDroppedMember> t11551_l = this.document.droppedSubgraphMembers;
			int t11552_n = t11551_l.length;
			for (int t11553_i = 0; t11553_i < t11552_n; t11553_i++) {
				FlowchartDroppedMember member = t11551_l[t11553_i];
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
		List<FlowchartWriterWriterBlock> t11554_l = blocks;
		int t11555_n = t11554_l.length;
		for (int t11556_i = 0; t11556_i < t11555_n; t11556_i++) {
			FlowchartWriterWriterBlock block = t11554_l[t11556_i];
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
		int t11557_s;
		return (((t11557_s = subgraph.labelType) == 0) && FlowchartWriter.isStringText(title)) ? "\"${title}\"" : (((t11557_s == 2) && FlowchartWriter.isMarkdownText(title)) ? "\"`${title}`\"" : null);
	}

	static bool hasSpace(String title) {
		String t11558_l = title;
		int t11559_n = t11558_l.length;
		for (int t11560_i = 0; t11560_i < t11559_n; t11560_i++) {
			int c = t11558_l.codeUnitAt(t11560_i);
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
		List<FlowchartClass> t11563_l = this.document.classes;
		int t11564_n = t11563_l.length;
		for (int t11565_i = 0; t11565_i < t11564_n; t11565_i++) {
			FlowchartClass definition = t11563_l[t11565_i];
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
