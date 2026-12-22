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
			RenderOptions t22061_new = drawn.copy();
			t22061_new.state = state!;
			drawn = t22061_new;
			rendered = mermaid.renderMermaidDocumentRenderOptionsCancellationToken(document, drawn, CancellationToken());
		}
		List<DiagramGroup> groups = collapsible ? mermaid.groups(source, drawn) : (<DiagramGroup>[]);
		return ViewerDrawing(rendered, rendered.states, state, groups, drawn);
	}

	static RenderOptions options(RenderOptions options, ViewerRequest request, bool collapsible) {
		RenderOptions drawn = options;
		if (request.state != null) {
			RenderOptions t22062_new = drawn.copy();
			t22062_new.state = request.state!;
			drawn = t22062_new;
		}
		if (request.ending != null) {
			RenderOptions t22063_new = drawn.copy();
			AnimationOptions t22064_new = (drawn.animation ?? AnimationOptions.default_).copy();
			t22064_new.ending = request.ending!;
			t22063_new.animation = t22064_new;
			drawn = t22063_new;
		}
		if (request.look != null) {
			RenderOptions t22065_new = drawn.copy();
			t22065_new.look = request.look!;
			drawn = t22065_new;
		}
		if (collapsible) {
			MermaidValue? site = drawn.siteConfig;
			if ((site == null) || ((site!.kind == 5) && (site!.getItem("layout") == null))) {
				Map<String, MermaidValue> config = <String, MermaidValue>{};
				if (site != null) {
					for (final MapEntry(key: t22066_k, value: t22067_v) in site!.entries.entries) {
						{
							config[t22066_k] = t22067_v;
						}
					}
				}
				config["layout"] = MermaidValue.fromString("dread.levels");
				RenderOptions t22069_new = drawn.copy();
				t22069_new.siteConfig = MermaidValue.fromEntries(config);
				drawn = t22069_new;
			}
			if (request.collapsedGroups != null) {
				RenderOptions t22070_new = drawn.copy();
				t22070_new.collapsedGroups = request.collapsedGroups!;
				drawn = t22070_new;
			}
		}
		return drawn;
	}
}
