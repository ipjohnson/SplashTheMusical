// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class RoughOptions {
	double maxRandomnessOffset = 2.0;
	double roughness = 1.0;
	double bowing = 1.0;
	double curveFitting = 0.95;
	double curveTightness = 0.0;
	double curveStepCount = 9.0;
	int seed = 0;
	bool disableMultiStroke = false;
	bool disableMultiStrokeFill = false;
	bool preserveVertices = false;
	String? fill = null;
	String fillStyle = "hachure";
	String stroke = "#000";
	double strokeWidth = 1.0;
	double fillWeight = -1.0;
	double hachureAngle = -41.0;
	double hachureGap = -1.0;
	double dashOffset = -1.0;
	double dashGap = -1.0;
	double zigzagOffset = -1.0;
	List<double>? strokeLineDash = null;
	double strokeLineDashOffset = 0.0;
	List<double>? fillLineDash = null;
	double fillLineDashOffset = 0.0;
	double fillShapeRoughnessGain = 0.8;
	bool nodeMath = false;
	LayoutCheck check = LayoutCheck.none;
	RoughStrokeBudget budget = RoughStrokeBudget.none;
	double simplification = 0.0;
	double Function()? unseeded = null;
	RoughRandom? randomizer = null;

	RoughOptions();

	RoughOptions._copy(RoughOptions other) {
		this.maxRandomnessOffset = other.maxRandomnessOffset;
		this.roughness = other.roughness;
		this.bowing = other.bowing;
		this.curveFitting = other.curveFitting;
		this.curveTightness = other.curveTightness;
		this.curveStepCount = other.curveStepCount;
		this.seed = other.seed;
		this.disableMultiStroke = other.disableMultiStroke;
		this.disableMultiStrokeFill = other.disableMultiStrokeFill;
		this.preserveVertices = other.preserveVertices;
		this.fill = other.fill;
		this.fillStyle = other.fillStyle;
		this.stroke = other.stroke;
		this.strokeWidth = other.strokeWidth;
		this.fillWeight = other.fillWeight;
		this.hachureAngle = other.hachureAngle;
		this.hachureGap = other.hachureGap;
		this.dashOffset = other.dashOffset;
		this.dashGap = other.dashGap;
		this.zigzagOffset = other.zigzagOffset;
		this.strokeLineDash = other.strokeLineDash;
		this.strokeLineDashOffset = other.strokeLineDashOffset;
		this.fillLineDash = other.fillLineDash;
		this.fillLineDashOffset = other.fillLineDashOffset;
		this.fillShapeRoughnessGain = other.fillShapeRoughnessGain;
		this.nodeMath = other.nodeMath;
		this.check = other.check;
		this.budget = other.budget;
		this.simplification = other.simplification;
		this.unseeded = other.unseeded;
		this.randomizer = other.randomizer;
	}

	RoughOptions copy() {
		return RoughOptions._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is RoughOptions && (this.maxRandomnessOffset == other.maxRandomnessOffset || (this.maxRandomnessOffset.isNaN && other.maxRandomnessOffset.isNaN)) && (this.roughness == other.roughness || (this.roughness.isNaN && other.roughness.isNaN)) && (this.bowing == other.bowing || (this.bowing.isNaN && other.bowing.isNaN)) && (this.curveFitting == other.curveFitting || (this.curveFitting.isNaN && other.curveFitting.isNaN)) && (this.curveTightness == other.curveTightness || (this.curveTightness.isNaN && other.curveTightness.isNaN)) && (this.curveStepCount == other.curveStepCount || (this.curveStepCount.isNaN && other.curveStepCount.isNaN)) && this.seed == other.seed && this.disableMultiStroke == other.disableMultiStroke && this.disableMultiStrokeFill == other.disableMultiStrokeFill && this.preserveVertices == other.preserveVertices && this.fill == other.fill && this.fillStyle == other.fillStyle && this.stroke == other.stroke && (this.strokeWidth == other.strokeWidth || (this.strokeWidth.isNaN && other.strokeWidth.isNaN)) && (this.fillWeight == other.fillWeight || (this.fillWeight.isNaN && other.fillWeight.isNaN)) && (this.hachureAngle == other.hachureAngle || (this.hachureAngle.isNaN && other.hachureAngle.isNaN)) && (this.hachureGap == other.hachureGap || (this.hachureGap.isNaN && other.hachureGap.isNaN)) && (this.dashOffset == other.dashOffset || (this.dashOffset.isNaN && other.dashOffset.isNaN)) && (this.dashGap == other.dashGap || (this.dashGap.isNaN && other.dashGap.isNaN)) && (this.zigzagOffset == other.zigzagOffset || (this.zigzagOffset.isNaN && other.zigzagOffset.isNaN)) && this.strokeLineDash == other.strokeLineDash && (this.strokeLineDashOffset == other.strokeLineDashOffset || (this.strokeLineDashOffset.isNaN && other.strokeLineDashOffset.isNaN)) && this.fillLineDash == other.fillLineDash && (this.fillLineDashOffset == other.fillLineDashOffset || (this.fillLineDashOffset.isNaN && other.fillLineDashOffset.isNaN)) && (this.fillShapeRoughnessGain == other.fillShapeRoughnessGain || (this.fillShapeRoughnessGain.isNaN && other.fillShapeRoughnessGain.isNaN)) && this.nodeMath == other.nodeMath && this.check == other.check && this.budget == other.budget && (this.simplification == other.simplification || (this.simplification.isNaN && other.simplification.isNaN)) && this.unseeded == other.unseeded && this.randomizer == other.randomizer;
	}

	@override
	int get hashCode => Object.hashAll([this.maxRandomnessOffset, this.roughness, this.bowing, this.curveFitting, this.curveTightness, this.curveStepCount, this.seed, this.disableMultiStroke, this.disableMultiStrokeFill, this.preserveVertices, this.fill, this.fillStyle, this.stroke, this.strokeWidth, this.fillWeight, this.hachureAngle, this.hachureGap, this.dashOffset, this.dashGap, this.zigzagOffset, this.strokeLineDash, this.strokeLineDashOffset, this.fillLineDash, this.fillLineDashOffset, this.fillShapeRoughnessGain, this.nodeMath, this.check, this.budget, this.simplification, this.unseeded, this.randomizer]);

	bool get light {
		return this.budget.light;
	}

	int get endSeed {
		return (this.randomizer == null) ? this.seed : this.randomizer!.seed;
	}

	RoughOptions alterSeed() {
		RoughOptions t1389_new = this.copy();
		t1389_new.randomizer = null;
		t1389_new.seed = (this.seed != 0) ? ((this.seed + 1).toSigned(32)) : 0;
		return t1389_new;
	}

	double random() {
		return (this.randomizer = this.randomizer ?? (RoughRandom(this.seed, this.unseeded))).next();
	}

	double mathRandom() {
		double Function()? random = null;
		return ((random = this.unseeded) != null) ? random!() : (throw StateError("roughjs's pattern fill draws from Math.random, and RoughOptions.Unseeded is not set."));
	}
}
