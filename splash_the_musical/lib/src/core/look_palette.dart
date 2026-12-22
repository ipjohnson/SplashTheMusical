// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LookPalette {
	late String background;
	LookPaint node = LookPaint();
	late String nodeText;
	late String text;
	late String line;
	LookPaint group = LookPaint();
	late String groupTitle;
	LookPaint note = LookPaint();
	late String noteText;
	late String lifeline;
	late String activation;
	late String rowEven;
	LookPaint idle = LookPaint();
	LookPaint active = LookPaint();
	LookPaint done = LookPaint();
	LookPaint blocked = LookPaint();

	LookPalette();

	LookPalette._copy(LookPalette other) {
		this.background = other.background;
		this.node = other.node;
		this.nodeText = other.nodeText;
		this.text = other.text;
		this.line = other.line;
		this.group = other.group;
		this.groupTitle = other.groupTitle;
		this.note = other.note;
		this.noteText = other.noteText;
		this.lifeline = other.lifeline;
		this.activation = other.activation;
		this.rowEven = other.rowEven;
		this.idle = other.idle;
		this.active = other.active;
		this.done = other.done;
		this.blocked = other.blocked;
	}

	LookPalette copy() {
		return LookPalette._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is LookPalette && this.background == other.background && this.node == other.node && this.nodeText == other.nodeText && this.text == other.text && this.line == other.line && this.group == other.group && this.groupTitle == other.groupTitle && this.note == other.note && this.noteText == other.noteText && this.lifeline == other.lifeline && this.activation == other.activation && this.rowEven == other.rowEven && this.idle == other.idle && this.active == other.active && this.done == other.done && this.blocked == other.blocked;
	}

	@override
	int get hashCode => Object.hash(this.background, this.node, this.nodeText, this.text, this.line, this.group, this.groupTitle, this.note, this.noteText, this.lifeline, this.activation, this.rowEven, this.idle, this.active, this.done, this.blocked);

	List<(String, String)> colors() {
		List<(String, String)> colors = <(String, String)>[("Background", this.background)];
		List<(String, LookPaint)?> t18927_l = <(String, LookPaint)?>[("Node", this.node), ("Group", this.group), ("Note", this.note), ("Idle", this.idle), ("Active", this.active), ("Done", this.done), ("Blocked", this.blocked)];
		int t18928_n = t18927_l.length;
		for (int t18929_i = 0; t18929_i < t18928_n; t18929_i++) {
			(String, LookPaint) t18930_e = t18927_l[t18929_i]!;
			String name = t18930_e.$1;
			LookPaint paint = t18930_e.$2;
			{
				colors.add(("${name!}.Fill", paint.fill));
				colors.add(("${name!}.Stroke", paint.stroke));
			}
		}
		colors.add(("NodeText", this.nodeText));
		colors.add(("Text", this.text));
		colors.add(("Line", this.line));
		colors.add(("GroupTitle", this.groupTitle));
		colors.add(("NoteText", this.noteText));
		colors.add(("Lifeline", this.lifeline));
		colors.add(("Activation", this.activation));
		colors.add(("RowEven", this.rowEven));
		return colors;
	}
}
