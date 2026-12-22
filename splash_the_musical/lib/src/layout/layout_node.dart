// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class LayoutNode {
	double width = 0.0;
	double height = 0.0;
	String? dummy = null;
	double rank = double.nan;
	int borderTop = -1;
	int borderBottom = -1;
	double minRank = double.nan;
	double maxRank = double.nan;
	int proxyEdge = -1;
	List<SelfEdge>? selfEdges = null;
	SelfEdge? selfEdge = null;
	int edgeObj = -1;
	LayoutEdge? edgeLabel = null;
	String? labelPos = null;
	Int32List? borderLeft = null;
	Int32List? borderRight = null;
	String? borderType = null;
	int order = -1;
	double x = double.nan;
	double y = double.nan;

	bool get hasRank {
		return !this.rank.isNaN;
	}
}
