// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class AnimationEndings {

	static DiagramAnimation? played(DiagramAnimation? animation, AnimationOptions options, List<MermaidDiagnostic>? diagnostics) {
		String? name = null;
		if (((animation == null) || (!options.enabled)) || ((name = options.ending) == null)) {
			return animation;
		}
		if (animation!.endings.length == 0) {
			if (diagnostics != null) {
				diagnostics!.add(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(1, "The animation has no endings, so AnimationOptions.Ending '${name!}' does not apply.", 0, 0));
			}
			return animation!;
		}
		int index = AnimationEndings.index(animation!, name!);
		if (index < 0) {
			List<String?> quoted = List<String?>.filled(animation!.endings.length, null);
			for (int i = 0; i < quoted.length; i++) {
				quoted[i] = "'${animation!.endings[i].name}'";
			}
			String names = StringJoin.joinStringStringArray(", ", quoted);
			if (diagnostics != null) {
				diagnostics!.add(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(1, "The animation has no ending named '${name!}', so it plays '${animation!.endings[0].name}'. Its endings are ${names}.", 0, 0));
			}
			return animation!;
		}
		if (index == 0) {
			return animation!;
		}
		DiagramAnimation t3128_new = animation!.endings[index].animation.copy();
		t3128_new.endings = animation!.endings;
		t3128_new.problems = animation!.problems;
		t3128_new.playing = index;
		return t3128_new;
	}

	static List<(int, DiagramAnimation)> others(DiagramAnimation played) {
		List<(int, DiagramAnimation)> others = <(int, DiagramAnimation)>[];
		for (int i = 0; i < played.endings.length; i++) {
			if (i != played.playing) {
				DiagramAnimation other = played.endings[i].animation.copy();
				other.endings = played.endings;
				other.playing = i;
				others.add((i, other));
			}
		}
		return others;
	}

	static int index(DiagramAnimation animation, String name) {
		for (int i = 0; i < animation.endings.length; i++) {
			if (animation.endings[i].name == name) {
				return i;
			}
		}
		return -1;
	}
}
