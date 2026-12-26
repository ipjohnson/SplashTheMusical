// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class OpenApiSpec {
	static const int MaxHops = 32;
	late final MermaidValue root;

	OpenApiSpec(MermaidValue root) {
		this.root = root;
	}

	static MermaidValue? get(MermaidValue? mapping, String key) {
		return ((mapping != null) && (mapping!.kind == 5)) ? mapping!.getItem(key) : null;
	}

	static String? text(MermaidValue? value) {
		int t13357_s = 0;
		return (value == null) ? null : (((t13357_s = value!.kind) == 3) ? value!.string : ((t13357_s == 2) ? JsNumber.toString_(value!.number) : ((t13357_s == 1) ? (value!.boolean_ ? "true" : "false") : null)));
	}

	static String? firstLine(MermaidValue? value) {
		String? text = OpenApiSpec.text(value);
		if (text == null) {
			return null;
		}
		Uint16List t13358_a = chars(text!);
		int t13359_p = CharSpan.trimCharSpan(t13358_a, 0, text!.length);
		int t13360_o = t13359_p ~/ 67108864;
		int t13361_n = t13359_p % 67108864;
		Uint16List span_a = t13358_a;
		int span_o = t13360_o;
		int span_n = t13361_n;
		int end = CharSpan.indexOfAnyCharSpanCharChar(span_a, span_o, span_n, 13, 10);
		int t13362_p = CharSpan.trimEndCharSpan(span_a, span_o, (end < 0) ? span_n : end);
		int t13363_o = t13362_p ~/ 67108864;
		int t13364_n = t13362_p % 67108864;
		Uint16List line_a = span_a;
		int line_o = t13363_o;
		int line_n = t13364_n;
		return (line_n == 0) ? null : (String.fromCharCodes(line_a, line_o, line_o + line_n));
	}

	static String? refOf(MermaidValue? value) {
		MermaidValue? reference = null;
		return (((reference = OpenApiSpec.get(value, "\$ref")) != null) && (reference!.kind == 3)) ? reference!.string : null;
	}

	static String? schemaName(MermaidValue? value) {
		String? reference = null;
		return ((((reference = OpenApiSpec.refOf(value)) != null) && reference!.startsWith("#/components/schemas/")) && (reference!.indexOf(String.fromCharCode(47), "#/components/schemas/".length) < 0)) ? OpenApiSpec.unescape(chars(reference!), "#/components/schemas/".length, reference!.length - "#/components/schemas/".length) : null;
	}

	MermaidValue? deref(MermaidValue? value) {
		for (int hop = 0; hop < 32; hop++) {
			String? reference = null;
			if ((reference = OpenApiSpec.refOf(value)) == null) {
				return value;
			}
			value = this.resolve(reference!);
		}
		return null;
	}

	MermaidValue? resolve(String reference) {
		if ((reference.length == 0) || (reference.codeUnitAt(0) != 35)) {
			return null;
		}
		Uint16List pointer_a = chars(reference);
		int pointer_o = 1;
		int pointer_n = reference.length - 1;
		if (pointer_n == 0) {
			return this.root;
		}
		if (pointer_a[pointer_o] != 47) {
			return null;
		}
		MermaidValue? value = this.root;
		int at = 1;
		while (true) {
			int end = SpanIndexOf.indexOfCharSpanChar(pointer_a, pointer_o + at, pointer_n - at, 47);
			String token = OpenApiSpec.unescape(pointer_a, pointer_o + at, (end < 0) ? (pointer_n - at) : end);
			value = OpenApiSpec.step(value!, token);
			if ((value == null) || (end < 0)) {
				return value;
			}
			at += end + 1;
		}
	}

	static MermaidValue? step(MermaidValue value, String token) {
		if (value.kind == 5) {
			return value.getItem(token);
		}
		Int32List index = Int32List(1);
		if ((value.kind == 4) && IntParse.tryParseStringIntOutInt(token, 0, index)) {
			return (index[0] < value.items.length) ? value.items[index[0]] : null;
		}
		return null;
	}

	static String unescape(Uint16List token_a, int token_o, int token_n) {
		if (CharSpan.indexOfAnyCharSpanCharChar(token_a, token_o, token_n, 126, 37) < 0) {
			return String.fromCharCodes(token_a, token_o, token_o + token_n);
		}
		List<int> bytes = <int>[];
		int scratch_n = 4;
		int scratch_o = stack.allocI32(scratch_n);
		Int32List scratch_a = stack.i32;
		final scratch_ma = scratch_a;
		final scratch_mo = scratch_o;
		try {
			for (int i = 0; i < token_n; i++) {
				int c = token_a[token_o + i];
				if ((((c == 37) && ((i + 2) < token_n)) && OpenApiSpec.isHex(token_a[token_o + (i + 1)])) && OpenApiSpec.isHex(token_a[token_o + (i + 2)])) {
					bytes.add(((OpenApiSpec.hex(token_a[token_o + (i + 1)]) << 4) | OpenApiSpec.hex(token_a[token_o + (i + 2)])) & 0xFF);
					i += 2;
					continue;
				}
				int t13369_p = 0;
				if (((c == 126) && ((i + 1) < token_n)) && (((t13369_p = token_a[token_o + (i + 1)]) == 48) || (t13369_p == 49))) {
					bytes.add((token_a[token_o + (i + 1)] == 48) ? 126 : 47);
					i++;
					continue;
				}
				int t13370_s = (CharSurrogate.isHighSurrogate(c) && ((i + 1) < token_n)) ? 2 : 1;
				int written = Utf8Encoding.uTF8.getBytesCharSpanByteSpan(token_a, token_o + i, t13370_s, scratch_a, scratch_o, scratch_n);
				for (int b = 0; b < written; b++) {
					bytes.add(scratch_a[scratch_o + b]);
				}
				if (written == 4) {
					i++;
				}
			}
			Int32List t13371_a = Int32List.fromList(<int>[...bytes]);
			return Utf8Encoding.uTF8.getStringByteSpan(t13371_a, 0, t13371_a.length);
		} finally {
			stack.freeI32(scratch_ma, scratch_mo);
		}
	}

	static bool isHex(int c) {
		return CharIsAscii.isAsciiHexDigit(c);
	}

	static int hex(int c) {
		return (c <= 57) ? (c - 48) : (((c | 32) - 97) + 10);
	}
}
