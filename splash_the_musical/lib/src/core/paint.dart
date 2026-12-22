// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class Paint {
	late String text;
	double alpha = 0.0;
	static final Paint none = Paint.ofStringDouble("none", 1.0);
	static final Paint black = Paint.ofStringDouble("#000000", 1.0);

	Paint.ofStringDouble(String Text, double Alpha) {
		this.text = Text;
		this.alpha = Alpha;
	}

	Paint();

	Paint._copy(Paint other) {
		this.text = other.text;
		this.alpha = other.alpha;
	}

	Paint copy() {
		return Paint._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is Paint && this.text == other.text && (this.alpha == other.alpha || (this.alpha.isNaN && other.alpha.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.text, this.alpha);

	static Paint parse(String value, Rgba color) {
		String text = StringTrim.trimString(value);
		if (StringIgnoreCase.equalsIgnoreCase(text, "none")) {
			return Paint.none;
		}
		if (text.startsWith("url(")) {
			return Paint.ofStringDouble(text, 1.0);
		}
		List<Rgba?> parsed = List<Rgba?>.filled(1, null);
		Rgba? rgba = StringIgnoreCase.equalsIgnoreCase(text, "currentcolor") ? color : (Rgba.tryParse(text, parsed) ? parsed[0]! : null);
		return (rgba != null) ? (Paint.ofStringDouble(rgba!.hex(), MathClamp.clampDoubleDoubleDouble(rgba!.a, 0.0, 1.0))) : (Paint.ofStringDouble(text, 1.0));
	}
}
