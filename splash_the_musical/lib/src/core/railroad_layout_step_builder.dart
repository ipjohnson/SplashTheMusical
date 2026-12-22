// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RailroadLayoutStepBuilder {
	late RailroadStyleOptions options;
	late ITextMeasurer measurer;
	late FontSpec font;
	late Checkpoint checkpoint;
	final Map<String, (double, double)> _textCache = <String, (double, double)>{};

	RailroadLayoutStepBuilder(RailroadStyleOptions options, ITextMeasurer measurer, FontSpec font, Checkpoint checkpoint) {
		this.options = options;
		this.measurer = measurer;
		this.font = font;
		this.checkpoint = checkpoint;
	}

	(double, double) measureText(String text) {
		List<(double, double)?> dimensions = List<(double, double)?>.filled(1, null);
		if (!(dictionaryTryGetValue<String, (double, double)>(this._textCache, text, dimensions, (0.0, 0.0)))) {
			dimensions[0] = RailroadLayoutStep.measure(this.measurer, text, this.font);
			this._textCache[text] = dimensions[0]!;
		}
		return dimensions[0]!;
	}

	(RailroadRuleDrawing, double, double) rule(RailroadRule rule, double y) {
		this.checkpoint.check(0, 0);
		double nameWidth = this.measureText("${RailroadLayoutStep.measured(rule.name)} =").$1 + 20.0;
		double definitionX = nameWidth + 20.0;
		RailroadItem result = this.expression(rule.definition);
		double baselineY = math.max(20.0, result.up);
		double definitionY = baselineY - result.up;
		double endX = (definitionX + result.width) + 10.0;
		RailroadRuleDrawing drawing = RailroadRuleDrawing("${RailroadLayoutStep.shown(rule.name)} =", y, definitionX, definitionY, baselineY, nameWidth, endX, this.options.markerRadius, result);
		double height = math.max(40.0, (definitionY + result.height) + (this.options.padding * 2.0));
		return (drawing, height, endX + this.options.markerRadius);
	}

	RailroadItem expression(RailroadExpression expression) {
		RailroadTerminal? terminal = null;
		RailroadNonterminal? nonterminal = null;
		RailroadSpecial? special = null;
		RailroadSequence? sequence = null;
		RailroadChoice? choice = null;
		RailroadOptional? optional = null;
		RailroadRepetition? repetition = null;
		RailroadExclusion? exclusion = null;
		RailroadLookahead? lookahead = null;
		return ((terminal = expression is RailroadTerminal ? expression as RailroadTerminal : null) != null) ? this.box(0, RailroadLayoutStep.shown(terminal!.value), RailroadLayoutStep.measured(terminal!.value)) : (((nonterminal = expression is RailroadNonterminal ? expression as RailroadNonterminal : null) != null) ? this.box(1, RailroadLayoutStep.shown(nonterminal!.name), RailroadLayoutStep.measured(nonterminal!.name)) : (((special = expression is RailroadSpecial ? expression as RailroadSpecial : null) != null) ? this.box(2, "? ${RailroadLayoutStep.shown(special!.text)} ?", "? ${RailroadLayoutStep.measured(special!.text)} ?") : (((sequence = expression is RailroadSequence ? expression as RailroadSequence : null) != null) ? this.sequence(sequence!.elements) : (((choice = expression is RailroadChoice ? expression as RailroadChoice : null) != null) ? this.choice(choice!.alternatives) : (((optional = expression is RailroadOptional ? expression as RailroadOptional : null) != null) ? this.optional(optional!.element) : (((repetition = expression is RailroadRepetition ? expression as RailroadRepetition : null) != null) ? this.repetition(repetition!.element, repetition!.min) : (((exclusion = expression is RailroadExclusion ? expression as RailroadExclusion : null) != null) ? this.sequence(<RailroadExpression>[exclusion!.element, RailroadLayoutStepBuilder.newTerminal("-"), exclusion!.except]) : (((lookahead = expression is RailroadLookahead ? expression as RailroadLookahead : null) != null) ? this.expression(RailroadLayoutStepBuilder.newSpecial(RailroadText.lookaheadText(lookahead!))) : (throw StateError("Unknown railroad expression type"))))))))));
	}

	static RailroadTerminal newTerminal(String value) {
		RailroadTerminal t13935_new = RailroadTerminal();
		t13935_new.value = value;
		return t13935_new;
	}

	static RailroadSpecial newSpecial(String text) {
		RailroadSpecial t13936_new = RailroadSpecial();
		t13936_new.text = text;
		return t13936_new;
	}

	RailroadItem box(int kind, String shown, String measured) {
		(double, double) t13937_t = this.measureText(measured);
		double textWidth = t13937_t.$1;
		double textHeight = t13937_t.$2;
		double width = textWidth + (this.options.padding * 2.0);
		double height = textHeight + (this.options.padding * 2.0);
		RailroadItem t13938_new = RailroadItem(kind, width, height, height / 2.0, height / 2.0);
		t13938_new.text = shown;
		return t13938_new;
	}

	RailroadItem sequence(List<RailroadExpression> elements) {
		this.checkpoint.check(0, 0);
		List<RailroadItem?> rendered = List<RailroadItem?>.filled(elements.length, null);
		for (int i = 0; i < elements.length; i++) {
			rendered[i] = this.expression(elements[i]);
		}
		double totalWidth = 0.0;
		double maxUp = 0.0;
		double maxDown = 0.0;
		List<RailroadItem?> t13939_a = rendered;
		int t13940_o = 0;
		int t13941_n = rendered.length;
		for (int t13942_i = 0; t13942_i < t13941_n; t13942_i++) {
			RailroadItem r = t13939_a[t13940_o + t13942_i]!;
			{
				totalWidth += r.width;
				maxUp = math.max(maxUp, r.up);
				maxDown = math.max(maxDown, r.down);
			}
		}
		totalWidth += ((rendered.length - 1).toDouble()) * this.options.horizontalSeparation;
		int t13943_c = math.max(0, rendered.length - 1);
		List<RailroadPath> paths = <RailroadPath>[];
		double x = 0.0;
		for (int i = 0; i < rendered.length; i++) {
			RailroadItem? r = rendered[i];
			RailroadLayoutStepBuilder.place(r!, x, maxUp - r!.up);
			if (i < (rendered.length - 1)) {
				double lineX1 = x + r!.width;
				double lineX2 = lineX1 + this.options.horizontalSeparation;
				paths.add(RailroadPath.ofIntRailroadPathData(i, (RailroadLayoutStepPathBuilder()).moveTo(lineX1, maxUp).lineTo(lineX2, maxUp).build()));
			}
			x += r!.width + this.options.horizontalSeparation;
		}
		RailroadItem t13944_new = RailroadItem(3, totalWidth, maxUp + maxDown, maxUp, maxDown);
		t13944_new.children = rendered.cast<RailroadItem>();
		t13944_new.paths = paths;
		return t13944_new;
	}

	RailroadItem choice(List<RailroadExpression> alternatives) {
		this.checkpoint.check(0, 0);
		List<RailroadItem?> rendered = List<RailroadItem?>.filled(alternatives.length, null);
		for (int i = 0; i < alternatives.length; i++) {
			rendered[i] = this.expression(alternatives[i]);
		}
		double maxWidth = 0.0;
		double totalHeight = 0.0;
		List<RailroadItem?> t13945_a = rendered;
		int t13946_o = 0;
		int t13947_n = rendered.length;
		for (int t13948_i = 0; t13948_i < t13947_n; t13948_i++) {
			RailroadItem r = t13945_a[t13946_o + t13948_i]!;
			{
				maxWidth = math.max(maxWidth, r.width);
				totalHeight += r.height;
			}
		}
		totalHeight += ((rendered.length - 1).toDouble()) * this.options.verticalSeparation;
		double arcRadius = this.options.arcRadius;
		double totalWidth = maxWidth + (arcRadius * 4.0);
		double centerY = totalHeight / 2.0;
		List<RailroadPath> paths = <RailroadPath>[];
		double y = 0.0;
		for (int i = 0; i < rendered.length; i++) {
			RailroadItem? r = rendered[i];
			double elemY = y;
			double elemCenterY = elemY + r!.up;
			double elemX = (arcRadius * 2.0) + ((maxWidth - r!.width) / 2.0);
			RailroadLayoutStepBuilder.place(r!, elemX, elemY);
			RailroadLayoutStepPathBuilder left = RailroadLayoutStepPathBuilder();
			bool isBelowCenter = elemCenterY > centerY;
			if (elemCenterY == centerY) {
				left.moveTo(0.0, centerY).lineTo(elemX, elemCenterY);
			} else {
				left.moveTo(0.0, centerY).arcTo(arcRadius, false, isBelowCenter, arcRadius, centerY + (isBelowCenter ? arcRadius : (-arcRadius))).lineTo(arcRadius, elemCenterY - (isBelowCenter ? arcRadius : (-arcRadius))).arcTo(arcRadius, false, !isBelowCenter, arcRadius * 2.0, elemCenterY).lineTo(elemX, elemCenterY);
			}
			paths.add(RailroadPath.ofIntRailroadPathData(i, left.build()));
			RailroadLayoutStepPathBuilder right = RailroadLayoutStepPathBuilder();
			double rightStart = elemX + r!.width;
			double rightLaneX = totalWidth - (arcRadius * 2.0);
			if (elemCenterY == centerY) {
				right.moveTo(rightStart, elemCenterY).lineTo(totalWidth, centerY);
			} else {
				right.moveTo(rightStart, elemCenterY).lineTo(rightLaneX, elemCenterY).arcTo(arcRadius, false, !isBelowCenter, totalWidth - arcRadius, elemCenterY + (isBelowCenter ? (-arcRadius) : arcRadius)).lineTo(totalWidth - arcRadius, centerY + (isBelowCenter ? arcRadius : (-arcRadius))).arcTo(arcRadius, false, isBelowCenter, totalWidth, centerY);
			}
			paths.add(RailroadPath.ofIntRailroadPathData(i, right.build()));
			y += r!.height + this.options.verticalSeparation;
		}
		RailroadItem t13949_new = RailroadItem(4, totalWidth, totalHeight, centerY, totalHeight - centerY);
		t13949_new.children = rendered.cast<RailroadItem>();
		t13949_new.paths = paths;
		return t13949_new;
	}

	RailroadItem optional(RailroadExpression element) {
		this.checkpoint.check(0, 0);
		RailroadItem inner = this.expression(element);
		double arcRadius = this.options.arcRadius;
		double arcHeight = arcRadius * 2.0;
		double totalWidth = inner.width + (arcRadius * 4.0);
		double totalHeight = inner.height + arcHeight;
		double elemX = arcRadius * 2.0;
		double elemY = arcHeight;
		RailroadLayoutStepBuilder.place(inner, elemX, elemY);
		double centerY = elemY + inner.up;
		List<RailroadPath?> paths = <RailroadPath?>[RailroadPath.ofIntRailroadPathData(0, (RailroadLayoutStepPathBuilder()).moveTo(0.0, centerY).lineTo(arcRadius * 2.0, centerY).build()), RailroadPath.ofIntRailroadPathData(0, (RailroadLayoutStepPathBuilder()).moveTo(elemX + inner.width, centerY).lineTo(totalWidth, centerY).build()), RailroadPath.ofIntRailroadPathData(0, RailroadLayoutStepBuilder.bypass(arcRadius, centerY, totalWidth))];
		RailroadItem t13950_new = RailroadItem(5, totalWidth, totalHeight, centerY, totalHeight - centerY);
		t13950_new.children = <RailroadItem>[inner];
		t13950_new.paths = paths.cast<RailroadPath>();
		return t13950_new;
	}

	RailroadItem repetition(RailroadExpression element, int min) {
		this.checkpoint.check(0, 0);
		RailroadItem inner = this.expression(element);
		double arcRadius = this.options.arcRadius;
		double arcHeight = arcRadius * 2.0;
		double totalWidth = inner.width + (arcRadius * 4.0);
		bool hasBypass = min == 0;
		double totalHeight = (inner.height + arcHeight) + (hasBypass ? arcHeight : 0.0);
		double elemX = arcRadius * 2.0;
		double elemY = hasBypass ? arcHeight : 0.0;
		RailroadLayoutStepBuilder.place(inner, elemX, elemY);
		double centerY = elemY + inner.up;
		List<RailroadPath> paths = <RailroadPath>[RailroadPath.ofIntRailroadPathData(0, (RailroadLayoutStepPathBuilder()).moveTo(0.0, centerY).lineTo(arcRadius * 2.0, centerY).build()), RailroadPath.ofIntRailroadPathData(0, (RailroadLayoutStepPathBuilder()).moveTo(elemX + inner.width, centerY).lineTo(totalWidth, centerY).build())];
		double loopY = (elemY + inner.height) + arcRadius;
		double end = elemX + inner.width;
		paths.add(RailroadPath.ofIntRailroadPathData(0, (RailroadLayoutStepPathBuilder()).moveTo(end, centerY).arcTo(arcRadius, false, true, end + arcRadius, centerY + arcRadius).lineTo(end + arcRadius, loopY).arcTo(arcRadius, false, true, end, loopY + arcRadius).lineTo(arcRadius * 2.0, loopY + arcRadius).arcTo(arcRadius, false, true, arcRadius, loopY).lineTo(arcRadius, centerY + arcRadius).arcTo(arcRadius, false, true, arcRadius * 2.0, centerY).build()));
		if (hasBypass) {
			paths.add(RailroadPath.ofIntRailroadPathData(0, RailroadLayoutStepBuilder.bypass(arcRadius, centerY, totalWidth)));
		}
		RailroadItem t13951_new = RailroadItem(6, totalWidth, totalHeight, centerY, totalHeight - centerY);
		t13951_new.children = <RailroadItem>[inner];
		t13951_new.paths = paths;
		return t13951_new;
	}

	static RailroadPathData bypass(double arcRadius, double centerY, double totalWidth) {
		return (RailroadLayoutStepPathBuilder()).moveTo(0.0, centerY).arcTo(arcRadius, false, false, arcRadius, centerY - arcRadius).lineTo(arcRadius, arcRadius).arcTo(arcRadius, false, true, arcRadius * 2.0, 0.0).lineTo(totalWidth - (arcRadius * 2.0), 0.0).arcTo(arcRadius, false, true, totalWidth - arcRadius, arcRadius).lineTo(totalWidth - arcRadius, centerY - arcRadius).arcTo(arcRadius, false, false, totalWidth, centerY).build();
	}

	static void place(RailroadItem item, double x, double y) {
		item.placed = true;
		item.x = x;
		item.y = y;
	}
}
