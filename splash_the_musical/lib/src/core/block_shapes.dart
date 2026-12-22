// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class BlockShapes {
	static final List<String?> DirectionOrder = BlockShapes.buildDirectionOrder();

	static List<String?> buildDirectionOrder() {
		return <String?>["right", "left", "up", "down"];
	}

	static ShapeGeometry composite(ShapeNode node, bool positioned) {
		ShapeLabel label = node.label.measure(node.width, false);
		double nodePadding = node.padding ?? 0.0;
		double halfPadding = nodePadding / 2.0;
		double totalWidth = positioned ? (node.width ?? 0.0) : (label.width + nodePadding);
		double totalHeight = positioned ? (node.height ?? 0.0) : (label.height + nodePadding);
		double x = positioned ? ((-totalWidth) / 2.0) : (((-label.width) / 2.0) - halfPadding);
		double y = positioned ? ((-totalHeight) / 2.0) : (((-label.height) / 2.0) - halfPadding);
		ShapeElement rect = ShapeElement();
		rect.kind = 0;
		rect.class_ = "basic cluster composite label-container";
		rect.x = x;
		rect.y = y;
		rect.width = totalWidth;
		rect.height = totalHeight;
		rect.rx = node.radius ?? 0.0;
		rect.ry = node.radius ?? 0.0;
		return BlockShapes.finish(rect, label, ShapeIntersect.rect);
	}

	static ShapeGeometry blockArrow(ShapeNode node, List<String> directions, bool positioned, int widthInColumns) {
		ShapeLabel label = node.label.measure(node.width, false);
		double nodePadding = node.padding ?? 0.0;
		double height = label.height + (2.0 * nodePadding);
		double midpoint = height / 2.0;
		double naturalWidth = (label.width + (2.0 * midpoint)) + nodePadding;
		double nodeWidth = node.width ?? 0.0;
		bool spanning = (positioned && (widthInColumns > 1)) && (nodeWidth > naturalWidth);
		double width = spanning ? nodeWidth : naturalWidth;
		List<ShapePoint?> points = BlockShapes.arrowPoints(directions, label.width, label.height, nodePadding, width);
		ShapeElement polygon = ShapeElement();
		polygon.kind = 1;
		polygon.class_ = "label-container";
		polygon.points = points.cast<ShapePoint>();
		polygon.translate = ShapePoint.ofDoubleDouble((-width) / 2.0, height / 2.0);
		return BlockShapes.finish(polygon, label, ShapeIntersect.polygon(points.cast<ShapePoint>()));
	}

	static List<ShapePoint?> arrowPoints(List<String> directions, double labelWidth, double labelHeight, double nodePadding, double? totalWidth) {
		Set<String> set = <String>{};
		List<String> t7441_l = directions;
		int t7442_n = t7441_l.length;
		for (int t7443_i = 0; t7443_i < t7442_n; t7443_i++) {
			String direction = t7441_l[t7443_i];
			{
				if (direction == "x") {
					set.add("right");
					set.add("left");
				} else if (direction == "y") {
					set.add("up");
					set.add("down");
				} else {
					set.add(direction);
				}
			}
		}
		List<String> present = <String>[];
		List<String?> t7444_a = BlockShapes.DirectionOrder;
		int t7445_o = 0;
		int t7446_n = BlockShapes.DirectionOrder.length;
		for (int t7447_i = 0; t7447_i < t7446_n; t7447_i++) {
			String direction = t7444_a[t7445_o + t7447_i]!;
			{
				if (set.contains(direction)) {
					present.add(direction);
				}
			}
		}
		String key = StringJoin.joinCharIEnumerable(124, present);
		double p = nodePadding / 2.0;
		double h = labelHeight + (4.0 * p);
		double m = h / 2.0;
		double w = totalWidth ?? ((labelWidth + (2.0 * m)) + (2.0 * p));
		return (key == "right|left|up|down") ? (<ShapePoint?>[ShapePoint.ofDoubleDouble(0.0, 0.0), ShapePoint.ofDoubleDouble(m, 0.0), ShapePoint.ofDoubleDouble(w / 2.0, 2.0 * p), ShapePoint.ofDoubleDouble(w - m, 0.0), ShapePoint.ofDoubleDouble(w, 0.0), ShapePoint.ofDoubleDouble(w, (-h) / 3.0), ShapePoint.ofDoubleDouble(w + (2.0 * p), (-h) / 2.0), ShapePoint.ofDoubleDouble(w, ((-2.0) * h) / 3.0), ShapePoint.ofDoubleDouble(w, -h), ShapePoint.ofDoubleDouble(w - m, -h), ShapePoint.ofDoubleDouble(w / 2.0, (-h) - (2.0 * p)), ShapePoint.ofDoubleDouble(m, -h), ShapePoint.ofDoubleDouble(0.0, -h), ShapePoint.ofDoubleDouble(0.0, ((-2.0) * h) / 3.0), ShapePoint.ofDoubleDouble((-2.0) * p, (-h) / 2.0), ShapePoint.ofDoubleDouble(0.0, (-h) / 3.0)]) : ((key == "right|left|up") ? (<ShapePoint?>[ShapePoint.ofDoubleDouble(m, 0.0), ShapePoint.ofDoubleDouble(w - m, 0.0), ShapePoint.ofDoubleDouble(w, (-h) / 2.0), ShapePoint.ofDoubleDouble(w - m, -h), ShapePoint.ofDoubleDouble(m, -h), ShapePoint.ofDoubleDouble(0.0, (-h) / 2.0)]) : ((key == "right|left|down") ? (<ShapePoint?>[ShapePoint.ofDoubleDouble(0.0, 0.0), ShapePoint.ofDoubleDouble(m, -h), ShapePoint.ofDoubleDouble(w - m, -h), ShapePoint.ofDoubleDouble(w, 0.0)]) : ((key == "right|up|down") ? (<ShapePoint?>[ShapePoint.ofDoubleDouble(0.0, 0.0), ShapePoint.ofDoubleDouble(w, -m), ShapePoint.ofDoubleDouble(w, (-h) + m), ShapePoint.ofDoubleDouble(0.0, -h)]) : ((key == "left|up|down") ? (<ShapePoint?>[ShapePoint.ofDoubleDouble(w, 0.0), ShapePoint.ofDoubleDouble(0.0, -m), ShapePoint.ofDoubleDouble(0.0, (-h) + m), ShapePoint.ofDoubleDouble(w, -h)]) : ((key == "right|left") ? (<ShapePoint?>[ShapePoint.ofDoubleDouble(m, 0.0), ShapePoint.ofDoubleDouble(m, -p), ShapePoint.ofDoubleDouble(w - m, -p), ShapePoint.ofDoubleDouble(w - m, 0.0), ShapePoint.ofDoubleDouble(w, (-h) / 2.0), ShapePoint.ofDoubleDouble(w - m, -h), ShapePoint.ofDoubleDouble(w - m, (-h) + p), ShapePoint.ofDoubleDouble(m, (-h) + p), ShapePoint.ofDoubleDouble(m, -h), ShapePoint.ofDoubleDouble(0.0, (-h) / 2.0)]) : ((key == "up|down") ? (<ShapePoint?>[ShapePoint.ofDoubleDouble(w / 2.0, 0.0), ShapePoint.ofDoubleDouble(0.0, -p), ShapePoint.ofDoubleDouble(m, -p), ShapePoint.ofDoubleDouble(m, (-h) + p), ShapePoint.ofDoubleDouble(0.0, (-h) + p), ShapePoint.ofDoubleDouble(w / 2.0, -h), ShapePoint.ofDoubleDouble(w, (-h) + p), ShapePoint.ofDoubleDouble(w - m, (-h) + p), ShapePoint.ofDoubleDouble(w - m, -p), ShapePoint.ofDoubleDouble(w, -p)]) : ((key == "right|up") ? (<ShapePoint?>[ShapePoint.ofDoubleDouble(0.0, 0.0), ShapePoint.ofDoubleDouble(w, -m), ShapePoint.ofDoubleDouble(0.0, -h)]) : ((key == "right|down") ? (<ShapePoint?>[ShapePoint.ofDoubleDouble(0.0, 0.0), ShapePoint.ofDoubleDouble(w, 0.0), ShapePoint.ofDoubleDouble(0.0, -h)]) : ((key == "left|up") ? (<ShapePoint?>[ShapePoint.ofDoubleDouble(w, 0.0), ShapePoint.ofDoubleDouble(0.0, -m), ShapePoint.ofDoubleDouble(w, -h)]) : ((key == "left|down") ? (<ShapePoint?>[ShapePoint.ofDoubleDouble(w, 0.0), ShapePoint.ofDoubleDouble(0.0, 0.0), ShapePoint.ofDoubleDouble(w, -h)]) : ((key == "right") ? (<ShapePoint?>[ShapePoint.ofDoubleDouble(m, -p), ShapePoint.ofDoubleDouble(m, -p), ShapePoint.ofDoubleDouble(w - m, -p), ShapePoint.ofDoubleDouble(w - m, 0.0), ShapePoint.ofDoubleDouble(w, (-h) / 2.0), ShapePoint.ofDoubleDouble(w - m, -h), ShapePoint.ofDoubleDouble(w - m, (-h) + p), ShapePoint.ofDoubleDouble(m, (-h) + p), ShapePoint.ofDoubleDouble(m, (-h) + p)]) : ((key == "left") ? (<ShapePoint?>[ShapePoint.ofDoubleDouble(m, 0.0), ShapePoint.ofDoubleDouble(m, -p), ShapePoint.ofDoubleDouble(w - m, -p), ShapePoint.ofDoubleDouble(w - m, (-h) + p), ShapePoint.ofDoubleDouble(m, (-h) + p), ShapePoint.ofDoubleDouble(m, -h), ShapePoint.ofDoubleDouble(0.0, (-h) / 2.0)]) : ((key == "up") ? (<ShapePoint?>[ShapePoint.ofDoubleDouble(m, -p), ShapePoint.ofDoubleDouble(m, (-h) + p), ShapePoint.ofDoubleDouble(0.0, (-h) + p), ShapePoint.ofDoubleDouble(w / 2.0, -h), ShapePoint.ofDoubleDouble(w, (-h) + p), ShapePoint.ofDoubleDouble(w - m, (-h) + p), ShapePoint.ofDoubleDouble(w - m, -p)]) : ((key == "down") ? (<ShapePoint?>[ShapePoint.ofDoubleDouble(w / 2.0, 0.0), ShapePoint.ofDoubleDouble(0.0, -p), ShapePoint.ofDoubleDouble(m, -p), ShapePoint.ofDoubleDouble(m, (-h) + p), ShapePoint.ofDoubleDouble(w - m, (-h) + p), ShapePoint.ofDoubleDouble(w - m, -p), ShapePoint.ofDoubleDouble(w, -p)]) : (<ShapePoint?>[ShapePoint.ofDoubleDouble(0.0, 0.0)])))))))))))))));
	}

	static ShapeGeometry finish(ShapeElement element, ShapeLabel label, ShapeIntersect intersect) {
		ShapePoint translate = label.html ? (ShapePoint.ofDoubleDouble((-label.width) / 2.0, (-label.height) / 2.0)) : (ShapePoint.ofDoubleDouble(0.0, (-label.height) / 2.0));
		ShapeBounds bounds = element.bounds().offset(element.translate);
		if ((label.width > 0.0) || (label.height > 0.0)) {
			double x = translate.x + label.offsetX;
			double y = translate.y + label.offsetY;
			bounds = bounds.union(ShapeBounds.ofDoubleDoubleDoubleDouble(x, y, x + label.width, y + label.height));
		}
		ShapeGeometry t7448_new = ShapeGeometry();
		t7448_new.width = bounds.width;
		t7448_new.height = bounds.height;
		t7448_new.bounds = bounds;
		t7448_new.elements = <ShapeElement>[element];
		t7448_new.label = label;
		t7448_new.labelTranslate = translate;
		t7448_new.intersect = intersect;
		return t7448_new;
	}
}
