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
		List<C4SectionText> t7626_l = this._sections;
		int t7627_n = t7626_l.length;
		for (int t7628_i = 0; t7628_i < t7627_n; t7628_i++) {
			C4SectionText section = t7626_l[t7628_i];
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
		List<(C4SectionText, FlowchartLabelBox)> t7629_l = boxes;
		int t7630_n = t7629_l.length;
		for (int t7631_i = 0; t7631_i < t7630_n; t7631_i++) {
			(C4SectionText, FlowchartLabelBox) t7632_e = t7629_l[t7631_i];
			FlowchartLabelBox box = t7632_e.$2;
			{
				totalWidth = math.max(totalWidth, box!.width);
			}
		}
		List<C4LabelSection> measured = <C4LabelSection>[];
		double y = 0.0;
		List<(C4SectionText, FlowchartLabelBox)> t7633_l = boxes;
		int t7634_n = t7633_l.length;
		for (int t7635_i = 0; t7635_i < t7634_n; t7635_i++) {
			(C4SectionText, FlowchartLabelBox) t7636_e = t7633_l[t7635_i];
			C4SectionText section = t7636_e.$1;
			FlowchartLabelBox box = t7636_e.$2;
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
		List<List<LabelRun>> t7637_l = box.lines;
		int t7638_n = t7637_l.length;
		for (int t7639_i = 0; t7639_i < t7638_n; t7639_i++) {
			List<LabelRun> line = t7637_l[t7639_i];
			{
				List<LabelRun> bold = <LabelRun>[];
				List<LabelRun> t7640_l = line;
				int t7641_n = t7640_l.length;
				for (int t7642_i = 0; t7642_i < t7641_n; t7642_i++) {
					LabelRun run = t7640_l[t7642_i];
					{
						LabelRun t7643_new = run.copy();
						t7643_new.bold = true;
						bold.add(t7643_new);
					}
				}
				double lineWidth = 0.0;
				List<LabelRun> t7644_l = bold;
				int t7645_n = t7644_l.length;
				for (int t7646_i = 0; t7646_i < t7645_n; t7646_i++) {
					LabelRun word = t7644_l[t7646_i];
					{
						lineWidth += (font.width(word) * 64.0).ceilToDouble() / 64.0;
					}
				}
				width = math.max(width, lineWidth);
				lines.add(bold);
			}
		}
		FlowchartLabelBox t7647_new = FlowchartLabelBox(lines, width, box.height, box.lineHeight, false);
		t7647_new.x = (-width) / 2.0;
		t7647_new.y = box.y;
		return t7647_new;
	}
}
