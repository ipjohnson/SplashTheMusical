// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GitModule extends DiagramModule<GitDocument, GitLayout> {
	static final GitModule instance = GitModule();

	@override
	bool get animated {
		return true;
	}

	@override
	AnimationScope animationScope(MermaidDocument document) {
		return GitAnimation.scope(document as GitDocument);
	}

	@override
	AnimationOrder naturalOrder(MermaidDocument document, AnimationScope scope, String? from) {
		return AnimationOrder.landing(scope, from);
	}

	@override
	String auto(MermaidDocument document, AnimationScope scope) {
		return "walk";
	}

	@override
	AnimationTarget target(DiagramLayout layout, DiagramRenderContext context, AnimationElement element) {
		return GitAnimation.target(layout as GitLayout, context.config, element);
	}

	@override
	AttentionPlace? place(DiagramLayout layout, AnimationElement element) {
		return GitAnimation.place(layout as GitLayout, element);
	}

	@override
	List<CssRule> styleRules(MermaidConfig config) {
		return GitStyles.rules(config);
	}

	@override
	String get diagramType {
		return "gitGraph";
	}

	@override
	bool detect(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("gitGraph"), 0, 8);
	}

	@override
	GitDocument? asDocument(MermaidDocument document) {
		return document is GitDocument ? document as GitDocument : null;
	}

	@override
	GitLayout? asLayout(DiagramLayout layout) {
		return layout is GitLayout ? layout as GitLayout : null;
	}

	@override
	GitDocument? parseCharSpanDiagramParseContext(Uint16List source_a, int source_o, int source_n, DiagramParseContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		return GitParser.parse(source_a, source_o, source_n, context);
	}

	@override
	void write(GitDocument document, StringBuffer output) {
		GitWriter.write(document, output);
	}

	@override
	GitLayout layout(GitDocument document, DiagramRenderContext context) {
		return GitLayoutStep.run(document, context);
	}

	@override
	void render(GitDocument document, GitLayout layout, SvgWriter svg, DiagramRenderContext context) {
		if (context == null) {
			throw ArgumentError("ArgumentNullException: context");
		}
		double arrowWidth = (context.states == null) ? 0.0 : GitAnimation.arrowWidthMermaidConfig(context.config);
		GitRenderer.render(layout, svg, context.svgId, context.animation, context.states, context.messages, arrowWidth);
	}
}
