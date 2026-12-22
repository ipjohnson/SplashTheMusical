// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class PwtTable {

	static void place(PwtBox table, double width, double height, bool definite, IPwtContent content) {
		PwtTableGrid grid = PwtTableGrid.of(table);
		int n = grid.columns;
		PwtBox? caption = table.head();
		double given = math.max(0.0, width - table.frameWidth);
		if (caption != null) {
			given = math.max(given, ((PwtIntrinsic.minWidth(caption!, content) + caption!.marginLeft) + caption!.marginRight) - table.frameWidth);
		}
		Float64List sizes;
		if (PwtTable.isFixed(table)) {
			sizes = PwtTable.fixedColumns(grid, given);
		} else {
			PwtTableColumns columns = PwtTable.autoColumns(grid, content);
			double least = 0.0;
			for (int i = 0; i < n; i++) {
				least += columns.min[i];
			}
			double inner = math.max(given, least);
			sizes = PwtTable.distribute(inner, columns, 0, n, inner, true);
		}
		Float64List x = Float64List(n + 1);
		for (int i = 0; i < n; i++) {
			x[i + 1] = x[i] + sizes[i];
		}
		double innerWidth = math.max(given, x[n]);
		table.boxWidth = innerWidth + table.frameWidth;
		table.topSpace = 0.0;
		if (caption != null) {
			PwtFlex.placeHead(caption!, math.max(0.0, (table.boxWidth - caption!.marginLeft) - caption!.marginRight), content);
			caption!.x = caption!.marginLeft;
			caption!.y = caption!.marginTop;
			table.topSpace = (caption!.marginTop + caption!.boxHeight) + caption!.marginBottom;
		}
		int rows = grid.rows.length;
		int cells = grid.cells.length;
		Float64List rowHeight = Float64List(rows);
		Float64List contentHeight = Float64List(cells);
		for (int r = 0; r < rows; r++) {
			PwtBox? row = grid.rows[r];
			rowHeight[r] = (row!.heightUnit == 1) ? row!.heightValue : 0.0;
		}
		for (int c = 0; c < cells; c++) {
			PwtBox? cell = grid.cells[c];
			PwtFlex.place(cell!, x[grid.start[c] + grid.span[c]] - x[grid.start[c]], 0.0, false, content);
			contentHeight[c] = cell!.boxHeight;
			double cellHeight = (cell!.heightUnit == 1) ? math.max(cell!.boxHeight, cell!.heightValue) : cell!.boxHeight;
			rowHeight[grid.rowOf[c]] = math.max(rowHeight[grid.rowOf[c]], cellHeight);
		}
		double total = 0.0;
		for (int r = 0; r < rows; r++) {
			total += rowHeight[r];
		}
		double extra = definite ? ((height - table.frameHeight) - total) : 0.0;
		if ((extra > 0.0) && (rows > 0)) {
			for (int r = 0; r < rows; r++) {
				rowHeight[r] += (total > 0.0) ? ((extra * rowHeight[r]) / total) : (extra / (rows.toDouble()));
			}
			total += extra;
		}
		table.boxHeight = total + table.frameHeight;
		double y = table.contentTop;
		Float64List rowTop = Float64List(rows);
		for (int r = 0; r < rows; r++) {
			PwtBox? row = grid.rows[r];
			row!.x = table.borderLeft + table.paddingLeft;
			row!.y = y;
			rowTop[r] = y;
			row!.boxWidth = innerWidth;
			row!.boxHeight = rowHeight[r];
			for (int c = grid.firstCell[r]; c < grid.firstCell[r + 1]; c++) {
				PwtBox? cell = grid.cells[c];
				cell!.x = x[grid.start[c]];
				cell!.y = 0.0;
				cell!.boxWidth = x[grid.start[c] + grid.span[c]] - x[grid.start[c]];
				double spare = rowHeight[r] - contentHeight[c];
				double offset = (cell!.verticalAlign == 1) ? (spare / 2.0) : ((cell!.verticalAlign == 2) ? spare : 0.0);
				for (int i = 0; i < cell!.children.length; i++) {
					if (cell!.children[i]!.inFlow) {
						cell!.children[i]!.y += offset;
					}
				}
				cell!.boxHeight = rowHeight[r];
				cell!.placedDefinite = true;
			}
			y += rowHeight[r];
		}
		PwtTable.placeRowGroups(table, grid, rowTop, innerWidth);
	}

	static void placeRowGroups(PwtBox table, PwtTableGrid grid, Float64List rowTop, double innerWidth) {
		int r = 0;
		double y = table.contentTop;
		for (int i = 0; i < table.children.length; i++) {
			PwtBox? child = table.children[i];
			if (!child!.inFlow) {
				continue;
			}
			if (!child!.rowGroup) {
				y = rowTop[r] + grid.rows[r]!.boxHeight;
				r++;
				continue;
			}
			child!.x = table.borderLeft + table.paddingLeft;
			child!.y = (r < grid.rows.length) ? rowTop[r] : y;
			child!.boxWidth = innerWidth;
			double bottom = child!.y;
			for (int j = 0; j < child!.children.length; j++) {
				PwtBox? row = child!.children[j];
				if (!row!.inFlow) {
					continue;
				}
				bottom = rowTop[r] + row!.boxHeight;
				row!.x = 0.0;
				row!.y = rowTop[r] - child!.y;
				r++;
			}
			child!.boxHeight = bottom - child!.y;
			y = bottom;
		}
	}

	static double intrinsic(PwtBox table, IPwtContent content, bool max) {
		PwtTableGrid grid = PwtTableGrid.of(table);
		int n = grid.columns;
		if (PwtTable.isFixed(table)) {
			Float64List fixedSizes = PwtTable.fixedColumns(grid, 0.0);
			double sum = 0.0;
			for (int i = 0; i < n; i++) {
				sum += fixedSizes[i];
			}
			return sum + table.frameWidth;
		}
		PwtTableColumns columns = PwtTable.autoColumns(grid, content);
		double least = 0.0;
		double most = 0.0;
		double percentTotal = 0.0;
		double otherMost = 0.0;
		double estimate = 0.0;
		for (int i = 0; i < n; i++) {
			least += columns.min[i];
			most += columns.max[i];
			if (columns.percent[i] > 0.0) {
				percentTotal += columns.percent[i];
				estimate = math.max(estimate, (columns.max[i] * 100.0) / columns.percent[i]);
			} else {
				otherMost += columns.max[i];
			}
		}
		if ((percentTotal > 0.0) && (percentTotal < 100.0)) {
			estimate = math.max(estimate, (otherMost * 100.0) / (100.0 - percentTotal));
		}
		most = math.max(math.max(most, estimate), least);
		return (max ? most : least) + table.frameWidth;
	}

	static bool isFixed(PwtBox table) {
		return table.fixedLayout && (table.widthUnit != 0);
	}

	static Float64List fixedColumns(PwtTableGrid grid, double inner) {
		int n = grid.columns;
		Float64List sizes = Float64List(n);
		Int32List kind = Int32List(n);
		for (int i = 0; i < n; i++) {
			kind[i] = 2;
		}
		if (grid.rows.length > 0) {
			for (int c = grid.firstCell[0]; c < grid.firstCell[1]; c++) {
				PwtBox? cell = grid.cells[c];
				int span = grid.span[c];
				if (cell!.widthUnit == 0) {
					continue;
				}
				double each = (cell!.widthUnit == 1) ? (cell!.widthValue / (span.toDouble())) : (((cell!.widthValue * inner) / 100.0) / (span.toDouble()));
				for (int i = grid.start[c]; i < (grid.start[c] + span); i++) {
					sizes[i] = math.max(0.0, each);
					kind[i] = (cell!.widthUnit == 1) ? 1 : 0;
				}
			}
		}
		double used = 0.0;
		int autos = 0;
		double constrained = 0.0;
		double percents = 0.0;
		for (int i = 0; i < n; i++) {
			if (kind[i] == 2) {
				autos++;
			} else if (kind[i] == 1) {
				constrained += sizes[i];
			} else {
				percents += sizes[i];
			}
			used += sizes[i];
		}
		double remaining = inner - used;
		if (autos > 0) {
			for (int i = 0; i < n; i++) {
				if (kind[i] == 2) {
					sizes[i] = math.max(0.0, remaining) / (autos.toDouble());
				}
			}
		} else if (remaining > 0.0) {
			int share = (constrained > 0.0) ? 1 : 0;
			double whole = (constrained > 0.0) ? constrained : percents;
			for (int i = 0; i < n; i++) {
				if ((whole > 0.0) && (kind[i] == share)) {
					sizes[i] += (remaining * sizes[i]) / whole;
				} else if (whole == 0.0) {
					sizes[i] = remaining / (n.toDouble());
				}
			}
		}
		return sizes;
	}

	static PwtTableColumns autoColumns(PwtTableGrid grid, IPwtContent content) {
		int n = grid.columns;
		PwtTableColumns columns = PwtTableColumns(n);
		List<bool> seen = List<bool>.filled(n, false);
		int spanning = 0;
		for (int c = 0; c < grid.cells.length; c++) {
			if (grid.span[c] > 1) {
				spanning++;
				continue;
			}
			PwtBox? cell = grid.cells[c];
			int i = grid.start[c];
			double least = PwtTable.cellLeast(cell!, content);
			double most = PwtTable.cellMost(cell!, content, least);
			bool constrained = cell!.widthUnit == 1;
			if (!seen[i]) {
				columns.min[i] = least;
				columns.max[i] = most;
				columns.constrained[i] = constrained;
				seen[i] = true;
			} else {
				columns.min[i] = math.max(columns.min[i], least);
				if (columns.constrained[i]) {
					if (constrained) {
						columns.max[i] = math.max(columns.max[i], most);
					}
				} else if (constrained) {
					columns.max[i] = most;
					columns.constrained[i] = true;
				} else {
					columns.max[i] = math.max(columns.max[i], most);
				}
			}
			if (cell!.widthUnit == 2) {
				columns.percent[i] = math.max(columns.percent[i], cell!.widthValue);
			}
			columns.max[i] = math.max(columns.max[i], columns.min[i]);
		}
		double percentTotal = 0.0;
		for (int i = 0; i < n; i++) {
			if (columns.percent[i] > 0.0) {
				columns.percent[i] = math.max(0.0, math.min(columns.percent[i], 100.0 - percentTotal));
				percentTotal += columns.percent[i];
			}
		}
		if (spanning == 0) {
			return columns;
		}
		Int32List order = Int32List(spanning);
		int count = 0;
		for (int c = 0; c < grid.cells.length; c++) {
			if (grid.span[c] <= 1) {
				continue;
			}
			int at = count;
			while ((at > 0) && (grid.span[order[at - 1]] > grid.span[c])) {
				order[at] = order[at - 1];
				at--;
			}
			order[at] = c;
			count++;
		}
		for (int k = 0; k < spanning; k++) {
			int c = order[k];
			PwtBox? cell = grid.cells[c];
			int start = grid.start[c];
			int end = start + grid.span[c];
			double least = PwtTable.cellLeast(cell!, content);
			double most = PwtTable.cellMost(cell!, content, least);
			Float64List mins = PwtTable.distribute(least, columns, start, end, 0.0, false);
			for (int i = start; i < end; i++) {
				columns.min[i] = math.max(columns.min[i], mins[i - start]);
			}
			Float64List maxes = PwtTable.distribute(most, columns, start, end, 0.0, false);
			for (int i = start; i < end; i++) {
				columns.max[i] = math.max(math.max(columns.max[i], maxes[i - start]), columns.min[i]);
			}
		}
		return columns;
	}

	static Float64List distribute(double target, PwtTableColumns columns, int start, int end, double percentBase, bool percents) {
		int n = end - start;
		Float64List sizes = Float64List(n);
		Float64List share = Float64List(n);
		Int32List kind = Int32List(n);
		double minGuess = 0.0;
		double percentGuess = 0.0;
		double specifiedGuess = 0.0;
		double maxGuess = 0.0;
		for (int i = 0; i < n; i++) {
			int column = start + i;
			double min = columns.min[column];
			double max = columns.max[column];
			minGuess += min;
			if (percents && (columns.percent[column] > 0.0)) {
				kind[i] = 0;
				share[i] = math.max(min, (columns.percent[column] * percentBase) / 100.0);
				percentGuess += share[i];
				specifiedGuess += share[i];
				maxGuess += share[i];
			} else {
				kind[i] = columns.constrained[column] ? 1 : 2;
				percentGuess += min;
				specifiedGuess += (kind[i] == 1) ? max : min;
				maxGuess += max;
			}
		}
		if (target <= minGuess) {
			for (int i = 0; i < n; i++) {
				sizes[i] = columns.min[start + i];
			}
		} else if (target <= percentGuess) {
			double ratio = (target - minGuess) / (percentGuess - minGuess);
			for (int i = 0; i < n; i++) {
				double min = columns.min[start + i];
				sizes[i] = (kind[i] == 0) ? (min + ((share[i] - min) * ratio)) : min;
			}
		} else if (target <= specifiedGuess) {
			double ratio = (target - percentGuess) / (specifiedGuess - percentGuess);
			for (int i = 0; i < n; i++) {
				double min = columns.min[start + i];
				double max = columns.max[start + i];
				sizes[i] = (kind[i] == 0) ? share[i] : ((kind[i] == 1) ? (min + ((max - min) * ratio)) : min);
			}
		} else if (target <= maxGuess) {
			double ratio = (target - specifiedGuess) / (maxGuess - specifiedGuess);
			for (int i = 0; i < n; i++) {
				double min = columns.min[start + i];
				double max = columns.max[start + i];
				sizes[i] = (kind[i] == 0) ? share[i] : ((kind[i] == 1) ? max : (min + ((max - min) * ratio)));
			}
		} else {
			int autos = 0;
			double autoMost = 0.0;
			int constrainedCount = 0;
			double constrainedMost = 0.0;
			double percentTotal = 0.0;
			for (int i = 0; i < n; i++) {
				double max = columns.max[start + i];
				sizes[i] = (kind[i] == 0) ? share[i] : max;
				if (kind[i] == 2) {
					autos++;
					autoMost += max;
				} else if (kind[i] == 1) {
					constrainedCount++;
					constrainedMost += max;
				} else {
					percentTotal += columns.percent[start + i];
				}
			}
			double excess = target - maxGuess;
			for (int i = 0; i < n; i++) {
				double max = columns.max[start + i];
				double part_ = 0.0;
				if (autos > 0) {
					if (kind[i] == 2) {
						part_ = (autoMost > 0.0) ? (max / autoMost) : (1.0 / (autos.toDouble()));
					}
				} else if (constrainedCount > 0) {
					if (kind[i] == 1) {
						part_ = (constrainedMost > 0.0) ? (max / constrainedMost) : (1.0 / (constrainedCount.toDouble()));
					}
				} else if (percentTotal > 0.0) {
					part_ = columns.percent[start + i] / percentTotal;
				}
				sizes[i] += excess * part_;
			}
		}
		return sizes;
	}

	static double cellLeast(PwtBox cell, IPwtContent content) {
		double least = PwtIntrinsic.minWidth(cell, content);
		return (cell.minWidthUnit == 1) ? math.max(least, cell.minWidthValue) : least;
	}

	static double cellMost(PwtBox cell, IPwtContent content, double least) {
		double most = (cell.widthUnit == 1) ? cell.widthValue : PwtIntrinsic.maxWidth(cell, content);
		if (cell.maxWidthUnit == 1) {
			most = math.min(most, cell.maxWidthValue);
		}
		return math.max(least, most);
	}
}
