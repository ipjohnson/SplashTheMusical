// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class C4ShapeLabel implements IShapeLabelMeasurer {
	late ITextMeasurer measurer;
	late List<C4SectionText> _sections;
	double padding = 0.0;
	bool wrap = false;
	double wrappingWidth = 0.0;
	late Checkpoint checkpoint;
	List<C4LabelSection> sections = <C4LabelSection>[];

	C4ShapeLabel(ITextMeasurer measurer, List<C4SectionText> sections, double padding, bool wrap, double wrappingWidth, Checkpoint checkpoint) {
		this.measurer = measurer;
		this._sections = sections;
		this.padding = padding;
		this.wrap = wrap;
		this.wrappingWidth = wrappingWidth;
		this.checkpoint = checkpoint;
	}

	ShapeLabel measure(double? nodeWidth, bool ignoreMinWidth) {
		double wrapWidth = (((nodeWidth != null) && (nodeWidth! != 0.0)) && (!nodeWidth!.isNaN)) ? math.max(nodeWidth! - (2.0 * this.padding), 32.0) : this.wrappingWidth;
		double limit = this.wrap ? wrapWidth : double.infinity;
		List<(C4SectionText, FlowchartLabelBox)> boxes = <(C4SectionText, FlowchartLabelBox)>[];
		List<C4SectionText> t7574_l = this._sections;
		int t7575_n = t7574_l.length;
		for (int t7576_i = 0; t7576_i < t7575_n; t7576_i++) {
			C4SectionText section = t7574_l[t7576_i];
			{
				List<List<LabelRun>> lines = FlowchartLabels.svgLines(section.text, 0);
				FlowchartFont font = FlowchartFont(this.measurer, section.font.family, section.font.size);
				font.checkpoint = this.checkpoint;
				FlowchartLabelBox box = FlowchartLabelText.measureSvg(lines, font, limit, 0.0, false);
				if (section.font.weight >= 600) {
					box = C4ShapeLabel.bold(box, font);
				}
				boxes.add((section, box));
			}
		}
		double totalWidth = 0.0;
		List<(C4SectionText, FlowchartLabelBox)> t7577_l = boxes;
		int t7578_n = t7577_l.length;
		for (int t7579_i = 0; t7579_i < t7578_n; t7579_i++) {
			(C4SectionText, FlowchartLabelBox) t7580_e = t7577_l[t7579_i];
			FlowchartLabelBox box = t7580_e.$2;
			{
				totalWidth = math.max(totalWidth, box!.width);
			}
		}
		List<C4LabelSection> measured = <C4LabelSection>[];
		double y = 0.0;
		List<(C4SectionText, FlowchartLabelBox)> t7581_l = boxes;
		int t7582_n = t7581_l.length;
		for (int t7583_i = 0; t7583_i < t7582_n; t7583_i++) {
			(C4SectionText, FlowchartLabelBox) t7584_e = t7581_l[t7583_i];
			C4SectionText section = t7584_e.$1;
			FlowchartLabelBox box = t7584_e.$2;
			{
				measured.add(C4LabelSection(section!.class_, box!, section!.font, ((totalWidth / 2.0) - box!.x) - (box!.width / 2.0), y - box!.y));
				y += box!.height + 3.0;
			}
		}
		this.sections = measured;
		double totalHeight = (boxes.length > 0) ? (y - 3.0) : 0.0;
		return ShapeLabel.ofDoubleDoubleBoolDoubleDouble(totalWidth, totalHeight, true, 0.0, 0.0);
	}

	static FlowchartLabelBox bold(FlowchartLabelBox box, FlowchartFont font) {
		List<List<LabelRun>> lines = <List<LabelRun>>[];
		double width = 0.0;
		List<List<LabelRun>> t7585_l = box.lines;
		int t7586_n = t7585_l.length;
		for (int t7587_i = 0; t7587_i < t7586_n; t7587_i++) {
			List<LabelRun> line = t7585_l[t7587_i];
			{
				List<LabelRun> bold = <LabelRun>[];
				List<LabelRun> t7588_l = line;
				int t7589_n = t7588_l.length;
				for (int t7590_i = 0; t7590_i < t7589_n; t7590_i++) {
					LabelRun run = t7588_l[t7590_i];
					{
						LabelRun t7591_new = run.copy();
						t7591_new.bold = true;
						bold.add(t7591_new);
					}
				}
				double lineWidth = 0.0;
				List<LabelRun> t7592_l = bold;
				int t7593_n = t7592_l.length;
				for (int t7594_i = 0; t7594_i < t7593_n; t7594_i++) {
					LabelRun word = t7592_l[t7594_i];
					{
						lineWidth += (font.width(word) * 64.0).ceilToDouble() / 64.0;
					}
				}
				width = math.max(width, lineWidth);
				lines.add(bold);
			}
		}
		FlowchartLabelBox t7595_new = FlowchartLabelBox(lines, width, box.height, box.lineHeight, false);
		t7595_new.x = (-width) / 2.0;
		t7595_new.y = box.y;
		return t7595_new;
	}
}
