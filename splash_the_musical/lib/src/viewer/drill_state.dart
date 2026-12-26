// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

final class DrillState {
	late final List<DrillStop?> _stops;
	late final DiagramLevel level;

	DrillState(DiagramLevel level, List<DrillStop> stops) {
		this.level = level;
		int depth = (level.crumbs.length > 0) ? (level.crumbs.length - 1) : 0;
		this._stops = List<DrillStop?>.filled(depth, null);
		bool matching = true;
		for (int d = 0; d < depth; d++) {
			DiagramCrumb crumb = level.crumbs[d];
			matching = (matching && (d < stops.length)) && (stops[d].focus == crumb.focus);
			this._stops[d] = matching ? stops[d] : (DrillStop(crumb.focus, crumb.page, null));
		}
	}

	static DrillState from(DiagramLevel level) {
		return DrillState(level, <DrillStop>[]);
	}

	List<DrillStop> get stops {
		return this._stops.cast<DrillStop>();
	}

	int get depth {
		return this._stops.length;
	}

	String? get filter {
		return ((this.level.filter >= 0) && (this.level.filter < this.level.filters.length)) ? this.level.filters[this.level.filter].name : null;
	}

	bool get canGoUp {
		return this._stops.length > 0;
	}

	bool get hasPreviousPage {
		return this.level.page > 0;
	}

	bool get hasNextPage {
		return this.level.page < (this.level.pages - 1);
	}

	bool opens(int row) {
		return ((row >= 0) && (row < this.level.rows.length)) && (this.level.rows[row].focus != null);
	}

	DrillMove? click(String id) {
		String prefix = "${this.level.svgId}-";
		if (!id.startsWith(prefix)) {
			return null;
		}
		String rest = id.substring(prefix.length);
		if (rest == "page-next") {
			return this.nextPage();
		}
		if (rest == "page-previous") {
			return this.previousPage();
		}
		int row = DrillState.index(rest, "row-");
		if (row >= 0) {
			return this.open(row);
		}
		int crumb = DrillState.index(rest, "crumb-");
		if (crumb >= 0) {
			return this.toCrumb(crumb);
		}
		int filter = DrillState.index(rest, "filter-");
		if (filter >= 0) {
			return this.showFilter(filter);
		}
		return null;
	}

	DrillMove? open(int row) {
		return this.opens(row) ? (DrillMove(0, this.level.rows[row].focus!, 0, null, this.depth + 1)) : null;
	}

	DrillMove? up() {
		return this.canGoUp ? this.toCrumb(this.depth - 1) : null;
	}

	DrillMove? toCrumb(int depth) {
		if ((depth < 0) || (depth >= this._stops.length)) {
			return null;
		}
		DrillStop? stop = this._stops[depth];
		return DrillMove(1, stop!.focus, stop!.page, stop!.filter, depth);
	}

	DrillMove? nextPage() {
		return this.hasNextPage ? (DrillMove(2, this.level.focus, this.level.page + 1, this.filter, this.depth)) : null;
	}

	DrillMove? previousPage() {
		return this.hasPreviousPage ? (DrillMove(3, this.level.focus, this.level.page - 1, this.filter, this.depth)) : null;
	}

	DrillMove? showFilter(int filter) {
		return (((filter >= 0) && (filter < this.level.filters.length)) && (filter != this.level.filter)) ? (DrillMove(4, this.level.focus, 0, this.level.filters[filter].name, this.depth)) : null;
	}

	DrillState arrive(DrillMove move, DiagramLevel level) {
		List<DrillStop> stops = <DrillStop>[];
		for (int i = 0; i < this._stops.length; i++) {
			stops.add(this._stops[i]!);
		}
		if (move.kind == 0) {
			stops.add(DrillStop(this.level.focus, this.level.page, this.filter));
		}
		return DrillState(level, stops);
	}

	static int index(String text, String head) {
		if (((!text.startsWith(head)) || (text.length == head.length)) || ((text.length - head.length) > 9)) {
			return -1;
		}
		int value = 0;
		for (int i = head.length; i < text.length; i++) {
			int c = text.codeUnitAt(i);
			if ((c < 48) || (c > 57)) {
				return -1;
			}
			value = (value * 10) + (c - 48);
		}
		return value;
	}
}
