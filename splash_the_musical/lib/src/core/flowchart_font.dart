// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartFont {
	late final ITextMeasurer measurer;
	late final String family;
	double size = 0.0;
	Checkpoint checkpoint = Checkpoint();
	bool bold = false;

	FlowchartFont(ITextMeasurer measurer, String family, double size) {
		this.measurer = measurer;
		this.family = family;
		this.size = size;
	}

	double width(LabelRun run) {
		return this.measurer.measure(chars(run.text), 0, run.text.length, FontSpec.ofStringDoubleIntFontStyle(this.family, this.size, (run.bold || this.bold) ? 700 : 400, run.italic ? 1 : 0)).width;
	}

	TextMetrics metrics(String text) {
		return this.measurer.measure(chars(text), 0, text.length, FontSpec.ofStringDoubleIntFontStyle(this.family, this.size, 400, 0));
	}
}
