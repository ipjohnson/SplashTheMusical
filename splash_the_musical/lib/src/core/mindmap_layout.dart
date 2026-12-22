// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MindmapLayout extends DiagramLayout {
	late List<CssRule> _elementRules;
	FlowchartDrawing? root = null;
	late final FlowchartStyle style;

	MindmapLayout(double width, double? height, FlowchartDrawing? root, FlowchartStyle style) : super(width, height) {
		this.root = root;
		this.style = style;
		this._elementRules = (root == null) ? (<CssRule>[]) : FlowchartStyles.elementRules(root!);
	}

	@override
	List<CssRule> get elementRules {
		return this._elementRules;
	}

	List<FlowchartBox> boxes() {
		return (this.root == null) ? (<FlowchartBox>[]) : FlowchartLayout.boxesOf(this.root!, true);
	}
}
