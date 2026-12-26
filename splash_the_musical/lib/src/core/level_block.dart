// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class LevelBlock {

	static LevelFrame frameOf(LevelConfig block, String key, List<MermaidDiagnostic>? diagnostics) {
		if (!block.setsFrame) {
			return LevelFrame.default_;
		}
		List<String?> problem = List<String?>.filled(1, null);
		LevelFrame? t13005_p;
		if ((t13005_p = LevelBlock.frame(block, problem)) != null) {
			return t13005_p!;
		}
		if (diagnostics != null) {
			diagnostics!.add(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(1, "The frame of the ${key} block cannot be drawn, so the frame of 640 by 360 with 8 rows is. ${problem[0] ?? ""}", 0, 0));
		}
		return LevelFrame.default_;
	}

	static LevelFrame? frame(LevelConfig block, List<String?> problem) {
		LevelFrame standard = LevelFrame.default_;
		double rows = block.rows ?? (standard.rows.toDouble());
		if (((rows < 1.0) || (rows > 2147483647.0)) || (rows.floorToDouble() != rows)) {
			problem[0] = "Its rows are ${JsNumber.toString_(rows)}, and a page holds a whole number of rows from 1.";
			return null;
		}
		LevelFrame frame = LevelFrame.ofDoubleDoubleInt(block.width ?? standard.width, block.height ?? standard.height, rows.toInt());
		problem[0] = LevelRenderer.problem(frame);
		return (problem[0] == null) ? frame : null;
	}
}
