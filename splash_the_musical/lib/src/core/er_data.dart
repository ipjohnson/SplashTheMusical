// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ErData {

	static (List<FlowNode>, List<FlowEdge>) get(ErDb db) {
		if (db == null) {
			throw ArgumentError("ArgumentNullException: db");
		}
		Map<String, String> parents = <String, String>{};
		for (int i = db.subgraphs.length - 1; i >= 0; i--) {
			List<String> t8695_l = db.subgraphs[i].nodes;
			int t8696_n = t8695_l.length;
			for (int t8697_i = 0; t8697_i < t8696_n; t8697_i++) {
				String id = t8695_l[t8697_i];
				{
					parents[id] = db.subgraphs[i].id;
				}
			}
		}
		List<FlowNode> nodes = <FlowNode>[];
		for (int i = db.subgraphs.length - 1; i >= 0; i--) {
			ErDbSubgraph subgraph = db.subgraphs[i];
			FlowNode t8698_new = FlowNode();
			t8698_new.id = subgraph.id;
			t8698_new.domId = subgraph.id;
			t8698_new.label = subgraph.title;
			t8698_new.labelType = 2;
			t8698_new.parentId = parents[subgraph.id];
			t8698_new.padding = 8.0;
			t8698_new.cssCompiledStyles = ErData.compiledStyles(db, subgraph.classes);
			t8698_new.cssStyles = subgraph.cssStyles;
			t8698_new.classes = StringJoin.joinCharIEnumerable(32, subgraph.classes);
			t8698_new.shape = "rect";
			t8698_new.dir = subgraph.direction;
			t8698_new.isGroup = true;
			t8698_new.isSubgraph = true;
			nodes.add(t8698_new);
		}
		int colorIndex = 0;
		List<ErDbEntity> t8699_l = db.entities;
		int t8700_n = t8699_l.length;
		for (int t8701_i = 0; t8701_i < t8700_n; t8701_i++) {
			ErDbEntity entity = t8699_l[t8701_i];
			{
				if (db.isSubgraph(entity.name)) {
					continue;
				}
				FlowNode t8702_new = FlowNode();
				t8702_new.id = entity.id;
				t8702_new.domId = entity.id;
				t8702_new.label = (entity.alias.length > 0) ? entity.alias : entity.name;
				t8702_new.labelType = 2;
				t8702_new.parentId = parents[entity.name];
				t8702_new.cssCompiledStyles = ErData.compiledStyles(db, entity.cssClasses.split(String.fromCharCode(32)).cast<String>());
				t8702_new.cssStyles = entity.cssStyles;
				t8702_new.classes = entity.cssClasses;
				t8702_new.shape = "erBox";
				t8702_new.colorIndex = colorIndex++;
				t8702_new.attributes = entity.attributes;
				nodes.add(t8702_new);
			}
		}
		List<FlowEdge> edges = <FlowEdge>[];
		for (int i = 0; i < db.relationships.length; i++) {
			ErDbRelationship relationship = db.relationships[i];
			ErRelationship source = relationship.source;
			FlowEdge t8703_new = FlowEdge();
			t8703_new.id = ErData.edgeId(relationship, i);
			t8703_new.index = i;
			t8703_new.start = relationship.entityA;
			t8703_new.end = relationship.entityB;
			t8703_new.label = source.role;
			t8703_new.labelType = 2;
			t8703_new.arrowTypeStart = ErData.arrow(source.cardinalityA);
			t8703_new.arrowTypeEnd = ErData.arrow(source.cardinalityB);
			t8703_new.curve = "basis";
			t8703_new.classes = "relationshipLine";
			t8703_new.pattern = source.identifying ? "solid" : "dashed";
			edges.add(t8703_new);
		}
		return (nodes, edges);
	}

	static String edgeId(ErDbRelationship relationship, int index) {
		return "id_${relationship.entityA}_${relationship.entityB}_${index.toString()}";
	}

	static String arrow(int cardinality) {
		return (cardinality == 0) ? "only_one" : ((cardinality == 1) ? "zero_or_one" : ((cardinality == 2) ? "one_or_more" : ((cardinality == 3) ? "zero_or_more" : "md_parent")));
	}

	static List<String> compiledStyles(ErDb db, List<String> classes) {
		List<String> styles = <String>[];
		List<String> t8704_l = classes;
		int t8705_n = t8704_l.length;
		for (int t8706_i = 0; t8706_i < t8705_n; t8706_i++) {
			String name = t8704_l[t8706_i];
			{
				ErDbClass? definition = null;
				if ((definition = db.class_(name)) != null) {
					List<String> t8708_l = definition!.styles;
					int t8709_n = t8708_l.length;
					for (int t8710_i = 0; t8710_i < t8709_n; t8710_i++) {
						String style = t8708_l[t8710_i];
						{
							styles.add(StringTrim.trimString(style));
						}
					}
					List<String> t8711_l = definition!.textStyles;
					int t8712_n = t8711_l.length;
					for (int t8713_i = 0; t8713_i < t8712_n; t8713_i++) {
						String style = t8711_l[t8713_i];
						{
							styles.add(StringTrim.trimString(style));
						}
					}
				}
			}
		}
		return styles;
	}
}
