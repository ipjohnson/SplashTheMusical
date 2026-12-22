// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GanttDrawing {
	late List<GanttExcludeRange> excludes;
	late GanttAxis bottomAxis;
	GanttAxis? topAxis = null;
	late List<GanttBand> bands;
	late List<GanttBar> bars;
	late List<GanttSectionTitle> sectionTitles;
	GanttTodayLine? today = null;
	late GanttTitle title;

	GanttDrawing(List<GanttExcludeRange> Excludes, GanttAxis BottomAxis, GanttAxis? TopAxis, List<GanttBand> Bands, List<GanttBar> Bars, List<GanttSectionTitle> SectionTitles, GanttTodayLine? Today, GanttTitle Title) {
		this.excludes = Excludes;
		this.bottomAxis = BottomAxis;
		this.topAxis = TopAxis;
		this.bands = Bands;
		this.bars = Bars;
		this.sectionTitles = SectionTitles;
		this.today = Today;
		this.title = Title;
	}

	GanttDrawing._copy(GanttDrawing other) {
		this.excludes = other.excludes;
		this.bottomAxis = other.bottomAxis;
		this.topAxis = other.topAxis;
		this.bands = other.bands;
		this.bars = other.bars;
		this.sectionTitles = other.sectionTitles;
		this.today = other.today;
		this.title = other.title;
	}

	GanttDrawing copy() {
		return GanttDrawing._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is GanttDrawing && this.excludes == other.excludes && this.bottomAxis == other.bottomAxis && this.topAxis == other.topAxis && this.bands == other.bands && this.bars == other.bars && this.sectionTitles == other.sectionTitles && this.today == other.today && this.title == other.title;
	}

	@override
	int get hashCode => Object.hash(this.excludes, this.bottomAxis, this.topAxis, this.bands, this.bars, this.sectionTitles, this.today, this.title);
}
