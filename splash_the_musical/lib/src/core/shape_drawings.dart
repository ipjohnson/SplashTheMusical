// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ShapeDrawings {

	static ShapeGeometry circleShapeNode(ShapeNode node) {
		ShapeLabel label = ShapeDrawings.measure(node, node.width, true);
		double halfPadding = (node.padding ?? 0.0) / 2.0;
		double labelRadius = math.sqrt((label.width * label.width) + (label.height * label.height)) / 2.0;
		double radius = node.isNeo ? (labelRadius + 16.0) : (labelRadius + halfPadding);
		ShapeElement element = node.isHandDrawn ? ShapeDrawings.circleDoubleDoubleDoubleStringBool(0.0, 0.0, radius, null, true) : ShapeDrawings.circleDoubleDoubleDoubleStringBool(0.0, 0.0, radius, "basic label-container", false);
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(element, label, ShapeDrawings.labelHelperTranslate(label, false), ShapeIntersect.circle(radius));
	}

	static ShapeGeometry doubleCircle(ShapeNode node) {
		int gap = node.isNeo ? 12 : 5;
		double labelPadding = node.isNeo ? 16.0 : (node.padding ?? 0.0);
		ShapeLabel label = ShapeDrawings.measure(node, node.width, true);
		double labelRadius = math.sqrt((label.width * label.width) + (label.height * label.height)) / 2.0;
		double innerRadius = (ShapeDrawings.truthy(node.width) ? (node.width! / 2.0) : labelRadius) + labelPadding;
		double outerRadius = innerRadius + (gap.toDouble());
		ShapeElement t21220_c;
		if (node.isHandDrawn) {
			ShapeElement t21216_new = ShapeDrawings.circleDoubleDoubleDoubleStringBool(0.0, 0.0, outerRadius, null, true).copy();
			ShapeRough t21217_new = ShapeRough();
			t21217_new.roughness = 0.2;
			t21217_new.strokeWidth = 2.5;
			t21216_new.roughCall = t21217_new;
			ShapeElement t21218_new = ShapeDrawings.circleDoubleDoubleDoubleStringBool(0.0, 0.0, innerRadius, null, true).copy();
			ShapeRough t21219_new = ShapeRough();
			t21219_new.roughness = 0.2;
			t21219_new.strokeWidth = 1.5;
			t21218_new.roughCall = t21219_new;
			t21220_c = ShapeDrawings.group(null, <ShapeElement?>[t21216_new, t21218_new]);
		} else {
			t21220_c = ShapeDrawings.group(null, <ShapeElement?>[ShapeDrawings.circleDoubleDoubleDoubleStringBool(0.0, 0.0, outerRadius, "outer-circle", false), ShapeDrawings.circleDoubleDoubleDoubleStringBool(0.0, 0.0, innerRadius, "inner-circle", false)]);
		}
		ShapeElement group = t21220_c;
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(group, label, ShapeDrawings.labelHelperTranslate(label, false), ShapeIntersect.circle(outerRadius));
	}

	static ShapeGeometry filledCircle(ShapeNode node) {
		double radius = 7.0;
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(ShapeDrawings.circleDoubleDoubleDoubleStringBool(0.0, 0.0, 7.0, null, true), null, ShapePoint(), ShapeIntersect.circle(7.0));
	}

	static ShapeGeometry stateStart(ShapeNode node) {
		double width = ShapeDrawings.stateSize(node.width, node.height);
		String? lineColor = node.colors.lineColor;
		ShapeRough solid = ShapeRough();
		solid.nodeOverrides = false;
		solid.fill = lineColor ?? "\u0000undefined";
		solid.hachureAngle = 120.0;
		solid.hachureGap = 1.5;
		solid.fillWeight = 1.5;
		solid.roughness = 0.7;
		solid.stroke = lineColor;
		ShapeElement circle = ShapeElement();
		circle.kind = 3;
		circle.rx = width / 2.0;
		circle.class_ = "state-start";
		circle.rough = node.isHandDrawn;
		circle.roughCall = solid;
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(circle, null, ShapePoint(), ShapeIntersect.circleOfWidth);
	}

	static ShapeGeometry stateEnd(ShapeNode node) {
		double width = ShapeDrawings.stateSize(node.width, node.height);
		ShapeColors colors = node.colors;
		String? innerColor = colors.stateBorder ?? colors.nodeBorder;
		ShapeRough outerRough = ShapeRough();
		outerRough.stroke = colors.lineColor;
		outerRough.strokeWidth = 2.0;
		ShapeElement outer = ShapeDrawings.circleDoubleDoubleDoubleStringBool(0.0, 0.0, width / 2.0, null, true).copy();
		outer.attributes = ShapeDrawings.paints(colors.mainBackground, colors.lineColor, "2").cast<(String, String)>();
		outer.roughCall = outerRough;
		ShapeRough innerRough = ShapeRough();
		innerRough.fill = innerColor ?? "\u0000undefined";
		innerRough.stroke = innerColor;
		innerRough.strokeWidth = 2.0;
		innerRough.fillStyle = "solid";
		ShapeElement inner = ShapeDrawings.circleDoubleDoubleDoubleStringBool(0.0, 0.0, ((width * 5.0) / 14.0) / 2.0, null, true).copy();
		inner.attributes = ShapeDrawings.paints(innerColor, innerColor, "2").cast<(String, String)>();
		inner.roughCall = innerRough;
		ShapeElement group = ShapeDrawings.group(node.isHandDrawn ? null : "outer-path", <ShapeElement?>[outer, inner]);
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(group, null, ShapePoint(), ShapeIntersect.circleOfWidth);
	}

	static double stateSize(double? width, double? height) {
		if ((ShapeDrawings.truthy(width) || ShapeDrawings.truthy(height)) && ((width ?? 0.0) < 14.0)) {
			width = 14.0;
		}
		return ShapeDrawings.orElse(width, 14.0);
	}

	static ShapeGeometry crossedCircle(ShapeNode node) {
		double radius = math.max(30.0, node.width ?? 0.0);
		double half = (radius * 2.0) / 2.0;
		double x45 = JsMath.cos(0.7853981633974483);
		double y45 = JsMath.sin(0.7853981633974483);
		String lines = "${"M ${ShapeDrawings.n((-half) * x45)},${ShapeDrawings.n(half * y45)} L ${ShapeDrawings.n(half * x45)},${ShapeDrawings.n((-half) * y45)}"}${"\n                   M ${ShapeDrawings.n(half * x45)},${ShapeDrawings.n(half * y45)} L ${ShapeDrawings.n((-half) * x45)},${ShapeDrawings.n((-half) * y45)}"}";
		ShapeElement group = ShapeDrawings.group("outer-path", <ShapeElement?>[ShapeDrawings.circleDoubleDoubleDoubleStringBool(0.0, 0.0, radius, null, true), ShapeDrawings.roughPath(lines, null, null)]);
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(group, null, ShapePoint(), ShapeIntersect.circle(radius));
	}

	static ShapeGeometry forkJoin(ShapeNode node) {
		String t21221_p;
		bool upright = ((t21221_p = node.direction) == "LR") || (t21221_p == "RL");
		double width = math.max((upright ? 10 : 70).toDouble(), node.width ?? 0.0);
		double height = math.max((upright ? 70 : 10).toDouble(), node.height ?? 0.0);
		double x = (-width) / 2.0;
		double y = (-height) / 2.0;
		List<ShapePoint?> corners = <ShapePoint?>[ShapePoint.ofDoubleDouble(x, y), ShapePoint.ofDoubleDouble(x + width, y), ShapePoint.ofDoubleDouble(x + width, y + height), ShapePoint.ofDoubleDouble(x, y + height)];
		String? lineColor = node.colors.lineColor;
		ShapeElement bar = ShapeDrawings.roughPath(ShapePaths.fromPoints(corners.cast<ShapePoint>(), true), null, null).copy();
		bar.attributes = ShapeDrawings.paints(lineColor, lineColor, "1.3").cast<(String, String)>();
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(bar, null, ShapePoint(), ShapeIntersect.rect);
	}

	static List<(String, String)?> paints(String? fill, String? stroke, String strokeWidth) {
		List<(String, String)> paints = <(String, String)>[];
		if (fill != null) {
			paints.add(("fill", fill!));
		}
		if (stroke != null) {
			paints.add(("stroke", stroke!));
		}
		paints.add(("stroke-width", strokeWidth));
		return List<(String, String)?>.of(<(String, String)?>[...paints], growable: false);
	}

	static ShapeGeometry anchor(ShapeNode node) {
		double radius = 1.0;
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(ShapeDrawings.circleDoubleDoubleDoubleStringBool(0.0, 0.0, 1.0, null, true), null, ShapePoint(), ShapeIntersect.circle(1.0));
	}

	static ShapeRough get unfilledLine {
		return ShapeRough.unfilled;
	}

	static ShapeGeometry cylinder(ShapeNode node) {
		double nodePadding = node.padding ?? 0.0;
		double labelPaddingX = node.isNeo ? 24.0 : nodePadding;
		double labelPaddingY = node.isNeo ? 24.0 : nodePadding;
		double originalWidth = node.width ?? 0.0;
		double? width = node.width;
		double? height = node.height;
		if (ShapeDrawings.truthy(width)) {
			width = math.max(width! - labelPaddingY, 8.0);
		}
		if (ShapeDrawings.truthy(height)) {
			double rx0 = originalWidth / 2.0;
			double ry0 = rx0 / (2.5 + (originalWidth / 50.0));
			height = math.max((height! - labelPaddingX) - (ry0 * 3.0), 8.0);
		}
		ShapeLabel label = ShapeDrawings.measure(node, width, false);
		double w = math.max(width ?? 0.0, label.width) + labelPaddingY;
		double rx = w / 2.0;
		double ry = rx / (2.5 + (w / 50.0));
		double h = (math.max(height ?? 0.0, label.height) + labelPaddingX) + ry;
		ShapePoint translate = ShapePoint.ofDoubleDouble((-w) / 2.0, -((h / 2.0) + ry));
		List<(String, String)> offset = <(String, String)>[("label-offset-y", ShapeDrawings.n(ry))];
		ShapeElement cylinder;
		List<ShapeElement> elements;
		if (node.isHandDrawn) {
			String outer = StringJoin.joinCharStringArray(32, <String?>["M${ShapeDrawings.n(0.0)},${ShapeDrawings.n(ry)}", "M${ShapeDrawings.n(w)},${ShapeDrawings.n(ry)}", "a${ShapeDrawings.n(rx)},${ShapeDrawings.n(ry)} 0,0,0 ${ShapeDrawings.n(-w)},0", "l0,${ShapeDrawings.n(h)}", "a${ShapeDrawings.n(rx)},${ShapeDrawings.n(ry)} 0,0,0 ${ShapeDrawings.n(w)},0", "l0,${ShapeDrawings.n(-h)}"]);
			String inner = StringJoin.joinCharStringArray(32, <String?>["M${ShapeDrawings.n((-w) / 2.0)},${ShapeDrawings.n((-h) / 2.0)}", "a${ShapeDrawings.n(rx)},${ShapeDrawings.n(ry)} 0,0,0 ${ShapeDrawings.n(w)},0"]);
			ShapeElement t21222_new = ShapeDrawings.roughPath(outer, "basic label-container", translate).copy();
			t21222_new.attributes = offset;
			cylinder = t21222_new;
			ShapeElement line = ShapeDrawings.roughPath(inner, null, null).copy();
			line.roughCall = ShapeDrawings.unfilledLine;
			elements = <ShapeElement>[cylinder, line];
		} else {
			ShapeElement t21223_new = ShapeDrawings.path(ShapeDrawings.cylinderPath(w, h, rx, ry), "basic label-container outer-path", translate).copy();
			t21223_new.attributes = offset;
			cylinder = t21223_new;
			elements = <ShapeElement>[cylinder];
		}
		ShapePoint labelTranslate = ShapePoint.ofDoubleDouble((-(label.width / 2.0)) - label.offsetX, ((-(label.height / 2.0)) + (nodePadding / 1.5)) - label.offsetY);
		return ShapeDrawings.finishIReadOnlyListNullableShapeLabelShapePointShapeIntersect(elements, label, labelTranslate, ShapeIntersect.cylinder(rx, ry));
	}

	static String cylinderPath(double w, double h, double rx, double ry) {
		return StringJoin.joinCharStringArray(32, <String?>["M${ShapeDrawings.n(0.0)},${ShapeDrawings.n(ry)}", "a${ShapeDrawings.n(rx)},${ShapeDrawings.n(ry)} 0,0,0 ${ShapeDrawings.n(w)},0", "a${ShapeDrawings.n(rx)},${ShapeDrawings.n(ry)} 0,0,0 ${ShapeDrawings.n(-w)},0", "l0,${ShapeDrawings.n(h)}", "a${ShapeDrawings.n(rx)},${ShapeDrawings.n(ry)} 0,0,0 ${ShapeDrawings.n(w)},0", "l0,${ShapeDrawings.n(-h)}"]);
	}

	static ShapeGeometry linedCylinder(ShapeNode node) {
		double nodePadding = node.padding ?? 0.0;
		double labelPaddingX = node.isNeo ? 16.0 : nodePadding;
		double labelPaddingY = node.isNeo ? 24.0 : nodePadding;
		double? width = node.width;
		double? height = node.height;
		if (ShapeDrawings.truthy(width) || ShapeDrawings.truthy(height)) {
			double originalWidth = width ?? 0.0;
			width = math.max(originalWidth - labelPaddingX, 10.0);
			double rx0 = originalWidth / 2.0;
			double ry0 = rx0 / (2.5 + (originalWidth / 50.0));
			height = math.max(((height ?? 0.0) - labelPaddingY) - (ry0 * 3.0), 10.0);
		}
		ShapeLabel label = ShapeDrawings.measure(node, width, false);
		double w = ShapeDrawings.orElse(width, label.width) + (labelPaddingX * 2.0);
		double rx = w / 2.0;
		double ry = rx / (2.5 + (w / 50.0));
		double h = (ShapeDrawings.orElse(height, label.height) + ry) + (labelPaddingY * 2.0);
		double outerOffset = h * 0.1;
		ShapePoint translate = ShapePoint.ofDoubleDouble((-w) / 2.0, -((h / 2.0) + ry));
		List<(String, String)> offset = <(String, String)>[("label-offset-y", ShapeDrawings.n(ry))];
		String rim = " M${ShapeDrawings.n(0.0)},${ShapeDrawings.n(ry + outerOffset)} a${ShapeDrawings.n(rx)},${ShapeDrawings.n(ry)} 0,0,0 ${ShapeDrawings.n(w)},0";
		ShapeElement cylinder;
		List<ShapeElement> elements;
		if (node.isHandDrawn) {
			String outer = "${StringJoin.joinCharStringArray(32, <String?>["M${ShapeDrawings.n(0.0)},${ShapeDrawings.n(ry)}", "M${ShapeDrawings.n(w)},${ShapeDrawings.n(ry)}", "a${ShapeDrawings.n(rx)},${ShapeDrawings.n(ry)} 0,0,0 ${ShapeDrawings.n(-w)},0", "l0,${ShapeDrawings.n(h)}", "a${ShapeDrawings.n(rx)},${ShapeDrawings.n(ry)} 0,0,0 ${ShapeDrawings.n(w)},0", "l0,${ShapeDrawings.n(-h)}"])}${rim}";
			String inner = StringJoin.joinCharStringArray(32, <String?>["M${ShapeDrawings.n((-w) / 2.0)},${ShapeDrawings.n((-h) / 2.0)}", "a${ShapeDrawings.n(rx)},${ShapeDrawings.n(ry)} 0,0,0 ${ShapeDrawings.n(w)},0"]);
			ShapeElement t21224_new = ShapeDrawings.roughPath(outer, "basic label-container", translate).copy();
			t21224_new.attributes = offset;
			cylinder = t21224_new;
			elements = <ShapeElement>[cylinder, ShapeDrawings.roughPath(inner, "line", null)];
		} else {
			ShapeElement t21225_new = ShapeDrawings.path("${ShapeDrawings.cylinderPath(w, h, rx, ry)}${rim}", "basic label-container outer-path", translate).copy();
			t21225_new.attributes = offset;
			cylinder = t21225_new;
			elements = <ShapeElement>[cylinder];
		}
		ShapePoint labelTranslate = ShapePoint.ofDoubleDouble((-(label.width / 2.0)) - label.offsetX, ((-(label.height / 2.0)) + ry) - label.offsetY);
		return ShapeDrawings.finishIReadOnlyListNullableShapeLabelShapePointShapeIntersect(elements, label, labelTranslate, ShapeIntersect.cylinder(rx, ry));
	}

	static ShapeGeometry tiltedCylinder(ShapeNode node) {
		double labelPadding = node.isNeo ? 12.0 : ((node.padding ?? 0.0) / 2.0);
		double originalHeight = node.height ?? 0.0;
		double? width = node.width;
		double? height = node.height;
		if (ShapeDrawings.truthy(height)) {
			height = math.max(height! - labelPadding, 5.0);
		}
		if (ShapeDrawings.truthy(width)) {
			double ry0 = originalHeight / 2.0;
			double rx0 = ry0 / (2.5 + (originalHeight / 50.0));
			width = math.max((width! - labelPadding) - (rx0 * 3.0), 10.0);
		}
		ShapeLabel label = ShapeDrawings.measure(node, width, false);
		double h = math.max(height ?? 0.0, label.height) + labelPadding;
		double ry = h / 2.0;
		double rx = ry / (2.5 + (h / 50.0));
		double w = (math.max(width ?? 0.0, label.width) + rx) + labelPadding;
		ShapePoint translate = ShapePoint.ofDoubleDouble((-w) / 2.0, h / 2.0);
		List<(String, String)> offset = <(String, String)>[("label-offset-x", ShapeDrawings.n(rx))];
		ShapeElement cylinder;
		List<ShapeElement> elements;
		if (node.isHandDrawn) {
			String outer = StringJoin.joinCharStringArray(32, <String?>["M${ShapeDrawings.n(0.0)},${ShapeDrawings.n(0.0)}", "M${ShapeDrawings.n(w)},${ShapeDrawings.n(0.0)}", "a${ShapeDrawings.n(rx)},${ShapeDrawings.n(ry)} 0,0,0 ${ShapeDrawings.n(0.0)},${ShapeDrawings.n(-h)}", "l${ShapeDrawings.n(-w)},0", "a${ShapeDrawings.n(rx)},${ShapeDrawings.n(ry)} 0,0,0 ${ShapeDrawings.n(0.0)},${ShapeDrawings.n(h)}", "l${ShapeDrawings.n(w)},0"]);
			String inner = StringJoin.joinCharStringArray(32, <String?>["M${ShapeDrawings.n(w / 2.0)},${ShapeDrawings.n((-h) / 2.0)}", "a${ShapeDrawings.n(rx)},${ShapeDrawings.n(ry)} 0,0,0 0,${ShapeDrawings.n(h)}"]);
			ShapeElement t21226_new = ShapeDrawings.roughPath(outer, "basic label-container", translate).copy();
			t21226_new.attributes = offset;
			cylinder = t21226_new;
			ShapeElement line = ShapeDrawings.roughPath(inner, null, null).copy();
			line.roughCall = ShapeDrawings.unfilledLine;
			elements = <ShapeElement>[cylinder, line];
		} else {
			String indent = "\n    ";
			String path = "${"M${ShapeDrawings.n(0.0)},${ShapeDrawings.n(0.0)}"}${"\n    a${ShapeDrawings.n(rx)},${ShapeDrawings.n(ry)} 0,0,1 ${ShapeDrawings.n(0.0)},${ShapeDrawings.n(-h)}"}${"\n    l${ShapeDrawings.n(w)},${ShapeDrawings.n(0.0)}"}${"\n    a${ShapeDrawings.n(rx)},${ShapeDrawings.n(ry)} 0,0,1 ${ShapeDrawings.n(0.0)},${ShapeDrawings.n(h)}"}${"\n    M${ShapeDrawings.n(w)},${ShapeDrawings.n(-h)}"}${"\n    a${ShapeDrawings.n(rx)},${ShapeDrawings.n(ry)} 0,0,0 ${ShapeDrawings.n(0.0)},${ShapeDrawings.n(h)}"}${"\n    l${ShapeDrawings.n(-w)},${ShapeDrawings.n(0.0)}"}";
			ShapeElement t21227_new = ShapeDrawings.path(path, "basic label-container outer-path", translate).copy();
			t21227_new.attributes = offset;
			cylinder = t21227_new;
			elements = <ShapeElement>[cylinder];
		}
		ShapePoint labelTranslate = ShapePoint.ofDoubleDouble(((-(label.width / 2.0)) - rx) - label.offsetX, (-(label.height / 2.0)) - label.offsetY);
		return ShapeDrawings.finishIReadOnlyListNullableShapeLabelShapePointShapeIntersect(elements, label, labelTranslate, ShapeIntersect.tiltedCylinder(rx, ry));
	}

	static ShapeGeometry waveEdgedRectangle(ShapeNode node) {
		double nodePadding = node.padding ?? 0.0;
		double labelPaddingX = node.isNeo ? 16.0 : nodePadding;
		double labelPaddingY = node.isNeo ? 12.0 : nodePadding;
		bool adjustFinalHeight = true;
		double? width = node.width;
		double? height = node.height;
		if (ShapeDrawings.truthy(width) || ShapeDrawings.truthy(height)) {
			adjustFinalHeight = false;
			width = math.max((width ?? 0.0) - (labelPaddingX * 2.0), 10.0);
			height = math.max((height ?? 0.0) - (labelPaddingY * 2.0), 10.0);
		}
		ShapeLabel label = ShapeDrawings.measure(node, width, false);
		double w = ShapeDrawings.orElse(width, label.width) + (labelPaddingX * 2.0);
		double h = ShapeDrawings.orElse(height, label.height) + (labelPaddingY * 2.0);
		double waveAmplitude = node.isNeo ? (h / 4.0) : (h / 8.0);
		double finalH = h + (adjustFinalHeight ? waveAmplitude : (-waveAmplitude));
		double widthDifference = 14.0 - w;
		double extraW = (widthDifference > 0.0) ? (widthDifference / 2.0) : 0.0;
		List<ShapePoint> points = <ShapePoint>[ShapePoint.ofDoubleDouble(((-w) / 2.0) - extraW, finalH / 2.0)];
		listAddRange(points, ShapePaths.sineWave(((-w) / 2.0) - extraW, finalH / 2.0, (w / 2.0) + extraW, finalH / 2.0, waveAmplitude, 0.8));
		points.add(ShapePoint.ofDoubleDouble((w / 2.0) + extraW, (-finalH) / 2.0));
		points.add(ShapePoint.ofDoubleDouble(((-w) / 2.0) - extraW, (-finalH) / 2.0));
		ShapeElement element = ShapeDrawings.roughPath(ShapePaths.fromPoints(points, true), "basic label-container outer-path", ShapePoint.ofDoubleDouble(0.0, (-waveAmplitude) / 2.0));
		ShapePoint labelTranslate = ShapePoint.ofDoubleDouble((((-w) / 2.0) + nodePadding) - label.offsetX, ((((-h) / 2.0) + nodePadding) - waveAmplitude) - label.offsetY);
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(element, label, labelTranslate, ShapeIntersect.polygon(points));
	}

	static ShapeGeometry multiWaveEdgedRectangle(ShapeNode node) {
		ShapeLabel label = ShapeDrawings.measure(node, node.width, false);
		double nodePadding = node.padding ?? 0.0;
		double labelPaddingX = node.isNeo ? 16.0 : nodePadding;
		double labelPaddingY = node.isNeo ? 12.0 : nodePadding;
		bool adjustFinalHeight = true;
		double? width = node.width;
		double? height = node.height;
		if (ShapeDrawings.truthy(width) || ShapeDrawings.truthy(height)) {
			adjustFinalHeight = false;
			width = (width ?? 0.0) - (labelPaddingX * 2.0);
			height = (height ?? 0.0) - (labelPaddingY * 3.0);
		}
		double w = math.max(label.width, width ?? 0.0) + (labelPaddingX * 2.0);
		double h = math.max(label.height, height ?? 0.0) + (labelPaddingY * 3.0);
		double waveAmplitude = node.isNeo ? (h / 4.0) : (h / 8.0);
		double finalH = h + (adjustFinalHeight ? (waveAmplitude / 2.0) : ((-waveAmplitude) / 2.0));
		double x = (-w) / 2.0;
		double y = (-finalH) / 2.0;
		double rectOffset = 10.0;
		List<ShapePoint> wave = ShapePaths.sineWave(x - 10.0, (y + finalH) + 10.0, (x + w) - 10.0, (y + finalH) + 10.0, waveAmplitude, 0.8);
		ShapePoint last = wave[wave.length - 1];
		List<ShapePoint> outer = <ShapePoint>[ShapePoint.ofDoubleDouble(x - 10.0, y + 10.0), ShapePoint.ofDoubleDouble(x - 10.0, (y + finalH) + 10.0)];
		listAddRange(outer, wave);
		listAddRange(outer, <ShapePoint>[ShapePoint.ofDoubleDouble((x + w) - 10.0, last.y - 10.0), ShapePoint.ofDoubleDouble(x + w, last.y - 10.0), ShapePoint.ofDoubleDouble(x + w, last.y - 20.0), ShapePoint.ofDoubleDouble((x + w) + 10.0, last.y - 20.0), ShapePoint.ofDoubleDouble((x + w) + 10.0, y - 10.0), ShapePoint.ofDoubleDouble(x + 10.0, y - 10.0), ShapePoint.ofDoubleDouble(x + 10.0, y), ShapePoint.ofDoubleDouble(x, y), ShapePoint.ofDoubleDouble(x, y + 10.0)]);
		List<ShapePoint?> inner = <ShapePoint?>[ShapePoint.ofDoubleDouble(x, y + 10.0), ShapePoint.ofDoubleDouble((x + w) - 10.0, y + 10.0), ShapePoint.ofDoubleDouble((x + w) - 10.0, last.y - 10.0), ShapePoint.ofDoubleDouble(x + w, last.y - 10.0), ShapePoint.ofDoubleDouble(x + w, y), ShapePoint.ofDoubleDouble(x, y)];
		ShapeElement group = ShapeDrawings.group("basic label-container outer-path", <ShapeElement?>[ShapeDrawings.roughPath(ShapePaths.fromPoints(outer, true), null, null), ShapeDrawings.roughPath(ShapePaths.fromPoints(inner.cast<ShapePoint>(), true), null, null)]).copy();
		group.translate = ShapePoint.ofDoubleDouble(0.0, (-waveAmplitude) / 2.0);
		ShapePoint labelTranslate = ShapePoint.ofDoubleDouble(((-(label.width / 2.0)) - 10.0) - label.offsetX, (((-(label.height / 2.0)) + 10.0) - waveAmplitude) - label.offsetY);
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(group, label, labelTranslate, ShapeIntersect.polygon(outer));
	}

	static ShapeGeometry linedWaveEdgedRect(ShapeNode node) {
		double nodePadding = node.padding ?? 0.0;
		double labelPaddingX = node.isNeo ? 16.0 : nodePadding;
		double labelPaddingY = node.isNeo ? 12.0 : nodePadding;
		double? width = node.width;
		double? height = node.height;
		if (ShapeDrawings.truthy(width) || ShapeDrawings.truthy(height)) {
			width = math.max((((width ?? 0.0) * 10.0) / 11.0) - (labelPaddingX * 2.0), 10.0);
			height = math.max((height ?? 0.0) - (labelPaddingY * 2.0), 10.0);
		}
		ShapeLabel label = ShapeDrawings.measure(node, width, false);
		double w = ShapeDrawings.orElse(width, label.width) + (labelPaddingX * 2.0);
		double h = ShapeDrawings.orElse(height, label.height) + (labelPaddingY * 2.0);
		double waveAmplitude = node.isNeo ? (h / 4.0) : (h / 8.0);
		double finalH = h + waveAmplitude;
		double left = ((-w) / 2.0) - ((w / 2.0) * 0.1);
		double right = (w / 2.0) + ((w / 2.0) * 0.1);
		List<ShapePoint> points = <ShapePoint>[ShapePoint.ofDoubleDouble(left, (-finalH) / 2.0), ShapePoint.ofDoubleDouble(left, finalH / 2.0)];
		listAddRange(points, ShapePaths.sineWave(left, finalH / 2.0, right, finalH / 2.0, waveAmplitude, 0.8));
		listAddRange(points, <ShapePoint>[ShapePoint.ofDoubleDouble(right, (-finalH) / 2.0), ShapePoint.ofDoubleDouble(left, (-finalH) / 2.0), ShapePoint.ofDoubleDouble((-w) / 2.0, (-finalH) / 2.0), ShapePoint.ofDoubleDouble((-w) / 2.0, (finalH / 2.0) * 1.1), ShapePoint.ofDoubleDouble((-w) / 2.0, (-finalH) / 2.0)]);
		ShapeElement element = ShapeDrawings.roughPolygon(points, "basic label-container outer-path").copy();
		element.translate = ShapePoint.ofDoubleDouble(0.0, (-waveAmplitude) / 2.0);
		ShapePoint labelTranslate = ShapePoint.ofDoubleDouble(((((-w) / 2.0) + nodePadding) + (((w / 2.0) * 0.1) / 2.0)) - label.offsetX, ((((-h) / 2.0) + nodePadding) - waveAmplitude) - label.offsetY);
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(element, label, labelTranslate, ShapeIntersect.polygon(points));
	}

	static ShapeGeometry taggedWaveEdgedRectangle(ShapeNode node) {
		double nodePadding = node.padding ?? 0.0;
		ShapeLabel label = ShapeDrawings.measure(node, node.width, false);
		double w = math.max(label.width + (nodePadding * 2.0), node.width ?? 0.0);
		double h = math.max(label.height + (nodePadding * 2.0), node.height ?? 0.0);
		double waveAmplitude = h / 8.0;
		double tagWidth = 0.2 * w;
		double tagHeight = 0.2 * h;
		double finalH = h + waveAmplitude;
		double left = ((-w) / 2.0) - ((w / 2.0) * 0.1);
		double right = (w / 2.0) + ((w / 2.0) * 0.1);
		List<ShapePoint> points = <ShapePoint>[ShapePoint.ofDoubleDouble(left, finalH / 2.0)];
		listAddRange(points, ShapePaths.sineWave(left, finalH / 2.0, right, finalH / 2.0, waveAmplitude, 0.8));
		points.add(ShapePoint.ofDoubleDouble(right, (-finalH) / 2.0));
		points.add(ShapePoint.ofDoubleDouble(left, (-finalH) / 2.0));
		double x = ((-w) / 2.0) + ((w / 2.0) * 0.1);
		double y = ((-finalH) / 2.0) - (tagHeight * 0.4);
		List<ShapePoint> tag = <ShapePoint>[ShapePoint.ofDoubleDouble((x + w) - tagWidth, (y + h) * 1.3), ShapePoint.ofDoubleDouble(x + w, (y + h) - tagHeight), ShapePoint.ofDoubleDouble(x + w, (y + h) * 0.9)];
		listAddRange(tag, ShapePaths.sineWave(x + w, (y + h) * 1.25, (x + w) - tagWidth, (y + h) * 1.3, (-h) * 0.02, 0.5));
		ShapeElement group = ShapeDrawings.group("basic label-container outer-path", <ShapeElement?>[ShapeDrawings.roughPath(ShapePaths.fromPoints(points, true), null, null), ShapeDrawings.roughPath(ShapePaths.fromPoints(tag, true), null, null)]).copy();
		group.translate = ShapePoint.ofDoubleDouble(0.0, (-waveAmplitude) / 2.0);
		ShapePoint labelTranslate = ShapePoint.ofDoubleDouble((((-w) / 2.0) + nodePadding) - label.offsetX, ((((-h) / 2.0) + nodePadding) - (waveAmplitude / 2.0)) - label.offsetY);
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(group, label, labelTranslate, ShapeIntersect.polygon(points));
	}

	static ShapeGeometry waveRectangle(ShapeNode node) {
		double nodePadding = node.padding ?? 0.0;
		double labelPaddingX = node.isNeo ? 16.0 : nodePadding;
		double labelPaddingY = node.isNeo ? 20.0 : nodePadding;
		double? width = node.width;
		double? height = node.height;
		if (ShapeDrawings.truthy(width) || ShapeDrawings.truthy(height)) {
			width = math.max(width ?? 0.0, 20.0);
			height = math.max(height ?? 0.0, 10.0);
			double amplitude = math.min(height! * 0.2, height! / 4.0);
			height = ((height! - labelPaddingY) - (amplitude * 2.2222222222222223)).ceilToDouble();
			width = width! - (labelPaddingX * 2.0);
		}
		ShapeLabel label = ShapeDrawings.measure(node, width, false);
		double w = ShapeDrawings.orElse(width, label.width) + (labelPaddingX * 2.0);
		double h = ShapeDrawings.orElse(height, label.height) + labelPaddingY;
		double waveAmplitude = h / 8.0;
		double finalH = h + (waveAmplitude * 2.0);
		List<ShapePoint> points = <ShapePoint>[ShapePoint.ofDoubleDouble((-w) / 2.0, finalH / 2.0)];
		listAddRange(points, ShapePaths.sineWave((-w) / 2.0, finalH / 2.0, w / 2.0, finalH / 2.0, waveAmplitude, 1.0));
		points.add(ShapePoint.ofDoubleDouble(w / 2.0, (-finalH) / 2.0));
		listAddRange(points, ShapePaths.sineWave(w / 2.0, (-finalH) / 2.0, (-w) / 2.0, (-finalH) / 2.0, waveAmplitude, -1.0));
		ShapeElement element = ShapeDrawings.roughPath(ShapePaths.fromPoints(points, true), "basic label-container", null);
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(element, label, ShapeDrawings.labelHelperTranslate(label, false), ShapeIntersect.polygon(points));
	}

	static ShapeGeometry icon(ShapeNode node) {
		double iconSize = ShapeDrawings.iconSize(node);
		ShapeLabel label = ShapeDrawings.measure(node, math.max(iconSize, node.wrappingWidth ?? 0.0), false);
		ShapeElement frame = ShapeDrawings.rect((-iconSize) / 2.0, (-iconSize) / 2.0, iconSize, iconSize, null, 0.0, true).copy();
		frame.attributes = ShapeDrawings.hidden;
		return ShapeDrawings.pictured(node, label, frame, iconSize, iconSize, iconSize);
	}

	static ShapeGeometry iconCircle(ShapeNode node) {
		double padding = 20.0;
		double iconSize = ShapeDrawings.iconSize(node);
		ShapeLabel label = ShapeDrawings.measure(node, math.max(iconSize, node.wrappingWidth ?? 0.0), false);
		double diameter = (iconSize * math.sqrt(2.0)) + 40.0;
		ShapeElement circle = ShapeDrawings.circleDoubleDoubleDoubleStringBool(0.0, 0.0, diameter / 2.0, null, true).copy();
		circle.attributes = ShapeDrawings.framePaints(node).cast<(String, String)>();
		return ShapeDrawings.pictured(node, label, circle, diameter, diameter, iconSize);
	}

	static ShapeGeometry iconRounded(ShapeNode node) {
		return ShapeDrawings.framedIcon(node, 5.0);
	}

	static ShapeGeometry iconSquare(ShapeNode node) {
		return ShapeDrawings.framedIcon(node, 0.1);
	}

	static ShapeGeometry imageSquare(ShapeNode node) {
		double naturalWidth = node.imageNaturalWidth;
		double naturalHeight = node.imageNaturalHeight;
		double aspectRatio = naturalWidth / naturalHeight;
		double defaultWidth = node.wrappingWidth ?? 0.0;
		double rawWidth = math.max(node.hasLabel ? defaultWidth : 0.0, node.assetWidth ?? naturalWidth);
		bool constrained = node.constraint == "on";
		double imageWidth = (constrained && ShapeDrawings.truthy(node.assetHeight)) ? (node.assetHeight! * aspectRatio) : rawWidth;
		double imageHeight = constrained ? (imageWidth / aspectRatio) : (node.assetHeight ?? naturalHeight);
		ShapeLabel label = ShapeDrawings.measure(node, math.max(imageWidth, defaultWidth), false);
		ShapeElement frame = ShapeDrawings.rect((-imageWidth) / 2.0, (-imageHeight) / 2.0, imageWidth, imageHeight, null, 0.0, true).copy();
		frame.attributes = ShapeDrawings.roughStrokeWidth;
		return ShapeDrawings.pictured(node, label, frame, imageWidth, imageHeight, null);
	}

	static List<(String, String)> get hidden {
		return <(String, String)>[("stroke-opacity", "0"), ("fill-opacity", "0")];
	}

	static List<(String, String)> get roughStrokeWidth {
		return <(String, String)>[("stroke-width", "1.3")];
	}

	static List<(String, String)?> framePaints(ShapeNode node) {
		return ShapeDrawings.paints(null, node.colors.mainBackground, "1.3");
	}

	static double iconSize(ShapeNode node) {
		return math.max(node.assetHeight ?? 48.0, node.assetWidth ?? 48.0);
	}

	static ShapeGeometry framedIcon(ShapeNode node, double radius) {
		double iconSize = ShapeDrawings.iconSize(node);
		ShapeLabel label = ShapeDrawings.measure(node, math.max(iconSize, node.wrappingWidth ?? 0.0), false);
		double size = iconSize + (node.padding ?? 0.0);
		ShapeElement frame = ShapeDrawings.roughPath(ShapePaths.roundedRect((-size) / 2.0, (-size) / 2.0, size, size, radius), null, null).copy();
		frame.attributes = ShapeDrawings.framePaints(node).cast<(String, String)>();
		return ShapeDrawings.pictured(node, label, frame, size, size, iconSize);
	}

	static ShapeGeometry pictured(ShapeNode node, ShapeLabel label, ShapeElement picture, double width, double height, double? iconSide) {
		bool top = node.labelPosition == "t";
		int labelPadding = node.hasLabel ? 8 : 0;
		double outerWidth = math.max(width, label.width);
		double outerHeight = (height + label.height) + (labelPadding.toDouble());
		double shift = (label.height / 2.0) + ((labelPadding.toDouble()) / 2.0);
		ShapeElement outer = ShapeDrawings.rect((-outerWidth) / 2.0, (-outerHeight) / 2.0, outerWidth, outerHeight, null, 0.0, true).copy();
		outer.attributes = ShapeDrawings.hidden;
		ShapePoint labelTranslate = ShapePoint.ofDoubleDouble(((-label.width) / 2.0) - label.offsetX, top ? ((-outerHeight) / 2.0) : ((outerHeight / 2.0) - label.height));
		ShapeIntersect intersect = node.hasLabel ? ShapeIntersect.polygon(ShapeDrawings.picturedOutline(top, label, width, height, outerHeight, labelPadding.toDouble())) : ShapeIntersect.rect;
		double centre = top ? shift : (-shift);
		(double, double) t21228_t = (iconSide != null) ? (iconSide!, iconSide!) : (width, height);
		double pictureWidth = t21228_t.$1;
		double pictureHeight = t21228_t.$2;
		ShapeElement placed = picture.copy();
		placed.translate = ShapePoint.ofDoubleDouble(0.0, centre);
		ShapeGeometry geometry = ShapeDrawings.finishIReadOnlyListNullableShapeLabelShapePointShapeIntersect(<ShapeElement>[placed, outer], label, labelTranslate, intersect);
		ShapeGeometry t21229_new = ShapeGeometry();
		t21229_new.width = geometry.width;
		t21229_new.height = geometry.height;
		t21229_new.bounds = geometry.bounds;
		t21229_new.elements = geometry.elements;
		t21229_new.label = geometry.label;
		t21229_new.labelTranslate = geometry.labelTranslate;
		t21229_new.intersect = geometry.intersect;
		t21229_new.picture = ShapeBounds.ofDoubleDoubleDoubleDouble((-pictureWidth) / 2.0, centre - (pictureHeight / 2.0), pictureWidth / 2.0, centre + (pictureHeight / 2.0));
		return t21229_new;
	}

	static List<ShapePoint> picturedOutline(bool top, ShapeLabel label, double width, double height, double nodeHeight, double labelPadding) {
		double half = nodeHeight / 2.0;
		if (top) {
			double below = ((-half) + label.height) + labelPadding;
			return <ShapePoint>[ShapePoint.ofDoubleDouble((-label.width) / 2.0, -half), ShapePoint.ofDoubleDouble(label.width / 2.0, -half), ShapePoint.ofDoubleDouble(label.width / 2.0, below), ShapePoint.ofDoubleDouble(width / 2.0, below), ShapePoint.ofDoubleDouble(width / 2.0, half), ShapePoint.ofDoubleDouble((-width) / 2.0, half), ShapePoint.ofDoubleDouble((-width) / 2.0, below), ShapePoint.ofDoubleDouble((-label.width) / 2.0, below)];
		}
		double under = (-half) + height;
		return <ShapePoint>[ShapePoint.ofDoubleDouble((-width) / 2.0, -half), ShapePoint.ofDoubleDouble(width / 2.0, -half), ShapePoint.ofDoubleDouble(width / 2.0, under), ShapePoint.ofDoubleDouble(label.width / 2.0, under), ShapePoint.ofDoubleDouble((label.width / 2.0) / 2.0, half), ShapePoint.ofDoubleDouble((-label.width) / 2.0, half), ShapePoint.ofDoubleDouble((-label.width) / 2.0, under), ShapePoint.ofDoubleDouble((-width) / 2.0, under)];
	}

	static ShapeGeometry defaultMindmapNode(ShapeNode node) {
		ShapeLabel label = ShapeDrawings.measure(node, node.width, false);
		double halfPadding = (node.padding ?? 0.0) / 2.0;
		double w = label.width + (8.0 * halfPadding);
		double h = label.height + (2.0 * halfPadding);
		double rd = 5.0;
		String indent = "\n    ";
		String path = node.isNeo ? "M${ShapeDrawings.n((-w) / 2.0)} ${ShapeDrawings.n((h / 2.0) - 5.0)}\n    v${ShapeDrawings.n((-h) + 10.0)}\n    q0,-${ShapeDrawings.n(5.0)} ${ShapeDrawings.n(5.0)},-${ShapeDrawings.n(5.0)}\n    h${ShapeDrawings.n(w - 10.0)}\n    q${ShapeDrawings.n(5.0)},0 ${ShapeDrawings.n(5.0)},${ShapeDrawings.n(5.0)}\n    v${ShapeDrawings.n(h - 5.0)}\n    H${ShapeDrawings.n((-w) / 2.0)}\n    Z" : "M${ShapeDrawings.n((-w) / 2.0)} ${ShapeDrawings.n((h / 2.0) - 5.0)}\n    v${ShapeDrawings.n((-h) + 10.0)}\n    q0,-${ShapeDrawings.n(5.0)} ${ShapeDrawings.n(5.0)},-${ShapeDrawings.n(5.0)}\n    h${ShapeDrawings.n(w - 10.0)}\n    q${ShapeDrawings.n(5.0)},0 ${ShapeDrawings.n(5.0)},${ShapeDrawings.n(5.0)}\n    v${ShapeDrawings.n(h - 10.0)}\n    q0,${ShapeDrawings.n(5.0)} ${ShapeDrawings.n(-5.0)},${ShapeDrawings.n(5.0)}\n    h${ShapeDrawings.n(-(w - 10.0))}\n    q${ShapeDrawings.n(-5.0)},0 ${ShapeDrawings.n(-5.0)},${ShapeDrawings.n(-5.0)}\n    Z";
		String? id = null;
		ShapeElement background = ShapeDrawings.path(path, "node-bkg node-${node.type ?? "undefined"}", null).copy();
		background.attributes = (((id = node.domId) != null) && (id!.length > 0)) ? (<(String, String)>[("id", id!)]) : null;
		ShapeElement line = ShapeElement();
		line.kind = 5;
		line.class_ = "node-line-";
		line.x = (-w) / 2.0;
		line.y = h / 2.0;
		line.width = w / 2.0;
		line.height = h / 2.0;
		return ShapeDrawings.finishIReadOnlyListNullableShapeLabelShapePointShapeIntersect(<ShapeElement>[background, line], label, ShapePoint.ofDoubleDouble((-label.width) / 2.0, (-label.height) / 2.0), ShapeIntersect.rect);
	}

	static ShapeGeometry mindmapCircle(ShapeNode node) {
		ShapeLabel label = ShapeDrawings.measure(node, node.width, true);
		double labelRadius = math.sqrt((label.width * label.width) + (label.height * label.height)) / 2.0;
		double radius = node.isNeo ? (labelRadius + 16.0) : (labelRadius + (node.padding ?? 0.0));
		ShapeElement element = node.isHandDrawn ? ShapeDrawings.circleDoubleDoubleDoubleStringBool(0.0, 0.0, radius, null, true) : ShapeDrawings.circleDoubleDoubleDoubleStringBool(0.0, 0.0, radius, "basic label-container", false);
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(element, label, ShapeDrawings.labelHelperTranslate(label, node.centerLabel), ShapeIntersect.circle(radius));
	}

	static ShapeGeometry curlyBraceLeft(ShapeNode node) {
		ShapeLabel label = ShapeDrawings.measure(node, node.width, false);
		double nodePadding = node.padding ?? 0.0;
		double w = label.width + (node.isNeo ? 18.0 : nodePadding);
		double h = label.height + (node.isNeo ? 12.0 : nodePadding);
		double radius = math.max(5.0, h * 0.1);
		List<ShapePoint> brace = ShapeDrawings.leftBrace(w, h, radius);
		List<ShapePoint> rect = ShapeDrawings.leftBraceBox(w, h, radius);
		ShapeElement group = ShapeDrawings.group("text", <ShapeElement?>[ShapeDrawings.roughPath(ShapeDrawings.unclosed(brace), null, null), ShapeDrawings.braceBox(rect)]).copy();
		group.translate = ShapePoint.ofDoubleDouble(radius, 0.0);
		ShapePoint labelTranslate = ShapePoint.ofDoubleDouble((((-w) / 2.0) + radius) - label.offsetX, (((-h) / 2.0) + (nodePadding / 2.0)) - label.offsetY);
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(group, label, labelTranslate, ShapeIntersect.polygon(rect));
	}

	static ShapeGeometry curlyBraceRight(ShapeNode node) {
		ShapeLabel label = ShapeDrawings.measure(node, node.width, false);
		double nodePadding = node.padding ?? 0.0;
		double w = label.width + (node.isNeo ? 36.0 : nodePadding);
		double h = label.height + (node.isNeo ? 24.0 : nodePadding);
		double radius = math.max(5.0, h * 0.1);
		List<ShapePoint> brace = <ShapePoint>[...ShapePaths.circlePoints(w / 2.0, (-h) / 2.0, radius, 20, -90.0, 0.0, false), ShapePoint.ofDoubleDouble((w / 2.0) + radius, -radius)];
		listAddRange(brace, ShapePaths.circlePoints((w / 2.0) + (radius * 2.0), -radius, radius, 20, -180.0, -270.0, false));
		listAddRange(brace, ShapePaths.circlePoints((w / 2.0) + (radius * 2.0), radius, radius, 20, -90.0, -180.0, false));
		brace.add(ShapePoint.ofDoubleDouble((w / 2.0) + radius, h / 2.0));
		listAddRange(brace, ShapePaths.circlePoints(w / 2.0, h / 2.0, radius, 20, 0.0, 90.0, false));
		List<ShapePoint> rect = <ShapePoint>[ShapePoint.ofDoubleDouble((-w) / 2.0, ((-h) / 2.0) - radius), ShapePoint.ofDoubleDouble(w / 2.0, ((-h) / 2.0) - radius)];
		listAddRange(rect, brace);
		rect.add(ShapePoint.ofDoubleDouble(w / 2.0, (h / 2.0) + radius));
		rect.add(ShapePoint.ofDoubleDouble((-w) / 2.0, (h / 2.0) + radius));
		ShapeElement group = ShapeDrawings.group("text", <ShapeElement?>[ShapeDrawings.roughPath(ShapeDrawings.unclosed(brace), null, null), ShapeDrawings.braceBox(rect)]).copy();
		group.translate = ShapePoint.ofDoubleDouble(-radius, 0.0);
		ShapePoint labelTranslate = ShapePoint.ofDoubleDouble((((-w) / 2.0) + (nodePadding / 2.0)) - label.offsetX, (((-h) / 2.0) + (nodePadding / 2.0)) - label.offsetY);
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(group, label, labelTranslate, ShapeIntersect.polygon(rect));
	}

	static ShapeGeometry curlyBraces(ShapeNode node) {
		ShapeLabel label = ShapeDrawings.measure(node, node.width, false);
		double nodePadding = node.padding ?? 0.0;
		double w = label.width + (node.isNeo ? 36.0 : nodePadding);
		double h = label.height + (node.isNeo ? 24.0 : nodePadding);
		double radius = math.max(5.0, h * 0.1);
		List<ShapePoint> left = ShapeDrawings.leftBrace(w, h, radius);
		List<ShapePoint> right = <ShapePoint>[...ShapePaths.circlePoints((((-w) / 2.0) + radius) + (radius / 2.0), (-h) / 2.0, radius, 20, -90.0, -180.0, true), ShapePoint.ofDoubleDouble((w / 2.0) - (radius / 2.0), radius)];
		listAddRange(right, ShapePaths.circlePoints(((-w) / 2.0) - (radius / 2.0), -radius, radius, 20, 0.0, 90.0, true));
		listAddRange(right, ShapePaths.circlePoints(((-w) / 2.0) - (radius / 2.0), radius, radius, 20, -90.0, 0.0, true));
		right.add(ShapePoint.ofDoubleDouble((w / 2.0) - (radius / 2.0), -radius));
		listAddRange(right, ShapePaths.circlePoints((((-w) / 2.0) + radius) + (radius / 2.0), h / 2.0, radius, 30, -180.0, -270.0, true));
		List<ShapePoint> rect = <ShapePoint>[ShapePoint.ofDoubleDouble(w / 2.0, ((-h) / 2.0) - radius), ShapePoint.ofDoubleDouble((-w) / 2.0, ((-h) / 2.0) - radius)];
		listAddRange(rect, ShapePaths.circlePoints(w / 2.0, (-h) / 2.0, radius, 20, -90.0, 0.0, true));
		rect.add(ShapePoint.ofDoubleDouble(((-w) / 2.0) - radius, -radius));
		listAddRange(rect, ShapePaths.circlePoints((w / 2.0) + (radius * 2.0), -radius, radius, 20, -180.0, -270.0, true));
		listAddRange(rect, ShapePaths.circlePoints((w / 2.0) + (radius * 2.0), radius, radius, 20, -90.0, -180.0, true));
		rect.add(ShapePoint.ofDoubleDouble(((-w) / 2.0) - radius, h / 2.0));
		listAddRange(rect, ShapePaths.circlePoints(w / 2.0, h / 2.0, radius, 20, 0.0, 90.0, true));
		rect.add(ShapePoint.ofDoubleDouble((-w) / 2.0, (h / 2.0) + radius));
		rect.add(ShapePoint.ofDoubleDouble(((w / 2.0) - radius) - (radius / 2.0), (h / 2.0) + radius));
		listAddRange(rect, right);
		ShapeElement group = ShapeDrawings.group("text", <ShapeElement?>[ShapeDrawings.roughPath(ShapeDrawings.unclosed(right), null, null), ShapeDrawings.roughPath(ShapeDrawings.unclosed(left), null, null), ShapeDrawings.braceBox(rect)]).copy();
		group.translate = ShapePoint.ofDoubleDouble(radius - (radius / 4.0), 0.0);
		ShapePoint labelTranslate = ShapePoint.ofDoubleDouble((((-w) / 2.0) + (nodePadding / 2.0)) - label.offsetX, (((-h) / 2.0) + (nodePadding / 2.0)) - label.offsetY);
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(group, label, labelTranslate, ShapeIntersect.polygon(rect));
	}

	static List<ShapePoint> leftBrace(double w, double h, double radius) {
		List<ShapePoint> points = <ShapePoint>[...ShapePaths.circlePoints(w / 2.0, (-h) / 2.0, radius, 30, -90.0, 0.0, true), ShapePoint.ofDoubleDouble(((-w) / 2.0) - radius, radius)];
		listAddRange(points, ShapePaths.circlePoints((w / 2.0) + (radius * 2.0), -radius, radius, 20, -180.0, -270.0, true));
		listAddRange(points, ShapePaths.circlePoints((w / 2.0) + (radius * 2.0), radius, radius, 20, -90.0, -180.0, true));
		points.add(ShapePoint.ofDoubleDouble(((-w) / 2.0) - radius, (-h) / 2.0));
		listAddRange(points, ShapePaths.circlePoints(w / 2.0, h / 2.0, radius, 20, 0.0, 90.0, true));
		return points;
	}

	static List<ShapePoint> leftBraceBox(double w, double h, double radius) {
		List<ShapePoint> points = <ShapePoint>[ShapePoint.ofDoubleDouble(w / 2.0, ((-h) / 2.0) - radius), ShapePoint.ofDoubleDouble((-w) / 2.0, ((-h) / 2.0) - radius)];
		listAddRange(points, ShapePaths.circlePoints(w / 2.0, (-h) / 2.0, radius, 20, -90.0, 0.0, true));
		points.add(ShapePoint.ofDoubleDouble(((-w) / 2.0) - radius, -radius));
		listAddRange(points, ShapePaths.circlePoints((w / 2.0) + (w * 0.1), -radius, radius, 20, -180.0, -270.0, true));
		listAddRange(points, ShapePaths.circlePoints((w / 2.0) + (w * 0.1), radius, radius, 20, -90.0, -180.0, true));
		points.add(ShapePoint.ofDoubleDouble(((-w) / 2.0) - radius, h / 2.0));
		listAddRange(points, ShapePaths.circlePoints(w / 2.0, h / 2.0, radius, 20, 0.0, 90.0, true));
		points.add(ShapePoint.ofDoubleDouble((-w) / 2.0, (h / 2.0) + radius));
		points.add(ShapePoint.ofDoubleDouble(w / 2.0, (h / 2.0) + radius));
		return points;
	}

	static ShapeElement braceBox(List<ShapePoint> points) {
		ShapeElement t21232_new = ShapeDrawings.roughPath(ShapePaths.fromPoints(points, true), null, null).copy();
		t21232_new.attributes = <(String, String)>[("stroke-opacity", "0")];
		return t21232_new;
	}

	static String unclosed(List<ShapePoint> points) {
		String t21233_r = ShapePaths.fromPoints(points, true);
		return t21233_r.substring(0, t21233_r.length - 1);
	}

	static ShapeGeometry bang(ShapeNode node) {
		ShapeLabel label = ShapeDrawings.measure(node, node.width, false);
		double halfPadding = (node.padding ?? 0.0) / 2.0;
		double w = label.width + (10.0 * halfPadding);
		double h = label.height + (8.0 * halfPadding);
		double r = 0.15 * w;
		double ew = math.max(w, label.width + 20.0);
		double eh = math.max(h, label.height + 20.0);
		String indent = "\n    ";
		String a = "a${ShapeDrawings.n(r)},${ShapeDrawings.n(r)} 1 0,0 ";
		String small = "a${ShapeDrawings.n(r * 0.8)},${ShapeDrawings.n(r * 0.8)} 1 0,0 ";
		String path = "M0 0 ${"\n    ${a}${ShapeDrawings.n(ew * 0.25)},${ShapeDrawings.n(((-1.0) * eh) * 0.1)}"}${"\n    ${a}${ShapeDrawings.n(ew * 0.25)},${ShapeDrawings.n(0.0)}"}${"\n    ${a}${ShapeDrawings.n(ew * 0.25)},${ShapeDrawings.n(0.0)}"}${"\n    ${a}${ShapeDrawings.n(ew * 0.25)},${ShapeDrawings.n(eh * 0.1)}"}${"\n    ${a}${ShapeDrawings.n(ew * 0.15)},${ShapeDrawings.n(eh * 0.33)}"}${"\n    ${small}0,${ShapeDrawings.n(eh * 0.34)}"}${"\n    ${a}${ShapeDrawings.n(((-1.0) * ew) * 0.15)},${ShapeDrawings.n(eh * 0.33)}"}${"\n    ${a}${ShapeDrawings.n(((-1.0) * ew) * 0.25)},${ShapeDrawings.n(eh * 0.15)}"}${"\n    ${a}${ShapeDrawings.n(((-1.0) * ew) * 0.25)},0"}${"\n    ${a}${ShapeDrawings.n(((-1.0) * ew) * 0.25)},0"}${"\n    ${a}${ShapeDrawings.n(((-1.0) * ew) * 0.25)},${ShapeDrawings.n(((-1.0) * eh) * 0.15)}"}${"\n    ${a}${ShapeDrawings.n(((-1.0) * ew) * 0.1)},${ShapeDrawings.n(((-1.0) * eh) * 0.33)}"}${"\n    ${small}0,${ShapeDrawings.n(((-1.0) * eh) * 0.34)}"}${"\n    ${a}${ShapeDrawings.n(ew * 0.1)},${ShapeDrawings.n(((-1.0) * eh) * 0.33)}"}\n  H0 V0 Z";
		ShapePoint translate = ShapePoint.ofDoubleDouble((-ew) / 2.0, (-eh) / 2.0);
		ShapeElement element = node.isHandDrawn ? ShapeDrawings.roughPath(path, null, translate) : ShapeDrawings.path(path, "basic label-container", translate);
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(element, label, ShapePoint.ofDoubleDouble((-label.width) / 2.0, (-label.height) / 2.0), ShapeIntersect.rect);
	}

	static ShapeGeometry cloud(ShapeNode node) {
		ShapeLabel label = ShapeDrawings.measure(node, node.width, false);
		double halfPadding = (node.padding ?? 0.0) / 2.0;
		double w = label.width + (2.0 * halfPadding);
		double h = label.height + (2.0 * halfPadding);
		double r1 = 0.15 * w;
		double r2 = 0.25 * w;
		double r3 = 0.35 * w;
		double r4 = 0.2 * w;
		String indent = "\n    ";
		String path = "M0 0 ${"\n    a${ShapeDrawings.n(r1)},${ShapeDrawings.n(r1)} 0 0,1 ${ShapeDrawings.n(w * 0.25)},${ShapeDrawings.n(((-1.0) * w) * 0.1)}"}${"\n    a${ShapeDrawings.n(r3)},${ShapeDrawings.n(r3)} 1 0,1 ${ShapeDrawings.n(w * 0.4)},${ShapeDrawings.n(((-1.0) * w) * 0.1)}"}${"\n    a${ShapeDrawings.n(r2)},${ShapeDrawings.n(r2)} 1 0,1 ${ShapeDrawings.n(w * 0.35)},${ShapeDrawings.n(w * 0.2)}"}${"\n    a${ShapeDrawings.n(r1)},${ShapeDrawings.n(r1)} 1 0,1 ${ShapeDrawings.n(w * 0.15)},${ShapeDrawings.n(h * 0.35)}"}${"\n    a${ShapeDrawings.n(r4)},${ShapeDrawings.n(r4)} 1 0,1 ${ShapeDrawings.n(((-1.0) * w) * 0.15)},${ShapeDrawings.n(h * 0.65)}"}${"\n    a${ShapeDrawings.n(r2)},${ShapeDrawings.n(r1)} 1 0,1 ${ShapeDrawings.n(((-1.0) * w) * 0.25)},${ShapeDrawings.n(w * 0.15)}"}${"\n    a${ShapeDrawings.n(r3)},${ShapeDrawings.n(r3)} 1 0,1 ${ShapeDrawings.n(((-1.0) * w) * 0.5)},0"}${"\n    a${ShapeDrawings.n(r1)},${ShapeDrawings.n(r1)} 1 0,1 ${ShapeDrawings.n(((-1.0) * w) * 0.25)},${ShapeDrawings.n(((-1.0) * w) * 0.15)}"}${"\n    a${ShapeDrawings.n(r1)},${ShapeDrawings.n(r1)} 1 0,1 ${ShapeDrawings.n(((-1.0) * w) * 0.1)},${ShapeDrawings.n(((-1.0) * h) * 0.35)}"}${"\n    a${ShapeDrawings.n(r4)},${ShapeDrawings.n(r4)} 1 0,1 ${ShapeDrawings.n(w * 0.1)},${ShapeDrawings.n(((-1.0) * h) * 0.65)}"}\n  H0 V0 Z";
		ShapePoint translate = ShapePoint.ofDoubleDouble((-w) / 2.0, (-h) / 2.0);
		ShapeElement element = node.isHandDrawn ? ShapeDrawings.roughPath(path, null, translate) : ShapeDrawings.path(path, "basic label-container", translate);
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(element, label, ShapePoint.ofDoubleDouble((-label.width) / 2.0, (-label.height) / 2.0), ShapeIntersect.rect);
	}

	static ShapeGeometry browser(ShapeNode node) {
		double barHeight = 18.0;
		double radius = 12.0;
		ShapeLabel label = ShapeDrawings.measure(node, node.width, false);
		double padding = node.padding ?? 12.0;
		double w = math.max(math.max(label.width + (padding * 2.0), node.width ?? 0.0), 90.0);
		double h = math.max((label.height + (padding * 2.0)) + 18.0, node.height ?? 0.0);
		double top = (-h) / 2.0;
		ShapeElement frame = node.isHandDrawn ? ShapeDrawings.roughPath(ShapePaths.roundedRect((-w) / 2.0, top, w, h, 12.0), null, null) : ShapeDrawings.rect((-w) / 2.0, top, w, h, null, 12.0, false);
		ShapeElement bar = ShapeElement();
		bar.kind = 5;
		bar.x = (-w) / 2.0;
		bar.y = top + 18.0;
		bar.width = w / 2.0;
		bar.height = top + 18.0;
		List<ShapeElement> children = <ShapeElement>[frame, bar];
		for (int i = 0; i < 3; i++) {
			children.add(ShapeDrawings.circleDoubleDoubleDoubleStringBool((((-w) / 2.0) + 12.0) + ((i * 9).toDouble()), top + 9.0, 2.5, null, false));
		}
		children.add(ShapeDrawings.rect(((-w) / 2.0) + 44.0, top + 4.0, math.max(w - 56.0, 10.0), 10.0, "browser-address-bar", 3.0, false));
		ShapeElement group = ShapeDrawings.group("basic label-container", List<ShapeElement?>.of(<ShapeElement?>[...children], growable: false));
		double bodyCenterY = (top + 18.0) + ((h - 18.0) / 2.0);
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(group, label, ShapeDrawings.centeredLabel(label, 0.0, bodyCenterY), ShapeIntersect.rect);
	}

	static ShapeGeometry bucket(ShapeNode node) {
		ShapeLabel label = ShapeDrawings.measure(node, node.width, false);
		double padding = node.padding ?? 12.0;
		double w = math.max(math.max(label.width + (padding * 2.0), node.width ?? 0.0), 80.0);
		double rimRy = math.max(math.min(w * 0.08, 12.0), 5.0);
		double totalHeight = math.max((label.height + (padding * 2.0)) + rimRy, node.height ?? 0.0);
		double topY = ((-totalHeight) / 2.0) + rimRy;
		double bottomY = totalHeight / 2.0;
		double bottomW = w * 0.72;
		String body = StringJoin.joinCharStringArray(32, <String?>["M${ShapeDrawings.n((-w) / 2.0)},${ShapeDrawings.n(topY)}", "L${ShapeDrawings.n((-bottomW) / 2.0)},${ShapeDrawings.n(bottomY)}", "A${ShapeDrawings.n(bottomW / 2.0)},${ShapeDrawings.n(rimRy)} 0 0 0 ${ShapeDrawings.n(bottomW / 2.0)},${ShapeDrawings.n(bottomY)}", "L${ShapeDrawings.n(w / 2.0)},${ShapeDrawings.n(topY)}", "A${ShapeDrawings.n(w / 2.0)},${ShapeDrawings.n(rimRy)} 0 0 0 ${ShapeDrawings.n((-w) / 2.0)},${ShapeDrawings.n(topY)}", "Z"]);
		ShapeElement rim = ShapeElement();
		rim.kind = 4;
		rim.x = 0.0;
		rim.y = topY;
		rim.rx = w / 2.0;
		rim.ry = rimRy;
		ShapeElement group = ShapeDrawings.group("basic label-container", <ShapeElement?>[node.isHandDrawn ? ShapeDrawings.roughPath(body, null, null) : ShapeDrawings.path(body, null, null), rim]);
		double bodyCenterY = topY + ((bottomY - topY) / 2.0);
		int segments = 12;
		List<ShapePoint> outline = <ShapePoint>[];
		for (int i = 0; i <= 12; i++) {
			double theta = 3.141592653589793 - (((i.toDouble()) * 3.141592653589793) / 12.0);
			outline.add(ShapePoint.ofDoubleDouble((w / 2.0) * JsMath.cos(theta), topY - (rimRy * JsMath.sin(theta))));
		}
		for (int i = 12; i >= 0; i--) {
			double theta = 3.141592653589793 - (((i.toDouble()) * 3.141592653589793) / 12.0);
			outline.add(ShapePoint.ofDoubleDouble((bottomW / 2.0) * JsMath.cos(theta), bottomY + (rimRy * JsMath.sin(theta))));
		}
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(group, label, ShapeDrawings.centeredLabel(label, 0.0, bodyCenterY), ShapeIntersect.polygon(outline));
	}

	static ShapeGeometry consoleWindow(ShapeNode node) {
		double glyphBand = 20.0;
		double radius = 12.0;
		ShapeLabel label = ShapeDrawings.measure(node, node.width, false);
		double padding = node.padding ?? 12.0;
		double w = math.max(math.max(label.width + (padding * 2.0), node.width ?? 0.0), 90.0);
		double h = math.max((label.height + (padding * 2.0)) + 20.0, node.height ?? 0.0);
		double top = (-h) / 2.0;
		ShapeElement body = node.isHandDrawn ? ShapeDrawings.roughPath(ShapePaths.roundedRect((-w) / 2.0, top, w, h, 12.0), null, null) : ShapeDrawings.rect((-w) / 2.0, top, w, h, null, 12.0, false);
		ShapeElement glyph = ShapeElement();
		glyph.kind = 6;
		glyph.x = ((-w) / 2.0) + 12.0;
		glyph.y = top + 16.0;
		glyph.class_ = "console-glyph";
		glyph.text = ">_";
		ShapeElement group = ShapeDrawings.group("basic label-container", <ShapeElement?>[body, glyph]);
		double bodyCenterY = (top + 20.0) + ((h - 20.0) / 2.0);
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(group, label, ShapeDrawings.centeredLabel(label, 0.0, bodyCenterY), ShapeIntersect.rect);
	}

	static ShapeGeometry folder(ShapeNode node) {
		ShapeLabel label = ShapeDrawings.measure(node, node.width, false);
		double padding = node.padding ?? 12.0;
		double w = math.max(math.max(label.width + (padding * 2.0), node.width ?? 0.0), 90.0);
		double contentHeight = label.height + (padding * 2.0);
		double tabHeight = math.max(math.min(contentHeight * 0.16, 14.0), 8.0);
		double totalHeight = math.max(contentHeight + tabHeight, node.height ?? 0.0);
		double bodyHeight = totalHeight - tabHeight;
		double tabWidth = math.max(w * 0.38, 28.0);
		double top = (-totalHeight) / 2.0;
		List<ShapePoint?> points = <ShapePoint?>[ShapePoint.ofDoubleDouble((-w) / 2.0, top), ShapePoint.ofDoubleDouble(((-w) / 2.0) + tabWidth, top), ShapePoint.ofDoubleDouble(((-w) / 2.0) + tabWidth, top + tabHeight), ShapePoint.ofDoubleDouble(w / 2.0, top + tabHeight), ShapePoint.ofDoubleDouble(w / 2.0, totalHeight / 2.0), ShapePoint.ofDoubleDouble((-w) / 2.0, totalHeight / 2.0)];
		String path = ShapePaths.fromPoints(points.cast<ShapePoint>(), true);
		ShapeElement element = node.isHandDrawn ? ShapeDrawings.roughPath(path, "basic label-container", null) : ShapeDrawings.path(path, "basic label-container", null);
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(element, label, ShapeDrawings.centeredLabel(label, 0.0, (top + tabHeight) + (bodyHeight / 2.0)), ShapeIntersect.polygon(points.cast<ShapePoint>()));
	}

	static ShapeGeometry person(ShapeNode node) {
		ShapeLabel label = ShapeDrawings.measure(node, node.width, false);
		double padding = node.padding ?? 20.0;
		double w = math.max(math.max(label.width + (padding * 2.0), node.width ?? 0.0), 100.0);
		double headRadius = math.min(math.max(w * 0.23, 16.0), 56.0);
		double overlap = headRadius * 0.27;
		double bodyHeight = math.max(label.height + (padding * 2.0), ShapeDrawings.truthy(node.height) ? (node.height! - ((2.0 * headRadius) - overlap)) : 0.0);
		double bodyRadius = math.min(w * 0.177, bodyHeight * 0.45);
		double totalHeight = (bodyHeight + (2.0 * headRadius)) - overlap;
		double top = (-totalHeight) / 2.0;
		double bodyTop = (top + (2.0 * headRadius)) - overlap;
		ShapeElement group = node.isHandDrawn ? ShapeDrawings.group("basic label-container", <ShapeElement?>[ShapeDrawings.roughPath(ShapePaths.roundedRect((-w) / 2.0, bodyTop, w, bodyHeight, bodyRadius), null, null), ShapeDrawings.circleDoubleDoubleDoubleStringBool(0.0, top + headRadius, headRadius, null, true)]) : ShapeDrawings.group("basic label-container", <ShapeElement?>[ShapeDrawings.rect((-w) / 2.0, bodyTop, w, bodyHeight, null, bodyRadius, false), ShapeDrawings.circleDoubleDoubleDoubleStringBool(0.0, top + headRadius, headRadius, null, false)]);
		double headCenterY = top + headRadius;
		double phi = (JsMath.asin(math.min(1.0, (bodyTop - headCenterY) / headRadius)) * 180.0) / 3.141592653589793;
		List<ShapePoint> outline = <ShapePoint>[...ShapePaths.circlePoints(0.0, -headCenterY, headRadius, 24, 180.0 + phi, -phi, true)];
		listAddRange(outline, ShapePaths.circlePoints(-(((-w) / 2.0) + bodyRadius), -(bodyTop + bodyRadius), bodyRadius, 12, 90.0, 0.0, true));
		listAddRange(outline, ShapePaths.circlePoints(-(((-w) / 2.0) + bodyRadius), -((totalHeight / 2.0) - bodyRadius), bodyRadius, 12, 360.0, 270.0, true));
		listAddRange(outline, ShapePaths.circlePoints(-((w / 2.0) - bodyRadius), -((totalHeight / 2.0) - bodyRadius), bodyRadius, 12, 270.0, 180.0, true));
		listAddRange(outline, ShapePaths.circlePoints(-((w / 2.0) - bodyRadius), -(bodyTop + bodyRadius), bodyRadius, 12, 180.0, 90.0, true));
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(group, label, ShapeDrawings.centeredLabel(label, 0.0, bodyTop + (bodyHeight / 2.0)), ShapeIntersect.polygon(outline));
	}

	static ShapeElement polygonOrRough(ShapeNode node, double w, double h, List<ShapePoint?> points, String handDrawnPath) {
		return node.isHandDrawn ? ShapeDrawings.roughPath(handDrawnPath, null, ShapePoint.ofDoubleDouble((-w) / 2.0, h / 2.0)) : ShapeDrawings.insertPolygon(w, h, points.cast<ShapePoint>());
	}

	static ShapeGeometry question(ShapeNode node) {
		ShapeLabel label = ShapeDrawings.measure(node, node.width, false);
		double w = label.width + (node.padding ?? 0.0);
		double h = label.height + (node.padding ?? 0.0);
		double s = w + h;
		double adjustment = 0.5;
		List<ShapePoint?> points = <ShapePoint?>[ShapePoint.ofDoubleDouble(s / 2.0, 0.0), ShapePoint.ofDoubleDouble(s, (-s) / 2.0), ShapePoint.ofDoubleDouble(s / 2.0, -s), ShapePoint.ofDoubleDouble(0.0, (-s) / 2.0)];
		ShapePoint translate = ShapePoint.ofDoubleDouble(((-s) / 2.0) + 0.5, s / 2.0);
		ShapeElement element;
		if (node.isHandDrawn) {
			element = ShapeDrawings.roughPath(StringJoin.joinCharStringArray(32, <String?>["M${ShapeDrawings.n(s / 2.0)},${ShapeDrawings.n(0.0)}", "L${ShapeDrawings.n(s)},${ShapeDrawings.n((-s) / 2.0)}", "L${ShapeDrawings.n(s / 2.0)},${ShapeDrawings.n(-s)}", "L${ShapeDrawings.n(0.0)},${ShapeDrawings.n((-s) / 2.0)}", "Z"]), null, translate);
		} else {
			ShapeElement t21234_new = ShapeElement();
			t21234_new.kind = 1;
			t21234_new.points = points.cast<ShapePoint>();
			t21234_new.class_ = "label-container";
			t21234_new.translate = translate;
			element = t21234_new;
		}
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(element, label, ShapeDrawings.labelHelperTranslate(label, false), ShapeIntersect.polygon(points.cast<ShapePoint>()));
	}

	static ShapeGeometry hexagon(ShapeNode node) {
		double f = node.isNeo ? 3.5 : 4.0;
		double nodePadding = node.padding ?? 0.0;
		double labelPaddingX = node.isNeo ? 70.0 : nodePadding;
		double labelPaddingY = node.isNeo ? 32.0 : nodePadding;
		double? width = node.width;
		double? height = node.height;
		if (ShapeDrawings.truthy(width) || ShapeDrawings.truthy(height)) {
			double m0 = (height ?? 0.0) / f;
			width = ((width ?? 0.0) - (2.0 * m0)) - labelPaddingY;
			height = (height ?? 0.0) - labelPaddingX;
		}
		ShapeLabel label = ShapeDrawings.measure(node, width, false);
		double h = ShapeDrawings.orElse(height, label.height) + labelPaddingX;
		double m = h / f;
		double w = (ShapeDrawings.orElse(width, label.width) + (2.0 * m)) + labelPaddingY;
		List<ShapePoint?> points = <ShapePoint?>[ShapePoint.ofDoubleDouble(m, 0.0), ShapePoint.ofDoubleDouble(w - m, 0.0), ShapePoint.ofDoubleDouble(w, (-h) / 2.0), ShapePoint.ofDoubleDouble(w - m, -h), ShapePoint.ofDoubleDouble(m, -h), ShapePoint.ofDoubleDouble(0.0, (-h) / 2.0)];
		String path = StringJoin.joinCharStringArray(32, <String?>["M${ShapeDrawings.n(m)},${ShapeDrawings.n(0.0)}", "L${ShapeDrawings.n(w - m)},${ShapeDrawings.n(0.0)}", "L${ShapeDrawings.n(w)},${ShapeDrawings.n((-h) / 2.0)}", "L${ShapeDrawings.n(w - m)},${ShapeDrawings.n(-h)}", "L${ShapeDrawings.n(m)},${ShapeDrawings.n(-h)}", "L${ShapeDrawings.n(0.0)},${ShapeDrawings.n((-h) / 2.0)}", "Z"]);
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(ShapeDrawings.polygonOrRough(node, w, h, points, path), label, ShapeDrawings.labelHelperTranslate(label, node.centerLabel), ShapeIntersect.polygon(points.cast<ShapePoint>()));
	}

	static ShapeGeometry leanLeft(ShapeNode node) {
		return ShapeDrawings.lean(node, true);
	}

	static ShapeGeometry leanRight(ShapeNode node) {
		return ShapeDrawings.lean(node, false);
	}

	static ShapeGeometry lean(ShapeNode node, bool left) {
		double nodePadding = node.padding ?? 0.0;
		double labelPaddingX = node.isNeo ? (nodePadding * 2.0) : nodePadding;
		ShapeLabel label = ShapeDrawings.measure(node, node.width, false);
		double h = math.max(label.height + nodePadding, node.height ?? 0.0);
		double w = math.max(label.width + labelPaddingX, (node.width ?? 0.0) - h);
		List<ShapePoint?> points = left ? (<ShapePoint?>[ShapePoint.ofDoubleDouble(0.0, 0.0), ShapePoint.ofDoubleDouble(w + ((3.0 * h) / 6.0), 0.0), ShapePoint.ofDoubleDouble(w, -h), ShapePoint.ofDoubleDouble((-(3.0 * h)) / 6.0, -h)]) : (<ShapePoint?>[ShapePoint.ofDoubleDouble(((-3.0) * h) / 6.0, 0.0), ShapePoint.ofDoubleDouble(w, 0.0), ShapePoint.ofDoubleDouble(w + ((3.0 * h) / 6.0), -h), ShapePoint.ofDoubleDouble(0.0, -h)]);
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(ShapeDrawings.polygonOrRough(node, w, h, points, ShapePaths.fromPoints(points.cast<ShapePoint>(), true)), label, ShapeDrawings.labelHelperTranslate(label, false), ShapeIntersect.polygon(points.cast<ShapePoint>()));
	}

	static ShapeGeometry trapezoid(ShapeNode node) {
		double nodePadding = node.padding ?? 0.0;
		double labelPaddingX = node.isNeo ? (nodePadding * 2.0) : nodePadding;
		ShapeLabel label = ShapeDrawings.measure(node, node.width, false);
		double h = math.max(label.height + nodePadding, node.height ?? 0.0);
		double w = math.max(label.width + labelPaddingX, (node.width ?? 0.0) - h);
		List<ShapePoint?> points = <ShapePoint?>[ShapePoint.ofDoubleDouble(((-3.0) * h) / 6.0, 0.0), ShapePoint.ofDoubleDouble(w + ((3.0 * h) / 6.0), 0.0), ShapePoint.ofDoubleDouble(w, -h), ShapePoint.ofDoubleDouble(0.0, -h)];
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(ShapeDrawings.polygonOrRough(node, w, h, points, ShapePaths.fromPoints(points.cast<ShapePoint>(), true)), label, ShapeDrawings.labelHelperTranslate(label, false), ShapeIntersect.polygon(points.cast<ShapePoint>()));
	}

	static ShapeGeometry invTrapezoid(ShapeNode node) {
		double nodePadding = node.padding ?? 0.0;
		double labelPaddingX = node.isNeo ? (nodePadding * 2.0) : nodePadding;
		ShapeLabel label = ShapeDrawings.measure(node, node.width, false);
		double h = math.max(label.height + (nodePadding * 2.0), node.height ?? 0.0);
		double w = math.max(label.width + (labelPaddingX * 2.0), (node.width ?? 0.0) - h);
		List<ShapePoint?> points = <ShapePoint?>[ShapePoint.ofDoubleDouble(0.0, 0.0), ShapePoint.ofDoubleDouble(w, 0.0), ShapePoint.ofDoubleDouble(w + ((3.0 * h) / 6.0), -h), ShapePoint.ofDoubleDouble(((-3.0) * h) / 6.0, -h)];
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(ShapeDrawings.polygonOrRough(node, w, h, points, ShapePaths.fromPoints(points.cast<ShapePoint>(), true)), label, ShapeDrawings.labelHelperTranslate(label, false), ShapeIntersect.polygon(points.cast<ShapePoint>()));
	}

	static ShapeGeometry rectLeftInvArrow(ShapeNode node) {
		double nodePadding = node.padding ?? 0.0;
		double labelPaddingX = node.isNeo ? 21.0 : nodePadding;
		double labelPaddingY = node.isNeo ? 12.0 : nodePadding;
		ShapeLabel label = ShapeDrawings.measure(node, node.width, false);
		double labelWidth = label.width + (node.isNeo ? (labelPaddingX * 2.0) : labelPaddingX);
		double h = math.max(label.height + (node.isNeo ? (labelPaddingY * 2.0) : labelPaddingY), node.height ?? 0.0);
		double notchWidth = h / 4.0;
		double w = math.max(labelWidth, (node.width ?? 0.0) - notchWidth);
		double x = (-w) / 2.0;
		double y = (-h) / 2.0;
		double notch = y / 2.0;
		List<ShapePoint?> points = <ShapePoint?>[ShapePoint.ofDoubleDouble(x + notch, y), ShapePoint.ofDoubleDouble(x, 0.0), ShapePoint.ofDoubleDouble(x + notch, -y), ShapePoint.ofDoubleDouble(-x, -y), ShapePoint.ofDoubleDouble(-x, y)];
		ShapeElement element = ShapeDrawings.roughPath(ShapePaths.fromPoints(points.cast<ShapePoint>(), true), "basic label-container outer-path", ShapePoint.ofDoubleDouble((-notch) / 2.0, 0.0));
		ShapePoint labelTranslate = ShapePoint.ofDoubleDouble((((-notch) / 2.0) - (label.width / 2.0)) - label.offsetX, (-(label.height / 2.0)) - label.offsetY);
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(element, label, labelTranslate, ShapeIntersect.polygon(points.cast<ShapePoint>()));
	}

	static ShapeGeometry card(ShapeNode node) {
		double notchSize = 12.0;
		double nodePadding = node.padding ?? 0.0;
		double labelPaddingX = node.isNeo ? 28.0 : nodePadding;
		double labelPaddingY = node.isNeo ? 24.0 : nodePadding;
		ShapeLabel label = ShapeDrawings.measure(node, node.width, false);
		double w = (node.width ?? label.width) + (node.isNeo ? (labelPaddingX * 2.0) : (labelPaddingX + 12.0));
		double h = (node.height ?? label.height) + (node.isNeo ? (labelPaddingY * 2.0) : labelPaddingY);
		List<ShapePoint?> points = <ShapePoint?>[ShapePoint.ofDoubleDouble(12.0, -h), ShapePoint.ofDoubleDouble(w, -h), ShapePoint.ofDoubleDouble(w, 0.0), ShapePoint.ofDoubleDouble(0.0, 0.0), ShapePoint.ofDoubleDouble(0.0, (-h) + 12.0), ShapePoint.ofDoubleDouble(12.0, -h)];
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(ShapeDrawings.polygonOrRough(node, w, h, points, ShapePaths.fromPoints(points.cast<ShapePoint>(), true)), label, ShapeDrawings.labelHelperTranslate(label, false), ShapeIntersect.polygon(points.cast<ShapePoint>()));
	}

	static ShapeGeometry slopedRect(ShapeNode node) {
		double nodePadding = node.padding ?? 0.0;
		double labelPaddingX = node.isNeo ? 16.0 : nodePadding;
		double labelPaddingY = node.isNeo ? 12.0 : nodePadding;
		double? width = node.width;
		double? height = node.height;
		if (ShapeDrawings.truthy(width) || ShapeDrawings.truthy(height)) {
			width = math.max((width ?? 0.0) - (labelPaddingX * 2.0), 10.0);
			height = math.max(((height ?? 0.0) / 1.5) - (labelPaddingY * 2.0), 10.0);
		}
		ShapeLabel label = ShapeDrawings.measure(node, width, false);
		double w = ShapeDrawings.orElse(width, label.width) + (labelPaddingX * 2.0);
		double h = ((ShapeDrawings.orElse(height, label.height) + (labelPaddingY * 2.0)) * 1.5) / 1.5;
		double x = (-w) / 2.0;
		double y = (-h) / 2.0;
		List<ShapePoint?> points = <ShapePoint?>[ShapePoint.ofDoubleDouble(x, y), ShapePoint.ofDoubleDouble(x, y + h), ShapePoint.ofDoubleDouble(x + w, y + h), ShapePoint.ofDoubleDouble(x + w, y - (h / 2.0))];
		ShapeElement element = ShapeDrawings.roughPath(ShapePaths.fromPoints(points.cast<ShapePoint>(), true), "basic label-container  outer-path", ShapePoint.ofDoubleDouble(0.0, h / 4.0));
		ShapePoint labelTranslate = ShapePoint.ofDoubleDouble((((-w) / 2.0) + nodePadding) - label.offsetX, (((-h) / 4.0) + nodePadding) - label.offsetY);
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(element, label, labelTranslate, ShapeIntersect.polygon(points.cast<ShapePoint>()));
	}

	static ShapeGeometry trapezoidalPentagon(ShapeNode node) {
		double nodePadding = node.padding ?? 0.0;
		double labelPaddingX = node.isNeo ? 16.0 : nodePadding;
		double labelPaddingY = node.isNeo ? 12.0 : nodePadding;
		double? width = node.width;
		double? height = node.height;
		if (ShapeDrawings.truthy(width) || ShapeDrawings.truthy(height)) {
			height = math.max((height ?? 0.0) - (labelPaddingY * 2.0), 5.0);
			width = math.max((width ?? 0.0) - (labelPaddingX * 2.0), 15.0);
		}
		ShapeLabel label = ShapeDrawings.measure(node, width, false);
		double w = ShapeDrawings.orElse(width, label.width) + (labelPaddingX * 2.0);
		double h = ShapeDrawings.orElse(height, label.height) + (labelPaddingY * 2.0);
		List<ShapePoint?> points = <ShapePoint?>[ShapePoint.ofDoubleDouble(((-w) / 2.0) * 0.8, (-h) / 2.0), ShapePoint.ofDoubleDouble((w / 2.0) * 0.8, (-h) / 2.0), ShapePoint.ofDoubleDouble(w / 2.0, ((-h) / 2.0) * 0.6), ShapePoint.ofDoubleDouble(w / 2.0, h / 2.0), ShapePoint.ofDoubleDouble((-w) / 2.0, h / 2.0), ShapePoint.ofDoubleDouble((-w) / 2.0, ((-h) / 2.0) * 0.6)];
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(ShapeDrawings.roughPath(ShapePaths.fromPoints(points.cast<ShapePoint>(), true), "basic label-container outer-path", null), label, ShapeDrawings.labelHelperTranslate(label, false), ShapeIntersect.polygon(points.cast<ShapePoint>()));
	}

	static ShapeGeometry triangle(ShapeNode node) {
		double nodePadding = node.padding ?? 0.0;
		double labelPaddingX = node.isNeo ? (nodePadding * 2.0) : nodePadding;
		double? width = node.width;
		double? height = node.height;
		if (ShapeDrawings.truthy(width) || ShapeDrawings.truthy(height)) {
			width = math.max(((width ?? 0.0) - labelPaddingX) / 2.0, 10.0);
			height = math.max(height ?? 0.0, 10.0);
		}
		ShapeLabel label = ShapeDrawings.measure(node, width, false);
		double w = ShapeDrawings.orElse(width, label.width) + labelPaddingX;
		double h = ShapeDrawings.orElse(height, w + label.height);
		List<ShapePoint?> points = <ShapePoint?>[ShapePoint.ofDoubleDouble(0.0, 0.0), ShapePoint.ofDoubleDouble(h, 0.0), ShapePoint.ofDoubleDouble(h / 2.0, -h)];
		ShapeElement element = ShapeDrawings.roughPath(ShapePaths.fromPoints(points.cast<ShapePoint>(), true), "outer-path", ShapePoint.ofDoubleDouble((-h) / 2.0, h / 2.0));
		ShapePoint labelTranslate = ShapePoint.ofDoubleDouble(((-label.width) / 2.0) - label.offsetX, (h / 2.0) - ((label.height + (nodePadding / ((node.flowchartHtmlLabels ? 2 : 1).toDouble()))) - label.offsetY));
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(element, label, labelTranslate, ShapeIntersect.polygon(points.cast<ShapePoint>()));
	}

	static ShapeGeometry flippedTriangle(ShapeNode node) {
		double nodePadding = node.padding ?? 0.0;
		double labelPaddingX = node.isNeo ? (nodePadding * 2.0) : nodePadding;
		double? width = node.width;
		double? height = node.height;
		if (ShapeDrawings.truthy(width) || ShapeDrawings.truthy(height)) {
			height = math.max(height ?? 0.0, 10.0);
			width = math.max(((width ?? 0.0) - labelPaddingX) - (labelPaddingX / 2.0), 10.0);
		}
		ShapeLabel label = ShapeDrawings.measure(node, width, false);
		double w = ShapeDrawings.orElse(width, label.width) + labelPaddingX;
		double h = ShapeDrawings.orElse(height, w + label.height);
		List<ShapePoint?> points = <ShapePoint?>[ShapePoint.ofDoubleDouble(0.0, -h), ShapePoint.ofDoubleDouble(h, -h), ShapePoint.ofDoubleDouble(h / 2.0, 0.0)];
		ShapeElement element = ShapeDrawings.roughPath(ShapePaths.fromPoints(points.cast<ShapePoint>(), true), "outer-path", ShapePoint.ofDoubleDouble((-h) / 2.0, h / 2.0));
		ShapePoint labelTranslate = ShapePoint.ofDoubleDouble(((-label.width) / 2.0) - label.offsetX, (((-h) / 2.0) + (nodePadding / 2.0)) + label.offsetY);
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(element, label, labelTranslate, ShapeIntersect.polygon(points.cast<ShapePoint>()));
	}

	static ShapeGeometry hourglass(ShapeNode node) {
		ShapeLabel label = ShapeLabel.empty(node.htmlLabels);
		double w = math.max(30.0, node.width ?? 0.0);
		double h = math.max(30.0, node.height ?? 0.0);
		List<ShapePoint?> points = <ShapePoint?>[ShapePoint.ofDoubleDouble(0.0, 0.0), ShapePoint.ofDoubleDouble(w, 0.0), ShapePoint.ofDoubleDouble(0.0, h), ShapePoint.ofDoubleDouble(w, h)];
		ShapeElement element = ShapeDrawings.roughPath(ShapePaths.fromPoints(points.cast<ShapePoint>(), true), "basic label-container outer-path", ShapePoint.ofDoubleDouble((-w) / 2.0, (-h) / 2.0));
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(element, label, ShapeDrawings.labelHelperTranslate(label, false), ShapeIntersect.polygon(points.cast<ShapePoint>()));
	}

	static ShapeGeometry lightningBolt(ShapeNode node) {
		double width = math.max(35.0, node.width ?? 0.0);
		double height = math.max(35.0, node.height ?? 0.0);
		double gap = 7.0;
		List<ShapePoint?> points = <ShapePoint?>[ShapePoint.ofDoubleDouble(width, 0.0), ShapePoint.ofDoubleDouble(0.0, height + 3.5), ShapePoint.ofDoubleDouble(width - 14.0, height + 3.5), ShapePoint.ofDoubleDouble(0.0, 2.0 * height), ShapePoint.ofDoubleDouble(width, height - 3.5), ShapePoint.ofDoubleDouble(14.0, height - 3.5)];
		ShapeElement element = ShapeDrawings.roughPath(ShapePaths.fromPoints(points.cast<ShapePoint>(), true), "outer-path", ShapePoint.ofDoubleDouble((-width) / 2.0, -height));
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(element, null, ShapePoint(), ShapeIntersect.polygon(points.cast<ShapePoint>()));
	}

	static ShapeGeometry choice(ShapeNode node) {
		double s = math.max(28.0, node.width ?? 0.0);
		List<ShapePoint?> points = <ShapePoint?>[ShapePoint.ofDoubleDouble(0.0, s / 2.0), ShapePoint.ofDoubleDouble(s / 2.0, 0.0), ShapePoint.ofDoubleDouble(0.0, (-s) / 2.0), ShapePoint.ofDoubleDouble((-s) / 2.0, 0.0)];
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(ShapeDrawings.roughPath(ShapePaths.fromPoints(points.cast<ShapePoint>(), true), null, null), null, ShapePoint(), ShapeIntersect.polygon(points.cast<ShapePoint>()));
	}

	static ShapeGeometry subroutine(ShapeNode node) {
		double frameWidth = 8.0;
		double nodePadding = node.padding ?? 8.0;
		double labelPaddingX = node.isNeo ? 28.0 : nodePadding;
		double labelPaddingY = node.isNeo ? 12.0 : nodePadding;
		ShapeLabel label = ShapeDrawings.measure(node, node.width, false);
		double totalWidth = math.max((label.width + 16.0) + labelPaddingX, node.width ?? 0.0);
		double totalHeight = math.max(label.height + labelPaddingY, node.height ?? 0.0);
		double w = totalWidth - 16.0;
		double h = totalHeight;
		double x = (-totalWidth) / 2.0;
		double y = (-totalHeight) / 2.0;
		List<ShapePoint?> points = <ShapePoint?>[ShapePoint.ofDoubleDouble(0.0, 0.0), ShapePoint.ofDoubleDouble(w, 0.0), ShapePoint.ofDoubleDouble(w, -h), ShapePoint.ofDoubleDouble(0.0, -h), ShapePoint.ofDoubleDouble(0.0, 0.0), ShapePoint.ofDoubleDouble(-8.0, 0.0), ShapePoint.ofDoubleDouble(w + 8.0, 0.0), ShapePoint.ofDoubleDouble(w + 8.0, -h), ShapePoint.ofDoubleDouble(-8.0, -h), ShapePoint.ofDoubleDouble(-8.0, 0.0)];
		if (node.isHandDrawn) {
			ShapeElement rect = ShapeDrawings.rect(x, y, w + 16.0, h, "basic label-container", 0.0, true);
			ShapeElement l1 = ShapeElement();
			l1.kind = 5;
			l1.rough = true;
			l1.roughOrder = 1;
			l1.x = x + 8.0;
			l1.y = y;
			l1.width = x + 8.0;
			l1.height = y + h;
			ShapeElement l2 = ShapeElement();
			l2.kind = 5;
			l2.rough = true;
			l2.roughOrder = 2;
			l2.x = (x + 8.0) + w;
			l2.y = y;
			l2.width = (x + 8.0) + w;
			l2.height = y + h;
			return ShapeDrawings.finishIReadOnlyListNullableShapeLabelShapePointShapeIntersect(<ShapeElement>[rect, l2, l1], label, ShapeDrawings.labelHelperTranslate(label, false), ShapeIntersect.polygon(points.cast<ShapePoint>()));
		}
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(ShapeDrawings.insertPolygon(w, h, points.cast<ShapePoint>()), label, ShapeDrawings.labelHelperTranslate(label, false), ShapeIntersect.polygon(points.cast<ShapePoint>()));
	}

	static ShapeGeometry collapsedGroup(ShapeNode node) {
		double indicatorRowHeight = 20.0;
		double separatorGap = 8.0;
		double minWidth = 80.0;
		bool flow = node.containerType == "flow";
		int radius = flow ? 10 : 8;
		ShapeLabel label = ShapeDrawings.measure(node, node.width, false);
		double padding = node.padding ?? 8.0;
		double totalWidth = math.max(math.max(label.width + (padding * 2.0), 80.0), node.width ?? 0.0);
		double totalHeight = math.max(((label.height + 8.0) + 20.0) + (padding * 2.0), node.height ?? 0.0);
		double x = (-totalWidth) / 2.0;
		double y = (-totalHeight) / 2.0;
		double labelShiftY = -14.0;
		ShapePoint translate = label.html ? (ShapePoint.ofDoubleDouble((-label.width) / 2.0, ((-label.height) / 2.0) + labelShiftY)) : (ShapePoint.ofDoubleDouble(0.0, ((-label.height) / 2.0) + labelShiftY));
		String cls = flow ? "basic label-container flow-collapsed" : "basic label-container collapsed-group";
		ShapeElement rect;
		if (node.isHandDrawn) {
			ShapeElement path = ShapeDrawings.roughPath(ShapePaths.roundedRect(x, y, totalWidth, totalHeight, radius.toDouble()), cls, null);
			ShapeRough rough;
			if (flow) {
				ShapeRough t21235_new = ShapeRough();
				t21235_new.fill = "none";
				t21235_new.strokeVariables = <String>["flowContainerStroke", "secondaryBorderColor"];
				t21235_new.strokeWidth = 0.75;
				t21235_new.fillWeight = 0.0;
				rough = t21235_new;
			} else {
				ShapeRough t21236_new = ShapeRough();
				t21236_new.fillVariable = "clusterBkg";
				t21236_new.strokeVariables = <String>["clusterBorder"];
				t21236_new.fillStyle = "solid";
				rough = t21236_new;
			}
			ShapeElement t21237_new = path.copy();
			t21237_new.roughCall = rough;
			rect = t21237_new;
		} else {
			rect = ShapeDrawings.rect(x, y, totalWidth, totalHeight, cls, radius.toDouble(), false);
		}
		double separatorY = ((y + padding) + label.height) + 8.0;
		ShapeElement separator = ShapeElement();
		separator.kind = 5;
		separator.class_ = "collapsed-separator";
		separator.x = x + 8.0;
		separator.y = separatorY;
		separator.width = (x + totalWidth) - 8.0;
		separator.height = separatorY;
		separator.attributes = <(String, String)>[("stroke-dasharray", "3 3")];
		double dotY = separatorY + 10.0;
		return ShapeDrawings.finishIReadOnlyListNullableShapeLabelShapePointShapeIntersect(<ShapeElement>[rect, separator, ShapeDrawings.circleDoubleDoubleDoubleStringBool(-10.0, dotY, 2.5, "collapsed-indicator", false), ShapeDrawings.circleDoubleDoubleDoubleStringBool(0.0, dotY, 2.5, "collapsed-indicator", false), ShapeDrawings.circleDoubleDoubleDoubleStringBool(10.0, dotY, 2.5, "collapsed-indicator", false)], label, translate, ShapeIntersect.rect);
	}

	static ShapeGeometry drawRect(ShapeNode node, double? radius, double labelPaddingX, double labelPaddingY) {
		ShapeLabel label = ShapeDrawings.measure(node, node.width, false);
		double totalWidth = math.max(label.width + (labelPaddingX * 2.0), ShapeDrawings.orElse(node.width, 0.0));
		double totalHeight = math.max(label.height + (labelPaddingY * 2.0), ShapeDrawings.orElse(node.height, 0.0));
		double x = (-totalWidth) / 2.0;
		double y = (-totalHeight) / 2.0;
		double? rx = ShapeDrawings.truthy(radius) ? radius : node.radius;
		ShapeElement element;
		if (node.isHandDrawn) {
			element = ShapeDrawings.truthy(rx) ? ShapeDrawings.roughPath(ShapePaths.roundedRect(x, y, totalWidth, totalHeight, rx!), "basic label-container", null) : ShapeDrawings.rect(x, y, totalWidth, totalHeight, "basic label-container", 0.0, true);
		} else {
			ShapeElement t21238_new = ShapeElement();
			t21238_new.kind = 0;
			t21238_new.class_ = "basic label-container";
			t21238_new.x = x;
			t21238_new.y = y;
			t21238_new.width = totalWidth;
			t21238_new.height = totalHeight;
			t21238_new.rx = rx ?? 0.0;
			t21238_new.ry = rx ?? 0.0;
			element = t21238_new;
		}
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(element, label, ShapeDrawings.labelHelperTranslate(label, node.centerLabel), ShapeIntersect.rect);
	}

	static ShapeGeometry squareRect(ShapeNode node) {
		double nodePadding = node.padding ?? 0.0;
		double labelPaddingX = node.isNeo ? 16.0 : (nodePadding * 2.0);
		double labelPaddingY = node.isNeo ? 12.0 : nodePadding;
		return ShapeDrawings.drawRect(node, 0.0, node.labelPaddingX ?? labelPaddingX, labelPaddingY);
	}

	static ShapeGeometry roundedRect(ShapeNode node) {
		return ShapeDrawings.drawRect(node, node.themeRadius ?? 5.0, node.padding ?? 0.0, node.padding ?? 0.0);
	}

	static ShapeGeometry datastore(ShapeNode node) {
		double labelPaddingX = node.labelPaddingX ?? ((node.padding ?? 0.0) * 2.0);
		double labelPaddingY = node.labelPaddingY ?? (node.padding ?? 0.0);
		ShapeGeometry rect = ShapeDrawings.drawRect(node, 0.0, labelPaddingX, labelPaddingY);
		ShapeElement element = rect.elements[0];
		if ((node.isHandDrawn || (element.width <= 0.0)) || (element.height <= 0.0)) {
			return rect;
		}
		ShapeElement dashed = element.copy();
		dashed.attributes = <(String, String)>[("stroke-dasharray", "${ShapeDrawings.n(element.width)} ${ShapeDrawings.n(element.height)}")];
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(dashed, rect.label, rect.labelTranslate, rect.intersect);
	}

	static ShapeGeometry text(ShapeNode node) {
		ShapeLabel label = ShapeDrawings.measure(node, node.width, false);
		double totalWidth = math.max(label.width + (node.padding ?? 0.0), ShapeDrawings.orElse(node.width, 0.0));
		double totalHeight = math.max(label.height + (node.padding ?? 0.0), ShapeDrawings.orElse(node.height, 0.0));
		ShapeElement rect = ShapeDrawings.rect((-totalWidth) / 2.0, (-totalHeight) / 2.0, totalWidth, totalHeight, "text", 0.0, false);
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(rect, label, ShapeDrawings.labelHelperTranslate(label, false), ShapeIntersect.rect);
	}

	static ShapeGeometry note(ShapeNode node) {
		ShapeLabel label = ShapeDrawings.measure(node, node.width, false);
		double totalWidth = math.max(label.width + ((node.padding ?? 0.0) * 2.0), node.width ?? 0.0);
		double totalHeight = math.max(label.height + ((node.padding ?? 0.0) * 2.0), node.height ?? 0.0);
		ShapeElement rect = ShapeDrawings.rect((-totalWidth) / 2.0, (-totalHeight) / 2.0, totalWidth, totalHeight, "basic label-container outer-path", 0.0, true);
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(rect, label, ShapeDrawings.centeredLabel(label, 0.0, 0.0), ShapeIntersect.rect);
	}

	static ShapeGeometry stadium(ShapeNode node) {
		int arcPointCount = 50;
		double nodePadding = node.padding ?? 0.0;
		double paddingX = node.isNeo ? 40.0 : nodePadding;
		double paddingY = node.isNeo ? 24.0 : nodePadding;
		ShapeLabel label = ShapeDrawings.measure(node, node.width, false);
		double h = label.height + paddingY;
		double inscribedDiameter = h * JsMath.cos(0.0320570678937734);
		double capWidthAtLabel = math.sqrt(math.max(0.0, (inscribedDiameter * inscribedDiameter) - (label.height * label.height)));
		double w = math.max(math.max((label.width + (h / 4.0)) + paddingX, (1.5 * h) + (h - inscribedDiameter)), ((label.width + paddingX) + h) - capWidthAtLabel);
		double radius = h / 2.0;
		List<ShapePoint> points = <ShapePoint>[ShapePoint.ofDoubleDouble(((-w) / 2.0) + radius, (-h) / 2.0), ShapePoint.ofDoubleDouble((w / 2.0) - radius, (-h) / 2.0)];
		listAddRange(points, ShapePaths.circlePoints(((-w) / 2.0) + radius, 0.0, radius, 50, 90.0, 270.0, true));
		points.add(ShapePoint.ofDoubleDouble((w / 2.0) - radius, h / 2.0));
		listAddRange(points, ShapePaths.circlePoints((w / 2.0) - radius, 0.0, radius, 50, 270.0, 450.0, true));
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(ShapeDrawings.roughPath(ShapePaths.fromPoints(points, true), "basic label-container outer-path", null), label, ShapeDrawings.labelHelperTranslate(label, false), ShapeIntersect.polygon(points));
	}

	static ShapeGeometry shadedProcess(ShapeNode node) {
		double frameWidth = 8.0;
		double paddingX = node.isNeo ? 16.0 : (node.padding ?? 0.0);
		double paddingY = node.isNeo ? 12.0 : (node.padding ?? 0.0);
		ShapeLabel label = ShapeDrawings.measure(node, node.width, false);
		double totalWidth = ((node.width ?? label.width) + (paddingX * 2.0)) + (node.isNeo ? 8.0 : 16.0);
		double totalHeight = (node.height ?? label.height) + (paddingY * 2.0);
		double w = totalWidth - 8.0;
		double h = totalHeight;
		double x = 8.0 - (totalWidth / 2.0);
		double y = (-totalHeight) / 2.0;
		List<ShapePoint?> points = <ShapePoint?>[ShapePoint.ofDoubleDouble(x, y), ShapePoint.ofDoubleDouble(x + w, y), ShapePoint.ofDoubleDouble(x + w, y + h), ShapePoint.ofDoubleDouble(x - 8.0, y + h), ShapePoint.ofDoubleDouble(x - 8.0, y), ShapePoint.ofDoubleDouble(x, y), ShapePoint.ofDoubleDouble(x, y + h)];
		ShapePoint labelTranslate = ShapePoint.ofDoubleDouble((4.0 - (label.width / 2.0)) - label.offsetX, (-(label.height / 2.0)) - label.offsetY);
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(ShapeDrawings.roughPolygon(points.cast<ShapePoint>(), "basic label-container outer-path"), label, labelTranslate, ShapeIntersect.rect);
	}

	static ShapeGeometry taggedRect(ShapeNode node) {
		double tagRatio = 0.2;
		double nodePadding = node.padding ?? 0.0;
		double labelPaddingX = node.isNeo ? 16.0 : nodePadding;
		double labelPaddingY = node.isNeo ? 12.0 : nodePadding;
		double? width = node.width;
		double? height = node.height;
		if (ShapeDrawings.truthy(width) || ShapeDrawings.truthy(height)) {
			height = math.max((height ?? 0.0) - (labelPaddingY * 2.0), 10.0);
			width = math.max(((width ?? 0.0) - (labelPaddingX * 2.0)) - (0.2 * (height! + (labelPaddingY * 2.0))), 10.0);
		}
		ShapeLabel label = ShapeDrawings.measure(node, width, false);
		double totalHeight = ShapeDrawings.orElse(height, label.height) + (labelPaddingY * 2.0);
		double tagWidth = 0.2 * totalHeight;
		double tagHeight = 0.2 * totalHeight;
		double totalWidth = (ShapeDrawings.orElse(width, label.width) + (labelPaddingX * 2.0)) + tagWidth;
		double w = totalWidth - tagWidth;
		double h = totalHeight;
		double x = (-w) / 2.0;
		double y = (-h) / 2.0;
		List<ShapePoint?> rectPoints = <ShapePoint?>[ShapePoint.ofDoubleDouble(x - (tagWidth / 2.0), y), ShapePoint.ofDoubleDouble((x + w) + (tagWidth / 2.0), y), ShapePoint.ofDoubleDouble((x + w) + (tagWidth / 2.0), y + h), ShapePoint.ofDoubleDouble(x - (tagWidth / 2.0), y + h)];
		List<ShapePoint?> tagPoints = <ShapePoint?>[ShapePoint.ofDoubleDouble((x + w) - (tagWidth / 2.0), y + h), ShapePoint.ofDoubleDouble((x + w) + (tagWidth / 2.0), y + h), ShapePoint.ofDoubleDouble((x + w) + (tagWidth / 2.0), (y + h) - tagHeight)];
		ShapeElement group = ShapeDrawings.group("basic label-container outer-path", <ShapeElement?>[ShapeDrawings.roughPath(ShapePaths.fromPoints(rectPoints.cast<ShapePoint>(), true), null, null), ShapeDrawings.roughPath(ShapePaths.fromPoints(tagPoints.cast<ShapePoint>(), true), null, null)]);
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(group, label, ShapeDrawings.labelHelperTranslate(label, false), ShapeIntersect.polygon(rectPoints.cast<ShapePoint>()));
	}

	static ShapeGeometry multiRect(ShapeNode node) {
		double nodePadding = node.padding ?? 0.0;
		double labelPaddingX = node.isNeo ? 16.0 : nodePadding;
		double labelPaddingY = node.isNeo ? 12.0 : nodePadding;
		int rectOffset = node.isNeo ? 10 : 5;
		double? width = node.width;
		double? height = node.height;
		if (ShapeDrawings.truthy(width) || ShapeDrawings.truthy(height)) {
			width = math.max(((width ?? 0.0) - (labelPaddingX * 2.0)) - ((2 * rectOffset).toDouble()), 10.0);
			height = math.max(((height ?? 0.0) - (labelPaddingY * 2.0)) - ((2 * rectOffset).toDouble()), 10.0);
		}
		ShapeLabel label = ShapeDrawings.measure(node, width, false);
		double totalWidth = (ShapeDrawings.orElse(width, label.width) + (labelPaddingX * 2.0)) + ((2 * rectOffset).toDouble());
		double totalHeight = (ShapeDrawings.orElse(height, label.height) + (labelPaddingY * 2.0)) + ((2 * rectOffset).toDouble());
		double w = totalWidth - ((2 * rectOffset).toDouble());
		double h = totalHeight - ((2 * rectOffset).toDouble());
		double x = (-w) / 2.0;
		double y = (-h) / 2.0;
		List<ShapePoint?> outer = <ShapePoint?>[ShapePoint.ofDoubleDouble(x - (rectOffset.toDouble()), y + (rectOffset.toDouble())), ShapePoint.ofDoubleDouble(x - (rectOffset.toDouble()), (y + h) + (rectOffset.toDouble())), ShapePoint.ofDoubleDouble((x + w) - (rectOffset.toDouble()), (y + h) + (rectOffset.toDouble())), ShapePoint.ofDoubleDouble((x + w) - (rectOffset.toDouble()), y + h), ShapePoint.ofDoubleDouble(x + w, y + h), ShapePoint.ofDoubleDouble(x + w, (y + h) - (rectOffset.toDouble())), ShapePoint.ofDoubleDouble((x + w) + (rectOffset.toDouble()), (y + h) - (rectOffset.toDouble())), ShapePoint.ofDoubleDouble((x + w) + (rectOffset.toDouble()), y - (rectOffset.toDouble())), ShapePoint.ofDoubleDouble(x + (rectOffset.toDouble()), y - (rectOffset.toDouble())), ShapePoint.ofDoubleDouble(x + (rectOffset.toDouble()), y), ShapePoint.ofDoubleDouble(x, y), ShapePoint.ofDoubleDouble(x, y + (rectOffset.toDouble()))];
		List<ShapePoint?> inner = <ShapePoint?>[ShapePoint.ofDoubleDouble(x, y + (rectOffset.toDouble())), ShapePoint.ofDoubleDouble((x + w) - (rectOffset.toDouble()), y + (rectOffset.toDouble())), ShapePoint.ofDoubleDouble((x + w) - (rectOffset.toDouble()), y + h), ShapePoint.ofDoubleDouble(x + w, y + h), ShapePoint.ofDoubleDouble(x + w, y), ShapePoint.ofDoubleDouble(x, y)];
		ShapeElement group = ShapeDrawings.group("basic label-container outer-path", <ShapeElement?>[ShapeDrawings.roughPath(ShapePaths.fromPoints(outer.cast<ShapePoint>(), true), null, null), ShapeDrawings.roughPath(ShapePaths.fromPoints(inner.cast<ShapePoint>(), true), null, null)]);
		ShapePoint labelTranslate = ShapePoint.ofDoubleDouble(((-(label.width / 2.0)) - (rectOffset.toDouble())) - label.offsetX, ((-(label.height / 2.0)) + (rectOffset.toDouble())) - label.offsetY);
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(group, label, labelTranslate, ShapeIntersect.polygon(outer.cast<ShapePoint>()));
	}

	static ShapeGeometry dividedRectangle(ShapeNode node) {
		double paddingX = node.isNeo ? 16.0 : (node.padding ?? 0.0);
		double paddingY = node.isNeo ? 16.0 : (node.padding ?? 0.0);
		ShapeLabel label = ShapeDrawings.measure(node, node.width, false);
		double w = label.width + paddingX;
		double h = label.height + paddingY;
		double rectOffset = h * 0.2;
		double x = (-w) / 2.0;
		double y = ((-h) / 2.0) - (rectOffset / 2.0);
		List<ShapePoint?> points = <ShapePoint?>[ShapePoint.ofDoubleDouble(x, y + rectOffset), ShapePoint.ofDoubleDouble(-x, y + rectOffset), ShapePoint.ofDoubleDouble(-x, -y), ShapePoint.ofDoubleDouble(x, -y), ShapePoint.ofDoubleDouble(x, y), ShapePoint.ofDoubleDouble(-x, y), ShapePoint.ofDoubleDouble(-x, y + rectOffset)];
		ShapePoint labelTranslate = ShapePoint.ofDoubleDouble((x + ((node.padding ?? 0.0) / 2.0)) - label.offsetX, ((y + rectOffset) + ((node.padding ?? 0.0) / 2.0)) - label.offsetY);
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(ShapeDrawings.roughPolygon(points.cast<ShapePoint>(), "basic label-container outer-path"), label, labelTranslate, ShapeIntersect.rect);
	}

	static ShapeGeometry windowPane(ShapeNode node) {
		double rectOffset = 10.0;
		double paddingX = node.isNeo ? 16.0 : (node.padding ?? 0.0);
		double paddingY = node.isNeo ? 12.0 : (node.padding ?? 0.0);
		double? width = node.width;
		double? height = node.height;
		if (ShapeDrawings.truthy(width) || ShapeDrawings.truthy(height)) {
			width = math.max(((width ?? 0.0) - (paddingX * 2.0)) - 10.0, 10.0);
			height = math.max(((height ?? 0.0) - (paddingY * 2.0)) - 10.0, 10.0);
		}
		ShapeLabel label = ShapeDrawings.measure(node, width, false);
		double w = ShapeDrawings.orElse(width, label.width) + (paddingX * 2.0);
		double h = ShapeDrawings.orElse(height, label.height) + (paddingY * 2.0);
		double x = (-w) / 2.0;
		double y = (-h) / 2.0;
		List<ShapePoint?> outer = <ShapePoint?>[ShapePoint.ofDoubleDouble(x - 10.0, y - 10.0), ShapePoint.ofDoubleDouble(x - 10.0, y + h), ShapePoint.ofDoubleDouble(x + w, y + h), ShapePoint.ofDoubleDouble(x + w, y - 10.0)];
		String indent = "\n                ";
		String path = "${"M${ShapeDrawings.n(x - 10.0)},${ShapeDrawings.n(y - 10.0)} L${ShapeDrawings.n(x + w)},${ShapeDrawings.n(y - 10.0)} L${ShapeDrawings.n(x + w)},${ShapeDrawings.n(y + h)} L${ShapeDrawings.n(x - 10.0)},${ShapeDrawings.n(y + h)} L${ShapeDrawings.n(x - 10.0)},${ShapeDrawings.n(y - 10.0)}"}${"\n                M${ShapeDrawings.n(x - 10.0)},${ShapeDrawings.n(y)} L${ShapeDrawings.n(x + w)},${ShapeDrawings.n(y)}"}${"\n                M${ShapeDrawings.n(x)},${ShapeDrawings.n(y - 10.0)} L${ShapeDrawings.n(x)},${ShapeDrawings.n(y + h)}"}";
		ShapeElement element = ShapeDrawings.roughPath(path, "basic label-container outer-path", ShapePoint.ofDoubleDouble(5.0, 5.0));
		ShapePoint labelTranslate = ShapePoint.ofDoubleDouble(((-(label.width / 2.0)) + 5.0) - label.offsetX, ((-(label.height / 2.0)) + 5.0) - label.offsetY);
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(element, label, labelTranslate, ShapeIntersect.polygon(outer.cast<ShapePoint>()));
	}

	static ShapeGeometry halfRoundedRectangle(ShapeNode node) {
		double minWidth = 15.0;
		double minHeight = 10.0;
		double paddingX = node.isNeo ? 16.0 : (node.padding ?? 0.0);
		double paddingY = node.isNeo ? 12.0 : (node.padding ?? 0.0);
		double? width = node.width;
		double? height = node.height;
		if (ShapeDrawings.truthy(width) || ShapeDrawings.truthy(height)) {
			height = math.max((height ?? 0.0) - (paddingY * 2.0), 10.0);
			width = math.max((width ?? 0.0) - (paddingX * 2.0), 15.0);
		}
		ShapeLabel label = ShapeDrawings.measure(node, width, false);
		double h = ShapeDrawings.orElse(height, math.max(10.0, label.height)) + (paddingY * 2.0);
		double radius = h / 2.0;
		double capClearance = radius - math.sqrt(math.max(0.0, (radius * radius) - ((label.height / 2.0) * (label.height / 2.0))));
		double w = ShapeDrawings.orElse(width, math.max(15.0, label.width) + (capClearance * 2.0)) + (paddingX * 2.0);
		List<ShapePoint> points = <ShapePoint>[ShapePoint.ofDoubleDouble((-w) / 2.0, (-h) / 2.0), ShapePoint.ofDoubleDouble((w / 2.0) - radius, (-h) / 2.0)];
		listAddRange(points, ShapePaths.circlePoints(((-w) / 2.0) + radius, 0.0, radius, 50, 90.0, 270.0, true));
		points.add(ShapePoint.ofDoubleDouble((w / 2.0) - radius, h / 2.0));
		points.add(ShapePoint.ofDoubleDouble((-w) / 2.0, h / 2.0));
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(ShapeDrawings.roughPath(ShapePaths.fromPoints(points, true), "basic label-container outer-path", null), label, ShapeDrawings.labelHelperTranslate(label, false), ShapeIntersect.polygon(points));
	}

	static ShapeGeometry curvedTrapezoid(ShapeNode node) {
		double minWidth = 20.0;
		double minHeight = 5.0;
		double nodePadding = node.padding ?? 0.0;
		double labelPaddingX = node.isNeo ? 16.0 : nodePadding;
		double labelPaddingY = node.isNeo ? 12.0 : nodePadding;
		ShapeLabel label = ShapeDrawings.measure(node, node.width, false);
		double h = math.max(math.max(5.0, label.height + (labelPaddingY * 2.0)), node.height ?? 0.0);
		double radius = h / 2.0;
		double capClearance = radius - math.sqrt(math.max(0.0, (radius * radius) - ((label.height / 2.0) * (label.height / 2.0))));
		double sideClearance = math.max(h / 4.0, capClearance);
		double w = math.max(math.max(20.0, (label.width + (labelPaddingX * 2.0)) + (sideClearance * 2.0)), math.max((label.width + (labelPaddingX * 2.0)) * 1.25, node.width ?? 0.0));
		double rw = w - radius;
		double tw = h / 4.0;
		List<ShapePoint> points = <ShapePoint>[ShapePoint.ofDoubleDouble(rw, 0.0), ShapePoint.ofDoubleDouble(tw, 0.0), ShapePoint.ofDoubleDouble(0.0, h / 2.0), ShapePoint.ofDoubleDouble(tw, h), ShapePoint.ofDoubleDouble(rw, h)];
		listAddRange(points, ShapePaths.circlePoints(-rw, (-h) / 2.0, radius, 50, 270.0, 90.0, true));
		ShapeElement element = ShapeDrawings.roughPath(ShapePaths.fromPoints(points, true), "basic label-container outer-path", ShapePoint.ofDoubleDouble((-w) / 2.0, (-h) / 2.0));
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(element, label, ShapeDrawings.labelHelperTranslate(label, false), ShapeIntersect.polygon(points));
	}

	static ShapeGeometry bowTieRect(ShapeNode node) {
		double nodePadding = node.padding ?? 0.0;
		double labelPaddingX = node.isNeo ? 16.0 : nodePadding;
		double labelPaddingY = node.isNeo ? 12.0 : nodePadding;
		ShapeLabel label = ShapeDrawings.measure(node, node.width, false);
		double totalHeight = ShapeDrawings.orElse(node.height, label.height) + labelPaddingY;
		double ry = totalHeight / 2.0;
		double rx = ry / (2.5 + (totalHeight / 50.0));
		double sagitta = ShapeDrawings.arcSagitta(totalHeight, rx, ry);
		double totalWidth = (ShapeDrawings.orElse(node.width, label.width) + (labelPaddingX * 2.0)) + sagitta;
		double w = totalWidth - sagitta;
		double h = totalHeight;
		List<ShapePoint> points = <ShapePoint>[ShapePoint.ofDoubleDouble(w / 2.0, (-h) / 2.0), ShapePoint.ofDoubleDouble((-w) / 2.0, (-h) / 2.0)];
		listAddRange(points, ShapeDrawings.arcPoints((-w) / 2.0, (-h) / 2.0, (-w) / 2.0, h / 2.0, rx, ry, false));
		points.add(ShapePoint.ofDoubleDouble(w / 2.0, h / 2.0));
		listAddRange(points, ShapeDrawings.arcPoints(w / 2.0, h / 2.0, w / 2.0, (-h) / 2.0, rx, ry, true));
		ShapeElement element = ShapeDrawings.roughPath(ShapePaths.fromPoints(points, true), "basic label-container outer-path", ShapePoint.ofDoubleDouble(rx / 2.0, 0.0));
		return ShapeDrawings.finishShapeElementNullableShapeLabelShapePointShapeIntersect(element, label, ShapeDrawings.labelHelperTranslate(label, false), ShapeIntersect.polygon(points));
	}

	static List<ShapePoint> arcPoints(double x1, double y1, double x2, double y2, double rx, double ry, bool clockwise) {
		int count = 20;
		double midX = (x1 + x2) / 2.0;
		double midY = (y1 + y2) / 2.0;
		double angle = JsMath.atan2(y2 - y1, x2 - x1);
		double transformedX = ((x2 - x1) / 2.0) / rx;
		double transformedY = ((y2 - y1) / 2.0) / ry;
		double distance = math.sqrt((transformedX * transformedX) + (transformedY * transformedY));
		if (distance > 1.0) {
			throw StateError("The given radii are too small to create an arc between the points.");
		}
		double scaledCenterDistance = math.sqrt(1.0 - (distance * distance));
		double centerX = midX + (((scaledCenterDistance * ry) * JsMath.sin(angle)) * ((clockwise ? (-1) : 1).toDouble()));
		double centerY = midY - (((scaledCenterDistance * rx) * JsMath.cos(angle)) * ((clockwise ? (-1) : 1).toDouble()));
		double startAngle = JsMath.atan2((y1 - centerY) / ry, (x1 - centerX) / rx);
		double endAngle = JsMath.atan2((y2 - centerY) / ry, (x2 - centerX) / rx);
		double range = endAngle - startAngle;
		if (clockwise && (range < 0.0)) {
			range += 6.283185307179586;
		}
		if ((!clockwise) && (range > 0.0)) {
			range -= 6.283185307179586;
		}
		List<ShapePoint> points = <ShapePoint>[];
		for (int i = 0; i < 20; i++) {
			double a = startAngle + (((i.toDouble()) / 19.0) * range);
			points.add(ShapePoint.ofDoubleDouble(centerX + (rx * JsMath.cos(a)), centerY + (ry * JsMath.sin(a))));
		}
		return points;
	}

	static double arcSagitta(double chord, double rx, double ry) {
		double major = math.max(rx, ry);
		double minor = math.min(rx, ry);
		return minor * (1.0 - math.sqrt(1.0 - JsMath.pow((chord / major) / 2.0, 2.0)));
	}

	static bool truthy(double? value) {
		return ((value != null) && (value! != 0.0)) && (!value!.isNaN);
	}

	static double orElse(double? value, double fallback) {
		return ShapeDrawings.truthy(value) ? value! : fallback;
	}

	static ShapeLabel measure(ShapeNode node, double? width, bool ignoreMinWidth) {
		return node.label.measure(width, ignoreMinWidth);
	}

	static ShapePoint labelHelperTranslate(ShapeLabel label, bool centerLabel) {
		return (label.html || centerLabel) ? (ShapePoint.ofDoubleDouble((-label.width) / 2.0, (-label.height) / 2.0)) : (ShapePoint.ofDoubleDouble(0.0, (-label.height) / 2.0));
	}

	static ShapePoint centeredLabel(ShapeLabel label, double dx, double dy) {
		return ShapePoint.ofDoubleDouble((dx - (label.width / 2.0)) - label.offsetX, (dy - (label.height / 2.0)) - label.offsetY);
	}

	static ShapeElement roughPath(String data, String? cls, ShapePoint? translate) {
		ShapeElement t21239_new = ShapeElement();
		t21239_new.kind = 2;
		t21239_new.pathData = data;
		t21239_new.rough = true;
		t21239_new.class_ = cls;
		t21239_new.translate = translate;
		return t21239_new;
	}

	static ShapeElement path(String data, String? cls, ShapePoint? translate) {
		ShapeElement t21240_new = ShapeElement();
		t21240_new.kind = 2;
		t21240_new.pathData = data;
		t21240_new.class_ = cls;
		t21240_new.translate = translate;
		return t21240_new;
	}

	static ShapeElement roughPolygon(List<ShapePoint> points, String? cls) {
		ShapeElement t21241_new = ShapeElement();
		t21241_new.kind = 1;
		t21241_new.points = points;
		t21241_new.rough = true;
		t21241_new.class_ = cls;
		return t21241_new;
	}

	static ShapeElement group(String? cls, List<ShapeElement?> children) {
		ShapeElement t21242_new = ShapeElement();
		t21242_new.kind = 7;
		t21242_new.class_ = cls;
		t21242_new.children = children.cast<ShapeElement>();
		return t21242_new;
	}

	static ShapeElement circleDoubleDoubleDoubleStringBool(double x, double y, double radius, String? cls, bool rough) {
		ShapeElement t21243_new = ShapeElement();
		t21243_new.kind = 3;
		t21243_new.x = x;
		t21243_new.y = y;
		t21243_new.rx = radius;
		t21243_new.class_ = cls;
		t21243_new.rough = rough;
		return t21243_new;
	}

	static ShapeElement rect(double x, double y, double width, double height, String? cls, double radius, bool rough) {
		ShapeElement t21244_new = ShapeElement();
		t21244_new.kind = 0;
		t21244_new.x = x;
		t21244_new.y = y;
		t21244_new.width = width;
		t21244_new.height = height;
		t21244_new.rx = radius;
		t21244_new.ry = radius;
		t21244_new.class_ = cls;
		t21244_new.rough = rough;
		return t21244_new;
	}

	static ShapeElement insertPolygon(double w, double h, List<ShapePoint> points) {
		ShapeElement t21245_new = ShapeElement();
		t21245_new.kind = 1;
		t21245_new.points = points;
		t21245_new.class_ = "label-container";
		t21245_new.translate = ShapePoint.ofDoubleDouble((-w) / 2.0, h / 2.0);
		return t21245_new;
	}

	static ShapeGeometry finishShapeElementNullableShapeLabelShapePointShapeIntersect(ShapeElement element, ShapeLabel? label, ShapePoint labelTranslate, ShapeIntersect intersect) {
		return ShapeDrawings.finishIReadOnlyListNullableShapeLabelShapePointShapeIntersect(<ShapeElement>[element], label, labelTranslate, intersect);
	}

	static ShapeGeometry finishIReadOnlyListNullableShapeLabelShapePointShapeIntersect(List<ShapeElement> elements, ShapeLabel? label, ShapePoint labelTranslate, ShapeIntersect intersect) {
		ShapeBounds bounds = ShapeDrawings.boundsOf(elements, label, labelTranslate);
		ShapeGeometry t21246_new = ShapeGeometry();
		t21246_new.width = bounds.width;
		t21246_new.height = bounds.height;
		t21246_new.bounds = bounds;
		t21246_new.elements = elements;
		t21246_new.label = label;
		t21246_new.labelTranslate = labelTranslate;
		t21246_new.intersect = intersect;
		return t21246_new;
	}

	static ShapeBounds boundsOf(List<ShapeElement> elements, ShapeLabel? label, ShapePoint labelTranslate) {
		ShapeBounds bounds = ShapeBounds.none;
		List<ShapeElement> t21247_l = elements;
		int t21248_n = t21247_l.length;
		for (int t21249_i = 0; t21249_i < t21248_n; t21249_i++) {
			ShapeElement element = t21247_l[t21249_i];
			{
				bounds = bounds.union(element.bounds().offset(element.translate));
			}
		}
		if (((label != null) && (label!.width > 0.0)) || ((label != null) && (label!.height > 0.0))) {
			ShapeLabel box = label!;
			double x = labelTranslate.x + box.offsetX;
			double y = labelTranslate.y + box.offsetY;
			bounds = bounds.union(ShapeBounds.ofDoubleDoubleDoubleDouble(x, y, x + box.width, y + box.height));
		}
		return bounds;
	}

	static String n(double value) {
		return ShapePaths.n(value);
	}
}
