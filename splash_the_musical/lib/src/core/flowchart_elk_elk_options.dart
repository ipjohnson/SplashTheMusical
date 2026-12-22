// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartElkElkOptions extends ReadOnlyMap<String, String> {
	static final List<(String, String)?> CenterLabel = FlowchartElkElkOptions.buildCenterLabel();
	static final List<(String, String)?> TailLabel = FlowchartElkElkOptions.buildTailLabel();
	static final List<(String, String)?> HeadLabel = FlowchartElkElkOptions.buildHeadLabel();
	static final FlowchartElkElkOptions Center = FlowchartElkElkOptions(FlowchartElkElkOptions.CenterLabel.cast<(String, String?)>());
	static final FlowchartElkElkOptions Tail = FlowchartElkElkOptions(FlowchartElkElkOptions.TailLabel.cast<(String, String?)>());
	static final FlowchartElkElkOptions Head = FlowchartElkElkOptions(FlowchartElkElkOptions.HeadLabel.cast<(String, String?)>());

	FlowchartElkElkOptions(List<(String, String?)> options) : super(FlowchartElkElkOptions.engine(options)) {
	}

	static List<(String, String)?> buildCenterLabel() {
		return <(String, String)?>[("edgeLabels.inline", "true"), ("edgeLabels.placement", "CENTER")];
	}

	static List<(String, String)?> buildTailLabel() {
		return <(String, String)?>[("edgeLabels.placement", "TAIL")];
	}

	static List<(String, String)?> buildHeadLabel() {
		return <(String, String)?>[("edgeLabels.placement", "HEAD")];
	}

	static Map<String, String> engine(List<(String, String?)> options) {
		Map<String, String> engine = <String, String>{};
		for (int i = 0; i < options.length; i++) {
			String key = options[i].$1;
			String? value = options[i].$2;
			if ((value != null) && (FlowchartElkElkOptions.lastIndexOf(options, key) == i)) {
				dictionaryAdd(engine, key, value!);
			}
		}
		return engine;
	}

	static int lastIndexOf(List<(String, String?)> options, String key) {
		for (int i = options.length - 1; i >= 0; i--) {
			if (options[i].$1 == key) {
				return i;
			}
		}
		return -1;
	}
}
