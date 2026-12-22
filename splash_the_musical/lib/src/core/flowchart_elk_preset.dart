// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class FlowchartElkPreset {
	late String layering;
	late String placement;
	late String containerPlacement;
	late String alignment;
	late String cycleBreaking;
	static final FlowchartElkPreset default_ = FlowchartElkPreset("NETWORK_SIMPLEX", "BRANDES_KOEPF", "BRANDES_KOEPF", "BALANCED", "DEPTH_FIRST");

	FlowchartElkPreset(String Layering, String Placement, String ContainerPlacement, String Alignment, String CycleBreaking) {
		this.layering = Layering;
		this.placement = Placement;
		this.containerPlacement = ContainerPlacement;
		this.alignment = Alignment;
		this.cycleBreaking = CycleBreaking;
	}

	FlowchartElkPreset._copy(FlowchartElkPreset other) {
		this.layering = other.layering;
		this.placement = other.placement;
		this.containerPlacement = other.containerPlacement;
		this.alignment = other.alignment;
		this.cycleBreaking = other.cycleBreaking;
	}

	FlowchartElkPreset copy() {
		return FlowchartElkPreset._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is FlowchartElkPreset && this.layering == other.layering && this.placement == other.placement && this.containerPlacement == other.containerPlacement && this.alignment == other.alignment && this.cycleBreaking == other.cycleBreaking;
	}

	@override
	int get hashCode => Object.hash(this.layering, this.placement, this.containerPlacement, this.alignment, this.cycleBreaking);
}
