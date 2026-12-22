// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LayeredDocumentSvgElement {
	late final String name;
	int start = 0;
	int tagEnd = 0;
	int end = 0;
	final List<LayeredDocumentSvgElement> children = <LayeredDocumentSvgElement>[];
	bool hasText = false;

	LayeredDocumentSvgElement(String name, int start, int tagEnd) {
		this.name = name;
		this.start = start;
		this.tagEnd = tagEnd;
		this.end = tagEnd;
	}

	bool get drawsNothing {
		String t5684_p;
		return ((this.children.length == 0) && (!this.hasText)) && (((t5684_p = this.name) == "g") || (t5684_p == "defs"));
	}

	static LayeredDocumentSvgElement scan(Int32List bytes_a, int bytes_o, int bytes_n) {
		LayeredDocumentSvgElement? root = null;
		Stack<LayeredDocumentSvgElement> open = Stack<LayeredDocumentSvgElement>();
		int at = 0;
		while (at < bytes_n) {
			if (bytes_a[bytes_o + at] != 60) {
				int next = SpanIndexOf.indexOfIntSpanInt(bytes_a, bytes_o + at, bytes_n - at, 60);
				List<LayeredDocumentSvgElement?> parent = List<LayeredDocumentSvgElement?>.filled(1, null);
				if (open.tryPeek(parent, null)) {
					parent[0]!.hasText = true;
				}
				at = (next < 0) ? bytes_n : (at + next);
				continue;
			}
			int close = at + SpanIndexOf.indexOfIntSpanInt(bytes_a, bytes_o + at, bytes_n - at, 62);
			if (bytes_a[bytes_o + (at + 1)] == 47) {
				open.pop().end = close + 1;
				at = close + 1;
				continue;
			}
			int nameEnd = (at + 1) + SpanIndexOf.indexOfAnyIntSpanIntInt(bytes_a, bytes_o + (at + 1), close - (at + 1), 32, 47);
			nameEnd = (nameEnd <= at) ? close : nameEnd;
			LayeredDocumentSvgElement element = LayeredDocumentSvgElement(Utf8Encoding.aSCII.getStringByteSpan(bytes_a, bytes_o + (at + 1), nameEnd - (at + 1)), at, close + 1);
			List<LayeredDocumentSvgElement?> container = List<LayeredDocumentSvgElement?>.filled(1, null);
			if (open.tryPeek(container, null)) {
				container[0]!.children.add(element);
			} else {
				root = root ?? element;
			}
			if (bytes_a[bytes_o + (close - 1)] != 47) {
				open.push(element);
			}
			at = close + 1;
		}
		return root ?? (throw StateError("The still has no root element."));
	}
}
