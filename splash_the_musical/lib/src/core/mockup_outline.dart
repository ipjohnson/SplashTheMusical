// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupOutline implements ISvgValue {
	late MockupRoundedBox outer;
	MockupRoundedBox? inner = null;

	MockupOutline.ofMockupRoundedBoxNullableMockupRoundedBox(MockupRoundedBox Outer, MockupRoundedBox? Inner) {
		this.outer = Outer;
		this.inner = Inner;
	}

	MockupOutline();

	MockupOutline._copy(MockupOutline other) {
		this.outer = other.outer;
		this.inner = other.inner;
	}

	MockupOutline copy() {
		return MockupOutline._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MockupOutline && this.outer == other.outer && this.inner == other.inner;
	}

	@override
	int get hashCode => Object.hash(this.outer, this.inner);

	bool tryFormat(Uint16List destination_a, int destination_o, int destination_n, Int32List written) {
		SvgText text = SvgText.ofCharSpan(destination_a, destination_o, destination_n);
		MockupOutline.append(text, this.outer);
		MockupRoundedBox? t20043_p;
		if (((t20043_p = this.inner) != null) && (t20043_p!.isEmpty == false)) {
			text.appendCharSpan(chars(" "), 0, 1);
			MockupOutline.append(text, t20043_p!);
		}
		written[0] = text.length;
		return !text.overflowed;
	}

	static void append(SvgText text, MockupRoundedBox box) {
		double x = box.x;
		double y = box.y;
		double width = box.width;
		double height = box.height;
		(double, double) t20045_t = box.corners.radius(0);
		double topLeftX = t20045_t.$1;
		double topLeftY = t20045_t.$2;
		(double, double) t20046_t = box.corners.radius(1);
		double topRightX = t20046_t.$1;
		double topRightY = t20046_t.$2;
		(double, double) t20047_t = box.corners.radius(2);
		double bottomRightX = t20047_t.$1;
		double bottomRightY = t20047_t.$2;
		(double, double) t20048_t = box.corners.radius(3);
		double bottomLeftX = t20048_t.$1;
		double bottomLeftY = t20048_t.$2;
		MockupOutline.pointSvgTextStringDoubleNullableDouble(text, "M", x + topLeftX, y);
		MockupOutline.pointSvgTextStringDoubleNullableDouble(text, " H", (x + width) - topRightX, null);
		MockupOutline.arc(text, topRightX, topRightY, x + width, y + topRightY);
		MockupOutline.pointSvgTextStringDoubleNullableDouble(text, " V", (y + height) - bottomRightY, null);
		MockupOutline.arc(text, bottomRightX, bottomRightY, (x + width) - bottomRightX, y + height);
		MockupOutline.pointSvgTextStringDoubleNullableDouble(text, " H", x + bottomLeftX, null);
		MockupOutline.arc(text, bottomLeftX, bottomLeftY, x, (y + height) - bottomLeftY);
		MockupOutline.pointSvgTextStringDoubleNullableDouble(text, " V", y + topLeftY, null);
		MockupOutline.arc(text, topLeftX, topLeftY, x + topLeftX, y);
		text.appendCharSpan(chars(" Z"), 0, 2);
	}

	static void pointSvgTextStringDoubleNullableDouble(SvgText text, String command, double first, double? second) {
		text.appendCharSpan(chars(command), 0, command.length);
		text.appendDouble(first);
		if (second != null) {
			text.appendCharSpan(chars(" "), 0, 1);
			text.appendDouble(second!);
		}
	}

	static void arc(SvgText text, double rx, double ry, double x, double y) {
		if (rx <= 0.0) {
			return;
		}
		text.appendCharSpan(chars(" A"), 0, 2);
		text.appendDouble(rx);
		text.appendCharSpan(chars(" "), 0, 1);
		text.appendDouble(ry);
		text.appendCharSpan(chars(" 0 0 1 "), 0, 7);
		text.appendDouble(x);
		text.appendCharSpan(chars(" "), 0, 1);
		text.appendDouble(y);
	}
}
