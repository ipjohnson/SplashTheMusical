// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RenderOptions {
	String? svgId = null;
	MermaidValue? siteConfig = null;
	ResourceLimits? limits = null;
	bool? allowRemoteImages = null;
	SvgOutput? output = null;
	String? look = null;
	IDiagramLook? diagramLook = null;
	StrictStyling? strictStyling = null;
	AnimationOptions? animation = null;
	String? state = null;
	Map<String, String>? data = null;
	MockupRegistry? mockupRegistry = null;
	List<String>? collapsedGroups = null;
	String? focus = null;
	int? levelPage = null;
	String? levelFilter = null;
	DateTimeOffset? now = null;
	List<MermaidDiagnostic>? diagnostics = null;
	MermaidStyles? styles = null;
	int? mathRandomSeed = null;

	RenderOptions();

	RenderOptions._copy(RenderOptions other) {
		this.svgId = other.svgId;
		this.siteConfig = other.siteConfig;
		this.limits = other.limits;
		this.allowRemoteImages = other.allowRemoteImages;
		this.output = other.output;
		this.look = other.look;
		this.diagramLook = other.diagramLook;
		this.strictStyling = other.strictStyling;
		this.animation = other.animation;
		this.state = other.state;
		this.data = other.data;
		this.mockupRegistry = other.mockupRegistry;
		this.collapsedGroups = other.collapsedGroups;
		this.focus = other.focus;
		this.levelPage = other.levelPage;
		this.levelFilter = other.levelFilter;
		this.now = other.now;
		this.diagnostics = other.diagnostics;
		this.styles = other.styles;
		this.mathRandomSeed = other.mathRandomSeed;
	}

	RenderOptions copy() {
		return RenderOptions._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is RenderOptions && this.svgId == other.svgId && this.siteConfig == other.siteConfig && this.limits == other.limits && this.allowRemoteImages == other.allowRemoteImages && this.output == other.output && this.look == other.look && this.diagramLook == other.diagramLook && this.strictStyling == other.strictStyling && this.animation == other.animation && this.state == other.state && this.data == other.data && this.mockupRegistry == other.mockupRegistry && this.collapsedGroups == other.collapsedGroups && this.focus == other.focus && this.levelPage == other.levelPage && this.levelFilter == other.levelFilter && this.now == other.now && this.diagnostics == other.diagnostics && this.styles == other.styles && this.mathRandomSeed == other.mathRandomSeed;
	}

	@override
	int get hashCode => Object.hash(this.svgId, this.siteConfig, this.limits, this.allowRemoteImages, this.output, this.look, this.diagramLook, this.strictStyling, this.animation, this.state, this.data, this.mockupRegistry, this.collapsedGroups, this.focus, this.levelPage, this.levelFilter, this.now, this.diagnostics, this.styles, this.mathRandomSeed);
}
