// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class QuadrantBuilder {
	final QuadrantDocument _document = QuadrantDocument();

	QuadrantBuilder(String? title) {
		this._document.diagramTitle = title;
	}

	QuadrantBuilder xAxis(String left, String? right) {
		return this.axis(0, left, right);
	}

	QuadrantBuilder yAxis(String bottom, String? top) {
		return this.axis(1, bottom, top);
	}

	QuadrantBuilder quadrant(int quadrant, String text) {
		if (quadrant < 1) {
			throw ArgumentError("ArgumentOutOfRangeException: quadrant");
		}
		if (quadrant > 4) {
			throw ArgumentError("ArgumentOutOfRangeException: quadrant");
		}
		this._document.statements.add(QuadrantLabel(quadrant, text));
		return this;
	}

	QuadrantBuilder pointStringDoubleDoubleStringArray(String text, double x, double y, List<String?> styles) {
		return this.pointStringStringDoubleDoubleStringArray(text, null, x, y, styles);
	}

	QuadrantBuilder pointStringStringDoubleDoubleStringArray(String text, String? className, double x, double y, List<String?> styles) {
		if (styles == null) {
			throw ArgumentError("ArgumentNullException: styles");
		}
		QuadrantPoint t13502_new = QuadrantPoint(text, QuadrantBuilder.position(x, "x"), QuadrantBuilder.position(y, "y"));
		t13502_new.className = className;
		t13502_new.styles = <String>[...styles.cast<String>()];
		this._document.statements.add(t13502_new);
		return this;
	}

	QuadrantDocument build() {
		return this._document;
	}

	QuadrantBuilder axis(int axis, String start, String? end) {
		QuadrantAxis t13503_new = QuadrantAxis(axis, start);
		t13503_new.arrow = end != null;
		t13503_new.end = end;
		this._document.statements.add(t13503_new);
		return this;
	}

	static String position(double value, String name) {
		if (!((value >= 0.0) && (value <= 1.0))) {
			throw ArgumentError("ArgumentOutOfRangeException");
		}
		return (value == 0.0) ? "0" : ((value == 1.0) ? "1" : DoubleFormat.places(value, 15));
	}
}
