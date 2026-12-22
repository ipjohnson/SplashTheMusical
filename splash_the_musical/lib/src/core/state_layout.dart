// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class StateLayout extends DiagramLayout {
	late List<StyleClass> _classes;
	late List<CssRule> _elementRules;
	late final FlowchartDrawing root;
	FlowchartTitle? title = null;
	late final FlowchartStyle style;
	late final List<DagreInput> dagreInputs;

	StateLayout(double width, double? height, SvgViewBox viewBox, FlowchartDrawing root, FlowchartTitle? title, FlowchartStyle style, List<DagreInput> dagreInputs, List<StyleClass> classes) : super(width, height) {
		this.viewBox = viewBox;
		this.root = root;
		this.title = title;
		this.style = style;
		this.dagreInputs = dagreInputs;
		this._classes = classes;
		this._elementRules = FlowchartStyles.elementRules(root);
	}

	@override
	List<StyleClass> get classes {
		return this._classes;
	}

	@override
	List<CssRule> get elementRules {
		return this._elementRules;
	}

	List<FlowchartBox> boxes() {
		return FlowchartLayout.boxesOf(this.root, true);
	}
}
