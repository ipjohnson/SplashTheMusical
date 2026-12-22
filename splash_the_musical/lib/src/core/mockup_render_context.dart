// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupRenderContext {
	Checkpoint checkpoint = Checkpoint();
	late final ITextMeasurer textMeasurer;
	late final String svgId;
	String? state = null;
	MermaidValue? themeVariables = null;
	IIconProvider icons = NoIcons.instance;
	ResourceLimits limits = ResourceLimits.default_;
	void Function(MermaidDiagnostic) report = (MermaidDiagnostic _) {
	};
	Map<String, String>? lookVariables = null;
	IMockupSketch? sketch = null;
	IMockupMarks? marks = null;
	Set<String>? shown = null;
	String? final_ = null;
	bool finalOnly = false;

	MockupRenderContext(Checkpoint checkpoint, ITextMeasurer textMeasurer, String svgId, String? state, MermaidValue? themeVariables) {
		this.checkpoint = checkpoint;
		this.textMeasurer = textMeasurer;
		this.svgId = svgId;
		this.state = state;
		this.themeVariables = themeVariables;
	}
}
