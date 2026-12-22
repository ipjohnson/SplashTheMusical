// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class StatusClasses {

	static List<LookClass> for_(SchemePalette palette) {
		return <LookClass>[StatusClasses.class_("idle", SchemeColor.mix(palette.muted, palette.background, 0.55), palette, "stroke-dasharray:5 4"), StatusClasses.class_("active", palette.accent, palette, "stroke-width:2px"), StatusClasses.class_("done", palette.done, palette, null), StatusClasses.class_("blocked", palette.blocked, palette, null)];
	}

	static LookClass class_(String name, SchemeColor color, SchemePalette palette, String? outline) {
		SchemeColor fill = SchemeColor.mix(color, palette.background, 0.2);
		String text = "color:${SchemeColor.readable(palette.text, <SchemeColor?>[fill], 0, 1, 4.5).hex}";
		List<String> styles = <String>["fill:${fill.hex}", "stroke:${color.hex}"];
		if (outline != null) {
			styles.add(outline!);
		}
		styles.add(text);
		LookClass t18956_new = LookClass(name, styles);
		t18956_new.textStyles = <String>[text];
		return t18956_new;
	}
}
