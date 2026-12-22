// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class IshikawaWriter {

	static void write(IshikawaDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		if ((document.accessibilityTitle != null) || (document.accessibilityDescription != null)) {
			throw ArgumentError("ArgumentException: An Ishikawa diagram has no accTitle or accDescr.");
		}
		int start = output.length;
		(output..write("ishikawa-beta\n" ?? ""));
		IshikawaNode? root = null;
		if ((root = document.root) == null) {
			return;
		}
		Set<IshikawaNode> seen = <IshikawaNode>{};
		Stack<(IshikawaNode, int)> stack_ = Stack<(IshikawaNode, int)>();
		stack_.push((root!, 0));
		List<(IshikawaNode, int)?> item = List<(IshikawaNode, int)?>.filled(1, null);
		while (stack_.tryPop(item, null)) {
			(IshikawaNode, int) t12660_t = item[0]!;
			IshikawaNode? node = t12660_t.$1;
			int depth = t12660_t.$2;
			if (node == null) {
				throw ArgumentError("ArgumentException: A node of the tree is null.");
			}
			if (!seen.add(node!)) {
				throw ArgumentError("ArgumentException");
			}
			IshikawaWriter.checkText(node!.text);
			(((StringBuilderAppend.append(output, 32, 2 * math.max(depth, 1))..write(node!.text ?? "")))..writeCharCode(10));
			for (int i = node!.children.length - 1; i >= 0; i--) {
				stack_.push((node!.children[i], depth + 1));
			}
		}
		IshikawaWriter.checkPrepared(StringBuilderMembers.substring(output, start, output.length - start));
	}

	static void checkText(String? text) {
		if ((text ?? "").isEmpty) {
			throw ArgumentError("ArgumentException: A node's text is null or empty.");
		}
		if ((PreambleParser.isSpace(text!.codeUnitAt(0)) || PreambleParser.isSpace(text!.codeUnitAt(text!.length - 1))) || (CharSpan.indexOfAnyCharSpanCharChar(chars(text!), 0, text!.length, 10, 13) >= 0)) {
			throw ArgumentError("ArgumentException");
		}
		if ((IshikawaLexer.commentLength(chars(text!), 0, text!.length) > 0) || (IshikawaLexer.keywordLength(chars(text!), 0, text!.length) > 0)) {
			throw ArgumentError("ArgumentException");
		}
	}

	static void checkPrepared(String text) {
		PooledChars prepared = PooledChars.ofInt(text.length + 16);
		PooledChars restored = PooledChars.ofInt(text.length + 16);
		try {
			FlowchartText.prepare(chars(text), 0, text.length, prepared, false, false);
			int t12665_p = prepared.asSpan();
			Uint16List t12662_a = prepared._items ?? emptyU16;
			int t12663_o = t12665_p ~/ 67108864;
			int t12664_n = t12665_p % 67108864;
			FlowchartText.restore(t12662_a, t12663_o, t12664_n, restored);
			int read_p = restored.asSpan();
			Uint16List read_a = restored._items ?? emptyU16;
			int read_o = read_p ~/ 67108864;
			int read_n = read_p % 67108864;
			if ((read_n != (text.length + 1)) || (!CharSpan.sequenceEqual(read_a, read_o, read_n - 1, chars(text), 0, text.length))) {
				throw ArgumentError("ArgumentException");
			}
		} finally {
			prepared.dispose();
			restored.dispose();
		}
	}
}
