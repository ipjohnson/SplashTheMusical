// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TreeViewLayoutStepRow extends TreeViewPart {
	TreeViewNode? node = null;
	late final String name;
	late final String classes;
	TreeViewBox box = TreeViewBox();
	double labelX = 0.0;
	double centerY = 0.0;
	double labelRight = 0.0;
	MermaidIcon? icon = null;
	double iconX = 0.0;
	double iconY = 0.0;
	bool highlighted = false;
	String? description = null;
	TreeViewBox? highlight = null;

	TreeViewLayoutStepRow(TreeViewNode? node, String name, String classes, TreeViewBox box, double labelX, double centerY, double labelRight) {
		this.node = node;
		this.name = name;
		this.classes = classes;
		this.box = box;
		this.labelX = labelX;
		this.centerY = centerY;
		this.labelRight = labelRight;
	}

	TreeViewRow finish(ITextMeasurer measurer, String family, double fontSize, double descriptionX) {
		double minX = double.infinity;
		double minY = double.infinity;
		double maxX = double.negativeInfinity;
		double maxY = double.negativeInfinity;
		void add(TreeViewBox box) {
			if ((box.width == 0.0) && (box.height == 0.0)) {
				return;
			}
			minX = math.min(minX, box.x);
			minY = math.min(minY, box.y);
			maxX = math.max(maxX, box.x + box.width);
			maxY = math.max(maxY, box.y + box.height);
		}
		TreeViewBox? t16053_p;
		if ((t16053_p = this.highlight) != null) {
			add(t16053_p!);
		}
		if (this.icon != null) {
			(double, double, double, double) t16054_t = TreeViewIcons.outline(this.icon!);
			double x = t16054_t.$1;
			double y = t16054_t.$2;
			double width = t16054_t.$3;
			double height = t16054_t.$4;
			(double, double, double, double, String?) t16055_t = this.icon!.drawing();
			double boxWidth = t16055_t.$3;
			double boxHeight = t16055_t.$4;
			if ((boxWidth > 0.0) && (boxHeight > 0.0)) {
				(double, double, double, double, String?) t16056_t = this.icon!.drawing();
				double left = t16056_t.$1;
				double top = t16056_t.$2;
				double scale = math.min(14.0 / boxWidth, 14.0 / boxHeight);
				double dx = ((14.0 - (boxWidth * scale)) / 2.0) - (left * scale);
				double dy = ((14.0 - (boxHeight * scale)) / 2.0) - (top * scale);
				add(TreeViewBox.ofDoubleDoubleDoubleDouble((this.iconX + dx) + (x * scale), (this.iconY + dy) + (y * scale), width * scale, height * scale));
			}
		}
		int nodeType = (this.node == null) ? 1 : this.node!.nodeType;
		add(TreeViewLayoutStep.box(measurer, TreeViewLayoutStep.pre(this.name), FontSpec.ofStringDoubleIntFontStyle(family, fontSize, (nodeType == 1) ? 700 : 400, 0), this.labelX, this.centerY));
		String? description = null;
		if ((description = this.description) != null) {
			add(TreeViewLayoutStep.box(measurer, TreeViewLayoutStep.pre(description!), FontSpec.ofStringDoubleIntFontStyle(family, fontSize, 400, 1), descriptionX, this.centerY));
		}
		TreeViewRow t16058_new = TreeViewRow(this.node, this.name, this.classes, this.box, this.labelX, this.centerY, this.icon, this.iconX, this.iconY, this.description, descriptionX, this.highlight, (minX > maxX) ? null : (TreeViewBox.ofDoubleDoubleDoubleDouble(minX, minY, maxX - minX, maxY - minY)));
		t16058_new.owner = this.owner;
		return t16058_new;
	}
}
