// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class MockupLayoutStep {
	static const double FrameGap = 24.0;
	static const double LabelHeight = 28.0;
	static const double TitleHeight = 32.0;

	static MockupLayout run(MockupDocument document, MockupRenderContext context) {
		MockupState? chosen = null;
		String? name = null;
		if ((name = context.state) != null) {
			List<String?> names = List<String?>.of(<String?>[...document.states.map((MockupState s) => s.name).toList()], growable: false);
			chosen = ListMembers.find<MockupState>(document.states, (MockupState s) => s.name == name!) ?? (throw MermaidParseException.ofMermaidDiagnostic(MockupProblems.error("UnknownState", (names.length == 0) ? "'${name!}' is not a state. The source has no states." : "'${name!}' is not a state. The states are ${MockupProblems.list(names, 0, names.length, "and")}.", 0, 0, 0, null)));
		}
		Set<String>? t19877_p = null;
		bool stacked = ((chosen == null) && (((t19877_p = context.shown) != null) && (t19877_p!.length > 0))) && (document.states.length > 0);
		MockupCascade cascade = MockupCascade(document, context.report);
		List<MockupFrame> all = <MockupFrame>[];
		Int32List drawn = Int32List(1);
		drawn[0] = 0;
		if (document.states.length == 0) {
			all.add(MockupLayoutStep.frameMockupDocumentMockupCascadeMockupStateMockupRenderContextRefInt(document, cascade, null, context, drawn));
		}
		List<MockupState> t19879_l = document.states;
		int t19880_n = t19879_l.length;
		for (int t19881_i = 0; t19881_i < t19880_n; t19881_i++) {
			MockupState state = t19879_l[t19881_i];
			{
				bool draws = (chosen == null) ? ((!stacked) || context.shown!.contains(state.name)) : (state == chosen!);
				if (draws) {
					all.add(MockupLayoutStep.frameMockupDocumentMockupCascadeMockupStateMockupRenderContextRefInt(document, cascade, state, context, drawn));
				} else {
					all.add(MockupLayoutStep.frameMockupDocumentMockupCascadeMockupStateMockupRenderContext(document, cascade, state, context));
				}
			}
		}
		double canvasHeight = 0.0;
		List<MockupFrame> t19882_l = all;
		int t19883_n = t19882_l.length;
		for (int t19884_i = 0; t19884_i < t19883_n; t19884_i++) {
			MockupFrame frame = t19882_l[t19884_i];
			{
				canvasHeight = math.max(canvasHeight, frame.root.box.boxHeight);
			}
		}
		List<MockupFrame> frames = <MockupFrame>[];
		List<MockupFrame> t19885_l = all;
		int t19886_n = t19885_l.length;
		for (int t19887_i = 0; t19887_i < t19886_n; t19887_i++) {
			MockupFrame frame = t19885_l[t19887_i];
			{
				if ((chosen != null) && ((frame.state == null) || (!(frame.state! == chosen!)))) {
					continue;
				}
				if (stacked && ((frame.state == null) || (!context.shown!.contains(frame.state!.name)))) {
					continue;
				}
				if (frame.root.box.boxHeight != canvasHeight) {
					PwtLayout.run(frame.root.box, document.canvasWidth, canvasHeight, true, frame.texts);
				}
				MockupFrame t19888_new = frame.copy();
				t19888_new.x = stacked ? 0.0 : ((frames.length.toDouble()) * (document.canvasWidth + 24.0));
				frames.add(t19888_new);
			}
		}
		List<(MockupDeclaration, String)> t19889_l = cascade.runApproximations;
		int t19890_n = t19889_l.length;
		for (int t19891_i = 0; t19891_i < t19890_n; t19891_i++) {
			(MockupDeclaration, String) t19892_e = t19889_l[t19891_i];
			MockupDeclaration declaration = t19892_e.$1;
			String tag = t19892_e.$2;
			{
				MermaidDiagnostic t19893_new = MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(1, "'${declaration!.property}: ${declaration!.value}' is drawn without it on the run '${tag!}'. A run is not a box, and takes only color, font-family, font-size, font-weight, font-style, text-decoration and background.", declaration!.line, declaration!.column);
				t19893_new.code = "Approximated";
				t19893_new.length = declaration!.length;
				t19893_new.file = declaration!.file;
				context.report(t19893_new);
			}
		}
		context.checkpoint.check(0, 0);
		int row = stacked ? 1 : frames.length;
		double width = ((row.toDouble()) * document.canvasWidth) + (((row - 1).toDouble()) * 24.0);
		double height = canvasHeight + ((row > 1) ? 28.0 : 0.0);
		String? title = CharIsWhiteSpace.isNullOrWhiteSpace(document.title) ? null : StringTrim.trimString(document.title!);
		double top = (title == null) ? 0.0 : 32.0;
		MockupLayout layout = MockupLayout(frames, document.canvasWidth, canvasHeight, width, height + top);
		layout.viewBox = SvgViewBox.ofDoubleDoubleDoubleDouble(0.0, -top, width, height + top);
		layout.title = title;
		layout.stacked = stacked;
		layout.final_ = stacked ? (ListMembers.find<MockupFrame>(frames, (MockupFrame f) => ((f.state == null) ? null : f.state!.name) == context.final_) ?? frames[0]) : null;
		MockupWarnings.report(layout, cascade, context);
		return layout;
	}

	static MockupFrame frameMockupDocumentMockupCascadeMockupStateMockupRenderContext(MockupDocument document, MockupCascade cascade, MockupState? state, MockupRenderContext context) {
		Int32List elements = Int32List(1);
		elements[0] = 0;
		return MockupLayoutStep.frameMockupDocumentMockupCascadeMockupStateMockupRenderContextRefInt(document, cascade, state, context, elements);
	}

	static MockupFrame frameMockupDocumentMockupCascadeMockupStateMockupRenderContextRefInt(MockupDocument document, MockupCascade cascade, MockupState? state, MockupRenderContext context, Int32List elements) {
		MockupNode root = cascade.root(document, MockupLayoutStep.isDark(context.themeVariables), state, context.lookVariables);
		MockupTexts texts = MockupTexts(context.textMeasurer);
		MockupLayoutStep.build(root, texts, context, elements);
		MockupLayoutStep.checkTables(root);
		PwtLayout.run(root.box, document.canvasWidth, document.canvasHeight ?? 0.0, document.canvasHeight != null, texts);
		MockupFrame t19894_new = MockupFrame(root, texts, state, 0.0);
		t19894_new.prefix = document.prefixOf(state);
		return t19894_new;
	}

	static bool isDark(MermaidValue? theme) {
		if (!((theme != null) && (theme!.kind == 5))) {
			return false;
		}
		MermaidValue? darkMode = null;
		if (((darkMode = theme!.getItem("darkMode")) != null) && PreambleParser.isTruthy(darkMode!)) {
			return true;
		}
		Float64List alpha = Float64List(1);
		MermaidValue? background = null;
		return (((((background = theme!.getItem("background")) != null) && (background!.kind == 3)) && Khroma.tryRgba(background!.string, Float64List(1), Float64List(1), Float64List(1), alpha)) && (alpha[0] > 0.0)) && Khroma.isDark(background!.string);
	}

	static bool cuts(MockupStyle style) {
		return (style.ellipsis && style.overflowHidden) && style.noWrap;
	}

	static void build(MockupNode node, MockupTexts texts, MockupRenderContext context, Int32List elements) {
		context.checkpoint.check(0, 0);
		MockupElement? counted = null;
		if (((counted = node.element) != null) && ((++elements[0]) > context.limits.maxElements)) {
			throw MermaidResourceLimitException("MaxElements", elements[0], context.limits.maxElements, counted!.line, counted!.column);
		}
		MockupStyle style = node.style;
		PwtBox box = node.box;
		box.hidden = style.displayNone;
		box.row = style.directionSet ? style.row : style.inline;
		box.inline = style.inline;
		int t19900_p;
		box.inlineLines = ((t19900_p = style.display) == 0) || (t19900_p == 2);
		String? t19901_p = null;
		box.grid = (style.display == 5) && (!((((((t19901_p = node.tag) == "table") || (t19901_p == "tr")) || (t19901_p == "thead")) || (t19901_p == "tbody")) || (t19901_p == "tfoot")));
		box.gridColumnUnits = Int32List(style.gridColumns.length);
		box.gridColumnValues = Float64List(style.gridColumns.length);
		for (int i = 0; i < style.gridColumns.length; i++) {
			Int32List t19902_p = box.gridColumnUnits;
			Float64List t19903_p = box.gridColumnValues;
			int t19904_d = style.gridColumns[i]!.unit;
			double t19905_d = style.gridColumns[i]!.value;
			t19902_p[i] = t19904_d;
			t19903_p[i] = t19905_d;
		}
		box.gridColumnSpan = style.gridColumnSpan;
		box.wrap = style.wrap;
		box.clips = style.overflowHidden;
		box.table = node.tag == "table";
		String? t19906_p;
		box.rowGroup = (((t19906_p = node.tag) == "thead") || (t19906_p == "tbody")) || (t19906_p == "tfoot");
		box.caption = node.tag == "caption";
		box.legend = node.tag == "legend";
		box.fixedLayout = style.fixedLayout;
		box.columnSpan = ((node.element == null) ? null : node.element!.columnSpan) ?? 1;
		box.verticalAlign = style.verticalAlign;
		box.justify = style.justify;
		box.alignItems = style.alignItems;
		box.alignSelf = style.alignSelf;
		box.rowGap = style.rowGap;
		box.columnGap = style.columnGap;
		box.grow = style.grow;
		box.shrink = style.shrink;
		int t19907_d = style.basis.unit;
		double t19908_d = style.basis.value;
		box.basisUnit = t19907_d;
		box.basisValue = t19908_d;
		int t19909_d = style.width.unit;
		double t19910_d = style.width.value;
		box.widthUnit = t19909_d;
		box.widthValue = t19910_d;
		int t19911_d = style.height.unit;
		double t19912_d = style.height.value;
		box.heightUnit = t19911_d;
		box.heightValue = t19912_d;
		int t19913_d = style.minWidth.unit;
		double t19914_d = style.minWidth.value;
		box.minWidthUnit = t19913_d;
		box.minWidthValue = t19914_d;
		int t19915_d = style.minHeight.unit;
		double t19916_d = style.minHeight.value;
		box.minHeightUnit = t19915_d;
		box.minHeightValue = t19916_d;
		int t19917_d = style.maxWidth.unit;
		double t19918_d = style.maxWidth.value;
		box.maxWidthUnit = t19917_d;
		box.maxWidthValue = t19918_d;
		int t19919_d = style.maxHeight.unit;
		double t19920_d = style.maxHeight.value;
		box.maxHeightUnit = t19919_d;
		box.maxHeightValue = t19920_d;
		box.position = style.position;
		int t19921_d = style.offsets[0]!.unit;
		double t19922_d = style.offsets[0]!.value;
		box.topUnit = t19921_d;
		box.topValue = t19922_d;
		int t19923_d = style.offsets[1]!.unit;
		double t19924_d = style.offsets[1]!.value;
		box.rightUnit = t19923_d;
		box.rightValue = t19924_d;
		int t19925_d = style.offsets[2]!.unit;
		double t19926_d = style.offsets[2]!.value;
		box.bottomUnit = t19925_d;
		box.bottomValue = t19926_d;
		int t19927_d = style.offsets[3]!.unit;
		double t19928_d = style.offsets[3]!.value;
		box.leftUnit = t19927_d;
		box.leftValue = t19928_d;
		double t19929_d = style.padding[0];
		double t19930_d = style.padding[1];
		double t19931_d = style.padding[2];
		double t19932_d = style.padding[3];
		box.paddingTop = t19929_d;
		box.paddingRight = t19930_d;
		box.paddingBottom = t19931_d;
		box.paddingLeft = t19932_d;
		double t19933_d = style.margin[0];
		double t19934_d = style.margin[1];
		double t19935_d = style.margin[2];
		double t19936_d = style.margin[3];
		box.marginTop = t19933_d;
		box.marginRight = t19934_d;
		box.marginBottom = t19935_d;
		box.marginLeft = t19936_d;
		bool t19937_d = style.marginAuto[0];
		bool t19938_d = style.marginAuto[1];
		bool t19939_d = style.marginAuto[2];
		bool t19940_d = style.marginAuto[3];
		box.marginTopAuto = t19937_d;
		box.marginRightAuto = t19938_d;
		box.marginBottomAuto = t19939_d;
		box.marginLeftAuto = t19940_d;
		if (((!box.hidden) && (style.position == 2)) && (ArrayIndexOf.indexOfBoolArrayBool(style.marginAuto, true) >= 0)) {
			throw MockupLayoutStep.problem("InvalidValue", node, "A box with 'position: absolute' takes no auto margin. Place it with its offsets, such as 'top: 0; right: 0'.");
		}
		double t19941_d = style.borderUsed(0);
		double t19942_d = style.borderUsed(1);
		double t19943_d = style.borderUsed(2);
		double t19944_d = style.borderUsed(3);
		box.borderTop = t19941_d;
		box.borderRight = t19942_d;
		box.borderBottom = t19943_d;
		box.borderLeft = t19944_d;
		MockupElement? element = null;
		String? shown = null;
		if (((element = node.element) != null) && (((shown = MockupRenderer.shownText(element!)) != null) && (shown!.length > 0))) {
			node.shown = texts.addStringMockupStyle(shown!, style);
		}
		String? text = null;
		if (((text = (node.element == null) ? null : node.element!.text) != null) && (text!.length > 0)) {
			MockupNode t19950_new = MockupNode();
			t19950_new.parent = node;
			t19950_new.style = style;
			t19950_new.run = texts.addStringMockupStyle(text!, style);
			node.children.add(t19950_new);
		} else {
			List<MockupRun>? runs = null;
			if ((runs = (node.element == null) ? null : node.element!.runs) != null) {
				List<MockupPiece> pieces = <MockupPiece>[];
				MockupLayoutStep.pieces(node, runs!, pieces);
				if (pieces.length > 0) {
					MockupNode t19952_new = MockupNode();
					t19952_new.parent = node;
					t19952_new.style = style;
					t19952_new.run = texts.addListMockupStyle(pieces, style);
					node.children.add(t19952_new);
				}
			}
		}
		List<PwtBox?> children = List<PwtBox?>.filled(node.children.length, null);
		int items = 0;
		for (int i = 0; i < children.length; i++) {
			MockupNode child = node.children[i];
			if ((child.tag == "li") && (!child.style.displayNone)) {
				items++;
				String? marker = null;
				if ((marker = MockupLayoutStep.marker(child.style.listStyle, items)) != null) {
					child.marker = texts.addStringMockupStyle(marker!, child.style);
				}
			}
			if (child.run >= 0) {
				child.box.content = child.run;
				if (MockupLayoutStep.cuts(child.style)) {
					child.box.clips = true;
					child.box.maxWidthUnit = 2;
					child.box.maxWidthValue = 100.0;
				}
			} else {
				MockupLayoutStep.build(child, texts, context, elements);
			}
			children[i] = child.box;
		}
		box.children = children;
	}

	static String? marker(int style, int number) {
		return (style == 0) ? "\u2022" : ((style == 1) ? "${number.toString()}." : null);
	}

	static void pieces(MockupNode holder, List<MockupRun> runs, List<MockupPiece> into) {
		MockupNode? owner = holder.isRun ? holder : null;
		int inline = 0;
		MockupRun? previous = null;
		List<MockupRun> t19954_l = runs;
		int t19955_n = t19954_l.length;
		for (int t19956_i = 0; t19956_i < t19955_n; t19956_i++) {
			MockupRun run = t19954_l[t19956_i];
			{
				MockupNode? node = (run.element == null) ? null : holder.inlines[inline++];
				if (run.isBreak) {
					into.add(MockupPiece.ofStringMockupStyleMockupNodeBool("", holder.style, owner, true));
					previous = null;
					continue;
				}
				if (MockupRun.first(run) == 0) {
					continue;
				}
				if ((previous != null) && MockupRun.spaced(previous!, run)) {
					into.add(MockupPiece.ofStringMockupStyleMockupNodeBool(" ", holder.style, owner, false));
				}
				if (node == null) {
					into.add(MockupPiece.ofStringMockupStyleMockupNodeBool(run.text!, holder.style, owner, false));
				} else {
					List<MockupRun>? inner = null;
					if ((inner = node!.element!.runs) != null) {
						MockupLayoutStep.pieces(node!, inner!, into);
					} else {
						into.add(MockupPiece.ofStringMockupStyleMockupNodeBool(node!.element!.text ?? "", node!.style, node!, false));
					}
				}
				previous = run;
			}
		}
	}

	static void checkTables(MockupNode node) {
		if (node.box.hidden) {
			return;
		}
		if (node.tag == "table") {
			MockupLayoutStep.checkTable(node);
		}
		List<MockupNode> t19958_l = node.children;
		int t19959_n = t19958_l.length;
		for (int t19960_i = 0; t19960_i < t19959_n; t19960_i++) {
			MockupNode child = t19958_l[t19960_i];
			{
				MockupLayoutStep.checkTables(child);
			}
		}
	}

	static void checkTable(MockupNode table) {
		int columns = 0;
		List<List<(MockupNode, int, int)>> rows = <List<(MockupNode, int, int)>>[];
		List<MockupNode> t19961_l = MockupLayoutStep.rows(table);
		int t19962_n = t19961_l.length;
		for (int t19963_i = 0; t19963_i < t19962_n; t19963_i++) {
			MockupNode row = t19961_l[t19963_i];
			{
				MockupStyle style = row.style;
				for (int side = 0; side < 4; side++) {
					if ((((style.borderUsed(side) > 0.0) || (style.padding[side] != 0.0)) || (style.margin[side] != 0.0)) || style.marginAuto[side]) {
						throw MockupLayoutStep.problem("InvalidValue", row, "A row draws no border and has no padding or margin. Put them on its cells, such as 'td { border-bottom: 1px solid #ccc }'.");
					}
				}
				List<(MockupNode, int, int)> cells = <(MockupNode, int, int)>[];
				int column = 0;
				List<MockupNode> t19964_l = row.children;
				int t19965_n = t19964_l.length;
				for (int t19966_i = 0; t19966_i < t19965_n; t19966_i++) {
					MockupNode cell = t19964_l[t19966_i];
					{
						if (!cell.box.inFlow) {
							continue;
						}
						for (int side = 0; side < 4; side++) {
							if ((cell.style.margin[side] != 0.0) || cell.style.marginAuto[side]) {
								throw MockupLayoutStep.problem("InvalidValue", cell, "A cell has no margin, because the cells of a table touch. Space what it holds with its padding.");
							}
						}
						int span = cell.box.columnSpan;
						cells.add((cell, column, span));
						column += span;
					}
				}
				columns = math.max(columns, column);
				rows.add(cells);
			}
		}
		bool isFixed = table.style.fixedLayout && (table.style.width.unit != 0);
		List<bool> pixels = List<bool>.filled(columns, false);
		List<bool> percents = List<bool>.filled(columns, false);
		MockupNode? percent = null;
		for (int r = 0; (r < rows.length) && ((r == 0) || (!isFixed)); r++) {
			List<(MockupNode, int, int)> t19967_l = rows[r];
			int t19968_n = t19967_l.length;
			for (int t19969_i = 0; t19969_i < t19968_n; t19969_i++) {
				(MockupNode, int, int) t19970_e = t19967_l[t19969_i];
				MockupNode cell = t19970_e.$1;
				int start = t19970_e.$2;
				int span = t19970_e.$3;
				{
					int width = cell!.style.width.unit;
					if (((width == 2) && (span > 1)) && (!isFixed)) {
						throw MockupLayoutStep.problem("InvalidValue", cell!, "A cell that spans columns takes a width in pixels and not a percentage. Give the percentage to a cell of one column.");
					}
					if (width == 2) {
						percent = percent ?? cell!;
					}
					for (int i = start; i < (start + span); i++) {
						pixels[i] |= width == 1;
						percents[i] |= width == 2;
					}
				}
			}
		}
		for (int i = 0; (i < columns) && (percent != null); i++) {
			if ((!pixels[i]) && (!percents[i])) {
				throw MockupLayoutStep.problem("InvalidValue", percent!, "A '${percent!.tag ?? ""}' has a percentage width beside column ${i + 1}, which has none. Give every column of the table a width, in pixels or as a percentage, or give this cell a width in pixels.");
			}
		}
		if (isFixed) {
			return;
		}
		List<List<(MockupNode, int, int)>> t19971_l = rows;
		int t19972_n = t19971_l.length;
		for (int t19973_i = 0; t19973_i < t19972_n; t19973_i++) {
			List<(MockupNode, int, int)> cells = t19971_l[t19973_i];
			{
				List<(MockupNode, int, int)> t19974_l = cells;
				int t19975_n = t19974_l.length;
				for (int t19976_i = 0; t19976_i < t19975_n; t19976_i++) {
					(MockupNode, int, int) t19977_e = t19974_l[t19976_i];
					MockupNode cell = t19977_e.$1;
					int start = t19977_e.$2;
					int span = t19977_e.$3;
					{
						bool automatic = false;
						for (int i = start; i < (start + span); i++) {
							automatic |= (!pixels[i]) && (!percents[i]);
						}
						MockupNode? inner = null;
						if (automatic && ((inner = MockupLayoutStep.innerTable(cell!)) != null)) {
							throw MockupLayoutStep.problem("InvalidElement", inner!, "A table inside a cell of a column of automatic width is not supported. Give the column a width in pixels on a cell, such as 'style: \"width: 240px\"', or give the outer table a width and 'table-layout: fixed'.");
						}
					}
				}
			}
		}
	}

	static List<MockupNode> rows(MockupNode table) {
		List<MockupNode> rows = <MockupNode>[];
		List<MockupNode> t19979_l = table.children;
		int t19980_n = t19979_l.length;
		for (int t19981_i = 0; t19981_i < t19980_n; t19981_i++) {
			MockupNode child = t19979_l[t19981_i];
			{
				if (!child.box.inFlow) {
					continue;
				}
				if (!child.box.rowGroup) {
					rows.add(child);
					continue;
				}
				for (int side = 0; side < 4; side++) {
					if ((((child.style.borderUsed(side) > 0.0) || (child.style.padding[side] != 0.0)) || (child.style.margin[side] != 0.0)) || child.style.marginAuto[side]) {
						throw MockupLayoutStep.problem("InvalidValue", child, "A '${child.tag ?? ""}' draws no border and has no padding or margin. Put them on its cells, such as '${child.tag ?? ""} th { border-bottom: 1px solid #ccc }'.");
					}
				}
				List<MockupNode> t19982_l = child.children;
				int t19983_n = t19982_l.length;
				for (int t19984_i = 0; t19984_i < t19983_n; t19984_i++) {
					MockupNode row = t19982_l[t19984_i];
					{
						if (row.box.inFlow) {
							rows.add(row);
						}
					}
				}
			}
		}
		return rows;
	}

	static MockupNode? innerTable(MockupNode node) {
		List<MockupNode> t19985_l = node.children;
		int t19986_n = t19985_l.length;
		for (int t19987_i = 0; t19987_i < t19986_n; t19987_i++) {
			MockupNode child = t19985_l[t19987_i];
			{
				if (child.box.hidden || (child.run >= 0)) {
					continue;
				}
				if (child.tag == "table") {
					return child;
				}
				MockupNode? found = null;
				if ((found = MockupLayoutStep.innerTable(child)) != null) {
					return found!;
				}
			}
		}
		return null;
	}

	static MermaidParseException problem(String code, MockupNode node, String message) {
		return MermaidParseException.ofMermaidDiagnostic(MockupProblems.error(code, message, (node.element == null) ? 0 : node.element!.line, (node.element == null) ? 0 : node.element!.column, 0, (node.element == null) ? null : node.element!.file));
	}
}
