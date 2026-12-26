// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupWarnings {
	static const double MinContrast = 4.5;
	static final MockupColor Paper = MockupColor.ofDoubleDoubleDoubleDoubleBool(255.0, 255.0, 255.0, 1.0, false);
	late final MockupLayout _layout;
	late final MockupRenderContext _context;
	final Set<MockupElement> _cut = <MockupElement>{};
	final Set<MockupElement> _outside = <MockupElement>{};
	final Set<MockupElement> _faint = <MockupElement>{};
	late MockupTexts _texts;

	MockupWarnings(MockupLayout layout, MockupRenderContext context) {
		this._layout = layout;
		this._context = context;
		this._texts = layout.texts;
	}

	static void report(MockupLayout layout, MockupCascade cascade, MockupRenderContext context) {
		MockupWarnings warnings = MockupWarnings(layout, context);
		List<MockupFrame> t20839_l = layout.frames;
		int t20840_n = t20839_l.length;
		for (int t20841_i = 0; t20841_i < t20840_n; t20841_i++) {
			MockupFrame frame = t20839_l[t20841_i];
			{
				warnings._texts = frame.texts;
				warnings.visit(frame.root, 0.0, 0.0, false, false, false, MockupWarnings.Paper);
			}
		}
		List<(MockupSelector, String?)> t20842_l = cascade.unmatched();
		int t20843_n = t20842_l.length;
		for (int t20844_i = 0; t20844_i < t20843_n; t20844_i++) {
			(MockupSelector, String?) t20845_e = t20842_l[t20844_i];
			MockupSelector selector = t20845_e.$1;
			String? component = t20845_e.$2;
			{
				if (MockupWarnings.namesDark(selector!)) {
					continue;
				}
				context.report(MockupProblems.warning("UnmatchedRule", (component == null) ? "The selector '${selector!.text}' matches no element, so its rule draws nothing. Check its tags, classes and ids against the elements of body." : "The selector '${selector!.text}' of ${component!}'s style matches no element, so its rule draws nothing. It reaches only the root of each use of ${component!}, which ':scope' selects, and what is under it, so check its tags, classes and ids against the body of ${component!} and what its uses give its slots.", selector!.line, selector!.column, 0, null));
			}
		}
	}

	static bool namesDark(MockupSelector selector) {
		List<MockupCompound> t20846_l = selector.compounds;
		int t20847_n = t20846_l.length;
		for (int t20848_i = 0; t20848_i < t20847_n; t20848_i++) {
			MockupCompound compound = t20846_l[t20848_i];
			{
				if (compound.classes.contains("dark")) {
					return true;
				}
			}
		}
		return false;
	}

	void visit(MockupNode node, double originX, double originY, bool clipped, bool blockClipped, bool outside, MockupColor background) {
		PwtBox box = node.box;
		if (box.hidden) {
			return;
		}
		MockupStyle style = node.style;
		double x = (originX + box.x) + box.shiftX;
		double y = (originY + box.y) + box.shiftY;
		if (node.run >= 0) {
			MockupElement? owner = null;
			MockupNode? parent = null;
			if ((!style.visibilityHidden) && (((parent = node.parent) != null) && ((owner = parent!.element) != null))) {
				this.checkText(node, owner!, parent!, originX, originY, x, y, background);
			}
			return;
		}
		bool shown = !style.visibilityHidden;
		bool positioned = (node.parent != null) && (style.position != 0);
		if (positioned) {
			clipped = (style.position == 2) ? blockClipped : clipped;
			outside = false;
		}
		if (shown) {
			MockupColor fill = style.resolve(style.background);
			if (fill.a > 0.0) {
				background = MockupWarnings.over(fill, background);
			}
		}
		MockupElement? element = null;
		if (shown && ((element = node.element) != null)) {
			if (((!clipped) && (!outside)) && this.outside(element!, x, y, box.boxWidth, box.boxHeight)) {
				outside = true;
			}
			if (element!.drawsPart && (node.shown >= 0)) {
				this.checkField(node, element!, background);
			}
		}
		clipped |= style.overflowHidden;
		if (positioned || (node.parent == null)) {
			blockClipped = clipped;
		}
		List<MockupNode> t20852_l = node.children;
		int t20853_n = t20852_l.length;
		for (int t20854_i = 0; t20854_i < t20853_n; t20854_i++) {
			MockupNode child = t20852_l[t20854_i];
			{
				this.visit(child, x, y, clipped, blockClipped, outside, background);
			}
		}
	}

	bool outside(MockupElement element, double x, double y, double width, double height) {
		double canvasWidth = this._layout.canvasWidth;
		double canvasHeight = this._layout.canvasHeight;
		List<String> edges = <String>[];
		if (x < (-1.0)) {
			edges.add("starts ${MockupWarnings.pixels(-x)} px left of it");
		}
		if ((x + width) > (canvasWidth + 1.0)) {
			edges.add("ends ${MockupWarnings.pixels((x + width) - canvasWidth)} px right of it");
		}
		if (y < (-1.0)) {
			edges.add("starts ${MockupWarnings.pixels(-y)} px above it");
		}
		if ((y + height) > (canvasHeight + 1.0)) {
			edges.add("ends ${MockupWarnings.pixels((y + height) - canvasHeight)} px below it");
		}
		if (edges.length == 0) {
			return false;
		}
		if (this._outside.add(element)) {
			String canvas = ((x + width) > (canvasWidth + 1.0)) ? ", or give the canvas room for it, such as 'canvas: { width: ${MockupWarnings.pixels((x + width).ceilToDouble())} }'" : "";
			List<String?> crossed = List<String?>.of(edges, growable: false);
			this._context.report(MockupProblems.warning("OffCanvas", "'${MockupWarnings.key(element)}' is drawn outside the canvas of ${MockupWarnings.pixels(canvasWidth)} by ${MockupWarnings.pixels(canvasHeight)} px: it ${MockupProblems.list(crossed, 0, crossed.length, "and")}. Make it smaller or move it${canvas}.", element.line, element.column, 0, element.file));
		}
		return true;
	}

	void checkText(MockupNode node, MockupElement owner, MockupNode parent, double parentX, double parentY, double x, double y, MockupColor background) {
		MockupStyle style = node.style;
		PwtBox box = node.box;
		int run = node.run;
		String text = this._texts.text(run);
		List<MockupLine> lines = this._texts.lines(run, box.boxWidth);
		double widest = 0.0;
		double drawnLeft = 1.7976931348623157E+308;
		double drawnRight = -1.7976931348623157E+308;
		for (int i = 0; i < lines.length; i++) {
			double width = lines[i].width;
			widest = math.max(widest, width);
			int t20855_s = 0;
			double left = (width > (box.boxWidth + 0.01)) ? x : (((t20855_s = style.textAlign) == 1) ? (x + ((box.boxWidth - width) / 2.0)) : ((t20855_s == 2) ? ((x + box.boxWidth) - width) : x));
			drawnLeft = math.min(drawnLeft, left);
			drawnRight = math.max(drawnRight, left + width);
		}
		PwtBox outer = parent.box;
		double contentLeft = (parentX + outer.borderLeft) + outer.paddingLeft;
		double contentTop = parentY + outer.contentTop;
		double contentWidth = math.max(0.0, outer.boxWidth - outer.frameWidth);
		double contentHeight = math.max(0.0, outer.boxHeight - outer.frameHeight);
		double height = (lines.length == 0) ? 0.0 : (lines[lines.length - 1].top + lines[lines.length - 1].height);
		String how = parent.style.overflowHidden ? "is cut" : "runs past it";
		String? cut = null;
		if (MockupLayoutStep.cuts(style) && (widest > (box.boxWidth + 1.0))) {
			cut = "is ${MockupWarnings.pixels(widest)} px wide in a box of ${MockupWarnings.pixels(box.boxWidth)} px, and is cut with an ellipsis";
		} else if (widest > (contentWidth + 1.0)) {
			cut = "is ${MockupWarnings.pixels(widest)} px wide in a box of ${MockupWarnings.pixels(contentWidth)} px, and ${how}";
		} else if ((lines.length > 0) && ((drawnLeft < (contentLeft - 1.0)) || (drawnRight > ((contentLeft + contentWidth) + 1.0)))) {
			double past = math.max(contentLeft - drawnLeft, (drawnRight - contentLeft) - contentWidth);
			cut = "is ${MockupWarnings.pixels(widest)} px wide and is placed ${MockupWarnings.pixels(past)} px past the side of its box of ${MockupWarnings.pixels(contentWidth)} px, and ${how}";
		} else if ((y + height) > ((contentTop + contentHeight) + 1.0)) {
			cut = "is ${lines.length} ${(lines.length == 1) ? "line" : "lines"}, ${MockupWarnings.pixels(height)} px tall, in a box ${MockupWarnings.pixels(contentHeight)} px tall, and ${how}";
		}
		if ((cut != null) && this._cut.add(owner)) {
			this._context.report(MockupProblems.warning("TextCut", "The text '${MockupWarnings.quote(text)}' ${cut!}. Give its box more room, or the text fewer words.", owner.line, owner.column, 0, owner.file));
		}
		this.checkContrast(owner, text, style.color, background);
	}

	void checkField(MockupNode node, MockupElement element, MockupColor background) {
		PwtBox box = node.box;
		int run = node.shown;
		String text = this._texts.text(run);
		double width = math.max(0.0, box.boxWidth - box.frameWidth);
		double height = math.max(0.0, box.boxHeight - box.frameHeight);
		String? cut = null;
		if (element.tag == "textarea") {
			List<MockupLine> lines = this._texts.lines(run, width);
			double lineHeight = this._texts.lineHeightInt(run);
			int fits = math.max(1, ((height + 0.01) / lineHeight).floorToDouble().toInt());
			if (lines.length > fits) {
				cut = "is ${lines.length} lines in a textarea that shows ${fits}, and the rest is cut";
			}
		} else {
			double room = (element.tag == "select") ? math.max(0.0, width - math.max(0.0, 28.0 - box.paddingRight)) : width;
			double textWidth = this._texts.widthIntCharSpan(run, chars(text), 0, text.length);
			if (textWidth > (room + 1.0)) {
				cut = "is ${MockupWarnings.pixels(textWidth)} px wide in a box of ${MockupWarnings.pixels(room)} px, and is cut with an ellipsis";
			}
		}
		if ((cut != null) && this._cut.add(element)) {
			this._context.report(MockupProblems.warning("TextCut", "The text '${MockupWarnings.quote(text)}' ${cut!}. Give its box more room, or the text fewer words.", element.line, element.column, 0, element.file));
		}
		if ((element.tag != "img") && element.showsValue) {
			this.checkContrast(element, text, node.style.color, background);
		}
	}

	void checkContrast(MockupElement element, String text, MockupColor color, MockupColor background) {
		if (color.a <= 0.0) {
			return;
		}
		MockupColor drawn = MockupWarnings.over(color, background);
		double ratio = MockupWarnings.contrast(drawn, background);
		if ((ratio < 4.5) && this._faint.add(element)) {
			this._context.report(MockupProblems.warning("LowContrast", "The text '${MockupWarnings.quote(text)}' is ${MockupWarnings.rgb(drawn)} on ${MockupWarnings.rgb(background)}, a contrast of ${JsNumber.toString_((ratio * 10.0).floorToDouble() / 10.0)} to 1, under ${JsNumber.toString_(4.5)} to 1. Give it a darker or a lighter color, or its box another background.", element.line, element.column, 0, element.file));
		}
	}

	static MockupColor over(MockupColor color, MockupColor under) {
		double a = MathClamp.clampDoubleDoubleDouble(color.a, 0.0, 1.0);
		return MockupColor.ofDoubleDoubleDoubleDoubleBool((color.r * a) + (under.r * (1.0 - a)), (color.g * a) + (under.g * (1.0 - a)), (color.b * a) + (under.b * (1.0 - a)), 1.0, false);
	}

	static double contrast(MockupColor a, MockupColor b) {
		double first = MockupWarnings.luminance(a);
		double second = MockupWarnings.luminance(b);
		(double, double) t20856_t = (first >= second) ? (first, second) : (second, first);
		double light = t20856_t.$1;
		double dark = t20856_t.$2;
		return (light + 0.05) / (dark + 0.05);
	}

	static double luminance(MockupColor color) {
		return ((0.2126 * MockupWarnings.linear(color.r)) + (0.7152 * MockupWarnings.linear(color.g))) + (0.0722 * MockupWarnings.linear(color.b));
	}

	static double linear(double channel) {
		double c = MathClamp.clampDoubleDoubleDouble(channel, 0.0, 255.0) / 255.0;
		return (c <= 0.04045) ? (c / 12.92) : JsMath.pow((c + 0.055) / 1.055, 2.4);
	}

	static String rgb(MockupColor color) {
		return "rgb(${MockupWarnings.channel(color.r)}, ${MockupWarnings.channel(color.g)}, ${MockupWarnings.channel(color.b)})";
	}

	static int channel(double value) {
		return MathRound.roundDouble(MathClamp.clampDoubleDoubleDouble(value, 0.0, 255.0)).toInt();
	}

	static String pixels(double value) {
		return JsNumber.toString_(MathRound.roundDouble(value));
	}

	static String key(MockupElement element) {
		StringBuffer key = StringBuffer();
		MockupWriter.writeKey(key, element);
		return key.toString();
	}

	static String quote(String text) {
		if (text.length <= 40) {
			return text;
		}
		int keep = CharSurrogate.isHighSurrogate(text.codeUnitAt(38)) ? 38 : 39;
		return "${text.substring(0, 0 + keep)}\u2026";
	}
}
