// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

abstract final class ViewerRender {
	static const String CollapsibleLayout = "dread.levels";

	static ViewerDrawing draw(Mermaid mermaid, String source, MermaidDocument document, ViewerRequest request, RenderOptions? options) {
		FlowchartDocument? flowchart = null;
		bool collapsible = (request.collapsible && ((flowchart = document is FlowchartDocument ? document as FlowchartDocument : null) != null)) && (flowchart!.subgraphs.length > 0);
		RenderOptions drawn = ViewerRender.options(options ?? (RenderOptions()), request, collapsible);
		RenderedSvg rendered = mermaid.renderMermaidDocumentRenderOptionsCancellationToken(document, drawn, CancellationToken());
		String? state = request.state;
		if ((((state == null) && (!request.allStates)) && (rendered.states.length > 0)) && (!rendered.isAnimated)) {
			state = rendered.states[0];
			RenderOptions t23062_new = drawn.copy();
			t23062_new.state = state!;
			drawn = t23062_new;
			rendered = mermaid.renderMermaidDocumentRenderOptionsCancellationToken(document, drawn, CancellationToken());
		}
		List<DiagramGroup> groups = collapsible ? mermaid.groups(source, drawn) : (<DiagramGroup>[]);
		RenderOptions t23063_new = drawn.copy();
		t23063_new.diagnostics = null;
		DiagramLevel? level = mermaid.level(document, t23063_new);
		return ViewerDrawing(rendered, rendered.states, state, groups, level, drawn);
	}

	static RenderOptions options(RenderOptions options, ViewerRequest request, bool collapsible) {
		RenderOptions drawn = options;
		if (request.state != null) {
			RenderOptions t23064_new = drawn.copy();
			t23064_new.state = request.state!;
			drawn = t23064_new;
		}
		if (request.ending != null) {
			RenderOptions t23065_new = drawn.copy();
			AnimationOptions t23066_new = (drawn.animation ?? AnimationOptions.default_).copy();
			t23066_new.ending = request.ending!;
			t23065_new.animation = t23066_new;
			drawn = t23065_new;
		}
		if (request.look != null) {
			RenderOptions t23067_new = drawn.copy();
			t23067_new.look = request.look!;
			drawn = t23067_new;
		}
		if (request.focus != null) {
			RenderOptions t23068_new = drawn.copy();
			t23068_new.focus = request.focus!;
			drawn = t23068_new;
		}
		if (request.levelPage != null) {
			RenderOptions t23069_new = drawn.copy();
			t23069_new.levelPage = request.levelPage;
			drawn = t23069_new;
		}
		if (request.levelFilter != null) {
			RenderOptions t23070_new = drawn.copy();
			t23070_new.levelFilter = request.levelFilter!;
			drawn = t23070_new;
		}
		if (collapsible) {
			MermaidValue? site = drawn.siteConfig;
			if ((site == null) || ((site!.kind == 5) && (site!.getItem("layout") == null))) {
				Map<String, MermaidValue> config = <String, MermaidValue>{};
				if (site != null) {
					for (final MapEntry(key: t23071_k, value: t23072_v) in site!.entries.entries) {
						{
							config[t23071_k] = t23072_v;
						}
					}
				}
				config["layout"] = MermaidValue.fromString("dread.levels");
				RenderOptions t23074_new = drawn.copy();
				t23074_new.siteConfig = MermaidValue.fromEntries(config);
				drawn = t23074_new;
			}
			if (request.collapsedGroups != null) {
				RenderOptions t23075_new = drawn.copy();
				t23075_new.collapsedGroups = request.collapsedGroups!;
				drawn = t23075_new;
			}
		}
		return drawn;
	}
}
