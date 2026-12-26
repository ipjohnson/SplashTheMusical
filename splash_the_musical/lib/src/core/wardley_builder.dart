// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class WardleyBuilder {
	late final WardleyDocument _document;

	WardleyBuilder(String? title) {
		WardleyDocument t17560_new = WardleyDocument();
		t17560_new.diagramTitle = title;
		this._document = t17560_new;
	}

	WardleyBuilder stages(List<String?> names) {
		if (names == null) {
			throw ArgumentError("ArgumentNullException: names");
		}
		this._document.stages.clear();
		List<String?> t17561_a = names;
		int t17562_o = 0;
		int t17563_n = names.length;
		for (int t17564_i = 0; t17564_i < t17563_n; t17564_i++) {
			String name = t17561_a[t17562_o + t17564_i]!;
			{
				this._document.stages.add(WardleyStage(name));
			}
		}
		return this;
	}

	WardleyBuilder anchor(String name, double visibility, double evolution) {
		this._document.anchors.add(WardleyAnchor(name, visibility, evolution));
		return this;
	}

	WardleyBuilder component(String name, double visibility, double evolution, int? strategy, bool inertia) {
		WardleyComponent t17565_new = WardleyComponent(name, visibility, evolution);
		t17565_new.strategy = strategy;
		t17565_new.inertia = inertia;
		this._document.components.add(t17565_new);
		return this;
	}

	WardleyBuilder link(String from, String to, String? label) {
		WardleyLink t17566_new = WardleyLink(from, to);
		t17566_new.arrow = 0;
		t17566_new.label = label;
		this._document.links.add(t17566_new);
		return this;
	}

	WardleyBuilder pipeline(String parent, List<(String, double)?> components) {
		if (components == null) {
			throw ArgumentError("ArgumentNullException: components");
		}
		WardleyPipeline pipeline = WardleyPipeline(parent);
		List<(String, double)?> t17567_l = components;
		int t17568_n = t17567_l.length;
		for (int t17569_i = 0; t17569_i < t17568_n; t17569_i++) {
			(String, double) t17570_e = t17567_l[t17569_i]!;
			String name = t17570_e.$1;
			double evolution = t17570_e.$2;
			{
				pipeline.components.add(WardleyPipelineComponent(name!, evolution));
			}
		}
		this._document.pipelines.add(pipeline);
		return this;
	}

	WardleyBuilder evolve(String component, double target) {
		this._document.evolves.add(WardleyEvolve(component, target));
		return this;
	}

	WardleyBuilder note(String text, double visibility, double evolution) {
		this._document.notes.add(WardleyNote(text, visibility, evolution));
		return this;
	}

	WardleyDocument build() {
		return this._document;
	}
}
