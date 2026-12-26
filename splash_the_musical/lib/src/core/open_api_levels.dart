// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class OpenApiLevels {
	static const String PathsTitle = "Paths";
	static final List<String?> Locations = OpenApiLevels.buildLocations();

	static List<String?> buildLocations() {
		return <String?>["path", "query", "header", "cookie"];
	}

	static LevelTree build(OpenApiDocument document) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		OpenApiLevelsMapper mapper = OpenApiLevelsMapper(OpenApiSpec(document.root));
		OpenApiLevelsPathNode root = mapper.pathTree(OpenApiSpec.get(document.root, "paths"));
		String? title = null;
		String? version = null;
		String? note = ((title = document.apiTitle) != null) ? (((version = document.apiVersion) != null) ? "${title!} ${version!}" : title!) : null;
		Level t13133_new = Level();
		t13133_new.title = "Paths";
		t13133_new.note = note;
		t13133_new.rows = mapper.pathRows(root);
		LevelTree tree = LevelTree(t13133_new);
		MermaidValue? schemas = null;
		if (((schemas = OpenApiSpec.get(OpenApiSpec.get(document.root, "components"), "schemas")) != null) && (schemas!.kind == 5)) {
			for (final MapEntry(key: name, value: schema) in schemas!.entries.entries) {
				{
					tree.define(name, () => mapper.schemas.named(name, schema));
				}
			}
		}
		return tree;
	}
}
