// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MermaidOptions {
	MermaidValue? siteConfig = null;
	ResourceLimits limits = ResourceLimits.default_;
	List<String>? lockedKeys = null;
	bool allowRemoteImages = false;
	SvgOutput output = SvgOutput.stylesheet;
	String? look = null;
	IDiagramLook? diagramLook = null;
	StrictStyling? strictStyling = null;
	AnimationOptions animation = AnimationOptions.default_;
	bool dagreForElk = false;
	static final MermaidOptions default_ = MermaidOptions();

	MermaidOptions();

	MermaidOptions._copy(MermaidOptions other) {
		this.siteConfig = other.siteConfig;
		this.limits = other.limits;
		this.lockedKeys = other.lockedKeys;
		this.allowRemoteImages = other.allowRemoteImages;
		this.output = other.output;
		this.look = other.look;
		this.diagramLook = other.diagramLook;
		this.strictStyling = other.strictStyling;
		this.animation = other.animation;
		this.dagreForElk = other.dagreForElk;
	}

	MermaidOptions copy() {
		return MermaidOptions._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is MermaidOptions && this.siteConfig == other.siteConfig && this.limits == other.limits && this.lockedKeys == other.lockedKeys && this.allowRemoteImages == other.allowRemoteImages && this.output == other.output && this.look == other.look && this.diagramLook == other.diagramLook && this.strictStyling == other.strictStyling && this.animation == other.animation && this.dagreForElk == other.dagreForElk;
	}

	@override
	int get hashCode => Object.hash(this.siteConfig, this.limits, this.lockedKeys, this.allowRemoteImages, this.output, this.look, this.diagramLook, this.strictStyling, this.animation, this.dagreForElk);
}
