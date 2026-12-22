// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DreadLevelsEngine implements ILayoutEngine {
	static const double Eps = 0.01;
	static const double FixedWidth = 120.0;
	static const double FixedHeight = 60.0;
	static const double DefaultMargin = 16.0;
	static const double DefaultStrip = 12.0;
	static const double HeldWeight = 1000.0;
	static final DreadLevelsEngine instance = DreadLevelsEngine();

	DreadLevelsEngine() {
	}

	String get name {
		return "dread.levels";
	}

	void layoutLayoutGraphCancellationToken(LayoutGraph graph, CancellationToken cancellationToken) {
		this.layoutLayoutGraphDreadConfigIReadOnlyListCancellationToken(graph, null, null, cancellationToken);
	}

	void layoutLayoutGraphDreadConfigIReadOnlyListCancellationToken(LayoutGraph graph, DreadConfig? dread, List<int>? closedGroups, CancellationToken cancellationToken) {
		if (graph == null) {
			throw ArgumentError("ArgumentNullException: graph");
		}
		cancellationToken.throwIfCancellationRequested();
		DreadCheck? check = cancellationToken.canBeCanceled ? (DreadCheck(cancellationToken.throwIfCancellationRequested)) : null;
		List<bool> closed = List<bool>.filled(graph.nodes.length, false);
		if (closedGroups != null) {
			List<int> t8613_l = closedGroups!;
			int t8614_n = t8613_l.length;
			for (int t8615_i = 0; t8615_i < t8614_n; t8615_i++) {
				int v = t8613_l[t8615_i];
				{
					closed[v] = true;
				}
			}
		}
		DreadLevelsEngineRun run = DreadLevelsEngineRun(graph, check, dread, closed);
		run.plan();
		run.lay(-1);
		run.place(-1, 0.0, 0.0);
		run.routes();
		graph.width = run.top.width;
		graph.height = run.top.height;
	}
}
