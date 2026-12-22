// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class PwtTableGrid {
	late final List<PwtBox?> rows;
	late final Int32List firstCell;
	late final List<PwtBox?> cells;
	late final Int32List rowOf;
	late final Int32List start;
	late final Int32List span;
	int columns = 0;
	int _addedRows = 0;
	int _addedCells = 0;

	PwtTableGrid(int rows, int cells) {
		this.rows = List<PwtBox?>.filled(rows, null);
		this.firstCell = Int32List(rows + 1);
		this.cells = List<PwtBox?>.filled(cells, null);
		this.rowOf = Int32List(cells);
		this.start = Int32List(cells);
		this.span = Int32List(cells);
	}

	static PwtTableGrid of(PwtBox table) {
		int rows = 0;
		int cells = 0;
		for (int i = 0; i < table.children.length; i++) {
			PwtBox? child = table.children[i];
			if (!child!.inFlow) {
				continue;
			}
			if (!child!.rowGroup) {
				rows++;
				cells += PwtTableGrid.cellCount(child!);
				continue;
			}
			for (int j = 0; j < child!.children.length; j++) {
				if (child!.children[j]!.inFlow) {
					rows++;
					cells += PwtTableGrid.cellCount(child!.children[j]!);
				}
			}
		}
		PwtTableGrid grid = PwtTableGrid(rows, cells);
		for (int i = 0; i < table.children.length; i++) {
			PwtBox? child = table.children[i];
			if (!child!.inFlow) {
				continue;
			}
			if (!child!.rowGroup) {
				grid.add(child!);
				continue;
			}
			for (int j = 0; j < child!.children.length; j++) {
				if (child!.children[j]!.inFlow) {
					grid.add(child!.children[j]!);
				}
			}
		}
		grid.firstCell[rows] = cells;
		return grid;
	}

	static int cellCount(PwtBox row) {
		int cells = 0;
		for (int j = 0; j < row.children.length; j++) {
			if (row.children[j]!.inFlow) {
				cells++;
			}
		}
		return cells;
	}

	void add(PwtBox row) {
		this.rows[this._addedRows] = row;
		this.firstCell[this._addedRows] = this._addedCells;
		int column = 0;
		for (int j = 0; j < row.children.length; j++) {
			PwtBox? cell = row.children[j];
			if (!cell!.inFlow) {
				continue;
			}
			int span = math.max(1, cell!.columnSpan);
			this.cells[this._addedCells] = cell!;
			this.rowOf[this._addedCells] = this._addedRows;
			this.start[this._addedCells] = column;
			this.span[this._addedCells] = span;
			column += span;
			this._addedCells++;
		}
		this.columns = math.max(this.columns, column);
		this._addedRows++;
	}
}
