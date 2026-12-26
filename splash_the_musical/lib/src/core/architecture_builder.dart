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
		ArchitectureGroup t6703_new = ArchitectureGroup(id);
		t6703_new.icon = icon;
		t6703_new.title = title;
		t6703_new.parent = parent;
		this._document.groups.add(t6703_new);
		return this;
	}

	ArchitectureBuilder service(String id, String? icon, String? title, String? parent) {
		if (id == null) {
			throw ArgumentError("ArgumentNullException: id");
		}
		ArchitectureService t6704_new = ArchitectureService(id);
		t6704_new.icon = icon;
		t6704_new.title = title;
		t6704_new.parent = parent;
		this._document.services.add(t6704_new);
		return this;
	}

	ArchitectureBuilder junction(String id, String? parent) {
		if (id == null) {
			throw ArgumentError("ArgumentNullException: id");
		}
		ArchitectureJunction t6705_new = ArchitectureJunction(id);
		t6705_new.parent = parent;
		this._document.junctions.add(t6705_new);
		return this;
	}

	ArchitectureBuilder edge(String lhsId, int lhsDir, String rhsId, int rhsDir, String? title, bool arrow) {
		if (lhsId == null) {
			throw ArgumentError("ArgumentNullException: lhsId");
		}
		if (rhsId == null) {
			throw ArgumentError("ArgumentNullException: rhsId");
		}
		ArchitectureEdge t6706_new = ArchitectureEdge(lhsId, lhsDir, rhsId, rhsDir);
		t6706_new.title = title;
		t6706_new.rhsInto = arrow;
		this._document.edges.add(t6706_new);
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
