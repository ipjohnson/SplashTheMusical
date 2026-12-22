// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ErDbRelationship {
	late ErRelationship source;
	late String entityA;
	late String entityB;
	bool aIsSubgraph = false;
	bool bIsSubgraph = false;

	ErDbRelationship(ErRelationship Source, String EntityA, String EntityB, bool AIsSubgraph, bool BIsSubgraph) {
		this.source = Source;
		this.entityA = EntityA;
		this.entityB = EntityB;
		this.aIsSubgraph = AIsSubgraph;
		this.bIsSubgraph = BIsSubgraph;
	}

	ErDbRelationship._copy(ErDbRelationship other) {
		this.source = other.source;
		this.entityA = other.entityA;
		this.entityB = other.entityB;
		this.aIsSubgraph = other.aIsSubgraph;
		this.bIsSubgraph = other.bIsSubgraph;
	}

	ErDbRelationship copy() {
		return ErDbRelationship._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ErDbRelationship && this.source == other.source && this.entityA == other.entityA && this.entityB == other.entityB && this.aIsSubgraph == other.aIsSubgraph && this.bIsSubgraph == other.bIsSubgraph;
	}

	@override
	int get hashCode => Object.hash(this.source, this.entityA, this.entityB, this.aIsSubgraph, this.bIsSubgraph);
}
