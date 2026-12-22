// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class XyChartShape {
	late List<String> groups;
	late List<XyChartRect> rects;
	late List<XyChartText> texts;
	late List<XyChartPath> paths;
	late List<XyChartDataLabel> dataLabels;
	List<String> owners = <String>[];

	XyChartShape(List<String> Groups, List<XyChartRect> Rects, List<XyChartText> Texts, List<XyChartPath> Paths, List<XyChartDataLabel> DataLabels) {
		this.groups = Groups;
		this.rects = Rects;
		this.texts = Texts;
		this.paths = Paths;
		this.dataLabels = DataLabels;
	}

	XyChartShape._copy(XyChartShape other) {
		this.groups = other.groups;
		this.rects = other.rects;
		this.texts = other.texts;
		this.paths = other.paths;
		this.dataLabels = other.dataLabels;
		this.owners = other.owners;
	}

	XyChartShape copy() {
		return XyChartShape._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is XyChartShape && this.groups == other.groups && this.rects == other.rects && this.texts == other.texts && this.paths == other.paths && this.dataLabels == other.dataLabels && this.owners == other.owners;
	}

	@override
	int get hashCode => Object.hash(this.groups, this.rects, this.texts, this.paths, this.dataLabels, this.owners);

	static XyChartShape ofRects(List<String> groups, List<XyChartRect> rects) {
		return XyChartShape(groups, rects, <XyChartText>[], <XyChartPath>[], <XyChartDataLabel>[]);
	}

	static XyChartShape ofTexts(List<String> groups, List<XyChartText> texts) {
		return XyChartShape(groups, <XyChartRect>[], texts, <XyChartPath>[], <XyChartDataLabel>[]);
	}

	static XyChartShape ofPaths(List<String> groups, List<XyChartPath> paths) {
		return XyChartShape(groups, <XyChartRect>[], <XyChartText>[], paths, <XyChartDataLabel>[]);
	}

	bool get isEmpty {
		return ((this.rects.length == 0) && (this.texts.length == 0)) && (this.paths.length == 0);
	}
}
