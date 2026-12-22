// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class IconifyReader {

	static IconifySet read(Int32List utf8Json_a, int utf8Json_o, int utf8Json_n) {
		JsonReaderOptions t18860_new = JsonReaderOptions();
		t18860_new.commentHandling = 1;
		t18860_new.allowTrailingCommas = true;
		t18860_new.maxDepth = 16;
		Utf8JsonReader reader = Utf8JsonReader.ofByteSpanJsonReaderOptions(utf8Json_a, utf8Json_o, utf8Json_n, t18860_new.copy());
		IconifySet set = IconifySet();
		IconifyReader.expect(reader, 1);
		while (IconifyReader.next(reader) == 5) {
			String? property = reader.getString();
			reader.read();
			if ((property == "prefix") && (reader.tokenType == 7)) {
				set.prefix = reader.getString();
			} else if (property == "width") {
				set.width = IconifyReader.size(reader);
			} else if (property == "height") {
				set.height = IconifyReader.size(reader);
			} else if (property == "left") {
				set.left = IconifyReader.number(reader);
			} else if (property == "top") {
				set.top = IconifyReader.number(reader);
			} else if (property == "icons") {
				IconifyReader.readIcons(reader, set.icons);
			} else if (property == "aliases") {
				IconifyReader.readIcons(reader, set.aliases);
			} else {
				reader.skip();
			}
		}
		return (reader.tokenType == 2) ? set : (throw JsonException("The icon set is not an object."));
	}

	static void readIcons(Utf8JsonReader reader, Map<String, IconifyIcon> icons) {
		if (reader.tokenType != 1) {
			throw JsonException("'icons' and 'aliases' are objects.");
		}
		while (IconifyReader.next(reader) == 5) {
			String name = reader.getString()!;
			reader.read();
			if (reader.tokenType != 1) {
				reader.skip();
				continue;
			}
			IconifyIcon icon = IconifyIcon();
			while (IconifyReader.next(reader) == 5) {
				String? property = reader.getString();
				reader.read();
				Int32List rotate = Int32List(1);
				String? t18861_s = property;
				int t18862_p;
				int t18863_p;
				if ((t18861_s == "body") && (reader.tokenType == 7)) {
					icon.body = reader.getString();
				} else if ((t18861_s == "parent") && (reader.tokenType == 7)) {
					icon.parent = reader.getString();
				} else if (t18861_s == "width") {
					icon.width = IconifyReader.size(reader);
				} else if (t18861_s == "height") {
					icon.height = IconifyReader.size(reader);
				} else if (t18861_s == "left") {
					icon.left = IconifyReader.number(reader);
				} else if (t18861_s == "top") {
					icon.top = IconifyReader.number(reader);
				} else if ((t18861_s == "rotate") && ((reader.tokenType == 8) && reader.tryGetInt32(rotate))) {
					icon.rotate = rotate[0];
				} else if ((t18861_s == "hFlip") && (((t18862_p = reader.tokenType) == 9) || (t18862_p == 10))) {
					icon.horizontalFlip = reader.getBoolean();
				} else if ((t18861_s == "vFlip") && (((t18863_p = reader.tokenType) == 9) || (t18863_p == 10))) {
					icon.verticalFlip = reader.getBoolean();
				} else {
					reader.skip();
				}
			}
			icons[name] = icon;
		}
	}

	static double? size(Utf8JsonReader reader) {
		double? t18864_p;
		return (((t18864_p = IconifyReader.number(reader)) != null) && (t18864_p! > 0.0)) ? t18864_p! : null;
	}

	static double? number(Utf8JsonReader reader) {
		if (reader.tokenType != 8) {
			reader.skip();
			return null;
		}
		Float64List value = Float64List(1);
		return (reader.tryGetDouble(value) && value[0].isFinite) ? value[0] : null;
	}

	static int next(Utf8JsonReader reader) {
		return reader.read() ? reader.tokenType : (throw JsonException("The JSON ends early."));
	}

	static void expect(Utf8JsonReader reader, int type) {
		if (IconifyReader.next(reader) != type) {
			throw JsonException("The icon set is not an object.");
		}
	}
}
