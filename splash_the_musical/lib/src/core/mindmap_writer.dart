// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class MindmapWriter {

	static void write(MindmapDocument document, StringBuffer output) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (output == null) {
			throw ArgumentError("ArgumentNullException: output");
		}
		if ((document.accessibilityTitle != null) || (document.accessibilityDescription != null)) {
			throw ArgumentError("ArgumentException: A mindmap has no accTitle or accDescr.");
		}
		int start = output.length;
		(output..write("mindmap\n" ?? ""));
		MindmapNode? root = null;
		if ((root = document.root) != null) {
			int? t13216_p;
			if (!(((t13216_p = root!.level) == null) || ((t13216_p != null) && (t13216_p! == 0)))) {
				throw ArgumentError("ArgumentException");
			}
			MindmapWriter.writeTree(root!, output);
		}
		MindmapWriter.checkPrepared(StringBuilderMembers.substring(output, start, output.length - start));
	}

	static void writeTree(MindmapNode root, StringBuffer output) {
		Set<MindmapNode> seen = <MindmapNode>{};
		Stack<(MindmapNode, int, int, int)> stack_ = Stack<(MindmapNode, int, int, int)>();
		MindmapWriter.writeNode(root, 0, output, seen);
		stack_.push((root, 0, 0, 2147483647));
		List<(MindmapNode, int, int, int)?> frame = List<(MindmapNode, int, int, int)?>.filled(1, null);
		while (stack_.tryPop(frame, null)) {
			(MindmapNode, int, int, int) t13217_t = frame[0]!;
			MindmapNode? node = t13217_t.$1;
			int level = t13217_t.$2;
			int child = t13217_t.$3;
			int previous = t13217_t.$4;
			if (child == node!.children.length) {
				continue;
			}
			MindmapNode next = node!.children[child] ?? (throw ArgumentError("ArgumentException"));
			int nextLevel = next.level ?? (level + 2);
			if (nextLevel <= level) {
				throw ArgumentError("ArgumentException");
			}
			if (nextLevel > previous) {
				throw ArgumentError("ArgumentException");
			}
			stack_.push((node!, level, child + 1, nextLevel));
			MindmapWriter.writeNode(next, nextLevel, output, seen);
			stack_.push((next, nextLevel, 0, 2147483647));
		}
	}

	static void writeNode(MindmapNode node, int level, StringBuffer output, Set<MindmapNode> seen) {
		if (!seen.add(node)) {
			throw ArgumentError("ArgumentException");
		}
		int indent = level + 2;
		StringBuilderAppend.append(output, 32, indent);
		MindmapWriter.writeShape(node, output);
		(output..writeCharCode(10));
		String? icon = null;
		if ((icon = node.icon) != null) {
			if ((icon!.length == 0) || icon!.contains(String.fromCharCode(41))) {
				throw ArgumentError("ArgumentException");
			}
			(((((StringBuilderAppend.append(output, 32, indent)..write("::icon(" ?? "")))..write(icon! ?? "")))..write(")\n" ?? ""));
		}
		String? classes = null;
		if ((classes = node.class_) != null) {
			if ((classes!.length == 0) || (CharSpan.indexOfAnyCharSpanCharSpan(chars(classes!), 0, classes!.length, Uint16List.fromList([10, 13, 8232, 8233]), 0, 4) >= 0)) {
				throw ArgumentError("ArgumentException");
			}
			(((((StringBuilderAppend.append(output, 32, indent)..write(":::" ?? "")))..write(classes! ?? "")))..writeCharCode(10));
		}
	}

	static void writeShape(MindmapNode node, StringBuffer output) {
		bool withoutId = node.id == node.label;
		if (((node.shape == 0) && withoutId) && MindmapWriter.isBareId(node.label)) {
			(output..write(node.label ?? ""));
			return;
		}
		if (!withoutId) {
			if (!MindmapWriter.isBareId(node.id)) {
				throw ArgumentError("ArgumentException");
			}
			(output..write(node.id ?? ""));
		}
		int t13220_s;
		(String, String) t13221_t = ((t13220_s = node.shape) == 0) ? ("(-", "(-") : ((t13220_s == 1) ? ("(", ")") : ((t13220_s == 2) ? ("[", "]") : ((t13220_s == 3) ? ("((", "))") : ((t13220_s == 4) ? (")", "(") : ((t13220_s == 5) ? ("))", "((") : ((t13220_s == 6) ? ("{{", "}}") : (throw ArgumentError("ArgumentOutOfRangeException: node"))))))));
		String? open = t13221_t.$1;
		String? close = t13221_t.$2;
		(output..write(open! ?? ""));
		String label = node.label;
		if (MindmapLexer.isBareDescription(chars(label), 0, label.length) && (!((label.codeUnitAt(0) == 45) && ((open! == "(") || ((label.length == 1) && (close!.codeUnitAt(0) == 41)))))) {
			(output..write(label ?? ""));
		} else if ((!label.contains(String.fromCharCode(34))) && (label.codeUnitAt(0) != 96)) {
			((((output..writeCharCode(34))..write(label ?? "")))..writeCharCode(34));
		} else {
			throw ArgumentError("ArgumentException");
		}
		(output..write(close! ?? ""));
	}

	static bool isBareId(String text) {
		return (MindmapLexer.idLength(chars(text), 0, text.length) == text.length) && (MindmapLexer.ruleBeforeId(chars(text), 0, text.length) == 0);
	}

	static void checkPrepared(String text) {
		PooledChars prepared = PooledChars.ofInt(text.length + 16);
		PooledChars restored = PooledChars.ofInt(text.length + 16);
		try {
			FlowchartText.prepare(chars(text), 0, text.length, prepared, false, false);
			int t13226_p = prepared.asSpan();
			Uint16List t13223_a = prepared._items ?? emptyU16;
			int t13224_o = t13226_p ~/ 67108864;
			int t13225_n = t13226_p % 67108864;
			FlowchartText.restore(t13223_a, t13224_o, t13225_n, restored);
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
