// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class D3FormatSpecifier {
	int fill = 0;
	int align = 0;
	int sign = 0;
	int symbol = 0;
	bool zero = false;
	double width = 0.0;
	bool comma = false;
	double? precision = null;
	bool trim = false;
	int type = 0;

	D3FormatSpecifier.ofCharCharCharCharBoolDoubleBoolNullableDoubleBoolChar(int Fill, int Align, int Sign, int Symbol, bool Zero, double Width, bool Comma, double? Precision, bool Trim, int Type) {
		this.fill = Fill;
		this.align = Align;
		this.sign = Sign;
		this.symbol = Symbol;
		this.zero = Zero;
		this.width = Width;
		this.comma = Comma;
		this.precision = Precision;
		this.trim = Trim;
		this.type = Type;
	}

	D3FormatSpecifier();

	D3FormatSpecifier._copy(D3FormatSpecifier other) {
		this.fill = other.fill;
		this.align = other.align;
		this.sign = other.sign;
		this.symbol = other.symbol;
		this.zero = other.zero;
		this.width = other.width;
		this.comma = other.comma;
		this.precision = other.precision;
		this.trim = other.trim;
		this.type = other.type;
	}

	D3FormatSpecifier copy() {
		return D3FormatSpecifier._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is D3FormatSpecifier && this.fill == other.fill && this.align == other.align && this.sign == other.sign && this.symbol == other.symbol && this.zero == other.zero && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && this.comma == other.comma && (this.precision == other.precision || ((this.precision?.isNaN ?? false) && (other.precision?.isNaN ?? false))) && this.trim == other.trim && this.type == other.type;
	}

	@override
	int get hashCode => Object.hash(this.fill, this.align, this.sign, this.symbol, this.zero, this.width, this.comma, this.precision, this.trim, this.type);

	static D3FormatSpecifier? parse(String s) {
		int i = 0;
		int fill = 32;
		int align = 62;
		int sign = 45;
		int symbol = 0;
		int type = 0;
		if (((s.length >= 2) && D3FormatSpecifier.isAlign(s.codeUnitAt(1))) && (!D3FormatSpecifier.isLineTerminator(s.codeUnitAt(0)))) {
			int t16226_d = s.codeUnitAt(0);
			int t16227_d = s.codeUnitAt(1);
			fill = t16226_d;
			align = t16227_d;
			i = 2;
		} else if ((s.length >= 1) && D3FormatSpecifier.isAlign(s.codeUnitAt(0))) {
			int t16228_d = s.codeUnitAt(0);
			align = t16228_d;
			i = 1;
		}
		int t16229_p = 0;
		if ((i < s.length) && (((((t16229_p = s.codeUnitAt(i)) == 43) || (t16229_p == 45)) || (t16229_p == 40)) || (t16229_p == 32))) {
			sign = s.codeUnitAt(i++);
		}
		int t16230_p = 0;
		if ((i < s.length) && (((t16230_p = s.codeUnitAt(i)) == 36) || (t16230_p == 35))) {
			symbol = s.codeUnitAt(i++);
		}
		bool zero = (i < s.length) && (s.codeUnitAt(i) == 48);
		if (zero) {
			i++;
		}
		double width = double.nan;
		int start = i;
		while ((i < s.length) && CharIsAscii.isAsciiDigit(s.codeUnitAt(i))) {
			i++;
		}
		if (i > start) {
			int t16231_b = i - start;
			width = doubleParse(s.substring(start, start + t16231_b), 0);
		}
		bool comma = (i < s.length) && (s.codeUnitAt(i) == 44);
		if (comma) {
			i++;
		}
		double? precision = null;
		if ((((i + 1) < s.length) && (s.codeUnitAt(i) == 46)) && CharIsAscii.isAsciiDigit(s.codeUnitAt(i + 1))) {
			start = ++i;
			while ((i < s.length) && CharIsAscii.isAsciiDigit(s.codeUnitAt(i))) {
				i++;
			}
			int t16232_b = i - start;
			precision = doubleParse(s.substring(start, start + t16232_b), 0);
		}
		bool trim = (i < s.length) && (s.codeUnitAt(i) == 126);
		if (trim) {
			i++;
		}
		if ((i < s.length) && (CharIsAscii.isAsciiLetter(s.codeUnitAt(i)) || (s.codeUnitAt(i) == 37))) {
			type = s.codeUnitAt(i++);
		}
		return (i == s.length) ? (D3FormatSpecifier.ofCharCharCharCharBoolDoubleBoolNullableDoubleBoolChar(fill, align, sign, symbol, zero, width, comma, precision, trim, type)) : null;
	}

	static bool isAlign(int c) {
		return (((c == 60) || (c == 62)) || (c == 61)) || (c == 94);
	}

	static bool isLineTerminator(int c) {
		return (((c == 10) || (c == 13)) || (c == 8232)) || (c == 8233);
	}
}
