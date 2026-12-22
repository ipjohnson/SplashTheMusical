// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class JourneyLayoutStepCollapsedWidth {
	late ITextMeasurer measurer;
	late FontSpec font;
	String? _last = null;
	bool _space = false;
	double width = 0.0;

	JourneyLayoutStepCollapsedWidth.ofITextMeasurerFontSpec(ITextMeasurer measurer, FontSpec font) {
		this.measurer = measurer;
		this.font = font;
	}

	JourneyLayoutStepCollapsedWidth();

	JourneyLayoutStepCollapsedWidth._copy(JourneyLayoutStepCollapsedWidth other) {
		this.measurer = other.measurer;
		this.font = other.font;
		this._last = other._last;
		this._space = other._space;
		this.width = other.width;
	}

	JourneyLayoutStepCollapsedWidth copy() {
		return JourneyLayoutStepCollapsedWidth._copy(this);
	}

	double get widthWithHyphen {
		return this.width + this.added("-");
	}

	void append(String text) {
		String t12769_t = text;
		int t12770_i = 0;
		while (t12770_i < t12769_t.length) {
			Rune rune = Rune.enumeratedAt(t12769_t, t12770_i);
			t12770_i = t12770_i + rune.utf16SequenceLength;
			{
				int t12771_p;
				if (((((t12771_p = rune.value) == 32) || (t12771_p == 9)) || (t12771_p == 10)) || (t12771_p == 13)) {
					this._space = this._last != null;
					continue;
				}
				String next = rune.toUtf16String();
				this.width += this.added(next);
				this._last = next;
				this._space = false;
			}
		}
	}

	double added(String next) {
		return (this._last == null) ? this.measure(next) : (this.measure(this._space ? "${this._last!} ${next}" : "${this._last!}${next}") - this.measure(this._last!));
	}

	double measure(String text) {
		return this.measurer.measure(chars(text), 0, text.length, this.font).width;
	}
}
