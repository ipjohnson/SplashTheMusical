// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class IshikawaLayoutStepStep {
	late DiagramRenderContext context;
	late final ITextMeasurer _measurer;
	double _fontSize = 0.0;
	FontSpec _labelFont = FontSpec();
	FontSpec _headFont = FontSpec();

	IshikawaLayoutStepStep(DiagramRenderContext context) {
		this.context = context;
		this._measurer = context.textMeasurer;
		this._fontSize = context.config.fontSize ?? 14.0;
		this._labelFont = FontSpec.ofStringDoubleIntFontStyle(IshikawaLayoutStep.fontFamily(context.config), IshikawaLayoutStep.labelFontSize(context.config), 400, 0);
		this._headFont = FontSpec.ofStringDoubleIntFontStyle(IshikawaLayoutStep.fontFamily(context.config), 14.0, 600, 0);
	}

	IshikawaLayout run(IshikawaNode root) {
		MermaidConfig config = this.context.config;
		double padding = config.ishikawa.diagramPadding ?? 20.0;
		bool useMaxWidth = config.ishikawa.useMaxWidth ?? false;
		List<IshikawaNode> causes = root.children;
		double spineX = 0.0;
		double spineY = 250.0;
		IshikawaHead head = this.head(IshikawaLayoutStep.dbText(root.text), root);
		List<IshikawaPair> pairs = <IshikawaPair>[];
		if (causes.length > 0) {
			spineX -= 20.0;
			(int, int) t12554_t = IshikawaLayoutStep.sideStats(causes, 0);
			int upperTotal = t12554_t.$1;
			int upperMax = t12554_t.$2;
			(int, int) t12555_t = IshikawaLayoutStep.sideStats(causes, 1);
			int lowerTotal = t12555_t.$1;
			int lowerMax = t12555_t.$2;
			int descendantTotal = upperTotal + lowerTotal;
			double upperLen = 250.0;
			double lowerLen = 250.0;
			if (descendantTotal > 0) {
				double pool = 500.0;
				double minLen = 75.0;
				upperLen = math.max(minLen, pool * ((upperTotal.toDouble()) / (descendantTotal.toDouble())));
				lowerLen = math.max(minLen, pool * ((lowerTotal.toDouble()) / (descendantTotal.toDouble())));
			}
			double minSpacing = this._fontSize * 2.0;
			upperLen = math.max(upperLen, (upperMax.toDouble()) * minSpacing);
			lowerLen = math.max(lowerLen, (lowerMax.toDouble()) * minSpacing);
			spineY = math.max(upperLen, 250.0);
			int pairCount = (causes.length + 1) ~/ 2;
			for (int p = 0; p < pairCount; p++) {
				this.context.checkpoint.check(0, 0);
				List<IshikawaBranch> branches = <IshikawaBranch>[];
				branches.add(this.branch(causes[p * 2], spineX, spineY, -1, upperLen));
				if (((p * 2) + 1) < causes.length) {
					branches.add(this.branch(causes[(p * 2) + 1], spineX, spineY, 1, lowerLen));
				}
				double left = double.infinity;
				List<IshikawaBranch> t12556_l = branches;
				int t12557_n = t12556_l.length;
				for (int t12558_i = 0; t12558_i < t12557_n; t12558_i++) {
					IshikawaBranch branch = t12556_l[t12558_i];
					{
						left = math.min(left, branch.label.box.x);
						List<IshikawaBone> t12559_l = branch.bones;
						int t12560_n = t12559_l.length;
						for (int t12561_i = 0; t12561_i < t12560_n; t12561_i++) {
							IshikawaBone bone = t12559_l[t12561_i];
							{
								left = math.min(left, bone.label.box.x);
							}
						}
					}
				}
				spineX = left;
				pairs.add(IshikawaPair(branches));
			}
		}
		IshikawaBox headBox = head.box.copy();
		headBox.y = head.box.y + spineY;
		IshikawaHead t12562_new = head.copy();
		t12562_new.y = spineY;
		t12562_new.box = headBox;
		head = t12562_new;
		IshikawaLine spine = IshikawaLine.ofDoubleDoubleDoubleDouble(spineX, spineY, 0.0, spineY);
		IshikawaBox bounds = IshikawaBox.of(spine).union(head.box);
		List<IshikawaPair> t12563_l = pairs;
		int t12564_n = t12563_l.length;
		for (int t12565_i = 0; t12565_i < t12564_n; t12565_i++) {
			IshikawaPair pair = t12563_l[t12565_i];
			{
				List<IshikawaBranch> t12566_l = pair.branches;
				int t12567_n = t12566_l.length;
				for (int t12568_i = 0; t12568_i < t12567_n; t12568_i++) {
					IshikawaBranch branch = t12566_l[t12568_i];
					{
						bounds = bounds.union(IshikawaBox.of(branch.line)).union(branch.labelBox).union(branch.label.box);
						List<IshikawaBone> t12569_l = branch.bones;
						int t12570_n = t12569_l.length;
						for (int t12571_i = 0; t12571_i < t12570_n; t12571_i++) {
							IshikawaBone bone = t12569_l[t12571_i];
							{
								bounds = bounds.union(IshikawaBox.of(bone.line)).union(bone.label.box);
							}
						}
					}
				}
			}
		}
		double width = bounds.width + (padding * 2.0);
		double height = bounds.height + (padding * 2.0);
		IshikawaLayout t12572_new = IshikawaLayout(width, useMaxWidth ? null : height);
		t12572_new.viewBox = SvgViewBox.ofDoubleDoubleDoubleDouble(bounds.x - padding, bounds.y - padding, width, height);
		t12572_new.drawing = IshikawaDrawing("ishikawa-arrow-${this.context.svgId}", spine, head, pairs);
		t12572_new.root = root;
		return t12572_new;
	}

	IshikawaHead head(String text, IshikawaNode node) {
		double maxChars = math.max(6.0, (110.0 / (this._fontSize * 0.6)).floorToDouble());
		IshikawaText label = this.text("ishikawa-head-label", "start", "middle", "middle", 0.0, 0.0, IshikawaLayoutStep.wrap(text, maxChars), this._headFont);
		IshikawaBox tb = label.box;
		double w = math.max(60.0, tb.width + 6.0);
		double h = math.max(40.0, (tb.height * 2.0) + 40.0);
		double dx = (((w - tb.width) / 2.0) - tb.x) + 3.0;
		double dy = (-tb.y) - (tb.height / 2.0);
		IshikawaBox path = IshikawaBox.ofDoubleDoubleDoubleDouble(0.0, (-h) / 2.0, (w * 2.4) / 2.0, h);
		IshikawaBox t12573_new = tb.copy();
		t12573_new.x = tb.x + dx;
		t12573_new.y = tb.y + dy;
		IshikawaBox box = path.union(t12573_new);
		IshikawaHead t12574_new = IshikawaHead(0.0, w, h, label, dx, dy, box);
		t12574_new.node = node;
		return t12574_new;
	}

	IshikawaBranch branch(IshikawaNode node, double startX, double startY, int direction, double length) {
		List<IshikawaNode> children = node.children;
		double lineLen = length * ((children.length > 0) ? 1.0 : 0.2);
		double dx = (-IshikawaLayoutStep.CosA) * lineLen;
		double dy = (IshikawaLayoutStep.SinA * lineLen) * (direction.toDouble());
		double endX = startX + dx;
		double endY = startY + dy;
		IshikawaLine line = IshikawaLine.ofDoubleDoubleDoubleDouble(startX, startY, endX, endY);
		IshikawaText label = this.text("ishikawa-label cause", "middle", "middle", "middle", endX, endY + ((11 * direction).toDouble()), IshikawaLayoutStep.dbText(node.text), this._labelFont);
		IshikawaBox tb = label.box;
		IshikawaBox labelBox = IshikawaBox.ofDoubleDoubleDoubleDouble(tb.x - 20.0, tb.y - 2.0, tb.width + 40.0, tb.height + 4.0);
		if (children.length == 0) {
			IshikawaBranch t12575_new = IshikawaBranch(line, labelBox, label, <IshikawaBone>[]);
			t12575_new.node = node;
			return t12575_new;
		}
		(List<IshikawaLayoutStepEntry>, List<int>) t12576_t = IshikawaLayoutStepStep.flattenTree(children, direction);
		List<IshikawaLayoutStepEntry>? entries = t12576_t.$1;
		List<int>? yOrder = t12576_t.$2;
		int entryCount = entries!.length;
		Float64List ys = Float64List(entryCount);
		for (int slot = 0; slot < yOrder!.length; slot++) {
			ys[yOrder![slot]] = startY + (dy * (((slot + 1).toDouble()) / ((entryCount + 1).toDouble())));
		}
		Map<int, IshikawaLayoutStepBone> bones = <int, IshikawaLayoutStepBone>{};
		bones[-1] = IshikawaLayoutStepBone(startX, startY, endX, endY, children.length);
		double diagonalX = -IshikawaLayoutStep.CosA;
		double diagonalY = IshikawaLayoutStep.SinA * (direction.toDouble());
		String oddClass = (direction < 0) ? "ishikawa-label up" : "ishikawa-label down";
		String? oddBaseline = (direction < 0) ? null : "hanging";
		List<IshikawaBone> drawn = <IshikawaBone>[];
		for (int i = 0; i < entryCount; i++) {
			this.context.checkpoint.check(0, 0);
			IshikawaLayoutStepEntry e = entries![i];
			double y = ys[i];
			IshikawaLayoutStepBone par = dictionaryGet<int, IshikawaLayoutStepBone>(bones, e.parentIndex);
			double bx0;
			double by0;
			double bx1;
			IshikawaText text;
			if ((e.depth.remainder(2)) == 0) {
				double dyP = par.y1 - par.y0;
				bx0 = IshikawaLayoutStep.lerp(par.x0, par.x1, ((dyP != 0.0) && (!dyP.isNaN)) ? ((y - par.y0) / dyP) : 0.5);
				by0 = y;
				bx1 = bx0 - ((e.childCount > 0) ? (60.0 + ((e.childCount.toDouble()) * 5.0)) : 30.0);
				text = this.text("ishikawa-label align", "end", "end", "middle", bx1, y, e.text, this._labelFont);
				IshikawaBone t12577_new = IshikawaBone(IshikawaLine.ofDoubleDoubleDoubleDouble(bx0, y, bx1, y), text);
				t12577_new.node = e.node;
				drawn.add(t12577_new);
			} else {
				int k = par.childrenDrawn++;
				bx0 = IshikawaLayoutStep.lerp(par.x0, par.x1, ((par.childCount - k).toDouble()) / ((par.childCount + 1).toDouble()));
				by0 = par.y0;
				bx1 = bx0 + (diagonalX * ((y - by0) / diagonalY));
				text = this.text(oddClass, "end", "end", oddBaseline, bx1, y, e.text, this._labelFont);
				IshikawaBone t12578_new = IshikawaBone(IshikawaLine.ofDoubleDoubleDoubleDouble(bx0, by0, bx1, y), text);
				t12578_new.node = e.node;
				drawn.add(t12578_new);
			}
			if (e.childCount > 0) {
				bones[i] = IshikawaLayoutStepBone(bx0, by0, bx1, y, e.childCount);
			}
		}
		IshikawaBranch t12579_new = IshikawaBranch(line, labelBox, label, drawn);
		t12579_new.node = node;
		return t12579_new;
	}

	static (List<IshikawaLayoutStepEntry>, List<int>) flattenTree(List<IshikawaNode> children, int direction) {
		List<IshikawaLayoutStepEntry> entries = <IshikawaLayoutStepEntry>[];
		List<int> yOrder = <int>[];
		Stack<(List<IshikawaNode>, int, int, int, int)> stack_ = Stack<(List<IshikawaNode>, int, int, int, int)>();
		stack_.push((children, 0, -1, 2, -1));
		List<(List<IshikawaNode>, int, int, int, int)?> frame = List<(List<IshikawaNode>, int, int, int, int)?>.filled(1, null);
		while (stack_.tryPop(frame, null)) {
			(List<IshikawaNode>, int, int, int, int) t12580_t = frame[0]!;
			List<IshikawaNode>? nodes = t12580_t.$1;
			int next = t12580_t.$2;
			int parentIndex = t12580_t.$3;
			int depth = t12580_t.$4;
			int after = t12580_t.$5;
			if (next >= nodes!.length) {
				if (after >= 0) {
					yOrder.add(after);
				}
				continue;
			}
			stack_.push((nodes!, next + 1, parentIndex, depth, after));
			IshikawaNode child = nodes![(direction == (-1)) ? ((nodes!.length - 1) - next) : next];
			int index = entries.length;
			List<IshikawaNode> grandchildren = child.children;
			entries.add(IshikawaLayoutStepEntry.ofStringIntIntIntIshikawaNode(IshikawaLayoutStep.wrap(IshikawaLayoutStep.dbText(child.text), 15.0), depth, parentIndex, grandchildren.length, child));
			if ((depth.remainder(2)) == 0) {
				yOrder.add(index);
				if (grandchildren.length > 0) {
					stack_.push((grandchildren, 0, index, depth + 1, -1));
				}
			} else if (grandchildren.length > 0) {
				stack_.push((grandchildren, 0, index, depth + 1, index));
			} else {
				yOrder.add(index);
			}
		}
		return (entries, yOrder);
	}

	IshikawaText text(String className, String attributeAnchor, String anchor, String? baseline, double x, double y, String text, FontSpec font) {
		List<String> lines = IshikawaLayoutStep.splitLines(text);
		double lh = this._fontSize * 1.05;
		double top = y - ((((lines.length - 1).toDouble()) * lh) / 2.0);
		List<String> shown = <String>[];
		List<String> t12581_l = lines;
		int t12582_n = t12581_l.length;
		for (int t12583_i = 0; t12583_i < t12582_n; t12583_i++) {
			String line = t12581_l[t12583_i];
			{
				shown.add(IshikawaLayoutStep.shown(line));
			}
		}
		IshikawaText drawn = IshikawaText(className, attributeAnchor, anchor, baseline, x, top, lh, shown, lines, font, IshikawaBox());
		IshikawaText t12584_new = drawn.copy();
		t12584_new.box = IshikawaLayoutStep.box(drawn, this._measurer, 1.0);
		return t12584_new;
	}
}
