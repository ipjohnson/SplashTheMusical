// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RoughPathData implements ISvgValue {
	late RoughOpSet drawing;
	late LayoutCheck check;
	late RoughStrokeBudget budget;
	static const int CharsPerOp = 64;

	RoughPathData.ofRoughOpSetLayoutCheckRoughStrokeBudget(RoughOpSet drawing, LayoutCheck check, RoughStrokeBudget budget) {
		this.drawing = drawing;
		this.check = check;
		this.budget = budget;
	}

	RoughPathData();

	RoughPathData._copy(RoughPathData other) {
		this.drawing = other.drawing;
		this.check = other.check;
		this.budget = other.budget;
	}

	RoughPathData copy() {
		return RoughPathData._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is RoughPathData && this.drawing == other.drawing && this.check == other.check && this.budget == other.budget;
	}

	@override
	int get hashCode => Object.hash(this.drawing, this.check, this.budget);

	bool tryFormat(Uint16List destination_a, int destination_o, int destination_n, Int32List written) {
		SvgText text = SvgText.ofCharSpan(destination_a, destination_o, destination_n);
		List<RoughOp> t21131_l = this.drawing.ops;
		int t21132_n = t21131_l.length;
		for (int t21133_i = 0; t21133_i < t21132_n; t21133_i++) {
			RoughOp item = t21131_l[t21133_i];
			{
				this.check.tick();
				this.budget.path(text.length);
				if (text.overflowed) {
					break;
				}
				int t21134_s = item.kind;
				if (t21134_s == 0) {
					text.appendCharSpan(chars("M"), 0, 1);
					text.appendDouble(item.x);
					text.appendCharSpan(chars(" "), 0, 1);
					text.appendDouble(item.y);
					text.appendCharSpan(chars(" "), 0, 1);
				} else if (t21134_s == 1) {
					text.appendCharSpan(chars("C"), 0, 1);
					text.appendDouble(item.x1);
					text.appendCharSpan(chars(" "), 0, 1);
					text.appendDouble(item.y1);
					text.appendCharSpan(chars(", "), 0, 2);
					text.appendDouble(item.x2);
					text.appendCharSpan(chars(" "), 0, 1);
					text.appendDouble(item.y2);
					text.appendCharSpan(chars(", "), 0, 2);
					text.appendDouble(item.x);
					text.appendCharSpan(chars(" "), 0, 1);
					text.appendDouble(item.y);
					text.appendCharSpan(chars(" "), 0, 1);
				} else if (t21134_s == 2) {
					text.appendCharSpan(chars("L"), 0, 1);
					text.appendDouble(item.x);
					text.appendCharSpan(chars(" "), 0, 1);
					text.appendDouble(item.y);
					text.appendCharSpan(chars(" "), 0, 1);
				}
			}
		}
		text.trimEnd(32);
		written[0] = text.length;
		return !text.overflowed;
	}
}
