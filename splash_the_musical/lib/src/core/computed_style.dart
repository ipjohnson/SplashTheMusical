// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ComputedStyle {
	static final ComputedStyle initial = ComputedStyle();
	Paint fill = Paint.black;
	Paint stroke = Paint.none;
	double fillOpacity = 1.0;
	double strokeOpacity = 1.0;
	Float64List? dashes = null;
	String? dashText = null;
	double dashOffset = 0.0;
	double fontSize = 16.0;
	double fontWeight = 400.0;
	Rgba color = Rgba.black;
	String writtenFill = "#000000";
	String writtenFillOpacity = "1";
	String writtenStroke = "none";
	String writtenStrokeOpacity = "1";
	String writtenDashes = "none";
	String writtenFontSize = "16";
	String writtenFontWeight = "400";
	String? writtenStrokeWidth = "1";
	String? writtenLinecap = "butt";
	String? writtenLinejoin = "miter";
	String? writtenMiterlimit = "4";
	String? writtenFillRule = "nonzero";
	String? writtenTextAnchor = "start";
	String? writtenVisibility = "visible";

	String? written(int property) {
		return (property == 0) ? this.writtenFill : ((property == 1) ? this.writtenFillOpacity : ((property == 2) ? this.writtenStroke : ((property == 3) ? this.writtenStrokeOpacity : ((property == 5) ? this.writtenDashes : ((property == 13) ? this.writtenFontSize : ((property == 14) ? this.writtenFontWeight : ((property == 4) ? this.writtenStrokeWidth : ((property == 7) ? this.writtenLinecap : ((property == 8) ? this.writtenLinejoin : ((property == 9) ? this.writtenMiterlimit : ((property == 10) ? this.writtenFillRule : ((property == 16) ? this.writtenTextAnchor : ((property == 19) ? this.writtenVisibility : (throw ArgumentError("ArgumentOutOfRangeException: property")))))))))))))));
	}

	void setWritten(int property, String? value) {
		if (property == 4) {
			this.writtenStrokeWidth = value;
		} else if (property == 7) {
			this.writtenLinecap = value;
		} else if (property == 8) {
			this.writtenLinejoin = value;
		} else if (property == 9) {
			this.writtenMiterlimit = value;
		} else if (property == 10) {
			this.writtenFillRule = value;
		} else if (property == 16) {
			this.writtenTextAnchor = value;
		} else if (property == 19) {
			this.writtenVisibility = value;
		} else {
			throw ArgumentError("ArgumentOutOfRangeException: property");
		}
	}

	void copyFrom(ComputedStyle style) {
		this.writtenStrokeWidth = style.writtenStrokeWidth;
		this.writtenLinecap = style.writtenLinecap;
		this.writtenLinejoin = style.writtenLinejoin;
		this.writtenMiterlimit = style.writtenMiterlimit;
		this.writtenFillRule = style.writtenFillRule;
		this.writtenTextAnchor = style.writtenTextAnchor;
		this.writtenVisibility = style.writtenVisibility;
		this.fill = style.fill;
		this.stroke = style.stroke;
		this.fillOpacity = style.fillOpacity;
		this.strokeOpacity = style.strokeOpacity;
		this.dashes = style.dashes;
		this.dashText = style.dashText;
		this.dashOffset = style.dashOffset;
		this.fontSize = style.fontSize;
		this.fontWeight = style.fontWeight;
		this.color = style.color;
		this.writtenFill = style.writtenFill;
		this.writtenFillOpacity = style.writtenFillOpacity;
		this.writtenStroke = style.writtenStroke;
		this.writtenStrokeOpacity = style.writtenStrokeOpacity;
		this.writtenDashes = style.writtenDashes;
		this.writtenFontSize = style.writtenFontSize;
		this.writtenFontWeight = style.writtenFontWeight;
	}
}
