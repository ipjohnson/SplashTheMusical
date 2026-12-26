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
		int t22555_p;
		if ((((t22555_p = value.length) == 0) || (t22555_p > 128)) || (StringTrim.trimString(value).length != value.length)) {
			return false;
		}
		String t22556_l = value;
		int t22557_n = t22556_l.length;
		for (int t22558_i = 0; t22558_i < t22557_n; t22558_i++) {
			int c = t22556_l.codeUnitAt(t22558_i);
			{
				if ((!CharCategory.isLetterOrDigit(c)) && (!((((c == 32) || (c == 45)) || (c == 95)) || (c == 46)))) {
					return false;
				}
			}
		}
		return true;
	}
}
