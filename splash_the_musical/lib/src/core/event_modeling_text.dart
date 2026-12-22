// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class EventModelingText {
	static const String Refusal = "svg element not in render tree";

	static bool refuses(EventModelingDocument document) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		List<EventModelingFrame> t9332_l = document.frames;
		int t9333_n = t9332_l.length;
		for (int t9334_i = 0; t9334_i < t9333_n; t9334_i++) {
			EventModelingFrame frame = t9332_l[t9334_i];
			{
				(String, bool)? t9335_p;
				if ((t9335_p = EventModelingText.dataText(document, frame)) == null) {
					continue;
				}
				if (!EventModelingText.hasBreak(t9335_p!.$1)) {
					List<String?> t9336_a = t9335_p!.$1.split(String.fromCharCode(32));
					int t9337_o = 0;
					int t9338_n = t9336_a.length;
					for (int t9339_i = 0; t9339_i < t9338_n; t9339_i++) {
						String word = t9336_a[t9337_o + t9339_i]!;
						{
							if (EventModelingText.isBlank(chars(word), 0, word.length)) {
								return true;
							}
						}
					}
				} else if (EventModelingText.hasBlankLine(t9335_p!.$1, t9335_p!.$2)) {
					return true;
				}
			}
		}
		return false;
	}

	static (String, bool)? dataText(EventModelingDocument document, EventModelingFrame frame) {
		(String, bool)? text = null;
		String? inline = null;
		if (((inline = frame.dataInline) != null) && (inline!.length > 0)) {
			String after = EventModelingText.jsSubstring(inline!, inline!.indexOf(String.fromCharCode(123)) + 1, inline!.length);
			text = (EventModelingText.jsSubstring(after, 0, after.lastIndexOf(String.fromCharCode(125)) - 1), false);
		}
		String? reference = null;
		EventModelingData? data = null;
		if (((reference = frame.dataReference) != null) && ((data = ListMembers.find<EventModelingData>(document.data, (EventModelingData d) => d.name == reference!)) != null)) {
			String after = EventModelingText.jsSubstring(data!.block, data!.block.indexOf("{\n") + 2, data!.block.length);
			text = (EventModelingText.jsSubstring(after, 0, after.lastIndexOf(String.fromCharCode(125)) - 1), true);
		}
		return text;
	}

	static bool hasBlankLine(String text, bool fromData) {
		int start = -1;
		for (int at = 0; at < text.length; at++) {
			int length = EventModelingText.breakLength(chars(text), at, text.length - at);
			if (length == 0) {
				continue;
			}
			if ((start >= 0) && EventModelingText.isBlank(chars(text), start, at - start)) {
				return true;
			}
			start = at + length;
			at += length - 1;
		}
		return (fromData && (start >= 0)) && EventModelingText.isBlank(chars(text), start, text.length - start);
	}

	static bool hasBreak(String text) {
		for (int at = 0; at < text.length; at++) {
			if (EventModelingText.breakLength(chars(text), at, text.length - at) > 0) {
				return true;
			}
		}
		return false;
	}

	static int breakLength(Uint16List text_a, int text_o, int text_n) {
		if ((text_n == 0) || (text_a[text_o] != 60)) {
			return 0;
		}
		int at = 1;
		if ((at < text_n) && (text_a[text_o + at] == 47)) {
			at++;
		}
		if (((at + 2) > text_n) || (!CharSpan.sequenceEqualIgnoreCase(text_a, text_o + at, 2, chars("br"), 0, 2))) {
			return 0;
		}
		at += 2;
		while ((at < text_n) && PreambleParser.isSpace(text_a[text_o + at])) {
			at++;
		}
		if ((at < text_n) && (text_a[text_o + at] == 47)) {
			at++;
		}
		return ((at < text_n) && (text_a[text_o + at] == 62)) ? (at + 1) : 0;
	}

	static bool isBlank(Uint16List text_a, int text_o, int text_n) {
		if (text_n == 0) {
			return false;
		}
		Uint16List t9344_a = text_a;
		int t9345_o = text_o;
		int t9346_n = text_n;
		for (int t9347_i = 0; t9347_i < t9346_n; t9347_i++) {
			int c = t9344_a[t9345_o + t9347_i];
			{
				if (!(((c == 9) || (c == 10)) || (c == 13))) {
					return false;
				}
			}
		}
		return true;
	}

	static String jsSubstring(String text, int start, int end) {
		start = start.clamp(0, text.length);
		end = end.clamp(0, text.length);
		return (start <= end) ? text.substring(start, end) : text.substring(end, start);
	}
}
