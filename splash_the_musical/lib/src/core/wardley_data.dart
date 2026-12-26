// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class WardleyData {
	final List<WardleyDataNode> nodes = <WardleyDataNode>[];
	final List<WardleyDataLink> links = <WardleyDataLink>[];
	final List<WardleyDataTrend> trends = <WardleyDataTrend>[];
	final List<WardleyDataPipeline> pipelines = <WardleyDataPipeline>[];
	final List<WardleyDataAnnotation> annotations = <WardleyDataAnnotation>[];
	final List<WardleyDataMark> notes = <WardleyDataMark>[];
	final List<WardleyDataMark> accelerators = <WardleyDataMark>[];
	final List<WardleyDataMark> deaccelerators = <WardleyDataMark>[];
	(double, double)? annotationsBox = null;
	final List<String> stages = <String>[];
	final List<double> stageBoundaries = <double>[];
	WardleySize? size = null;

	static WardleyData build(WardleyDocument document) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		WardleyData data = WardleyData();
		Map<String, WardleyDataNode> nodes = <String, WardleyDataNode>{};
		WardleySize? t17571_p;
		if ((t17571_p = document.size) != null) {
			data.size = t17571_p!;
		}
		List<WardleyStage> t17572_l = document.stages;
		int t17573_n = t17572_l.length;
		for (int t17574_i = 0; t17574_i < t17573_n; t17574_i++) {
			WardleyStage stage = t17572_l[t17574_i];
			{
				String? second = null;
				data.stages.add(((second = stage.secondName) != null) ? "${WardleyData.jsTrim(stage.name)} / ${WardleyData.jsTrim(second!)}" : WardleyData.jsTrim(stage.name));
				double? t17576_p;
				if ((t17576_p = stage.boundary) != null) {
					data.stageBoundaries.add(t17576_p!);
				}
			}
		}
		List<WardleyAnchor> t17577_l = document.anchors;
		int t17578_n = t17577_l.length;
		for (int t17579_i = 0; t17579_i < t17578_n; t17579_i++) {
			WardleyAnchor anchor = t17577_l[t17579_i];
			{
				WardleyData.addNode(data, nodes, anchor.name, anchor.name, WardleyData.percent(anchor.evolution), WardleyData.percent(anchor.visibility), "anchor", null, null, null, null);
			}
		}
		List<WardleyComponent> t17580_l = document.components;
		int t17581_n = t17580_l.length;
		for (int t17582_i = 0; t17582_i < t17581_n; t17582_i++) {
			WardleyComponent component = t17580_l[t17582_i];
			{
				WardleyOffset? offset = component.label;
				WardleyData.addNode(data, nodes, component.name, component.name, WardleyData.percent(component.evolution), WardleyData.percent(component.visibility), "component", (offset != null) ? offset!.x : null, (offset != null) ? offset!.y : null, component.inertia, component.strategy);
			}
		}
		List<WardleyNote> t17583_l = document.notes;
		int t17584_n = t17583_l.length;
		for (int t17585_i = 0; t17585_i < t17584_n; t17585_i++) {
			WardleyNote note = t17583_l[t17585_i];
			{
				data.notes.add(WardleyDataMark(note.text, WardleyData.percent(note.evolution), WardleyData.percent(note.visibility)));
			}
		}
		Map<String, WardleyDataPipeline> pipelines = <String, WardleyDataPipeline>{};
		List<WardleyPipeline> t17586_l = document.pipelines;
		int t17587_n = t17586_l.length;
		for (int t17588_i = 0; t17588_i < t17587_n; t17588_i++) {
			WardleyPipeline pipeline = t17586_l[t17588_i];
			{
				WardleyDataNode parent = dictionaryGet<String, WardleyDataNode>(nodes, pipeline.parent);
				WardleyDataPipeline started = WardleyDataPipeline(pipeline.parent, <String>[]);
				List<WardleyDataPipeline?> replaced = List<WardleyDataPipeline?>.filled(1, null);
				if (dictionaryTryGetValue<String, WardleyDataPipeline>(pipelines, pipeline.parent, replaced, null)) {
					data.pipelines[ListMembers.findIndex<WardleyDataPipeline>(data.pipelines, (WardleyDataPipeline t17589_e) => t17589_e == replaced[0]!)] = started;
				} else {
					data.pipelines.add(started);
				}
				pipelines[pipeline.parent] = started;
				parent.isPipelineParent = true;
				List<WardleyPipelineComponent> t17590_l = pipeline.components;
				int t17591_n = t17590_l.length;
				for (int t17592_i = 0; t17592_i < t17591_n; t17592_i++) {
					WardleyPipelineComponent component = t17590_l[t17592_i];
					{
						String id = "${pipeline.parent}_${component.name}";
						WardleyOffset? offset = component.label;
						WardleyData.addNode(data, nodes, id, component.name, WardleyData.percent(component.evolution), parent.y, "pipeline-component", (offset != null) ? offset!.x : null, (offset != null) ? offset!.y : null, null, null);
						started.componentIds.add(id);
						(dictionaryGet<String, WardleyDataNode>(nodes, id)).inPipeline = true;
					}
				}
			}
		}
		List<WardleyLink> t17593_l = document.links;
		int t17594_n = t17593_l.length;
		for (int t17595_i = 0; t17595_i < t17594_n; t17595_i++) {
			WardleyLink link = t17593_l[t17595_i];
			{
				String? arrow = WardleyData.arrowText(link);
				bool dashed = (arrow != null) && (arrow!.contains("-.->") || arrow!.contains(".-."));
				int? flow = link.fromPort ?? link.toPort;
				String? flowLabel = null;
				if ((arrow != null) && arrow!.startsWith(String.fromCharCode(43))) {
					flowLabel = link.arrowLabel;
					flow = flow ?? (arrow!.contains("<>") ? 2 : (arrow!.contains(String.fromCharCode(60)) ? 1 : (arrow!.contains(String.fromCharCode(62)) ? 0 : null)));
				}
				data.links.add(WardleyDataLink(WardleyData.resolveNodeId(data, nodes, link.from), WardleyData.resolveNodeId(data, nodes, link.to), dashed, flowLabel ?? link.label, flow));
			}
		}
		Map<String, int> trends = <String, int>{};
		List<WardleyEvolve> t17596_l = document.evolves;
		int t17597_n = t17596_l.length;
		for (int t17598_i = 0; t17598_i < t17597_n; t17598_i++) {
			WardleyEvolve evolve = t17596_l[t17598_i];
			{
				List<WardleyDataNode?> node = List<WardleyDataNode?>.filled(1, null);
				if (dictionaryTryGetValue<String, WardleyDataNode>(nodes, evolve.component, node, null)) {
					WardleyDataTrend trend = WardleyDataTrend(evolve.component, WardleyData.percent(evolve.target), node[0]!.y);
					Int32List at = Int32List(1);
					if (dictionaryTryGetValue<String, int>(trends, evolve.component, at, 0)) {
						data.trends[at[0]] = trend;
					} else {
						trends[evolve.component] = data.trends.length;
						data.trends.add(trend);
					}
				}
			}
		}
		WardleyPosition? t17599_p;
		if ((t17599_p = document.annotationsBox) != null) {
			data.annotationsBox = (WardleyData.percent(t17599_p!.evolution), WardleyData.percent(t17599_p!.visibility));
		}
		List<WardleyAnnotation> t17600_l = document.annotations;
		int t17601_n = t17600_l.length;
		for (int t17602_i = 0; t17602_i < t17601_n; t17602_i++) {
			WardleyAnnotation annotation = t17600_l[t17602_i];
			{
				data.annotations.add(WardleyDataAnnotation(annotation.number, WardleyData.percent(annotation.evolution), WardleyData.percent(annotation.visibility), annotation.text));
			}
		}
		List<WardleyAccelerator> t17603_l = document.accelerators;
		int t17604_n = t17603_l.length;
		for (int t17605_i = 0; t17605_i < t17604_n; t17605_i++) {
			WardleyAccelerator accelerator = t17603_l[t17605_i];
			{
				data.accelerators.add(WardleyDataMark(accelerator.name, WardleyData.percent(accelerator.evolution), WardleyData.percent(accelerator.visibility)));
			}
		}
		List<WardleyAccelerator> t17606_l = document.deaccelerators;
		int t17607_n = t17606_l.length;
		for (int t17608_i = 0; t17608_i < t17607_n; t17608_i++) {
			WardleyAccelerator deaccelerator = t17606_l[t17608_i];
			{
				data.deaccelerators.add(WardleyDataMark(deaccelerator.name, WardleyData.percent(deaccelerator.evolution), WardleyData.percent(deaccelerator.visibility)));
			}
		}
		return data;
	}

	static String? arrowText(WardleyLink link) {
		int? t17609_s;
		int? t17610_s = null;
		return ((t17609_s = link.arrow) == null) ? null : (((t17609_s != null) && (t17609_s! == 0)) ? "->" : (((t17609_s != null) && (t17609_s! == 1)) ? "-->" : (((t17609_s != null) && (t17609_s! == 2)) ? "-.->" : (((t17609_s != null) && (t17609_s! == 3)) ? ">" : "+'${link.arrowLabel ?? ""}'${(((t17610_s = link.arrowFlow) != null) && (t17610_s! == 2)) ? "<>" : (((t17610_s != null) && (t17610_s! == 1)) ? "<" : ">")}"))));
	}

	static void addNode(WardleyData data, Map<String, WardleyDataNode> nodes, String id, String label, double x, double y, String className, double? labelOffsetX, double? labelOffsetY, bool? inertia, int? strategy) {
		List<WardleyDataNode?> node = List<WardleyDataNode?>.filled(1, null);
		if (!(dictionaryTryGetValue<String, WardleyDataNode>(nodes, id, node, null))) {
			node[0] = WardleyDataNode(id, label);
			dictionaryAdd(nodes, id, node[0]!);
			data.nodes.add(node[0]!);
		}
		node[0]!.label = label;
		node[0]!.x = x;
		node[0]!.y = y;
		node[0]!.className = className;
		node[0]!.labelOffsetX = labelOffsetX ?? node[0]!.labelOffsetX;
		node[0]!.labelOffsetY = labelOffsetY ?? node[0]!.labelOffsetY;
		node[0]!.inertia = inertia;
		node[0]!.sourceStrategy = strategy;
	}

	static String resolveNodeId(WardleyData data, Map<String, WardleyDataNode> nodes, String name) {
		if (nodes.containsKey(name)) {
			return name;
		}
		List<WardleyDataNode> t17611_l = data.nodes;
		int t17612_n = t17611_l.length;
		for (int t17613_i = 0; t17613_i < t17612_n; t17613_i++) {
			WardleyDataNode node = t17611_l[t17613_i];
			{
				if (node.label == name) {
					return node.id;
				}
			}
		}
		return name;
	}

	static double percent(double value) {
		return (value <= 1.0) ? (value * 100.0) : value;
	}

	static String jsTrim(String text) {
		int start = 0;
		int end = text.length;
		while ((start < end) && PreambleParser.isSpace(text.codeUnitAt(start))) {
			start++;
		}
		while ((end > start) && PreambleParser.isSpace(text.codeUnitAt(end - 1))) {
			end--;
		}
		return text.substring(start, end);
	}
}
