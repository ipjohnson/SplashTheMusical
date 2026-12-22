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
			chosen = ListMembers.find<MockupState>(document.states, (MockupState s) => s.name == name!) ?? (throw MermaidParseException.ofMermaidDiagnostic(MockupProblems.error("UnknownState", (names.length == 0) ? "'${name!}' is not a state. The source has no states." : "'${name!}' is not a state. The states are ${MockupProblems.list(names, 0, names.length, "and")}.", 0, 0, 0)));
		}
		Set<String>? t19348_p = null;
		bool stacked = ((chosen == null) && (((t19348_p = context.shown) != null) && (t19348_p!.length > 0))) && (document.states.length > 0);
		MockupCascade cascade = MockupCascade(document, context.report);
		List<MockupFrame> all = <MockupFrame>[];
		Int32List drawn = Int32List(1);
		drawn[0] = 0;
		if (document.states.length == 0) {
			all.add(MockupLayoutStep.frameMockupDocumentMockupCascadeMockupStateMockupRenderContextRefInt(document, cascade, null, context, drawn));
		}
		List<MockupState> t19350_l = document.states;
		int t19351_n = t19350_l.length;
		for (int t19352_i = 0; t19352_i < t19351_n; t19352_i++) {
			MockupState state = t19350_l[t19352_i];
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
		List<MockupFrame> t19353_l = all;
		int t19354_n = t19353_l.length;
		for (int t19355_i = 0; t19355_i < t19354_n; t19355_i++) {
			MockupFrame frame = t19353_l[t19355_i];
			{
				canvasHeight = math.max(canvasHeight, frame.root.box.boxHeight);
			}
		}
		List<MockupFrame> frames = <MockupFrame>[];
		List<MockupFrame> t19356_l = all;
		int t19357_n = t19356_l.length;
		for (int t19358_i = 0; t19358_i < t19357_n; t19358_i++) {
			MockupFrame frame = t19356_l[t19358_i];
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
				MockupFrame t19359_new = frame.copy();
				t19359_new.x = stacked ? 0.0 : ((frames.length.toDouble()) * (document.canvasWidth + 24.0));
				frames.add(t19359_new);
			}
		}
		List<(MockupDeclaration, String)> t19360_l = cascade.runApproximations;
		int t19361_n = t19360_l.length;
		for (int t19362_i = 0; t19362_i < t19361_n; t19362_i++) {
			(MockupDeclaration, String) t19363_e = t19360_l[t19362_i];
			MockupDeclaration declaration = t19363_e.$1;
			String tag = t19363_e.$2;
			{
				MermaidDiagnostic t19364_new = MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(1, "'${declaration!.property}: ${declaration!.value}' is drawn without it on the run '${tag!}'. A run is not a box, and takes only color, font-family, font-size, font-weight, font-style, text-decoration and background.", declaration!.line, declaration!.column);
				t19364_new.code = "Approximated";
				t19364_new.length = declaration!.length;
				context.report(t19364_new);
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
		MockupFrame t19365_new = MockupFrame(root, texts, state, 0.0);
		t19365_new.prefix = document.prefixOf(state);
		return t19365_new;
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
		int t19371_p;
		box.inlineLines = ((t19371_p = style.display) == 0) || (t19371_p == 2);
		String? t19372_p = null;
		box.grid = (style.display == 5) && (!((((((t19372_p = node.tag) == "table") || (t19372_p == "tr")) || (t19372_p == "thead")) || (t19372_p == "tbody")) || (t19372_p == "tfoot")));
		box.gridColumnUnits = Int32List(style.gridColumns.length);
		box.gridColumnValues = Float64List(style.gridColumns.length);
		for (int i = 0; i < style.gridColumns.length; i++) {
			Int32List t19373_p = box.gridColumnUnits;
			Float64List t19374_p = box.gridColumnValues;
			int t19375_d = style.gridColumns[i]!.unit;
			double t19376_d = style.gridColumns[i]!.value;
			t19373_p[i] = t19375_d;
			t19374_p[i] = t19376_d;
		}
		box.gridColumnSpan = style.gridColumnSpan;
		box.wrap = style.wrap;
		box.clips = style.overflowHidden;
		box.table = node.tag == "table";
		String? t19377_p;
		box.rowGroup = (((t19377_p = node.tag) == "thead") || (t19377_p == "tbody")) || (t19377_p == "tfoot");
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
		int t19378_d = style.basis.unit;
		double t19379_d = style.basis.value;
		box.basisUnit = t19378_d;
		box.basisValue = t19379_d;
		int t19380_d = style.width.unit;
		double t19381_d = style.width.value;
		box.widthUnit = t19380_d;
		box.widthValue = t19381_d;
		int t19382_d = style.height.unit;
		double t19383_d = style.height.value;
		box.heightUnit = t19382_d;
		box.heightValue = t19383_d;
		int t19384_d = style.minWidth.unit;
		double t19385_d = style.minWidth.value;
		box.minWidthUnit = t19384_d;
		box.minWidthValue = t19385_d;
		int t19386_d = style.minHeight.unit;
		double t19387_d = style.minHeight.value;
		box.minHeightUnit = t19386_d;
		box.minHeightValue = t19387_d;
		int t19388_d = style.maxWidth.unit;
		double t19389_d = style.maxWidth.value;
		box.maxWidthUnit = t19388_d;
		box.maxWidthValue = t19389_d;
		int t19390_d = style.maxHeight.unit;
		double t19391_d = style.maxHeight.value;
		box.maxHeightUnit = t19390_d;
		box.maxHeightValue = t19391_d;
		box.position = style.position;
		int t19392_d = style.offsets[0]!.unit;
		double t19393_d = style.offsets[0]!.value;
		box.topUnit = t19392_d;
		box.topValue = t19393_d;
		int t19394_d = style.offsets[1]!.unit;
		double t19395_d = style.offsets[1]!.value;
		box.rightUnit = t19394_d;
		box.rightValue = t19395_d;
		int t19396_d = style.offsets[2]!.unit;
		double t19397_d = style.offsets[2]!.value;
		box.bottomUnit = t19396_d;
		box.bottomValue = t19397_d;
		int t19398_d = style.offsets[3]!.unit;
		double t19399_d = style.offsets[3]!.value;
		box.leftUnit = t19398_d;
		box.leftValue = t19399_d;
		double t19400_d = style.padding[0];
		double t19401_d = style.padding[1];
		double t19402_d = style.padding[2];
		double t19403_d = style.padding[3];
		box.paddingTop = t19400_d;
		box.paddingRight = t19401_d;
		box.paddingBottom = t19402_d;
		box.paddingLeft = t19403_d;
		double t19404_d = style.margin[0];
		double t19405_d = style.margin[1];
		double t19406_d = style.margin[2];
		double t19407_d = style.margin[3];
		box.marginTop = t19404_d;
		box.marginRight = t19405_d;
		box.marginBottom = t19406_d;
		box.marginLeft = t19407_d;
		bool t19408_d = style.marginAuto[0];
		bool t19409_d = style.marginAuto[1];
		bool t19410_d = style.marginAuto[2];
		bool t19411_d = style.marginAuto[3];
		box.marginTopAuto = t19408_d;
		box.marginRightAuto = t19409_d;
		box.marginBottomAuto = t19410_d;
		box.marginLeftAuto = t19411_d;
		if (((!box.hidden) && (style.position == 2)) && (ArrayIndexOf.indexOfBoolArrayBool(style.marginAuto, true) >= 0)) {
			throw MockupLayoutStep.problem("InvalidValue", node, "A box with 'position: absolute' takes no auto margin. Place it with its offsets, such as 'top: 0; right: 0'.");
		}
		double t19412_d = style.borderUsed(0);
		double t19413_d = style.borderUsed(1);
		double t19414_d = style.borderUsed(2);
		double t19415_d = style.borderUsed(3);
		box.borderTop = t19412_d;
		box.borderRight = t19413_d;
		box.borderBottom = t19414_d;
		box.borderLeft = t19415_d;
		MockupElement? element = null;
		String? shown = null;
		if (((element = node.element) != null) && (((shown = MockupRenderer.shownText(element!)) != null) && (shown!.length > 0))) {
			node.shown = texts.addStringMockupStyle(shown!, style);
		}
		String? text = null;
		if (((text = (node.element == null) ? null : node.element!.text) != null) && (text!.length > 0)) {
			MockupNode t19421_new = MockupNode();
			t19421_new.parent = node;
			t19421_new.style = style;
			t19421_new.run = texts.addStringMockupStyle(text!, style);
			node.children.add(t19421_new);
		} else {
			List<MockupRun>? runs = null;
			if ((runs = (node.element == null) ? null : node.element!.runs) != null) {
				List<MockupPiece> pieces = <MockupPiece>[];
				MockupLayoutStep.pieces(node, runs!, pieces);
				if (pieces.length > 0) {
					MockupNode t19423_new = MockupNode();
					t19423_new.parent = node;
					t19423_new.style = style;
					t19423_new.run = texts.addListMockupStyle(pieces, style);
					node.children.add(t19423_new);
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
		List<MockupRun> t19425_l = runs;
		int t19426_n = t19425_l.length;
		for (int t19427_i = 0; t19427_i < t19426_n; t19427_i++) {
			MockupRun run = t19425_l[t19427_i];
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
		List<MockupNode> t19429_l = node.children;
		int t19430_n = t19429_l.length;
		for (int t19431_i = 0; t19431_i < t19430_n; t19431_i++) {
			MockupNode child = t19429_l[t19431_i];
			{
				MockupLayoutStep.checkTables(child);
			}
		}
	}

	static void checkTable(MockupNode table) {
		int columns = 0;
		List<List<(MockupNode, int, int)>> rows = <List<(MockupNode, int, int)>>[];
		List<MockupNode> t19432_l = MockupLayoutStep.rows(table);
		int t19433_n = t19432_l.length;
		for (int t19434_i = 0; t19434_i < t19433_n; t19434_i++) {
			MockupNode row = t19432_l[t19434_i];
			{
				MockupStyle style = row.style;
				for (int side = 0; side < 4; side++) {
					if ((((style.borderUsed(side) > 0.0) || (style.padding[side] != 0.0)) || (style.margin[side] != 0.0)) || style.marginAuto[side]) {
						throw MockupLayoutStep.problem("InvalidValue", row, "A row draws no border and has no padding or margin. Put them on its cells, such as 'td { border-bottom: 1px solid #ccc }'.");
					}
				}
				List<(MockupNode, int, int)> cells = <(MockupNode, int, int)>[];
				int column = 0;
				List<MockupNode> t19435_l = row.children;
				int t19436_n = t19435_l.length;
				for (int t19437_i = 0; t19437_i < t19436_n; t19437_i++) {
					MockupNode cell = t19435_l[t19437_i];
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
			List<(MockupNode, int, int)> t19438_l = rows[r];
			int t19439_n = t19438_l.length;
			for (int t19440_i = 0; t19440_i < t19439_n; t19440_i++) {
				(MockupNode, int, int) t19441_e = t19438_l[t19440_i];
				MockupNode cell = t19441_e.$1;
				int start = t19441_e.$2;
				int span = t19441_e.$3;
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
		List<List<(MockupNode, int, int)>> t19442_l = rows;
		int t19443_n = t19442_l.length;
		for (int t19444_i = 0; t19444_i < t19443_n; t19444_i++) {
			List<(MockupNode, int, int)> cells = t19442_l[t19444_i];
			{
				List<(MockupNode, int, int)> t19445_l = cells;
				int t19446_n = t19445_l.length;
				for (int t19447_i = 0; t19447_i < t19446_n; t19447_i++) {
					(MockupNode, int, int) t19448_e = t19445_l[t19447_i];
					MockupNode cell = t19448_e.$1;
					int start = t19448_e.$2;
					int span = t19448_e.$3;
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
		List<MockupNode> t19450_l = table.children;
		int t19451_n = t19450_l.length;
		for (int t19452_i = 0; t19452_i < t19451_n; t19452_i++) {
			MockupNode child = t19450_l[t19452_i];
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
				List<MockupNode> t19453_l = child.children;
				int t19454_n = t19453_l.length;
				for (int t19455_i = 0; t19455_i < t19454_n; t19455_i++) {
					MockupNode row = t19453_l[t19455_i];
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
		List<MockupNode> t19456_l = node.children;
		int t19457_n = t19456_l.length;
		for (int t19458_i = 0; t19458_i < t19457_n; t19458_i++) {
			MockupNode child = t19456_l[t19458_i];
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
		return MermaidParseException.ofMermaidDiagnostic(MockupProblems.error(code, message, (node.element == null) ? 0 : node.element!.line, (node.element == null) ? 0 : node.element!.column, 0));
	}
}
