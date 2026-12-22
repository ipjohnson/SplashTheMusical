// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class AnimatedSvg {
	late final LayeredDocument _document;
	late final ResourceLimits _limits;
	late final List<AnimatedSvg?> _others;
	List<AnimatedEnding> endings = <AnimatedEnding>[];
	late final String base_;
	late final List<AnimatedLayer> layers;
	late final String manifest;
	late final String still;

	AnimatedSvg(LayeredDocument document, String still, String base_, List<AnimatedLayer> layers, String manifest, ResourceLimits limits, List<AnimatedSvg?>? others) {
		this._document = document;
		this._limits = limits;
		this.still = still;
		this.base_ = base_;
		this.layers = layers;
		this.manifest = manifest;
		this._others = others ?? (<AnimatedSvg?>[]);
		if (others == null) {
			return;
		}
		DiagramAnimation model = document.model;
		List<AnimatedEnding?> endings = List<AnimatedEnding?>.filled(model.endings.length, null);
		for (int i = 0; i < endings.length; i++) {
			AnimationEnding ending = model.endings[i];
			endings[i] = AnimatedEnding(ending.name, ending.role, ending.begin, (i == model.playing) ? this : others![i]);
		}
		this.endings = endings.cast<AnimatedEnding>();
		List<AnimatedSvg?> t3087_l = others!;
		int t3088_n = t3087_l.length;
		for (int t3089_i = 0; t3089_i < t3088_n; t3089_i++) {
			AnimatedSvg? other = t3087_l[t3089_i];
			{
				if (other != null) {
					other!.endings = endings.cast<AnimatedEnding>();
				}
			}
		}
	}

	DiagramAnimation get animation {
		return this._document.model;
	}

	String writeBundle() {
		String bundle = this._document.manifest(this.base_, this.layerTexts().cast<String>(), this._others);
		ResourceGuard.outputLength(bundle.length, this._limits);
		return bundle;
	}

	void writeManifest(Utf8JsonWriter json, bool bundle, String folder) {
		this._document.writeManifest(json, bundle ? this.base_ : null, (bundle ? this.layerTexts() : null)?.cast<String>(), folder, null);
	}

	List<String?> layerTexts() {
		List<String?> texts = List<String?>.filled(this.layers.length, null);
		for (int i = 0; i < texts.length; i++) {
			texts[i] = this.layers[i].svg;
		}
		return texts;
	}

	String frameAt(TimeSpan time) {
		String frame = this._document.frameAt(time);
		ResourceGuard.outputLength(frame.length, this._limits);
		return frame;
	}

	AnimationFrame stateAt(TimeSpan time) {
		return this._document.stateAt(time);
	}

	String frameAtStep(int step) {
		List<AnimationStep> steps = this._document.animation.steps;
		if (step < 0) {
			throw ArgumentError("ArgumentOutOfRangeException: step");
		}
		if (step >= steps.length) {
			throw ArgumentError("ArgumentOutOfRangeException: step");
		}
		return this.frameAt(steps[step].end);
	}
}
