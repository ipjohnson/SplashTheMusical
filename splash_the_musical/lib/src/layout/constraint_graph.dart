// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class ConstraintGraph extends Graph<ConstraintLabel, ConstraintLabel> {
	final ConstraintLabel _label = ConstraintLabel();
	final HandleMap _handles = HandleMap();
	Int32List _sources = Int32List.fromList([]);

	ConstraintGraph() : super(true, false, false, 16) {
	}

	ConstraintGraph start(int count) {
		this.resetBoolBoolBool(true, false, false);
		this._handles.start(count);
		return this;
	}

	int source(int v) {
		return this._sources[v];
	}

	void setEdgeLayerGraphIntInt(LayerGraph g, int v, int w) {
		this.setEdgeIntIntTEdgeString(this.ensureLayerGraphInt(g, v), this.ensureLayerGraphInt(g, w), this._label, null);
	}

	int ensureLayerGraphInt(LayerGraph g, int lv) {
		int source = g.source(lv);
		int v = this._handles.getItem(source);
		if (v >= 0) {
			return v;
		}
		v = this.addNode(g.name(lv), g.arrayIndex(lv), this._label);
		this._handles.setItem(source, v);
		if (v >= this._sources.length) {
			int t818_b = math.max(v + 1, this._sources.length * 2);
			if (t818_b < 0) {
				throw ArgumentError("ArgumentOutOfRangeException: newSize");
			}
			if (this._sources.length != t818_b) {
				Int32List t819_resized = Int32List(t818_b);
				t819_resized.setRange(0, (t818_b < this._sources.length) ? t818_b : this._sources.length, this._sources, 0);
				this._sources = t819_resized;
			}
		}
		this._sources[v] = source;
		return v;
	}
}
