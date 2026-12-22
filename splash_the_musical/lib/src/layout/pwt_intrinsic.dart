// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class PwtIntrinsic {

	static double minWidth(PwtBox box, IPwtContent content) {
		if (!box.hasMinContent) {
			box.minContent = PwtIntrinsic.measure(box, content, false);
			box.hasMinContent = true;
		}
		return box.minContent;
	}

	static double maxWidth(PwtBox box, IPwtContent content) {
		if (!box.hasMaxContent) {
			box.maxContent = PwtIntrinsic.measure(box, content, true);
			box.hasMaxContent = true;
		}
		return box.maxContent;
	}

	static double measure(PwtBox box, IPwtContent content, bool max) {
		double width = box.table ? PwtTable.intrinsic(box, content, max) : (box.grid ? PwtGrid.intrinsic(box, content, max) : PwtIntrinsic.measureFlex(box, content, max));
		PwtBox? head = null;
		if ((head = box.head()) == null) {
			return width;
		}
		return head!.caption ? math.max(width, PwtIntrinsic.contribution(head!, content, false)) : math.max(width, PwtIntrinsic.contribution(head!, content, max) + box.frameWidth);
	}

	static double measureFlex(PwtBox box, IPwtContent content, bool max) {
		double inner = 0.0;
		if (box.content >= 0) {
			inner = max ? content.maxWidth(box.content) : content.minWidth(box.content);
		}
		bool sums = box.row && (max || (!box.wrap));
		bool lines = box.inlineLines && (!box.row);
		int count = 0;
		double line = 0.0;
		for (int i = 0; i < box.children.length; i++) {
			PwtBox? child = box.children[i];
			if (!child!.inFlow) {
				continue;
			}
			double width = PwtIntrinsic.contribution(child!, content, max);
			if (lines && child!.inline) {
				line = max ? (line + width) : math.max(line, width);
				inner = math.max(inner, line);
				continue;
			}
			line = 0.0;
			inner = sums ? (inner + width) : math.max(inner, width);
			count++;
		}
		if (sums && (count > 1)) {
			inner += box.columnGap * ((count - 1).toDouble());
		}
		return inner + box.frameWidth;
	}

	static double contribution(PwtBox item, IPwtContent content, bool max) {
		double size = (item.widthUnit == 1) ? item.widthValue : (max ? PwtIntrinsic.maxWidth(item, content) : PwtIntrinsic.minWidth(item, content));
		if ((item.maxWidthUnit == 1) && (size > item.maxWidthValue)) {
			size = item.maxWidthValue;
		}
		if ((item.minWidthUnit == 1) && (size < item.minWidthValue)) {
			size = item.minWidthValue;
		}
		return (size + item.marginLeft) + item.marginRight;
	}
}
