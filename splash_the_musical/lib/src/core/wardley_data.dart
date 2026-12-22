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
		WardleySize? t17404_p;
		if ((t17404_p = document.size) != null) {
			data.size = t17404_p!;
		}
		List<WardleyStage> t17405_l = document.stages;
		int t17406_n = t17405_l.length;
		for (int t17407_i = 0; t17407_i < t17406_n; t17407_i++) {
			WardleyStage stage = t17405_l[t17407_i];
			{
				String? second = null;
				data.stages.add(((second = stage.secondName) != null) ? "${WardleyData.jsTrim(stage.name)} / ${WardleyData.jsTrim(second!)}" : WardleyData.jsTrim(stage.name));
				double? t17409_p;
				if ((t17409_p = stage.boundary) != null) {
					data.stageBoundaries.add(t17409_p!);
				}
			}
		}
		List<WardleyAnchor> t17410_l = document.anchors;
		int t17411_n = t17410_l.length;
		for (int t17412_i = 0; t17412_i < t17411_n; t17412_i++) {
			WardleyAnchor anchor = t17410_l[t17412_i];
			{
				WardleyData.addNode(data, nodes, anchor.name, anchor.name, WardleyData.percent(anchor.evolution), WardleyData.percent(anchor.visibility), "anchor", null, null, null, null);
			}
		}
		List<WardleyComponent> t17413_l = document.components;
		int t17414_n = t17413_l.length;
		for (int t17415_i = 0; t17415_i < t17414_n; t17415_i++) {
			WardleyComponent component = t17413_l[t17415_i];
			{
				WardleyOffset? offset = component.label;
				WardleyData.addNode(data, nodes, component.name, component.name, WardleyData.percent(component.evolution), WardleyData.percent(component.visibility), "component", (offset != null) ? offset!.x : null, (offset != null) ? offset!.y : null, component.inertia, component.strategy);
			}
		}
		List<WardleyNote> t17416_l = document.notes;
		int t17417_n = t17416_l.length;
		for (int t17418_i = 0; t17418_i < t17417_n; t17418_i++) {
			WardleyNote note = t17416_l[t17418_i];
			{
				data.notes.add(WardleyDataMark(note.text, WardleyData.percent(note.evolution), WardleyData.percent(note.visibility)));
			}
		}
		Map<String, WardleyDataPipeline> pipelines = <String, WardleyDataPipeline>{};
		List<WardleyPipeline> t17419_l = document.pipelines;
		int t17420_n = t17419_l.length;
		for (int t17421_i = 0; t17421_i < t17420_n; t17421_i++) {
			WardleyPipeline pipeline = t17419_l[t17421_i];
			{
				WardleyDataNode parent = dictionaryGet<String, WardleyDataNode>(nodes, pipeline.parent);
				WardleyDataPipeline started = WardleyDataPipeline(pipeline.parent, <String>[]);
				List<WardleyDataPipeline?> replaced = List<WardleyDataPipeline?>.filled(1, null);
				if (dictionaryTryGetValue<String, WardleyDataPipeline>(pipelines, pipeline.parent, replaced, null)) {
					data.pipelines[ListMembers.findIndex<WardleyDataPipeline>(data.pipelines, (WardleyDataPipeline t17422_e) => t17422_e == replaced[0]!)] = started;
				} else {
					data.pipelines.add(started);
				}
				pipelines[pipeline.parent] = started;
				parent.isPipelineParent = true;
				List<WardleyPipelineComponent> t17423_l = pipeline.components;
				int t17424_n = t17423_l.length;
				for (int t17425_i = 0; t17425_i < t17424_n; t17425_i++) {
					WardleyPipelineComponent component = t17423_l[t17425_i];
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
		List<WardleyLink> t17426_l = document.links;
		int t17427_n = t17426_l.length;
		for (int t17428_i = 0; t17428_i < t17427_n; t17428_i++) {
			WardleyLink link = t17426_l[t17428_i];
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
		List<WardleyEvolve> t17429_l = document.evolves;
		int t17430_n = t17429_l.length;
		for (int t17431_i = 0; t17431_i < t17430_n; t17431_i++) {
			WardleyEvolve evolve = t17429_l[t17431_i];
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
		WardleyPosition? t17432_p;
		if ((t17432_p = document.annotationsBox) != null) {
			data.annotationsBox = (WardleyData.percent(t17432_p!.evolution), WardleyData.percent(t17432_p!.visibility));
		}
		List<WardleyAnnotation> t17433_l = document.annotations;
		int t17434_n = t17433_l.length;
		for (int t17435_i = 0; t17435_i < t17434_n; t17435_i++) {
			WardleyAnnotation annotation = t17433_l[t17435_i];
			{
				data.annotations.add(WardleyDataAnnotation(annotation.number, WardleyData.percent(annotation.evolution), WardleyData.percent(annotation.visibility), annotation.text));
			}
		}
		List<WardleyAccelerator> t17436_l = document.accelerators;
		int t17437_n = t17436_l.length;
		for (int t17438_i = 0; t17438_i < t17437_n; t17438_i++) {
			WardleyAccelerator accelerator = t17436_l[t17438_i];
			{
				data.accelerators.add(WardleyDataMark(accelerator.name, WardleyData.percent(accelerator.evolution), WardleyData.percent(accelerator.visibility)));
			}
		}
		List<WardleyAccelerator> t17439_l = document.deaccelerators;
		int t17440_n = t17439_l.length;
		for (int t17441_i = 0; t17441_i < t17440_n; t17441_i++) {
			WardleyAccelerator deaccelerator = t17439_l[t17441_i];
			{
				data.deaccelerators.add(WardleyDataMark(deaccelerator.name, WardleyData.percent(deaccelerator.evolution), WardleyData.percent(deaccelerator.visibility)));
			}
		}
		return data;
	}

	static String? arrowText(WardleyLink link) {
		int? t17442_s;
		int? t17443_s = null;
		return ((t17442_s = link.arrow) == null) ? null : (((t17442_s != null) && (t17442_s! == 0)) ? "->" : (((t17442_s != null) && (t17442_s! == 1)) ? "-->" : (((t17442_s != null) && (t17442_s! == 2)) ? "-.->" : (((t17442_s != null) && (t17442_s! == 3)) ? ">" : "+'${link.arrowLabel ?? ""}'${(((t17443_s = link.arrowFlow) != null) && (t17443_s! == 2)) ? "<>" : (((t17443_s != null) && (t17443_s! == 1)) ? "<" : ">")}"))));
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
		List<WardleyDataNode> t17444_l = data.nodes;
		int t17445_n = t17444_l.length;
		for (int t17446_i = 0; t17446_i < t17445_n; t17446_i++) {
			WardleyDataNode node = t17444_l[t17446_i];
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
