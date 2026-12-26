// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class CssKeyframesRule extends CssRule {
	late final String name;
	late final List<(String, List<CssDeclaration>)> frames;

	CssKeyframesRule(String name, List<(String, List<CssDeclaration?>)> frames) {
		if (name == null) {
			throw ArgumentError("ArgumentNullException: name");
		}
		if (frames == null) {
			throw ArgumentError("ArgumentNullException: frames");
		}
		if (!CssText.isIdentifier(chars(name), 0, name.length)) {
			throw ArgumentError("ArgumentException");
		}
		List<(String, List<CssDeclaration?>)> t21886_l = frames;
		int t21887_n = t21886_l.length;
		for (int t21888_i = 0; t21888_i < t21887_n; t21888_i++) {
			(String, List<CssDeclaration?>) t21889_e = t21886_l[t21888_i];
			String frame = t21889_e.$1;
			{
				bool t21892_b = !((frame! == "from") || (frame! == "to"));
				if (t21892_b) {
					bool t21891_b = frame!.endsWith(String.fromCharCode(37));
					if (t21891_b) {
						int t21890_b = frame!.length - 1;
						t21891_b = doubleTryParse(frame!.substring(0, 0 + t21890_b), 231, Float64List(1));
					}
					t21892_b = !t21891_b;
				}
				if (t21892_b) {
					throw ArgumentError("ArgumentException");
				}
			}
		}
		this.name = name;
		List<(String, List<CssDeclaration>)?> kept = List<(String, List<CssDeclaration>)?>.filled(frames.length, null);
		for (int i = 0; i < frames.length; i++) {
			List<CssDeclaration> declarations = <CssDeclaration>[];
			List<CssDeclaration?> t21893_a = frames[i].$2;
			int t21894_o = 0;
			int t21895_n = frames[i].$2.length;
			for (int t21896_i = 0; t21896_i < t21895_n; t21896_i++) {
				CssDeclaration? declaration = t21893_a[t21894_o + t21896_i];
				{
					if (declaration != null) {
						declarations.add(declaration!);
					}
				}
			}
			kept[i] = (frames[i].$1, declarations);
		}
		this.frames = kept.cast<(String, List<CssDeclaration>)>();
	}
}
