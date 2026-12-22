// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RailroadRendererDrawing {
	late SvgWriter svg;
	double? cornerRadius = null;
	late String rule;
	AnimationStylesheet? animation = null;
	ShapeBounds? extent = null;

	RailroadRendererDrawing(SvgWriter svg, double? cornerRadius, String rule, AnimationStylesheet? animation, ShapeBounds? extent) {
		this.svg = svg;
		this.cornerRadius = cornerRadius;
		this.rule = rule;
		this.animation = animation;
		this.extent = extent;
	}

	bool begin(String id) {
		this.svg.beginLayer(id);
		return AnimationStylesheet.startGroup(this.svg, (this.animation == null) ? null : this.animation!.classOf(id, 0));
	}

	void end(bool classed, double x, double y) {
		if (this.extent != null) {
			AnimationStylesheet.writeExtent(this.svg, ShapeBounds.ofDoubleDoubleDoubleDouble(this.extent!.minX - x, this.extent!.minY - y, this.extent!.maxX - x, this.extent!.maxY - y));
		}
		AnimationStylesheet.endGroup(this.svg, classed);
		this.svg.endLayer();
	}

	void writeItem(RailroadItem item, double x, double y) {
		int t14098_p;
		bool box = (((t14098_p = item.kind) == 0) || (t14098_p == 1)) || (t14098_p == 2);
		bool classed = box && this.begin(item.owner);
		RailroadRenderer.writeItem(this.svg, item, this.cornerRadius, this, x, y);
		if (box) {
			AnimationStylesheet.endGroup(this.svg, classed);
			this.svg.endLayer();
		}
	}

	void writeLines(List<RailroadPath> paths, int start, int count, double x, double y) {
		bool classed = this.begin(this.rule);
		this.svg.startElementString("path");
		this.svg.writeAttributeStringString("class", "railroad-line");
		this.svg.writeAttributeStringT<RailroadRendererLineRun>("d", RailroadRendererLineRun.ofIReadOnlyListIntInt(paths, start, count));
		this.svg.endElement();
		this.end(classed, x, y);
	}
}
