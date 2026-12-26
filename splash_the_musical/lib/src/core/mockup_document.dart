// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MockupDocument extends MermaidDocument {
	static const String Type = "mockup";
	static const double DefaultCanvasWidth = 800.0;
	List<MockupElement> body = <MockupElement>[];
	List<MockupElement>? _drawn = null;
	List<MockupDataSet> data = <MockupDataSet>[];
	List<MockupComponent> components = <MockupComponent>[];
	int? fillSeed = null;
	String? source = null;
	List<MockupRule> rules = <MockupRule>[];
	String styleText = "";
	bool htmlForm = false;
	List<MockupState> states = <MockupState>[];
	String preset = "wireframe";
	String defaultPreset = "wireframe";
	MockupFile? presetFile = null;
	List<MockupNamed> uses = <MockupNamed>[];
	MockupFiles? files = null;
	List<MockupFile> libraries = <MockupFile>[];
	Map<String, MockupComponent> visible = <String, MockupComponent>{};
	List<MermaidDiagnostic> shadowed = <MermaidDiagnostic>[];
	Set<MockupComponent> drawing = <MockupComponent>{};
	double canvasWidth = 800.0;
	double? canvasHeight = null;

	@override
	String get diagramType {
		return "mockup";
	}

	static bool startsWithType(Uint16List text_a, int text_o, int text_n) {
		return CharSpan.startsWithCharSpanCharSpan(text_a, text_o, text_n, chars("mockup"), 0, 6) && ((text_n == "mockup".length) || CharIsWhiteSpace.isWhiteSpace(text_a[text_o + "mockup".length]));
	}

	List<MockupElement> get drawn {
		return this._drawn ?? this.body;
	}

	set drawn(List<MockupElement> value) {
		this._drawn = value;
	}

	int get seed {
		return this.fillSeed ?? 1;
	}

	String prefixOf(MockupState? state) {
		return (((state == null) || (this.states.length == 0)) || (this.states[0] == state!)) ? "" : "${state!.frameId}/";
	}
}
