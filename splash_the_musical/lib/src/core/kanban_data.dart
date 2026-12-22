// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class KanbanData {
	late final List<KanbanDataNode> nodes;

	KanbanData(List<KanbanDataNode> nodes) {
		this.nodes = nodes;
	}

	static KanbanData from(KanbanDocument document) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		List<KanbanDataNode> added = <KanbanDataNode>[];
		List<KanbanDataNode> sections = <KanbanDataNode>[];
		int counter = 0;
		List<KanbanNode> t12946_l = document.nodes;
		int t12947_n = t12946_l.length;
		for (int t12948_i = 0; t12948_i < t12947_n; t12948_i++) {
			KanbanNode node = t12946_l[t12948_i];
			{
				if ((added.length > 0) && (added[added.length - 1].level < added[0].level)) {
					throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, "Items without section detected, found section (\"${KanbanData.addedLabel(document.nodes[added.length - 1])}\")", 0, 0));
				}
				String id = FlowchartLabels.sanitizedString(node.id ?? node.description!);
				if (id.length == 0) {
					id = "kbn${counter++}";
				}
				KanbanMetadata? metadata = node.metadata;
				KanbanDataNode? section = ((added.length == 0) || (node.indent == added[0].level)) ? null : sections[sections.length - 1];
				String? icon = null;
				String? classes = null;
				KanbanDataNode data = KanbanDataNode(id, node.indent, FlowchartLabels.sanitizedString(KanbanData.addedLabel(node)));
				data.parentId = (section == null) ? null : section!.id;
				data.icon = ((icon = node.icon) != null) ? FlowchartLabels.sanitizedString(icon!) : ((metadata == null) ? null : metadata!.icon);
				data.cssClasses = ((classes = node.cssClasses) != null) ? FlowchartLabels.sanitizedString(classes!) : null;
				data.assigned = (metadata == null) ? null : metadata!.assigned;
				data.ticket = (metadata == null) ? null : metadata!.ticket;
				data.priority = (metadata == null) ? null : metadata!.priority;
				if (section == null) {
					sections.add(data);
				}
				added.add(data);
			}
		}
		List<KanbanDataNode> nodes = <KanbanDataNode>[];
		List<KanbanDataNode> t12951_l = sections;
		int t12952_n = t12951_l.length;
		for (int t12953_i = 0; t12953_i < t12952_n; t12953_i++) {
			KanbanDataNode section = t12951_l[t12953_i];
			{
				KanbanDataNode t12954_new = section.copy();
				t12954_new.isGroup = true;
				t12954_new.parentId = null;
				nodes.add(t12954_new);
				List<KanbanDataNode> t12955_l = added;
				int t12956_n = t12955_l.length;
				for (int t12957_i = 0; t12957_i < t12956_n; t12957_i++) {
					KanbanDataNode item = t12955_l[t12957_i];
					{
						if (item.parentId == section.id) {
							nodes.add(item);
						}
					}
				}
			}
		}
		return KanbanData(nodes);
	}

	static String addedLabel(KanbanNode node) {
		return ((node.metadata == null) ? null : node.metadata!.label) ?? FlowchartLabels.sanitizedString(node.description ?? node.id!);
	}
}
