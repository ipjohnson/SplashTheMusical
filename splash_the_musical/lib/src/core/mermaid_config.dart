// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MermaidConfig {
	String? theme = "default";
	MermaidValue? themeVariables = null;
	String? themeCSS = null;
	String? look = "classic";
	double? handDrawnSeed = 0.0;
	String? layout = "elk";
	double? maxTextSize = 50000.0;
	double? maxEdges = 500.0;
	ElkConfig elk = ElkConfig();
	bool? darkMode = false;
	bool? htmlLabels = null;
	String? fontFamily = "\"trebuchet ms\", verdana, arial, sans-serif;";
	String? altFontFamily = null;
	MermaidValue? logLevel = MermaidValue.fromNumber(5.0);
	String? securityLevel = "strict";
	bool? startOnLoad = true;
	bool? arrowMarkerAbsolute = false;
	List<String>? secure = <String>["secure", "securityLevel", "startOnLoad", "maxTextSize", "suppressErrorRendering", "maxEdges"];
	bool? legacyMathML = false;
	bool? forceLegacyMathML = false;
	bool? deterministicIds = false;
	String? deterministicIDSeed = null;
	FlowchartDiagramConfig flowchart = FlowchartDiagramConfig();
	SwimlaneDiagramConfig swimlane = SwimlaneDiagramConfig();
	AgentflowDiagramConfig agentflow = AgentflowDiagramConfig();
	SequenceDiagramConfig sequence = SequenceDiagramConfig();
	GanttDiagramConfig gantt = GanttDiagramConfig();
	JourneyDiagramConfig journey = JourneyDiagramConfig();
	TimelineDiagramConfig timeline = TimelineDiagramConfig();
	ClassDiagramConfig class_ = ClassDiagramConfig();
	StateDiagramConfig state = StateDiagramConfig();
	ErDiagramConfig er = ErDiagramConfig();
	PieDiagramConfig pie = PieDiagramConfig();
	QuadrantChartConfig quadrantChart = QuadrantChartConfig();
	XYChartConfig xyChart = XYChartConfig();
	RequirementDiagramConfig requirement = RequirementDiagramConfig();
	ArchitectureDiagramConfig architecture = ArchitectureDiagramConfig();
	MindmapDiagramConfig mindmap = MindmapDiagramConfig();
	IshikawaDiagramConfig ishikawa = IshikawaDiagramConfig();
	KanbanDiagramConfig kanban = KanbanDiagramConfig();
	GitGraphDiagramConfig gitGraph = GitGraphDiagramConfig();
	C4DiagramConfig c4 = C4DiagramConfig();
	SankeyDiagramConfig sankey = SankeyDiagramConfig();
	PacketDiagramConfig packet = PacketDiagramConfig();
	BlockDiagramConfig block = BlockDiagramConfig();
	EventModelingDiagramConfig eventmodeling = EventModelingDiagramConfig();
	TreeViewDiagramConfig treeView = TreeViewDiagramConfig();
	RadarDiagramConfig radar = RadarDiagramConfig();
	UsecaseDiagramConfig usecase = UsecaseDiagramConfig();
	VennDiagramConfig venn = VennDiagramConfig();
	WardleyDiagramConfig wardleyBeta = WardleyDiagramConfig();
	CynefinDiagramConfig cynefin = CynefinDiagramConfig();
	RailroadDiagramConfig railroad = RailroadDiagramConfig();
	MermaidValue? dompurifyConfig = null;
	bool? wrap = null;
	double? fontSize = 16.0;
	bool? markdownAutoWrap = true;
	bool? suppressErrorRendering = false;
	DreadConfig dread = DreadConfig.default_;
	LevelConfig openApi = LevelConfig.default_;
	LevelConfig data = LevelConfig.default_;

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringString(entries, "theme", this.theme);
		ConfigValues.addOrderedDictionaryStringMermaidValue(entries, "themeVariables", this.themeVariables);
		ConfigValues.addOrderedDictionaryStringString(entries, "themeCSS", this.themeCSS);
		ConfigValues.addOrderedDictionaryStringString(entries, "look", this.look);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "handDrawnSeed", this.handDrawnSeed);
		ConfigValues.addOrderedDictionaryStringString(entries, "layout", this.layout);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "maxTextSize", this.maxTextSize);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "maxEdges", this.maxEdges);
		ConfigValues.addObject(entries, "elk", this.elk.toValue());
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "darkMode", this.darkMode);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "htmlLabels", this.htmlLabels);
		ConfigValues.addOrderedDictionaryStringString(entries, "fontFamily", this.fontFamily);
		ConfigValues.addOrderedDictionaryStringString(entries, "altFontFamily", this.altFontFamily);
		ConfigValues.addOrderedDictionaryStringMermaidValue(entries, "logLevel", this.logLevel);
		ConfigValues.addOrderedDictionaryStringString(entries, "securityLevel", this.securityLevel);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "startOnLoad", this.startOnLoad);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "arrowMarkerAbsolute", this.arrowMarkerAbsolute);
		ConfigValues.addOrderedDictionaryStringIReadOnlyList(entries, "secure", this.secure);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "legacyMathML", this.legacyMathML);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "forceLegacyMathML", this.forceLegacyMathML);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "deterministicIds", this.deterministicIds);
		ConfigValues.addOrderedDictionaryStringString(entries, "deterministicIDSeed", this.deterministicIDSeed);
		ConfigValues.addObject(entries, "flowchart", this.flowchart.toValue());
		ConfigValues.addObject(entries, "swimlane", this.swimlane.toValue());
		ConfigValues.addObject(entries, "agentflow", this.agentflow.toValue());
		ConfigValues.addObject(entries, "sequence", this.sequence.toValue());
		ConfigValues.addObject(entries, "gantt", this.gantt.toValue());
		ConfigValues.addObject(entries, "journey", this.journey.toValue());
		ConfigValues.addObject(entries, "timeline", this.timeline.toValue());
		ConfigValues.addObject(entries, "class", this.class_.toValue());
		ConfigValues.addObject(entries, "state", this.state.toValue());
		ConfigValues.addObject(entries, "er", this.er.toValue());
		ConfigValues.addObject(entries, "pie", this.pie.toValue());
		ConfigValues.addObject(entries, "quadrantChart", this.quadrantChart.toValue());
		ConfigValues.addObject(entries, "xyChart", this.xyChart.toValue());
		ConfigValues.addObject(entries, "requirement", this.requirement.toValue());
		ConfigValues.addObject(entries, "architecture", this.architecture.toValue());
		ConfigValues.addObject(entries, "mindmap", this.mindmap.toValue());
		ConfigValues.addObject(entries, "ishikawa", this.ishikawa.toValue());
		ConfigValues.addObject(entries, "kanban", this.kanban.toValue());
		ConfigValues.addObject(entries, "gitGraph", this.gitGraph.toValue());
		ConfigValues.addObject(entries, "c4", this.c4.toValue());
		ConfigValues.addObject(entries, "sankey", this.sankey.toValue());
		ConfigValues.addObject(entries, "packet", this.packet.toValue());
		ConfigValues.addObject(entries, "block", this.block.toValue());
		ConfigValues.addObject(entries, "eventmodeling", this.eventmodeling.toValue());
		ConfigValues.addObject(entries, "treeView", this.treeView.toValue());
		ConfigValues.addObject(entries, "radar", this.radar.toValue());
		ConfigValues.addObject(entries, "usecase", this.usecase.toValue());
		ConfigValues.addObject(entries, "venn", this.venn.toValue());
		ConfigValues.addObject(entries, "wardley-beta", this.wardleyBeta.toValue());
		ConfigValues.addObject(entries, "cynefin", this.cynefin.toValue());
		ConfigValues.addObject(entries, "railroad", this.railroad.toValue());
		ConfigValues.addOrderedDictionaryStringMermaidValue(entries, "dompurifyConfig", this.dompurifyConfig);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "wrap", this.wrap);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "fontSize", this.fontSize);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "markdownAutoWrap", this.markdownAutoWrap);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "suppressErrorRendering", this.suppressErrorRendering);
		return MermaidValue.fromEntries(entries);
	}

	static MermaidConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		MermaidConfig t6039_new = MermaidConfig();
		t6039_new.theme = ConfigValues.readString(mapping.getItem("theme"));
		t6039_new.themeVariables = ConfigValues.readValue(mapping.getItem("themeVariables"));
		t6039_new.themeCSS = ConfigValues.readString(mapping.getItem("themeCSS"));
		t6039_new.look = ConfigValues.readString(mapping.getItem("look"));
		t6039_new.handDrawnSeed = ConfigValues.readNumber(mapping.getItem("handDrawnSeed"));
		t6039_new.layout = ConfigValues.readString(mapping.getItem("layout"));
		t6039_new.maxTextSize = ConfigValues.readNumber(mapping.getItem("maxTextSize"));
		t6039_new.maxEdges = ConfigValues.readNumber(mapping.getItem("maxEdges"));
		t6039_new.elk = ElkConfig.fromValue(mapping.getItem("elk"));
		t6039_new.darkMode = ConfigValues.readBoolean(mapping.getItem("darkMode"));
		t6039_new.htmlLabels = ConfigValues.readBoolean(mapping.getItem("htmlLabels"));
		t6039_new.fontFamily = ConfigValues.readString(mapping.getItem("fontFamily"));
		t6039_new.altFontFamily = ConfigValues.readString(mapping.getItem("altFontFamily"));
		t6039_new.logLevel = ConfigValues.readValue(mapping.getItem("logLevel"));
		t6039_new.securityLevel = ConfigValues.readString(mapping.getItem("securityLevel"));
		t6039_new.startOnLoad = ConfigValues.readBoolean(mapping.getItem("startOnLoad"));
		t6039_new.arrowMarkerAbsolute = ConfigValues.readBoolean(mapping.getItem("arrowMarkerAbsolute"));
		t6039_new.secure = ConfigValues.readStringList(mapping.getItem("secure"));
		t6039_new.legacyMathML = ConfigValues.readBoolean(mapping.getItem("legacyMathML"));
		t6039_new.forceLegacyMathML = ConfigValues.readBoolean(mapping.getItem("forceLegacyMathML"));
		t6039_new.deterministicIds = ConfigValues.readBoolean(mapping.getItem("deterministicIds"));
		t6039_new.deterministicIDSeed = ConfigValues.readString(mapping.getItem("deterministicIDSeed"));
		t6039_new.flowchart = FlowchartDiagramConfig.fromValue(mapping.getItem("flowchart"));
		t6039_new.swimlane = SwimlaneDiagramConfig.fromValue(mapping.getItem("swimlane"));
		t6039_new.agentflow = AgentflowDiagramConfig.fromValue(mapping.getItem("agentflow"));
		t6039_new.sequence = SequenceDiagramConfig.fromValue(mapping.getItem("sequence"));
		t6039_new.gantt = GanttDiagramConfig.fromValue(mapping.getItem("gantt"));
		t6039_new.journey = JourneyDiagramConfig.fromValue(mapping.getItem("journey"));
		t6039_new.timeline = TimelineDiagramConfig.fromValue(mapping.getItem("timeline"));
		t6039_new.class_ = ClassDiagramConfig.fromValue(mapping.getItem("class"));
		t6039_new.state = StateDiagramConfig.fromValue(mapping.getItem("state"));
		t6039_new.er = ErDiagramConfig.fromValue(mapping.getItem("er"));
		t6039_new.pie = PieDiagramConfig.fromValue(mapping.getItem("pie"));
		t6039_new.quadrantChart = QuadrantChartConfig.fromValue(mapping.getItem("quadrantChart"));
		t6039_new.xyChart = XYChartConfig.fromValue(mapping.getItem("xyChart"));
		t6039_new.requirement = RequirementDiagramConfig.fromValue(mapping.getItem("requirement"));
		t6039_new.architecture = ArchitectureDiagramConfig.fromValue(mapping.getItem("architecture"));
		t6039_new.mindmap = MindmapDiagramConfig.fromValue(mapping.getItem("mindmap"));
		t6039_new.ishikawa = IshikawaDiagramConfig.fromValue(mapping.getItem("ishikawa"));
		t6039_new.kanban = KanbanDiagramConfig.fromValue(mapping.getItem("kanban"));
		t6039_new.gitGraph = GitGraphDiagramConfig.fromValue(mapping.getItem("gitGraph"));
		t6039_new.c4 = C4DiagramConfig.fromValue(mapping.getItem("c4"));
		t6039_new.sankey = SankeyDiagramConfig.fromValue(mapping.getItem("sankey"));
		t6039_new.packet = PacketDiagramConfig.fromValue(mapping.getItem("packet"));
		t6039_new.block = BlockDiagramConfig.fromValue(mapping.getItem("block"));
		t6039_new.eventmodeling = EventModelingDiagramConfig.fromValue(mapping.getItem("eventmodeling"));
		t6039_new.treeView = TreeViewDiagramConfig.fromValue(mapping.getItem("treeView"));
		t6039_new.radar = RadarDiagramConfig.fromValue(mapping.getItem("radar"));
		t6039_new.usecase = UsecaseDiagramConfig.fromValue(mapping.getItem("usecase"));
		t6039_new.venn = VennDiagramConfig.fromValue(mapping.getItem("venn"));
		t6039_new.wardleyBeta = WardleyDiagramConfig.fromValue(mapping.getItem("wardley-beta"));
		t6039_new.cynefin = CynefinDiagramConfig.fromValue(mapping.getItem("cynefin"));
		t6039_new.railroad = RailroadDiagramConfig.fromValue(mapping.getItem("railroad"));
		t6039_new.dompurifyConfig = ConfigValues.readValue(mapping.getItem("dompurifyConfig"));
		t6039_new.wrap = ConfigValues.readBoolean(mapping.getItem("wrap"));
		t6039_new.fontSize = ConfigValues.readNumber(mapping.getItem("fontSize"));
		t6039_new.markdownAutoWrap = ConfigValues.readBoolean(mapping.getItem("markdownAutoWrap"));
		t6039_new.suppressErrorRendering = ConfigValues.readBoolean(mapping.getItem("suppressErrorRendering"));
		return t6039_new;
	}

	static MermaidConfig fromMerged(MermaidValue? value) {
		MermaidConfig config = MermaidConfig.fromValue(value);
		config.dread = DreadConfig.fromValue((value == null) ? null : value!.getItem("dread"));
		config.openApi = LevelConfig.fromValue((value == null) ? null : value!.getItem("openapi"));
		config.data = LevelConfig.fromValue((value == null) ? null : value!.getItem("data"));
		return config;
	}

	static MermaidConfig resolveMermaidValueMermaidDocumentString(MermaidValue? siteConfig, MermaidDocument document, String diagramType) {
		return MermaidConfig.resolveMermaidValueMermaidDocumentStringIThemeProvider(siteConfig, document, diagramType, MermaidThemes.default_);
	}

	static MermaidConfig resolveMermaidValueMermaidDocumentStringIThemeProvider(MermaidValue? siteConfig, MermaidDocument document, String diagramType, IThemeProvider themes) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (diagramType == null) {
			throw ArgumentError("ArgumentNullException: diagramType");
		}
		if (themes == null) {
			throw ArgumentError("ArgumentNullException: themes");
		}
		return MermaidConfig.fromMerged(ConfigMerge.applyMermaidValueMermaidValueStringIThemeProvider(siteConfig, PreambleConfig.resolve(document, diagramType), diagramType, themes));
	}

	static MermaidConfig resolveMermaidValueMermaidDocumentStringIThemeProviderIDiagramLook(MermaidValue? siteConfig, MermaidDocument document, String diagramType, IThemeProvider themes, IDiagramLook look) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (diagramType == null) {
			throw ArgumentError("ArgumentNullException: diagramType");
		}
		if (themes == null) {
			throw ArgumentError("ArgumentNullException: themes");
		}
		if (look == null) {
			throw ArgumentError("ArgumentNullException: look");
		}
		ResolvedLook resolved = ResolvedLook(look, themes, siteConfig, false);
		return MermaidConfig.fromMerged(ConfigMerge.applyConfigSiteMermaidValueString(resolved.site, PreambleConfig.resolve(document, diagramType), diagramType));
	}
}
