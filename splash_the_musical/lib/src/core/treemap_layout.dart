// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TreemapLayout extends DiagramLayout {
	Map<TreemapNode, String>? _animationIds = null;
	String? title = null;
	double titleX = 0.0;
	double titleHeight = 0.0;
	List<TreemapSectionDrawing> sections = <TreemapSectionDrawing>[];
	List<TreemapLeafDrawing> leaves = <TreemapLeafDrawing>[];
	TreemapBox? titleBox = null;
	List<StyleClass> styleClasses = <StyleClass>[];
	List<CssRule> rules = <CssRule>[];
	TreemapDocument? document = null;

	TreemapLayout(double width, double? height, SvgViewBox viewBox) : super(width, height) {
		this.viewBox = viewBox;
	}

	@override
	List<StyleClass> get classes {
		return this.styleClasses;
	}

	@override
	List<CssRule> get elementRules {
		return this.rules;
	}

	Map<TreemapNode, String> get animationIds {
		return this._animationIds = this._animationIds ?? ((this.document == null) ? (<TreemapNode, String>{}) : TreemapAnimation.ids(this.document!));
	}
}
