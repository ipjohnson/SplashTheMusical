// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class OpenApiReaderChecker {
	late DiagramParseContext context;
	late YamlSpans spans;
	late final OpenApiSpec _spec;

	OpenApiReaderChecker(DiagramParseContext context, YamlSpans spans, MermaidValue root) {
		this.context = context;
		this.spans = spans;
		this._spec = OpenApiSpec(root);
	}

	void error(String message, YamlSpan place) {
		this.context.addErrorStringIntIntInt(message, math.max(place.line, 1), math.max(place.column, 1), math.max(place.length, 1));
	}

	String? version(MermaidValue root) {
		MermaidValue? value = root.getItem("openapi");
		YamlSpan place = this.valuePlace(root, "openapi");
		if (value == null) {
			this.error("An OpenAPI spec names its version with the key openapi, such as openapi: 3.1.0.", this.spans.root);
			return null;
		}
		String? version = (value!.kind == 2) ? JsNumber.toString_(value!.number) : OpenApiSpec.text(value!);
		if ((((version == "3") || (version == "3.0")) || (version == "3.1")) || ((version != null) && (version!.startsWith("3.0.") || version!.startsWith("3.1.")))) {
			return (version! == "3") ? "3.0" : version!;
		}
		this.error("STM reads OpenAPI 3.0 and 3.1, and this spec is openapi ${version ?? "of no version"}.", place);
		return null;
	}

	void paths(MermaidValue root) {
		MermaidValue? paths = root.getItem("paths");
		if ((paths == null) || (paths!.kind == 0)) {
			return;
		}
		if (paths!.kind != 5) {
			this.error("The paths of an OpenAPI spec are a mapping of each path to its operations.", this.valuePlace(root, "paths"));
			return;
		}
		int index = 0;
		for (final MapEntry(key: path, value: item) in paths!.entries.entries) {
			{
				this.context.checkpoint.check(0, 0);
				if (!path.startsWith(String.fromCharCode(47))) {
					this.error("A path of an OpenAPI spec starts with /, and '${path}' does not.", this.spans.key(paths!, index));
				} else if (item.kind != 5) {
					this.error("The path '${path}' is a mapping of its operations, such as get and post.", this.spans.value(paths!, index));
				} else {
					this.operations(path, item);
				}
				index++;
			}
		}
	}

	void operations(String path, MermaidValue item) {
		int index = 0;
		for (final MapEntry(key: key, value: operation) in item.entries.entries) {
			{
				if ((ArrayIndexOf.indexOfStringArrayString(OpenApiReader.Methods, key) >= 0) && (operation.kind != 5)) {
					this.error("The operation ${InvariantCase.toUpperInvariantString(key)} ${path} is a mapping, such as of its summary and responses.", this.spans.value(item, index));
				}
				index++;
			}
		}
	}

	void references(MermaidValue value, int depth) {
		if (depth > this.context.limits.maxRecursionDepth) {
			return;
		}
		if (value.kind == 4) {
			List<MermaidValue> t13266_l = value.items;
			int t13267_n = t13266_l.length;
			for (int t13268_i = 0; t13268_i < t13267_n; t13268_i++) {
				MermaidValue item = t13266_l[t13268_i];
				{
					this.references(item, depth + 1);
				}
			}
			return;
		}
		if (value.kind != 5) {
			return;
		}
		this.context.checkpoint.check(0, 0);
		int index = 0;
		for (final MapEntry(key: key, value: entry) in value.entries.entries) {
			{
				if ((key == "\$ref") && (entry.kind == 3)) {
					this.reference(entry.string, this.spans.value(value, index));
				} else if (!(((((key == "example") || (key == "examples")) || (key == "default")) || (key == "enum")) || (key == "const"))) {
					this.references(entry, depth + 1);
				}
				index++;
			}
		}
	}

	void reference(String reference, YamlSpan place) {
		int hash = reference.indexOf(String.fromCharCode(35));
		if (hash != 0) {
			String file = (hash < 0) ? reference : reference.substring(0, hash);
			this.error("The \$ref '${reference}' refers to the file '${file}', and STM resolves a \$ref only within the spec.", place);
			return;
		}
		MermaidValue? target = this._spec.resolve(reference);
		if (target == null) {
			this.error("The \$ref '${reference}' points to nothing in the spec.", place);
		} else if (this._spec.deref(target!) == null) {
			this.error("The \$ref '${reference}' starts a chain of \$ref that does not end.", place);
		}
	}

	YamlSpan valuePlace(MermaidValue mapping, String key) {
		int index = 0;
		for (final MapEntry(key: entry) in mapping.entries.entries) {
			{
				if (entry == key) {
					return this.spans.value(mapping, index);
				}
				index++;
			}
		}
		return this.spans.root;
	}
}
