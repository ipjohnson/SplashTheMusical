// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class PwtFlex {

	static void place(PwtBox box, double width, double height, bool definite, IPwtContent content) {
		if ((box.placed && (box.placedWidth == width)) && (definite ? (box.boxHeight == height) : (!box.placedDefinite))) {
			return;
		}
		box.placed = true;
		box.placedWidth = width;
		box.placedDefinite = definite;
		box.boxWidth = width;
		if (box.table) {
			PwtTable.place(box, width, height, definite, content);
			return;
		}
		PwtBox? legend = null;
		if ((legend = box.head()) != null) {
			PwtFlex.placeLegend(box, legend!, width, content);
		} else {
			box.topSpace = 0.0;
		}
		if (box.grid) {
			PwtGrid.place(box, width, height, definite, content);
			return;
		}
		double innerWidth = math.max(0.0, width - box.frameWidth);
		double innerHeight = definite ? math.max(0.0, height - box.frameHeight) : 0.0;
		int count = 0;
		for (int i = 0; i < box.children.length; i++) {
			if (box.children[i]!.inFlow) {
				count++;
			}
		}
		if (count == 0) {
			double contentHeight = (box.content >= 0) ? content.height(box.content, innerWidth) : 0.0;
			box.boxHeight = definite ? height : (contentHeight + box.frameHeight);
			return;
		}
		List<PwtBox?> items = List<PwtBox?>.filled(count, null);
		count = 0;
		for (int i = 0; i < box.children.length; i++) {
			if (box.children[i]!.inFlow) {
				items[count++] = box.children[i]!;
			}
		}
		if (box.inlineLines && (!box.row)) {
			items = PwtFlex.lines(items);
			count = items.length;
		}
		bool row = box.row;
		bool mainDefinite = row || definite;
		bool crossDefinite = (!row) || definite;
		double innerMain = row ? innerWidth : innerHeight;
		double innerCross = row ? innerHeight : innerWidth;
		double mainGap = row ? box.columnGap : box.rowGap;
		double crossGap = row ? box.rowGap : box.columnGap;
		bool wraps = box.wrap && mainDefinite;
		Float64List baseSize = Float64List(count);
		Float64List least = Float64List(count);
		Float64List greatest = Float64List(count);
		Float64List target = Float64List(count);
		Float64List cross = Float64List(count);
		List<bool> autoCross = List<bool>.filled(count, false);
		List<bool> frozen = List<bool>.filled(count, false);
		Int32List lineOf = Int32List(count);
		for (int i = 0; i < count; i++) {
			PwtBox? item = items[i];
			if (row) {
				baseSize[i] = PwtFlex.rowBase(item!, innerWidth, content);
				least[i] = PwtFlex.rowLeast(item!, innerWidth, content);
				greatest[i] = PwtFlex.length(item!.maxWidthUnit, item!.maxWidthValue, innerWidth, true, 1.7976931348623157E+308);
			} else {
				autoCross[i] = item!.widthUnit == 0;
				double itemWidth = item!.widthValue;
				if (item!.widthUnit == 2) {
					itemWidth = (item!.widthValue * innerWidth) / 100.0;
				} else if (autoCross[i]) {
					double available = math.max(0.0, (innerWidth - item!.marginLeft) - item!.marginRight);
					itemWidth = (((!wraps) && (PwtFlex.align(box, item!) == 1)) && (!PwtFlex.crossAuto(item!, row))) ? available : math.min(PwtIntrinsic.maxWidth(item!, content), math.max(PwtIntrinsic.minWidth(item!, content), available));
				}
				cross[i] = PwtFlex.clampWidth(item!, itemWidth, innerWidth);
				baseSize[i] = PwtFlex.columnBase(item!, cross[i], innerHeight, definite, content);
				least[i] = PwtFlex.columnLeast(item!, cross[i], innerHeight, definite, content);
				greatest[i] = PwtFlex.length(item!.maxHeightUnit, item!.maxHeightValue, innerHeight, definite, 1.7976931348623157E+308);
			}
			double frame = row ? item!.frameWidth : item!.frameHeight;
			baseSize[i] = math.max(baseSize[i], frame);
			least[i] = math.max(least[i], frame);
			target[i] = PwtFlex.clamp(baseSize[i], least[i], greatest[i]);
		}
		int lines = 1;
		if (wraps) {
			double used = 0.0;
			int inLine = 0;
			for (int i = 0; i < count; i++) {
				double outer = target[i] + PwtFlex.mainMargins(items[i]!, row);
				if ((inLine > 0) && (((used + mainGap) + outer) > (innerMain + 0.001))) {
					lines++;
					used = 0.0;
					inLine = 0;
				}
				used += ((inLine > 0) ? mainGap : 0.0) + outer;
				inLine++;
				lineOf[i] = lines - 1;
			}
		}
		if (mainDefinite) {
			int start = 0;
			while (start < count) {
				int end = start;
				while ((end < count) && (lineOf[end] == lineOf[start])) {
					end++;
				}
				PwtFlex.flex(items, start, end, row, innerMain, mainGap, baseSize, least, greatest, target, frozen);
				start = end;
			}
		}
		if (row) {
			for (int i = 0; i < count; i++) {
				PwtBox? item = items[i];
				autoCross[i] = (item!.heightUnit == 0) || ((item!.heightUnit == 2) && (!definite));
				if (autoCross[i]) {
					PwtFlex.place(item!, target[i], 0.0, false, content);
					cross[i] = item!.boxHeight;
				} else {
					cross[i] = PwtFlex.length(item!.heightUnit, item!.heightValue, innerHeight, definite, 0.0);
				}
				cross[i] = PwtFlex.clampHeight(item!, cross[i], innerHeight, definite);
			}
		}
		Float64List lineCross = Float64List(lines);
		double linesCross = 0.0;
		for (int i = 0; i < count; i++) {
			lineCross[lineOf[i]] = math.max(lineCross[lineOf[i]], cross[i] + PwtFlex.crossMargins(items[i]!, row));
		}
		if ((lines == 1) && crossDefinite) {
			lineCross[0] = innerCross;
		}
		for (int l = 0; l < lines; l++) {
			linesCross += lineCross[l];
		}
		linesCross += crossGap * ((lines - 1).toDouble());
		if (((lines > 1) && crossDefinite) && (innerCross > linesCross)) {
			double share = (innerCross - linesCross) / (lines.toDouble());
			for (int l = 0; l < lines; l++) {
				lineCross[l] += share;
			}
		}
		for (int i = 0; i < count; i++) {
			PwtBox? item = items[i];
			if ((autoCross[i] && (PwtFlex.align(box, item!) == 1)) && (!PwtFlex.crossAuto(item!, row))) {
				double stretched = math.max(0.0, lineCross[lineOf[i]] - PwtFlex.crossMargins(item!, row));
				cross[i] = row ? PwtFlex.clampHeight(item!, stretched, innerHeight, definite) : PwtFlex.clampWidth(item!, stretched, innerWidth);
			}
		}
		if (!definite) {
			if (row) {
				innerHeight = linesCross;
			} else {
				innerHeight = mainGap * ((count - 1).toDouble());
				for (int i = 0; i < count; i++) {
					innerHeight += target[i] + PwtFlex.mainMargins(items[i]!, row);
				}
				innerMain = innerHeight;
			}
			box.boxHeight = innerHeight + box.frameHeight;
		} else {
			box.boxHeight = height;
		}
		double left = box.borderLeft + box.paddingLeft;
		double top = box.contentTop;
		double lineStart = 0.0;
		int first = 0;
		while (first < count) {
			int last = first;
			double used = 0.0;
			while ((last < count) && (lineOf[last] == lineOf[first])) {
				used += target[last] + PwtFlex.mainMargins(items[last]!, row);
				last++;
			}
			int n = last - first;
			used += mainGap * ((n - 1).toDouble());
			double free = innerMain - used;
			double offset = 0.0;
			double between = 0.0;
			int autos = 0;
			for (int i = first; i < last; i++) {
				autos += (PwtFlex.mainStartAuto(items[i]!, row) ? 1 : 0) + (PwtFlex.mainEndAuto(items[i]!, row) ? 1 : 0);
			}
			double perAuto = ((autos > 0) && (free > 0.0)) ? (free / (autos.toDouble())) : 0.0;
			if (autos > 0) {
				offset = 0.0;
			} else if (box.justify == 1) {
				offset = free / 2.0;
			} else if (box.justify == 2) {
				offset = free;
			} else if (box.justify == 3) {
				between = ((free > 0.0) && (n > 1)) ? (free / ((n - 1).toDouble())) : 0.0;
			} else if (box.justify == 4) {
				between = (free > 0.0) ? (free / (n.toDouble())) : 0.0;
				offset = (free > 0.0) ? (between / 2.0) : (free / 2.0);
			} else if (box.justify == 5) {
				between = (free > 0.0) ? (free / ((n + 1).toDouble())) : 0.0;
				offset = (free > 0.0) ? between : (free / 2.0);
			}
			double line = lineCross[lineOf[first]];
			double position = offset;
			for (int i = first; i < last; i++) {
				PwtBox? item = items[i];
				int align = PwtFlex.align(box, item!);
				double spare = (line - cross[i]) - PwtFlex.crossMargins(item!, row);
				double across = lineStart + ((align == 3) ? (spare / 2.0) : ((align == 4) ? spare : 0.0));
				bool crossStart = row ? item!.marginTopAuto : item!.marginLeftAuto;
				bool crossEnd = row ? item!.marginBottomAuto : item!.marginRightAuto;
				if (crossStart || crossEnd) {
					across = lineStart + ((spare <= 0.0) ? 0.0 : ((crossStart && crossEnd) ? (spare / 2.0) : (crossStart ? spare : 0.0)));
				}
				position += PwtFlex.mainStartAuto(item!, row) ? perAuto : 0.0;
				if (row) {
					item!.x = (left + position) + item!.marginLeft;
					item!.y = (top + across) + item!.marginTop;
					PwtFlex.place(item!, target[i], cross[i], true, content);
				} else {
					item!.x = (left + across) + item!.marginLeft;
					item!.y = (top + position) + item!.marginTop;
					PwtFlex.place(item!, cross[i], target[i], true, content);
				}
				position += (((target[i] + PwtFlex.mainMargins(item!, row)) + mainGap) + between) + (PwtFlex.mainEndAuto(item!, row) ? perAuto : 0.0);
			}
			lineStart += line + crossGap;
			first = last;
		}
		for (int i = 0; i < count; i++) {
			if (items[i]!.anonymous) {
				PwtBox? line = items[i];
				for (int j = 0; j < line!.children.length; j++) {
					line!.children[j]!.x += line!.x;
					line!.children[j]!.y += line!.y;
				}
			}
		}
	}

	static void placeLegend(PwtBox box, PwtBox legend, double width, IPwtContent content) {
		double innerWidth = math.max(0.0, width - box.frameWidth);
		double legendWidth = (legend.widthUnit == 0) ? math.min(PwtIntrinsic.maxWidth(legend, content), math.max(PwtIntrinsic.minWidth(legend, content), (innerWidth - legend.marginLeft) - legend.marginRight)) : PwtFlex.length(legend.widthUnit, legend.widthValue, innerWidth, true, 0.0);
		PwtFlex.placeHead(legend, PwtFlex.clampWidth(legend, legendWidth, innerWidth), content);
		double legendHeight = legend.boxHeight;
		legend.x = (box.borderLeft + box.paddingLeft) + legend.marginLeft;
		legend.y = (legendHeight < box.borderTop) ? ((box.borderTop - legendHeight) / 2.0) : 0.0;
		box.topSpace = math.max(0.0, (legendHeight + legend.marginBottom) - box.borderTop);
	}

	static void placeHead(PwtBox head, double width, IPwtContent content) {
		PwtFlex.place(head, width, 0.0, false, content);
		double height = PwtFlex.clampHeight(head, (head.heightUnit == 1) ? head.heightValue : head.boxHeight, 0.0, false);
		if (height != head.boxHeight) {
			PwtFlex.place(head, width, height, true, content);
		}
	}

	static List<PwtBox?> lines(List<PwtBox?> items) {
		List<PwtBox> lines = <PwtBox>[];
		int i = 0;
		while (i < items.length) {
			if (!items[i]!.inline) {
				lines.add(items[i]!);
				i++;
				continue;
			}
			int end = i;
			while ((end < items.length) && items[end]!.inline) {
				end++;
			}
			List<PwtBox?> run = List<PwtBox?>.filled(end - i, null);
			run.setRange(0, run.length, items, i);
			PwtBox t1255_new = PwtBox();
			t1255_new.anonymous = true;
			t1255_new.row = true;
			t1255_new.wrap = true;
			t1255_new.alignItems = 2;
			t1255_new.alignSelf = 1;
			t1255_new.children = run;
			lines.add(t1255_new);
			i = end;
		}
		return List<PwtBox?>.of(lines, growable: false);
	}

	static bool crossAuto(PwtBox item, bool row) {
		return row ? (item.marginTopAuto || item.marginBottomAuto) : (item.marginLeftAuto || item.marginRightAuto);
	}

	static bool mainStartAuto(PwtBox item, bool row) {
		return row ? item.marginLeftAuto : item.marginTopAuto;
	}

	static bool mainEndAuto(PwtBox item, bool row) {
		return row ? item.marginRightAuto : item.marginBottomAuto;
	}

	static void flex(List<PwtBox?> items, int start, int end, bool row, double innerMain, double mainGap, Float64List baseSize, Float64List least, Float64List greatest, Float64List target, List<bool> frozen) {
		double gaps = mainGap * (((end - start) - 1).toDouble());
		double hypothetical = gaps;
		for (int i = start; i < end; i++) {
			hypothetical += target[i] + PwtFlex.mainMargins(items[i]!, row);
		}
		bool grows = hypothetical < innerMain;
		int unfrozen = 0;
		for (int i = start; i < end; i++) {
			double factor = grows ? items[i]!.grow : items[i]!.shrink;
			frozen[i] = (factor == 0.0) || (grows ? (baseSize[i] > target[i]) : (baseSize[i] < target[i]));
			if (!frozen[i]) {
				unfrozen++;
			}
		}
		double initialFree = PwtFlex.free(items, start, end, row, innerMain, gaps, baseSize, target, frozen);
		while (unfrozen > 0) {
			double remaining = PwtFlex.free(items, start, end, row, innerMain, gaps, baseSize, target, frozen);
			double factors = 0.0;
			double scaled = 0.0;
			for (int i = start; i < end; i++) {
				if (!frozen[i]) {
					factors += grows ? items[i]!.grow : items[i]!.shrink;
					scaled += items[i]!.shrink * PwtFlex.innerBase(items[i]!, row, baseSize[i]);
				}
			}
			if ((factors < 1.0) && ((initialFree * factors).abs() < remaining.abs())) {
				remaining = initialFree * factors;
			}
			double violation = 0.0;
			for (int i = start; i < end; i++) {
				if (frozen[i]) {
					continue;
				}
				double size = baseSize[i];
				if (grows) {
					size += (remaining * items[i]!.grow) / factors;
				} else if (scaled > 0.0) {
					size += ((remaining * items[i]!.shrink) * PwtFlex.innerBase(items[i]!, row, baseSize[i])) / scaled;
				}
				target[i] = size;
				violation += PwtFlex.clamp(size, least[i], greatest[i]) - size;
			}
			for (int i = start; i < end; i++) {
				if (frozen[i]) {
					continue;
				}
				double clamped = PwtFlex.clamp(target[i], least[i], greatest[i]);
				if ((violation == 0.0) || ((violation > 0.0) ? (clamped > target[i]) : (clamped < target[i]))) {
					frozen[i] = true;
					unfrozen--;
				}
				target[i] = clamped;
			}
		}
	}

	static double free(List<PwtBox?> items, int start, int end, bool row, double innerMain, double gaps, Float64List baseSize, Float64List target, List<bool> frozen) {
		double free = innerMain - gaps;
		for (int i = start; i < end; i++) {
			free -= (frozen[i] ? target[i] : baseSize[i]) + PwtFlex.mainMargins(items[i]!, row);
		}
		return free;
	}

	static double innerBase(PwtBox item, bool row, double baseSize) {
		return math.max(0.0, baseSize - (row ? item.frameWidth : item.frameHeight));
	}

	static double rowBase(PwtBox item, double innerWidth, IPwtContent content) {
		if (item.basisUnit != 0) {
			return PwtFlex.length(item.basisUnit, item.basisValue, innerWidth, true, 0.0);
		}
		return (item.widthUnit != 0) ? PwtFlex.length(item.widthUnit, item.widthValue, innerWidth, true, 0.0) : PwtIntrinsic.maxWidth(item, content);
	}

	static double rowLeast(PwtBox item, double innerWidth, IPwtContent content) {
		if (item.minWidthUnit != 0) {
			return PwtFlex.length(item.minWidthUnit, item.minWidthValue, innerWidth, true, 0.0);
		}
		if (item.clips) {
			return 0.0;
		}
		double least = PwtIntrinsic.minWidth(item, content);
		if (item.widthUnit != 0) {
			least = math.min(least, PwtFlex.length(item.widthUnit, item.widthValue, innerWidth, true, 0.0));
		}
		return math.min(least, PwtFlex.length(item.maxWidthUnit, item.maxWidthValue, innerWidth, true, 1.7976931348623157E+308));
	}

	static double columnBase(PwtBox item, double itemWidth, double innerHeight, bool definite, IPwtContent content) {
		if ((item.basisUnit == 1) || ((item.basisUnit == 2) && definite)) {
			return PwtFlex.length(item.basisUnit, item.basisValue, innerHeight, definite, 0.0);
		}
		if ((item.basisUnit == 0) && ((item.heightUnit == 1) || ((item.heightUnit == 2) && definite))) {
			return PwtFlex.length(item.heightUnit, item.heightValue, innerHeight, definite, 0.0);
		}
		PwtFlex.place(item, itemWidth, 0.0, false, content);
		return item.boxHeight;
	}

	static double columnLeast(PwtBox item, double itemWidth, double innerHeight, bool definite, IPwtContent content) {
		if (item.minHeightUnit != 0) {
			return PwtFlex.length(item.minHeightUnit, item.minHeightValue, innerHeight, definite, 0.0);
		}
		if (item.clips) {
			return 0.0;
		}
		PwtFlex.place(item, itemWidth, 0.0, false, content);
		double least = item.boxHeight;
		if ((item.heightUnit == 1) || ((item.heightUnit == 2) && definite)) {
			least = math.min(least, PwtFlex.length(item.heightUnit, item.heightValue, innerHeight, definite, 0.0));
		}
		return math.min(least, PwtFlex.length(item.maxHeightUnit, item.maxHeightValue, innerHeight, definite, 1.7976931348623157E+308));
	}

	static double clampWidth(PwtBox item, double width, double innerWidth) {
		return PwtFlex.clamp(width, math.max(PwtFlex.length(item.minWidthUnit, item.minWidthValue, innerWidth, true, 0.0), item.frameWidth), PwtFlex.length(item.maxWidthUnit, item.maxWidthValue, innerWidth, true, 1.7976931348623157E+308));
	}

	static double clampHeight(PwtBox item, double height, double innerHeight, bool definite) {
		return PwtFlex.clamp(height, math.max(PwtFlex.length(item.minHeightUnit, item.minHeightValue, innerHeight, definite, 0.0), item.frameHeight), PwtFlex.length(item.maxHeightUnit, item.maxHeightValue, innerHeight, definite, 1.7976931348623157E+308));
	}

	static double length(int unit, double value, double whole, bool definite, double otherwise) {
		if (unit == 1) {
			return value;
		}
		return ((unit == 2) && definite) ? ((value * whole) / 100.0) : otherwise;
	}

	static double clamp(double size, double least, double greatest) {
		return math.max(least, math.min(size, greatest));
	}

	static int align(PwtBox box, PwtBox item) {
		return (item.alignSelf == 0) ? box.alignItems : item.alignSelf;
	}

	static double mainMargins(PwtBox item, bool row) {
		return row ? (item.marginLeft + item.marginRight) : (item.marginTop + item.marginBottom);
	}

	static double crossMargins(PwtBox item, bool row) {
		return row ? (item.marginTop + item.marginBottom) : (item.marginLeft + item.marginRight);
	}
}
