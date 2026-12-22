// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

final class CoseOptions {
	static final CoseOptions mermaid = CoseOptions.buildMermaid();
	int quality = 1;
	double nodeRepulsion = 4500.0;
	double idealEdgeLength = 50.0;
	double edgeElasticity = 0.45;
	double nestingFactor = 0.1;
	double gravity = 0.25;
	double numIter = 2500.0;
	bool tile = true;
	double tilingPaddingVertical = 10.0;
	double tilingPaddingHorizontal = 10.0;
	double gravityRange = 3.8;
	double gravityCompound = 1.0;
	double gravityRangeCompound = 1.5;
	double initialEnergyOnIncremental = 0.5;
	bool randomize = true;
	bool nodeMath = false;

	CoseOptions();

	CoseOptions._copy(CoseOptions other) {
		this.quality = other.quality;
		this.nodeRepulsion = other.nodeRepulsion;
		this.idealEdgeLength = other.idealEdgeLength;
		this.edgeElasticity = other.edgeElasticity;
		this.nestingFactor = other.nestingFactor;
		this.gravity = other.gravity;
		this.numIter = other.numIter;
		this.tile = other.tile;
		this.tilingPaddingVertical = other.tilingPaddingVertical;
		this.tilingPaddingHorizontal = other.tilingPaddingHorizontal;
		this.gravityRange = other.gravityRange;
		this.gravityCompound = other.gravityCompound;
		this.gravityRangeCompound = other.gravityRangeCompound;
		this.initialEnergyOnIncremental = other.initialEnergyOnIncremental;
		this.randomize = other.randomize;
		this.nodeMath = other.nodeMath;
	}

	CoseOptions copy() {
		return CoseOptions._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is CoseOptions && this.quality == other.quality && (this.nodeRepulsion == other.nodeRepulsion || (this.nodeRepulsion.isNaN && other.nodeRepulsion.isNaN)) && (this.idealEdgeLength == other.idealEdgeLength || (this.idealEdgeLength.isNaN && other.idealEdgeLength.isNaN)) && (this.edgeElasticity == other.edgeElasticity || (this.edgeElasticity.isNaN && other.edgeElasticity.isNaN)) && (this.nestingFactor == other.nestingFactor || (this.nestingFactor.isNaN && other.nestingFactor.isNaN)) && (this.gravity == other.gravity || (this.gravity.isNaN && other.gravity.isNaN)) && (this.numIter == other.numIter || (this.numIter.isNaN && other.numIter.isNaN)) && this.tile == other.tile && (this.tilingPaddingVertical == other.tilingPaddingVertical || (this.tilingPaddingVertical.isNaN && other.tilingPaddingVertical.isNaN)) && (this.tilingPaddingHorizontal == other.tilingPaddingHorizontal || (this.tilingPaddingHorizontal.isNaN && other.tilingPaddingHorizontal.isNaN)) && (this.gravityRange == other.gravityRange || (this.gravityRange.isNaN && other.gravityRange.isNaN)) && (this.gravityCompound == other.gravityCompound || (this.gravityCompound.isNaN && other.gravityCompound.isNaN)) && (this.gravityRangeCompound == other.gravityRangeCompound || (this.gravityRangeCompound.isNaN && other.gravityRangeCompound.isNaN)) && (this.initialEnergyOnIncremental == other.initialEnergyOnIncremental || (this.initialEnergyOnIncremental.isNaN && other.initialEnergyOnIncremental.isNaN)) && this.randomize == other.randomize && this.nodeMath == other.nodeMath;
	}

	@override
	int get hashCode => Object.hash(this.quality, this.nodeRepulsion, this.idealEdgeLength, this.edgeElasticity, this.nestingFactor, this.gravity, this.numIter, this.tile, this.tilingPaddingVertical, this.tilingPaddingHorizontal, this.gravityRange, this.gravityCompound, this.gravityRangeCompound, this.initialEnergyOnIncremental, this.randomize, this.nodeMath);

	static CoseOptions buildMermaid() {
		CoseOptions t143_new = CoseOptions();
		t143_new.quality = 2;
		return t143_new;
	}
}
