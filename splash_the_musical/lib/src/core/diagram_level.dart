// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DiagramLevel {
	late String svgId;
	late String focus;
	late List<DiagramCrumb> crumbs;
	late List<DiagramLevelRow> rows;
	late List<DiagramLevelFilter> filters;
	int filter = 0;
	int page = 0;
	int pages = 0;
	int rowsPerPage = 0;
	double width = 0.0;
	double height = 0.0;
	double barHeight = 0.0;

	DiagramLevel(String SvgId, String Focus, List<DiagramCrumb> Crumbs, List<DiagramLevelRow> Rows, List<DiagramLevelFilter> Filters, int Filter, int Page, int Pages, int RowsPerPage, double Width, double Height, double BarHeight) {
		this.svgId = SvgId;
		this.focus = Focus;
		this.crumbs = Crumbs;
		this.rows = Rows;
		this.filters = Filters;
		this.filter = Filter;
		this.page = Page;
		this.pages = Pages;
		this.rowsPerPage = RowsPerPage;
		this.width = Width;
		this.height = Height;
		this.barHeight = BarHeight;
	}

	DiagramLevel._copy(DiagramLevel other) {
		this.svgId = other.svgId;
		this.focus = other.focus;
		this.crumbs = other.crumbs;
		this.rows = other.rows;
		this.filters = other.filters;
		this.filter = other.filter;
		this.page = other.page;
		this.pages = other.pages;
		this.rowsPerPage = other.rowsPerPage;
		this.width = other.width;
		this.height = other.height;
		this.barHeight = other.barHeight;
	}

	DiagramLevel copy() {
		return DiagramLevel._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is DiagramLevel && this.svgId == other.svgId && this.focus == other.focus && this.crumbs == other.crumbs && this.rows == other.rows && this.filters == other.filters && this.filter == other.filter && this.page == other.page && this.pages == other.pages && this.rowsPerPage == other.rowsPerPage && (this.width == other.width || (this.width.isNaN && other.width.isNaN)) && (this.height == other.height || (this.height.isNaN && other.height.isNaN)) && (this.barHeight == other.barHeight || (this.barHeight.isNaN && other.barHeight.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.svgId, this.focus, this.crumbs, this.rows, this.filters, this.filter, this.page, this.pages, this.rowsPerPage, this.width, this.height, this.barHeight);
}
