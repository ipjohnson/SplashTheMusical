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
		LookPalette t18980_new = LookPalette();
		t18980_new.background = "#f8fafc";
		t18980_new.node = LookPaint.ofStringString("#ffffff", "#7b8aa3");
		t18980_new.nodeText = "#1e293b";
		t18980_new.text = "#1e293b";
		t18980_new.line = "#64748b";
		t18980_new.group = LookPaint.ofStringString("#eef2f7", "#c5cfdc");
		t18980_new.groupTitle = "#475569";
		t18980_new.note = LookPaint.ofStringString("#fdf6e3", "#d9c48a");
		t18980_new.noteText = "#3d3522";
		t18980_new.lifeline = "#a3b1c4";
		t18980_new.activation = "#e2e8f0";
		t18980_new.rowEven = "#f1f5f9";
		t18980_new.idle = LookPaint.ofStringString("#f1f5f9", "#94a3b8");
		t18980_new.active = LookPaint.ofStringString("#dbeafe", "#2563eb");
		t18980_new.done = LookPaint.ofStringString("#dcfce7", "#15803d");
		t18980_new.blocked = LookPaint.ofStringString("#fee2e2", "#b91c1c");
		return t18980_new;
	}

	static LookPalette get calmDark {
		LookPalette t18981_new = LookPalette();
		t18981_new.background = "#0f172a";
		t18981_new.node = LookPaint.ofStringString("#1e293b", "#64748b");
		t18981_new.nodeText = "#e2e8f0";
		t18981_new.text = "#e2e8f0";
		t18981_new.line = "#94a3b8";
		t18981_new.group = LookPaint.ofStringString("#162033", "#334155");
		t18981_new.groupTitle = "#a5b4c8";
		t18981_new.note = LookPaint.ofStringString("#3b3420", "#8a7a4a");
		t18981_new.noteText = "#f5ecd0";
		t18981_new.lifeline = "#475569";
		t18981_new.activation = "#334155";
		t18981_new.rowEven = "#243247";
		t18981_new.idle = LookPaint.ofStringString("#141d2f", "#52627a");
		t18981_new.active = LookPaint.ofStringString("#172554", "#60a5fa");
		t18981_new.done = LookPaint.ofStringString("#052e16", "#4ade80");
		t18981_new.blocked = LookPaint.ofStringString("#450a0a", "#f87171");
		return t18981_new;
	}

	static LookPalette get paperLight {
		LookPalette t18982_new = LookPalette();
		t18982_new.background = "#fbf8f2";
		t18982_new.node = LookPaint.ofStringString("#fffdf9", "#4a443b");
		t18982_new.nodeText = "#2a2520";
		t18982_new.text = "#2a2520";
		t18982_new.line = "#5f584d";
		t18982_new.group = LookPaint.ofStringString("#f4efe4", "#b9ad97");
		t18982_new.groupTitle = "#5e5444";
		t18982_new.note = LookPaint.ofStringString("#fff4cf", "#c9a94e");
		t18982_new.noteText = "#3d3420";
		t18982_new.lifeline = "#b5aa96";
		t18982_new.activation = "#ece5d6";
		t18982_new.rowEven = "#f5f0e6";
		t18982_new.idle = LookPaint.ofStringString("#f1ede5", "#a39a8a");
		t18982_new.active = LookPaint.ofStringString("#e3ecfa", "#2f5aa8");
		t18982_new.done = LookPaint.ofStringString("#e1f0de", "#3b7a35");
		t18982_new.blocked = LookPaint.ofStringString("#f9e1dc", "#a8322a");
		return t18982_new;
	}

	static LookPalette get paperDark {
		LookPalette t18983_new = LookPalette();
		t18983_new.background = "#1a1815";
		t18983_new.node = LookPaint.ofStringString("#24211d", "#cfc6b6");
		t18983_new.nodeText = "#eee7da";
		t18983_new.text = "#eee7da";
		t18983_new.line = "#a69d8e";
		t18983_new.group = LookPaint.ofStringString("#201d19", "#5a5246");
		t18983_new.groupTitle = "#bdb29e";
		t18983_new.note = LookPaint.ofStringString("#3a3220", "#8c7743");
		t18983_new.noteText = "#f3e6c4";
		t18983_new.lifeline = "#5b544a";
		t18983_new.activation = "#3a362f";
		t18983_new.rowEven = "#2c2924";
		t18983_new.idle = LookPaint.ofStringString("#1d1a17", "#6f675b");
		t18983_new.active = LookPaint.ofStringString("#1b2a45", "#7aa2e8");
		t18983_new.done = LookPaint.ofStringString("#1d3320", "#7cc472");
		t18983_new.blocked = LookPaint.ofStringString("#3d1d19", "#e07a6e");
		return t18983_new;
	}

	static LookPalette get softLight {
		LookPalette t18984_new = LookPalette();
		t18984_new.background = "#fbfaff";
		t18984_new.node = LookPaint.ofStringString("#f1edff", "#8a7fd0");
		t18984_new.nodeText = "#2b2645";
		t18984_new.text = "#2b2645";
		t18984_new.line = "#7a74a0";
		t18984_new.group = LookPaint.ofStringString("#f6f4fe", "#d8d2f3");
		t18984_new.groupTitle = "#57507d";
		t18984_new.note = LookPaint.ofStringString("#fff6e0", "#e1c27a");
		t18984_new.noteText = "#4a3c1c";
		t18984_new.lifeline = "#bdb6e0";
		t18984_new.activation = "#e6e1fb";
		t18984_new.rowEven = "#e9e4fd";
		t18984_new.idle = LookPaint.ofStringString("#f2f2f5", "#a9a7b8");
		t18984_new.active = LookPaint.ofStringString("#dbeafe", "#2563eb");
		t18984_new.done = LookPaint.ofStringString("#dcf5e3", "#2f8a4c");
		t18984_new.blocked = LookPaint.ofStringString("#fde4e4", "#c03a3a");
		return t18984_new;
	}

	static LookPalette get softDark {
		LookPalette t18985_new = LookPalette();
		t18985_new.background = "#17151f";
		t18985_new.node = LookPaint.ofStringString("#262140", "#9d92e6");
		t18985_new.nodeText = "#ebe8fb";
		t18985_new.text = "#ebe8fb";
		t18985_new.line = "#a39dc8";
		t18985_new.group = LookPaint.ofStringString("#1e1b2c", "#433c66");
		t18985_new.groupTitle = "#b8b1dd";
		t18985_new.note = LookPaint.ofStringString("#3b3322", "#9c8550");
		t18985_new.noteText = "#f5ebcf";
		t18985_new.lifeline = "#4c456f";
		t18985_new.activation = "#352f57";
		t18985_new.rowEven = "#2e2850";
		t18985_new.idle = LookPaint.ofStringString("#1f1d2a", "#6e6a85");
		t18985_new.active = LookPaint.ofStringString("#1a2b52", "#6ea0ff");
		t18985_new.done = LookPaint.ofStringString("#173826", "#6fd394");
		t18985_new.blocked = LookPaint.ofStringString("#42181d", "#f2797f");
		return t18985_new;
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
		LookPalette t18986_new = LookPalette();
		t18986_new.background = "#f4f6fa";
		t18986_new.node = LookPaint.ofStringString("#ffffff", "#dde3ec");
		t18986_new.nodeText = "#1f2937";
		t18986_new.text = "#374151";
		t18986_new.line = "#94a3b8";
		t18986_new.group = LookPaint.ofStringString("#eaeef5", "#dde3ec");
		t18986_new.groupTitle = "#475569";
		t18986_new.note = LookPaint.ofStringString("#fffbeb", "#fde68a");
		t18986_new.noteText = "#78350f";
		t18986_new.lifeline = "#cbd5e1";
		t18986_new.activation = "#e2e8f0";
		t18986_new.rowEven = "#f8fafc";
		t18986_new.idle = LookPaint.ofStringString("#f8fafc", "#cbd5e1");
		t18986_new.active = LookPaint.ofStringString("#ffffff", "#3b82f6");
		t18986_new.done = LookPaint.ofStringString("#ecfdf5", "#34d399");
		t18986_new.blocked = LookPaint.ofStringString("#fef2f2", "#f87171");
		return t18986_new;
	}

	static LookPalette get studioLight {
		LookPalette t18987_new = LookPalette();
		t18987_new.background = "#f5f5ff";
		t18987_new.node = LookPaint.ofStringString("#e0e3ff", "#818cf8");
		t18987_new.nodeText = "#1e1b4b";
		t18987_new.text = "#312e81";
		t18987_new.line = "#6366f1";
		t18987_new.group = LookPaint.ofStringString("#ecedff", "#c7cbfb");
		t18987_new.groupTitle = "#4338ca";
		t18987_new.note = LookPaint.ofStringString("#fef3c7", "#f59e0b");
		t18987_new.noteText = "#78350f";
		t18987_new.lifeline = "#a5b4fc";
		t18987_new.activation = "#c7d2fe";
		t18987_new.rowEven = "#eef0ff";
		t18987_new.idle = LookPaint.ofStringString("#eef0f6", "#a1a8c3");
		t18987_new.active = LookPaint.ofStringString("#c7d2fe", "#4f46e5");
		t18987_new.done = LookPaint.ofStringString("#bbf7d0", "#16a34a");
		t18987_new.blocked = LookPaint.ofStringString("#fecaca", "#dc2626");
		return t18987_new;
	}

	static LookPalette get midnightDark {
		LookPalette t18988_new = LookPalette();
		t18988_new.background = "#0b1020";
		t18988_new.node = LookPaint.ofStringString("#18213a", "#2e3b5e");
		t18988_new.nodeText = "#e6ebf5";
		t18988_new.text = "#c3cbe0";
		t18988_new.line = "#5b6b92";
		t18988_new.group = LookPaint.ofStringString("#10172b", "#232e4b");
		t18988_new.groupTitle = "#8b98ba";
		t18988_new.note = LookPaint.ofStringString("#2a2414", "#6b5a2a");
		t18988_new.noteText = "#f4e7c3";
		t18988_new.lifeline = "#2e3b5e";
		t18988_new.activation = "#232e4b";
		t18988_new.rowEven = "#1d2744";
		t18988_new.idle = LookPaint.ofStringString("#141b30", "#3a4566");
		t18988_new.active = LookPaint.ofStringString("#1a2f5c", "#60a5fa");
		t18988_new.done = LookPaint.ofStringString("#0f2e25", "#34d399");
		t18988_new.blocked = LookPaint.ofStringString("#3a141c", "#f87171");
		return t18988_new;
	}

	static LookPalette get neonDark {
		LookPalette t18989_new = LookPalette();
		t18989_new.background = "#07060d";
		t18989_new.node = LookPaint.ofStringString("#151225", "#a855f7");
		t18989_new.nodeText = "#f5f3ff";
		t18989_new.text = "#e9d5ff";
		t18989_new.line = "#22d3ee";
		t18989_new.group = LookPaint.ofStringString("#0d0b18", "#3b2d63");
		t18989_new.groupTitle = "#c4b5fd";
		t18989_new.note = LookPaint.ofStringString("#231a05", "#facc15");
		t18989_new.noteText = "#fef9c3";
		t18989_new.lifeline = "#3b2d63";
		t18989_new.activation = "#2a1f4a";
		t18989_new.rowEven = "#1c1830";
		t18989_new.idle = LookPaint.ofStringString("#110f1c", "#4c4566");
		t18989_new.active = LookPaint.ofStringString("#0b2530", "#22d3ee");
		t18989_new.done = LookPaint.ofStringString("#06251a", "#4ade80");
		t18989_new.blocked = LookPaint.ofStringString("#2c0a14", "#fb7185");
		return t18989_new;
	}
}
