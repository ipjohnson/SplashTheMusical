// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class WardleyDocument extends MermaidDocument {
	String? diagramTitle = null;
	WardleySize? size = null;
	List<WardleyStage> stages = <WardleyStage>[];
	List<WardleyAnchor> anchors = <WardleyAnchor>[];
	List<WardleyComponent> components = <WardleyComponent>[];
	List<WardleyLink> links = <WardleyLink>[];
	List<WardleyEvolve> evolves = <WardleyEvolve>[];
	List<WardleyPipeline> pipelines = <WardleyPipeline>[];
	List<WardleyNote> notes = <WardleyNote>[];
	WardleyPosition? annotationsBox = null;
	List<WardleyAnnotation> annotations = <WardleyAnnotation>[];
	List<WardleyAccelerator> accelerators = <WardleyAccelerator>[];
	List<WardleyAccelerator> deaccelerators = <WardleyAccelerator>[];

	@override
	String get diagramType {
		return "wardley";
	}
}
