// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SvgOutput {
	static final SvgOutput stylesheet = SvgOutput(false);
	static final SvgOutput attributes = SvgOutput(true);
	String _fontFamily = "Liberation Sans";
	bool presentationAttributes = false;

	SvgOutput(bool presentationAttributes) {
		this.presentationAttributes = presentationAttributes;
	}

	SvgOutput._copy(SvgOutput other) {
		this._fontFamily = other._fontFamily;
		this.presentationAttributes = other.presentationAttributes;
	}

	SvgOutput copy() {
		return SvgOutput._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is SvgOutput && this._fontFamily == other._fontFamily && this.presentationAttributes == other.presentationAttributes;
	}

	@override
	int get hashCode => Object.hash(this._fontFamily, this.presentationAttributes);

	String get fontFamily {
		return this._fontFamily;
	}

	set fontFamily(String value) {
		if (value == null) {
			throw ArgumentError("ArgumentNullException: value");
		}
		if (!SvgOutput.isFamilyName(value)) {
			throw ArgumentError("ArgumentException");
		}
		this._fontFamily = value;
	}

	String toString() {
		return this.presentationAttributes ? "Attributes" : "Stylesheet";
	}

	static bool isFamilyName(String value) {
		int t21609_p;
		if ((((t21609_p = value.length) == 0) || (t21609_p > 128)) || (StringTrim.trimString(value).length != value.length)) {
			return false;
		}
		String t21610_l = value;
		int t21611_n = t21610_l.length;
		for (int t21612_i = 0; t21612_i < t21611_n; t21612_i++) {
			int c = t21610_l.codeUnitAt(t21612_i);
			{
				if ((!CharCategory.isLetterOrDigit(c)) && (!((((c == 32) || (c == 45)) || (c == 95)) || (c == 46)))) {
					return false;
				}
			}
		}
		return true;
	}
}
