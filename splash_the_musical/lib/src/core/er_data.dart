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
			List<String> t8829_l = db.subgraphs[i].nodes;
			int t8830_n = t8829_l.length;
			for (int t8831_i = 0; t8831_i < t8830_n; t8831_i++) {
				String id = t8829_l[t8831_i];
				{
					parents[id] = db.subgraphs[i].id;
				}
			}
		}
		List<FlowNode> nodes = <FlowNode>[];
		for (int i = db.subgraphs.length - 1; i >= 0; i--) {
			ErDbSubgraph subgraph = db.subgraphs[i];
			FlowNode t8832_new = FlowNode();
			t8832_new.id = subgraph.id;
			t8832_new.domId = subgraph.id;
			t8832_new.label = subgraph.title;
			t8832_new.labelType = 2;
			t8832_new.parentId = parents[subgraph.id];
			t8832_new.padding = 8.0;
			t8832_new.cssCompiledStyles = ErData.compiledStyles(db, subgraph.classes);
			t8832_new.cssStyles = subgraph.cssStyles;
			t8832_new.classes = StringJoin.joinCharIEnumerable(32, subgraph.classes);
			t8832_new.shape = "rect";
			t8832_new.dir = subgraph.direction;
			t8832_new.isGroup = true;
			t8832_new.isSubgraph = true;
			nodes.add(t8832_new);
		}
		int colorIndex = 0;
		List<ErDbEntity> t8833_l = db.entities;
		int t8834_n = t8833_l.length;
		for (int t8835_i = 0; t8835_i < t8834_n; t8835_i++) {
			ErDbEntity entity = t8833_l[t8835_i];
			{
				if (db.isSubgraph(entity.name)) {
					continue;
				}
				FlowNode t8836_new = FlowNode();
				t8836_new.id = entity.id;
				t8836_new.domId = entity.id;
				t8836_new.label = (entity.alias.length > 0) ? entity.alias : entity.name;
				t8836_new.labelType = 2;
				t8836_new.parentId = parents[entity.name];
				t8836_new.cssCompiledStyles = ErData.compiledStyles(db, entity.cssClasses.split(String.fromCharCode(32)).cast<String>());
				t8836_new.cssStyles = entity.cssStyles;
				t8836_new.classes = entity.cssClasses;
				t8836_new.shape = "erBox";
				t8836_new.colorIndex = colorIndex++;
				t8836_new.attributes = entity.attributes;
				nodes.add(t8836_new);
			}
		}
		List<FlowEdge> edges = <FlowEdge>[];
		for (int i = 0; i < db.relationships.length; i++) {
			ErDbRelationship relationship = db.relationships[i];
			ErRelationship source = relationship.source;
			FlowEdge t8837_new = FlowEdge();
			t8837_new.id = ErData.edgeId(relationship, i);
			t8837_new.index = i;
			t8837_new.start = relationship.entityA;
			t8837_new.end = relationship.entityB;
			t8837_new.label = source.role;
			t8837_new.labelType = 2;
			t8837_new.arrowTypeStart = ErData.arrow(source.cardinalityA);
			t8837_new.arrowTypeEnd = ErData.arrow(source.cardinalityB);
			t8837_new.curve = "basis";
			t8837_new.classes = "relationshipLine";
			t8837_new.pattern = source.identifying ? "solid" : "dashed";
			edges.add(t8837_new);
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
		List<String> t8838_l = classes;
		int t8839_n = t8838_l.length;
		for (int t8840_i = 0; t8840_i < t8839_n; t8840_i++) {
			String name = t8838_l[t8840_i];
			{
				ErDbClass? definition = null;
				if ((definition = db.class_(name)) != null) {
					List<String> t8842_l = definition!.styles;
					int t8843_n = t8842_l.length;
					for (int t8844_i = 0; t8844_i < t8843_n; t8844_i++) {
						String style = t8842_l[t8844_i];
						{
							styles.add(StringTrim.trimString(style));
						}
					}
					List<String> t8845_l = definition!.textStyles;
					int t8846_n = t8845_l.length;
					for (int t8847_i = 0; t8847_i < t8846_n; t8847_i++) {
						String style = t8845_l[t8847_i];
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
