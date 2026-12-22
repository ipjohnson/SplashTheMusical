// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class CollapseLayers {

	static AnimatedSvg? render(Mermaid mermaid, String source, RenderOptions? options) {
		if (mermaid == null) {
			throw ArgumentError("ArgumentNullException: mermaid");
		}
		if (source == null) {
			throw ArgumentError("ArgumentNullException: source");
		}
		FlowchartDocument? flowchart = null;
		MermaidDocument t5854_p;
		if ((flowchart = ((t5854_p = mermaid.parseCharSpanParseOptionsCancellationToken(chars(source), 0, source.length, null, CancellationToken())) is FlowchartDocument) ? (t5854_p as FlowchartDocument?) : null) == null) {
			return null;
		}
		TimeSpan span = TimeSpan.fromSecondsLong(1);
		List<AnimationTrack> tracks = <AnimationTrack>[];
		List<FlowchartNode> t5855_l = flowchart!.nodes;
		int t5856_n = t5855_l.length;
		for (int t5857_i = 0; t5857_i < t5856_n; t5857_i++) {
			FlowchartNode node = t5855_l[t5857_i];
			{
				tracks.add(CollapseLayers.track(node.id, 0, 2, span, AnimationNumber(1.0)));
			}
		}
		List<FlowchartSubgraph> t5858_l = flowchart!.subgraphs;
		int t5859_n = t5858_l.length;
		for (int t5860_i = 0; t5860_i < t5859_n; t5860_i++) {
			FlowchartSubgraph group = t5858_l[t5860_i];
			{
				tracks.add(CollapseLayers.track(group.id, 1, 2, span, AnimationNumber(1.0)));
				tracks.add(CollapseLayers.track(group.id, 1, 3, span, AnimationColor.inherit));
			}
		}
		DiagramAnimation animation = DiagramAnimation();
		animation.tracks = tracks;
		animation.steps = <AnimationStep>[AnimationStep(TimeSpan.zero, span, "", null, null)];
		animation.duration = span;
		animation.loop = false;
		flowchart!.animation = animation;
		RenderOptions given = options ?? (RenderOptions());
		SvgOutput? output = null;
		RenderOptions layered = given.copy();
		layered.output = (((output = given.output) != null) && (output!.presentationAttributes == true)) ? output! : SvgOutput.attributes;
		AnimationOptions t5863_new = AnimationOptions();
		t5863_new.enabled = true;
		t5863_new.autoplay = false;
		layered.animation = t5863_new;
		return mermaid.renderMermaidDocumentRenderOptionsCancellationToken(flowchart!, layered, CancellationToken()).animation;
	}

	static AnimationTrack track(String id, int kind, int property, TimeSpan end, AnimationValue value) {
		AnimationTrack t5864_new = AnimationTrack();
		t5864_new.target = id;
		t5864_new.property = property;
		t5864_new.elements = <AnimationElement>[AnimationElement.ofStringAnimationElementKind(id, kind)];
		t5864_new.reversed = <AnimationElement>[];
		t5864_new.begin = TimeSpan.zero;
		t5864_new.end = end;
		t5864_new.keyframes = <AnimationKeyframe>[AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(TimeSpan.zero, value, AnimationEase.linear), AnimationKeyframe.ofTimeSpanAnimationValueAnimationEase(end, value, AnimationEase.linear)];
		return t5864_new;
	}
}
