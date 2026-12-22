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
		List<(String, List<CssDeclaration?>)> t20940_l = frames;
		int t20941_n = t20940_l.length;
		for (int t20942_i = 0; t20942_i < t20941_n; t20942_i++) {
			(String, List<CssDeclaration?>) t20943_e = t20940_l[t20942_i];
			String frame = t20943_e.$1;
			{
				bool t20946_b = !((frame! == "from") || (frame! == "to"));
				if (t20946_b) {
					bool t20945_b = frame!.endsWith(String.fromCharCode(37));
					if (t20945_b) {
						int t20944_b = frame!.length - 1;
						t20945_b = doubleTryParse(frame!.substring(0, 0 + t20944_b), 231, Float64List(1));
					}
					t20946_b = !t20945_b;
				}
				if (t20946_b) {
					throw ArgumentError("ArgumentException");
				}
			}
		}
		this.name = name;
		List<(String, List<CssDeclaration>)?> kept = List<(String, List<CssDeclaration>)?>.filled(frames.length, null);
		for (int i = 0; i < frames.length; i++) {
			List<CssDeclaration> declarations = <CssDeclaration>[];
			List<CssDeclaration?> t20947_a = frames[i].$2;
			int t20948_o = 0;
			int t20949_n = frames[i].$2.length;
			for (int t20950_i = 0; t20950_i < t20949_n; t20950_i++) {
				CssDeclaration? declaration = t20947_a[t20948_o + t20950_i];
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
