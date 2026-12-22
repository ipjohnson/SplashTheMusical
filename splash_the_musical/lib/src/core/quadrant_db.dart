// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class QuadrantDb {
	static const String Arrow = " \u27f6 ";
	String title = "";
	final List<String?> quadrants = <String?>["", "", "", ""];
	String xAxisLeft = "";
	String xAxisRight = "";
	String yAxisBottom = "";
	String yAxisTop = "";
	final List<QuadrantDbPoint> points = <QuadrantDbPoint>[];
	final Map<String, QuadrantStyles> classes = <String, QuadrantStyles>{};
	static final SearchValues HexDigits = SearchValues(chars("0123456789abcdefABCDEF"), 0, 22);

	QuadrantDb() {
	}

	static QuadrantDb from(QuadrantDocument document) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		QuadrantDb db = QuadrantDb();
		db.title = document.diagramTitle ?? "";
		List<QuadrantStatement> t13504_l = document.statements;
		int t13505_n = t13504_l.length;
		for (int t13506_i = 0; t13506_i < t13505_n; t13506_i++) {
			QuadrantStatement statement = t13504_l[t13506_i];
			{
				QuadrantAxis? axis = null;
				QuadrantLabel? label = null;
				QuadrantPoint? point = null;
				QuadrantClassDef? classDef = null;
				QuadrantStatement t13507_s = statement;
				int t13513_p;
				if ((axis = t13507_s is QuadrantAxis ? t13507_s as QuadrantAxis : null) != null) {
					String t13512_c;
					if ((axis!.end == null) && axis!.arrow) {
						int t13511_p = StateLexer.trim(chars("${axis!.start} \u27f6 "), 0, "${axis!.start} \u27f6 ".length);
						Uint16List t13508_a = chars("${axis!.start} \u27f6 ");
						int t13509_o = t13511_p ~/ 67108864;
						int t13510_n = t13511_p % 67108864;
						t13512_c = String.fromCharCodes(t13508_a, t13509_o, t13509_o + t13510_n);
					} else {
						t13512_c = axis!.start;
					}
					String start = t13512_c;
					if (axis!.axis == 0) {
						db.xAxisLeft = start;
						db.xAxisRight = axis!.end ?? db.xAxisRight;
					} else {
						db.yAxisBottom = start;
						db.yAxisTop = axis!.end ?? db.yAxisTop;
					}
				} else if (((label = t13507_s is QuadrantLabel ? t13507_s as QuadrantLabel : null) != null) && (((t13513_p = label!.quadrant) >= 1) && (t13513_p <= 4))) {
					db.quadrants[label!.quadrant - 1] = label!.text;
				} else if ((point = t13507_s is QuadrantPoint ? t13507_s as QuadrantPoint : null) != null) {
					db.points.insert(0, QuadrantDbPoint(point!.text, point!.className ?? "", point!.x, point!.y, QuadrantDb.parseStyles(point!.styles)));
				} else if ((classDef = t13507_s is QuadrantClassDef ? t13507_s as QuadrantClassDef : null) != null) {
					db.classes[classDef!.name] = QuadrantDb.parseStyles(classDef!.styles);
				}
			}
		}
		return db;
	}

	static QuadrantStyles parseStyles(List<String> styles) {
		QuadrantStyles parsed = QuadrantStyles(null, null, null, null);
		List<String> t13514_l = styles;
		int t13515_n = t13514_l.length;
		for (int t13516_i = 0; t13516_i < t13515_n; t13516_i++) {
			String style = t13514_l[t13516_i];
			{
				List<Uint16List?> value_a = List<Uint16List?>.filled(1, null);
				Int32List value_o = Int32List(1);
				Int32List value_n = Int32List(1);
				int key_p = QuadrantDb.split(chars(style), 0, style.length, value_a, value_o, value_n);
				Uint16List key_a = chars(style);
				int key_o = key_p ~/ 67108864;
				int key_n = key_p % 67108864;
				if (CharSpan.isText(key_a, key_o, key_n, "radius")) {
					QuadrantStyles t13517_new = parsed.copy();
					t13517_new.radius = doubleParseSpan(value_a[0]!, value_o[0], value_n[0], 0);
					parsed = t13517_new;
				} else if (CharSpan.isText(key_a, key_o, key_n, "color")) {
					QuadrantStyles t13518_new = parsed.copy();
					t13518_new.color = String.fromCharCodes(value_a[0]!, value_o[0], value_o[0] + value_n[0]);
					parsed = t13518_new;
				} else if (CharSpan.isText(key_a, key_o, key_n, "stroke-color")) {
					QuadrantStyles t13519_new = parsed.copy();
					t13519_new.strokeColor = String.fromCharCodes(value_a[0]!, value_o[0], value_o[0] + value_n[0]);
					parsed = t13519_new;
				} else if (CharSpan.isText(key_a, key_o, key_n, "stroke-width")) {
					QuadrantStyles t13520_new = parsed.copy();
					t13520_new.strokeWidth = String.fromCharCodes(value_a[0]!, value_o[0], value_o[0] + value_n[0]);
					parsed = t13520_new;
				}
			}
		}
		return parsed;
	}

	static String? styleError(Uint16List style_a, int style_o, int style_n) {
		List<Uint16List?> value_a = List<Uint16List?>.filled(1, null);
		Int32List value_o = Int32List(1);
		Int32List value_n = Int32List(1);
		int key_p = QuadrantDb.split(style_a, style_o, style_n, value_a, value_o, value_n);
		Uint16List key_a = style_a;
		int key_o = key_p ~/ 67108864;
		int key_n = key_p % 67108864;
		int t13524_p = StateLexer.trim(style_a, style_o, style_n);
		Uint16List t13521_a = style_a;
		int t13522_o = t13524_p ~/ 67108864;
		int t13523_n = t13524_p % 67108864;
		bool hasValue = CharSpan.containsCharSpanChar(t13521_a, t13522_o, t13523_n, 58);
		return CharSpan.isText(key_a, key_o, key_n, "radius") ? ((hasValue && QuadrantDb.isDigits(value_a[0]!, value_o[0], value_n[0])) ? null : QuadrantDb.invalid(key_a, key_o, key_n, value_a[0]!, value_o[0], value_n[0], hasValue, "number")) : ((CharSpan.isText(key_a, key_o, key_n, "color") || CharSpan.isText(key_a, key_o, key_n, "stroke-color")) ? ((hasValue && QuadrantDb.isHexCode(value_a[0]!, value_o[0], value_n[0])) ? null : QuadrantDb.invalid(key_a, key_o, key_n, value_a[0]!, value_o[0], value_n[0], hasValue, "hex code")) : (CharSpan.isText(key_a, key_o, key_n, "stroke-width") ? (((hasValue && CharSpan.endsWithCharSpanCharSpan(value_a[0]!, value_o[0], value_n[0], chars("px"), 0, 2)) && QuadrantDb.isDigits(value_a[0]!, value_o[0], value_n[0] - 2)) ? null : QuadrantDb.invalid(key_a, key_o, key_n, value_a[0]!, value_o[0], value_n[0], hasValue, "number of pixels (eg. 10px)")) : "style named ${String.fromCharCodes(key_a, key_o, key_o + key_n)} is not supported."));
	}

	static int split(Uint16List style_a, int style_o, int style_n, List<Uint16List?> value_a, Int32List value_o, Int32List value_n) {
		int text_p = StateLexer.trim(style_a, style_o, style_n);
		Uint16List text_a = style_a;
		int text_o = text_p ~/ 67108864;
		int text_n = text_p % 67108864;
		int colon = SpanIndexOf.indexOfCharSpanChar(text_a, text_o, text_n, 58);
		if (colon < 0) {
			int t13525_o = 0;
			int t13526_n = 0;
			value_a[0] = Uint16List.fromList([]);
			value_o[0] = t13525_o;
			value_n[0] = t13526_n;
			return text_o * 67108864 + text_n;
		}
		int rest_p = StateLexer.trimStart(text_a, text_o + (colon + 1), text_n - (colon + 1));
		Uint16List rest_a = text_a;
		int rest_o = rest_p ~/ 67108864;
		int rest_n = rest_p % 67108864;
		int next = SpanIndexOf.indexOfCharSpanChar(rest_a, rest_o, rest_n, 58);
		Uint16List t13531_a;
		int t13532_o;
		int t13533_n;
		if (next < 0) {
			t13531_a = rest_a;
			t13532_o = rest_o;
			t13533_n = rest_n;
		} else {
			int t13530_p = StateLexer.trimEnd(rest_a, rest_o, next);
			Uint16List t13527_a = rest_a;
			int t13528_o = t13530_p ~/ 67108864;
			int t13529_n = t13530_p % 67108864;
			t13531_a = t13527_a;
			t13532_o = t13528_o;
			t13533_n = t13529_n;
		}
		int t13534_o = t13532_o;
		int t13535_n = t13533_n;
		value_a[0] = t13531_a;
		value_o[0] = t13534_o;
		value_n[0] = t13535_n;
		return StateLexer.trimEnd(text_a, text_o, colon);
	}

	static String invalid(Uint16List style_a, int style_o, int style_n, Uint16List value_a, int value_o, int value_n, bool hasValue, String type) {
		return "value for ${String.fromCharCodes(style_a, style_o, style_o + style_n)} ${String.fromCharCodes(hasValue ? value_a : chars("undefined"), hasValue ? value_o : 0, (hasValue ? value_o : 0) + (hasValue ? value_n : 9))} is invalid, please use a valid ${type}";
	}

	static bool isDigits(Uint16List text_a, int text_o, int text_n) {
		return (!(text_n == 0)) && (QuadrantLexer.digits(text_a, text_o, text_n) == text_n);
	}

	static bool isHexCode(Uint16List text_a, int text_o, int text_n) {
		if (CharSpan.startsWithCharSpanChar(text_a, text_o, text_n, 35)) {
			int t13536_o = text_o + 1;
			int t13537_n = text_n - 1;
			text_a = text_a;
			text_o = t13536_o;
			text_n = t13537_n;
		}
		int t13538_p;
		return (((t13538_p = text_n) == 3) || (t13538_p == 6)) && (!SearchValues.containsAnyExcept(text_a, text_o, text_n, QuadrantDb.HexDigits));
	}
}
