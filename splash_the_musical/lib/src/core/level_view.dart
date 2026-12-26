// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LevelView {
	late LevelTrail trail;
	late LevelFrame frame;
	int page = 0;
	int filter = 0;

	LevelView(LevelTrail Trail, LevelFrame Frame, int Page, int Filter) {
		this.trail = Trail;
		this.frame = Frame;
		this.page = Page;
		this.filter = Filter;
	}

	LevelView._copy(LevelView other) {
		this.trail = other.trail;
		this.frame = other.frame;
		this.page = other.page;
		this.filter = other.filter;
	}

	LevelView copy() {
		return LevelView._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is LevelView && this.trail == other.trail && this.frame == other.frame && this.page == other.page && this.filter == other.filter;
	}

	@override
	int get hashCode => Object.hash(this.trail, this.frame, this.page, this.filter);

	static LevelView resolve(LevelTree tree, LevelFrame frame, LevelChoice? choice, String? focus, List<MermaidDiagnostic>? diagnostics) {
		LevelTrail trail = LevelTrail.resolve(tree, ((choice == null) ? null : choice!.focus) ?? focus, diagnostics);
		Level level = trail.level;
		int shown = level.defaultFilter;
		String? name = null;
		if ((name = (choice == null) ? null : choice!.filter) != null) {
			int found = -1;
			for (int i = 0; (i < level.filters.length) && (found < 0); i++) {
				if (level.filters[i].name == name!) {
					found = i;
				}
			}
			if (found >= 0) {
				shown = found;
			} else {
				String why = (level.filters.length == 0) ? "${level.crumbText} has no switch" : "The switch of ${level.crumbText} has no filter '${name!}'";
				if (diagnostics != null) {
					diagnostics!.add(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(1, "${why}, so the filter it shows first is drawn.", 0, 0));
				}
			}
		}
		LevelPage page = LevelPage.of(level.rowsOf(shown).length, frame.rows, ((choice == null) ? null : choice!.page) ?? 0);
		return LevelView(trail, frame, page.index, shown);
	}

	DiagramLevel describe(String svgId) {
		Level level = this.trail.level;
		List<DiagramCrumb?> crumbs = List<DiagramCrumb?>.filled(this.trail.depth + 1, null);
		for (int d = 0; d < this.trail.depth; d++) {
			Level above = this.trail.levelAt(d);
			List<LevelRow> rows = above.rowsOf(above.defaultFilter);
			int page = 0;
			for (int i = 0; i < rows.length; i++) {
				if (identical(rows[i], this.trail.rowAt(d))) {
					page = LevelPage.holding(rows.length, this.frame.rows, i).index;
					break;
				}
			}
			crumbs[d] = DiagramCrumb(above.crumbText, this.trail.up(d).focus(), page);
		}
		crumbs[this.trail.depth] = DiagramCrumb(level.crumbText, this.trail.focus(), this.page);
		List<DiagramLevelRow?> described = List<DiagramLevelRow?>.filled(level.rows.length, null);
		for (int i = 0; i < described.length; i++) {
			LevelRow row = level.rows[i];
			described[i] = DiagramLevelRow(row.name, this.trail.tree.opens(row) ? this.trail.focusThrough(row) : null);
		}
		List<DiagramLevelFilter?> filters = List<DiagramLevelFilter?>.filled(level.filters.length, null);
		for (int f = 0; f < filters.length; f++) {
			List<int> kept = <int>[];
			for (int i = 0; i < level.rows.length; i++) {
				if (level.filters[f].includes(level.rows[i])) {
					kept.add(i);
				}
			}
			filters[f] = DiagramLevelFilter(level.filters[f].name, kept);
		}
		int pages = LevelPage.of(level.rowsOf(this.filter).length, this.frame.rows, this.page).pages;
		return DiagramLevel(svgId, this.trail.focus(), crumbs.cast<DiagramCrumb>(), described.cast<DiagramLevelRow>(), filters.cast<DiagramLevelFilter>(), (filters.length == 0) ? (-1) : this.filter, this.page, pages, this.frame.rows, this.frame.width, this.frame.height, 28.0);
	}
}
