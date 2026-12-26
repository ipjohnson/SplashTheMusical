// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class SequenceModule extends DiagramModule<SequenceDocument, SequenceLayout> {
	static final SequenceModule instance = SequenceModule();

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return AnimationScope.ofSequenceDocument(document as SequenceDocument);
	}

	@override
	AnimationOrder naturalOrder(MermaidDocument document, AnimationScope scope, String? from) {
		return AnimationOrder.messages(scope);
	}

	@override
	String auto(MermaidDocument document, AnimationScope scope) {
		return "walk";
	}

	@override
	List<CssRule> styleRules(MermaidConfig config) {
		return SequenceStyles.rules(config);
	}

	@override
	String get diagramType {
		return "sequence";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("sequenceDiagram"), 0, 15);
	}

	@override
	SequenceDocument? asDocument(MermaidDocument document) {
		return document is SequenceDocument ? document as SequenceDocument : null;
	}

	@override
	SequenceLayout? asLayout(DiagramLayout layout) {
		return layout is SequenceLayout ? layout as SequenceLayout : null;
	}

	@override
	SequenceDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return SequenceParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(SequenceDocument document, StringBuffer output) {
		SequenceWriter.write(document, output);
	}

	@override
	SequenceLayout layout(SequenceDocument document, DiagramRenderContext context) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return SequenceLayoutStep.run(document, context);
	}

	@override
	void render(SequenceDocument document, SequenceLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		SequenceRenderer.render(layout, svg, context.svgId, context.checkpoint, context.styles, context.animation, context.states, context.messages);
	}

	@override
	AnimationTarget target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) {
		SequenceLayout sequence = layout as SequenceLayout;
		int t15011_s = element.kind;
		if (t15011_s == 6) {
			return AnimationTarget.ofStringStringStringDouble(SequenceModule.themeDiagramRenderContextString(context, "noteBkgColor"), SequenceModule.themeDiagramRenderContextString(context, "noteBorderColor"), null, 1.0);
		} else if (t15011_s == 7) {
			return AnimationTarget.ofStringStringStringDouble(SequenceModule.themeDiagramRenderContextString(context, "activationBkgColor"), SequenceModule.themeDiagramRenderContextString(context, "activationBorderColor"), null, 1.0);
		} else if (!(t15011_s == 4)) {
			return AnimationTarget.ofStringStringStringDouble(sequence.actorBackground, sequence.actorBorder, null, 1.0);
		}
		String? signal = SequenceModule.themeDiagramRenderContextString(context, "signalColor");
		int index = SequenceRenderer.messageIndex(element.id);
		if ((index < 0) || (index >= sequence.messages.length)) {
			return AnimationTarget.ofStringStringStringDouble(null, signal, null, 1.0);
		}
		SequenceMessagePlace message = sequence.messages[index];
		return AnimationTarget.ofStringStringStringDouble(null, signal, SequenceRenderer.messagePath(message), 1.5);
	}

	static String? themeDiagramRenderContextString(DiagramRenderContext context, String name) {
		MermaidValue? options = null;
		MermaidValue? color = null;
		return ((((options = context.config.themeVariables) != null) && (options!.kind == 5)) && (((color = options!.getItem(name)) != null) && (color!.kind == 3))) ? color!.string : null;
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		ShapeBounds bounds(SequenceRect rect) => ShapeBounds.ofDoubleDoubleDoubleDouble(rect.x, rect.y, rect.right, rect.bottom);
		AttentionPlace whole(ShapeBounds box) => AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(box, box, null);
		SequenceLayout sequence = layout as SequenceLayout;
		if (element.kind == 6) {
			int note = SequenceRenderer.indexOf(element.id, "note:");
			return ((note >= 0) && (note < sequence.notes.length)) ? whole(bounds(sequence.notes[note].rect)) : null;
		}
		if (element.kind == 7) {
			int activation = SequenceRenderer.indexOf(element.id, "activation:");
			List<SequenceActivationPlace> started = SequenceRenderer.byStart(sequence.activations);
			return ((activation >= 0) && (activation < started.length)) ? whole(bounds(started[activation].rect)) : null;
		}
		if (element.kind == 3) {
			List<SequenceActorPlace> t15016_l = sequence.actors;
			int t15017_n = t15016_l.length;
			for (int t15018_i = 0; t15018_i < t15017_n; t15018_i++) {
				SequenceActorPlace actor = t15016_l[t15018_i];
				{
					if (actor.name != element.id) {
						continue;
					}
					ShapeBounds top = bounds(actor.top.shape);
					SequenceActorDrawing? drawn = null;
					ShapeBounds? bottom = ((drawn = actor.bottom) != null) ? bounds(drawn!.shape) : null;
					ShapeBounds column = (bottom != null) ? top.union(bottom!) : top.add((top.minX + top.maxX) / 2.0, actor.lifelineEndY);
					return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(column, top, bottom);
				}
			}
			return null;
		}
		int index = SequenceRenderer.messageIndex(element.id);
		if ((index < 0) || (index >= sequence.messages.length)) {
			return null;
		}
		SequenceMessagePlace message = sequence.messages[index];
		ShapeBounds box = bounds(message.line);
		List<SequenceTextLine> t15020_l = message.text;
		int t15021_n = t15020_l.length;
		for (int t15022_i = 0; t15022_i < t15021_n; t15022_i++) {
			SequenceTextLine line = t15020_l[t15022_i];
			{
				box = box.union(bounds(line.box));
			}
		}
		double y = (message.selfPath == null) ? message.lineY : ((message.line.y + message.line.bottom) / 2.0);
		double x = (message.selfPath == null) ? ((message.x1 + message.x2) / 2.0) : message.line.right;
		return AttentionPlace.ofShapeBoundsShapeBoundsNullableShapeBounds(box, ShapeBounds.ofDoubleDoubleDoubleDouble(x, y, x, y), null);
	}
}
