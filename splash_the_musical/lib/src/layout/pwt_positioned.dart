// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class PwtPositioned {

	static void run(PwtBox root, IPwtContent content) {
		PwtPositioned.visit(root, 0.0, 0.0, root, 0.0, 0.0, content);
	}

	static void visit(PwtBox box, double x, double y, PwtBox block, double blockX, double blockY, IPwtContent content) {
		double innerWidth = math.max(0.0, box.boxWidth - box.frameWidth);
		double innerHeight = math.max(0.0, box.boxHeight - box.frameHeight);
		for (int i = 0; i < box.children.length; i++) {
			PwtBox? child = box.children[i];
			if (child!.hidden) {
				continue;
			}
			child!.shiftX = 0.0;
			child!.shiftY = 0.0;
			if (child!.position == 2) {
				PwtPositioned.placeAbsolute(child!, box, x, y, block, blockX, blockY, content);
			} else if (child!.position == 1) {
				if (child!.leftUnit != 0) {
					child!.shiftX = PwtPositioned.length(child!.leftUnit, child!.leftValue, innerWidth);
				} else if (child!.rightUnit != 0) {
					child!.shiftX = -PwtPositioned.length(child!.rightUnit, child!.rightValue, innerWidth);
				}
				if (child!.topUnit != 0) {
					child!.shiftY = PwtPositioned.length(child!.topUnit, child!.topValue, innerHeight);
				} else if (child!.bottomUnit != 0) {
					child!.shiftY = -PwtPositioned.length(child!.bottomUnit, child!.bottomValue, innerHeight);
				}
			}
			double childX = (x + child!.x) + child!.shiftX;
			double childY = (y + child!.y) + child!.shiftY;
			if (child!.position == 0) {
				PwtPositioned.visit(child!, childX, childY, block, blockX, blockY, content);
			} else {
				PwtPositioned.visit(child!, childX, childY, child!, childX, childY, content);
			}
		}
	}

	static void placeAbsolute(PwtBox child, PwtBox parent, double parentX, double parentY, PwtBox block, double blockX, double blockY, IPwtContent content) {
		double blockLeft = blockX + block.borderLeft;
		double blockTop = blockY + block.borderTop;
		double blockWidth = math.max(0.0, (block.boxWidth - block.borderLeft) - block.borderRight);
		double blockHeight = math.max(0.0, (block.boxHeight - block.borderTop) - block.borderBottom);
		bool hasLeft = child.leftUnit != 0;
		bool hasRight = child.rightUnit != 0;
		bool hasTop = child.topUnit != 0;
		bool hasBottom = child.bottomUnit != 0;
		double left = PwtPositioned.length(child.leftUnit, child.leftValue, blockWidth);
		double right = PwtPositioned.length(child.rightUnit, child.rightValue, blockWidth);
		double top = PwtPositioned.length(child.topUnit, child.topValue, blockHeight);
		double bottom = PwtPositioned.length(child.bottomUnit, child.bottomValue, blockHeight);
		double marginsX = child.marginLeft + child.marginRight;
		double marginsY = child.marginTop + child.marginBottom;
		double width;
		if (child.widthUnit != 0) {
			width = PwtPositioned.length(child.widthUnit, child.widthValue, blockWidth);
		} else if (hasLeft && hasRight) {
			width = ((blockWidth - left) - right) - marginsX;
		} else {
			double available = math.max(0.0, ((blockWidth - left) - right) - marginsX);
			width = math.min(PwtIntrinsic.maxWidth(child, content), math.max(PwtIntrinsic.minWidth(child, content), available));
		}
		width = PwtPositioned.clamp(width, child.minWidthUnit, child.minWidthValue, child.maxWidthUnit, child.maxWidthValue, blockWidth, child.frameWidth);
		double height;
		if (child.heightUnit != 0) {
			height = PwtPositioned.length(child.heightUnit, child.heightValue, blockHeight);
		} else if (hasTop && hasBottom) {
			height = ((blockHeight - top) - bottom) - marginsY;
		} else {
			PwtFlex.place(child, width, 0.0, false, content);
			height = child.boxHeight;
		}
		height = PwtPositioned.clamp(height, child.minHeightUnit, child.minHeightValue, child.maxHeightUnit, child.maxHeightValue, blockHeight, child.frameHeight);
		PwtFlex.place(child, width, height, true, content);
		double innerWidth = math.max(0.0, parent.boxWidth - parent.frameWidth);
		double innerHeight = math.max(0.0, parent.boxHeight - parent.frameHeight);
		int align = (child.alignSelf == 0) ? parent.alignItems : child.alignSelf;
		double along = (((parent.justify == 1) || (parent.justify == 4)) || (parent.justify == 5)) ? 0.5 : (((parent.justify == 2) ? 1 : 0).toDouble());
		double across = (align == 3) ? 0.5 : (((align == 4) ? 1 : 0).toDouble());
		double spareX = (innerWidth - width) - marginsX;
		double spareY = (innerHeight - height) - marginsY;
		double absoluteX;
		if (hasLeft) {
			absoluteX = (blockLeft + left) + child.marginLeft;
		} else if (hasRight) {
			absoluteX = (((blockLeft + blockWidth) - right) - child.marginRight) - width;
		} else {
			absoluteX = (((parentX + parent.borderLeft) + parent.paddingLeft) + child.marginLeft) + (spareX * (parent.row ? along : across));
		}
		double absoluteY;
		if (hasTop) {
			absoluteY = (blockTop + top) + child.marginTop;
		} else if (hasBottom) {
			absoluteY = (((blockTop + blockHeight) - bottom) - child.marginBottom) - height;
		} else {
			absoluteY = ((parentY + parent.contentTop) + child.marginTop) + (spareY * (parent.row ? across : along));
		}
		child.x = absoluteX - parentX;
		child.y = absoluteY - parentY;
	}

	static double clamp(double size, int leastUnit, double leastValue, int greatestUnit, double greatestValue, double whole, double frame) {
		if (greatestUnit != 0) {
			size = math.min(size, PwtPositioned.length(greatestUnit, greatestValue, whole));
		}
		return math.max(math.max(size, PwtPositioned.length(leastUnit, leastValue, whole)), frame);
	}

	static double length(int unit, double value, double whole) {
		if (unit == 1) {
			return value;
		}
		return (unit == 2) ? ((value * whole) / 100.0) : 0.0;
	}
}
