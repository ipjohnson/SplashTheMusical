// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TreemapValueFormat {
	D3Format? _format = null;
	String? _lazy = null;
	int _maxLength = 0;
	D3Format? _lazyFormat = null;

	TreemapValueFormat(D3Format? format, String? lazy, int maxLength) {
		this._format = format;
		this._lazy = lazy;
		this._maxLength = maxLength;
	}

	static TreemapValueFormat for_(MermaidValue? valueFormat, int maxLength) {
		String? text = ((valueFormat == null) || (!TreemapConfig.truthy(valueFormat!))) ? "," : ((valueFormat!.kind == 3) ? valueFormat!.string : null);
		if (text == null) {
			return TreemapValueFormat(D3Format.create(",", maxLength), null, maxLength);
		}
		if (text! == "\$0,0") {
			return TreemapValueFormat(D3Format.create(",", maxLength), "", maxLength);
		}
		if (text!.startsWith(String.fromCharCode(36)) && text!.contains(String.fromCharCode(44))) {
			return TreemapValueFormat(null, ",${TreemapValueFormat.precision(text!)}", maxLength);
		}
		if (text!.startsWith(String.fromCharCode(36))) {
			return TreemapValueFormat(null, text!.substring(1, text!.length), maxLength);
		}
		try {
			return TreemapValueFormat(D3Format.create(text!, maxLength), null, maxLength);
		} catch (t16475_e) {
			if (t16475_e is MermaidFormatException) {
				return TreemapValueFormat(D3Format.create(",", maxLength), null, maxLength);
			} else {
				rethrow;
			}
		}
	}

	String format(double value) {
		if (this._lazy == null) {
			return this._format!.format(value);
		}
		if (this._format != null) {
			return "\$${this._format!.format(value)}";
		}
		if (this._lazyFormat == null) {
			try {
				this._lazyFormat = D3Format.create(this._lazy!, this._maxLength);
			} catch (t16476_e) {
				if (t16476_e is MermaidFormatException) {
					MermaidFormatException e = t16476_e;
					throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, e.message, 0, 0));
				} else {
					rethrow;
				}
			}
		}
		return "\$${this._lazyFormat!.format(value)}";
	}

	static String precision(String text) {
		for (int i = 0; (i + 1) < text.length; i++) {
			if ((text.codeUnitAt(i) == 46) && CharIsAscii.isAsciiDigit(text.codeUnitAt(i + 1))) {
				int end = i + 1;
				while ((end < text.length) && CharIsAscii.isAsciiDigit(text.codeUnitAt(end))) {
					end++;
				}
				return text.substring(i, end);
			}
		}
		return "";
	}
}
