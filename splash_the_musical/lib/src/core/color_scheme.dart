// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ColorScheme {
	late String background;
	late String foreground;
	String? accent = null;
	String? line = null;
	String? muted = null;

	ColorScheme(String Background, String Foreground) {
		this.background = Background;
		this.foreground = Foreground;
	}

	ColorScheme._copy(ColorScheme other) {
		this.background = other.background;
		this.foreground = other.foreground;
		this.accent = other.accent;
		this.line = other.line;
		this.muted = other.muted;
	}

	ColorScheme copy() {
		return ColorScheme._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ColorScheme && this.background == other.background && this.foreground == other.foreground && this.accent == other.accent && this.line == other.line && this.muted == other.muted;
	}

	@override
	int get hashCode => Object.hash(this.background, this.foreground, this.accent, this.line, this.muted);
}
