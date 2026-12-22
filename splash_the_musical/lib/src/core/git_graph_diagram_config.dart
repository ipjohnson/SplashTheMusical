// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GitGraphDiagramConfig {
	double? useWidth = null;
	bool? useMaxWidth = true;
	String? theme = null;
	String? look = null;
	String? layout = null;
	double? titleTopMargin = 25.0;
	double? diagramPadding = 8.0;
	NodeLabel nodeLabel = NodeLabel();
	String? mainBranchName = "main";
	double? mainBranchOrder = 0.0;
	bool? showCommitLabel = true;
	bool? showBranches = true;
	bool? rotateCommitLabel = true;
	bool? parallelCommits = false;
	bool? arrowMarkerAbsolute = false;

	MermaidValue toValue() {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "useWidth", this.useWidth);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "useMaxWidth", this.useMaxWidth);
		ConfigValues.addOrderedDictionaryStringString(entries, "theme", this.theme);
		ConfigValues.addOrderedDictionaryStringString(entries, "look", this.look);
		ConfigValues.addOrderedDictionaryStringString(entries, "layout", this.layout);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "titleTopMargin", this.titleTopMargin);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "diagramPadding", this.diagramPadding);
		ConfigValues.addObject(entries, "nodeLabel", this.nodeLabel.toValue());
		ConfigValues.addOrderedDictionaryStringString(entries, "mainBranchName", this.mainBranchName);
		ConfigValues.addOrderedDictionaryStringNullableDouble(entries, "mainBranchOrder", this.mainBranchOrder);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "showCommitLabel", this.showCommitLabel);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "showBranches", this.showBranches);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "rotateCommitLabel", this.rotateCommitLabel);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "parallelCommits", this.parallelCommits);
		ConfigValues.addOrderedDictionaryStringNullableBool(entries, "arrowMarkerAbsolute", this.arrowMarkerAbsolute);
		return MermaidValue.fromEntries(entries);
	}

	static GitGraphDiagramConfig fromValue(MermaidValue? value) {
		MermaidValue mapping = value ?? MermaidValue.null_;
		GitGraphDiagramConfig t5995_new = GitGraphDiagramConfig();
		t5995_new.useWidth = ConfigValues.readNumber(mapping.getItem("useWidth"));
		t5995_new.useMaxWidth = ConfigValues.readBoolean(mapping.getItem("useMaxWidth"));
		t5995_new.theme = ConfigValues.readString(mapping.getItem("theme"));
		t5995_new.look = ConfigValues.readString(mapping.getItem("look"));
		t5995_new.layout = ConfigValues.readString(mapping.getItem("layout"));
		t5995_new.titleTopMargin = ConfigValues.readNumber(mapping.getItem("titleTopMargin"));
		t5995_new.diagramPadding = ConfigValues.readNumber(mapping.getItem("diagramPadding"));
		t5995_new.nodeLabel = NodeLabel.fromValue(mapping.getItem("nodeLabel"));
		t5995_new.mainBranchName = ConfigValues.readString(mapping.getItem("mainBranchName"));
		t5995_new.mainBranchOrder = ConfigValues.readNumber(mapping.getItem("mainBranchOrder"));
		t5995_new.showCommitLabel = ConfigValues.readBoolean(mapping.getItem("showCommitLabel"));
		t5995_new.showBranches = ConfigValues.readBoolean(mapping.getItem("showBranches"));
		t5995_new.rotateCommitLabel = ConfigValues.readBoolean(mapping.getItem("rotateCommitLabel"));
		t5995_new.parallelCommits = ConfigValues.readBoolean(mapping.getItem("parallelCommits"));
		t5995_new.arrowMarkerAbsolute = ConfigValues.readBoolean(mapping.getItem("arrowMarkerAbsolute"));
		return t5995_new;
	}
}
