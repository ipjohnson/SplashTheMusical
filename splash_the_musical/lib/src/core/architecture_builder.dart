// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ArchitectureBuilder {
	final ArchitectureDocument _document = ArchitectureDocument();

	ArchitectureBuilder(String? title) {
		this._document.diagramTitle = title;
	}

	ArchitectureBuilder group(String id, String? icon, String? title, String? parent) {
		if (id == null) {
			throw ArgumentError("ArgumentNullException: id");
		}
		ArchitectureGroup t6651_new = ArchitectureGroup(id);
		t6651_new.icon = icon;
		t6651_new.title = title;
		t6651_new.parent = parent;
		this._document.groups.add(t6651_new);
		return this;
	}

	ArchitectureBuilder service(String id, String? icon, String? title, String? parent) {
		if (id == null) {
			throw ArgumentError("ArgumentNullException: id");
		}
		ArchitectureService t6652_new = ArchitectureService(id);
		t6652_new.icon = icon;
		t6652_new.title = title;
		t6652_new.parent = parent;
		this._document.services.add(t6652_new);
		return this;
	}

	ArchitectureBuilder junction(String id, String? parent) {
		if (id == null) {
			throw ArgumentError("ArgumentNullException: id");
		}
		ArchitectureJunction t6653_new = ArchitectureJunction(id);
		t6653_new.parent = parent;
		this._document.junctions.add(t6653_new);
		return this;
	}

	ArchitectureBuilder edge(String lhsId, int lhsDir, String rhsId, int rhsDir, String? title, bool arrow) {
		if (lhsId == null) {
			throw ArgumentError("ArgumentNullException: lhsId");
		}
		if (rhsId == null) {
			throw ArgumentError("ArgumentNullException: rhsId");
		}
		ArchitectureEdge t6654_new = ArchitectureEdge(lhsId, lhsDir, rhsId, rhsDir);
		t6654_new.title = title;
		t6654_new.rhsInto = arrow;
		this._document.edges.add(t6654_new);
		return this;
	}

	ArchitectureBuilder align(int direction, List<String?> members) {
		if (members == null) {
			throw ArgumentError("ArgumentNullException: members");
		}
		ArchitectureAlignment alignment = ArchitectureAlignment(direction);
		listAddRange(alignment.members, members.cast<String>());
		this._document.alignments.add(alignment);
		return this;
	}

	ArchitectureDocument build() {
		return this._document;
	}
}
