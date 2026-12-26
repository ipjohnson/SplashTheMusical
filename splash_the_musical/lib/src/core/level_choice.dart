// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LevelChoice {
	String? focus = null;
	int? page = null;
	String? filter = null;

	LevelChoice(String? Focus, int? Page, String? Filter) {
		this.focus = Focus;
		this.page = Page;
		this.filter = Filter;
	}

	LevelChoice._copy(LevelChoice other) {
		this.focus = other.focus;
		this.page = other.page;
		this.filter = other.filter;
	}

	LevelChoice copy() {
		return LevelChoice._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is LevelChoice && this.focus == other.focus && this.page == other.page && this.filter == other.filter;
	}

	@override
	int get hashCode => Object.hash(this.focus, this.page, this.filter);

	static LevelChoice? of(RenderOptions? options) {
		return ((options == null) || (((options!.focus == null) && (options!.levelPage == null)) && (options!.levelFilter == null))) ? null : (LevelChoice(options!.focus, options!.levelPage, options!.levelFilter));
	}
}
