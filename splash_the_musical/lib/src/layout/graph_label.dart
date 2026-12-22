// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class GraphLabel {
	String rankDir = "tb";
	double nodeSep = 50.0;
	double edgeSep = 20.0;
	double rankSep = 50.0;
	double? marginX = null;
	double? marginY = null;
	String? align = null;
	String? acyclicer = null;
	String? ranker = null;
	int nestingRoot = -1;
	double nodeRankFactor = double.nan;
	double maxRank = double.nan;
	final List<int> dummyChains = <int>[];
	double width = double.nan;
	double height = double.nan;
}
