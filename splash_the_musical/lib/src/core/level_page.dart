// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class LevelPage {
	int index = 0;
	int pages = 0;
	int first = 0;
	int count = 0;
	int total = 0;

	LevelPage.ofIntIntIntIntInt(int Index, int Pages, int First, int Count, int Total) {
		this.index = Index;
		this.pages = Pages;
		this.first = First;
		this.count = Count;
		this.total = Total;
	}

	LevelPage();

	LevelPage._copy(LevelPage other) {
		this.index = other.index;
		this.pages = other.pages;
		this.first = other.first;
		this.count = other.count;
		this.total = other.total;
	}

	LevelPage copy() {
		return LevelPage._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is LevelPage && this.index == other.index && this.pages == other.pages && this.first == other.first && this.count == other.count && this.total == other.total;
	}

	@override
	int get hashCode => Object.hash(this.index, this.pages, this.first, this.count, this.total);

	bool get hasPrevious {
		return this.index > 0;
	}

	bool get hasNext {
		return this.index < (this.pages - 1);
	}

	String get label {
		return (this.total == 0) ? "0 of 0" : "${this.first + 1}\u2013${this.first + this.count} of ${this.total}";
	}

	static LevelPage of(int total, int rowsPerPage, int index) {
		if (rowsPerPage < 1) {
			throw ArgumentError("ArgumentOutOfRangeException: rowsPerPage");
		}
		if (total < 0) {
			throw ArgumentError("ArgumentOutOfRangeException: total");
		}
		int pages = (total == 0) ? 1 : (((total - 1) ~/ rowsPerPage) + 1);
		int page = (index < 0) ? 0 : ((index >= pages) ? (pages - 1) : index);
		int first = page * rowsPerPage;
		int count = math.min(rowsPerPage, total - first);
		return LevelPage.ofIntIntIntIntInt(page, pages, first, count, total);
	}

	static LevelPage holding(int total, int rowsPerPage, int row) {
		if (row < 0) {
			throw ArgumentError("ArgumentOutOfRangeException: row");
		}
		if (row >= total) {
			throw ArgumentError("ArgumentOutOfRangeException: row");
		}
		if (rowsPerPage < 1) {
			throw ArgumentError("ArgumentOutOfRangeException: rowsPerPage");
		}
		return LevelPage.of(total, rowsPerPage, row ~/ rowsPerPage);
	}
}
