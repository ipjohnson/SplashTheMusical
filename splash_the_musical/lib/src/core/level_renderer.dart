// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class LevelRenderer {
	static const int MaxChips = 10;
	static const double Padding = 12.0;
	static const double CrumbHeight = 28.0;
	static const double HeadHeight = 44.0;
	static const double FooterHeight = 28.0;
	static const double MinRowHeight = 20.0;
	static const double MinWidth = 240.0;
	static const double CrumbSize = 12.0;
	static const double TitleSize = 15.0;
	static const double NoteSize = 12.0;
	static const double RowSize = 13.0;
	static const double PreviewSize = 12.0;
	static const double MarkSize = 11.0;
	static const double MarkHeight = 18.0;
	static const double MarkPadding = 6.0;
	static const double Gap = 6.0;
	static const double MarkGap = 4.0;
	static const double FlagSize = 14.0;
	static const double SwitchHeight = 20.0;
	static const double ArrowSize = 20.0;
	static const double ChevronWidth = 16.0;
	static const String Separator = "\u203a";
	static const String Ellipsis = "\u2026";
	static const String NullText = "null";
	static const double NullBar = 9.0;
	static const double SeparatorRoom = 6.0;

	static double rowHeight(LevelFrame frame) {
		return (((frame.height - 28.0) - 44.0) - 28.0) / (frame.rows.toDouble());
	}

	static double get rowsTop {
		return 72.0;
	}

	static void render(SvgWriter svg, LevelTrail trail, LevelFrame frame, LevelStyle style, ITextMeasurer measurer, String svgId, int page, int? filter) {
		if (svg == null) {
			throw ArgumentError("ArgumentNullException: svg");
		}
		if (trail == null) {
			throw ArgumentError("ArgumentNullException: trail");
		}
		if (style == null) {
			throw ArgumentError("ArgumentNullException: style");
		}
		if (measurer == null) {
			throw ArgumentError("ArgumentNullException: measurer");
		}
		if (svgId == null) {
			throw ArgumentError("ArgumentNullException: svgId");
		}
		LevelRenderer.check(frame);
		Level level = trail.level;
		int shownFilter = filter ?? level.defaultFilter;
		List<LevelRow> rows = level.rowsOf(shownFilter);
		LevelPage shown = LevelPage.of(rows.length, frame.rows, page);
		LevelRendererPen pen = LevelRendererPen(svg, style, measurer);
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "stm-level");
		LevelRenderer.writeFrame(pen, frame);
		LevelRenderer.writeCrumbs(pen, trail, frame, svgId);
		LevelRenderer.writeHead(pen, level, shownFilter, frame, svgId);
		LevelRenderer.writeRows(pen, level, rows, shown, frame, svgId);
		if (shown.pages > 1) {
			LevelRenderer.writePager(pen, shown, frame, svgId);
		}
		LevelRenderer.writeOutline(pen, frame);
		svg.endElement();
	}

	static void check(LevelFrame frame) {
		String? problem = null;
		if ((problem = LevelRenderer.problem(frame)) != null) {
			throw ArgumentError("ArgumentOutOfRangeException: frame");
		}
	}

	static String? problem(LevelFrame frame) {
		if (((((frame.rows < 1) || (!(frame.width >= 240.0))) || (!(LevelRenderer.rowHeight(frame) >= 20.0))) || frame.width.isInfinite) || frame.height.isInfinite) {
			return "A frame of ${LevelRenderer.number(frame.width)} by ${LevelRenderer.number(frame.height)} with ${frame.rows} rows is too small: it needs a width of ${LevelRenderer.number(240.0)} and rows of ${LevelRenderer.number(20.0)} under ${LevelRenderer.number(100.0)} of breadcrumbs, title and pager.";
		}
		return null;
	}

	static void writeFrame(LevelRendererPen pen, LevelFrame frame) {
		SvgWriter svg = pen.svg;
		double radius = math.min(pen.style.cornerRadius, 14.0);
		svg.startElementString("rect");
		svg.writeAttributeStringString("class", "stm-level-ground");
		svg.writeAttributeStringDouble("x", 0.5);
		svg.writeAttributeStringDouble("y", 0.5);
		svg.writeAttributeStringDouble("width", frame.width - 1.0);
		svg.writeAttributeStringDouble("height", frame.height - 1.0);
		svg.writeAttributeStringDouble("rx", radius);
		svg.writeAttributeStringDouble("ry", radius);
		svg.writeAttributeStringString("fill", pen.style.background);
		svg.endElement();
		double left = 1.0;
		double right = frame.width - 1.0;
		double top = 1.0;
		double inner = math.max(radius - 0.5, 0.0);
		svg.startElementString("path");
		svg.writeAttributeStringString("class", "stm-level-bar");
		SvgValueHandler t19101_h = SvgValueHandler.ofIntIntSvgWriter(32, 13, svg);
		t19101_h.appendLiteral("M");
		t19101_h.appendFormattedDouble(left);
		t19101_h.appendLiteral(",");
		t19101_h.appendFormattedDouble(28.0);
		t19101_h.appendLiteral(" V");
		t19101_h.appendFormattedDouble(top + inner);
		t19101_h.appendLiteral(" A");
		t19101_h.appendFormattedDouble(inner);
		t19101_h.appendLiteral(",");
		t19101_h.appendFormattedDouble(inner);
		t19101_h.appendLiteral(" 0 0 1 ");
		t19101_h.appendFormattedDouble(left + inner);
		t19101_h.appendLiteral(",");
		t19101_h.appendFormattedDouble(top);
		t19101_h.appendLiteral(" H");
		t19101_h.appendFormattedDouble(right - inner);
		t19101_h.appendLiteral(" A");
		t19101_h.appendFormattedDouble(inner);
		t19101_h.appendLiteral(",");
		t19101_h.appendFormattedDouble(inner);
		t19101_h.appendLiteral(" 0 0 1 ");
		t19101_h.appendFormattedDouble(right);
		t19101_h.appendLiteral(",");
		t19101_h.appendFormattedDouble(top + inner);
		t19101_h.appendLiteral(" V");
		t19101_h.appendFormattedDouble(28.0);
		t19101_h.appendLiteral(" Z");
		svg.writeAttributeStringSvgValueHandler("d", t19101_h);
		svg.writeAttributeStringString("fill", pen.style.surface);
		svg.endElement();
		pen.line("stm-level-divider", 0.5, 28.0, frame.width - 0.5, 28.0, pen.style.divider, 1.0);
	}

	static void writeOutline(LevelRendererPen pen, LevelFrame frame) {
		double radius = math.min(pen.style.cornerRadius, 14.0);
		pen.box(0.5, 0.5, frame.width - 1.0, frame.height - 1.0, radius, "none", pen.style.border, "stm-level-frame");
	}

	static double writeSeparator(LevelRendererPen pen, double x, double middle, double room) {
		pen.text(x + (room / 2.0), middle, "\u203a", 12.0, 400, pen.style.muted, "stm-level-separator", false, true, null);
		return x + room;
	}

	static void writeCrumbs(LevelRendererPen pen, LevelTrail trail, LevelFrame frame, String svgId) {
		List<String> crumbs = trail.crumbs();
		double available = frame.width - 24.0;
		double separator = pen.width("\u203a", 12.0, 400) + 12.0;
		List<String?> texts = List<String?>.filled(crumbs.length, null);
		Float64List widths = Float64List(crumbs.length);
		for (int i = 0; i < crumbs.length; i++) {
			int weight = LevelRenderer.weightOfCrumb(i, crumbs.length);
			texts[i] = pen.fit(crumbs[i], 12.0, weight, available * 0.4);
			widths[i] = pen.width(texts[i]!, 12.0, weight);
		}
		int last = crumbs.length - 1;
		double total = widths[0] + ((last > 0) ? (separator + widths[last]) : 0.0);
		int firstShown = last;
		double ellipsis = separator + pen.width("\u2026", 12.0, 400);
		while (firstShown > 1) {
			double more = widths[firstShown - 1] + separator;
			double dropped = ((firstShown - 1) > 1) ? ellipsis : 0.0;
			if (((total + more) + dropped) > available) {
				break;
			}
			total += more;
			firstShown--;
		}
		if ((last > 0) && ((total + ((firstShown > 1) ? ellipsis : 0.0)) > available)) {
			double room = ((available - widths[0]) - separator) - ((firstShown > 1) ? ellipsis : 0.0);
			texts[last] = pen.fit(crumbs[last], 12.0, 700, math.max(room, 0.0));
		}
		SvgWriter svg = pen.svg;
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "stm-level-crumbs");
		double x = 12.0;
		double middle = 14.0;
		for (int i = 0; i <= last; i++) {
			if ((i > 0) && (i < firstShown)) {
				if (i == 1) {
					x = LevelRenderer.writeSeparator(pen, x, middle, separator);
					x = pen.text(x, middle, "\u2026", 12.0, 400, pen.style.muted, "stm-level-separator", false, false, null);
				}
				continue;
			}
			if (i > 0) {
				x = LevelRenderer.writeSeparator(pen, x, middle, separator);
			}
			svg.startElementString("g");
			svg.writeAttributeStringString("class", (i == last) ? "stm-level-crumb stm-level-crumb-here" : "stm-level-crumb");
			SvgValueHandler t19102_h = SvgValueHandler.ofIntIntSvgWriter(7, 2, svg);
			t19102_h.appendFormattedString(svgId);
			t19102_h.appendLiteral("-crumb-");
			t19102_h.appendFormattedInt(i);
			svg.writeAttributeStringSvgValueHandler("id", t19102_h);
			x = pen.text(x, middle, texts[i]!, 12.0, LevelRenderer.weightOfCrumb(i, crumbs.length), (i == last) ? pen.style.text : pen.style.muted, null, false, false, null);
			svg.endElement();
		}
		svg.endElement();
	}

	static int weightOfCrumb(int index, int count) {
		return (index == (count - 1)) ? 700 : 400;
	}

	static void writeHead(LevelRendererPen pen, Level level, int shownFilter, LevelFrame frame, String svgId) {
		SvgWriter svg = pen.svg;
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "stm-level-head");
		double right = frame.width - 12.0;
		double switchTop = 36.0;
		double switchWidth = 0.0;
		Float64List segments = Float64List(level.filters.length);
		for (int i = 0; i < segments.length; i++) {
			segments[i] = pen.width(level.filters[i].name, 11.0, 400) + 12.0;
			switchWidth += segments[i];
		}
		double titleRoom = (frame.width - 24.0) - ((switchWidth > 0.0) ? (switchWidth + 6.0) : 0.0);
		double titleMiddle = switchTop + 10.0;
		pen.text(12.0, titleMiddle, pen.fit(level.title, 15.0, 700, titleRoom), 15.0, 700, pen.style.text, "stm-level-title", false, false, null);
		String? note = null;
		if (((note = level.note) != null) && (note!.length > 0)) {
			pen.text(12.0, 63.0, pen.fit(note!, 12.0, 400, frame.width - 24.0), 12.0, 400, pen.style.muted, "stm-level-note", false, false, null);
		}
		if (segments.length > 0) {
			double x = right - switchWidth;
			svg.startElementString("g");
			svg.writeAttributeStringString("class", "stm-level-switch");
			pen.box(x, switchTop, switchWidth, 20.0, 10.0, pen.style.surface, pen.style.divider, null);
			for (int i = 0; i < segments.length; i++) {
				bool on = i == shownFilter;
				LevelInk ink = pen.style.tone(1);
				svg.startElementString("g");
				svg.writeAttributeStringString("class", on ? "stm-level-filter stm-level-filter-on" : "stm-level-filter");
				SvgValueHandler t19105_h = SvgValueHandler.ofIntIntSvgWriter(8, 2, svg);
				t19105_h.appendFormattedString(svgId);
				t19105_h.appendLiteral("-filter-");
				t19105_h.appendFormattedInt(i);
				svg.writeAttributeStringSvgValueHandler("id", t19105_h);
				pen.box(x + 1.0, switchTop + 1.0, segments[i] - 2.0, 18.0, 9.0, on ? ink.fill : pen.style.surface, on ? ink.stroke : null, null);
				pen.text(x + 6.0, titleMiddle, level.filters[i].name, 11.0, on ? 700 : 400, on ? ink.text : pen.style.muted, null, false, false, null);
				svg.endElement();
				x += segments[i];
			}
			svg.endElement();
		}
		svg.endElement();
	}

	static void writeRows(LevelRendererPen pen, Level level, List<LevelRow> rows, LevelPage shown, LevelFrame frame, String svgId) {
		SvgWriter svg = pen.svg;
		double height = LevelRenderer.rowHeight(frame);
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "stm-level-rows");
		if (shown.total == 0) {
			pen.text(12.0, LevelRenderer.rowsTop + (height / 2.0), "No rows", 13.0, 400, pen.style.muted, "stm-level-empty", false, false, null);
		}
		for (int i = 0; i < shown.count; i++) {
			LevelRow row = rows[shown.first + i];
			double top = LevelRenderer.rowsTop + ((i.toDouble()) * height);
			svg.startElementString("g");
			svg.writeAttributeStringString("class", (row.kind == 0) ? "stm-level-row" : "stm-level-row stm-level-opens");
			SvgValueHandler t19106_h = SvgValueHandler.ofIntIntSvgWriter(5, 2, svg);
			t19106_h.appendFormattedString(svgId);
			t19106_h.appendLiteral("-row-");
			t19106_h.appendFormattedInt(LevelRenderer.indexOf(level, row));
			svg.writeAttributeStringSvgValueHandler("id", t19106_h);
			pen.box(0.5, top, frame.width - 1.0, height, 0.0, pen.style.background, null, null);
			LevelRenderer.writeRow(pen, row, top + (height / 2.0), frame.width);
			pen.line("stm-level-divider", 0.5, top + height, frame.width - 0.5, top + height, pen.style.divider, 1.0);
			svg.endElement();
		}
		svg.endElement();
	}

	static int indexOf(Level level, LevelRow row) {
		for (int i = 0; i < level.rows.length; i++) {
			if (identical(level.rows[i], row)) {
				return i;
			}
		}
		return -1;
	}

	static void writeRow(LevelRendererPen pen, LevelRow row, double middle, double frameWidth) {
		LevelStyle style = pen.style;
		double content = frameWidth - 24.0;
		List<bool> leadIsChip = List<bool>.filled(1, false);
		LevelMark? lead = LevelRenderer.lead(row, leadIsChip);
		double right = frameWidth - 12.0;
		if (row.kind != 0) {
			right -= 22.0;
		}
		List<String> flags = <String>[];
		if ((row.flags & 2) != 0) {
			flags.add("R");
		}
		if ((row.flags & 4) != 0) {
			flags.add("W");
		}
		double flagsWidth = (flags.length == 0) ? 0.0 : (((flags.length.toDouble()) * 14.0) + (((flags.length - 1).toDouble()) * 4.0));
		bool nullable = (row.flags & 8) != 0;
		double nullWidth = (nullable && (row.type != null)) ? (9.0 + pen.width("null", 13.0, 400)) : 0.0;
		double typeRoom = ((content * 0.45) - flagsWidth) - nullWidth;
		String? given = null;
		String? type = (((given = row.type) != null) && (given!.length > 0)) ? pen.fit(given!, 13.0, 400, math.max(typeRoom, 0.0)) : null;
		double typeWidth = (type == null) ? 0.0 : (pen.width(type!, 13.0, 400) + nullWidth);
		List<LevelMark> badges = <LevelMark>[];
		double badgesWidth = 0.0;
		for (int i = 0; i < row.badges.length; i++) {
			if ((((!leadIsChip[0]) && (lead != null)) && (i == 0)) && (row.badges[0] == lead!)) {
				continue;
			}
			double width = pen.markWidth(row.badges[i].text);
			if (((badgesWidth + width) + 4.0) > (content * 0.3)) {
				break;
			}
			badges.add(row.badges[i]);
			badgesWidth += width + 4.0;
		}
		double rightWidth = ((badgesWidth + typeWidth) + (((typeWidth > 0.0) && (flagsWidth > 0.0)) ? 6.0 : 0.0)) + flagsWidth;
		double rightStart = right - rightWidth;
		double leftLimit = rightStart - 6.0;
		double x = 12.0;
		if (lead != null) {
			x = pen.mark(x, middle, lead!, leadIsChip[0] ? 0 : 1) + 6.0;
		} else {
			x = LevelRenderer.writeName(pen, row, x, middle, leftLimit);
		}
		if (((row.flags & 1) != 0) && (x < leftLimit)) {
			x = pen.text(x + 1.0, middle, "*", 13.0, 700, style.required_, "stm-level-required", false, false, null);
		}
		if (lead == null) {
			x += 6.0;
		}
		List<LevelMark> chips = row.chips;
		int first = ((lead != null) && leadIsChip[0]) ? 1 : 0;
		int drawn = 0;
		for (int i = first; (i < chips.length) && (drawn < 10); i++) {
			int rest = (chips.length - i) - 1;
			double width = pen.markWidth(chips[i].text);
			double reserve = (rest > 0) ? (4.0 + pen.markWidth("+${LevelRenderer.number(rest.toDouble())}")) : 0.0;
			if (((x + width) + reserve) > leftLimit) {
				break;
			}
			x = pen.mark(x, middle, chips[i], 0) + 4.0;
			drawn++;
		}
		int hidden = (chips.length - first) - drawn;
		if (hidden > 0) {
			LevelMark more = LevelMark.ofStringLevelTone("+${LevelRenderer.number(hidden.toDouble())}", 0);
			if ((x + pen.markWidth(more.text)) <= leftLimit) {
				x = pen.mark(x, middle, more, 0) + 4.0;
			}
		}
		String? preview = null;
		if ((((preview = row.preview) != null) && (preview!.length > 0)) && ((leftLimit - x) > 24.0)) {
			pen.text(x + (((drawn > 0) || (hidden > 0)) ? 2.0 : 0.0), middle, pen.fit(preview!, 12.0, 400, leftLimit - x), 12.0, 400, style.muted, "stm-level-preview", false, false, null);
		}
		x = rightStart;
		List<LevelMark> t19111_l = badges;
		int t19112_n = t19111_l.length;
		for (int t19113_i = 0; t19113_i < t19112_n; t19113_i++) {
			LevelMark badge = t19111_l[t19113_i];
			{
				x = pen.mark(x, middle, badge, 1) + 4.0;
			}
		}
		if (type != null) {
			x = pen.text(x, middle, type!, 13.0, 400, style.text, "stm-level-type", false, false, null);
			if (nullable) {
				pen.line("stm-level-null-bar", x + 4.5, middle - 7.0, x + 4.5, middle + 7.0, style.muted, 1.5);
				x = pen.text(x + 9.0, middle, "null", 13.0, 400, style.muted, "stm-level-null", false, false, null);
			}
			if (flagsWidth > 0.0) {
				x += 6.0;
			}
		}
		List<String> t19114_l = flags;
		int t19115_n = t19114_l.length;
		for (int t19116_i = 0; t19116_i < t19115_n; t19116_i++) {
			String flag = t19114_l[t19116_i];
			{
				pen.flag(x, middle, flag);
				x += 18.0;
			}
		}
		if (row.kind != 0) {
			pen.text(frameWidth - 12.0, middle, "\u203a", 16.0, 400, style.muted, "stm-level-chevron", true, false, null);
		}
	}

	static LevelMark? lead(LevelRow row, List<bool> isChip) {
		isChip[0] = (row.chips.length > 0) && (row.chips[0].text == row.name);
		if (isChip[0]) {
			return row.chips[0];
		}
		return ((row.badges.length > 0) && (row.badges[0].text == row.name)) ? row.badges[0] : null;
	}

	static double writeName(LevelRendererPen pen, LevelRow row, double x, double middle, double limit) {
		bool deprecated = (row.flags & 16) != 0;
		String name = row.name;
		int at = 0;
		List<bool> placed = List<bool>.filled(row.pills.length, false);
		while ((at < name.length) && (x < limit)) {
			(int, int) t19117_t = LevelRenderer.nextPill(name, at, row.pills);
			int pill = t19117_t.$1;
			int start = t19117_t.$2;
			int end = (pill < 0) ? name.length : start;
			if (end > at) {
				int t19118_b = end - at;
				String text = name.substring(at, at + t19118_b);
				String fitted = pen.fit(text, 13.0, 400, limit - x);
				x = pen.text(x, middle, fitted, 13.0, 400, deprecated ? pen.style.muted : pen.style.text, "stm-level-name", false, false, deprecated ? "line-through" : null);
				if (fitted.length != text.length) {
					return x;
				}
			}
			if (pill < 0) {
				break;
			}
			placed[pill] = true;
			x = LevelRenderer.writePill(pen, row.pills[pill], x, middle, limit);
			at = start + row.pills[pill].length;
		}
		for (int i = 0; i < placed.length; i++) {
			if ((!placed[i]) && (row.pills[i].length > 0)) {
				x = LevelRenderer.writePill(pen, row.pills[i], x + 4.0, middle, limit);
			}
		}
		return x;
	}

	static double writePill(LevelRendererPen pen, String text, double x, double middle, double limit) {
		double width = pen.markWidth(text);
		if ((x + width) > limit) {
			return x;
		}
		return pen.mark(x + 1.0, middle, LevelMark.ofStringLevelTone(text, 0), 2) + 1.0;
	}

	static (int, int) nextPill(String name, int at, List<String> pills) {
		int best = -1;
		int bestStart = 2147483647;
		for (int i = 0; i < pills.length; i++) {
			if (pills[i].length == 0) {
				continue;
			}
			int start = name.indexOf(pills[i], at);
			if ((start >= 0) && ((start < bestStart) || ((start == bestStart) && (pills[i].length > pills[best].length)))) {
				best = i;
				bestStart = start;
			}
		}
		return (best, bestStart);
	}

	static void writePager(LevelRendererPen pen, LevelPage shown, LevelFrame frame, String svgId) {
		SvgWriter svg = pen.svg;
		double middle = frame.height - 14.0;
		double nextX = (frame.width - 12.0) - 20.0;
		String label = shown.label;
		double labelWidth = pen.width(label, 12.0, 400);
		double labelX = (nextX - 4.0) - labelWidth;
		double previousX = (labelX - 4.0) - 20.0;
		svg.startElementString("g");
		svg.writeAttributeStringString("class", "stm-level-pager");
		LevelRenderer.writeArrow(pen, previousX, middle, "\u2039", shown.hasPrevious, "${svgId}-page-previous");
		pen.text(labelX, middle, label, 12.0, 400, pen.style.text, "stm-level-page", false, false, null);
		LevelRenderer.writeArrow(pen, nextX, middle, "\u203a", shown.hasNext, "${svgId}-page-next");
		svg.endElement();
	}

	static void writeArrow(LevelRendererPen pen, double x, double middle, String arrow, bool moves, String id) {
		SvgWriter svg = pen.svg;
		svg.startElementString("g");
		svg.writeAttributeStringString("class", moves ? "stm-level-arrow" : "stm-level-arrow stm-level-pager-off");
		svg.writeAttributeStringString("id", id);
		pen.box(x, middle - 10.0, 20.0, 20.0, 4.0, moves ? pen.style.surface : pen.style.background, moves ? pen.style.divider : null, null);
		pen.text(x + 10.0, middle, arrow, 16.0, 700, moves ? pen.style.text : pen.style.muted, null, false, true, null);
		svg.endElement();
	}

	static String number(double value) {
		return DoubleToString.format(value);
	}
}
