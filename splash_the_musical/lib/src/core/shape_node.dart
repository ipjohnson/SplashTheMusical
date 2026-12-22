// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ShapeNode {
	late IShapeLabelMeasurer label;
	int look = 0;
	double? padding = null;
	double? width = null;
	double? height = null;
	double? labelPaddingX = null;
	double? labelPaddingY = null;
	double? radius = null;
	String? domId = null;
	String? type = null;
	String direction = "TB";
	double? themeRadius = null;
	ShapeColors colors = ShapeColors();
	bool centerLabel = false;
	bool htmlLabels = true;
	bool flowchartHtmlLabels = false;
	bool hasLabel = false;
	double? assetWidth = null;
	double? assetHeight = null;
	String? labelPosition = null;
	String? constraint = null;
	double imageNaturalWidth = 0.0;
	double imageNaturalHeight = 0.0;
	double? wrappingWidth = null;
	String? containerType = null;

	bool get isNeo {
		return this.look == 1;
	}

	bool get isHandDrawn {
		return this.look == 2;
	}
}
