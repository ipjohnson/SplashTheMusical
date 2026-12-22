// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowNode {
	late String id;
	bool isGroup = false;
	String label = "";
	int labelType = 0;
	String? parentId = null;
	String shape = "squareRect";
	String? dir = null;
	double padding = 0.0;
	String domId = "";
	String? type = null;
	String classes = "";
	bool centerLabel = false;
	List<String> cssStyles = <String>[];
	List<String> cssCompiledStyles = <String>[];
	int? colorIndex = null;
	String? link = null;
	bool isDummy = false;
	bool isSubgraph = false;
	String? containerType = null;
	int declared = -1;
	int containerAlgorithm = 0;
	FlowchartNode? vertex = null;
	double width = 0.0;
	double height = 0.0;
	double x = 0.0;
	double y = 0.0;
	bool unplaced = false;
	ShapeGeometry? geometry = null;
	ShapeGeometry? background = null;
	List<String> backgroundStyles = <String>[];
	FlowchartLabelBox? labelBox = null;
	bool clusterNode = false;
	FlowGraph? graph = null;
	FlowNode? clusterData = null;
	double diff = 0.0;
	FlowchartDrawing? drawing = null;
	bool isFrame = false;
	List<String> description = <String>[];
	ClassBoxContent? classBox = null;
	List<ErAttribute>? attributes = null;
	RequirementBoxContent? requirementBox = null;
	UsecaseNodeContent? usecase = null;
	FlowchartFont? labelFont = null;
	bool spreadPorts = false;
	List<(FlowchartLabelBox, double, double)>? labels = null;
	List<FlowLabelGroup>? labelGroups = null;

	FlowNode();

	FlowNode._copy(FlowNode other) {
		this.id = other.id;
		this.isGroup = other.isGroup;
		this.label = other.label;
		this.labelType = other.labelType;
		this.parentId = other.parentId;
		this.shape = other.shape;
		this.dir = other.dir;
		this.padding = other.padding;
		this.domId = other.domId;
		this.type = other.type;
		this.classes = other.classes;
		this.centerLabel = other.centerLabel;
		this.cssStyles = other.cssStyles;
		this.cssCompiledStyles = other.cssCompiledStyles;
		this.colorIndex = other.colorIndex;
		this.link = other.link;
		this.isDummy = other.isDummy;
		this.isSubgraph = other.isSubgraph;
		this.containerType = other.containerType;
		this.declared = other.declared;
		this.containerAlgorithm = other.containerAlgorithm;
		this.vertex = other.vertex;
		this.width = other.width;
		this.height = other.height;
		this.x = other.x;
		this.y = other.y;
		this.unplaced = other.unplaced;
		this.geometry = other.geometry;
		this.background = other.background;
		this.backgroundStyles = other.backgroundStyles;
		this.labelBox = other.labelBox;
		this.clusterNode = other.clusterNode;
		this.graph = other.graph;
		this.clusterData = other.clusterData;
		this.diff = other.diff;
		this.drawing = other.drawing;
		this.isFrame = other.isFrame;
		this.description = other.description;
		this.classBox = other.classBox;
		this.attributes = other.attributes;
		this.requirementBox = other.requirementBox;
		this.usecase = other.usecase;
		this.labelFont = other.labelFont;
		this.spreadPorts = other.spreadPorts;
		this.labels = other.labels;
		this.labelGroups = other.labelGroups;
	}

	FlowNode copy() {
		return FlowNode._copy(this);
	}

	static int declaredAt(int place) {
		return (place <= 32767) ? (place.toSigned(16)) : (-1);
	}

	FlowNode clone() {
		return this.copy();
	}
}
