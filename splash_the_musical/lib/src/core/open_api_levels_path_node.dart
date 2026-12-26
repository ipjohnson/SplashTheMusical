// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class OpenApiLevelsPathNode {
	late final String segment;
	late final String path;
	final List<OpenApiLevelsPathNode> children = <OpenApiLevelsPathNode>[];
	final List<OpenApiLevelsOperation> operations = <OpenApiLevelsOperation>[];
	MermaidValue? item = null;
	int total = 0;

	OpenApiLevelsPathNode(String segment, String path) {
		this.segment = segment;
		this.path = path;
	}

	OpenApiLevelsPathNode child(String segment) {
		List<OpenApiLevelsPathNode> t13232_l = this.children;
		int t13233_n = t13232_l.length;
		for (int t13234_i = 0; t13234_i < t13233_n; t13234_i++) {
			OpenApiLevelsPathNode child = t13232_l[t13234_i];
			{
				if (child.segment == segment) {
					return child;
				}
			}
		}
		OpenApiLevelsPathNode made = OpenApiLevelsPathNode(segment, (this.path.length > 1) ? "${this.path}/${segment}" : "/${segment}");
		this.children.add(made);
		return made;
	}

	int count() {
		int total = this.operations.length;
		List<OpenApiLevelsPathNode> t13235_l = this.children;
		int t13236_n = t13235_l.length;
		for (int t13237_i = 0; t13237_i < t13236_n; t13237_i++) {
			OpenApiLevelsPathNode child = t13235_l[t13237_i];
			{
				total += child.count();
			}
		}
		this.total = total;
		return total;
	}
}
