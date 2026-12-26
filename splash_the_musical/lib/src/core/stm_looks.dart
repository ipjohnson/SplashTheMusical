// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class StmLooks {

	static LookShape get calmShape {
		return LookShape(1.5, 1.0, null, 6.0, 14.0, 1.2);
	}

	static LookShape get paperShape {
		return LookShape(1.0, 1.0, "5 3", 2.0, 8.0, 0.85);
	}

	static LookShape get softShape {
		return LookShape(2.5, 1.5, null, 12.0, 22.0, 1.45);
	}

	static LookPalette get calmLight {
		LookPalette t19201_new = LookPalette();
		t19201_new.background = "#f8fafc";
		t19201_new.node = LookPaint.ofStringString("#ffffff", "#7b8aa3");
		t19201_new.nodeText = "#1e293b";
		t19201_new.text = "#1e293b";
		t19201_new.line = "#64748b";
		t19201_new.group = LookPaint.ofStringString("#eef2f7", "#c5cfdc");
		t19201_new.groupTitle = "#475569";
		t19201_new.note = LookPaint.ofStringString("#fdf6e3", "#d9c48a");
		t19201_new.noteText = "#3d3522";
		t19201_new.lifeline = "#a3b1c4";
		t19201_new.activation = "#e2e8f0";
		t19201_new.rowEven = "#f1f5f9";
		t19201_new.idle = LookPaint.ofStringString("#f1f5f9", "#94a3b8");
		t19201_new.active = LookPaint.ofStringString("#dbeafe", "#2563eb");
		t19201_new.done = LookPaint.ofStringString("#dcfce7", "#15803d");
		t19201_new.blocked = LookPaint.ofStringString("#fee2e2", "#b91c1c");
		return t19201_new;
	}

	static LookPalette get calmDark {
		LookPalette t19202_new = LookPalette();
		t19202_new.background = "#0f172a";
		t19202_new.node = LookPaint.ofStringString("#1e293b", "#64748b");
		t19202_new.nodeText = "#e2e8f0";
		t19202_new.text = "#e2e8f0";
		t19202_new.line = "#94a3b8";
		t19202_new.group = LookPaint.ofStringString("#162033", "#334155");
		t19202_new.groupTitle = "#a5b4c8";
		t19202_new.note = LookPaint.ofStringString("#3b3420", "#8a7a4a");
		t19202_new.noteText = "#f5ecd0";
		t19202_new.lifeline = "#475569";
		t19202_new.activation = "#334155";
		t19202_new.rowEven = "#243247";
		t19202_new.idle = LookPaint.ofStringString("#141d2f", "#52627a");
		t19202_new.active = LookPaint.ofStringString("#172554", "#60a5fa");
		t19202_new.done = LookPaint.ofStringString("#052e16", "#4ade80");
		t19202_new.blocked = LookPaint.ofStringString("#450a0a", "#f87171");
		return t19202_new;
	}

	static LookPalette get paperLight {
		LookPalette t19203_new = LookPalette();
		t19203_new.background = "#fbf8f2";
		t19203_new.node = LookPaint.ofStringString("#fffdf9", "#4a443b");
		t19203_new.nodeText = "#2a2520";
		t19203_new.text = "#2a2520";
		t19203_new.line = "#5f584d";
		t19203_new.group = LookPaint.ofStringString("#f4efe4", "#b9ad97");
		t19203_new.groupTitle = "#5e5444";
		t19203_new.note = LookPaint.ofStringString("#fff4cf", "#c9a94e");
		t19203_new.noteText = "#3d3420";
		t19203_new.lifeline = "#b5aa96";
		t19203_new.activation = "#ece5d6";
		t19203_new.rowEven = "#f5f0e6";
		t19203_new.idle = LookPaint.ofStringString("#f1ede5", "#a39a8a");
		t19203_new.active = LookPaint.ofStringString("#e3ecfa", "#2f5aa8");
		t19203_new.done = LookPaint.ofStringString("#e1f0de", "#3b7a35");
		t19203_new.blocked = LookPaint.ofStringString("#f9e1dc", "#a8322a");
		return t19203_new;
	}

	static LookPalette get paperDark {
		LookPalette t19204_new = LookPalette();
		t19204_new.background = "#1a1815";
		t19204_new.node = LookPaint.ofStringString("#24211d", "#cfc6b6");
		t19204_new.nodeText = "#eee7da";
		t19204_new.text = "#eee7da";
		t19204_new.line = "#a69d8e";
		t19204_new.group = LookPaint.ofStringString("#201d19", "#5a5246");
		t19204_new.groupTitle = "#bdb29e";
		t19204_new.note = LookPaint.ofStringString("#3a3220", "#8c7743");
		t19204_new.noteText = "#f3e6c4";
		t19204_new.lifeline = "#5b544a";
		t19204_new.activation = "#3a362f";
		t19204_new.rowEven = "#2c2924";
		t19204_new.idle = LookPaint.ofStringString("#1d1a17", "#6f675b");
		t19204_new.active = LookPaint.ofStringString("#1b2a45", "#7aa2e8");
		t19204_new.done = LookPaint.ofStringString("#1d3320", "#7cc472");
		t19204_new.blocked = LookPaint.ofStringString("#3d1d19", "#e07a6e");
		return t19204_new;
	}

	static LookPalette get softLight {
		LookPalette t19205_new = LookPalette();
		t19205_new.background = "#fbfaff";
		t19205_new.node = LookPaint.ofStringString("#f1edff", "#8a7fd0");
		t19205_new.nodeText = "#2b2645";
		t19205_new.text = "#2b2645";
		t19205_new.line = "#7a74a0";
		t19205_new.group = LookPaint.ofStringString("#f6f4fe", "#d8d2f3");
		t19205_new.groupTitle = "#57507d";
		t19205_new.note = LookPaint.ofStringString("#fff6e0", "#e1c27a");
		t19205_new.noteText = "#4a3c1c";
		t19205_new.lifeline = "#bdb6e0";
		t19205_new.activation = "#e6e1fb";
		t19205_new.rowEven = "#e9e4fd";
		t19205_new.idle = LookPaint.ofStringString("#f2f2f5", "#a9a7b8");
		t19205_new.active = LookPaint.ofStringString("#dbeafe", "#2563eb");
		t19205_new.done = LookPaint.ofStringString("#dcf5e3", "#2f8a4c");
		t19205_new.blocked = LookPaint.ofStringString("#fde4e4", "#c03a3a");
		return t19205_new;
	}

	static LookPalette get softDark {
		LookPalette t19206_new = LookPalette();
		t19206_new.background = "#17151f";
		t19206_new.node = LookPaint.ofStringString("#262140", "#9d92e6");
		t19206_new.nodeText = "#ebe8fb";
		t19206_new.text = "#ebe8fb";
		t19206_new.line = "#a39dc8";
		t19206_new.group = LookPaint.ofStringString("#1e1b2c", "#433c66");
		t19206_new.groupTitle = "#b8b1dd";
		t19206_new.note = LookPaint.ofStringString("#3b3322", "#9c8550");
		t19206_new.noteText = "#f5ebcf";
		t19206_new.lifeline = "#4c456f";
		t19206_new.activation = "#352f57";
		t19206_new.rowEven = "#2e2850";
		t19206_new.idle = LookPaint.ofStringString("#1f1d2a", "#6e6a85");
		t19206_new.active = LookPaint.ofStringString("#1a2b52", "#6ea0ff");
		t19206_new.done = LookPaint.ofStringString("#173826", "#6fd394");
		t19206_new.blocked = LookPaint.ofStringString("#42181d", "#f2797f");
		return t19206_new;
	}

	static LookShape get liftShape {
		return LookShape(1.0, 1.0, null, 10.0, 18.0, 1.3);
	}

	static LookShape get studioShape {
		return LookShape(1.5, 1.0, null, 12.0, 20.0, 1.35);
	}

	static LookShape get midnightShape {
		return LookShape(1.0, 1.0, null, 10.0, 18.0, 1.3);
	}

	static LookShape get neonShape {
		return LookShape(2.0, 1.0, "4 4", 8.0, 16.0, 1.4);
	}

	static LookPalette get liftLight {
		LookPalette t19207_new = LookPalette();
		t19207_new.background = "#f4f6fa";
		t19207_new.node = LookPaint.ofStringString("#ffffff", "#dde3ec");
		t19207_new.nodeText = "#1f2937";
		t19207_new.text = "#374151";
		t19207_new.line = "#94a3b8";
		t19207_new.group = LookPaint.ofStringString("#eaeef5", "#dde3ec");
		t19207_new.groupTitle = "#475569";
		t19207_new.note = LookPaint.ofStringString("#fffbeb", "#fde68a");
		t19207_new.noteText = "#78350f";
		t19207_new.lifeline = "#cbd5e1";
		t19207_new.activation = "#e2e8f0";
		t19207_new.rowEven = "#f8fafc";
		t19207_new.idle = LookPaint.ofStringString("#f8fafc", "#cbd5e1");
		t19207_new.active = LookPaint.ofStringString("#ffffff", "#3b82f6");
		t19207_new.done = LookPaint.ofStringString("#ecfdf5", "#34d399");
		t19207_new.blocked = LookPaint.ofStringString("#fef2f2", "#f87171");
		return t19207_new;
	}

	static LookPalette get studioLight {
		LookPalette t19208_new = LookPalette();
		t19208_new.background = "#f5f5ff";
		t19208_new.node = LookPaint.ofStringString("#e0e3ff", "#818cf8");
		t19208_new.nodeText = "#1e1b4b";
		t19208_new.text = "#312e81";
		t19208_new.line = "#6366f1";
		t19208_new.group = LookPaint.ofStringString("#ecedff", "#c7cbfb");
		t19208_new.groupTitle = "#4338ca";
		t19208_new.note = LookPaint.ofStringString("#fef3c7", "#f59e0b");
		t19208_new.noteText = "#78350f";
		t19208_new.lifeline = "#a5b4fc";
		t19208_new.activation = "#c7d2fe";
		t19208_new.rowEven = "#eef0ff";
		t19208_new.idle = LookPaint.ofStringString("#eef0f6", "#a1a8c3");
		t19208_new.active = LookPaint.ofStringString("#c7d2fe", "#4f46e5");
		t19208_new.done = LookPaint.ofStringString("#bbf7d0", "#16a34a");
		t19208_new.blocked = LookPaint.ofStringString("#fecaca", "#dc2626");
		return t19208_new;
	}

	static LookPalette get midnightDark {
		LookPalette t19209_new = LookPalette();
		t19209_new.background = "#0b1020";
		t19209_new.node = LookPaint.ofStringString("#18213a", "#2e3b5e");
		t19209_new.nodeText = "#e6ebf5";
		t19209_new.text = "#c3cbe0";
		t19209_new.line = "#5b6b92";
		t19209_new.group = LookPaint.ofStringString("#10172b", "#232e4b");
		t19209_new.groupTitle = "#8b98ba";
		t19209_new.note = LookPaint.ofStringString("#2a2414", "#6b5a2a");
		t19209_new.noteText = "#f4e7c3";
		t19209_new.lifeline = "#2e3b5e";
		t19209_new.activation = "#232e4b";
		t19209_new.rowEven = "#1d2744";
		t19209_new.idle = LookPaint.ofStringString("#141b30", "#3a4566");
		t19209_new.active = LookPaint.ofStringString("#1a2f5c", "#60a5fa");
		t19209_new.done = LookPaint.ofStringString("#0f2e25", "#34d399");
		t19209_new.blocked = LookPaint.ofStringString("#3a141c", "#f87171");
		return t19209_new;
	}

	static LookPalette get neonDark {
		LookPalette t19210_new = LookPalette();
		t19210_new.background = "#07060d";
		t19210_new.node = LookPaint.ofStringString("#151225", "#a855f7");
		t19210_new.nodeText = "#f5f3ff";
		t19210_new.text = "#e9d5ff";
		t19210_new.line = "#22d3ee";
		t19210_new.group = LookPaint.ofStringString("#0d0b18", "#3b2d63");
		t19210_new.groupTitle = "#c4b5fd";
		t19210_new.note = LookPaint.ofStringString("#231a05", "#facc15");
		t19210_new.noteText = "#fef9c3";
		t19210_new.lifeline = "#3b2d63";
		t19210_new.activation = "#2a1f4a";
		t19210_new.rowEven = "#1c1830";
		t19210_new.idle = LookPaint.ofStringString("#110f1c", "#4c4566");
		t19210_new.active = LookPaint.ofStringString("#0b2530", "#22d3ee");
		t19210_new.done = LookPaint.ofStringString("#06251a", "#4ade80");
		t19210_new.blocked = LookPaint.ofStringString("#2c0a14", "#fb7185");
		return t19210_new;
	}
}
