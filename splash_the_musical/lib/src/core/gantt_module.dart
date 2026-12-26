// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GanttModule extends DiagramModule<GanttDocument, GanttLayout> {
	static final GanttModule instance = GanttModule();

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return GanttAnimation.scope(document as GanttDocument);
	}

	@override
	AnimationOrder naturalOrder(MermaidDocument document, AnimationScope scope, String? from) {
		return GanttAnimation.order(document as GanttDocument, scope);
	}

	@override
	String auto(MermaidDocument document, AnimationScope scope) {
		return "walk";
	}

	@override
	AnimationTarget target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) {
		GanttBar? bar = null;
		return ((bar = GanttModule.bar(layout as GanttLayout, element)) != null) ? (AnimationTarget.ofStringStringStringDouble(GanttAnimation.fill(bar!.task, context.config), GanttAnimation.stroke(bar!.task, context.config), null, 1.0)) : (AnimationTarget());
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		GanttLayout gantt = layout as GanttLayout;
		GanttBar? bar = null;
		if ((bar = GanttModule.bar(gantt, element)) != null) {
			ShapeBounds box = ShapeBounds.ofDoubleDoubleDoubleDouble(bar!.x, bar!.y, bar!.x + bar!.width, bar!.y + bar!.height);
			return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(box, box, null);
		}
		GanttSectionTitle? title = null;
		if ((title = GanttRenderer.sectionTitle(gantt, element.id)) != null) {
			ShapeBounds box = ShapeBounds.ofDoubleDoubleDoubleDouble(title!.box.x, title!.box.y, title!.box.x + title!.box.width, title!.box.y + title!.box.height);
			return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(box, box, null);
		}
		return null;
	}

	@override
	SweepGeometry sweep(DiagramLayout layout, DiagramRenderContext context) {
		GanttLayout gantt = layout as GanttLayout;
		Map<String, SweepBar> bars = <String, SweepBar>{};
		List<GanttBar> t11725_l = gantt.drawing.bars;
		int t11726_n = t11725_l.length;
		for (int t11727_i = 0; t11727_i < t11726_n; t11727_i++) {
			GanttBar bar = t11725_l[t11727_i];
			{
				String? id = null;
				double? t11729_p = null;
				if (((id = bar.task.id) != null) && ((t11729_p = bar.task.startTime) != null)) {
					double end = bar.task.renderEndTime ?? (bar.task.endTime ?? t11729_p!);
					dictionaryTryAdd(bars, id!, SweepBar(bar.x, bar.y, bar.width, bar.height, t11729_p!, end, (!bar.task.milestone) && (!bar.task.vert), GanttAnimation.fill(bar.task, context.config)));
				}
			}
		}
		GanttTimeAxis? time = gantt.time;
		return (time == null) ? (SweepGeometry((double _) => 0.0, 0.0, 0.0, bars)) : (SweepGeometry(time!.x, time!.top, time!.bottom, bars));
	}

	static GanttBar? bar(GanttLayout layout, AnimationElement element) {
		if (element.kind != 0) {
			return null;
		}
		List<GanttBar> t11730_l = layout.drawing.bars;
		int t11731_n = t11730_l.length;
		for (int t11732_i = 0; t11732_i < t11731_n; t11732_i++) {
			GanttBar bar = t11730_l[t11732_i];
			{
				if (bar.task.id == element.id) {
					return bar;
				}
			}
		}
		return null;
	}

	@override
	List<CssRule> styleRules(MermaidConfig config) {
		return GanttStyles.rules(config);
	}

	@override
	String get diagramType {
		return "gantt";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("gantt"), 0, 5);
	}

	@override
	GanttDocument? asDocument(MermaidDocument document) {
		return document is GanttDocument ? document as GanttDocument : null;
	}

	@override
	GanttLayout? asLayout(DiagramLayout layout) {
		return layout is GanttLayout ? layout as GanttLayout : null;
	}

	@override
	GanttDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return GanttParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(GanttDocument document, StringBuffer output) {
		GanttWriter.write(document, output);
	}

	@override
	GanttLayout layout(GanttDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return GanttLayoutStep.run(document, context);
	}

	@override
	void render(GanttDocument document, GanttLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		GanttRenderer.render(layout, svg, context.animation, context.states, context.messages);
	}
}
