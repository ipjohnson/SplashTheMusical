// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class PwtGrid {

	static void place(PwtBox grid, double width, double height, bool definite, IPwtContent content) {
		double innerWidth = math.max(0.0, width - grid.frameWidth);
		List<PwtBox?> items = PwtGrid.items(grid);
		int count = items.length;
		int n = PwtGrid.tracks(grid);
		Int32List start = Int32List(count);
		Int32List span = Int32List(count);
		Int32List rowOf = Int32List(count);
		int rows = PwtGrid.arrange(grid, items, n, start, span, rowOf);
		Float64List sizes = PwtGrid.columns(grid, items, start, span, n, innerWidth, content);
		Float64List x = Float64List(n + 1);
		for (int t = 0; t < n; t++) {
			x[t + 1] = (x[t] + sizes[t]) + grid.columnGap;
		}
		Float64List widths = Float64List(count);
		Float64List heights = Float64List(count);
		Float64List rowHeight = Float64List(rows);
		for (int i = 0; i < count; i++) {
			PwtBox? item = items[i];
			double area = PwtGrid.area(x, start[i], span[i], grid.columnGap);
			widths[i] = PwtGrid.itemWidth(item!, area, content);
			if (item!.heightUnit == 1) {
				heights[i] = item!.heightValue;
			} else {
				PwtFlex.place(item!, widths[i], 0.0, false, content);
				heights[i] = item!.boxHeight;
			}
			heights[i] = PwtGrid.clampHeight(item!, heights[i]);
			rowHeight[rowOf[i]] = math.max(rowHeight[rowOf[i]], (heights[i] + item!.marginTop) + item!.marginBottom);
		}
		double total = (rows > 1) ? (grid.rowGap * ((rows - 1).toDouble())) : 0.0;
		for (int r = 0; r < rows; r++) {
			total += rowHeight[r];
		}
		if (definite) {
			double extra = (height - grid.frameHeight) - total;
			for (int r = 0; (r < rows) && (extra > 0.0); r++) {
				rowHeight[r] += extra / (rows.toDouble());
			}
			grid.boxHeight = height;
		} else {
			grid.boxHeight = total + grid.frameHeight;
		}
		Float64List y = Float64List(rows + 1);
		for (int r = 0; r < rows; r++) {
			y[r + 1] = (y[r] + rowHeight[r]) + grid.rowGap;
		}
		double left = grid.borderLeft + grid.paddingLeft;
		double top = grid.contentTop;
		for (int i = 0; i < count; i++) {
			PwtBox? item = items[i];
			double line = rowHeight[rowOf[i]];
			bool autoY = item!.marginTopAuto || item!.marginBottomAuto;
			int align = (item!.alignSelf == 0) ? grid.alignItems : item!.alignSelf;
			if (((item!.heightUnit != 1) && (align == 1)) && (!autoY)) {
				heights[i] = PwtGrid.clampHeight(item!, (line - item!.marginTop) - item!.marginBottom);
			}
			double spareX = ((PwtGrid.area(x, start[i], span[i], grid.columnGap) - widths[i]) - item!.marginLeft) - item!.marginRight;
			double spareY = ((line - heights[i]) - item!.marginTop) - item!.marginBottom;
			double offsetX = PwtGrid.offset(spareX, item!.marginLeftAuto, item!.marginRightAuto, 2);
			double offsetY = PwtGrid.offset(spareY, item!.marginTopAuto, item!.marginBottomAuto, align);
			item!.x = ((left + x[start[i]]) + item!.marginLeft) + offsetX;
			item!.y = ((top + y[rowOf[i]]) + item!.marginTop) + offsetY;
			PwtFlex.place(item!, widths[i], heights[i], true, content);
		}
	}

	static double intrinsic(PwtBox grid, IPwtContent content, bool max) {
		List<PwtBox?> items = PwtGrid.items(grid);
		int count = items.length;
		int n = PwtGrid.tracks(grid);
		Int32List start = Int32List(count);
		Int32List span = Int32List(count);
		Int32List rowOf = Int32List(count);
		PwtGrid.arrange(grid, items, n, start, span, rowOf);
		Float64List sizes = PwtGrid.bases(grid, items, start, span, n, 0.0, false, content);
		if (max) {
			double fraction = 0.0;
			for (int t = 0; t < n; t++) {
				if (PwtGrid.isFlexible(grid, t)) {
					double factor = PwtGrid.factor(grid, t);
					fraction = math.max(fraction, (factor > 1.0) ? (sizes[t] / factor) : sizes[t]);
				}
			}
			for (int i = 0; i < count; i++) {
				double fixedWidth = grid.columnGap * ((span[i] - 1).toDouble());
				double factors = 0.0;
				for (int t = start[i]; t < (start[i] + span[i]); t++) {
					if (PwtGrid.isFlexible(grid, t)) {
						factors += PwtGrid.factor(grid, t);
					} else {
						fixedWidth += sizes[t];
					}
				}
				if (factors > 0.0) {
					fraction = math.max(fraction, (PwtGrid.maxContribution(items[i]!, content) - fixedWidth) / math.max(1.0, factors));
				}
			}
			for (int t = 0; t < n; t++) {
				if (PwtGrid.isFlexible(grid, t)) {
					sizes[t] = math.max(sizes[t], fraction * PwtGrid.factor(grid, t));
				}
			}
		}
		double width = grid.columnGap * ((n - 1).toDouble());
		for (int t = 0; t < n; t++) {
			width += sizes[t];
		}
		return width + grid.frameWidth;
	}

	static int tracks(PwtBox grid) {
		return math.max(1, grid.gridColumnUnits.length);
	}

	static bool isFlexible(PwtBox grid, int track) {
		return (grid.gridColumnUnits.length == 0) || (grid.gridColumnUnits[track] == 3);
	}

	static double factor(PwtBox grid, int track) {
		return (grid.gridColumnUnits.length == 0) ? 1.0 : grid.gridColumnValues[track];
	}

	static List<PwtBox?> items(PwtBox grid) {
		int count = 0;
		for (int i = 0; i < grid.children.length; i++) {
			if (grid.children[i]!.inFlow) {
				count++;
			}
		}
		List<PwtBox?> items = List<PwtBox?>.filled(count, null);
		count = 0;
		for (int i = 0; i < grid.children.length; i++) {
			if (grid.children[i]!.inFlow) {
				items[count++] = grid.children[i]!;
			}
		}
		return items;
	}

	static int arrange(PwtBox grid, List<PwtBox?> items, int n, Int32List start, Int32List span, Int32List rowOf) {
		int column = 0;
		int row = 0;
		for (int i = 0; i < items.length; i++) {
			int wanted = items[i]!.gridColumnSpan;
			int s = ((wanted <= 0) || (wanted > n)) ? n : wanted;
			if ((column + s) > n) {
				row++;
				column = 0;
			}
			start[i] = column;
			span[i] = s;
			rowOf[i] = row;
			column += s;
		}
		return (items.length == 0) ? 0 : (row + 1);
	}

	static Float64List columns(PwtBox grid, List<PwtBox?> items, Int32List start, Int32List span, int n, double available, IPwtContent content) {
		Float64List sizes = PwtGrid.bases(grid, items, start, span, n, available, true, content);
		double used = grid.columnGap * ((n - 1).toDouble());
		for (int t = 0; t < n; t++) {
			used += sizes[t];
		}
		if (used >= available) {
			return sizes;
		}
		List<bool> inflexible = List<bool>.filled(n, false);
		double fraction = 0.0;
		bool changed = true;
		while (changed) {
			double space = available - (grid.columnGap * ((n - 1).toDouble()));
			double factors = 0.0;
			for (int t = 0; t < n; t++) {
				if (PwtGrid.isFlexible(grid, t) && (!inflexible[t])) {
					factors += PwtGrid.factor(grid, t);
				} else {
					space -= sizes[t];
				}
			}
			fraction = (factors > 0.0) ? (space / math.max(1.0, factors)) : 0.0;
			changed = false;
			for (int t = 0; t < n; t++) {
				if ((PwtGrid.isFlexible(grid, t) && (!inflexible[t])) && (sizes[t] > (fraction * PwtGrid.factor(grid, t)))) {
					inflexible[t] = true;
					changed = true;
				}
			}
		}
		for (int t = 0; t < n; t++) {
			if (PwtGrid.isFlexible(grid, t) && (!inflexible[t])) {
				sizes[t] = math.max(sizes[t], fraction * PwtGrid.factor(grid, t));
			}
		}
		return sizes;
	}

	static Float64List bases(PwtBox grid, List<PwtBox?> items, Int32List start, Int32List span, int n, double available, bool definite, IPwtContent content) {
		Float64List sizes = Float64List(n);
		for (int t = 0; t < grid.gridColumnUnits.length; t++) {
			int unit = grid.gridColumnUnits[t];
			if (unit == 1) {
				sizes[t] = grid.gridColumnValues[t];
			} else if ((unit == 2) && definite) {
				sizes[t] = (grid.gridColumnValues[t] * available) / 100.0;
			}
		}
		for (int i = 0; i < items.length; i++) {
			if ((span[i] == 1) && PwtGrid.isFlexible(grid, start[i])) {
				sizes[start[i]] = math.max(sizes[start[i]], PwtGrid.minContribution(items[i]!, false, content));
			}
		}
		for (int length = 2; length <= n; length++) {
			for (int i = 0; i < items.length; i++) {
				if (span[i] != length) {
					continue;
				}
				double lacking = PwtGrid.minContribution(items[i]!, true, content) - (grid.columnGap * ((length - 1).toDouble()));
				double factors = 0.0;
				int flexible = 0;
				for (int t = start[i]; t < (start[i] + length); t++) {
					lacking -= sizes[t];
					if (PwtGrid.isFlexible(grid, t)) {
						factors += PwtGrid.factor(grid, t);
						flexible++;
					}
				}
				for (int t = start[i]; ((t < (start[i] + length)) && (lacking > 0.0)) && (flexible > 0); t++) {
					if (PwtGrid.isFlexible(grid, t)) {
						sizes[t] += (factors > 0.0) ? ((lacking * PwtGrid.factor(grid, t)) / factors) : (lacking / (flexible.toDouble()));
					}
				}
			}
		}
		return sizes;
	}

	static double minContribution(PwtBox item, bool spansFlexible, IPwtContent content) {
		double size;
		if (item.widthUnit == 1) {
			size = item.widthValue;
		} else if (item.minWidthUnit == 1) {
			size = item.minWidthValue;
		} else if (item.clips || spansFlexible) {
			size = 0.0;
		} else {
			size = PwtIntrinsic.minWidth(item, content);
		}
		return (PwtGrid.clampWidth(item, size, 0.0) + item.marginLeft) + item.marginRight;
	}

	static double maxContribution(PwtBox item, IPwtContent content) {
		double size = (item.widthUnit == 1) ? item.widthValue : PwtIntrinsic.maxWidth(item, content);
		return (PwtGrid.clampWidth(item, size, 0.0) + item.marginLeft) + item.marginRight;
	}

	static double itemWidth(PwtBox item, double area, IPwtContent content) {
		double available = math.max(0.0, (area - item.marginLeft) - item.marginRight);
		double width;
		if (item.widthUnit == 1) {
			width = item.widthValue;
		} else if (item.widthUnit == 2) {
			width = (item.widthValue * area) / 100.0;
		} else if (item.marginLeftAuto || item.marginRightAuto) {
			width = math.min(PwtIntrinsic.maxWidth(item, content), math.max(PwtIntrinsic.minWidth(item, content), available));
		} else {
			width = available;
		}
		return PwtGrid.clampWidth(item, width, area);
	}

	static double area(Float64List x, int start, int span, double gap) {
		return (x[start + span] - x[start]) - gap;
	}

	static double offset(double spare, bool startAuto, bool endAuto, int align) {
		if (startAuto || endAuto) {
			if (spare <= 0.0) {
				return 0.0;
			}
			return (startAuto && endAuto) ? (spare / 2.0) : (startAuto ? spare : 0.0);
		}
		return (align == 3) ? (spare / 2.0) : ((align == 4) ? spare : 0.0);
	}

	static double clampWidth(PwtBox item, double width, double area) {
		if ((item.maxWidthUnit == 1) || ((item.maxWidthUnit == 2) && (area > 0.0))) {
			width = math.min(width, (item.maxWidthUnit == 1) ? item.maxWidthValue : ((item.maxWidthValue * area) / 100.0));
		}
		if ((item.minWidthUnit == 1) || ((item.minWidthUnit == 2) && (area > 0.0))) {
			width = math.max(width, (item.minWidthUnit == 1) ? item.minWidthValue : ((item.minWidthValue * area) / 100.0));
		}
		return math.max(width, item.frameWidth);
	}

	static double clampHeight(PwtBox item, double height) {
		if (item.maxHeightUnit == 1) {
			height = math.min(height, item.maxHeightValue);
		}
		if (item.minHeightUnit == 1) {
			height = math.max(height, item.minHeightValue);
		}
		return math.max(height, item.frameHeight);
	}
}
