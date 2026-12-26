// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

final class DrillMove {
	int kind = 0;
	late String focus;
	int page = 0;
	String? filter = null;
	int depth = 0;

	DrillMove(int Kind, String Focus, int Page, String? Filter, int Depth) {
		this.kind = Kind;
		this.focus = Focus;
		this.page = Page;
		this.filter = Filter;
		this.depth = Depth;
	}

	DrillMove._copy(DrillMove other) {
		this.kind = other.kind;
		this.focus = other.focus;
		this.page = other.page;
		this.filter = other.filter;
		this.depth = other.depth;
	}

	DrillMove copy() {
		return DrillMove._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is DrillMove && this.kind == other.kind && this.focus == other.focus && this.page == other.page && this.filter == other.filter && this.depth == other.depth;
	}

	@override
	int get hashCode => Object.hash(this.kind, this.focus, this.page, this.filter, this.depth);

	ViewerRequest request(ViewerRequest request) {
		ViewerRequest t22982_new = request.copy();
		t22982_new.focus = this.focus;
		t22982_new.levelPage = this.page;
		t22982_new.levelFilter = this.filter;
		return t22982_new;
	}
}
