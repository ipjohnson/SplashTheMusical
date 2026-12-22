// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimationReaderWalkAct {
	late final ScreenControl control;
	bool types = false;
	String? text = null;
	AnimationReaderNode node = AnimationReaderNode();
	TimeSpan start = TimeSpan();
	TimeSpan arrive = TimeSpan();
	TimeSpan click = TimeSpan();
	final List<TimeSpan> characters = <TimeSpan>[];
	TimeSpan typed = TimeSpan();
	TimeSpan shows = TimeSpan();
	TimeSpan after = TimeSpan();
	TimeSpan end = TimeSpan();
	final List<(TimeSpan, ScreenControl)> tabs = <(TimeSpan, ScreenControl)>[];

	AnimationReaderWalkAct(ScreenControl control, bool types, String? text) {
		this.control = control;
		this.types = types;
		this.text = text;
	}

	void place(TimeSpan begin, double factor) {
		TimeSpan at(TimeSpan t) => TimeSpan.addition(begin, (factor == 1.0) ? t : TimeSpan.fromTicks(MathRound.roundDouble((t.ticks.toDouble()) * factor).toInt()));
		TimeSpan t4731_d = at(this.start);
		TimeSpan t4732_d = at(this.arrive);
		TimeSpan t4733_d = at(this.click);
		TimeSpan t4734_d = at(this.typed);
		TimeSpan t4735_d = at(this.shows);
		TimeSpan t4736_d = at(this.after);
		TimeSpan t4737_d = at(this.end);
		this.start = t4731_d;
		this.arrive = t4732_d;
		this.click = t4733_d;
		this.typed = t4734_d;
		this.shows = t4735_d;
		this.after = t4736_d;
		this.end = t4737_d;
		for (int i = 0; i < this.characters.length; i++) {
			this.characters[i] = at(this.characters[i]);
		}
		for (int i = 0; i < this.tabs.length; i++) {
			this.tabs[i] = (at(this.tabs[i].$1), this.tabs[i].$2);
		}
	}
}
