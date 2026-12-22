// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class IshikawaText {
	late String className;
	late String anchor;
	late String boxAnchor;
	String? baseline = null;
	double x = 0.0;
	double y = 0.0;
	double lineHeight = 0.0;
	late List<String> lines;
	late List<String> measured;
	late FontSpec font;
	late IshikawaBox box;

	IshikawaText(String ClassName, String Anchor, String BoxAnchor, String? Baseline, double X, double Y, double LineHeight, List<String> Lines, List<String> Measured, FontSpec Font, IshikawaBox Box) {
		this.className = ClassName;
		this.anchor = Anchor;
		this.boxAnchor = BoxAnchor;
		this.baseline = Baseline;
		this.x = X;
		this.y = Y;
		this.lineHeight = LineHeight;
		this.lines = Lines;
		this.measured = Measured;
		this.font = Font;
		this.box = Box;
	}

	IshikawaText._copy(IshikawaText other) {
		this.className = other.className;
		this.anchor = other.anchor;
		this.boxAnchor = other.boxAnchor;
		this.baseline = other.baseline;
		this.x = other.x;
		this.y = other.y;
		this.lineHeight = other.lineHeight;
		this.lines = other.lines;
		this.measured = other.measured;
		this.font = other.font;
		this.box = other.box;
	}

	IshikawaText copy() {
		return IshikawaText._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is IshikawaText && this.className == other.className && this.anchor == other.anchor && this.boxAnchor == other.boxAnchor && this.baseline == other.baseline && (this.x == other.x || (this.x.isNaN && other.x.isNaN)) && (this.y == other.y || (this.y.isNaN && other.y.isNaN)) && (this.lineHeight == other.lineHeight || (this.lineHeight.isNaN && other.lineHeight.isNaN)) && this.lines == other.lines && this.measured == other.measured && this.font == other.font && this.box == other.box;
	}

	@override
	int get hashCode => Object.hash(this.className, this.anchor, this.boxAnchor, this.baseline, this.x, this.y, this.lineHeight, this.lines, this.measured, this.font, this.box);

	String get key {
		return StringJoin.joinStringIEnumerable("", this.lines);
	}
}
