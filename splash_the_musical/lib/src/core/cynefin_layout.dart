// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class CynefinLayout extends DiagramLayout {
	double padding = 0.0;
	String? accessibilityTitle = null;
	String? accessibilityDescription = null;
	List<CynefinRect> quadrants = <CynefinRect>[];
	List<CynefinCurve> boundaries = <CynefinCurve>[];
	CynefinCurve cliff = CynefinCurve();
	CynefinEllipse confusion = CynefinEllipse();
	List<CynefinText> domainLabels = <CynefinText>[];
	List<CynefinText> subtitles = <CynefinText>[];
	List<CynefinItemDrawing> items = <CynefinItemDrawing>[];
	List<CynefinArrow> arrows = <CynefinArrow>[];
	String markerId = "";
	CynefinText? title = null;
	double domainFontSize = 0.0;
	double itemFontSize = 0.0;
	double labelFontSize = 0.0;
	double titleFontSize = 0.0;
	String fontFamily = "";
	Map<String, ShapeBounds> domainExtents = <String, ShapeBounds>{};

	CynefinLayout(double width, double? height, SvgViewBox viewBox) : super(width, height) {
		this.viewBox = viewBox;
	}
}
