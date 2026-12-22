// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class LayoutGraph extends Graph<LayoutNode, LayoutEdge> {
	late GraphLabel label;
	late UniqueIds ids;
	DagreScratch? _scratch = null;

	LayoutGraph(GraphLabel label, UniqueIds ids, bool multigraph, bool compound) : super(true, multigraph, compound, 16) {
		this.label = label;
		this.ids = ids;
	}

	DagreScratch get scratch {
		return this._scratch = this._scratch ?? DagreScratch.unpooled();
	}

	set scratch(DagreScratch value) {
		this._scratch = value;
	}

	void resetGraphLabelUniqueIdsBoolBoolDagreScratchLayoutCheck(GraphLabel label, UniqueIds ids, bool multigraph, bool compound, DagreScratch scratch, LayoutCheck check) {
		this.resetBoolBoolBool(true, multigraph, compound);
		this.label = label;
		this.ids = ids;
		this.scratch = scratch;
		this.check = check;
	}
}
