// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class OpenApiSchemas {
	late OpenApiSpec spec;
	late Set<String> names;
	static const String RequiredFilter = "required";
	static const String AllFilter = "all";
	static const String RequestFilter = "request";
	static const String ResponseFilter = "response";
	static const String Discriminator = "discriminator";
	static final List<String?> Combiners = OpenApiSchemas.buildCombiners();
	static final List<String?> Words = OpenApiSchemas.buildWords();

	OpenApiSchemas(OpenApiSpec spec, Set<String> names) {
		this.spec = spec;
		this.names = names;
	}

	static List<String?> buildCombiners() {
		return <String?>["allOf", "oneOf", "anyOf"];
	}

	static List<String?> buildWords() {
		return <String?>["and", "or", "and/or"];
	}

	Level named(String name, MermaidValue schema) {
		return this.level(name, null, schema);
	}

	Level inline(String title, String? crumb, MermaidValue? schema) {
		return this.level(title, crumb, schema);
	}

	Level level(String title, String? crumb, MermaidValue? schema) {
		MermaidValue? resolved = this.spec.deref(schema);
		OpenApiSchemasParts parts = OpenApiSchemasParts();
		this.collect(resolved, title, parts, 0);
		List<LevelRow> rows = <LevelRow>[];
		listAddRange(rows, parts.members);
		Set<LevelRow> fields = <LevelRow>{};
		String? discriminator = OpenApiSpec.text(OpenApiSpec.get(parts.discriminator, "propertyName"));
		MermaidValue? items = null;
		if ((items = parts.items) != null) {
			rows.add(this.fieldRow(title, "items", items!, false, false));
		}
		List<OpenApiSchemasField> t13272_l = parts.fields;
		int t13273_n = t13272_l.length;
		for (int t13274_i = 0; t13274_i < t13273_n; t13274_i++) {
			OpenApiSchemasField field = t13272_l[t13274_i];
			{
				LevelRow row = this.fieldRow(title, field.name, field.schema, parts.required_.contains(field.name), field.name == discriminator);
				rows.add(row);
				fields.add(row);
			}
		}
		MermaidValue? additional = null;
		if ((additional = parts.additional) != null) {
			LevelRow row = this.fieldRow(title, "additionalProperties", additional!, false, false);
			rows.add(row);
			fields.add(row);
		}
		MermaidValue? primitive = null;
		String? type = null;
		if ((((rows.length == 0) && (((primitive = resolved) != null) && (primitive!.kind == 5))) && (primitive!.getItem("properties") == null)) && ((((type = OpenApiSchemas.typeName(primitive!)) != null) && (type! != "object")) || (primitive!.getItem("enum") != null))) {
			listAddRange(rows, this.valueRows(primitive!));
		}
		Level t13278_new = Level();
		t13278_new.title = title;
		t13278_new.crumb = crumb;
		t13278_new.note = OpenApiSpec.firstLine(OpenApiSpec.get(resolved, "description"));
		t13278_new.rows = rows;
		t13278_new.filters = (fields.length > 0) ? OpenApiSchemas.filters(fields) : (<LevelFilter>[]);
		t13278_new.defaultFilter = (fields.length > 0) ? 1 : 0;
		return t13278_new;
	}

	static List<LevelFilter> filters(Set<LevelRow> fields) {
		return <LevelFilter>[LevelFilter("required", (LevelRow row) => (!fields.contains(row)) || ((row.flags & 1) != 0)), LevelFilter("all", (LevelRow _) => true), LevelFilter("request", (LevelRow row) => (!fields.contains(row)) || ((row.flags & 2) == 0)), LevelFilter("response", (LevelRow row) => (!fields.contains(row)) || ((row.flags & 4) == 0))];
	}

	void collect(MermaidValue? schema, String title, OpenApiSchemasParts parts, int depth) {
		MermaidValue? resolved = this.spec.deref(schema);
		if ((!((resolved != null) && (resolved!.kind == 5))) || (depth > 32)) {
			return;
		}
		if ((OpenApiSchemas.typeName(resolved!) == "array") && (resolved!.getItem("properties") == null)) {
			MermaidValue? items = resolved!.getItem("items");
			if ((this.schemaOf(items) == null) && this.isStructuredMermaidValue(items)) {
				this.collect(items, title, parts, depth + 1);
			} else {
				parts.items = items ?? MermaidValue.null_;
			}
			return;
		}
		MermaidValue? discriminator = null;
		if (((discriminator = resolved!.getItem("discriminator")) != null) && (discriminator!.kind == 5)) {
			parts.discriminator = parts.discriminator ?? discriminator!;
		}
		for (int c = 0; c < OpenApiSchemas.Combiners.length; c++) {
			MermaidValue? members = null;
			if (!(((members = resolved!.getItem(OpenApiSchemas.Combiners[c]!)) != null) && (members!.kind == 4))) {
				continue;
			}
			for (int i = 0; i < members!.items.length; i++) {
				MermaidValue member = members!.items[i];
				if ((c == 0) && (OpenApiSpec.refOf(member) == null)) {
					this.collect(member, title, parts, depth + 1);
				} else {
					parts.members.add(this.memberRow(title, OpenApiSchemas.Words[c]!, i, member, parts.discriminator));
				}
			}
		}
		MermaidValue? required_ = null;
		if (((required_ = resolved!.getItem("required")) != null) && (required_!.kind == 4)) {
			List<MermaidValue> t13286_l = required_!.items;
			int t13287_n = t13286_l.length;
			for (int t13288_i = 0; t13288_i < t13287_n; t13288_i++) {
				MermaidValue name = t13286_l[t13288_i];
				{
					String? text = null;
					if ((text = OpenApiSpec.text(name)) != null) {
						parts.required_.add(text!);
					}
				}
			}
		}
		MermaidValue? properties = null;
		if (((properties = resolved!.getItem("properties")) != null) && (properties!.kind == 5)) {
			for (final MapEntry(key: name, value: property) in properties!.entries.entries) {
				{
					int at = parts.fields.indexWhere((OpenApiSchemasField f) => f.name == name);
					if (at >= 0) {
						parts.fields[at] = OpenApiSchemasField(name, property);
					} else {
						parts.fields.add(OpenApiSchemasField(name, property));
					}
				}
			}
		}
		MermaidValue? additional = null;
		if (((additional = resolved!.getItem("additionalProperties")) != null) && (additional!.kind == 5)) {
			parts.additional = additional!;
		}
	}

	LevelRow memberRow(String title, String word, int index, MermaidValue member, MermaidValue? discriminator) {
		String? named = this.schemaOf(member);
		String? type = this.typeOfMermaidValue(member);
		String key = named ?? "${word} ${index + 1}";
		List<LevelMark> badges = <LevelMark>[];
		String? property = null;
		if ((named != null) && ((property = OpenApiSpec.text(OpenApiSpec.get(discriminator, "propertyName"))) != null)) {
			badges.add(LevelMark.ofStringLevelTone("${property!}: ${OpenApiSchemas.selectingValue(discriminator!, named!)}", 4));
		}
		LevelRow t13296_new = LevelRow();
		t13296_new.name = word;
		t13296_new.key = key;
		t13296_new.badges = badges;
		t13296_new.type = type;
		t13296_new.preview = (named == null) ? OpenApiSpec.firstLine(OpenApiSpec.get(this.spec.deref(member), "description")) : null;
		t13296_new.reference = named;
		t13296_new.child = ((named == null) && this.isStructuredMermaidValue(member)) ? (() => this.inline(type ?? word, key, member)) : null;
		return t13296_new;
	}

	static String selectingValue(MermaidValue discriminator, String named) {
		List<String> values = <String>[];
		MermaidValue? mapping = null;
		if (((mapping = discriminator.getItem("mapping")) != null) && (mapping!.kind == 5)) {
			for (final MapEntry(key: value, value: target) in mapping!.entries.entries) {
				{
					String? reference = null;
					if (((reference = OpenApiSpec.text(target)) != null) && ((reference! == named) || (reference! == "#/components/schemas/${named}"))) {
						values.add(value);
					}
				}
			}
		}
		return (values.length > 0) ? StringJoin.joinStringIEnumerable(", ", values) : named;
	}

	LevelRow fieldRow(String title, String name, MermaidValue property, bool required_, bool discriminator) {
		List<bool> nullable = List<bool>.filled(1, false);
		MermaidValue? core = this.core(property, nullable);
		String? named = this.schemaOf(core);
		MermaidValue? resolved = this.spec.deref(core);
		int flags = OpenApiSchemas.flags(property) | OpenApiSchemas.flags(this.spec.deref(property));
		if (required_) {
			flags |= 1;
		}
		if (nullable[0]) {
			flags |= 8;
		}
		String? type = this.typeOfMermaidValue(core);
		String? format = null;
		if ((((named == null) && ((resolved != null) && (resolved!.kind == 5))) && (((format = OpenApiSpec.text(resolved!.getItem("format"))) != null) && (format!.length > 0))) && (type != null)) {
			type = "${type!} <${format!}>";
		}
		LevelRow t13304_new = LevelRow();
		t13304_new.name = name;
		t13304_new.chips = this.values(resolved);
		t13304_new.badges = discriminator ? (<LevelMark>[LevelMark.ofStringLevelTone("discriminator", 4)]) : (<LevelMark>[]);
		t13304_new.type = type;
		t13304_new.preview = OpenApiSpec.firstLine(OpenApiSpec.get(property, "description")) ?? ((named == null) ? OpenApiSpec.firstLine(OpenApiSpec.get(resolved, "description")) : null);
		t13304_new.flags = flags;
		t13304_new.reference = named;
		t13304_new.child = ((named == null) && this.isStructuredMermaidValue(core)) ? (() => this.inline("${title}.${name}", name, core)) : null;
		return t13304_new;
	}

	static int flags(MermaidValue? schema) {
		int flags = 0;
		MermaidValue? t13305_p;
		if ((((t13305_p = OpenApiSpec.get(schema, "readOnly")) != null) && (t13305_p!.kind == 1)) && (t13305_p!.boolean_ == true)) {
			flags |= 2;
		}
		MermaidValue? t13308_p;
		if ((((t13308_p = OpenApiSpec.get(schema, "writeOnly")) != null) && (t13308_p!.kind == 1)) && (t13308_p!.boolean_ == true)) {
			flags |= 4;
		}
		MermaidValue? t13311_p;
		if ((((t13311_p = OpenApiSpec.get(schema, "deprecated")) != null) && (t13311_p!.kind == 1)) && (t13311_p!.boolean_ == true)) {
			flags |= 16;
		}
		return flags;
	}

	MermaidValue? core(MermaidValue? schema, List<bool> nullable) {
		nullable[0] = false;
		for (int hop = 0; hop < 32; hop++) {
			MermaidValue? t13314_p;
			if ((!(((t13314_p = schema) != null) && (t13314_p!.kind == 5))) || (OpenApiSpec.refOf(schema!) != null)) {
				return schema;
			}
			MermaidValue? t13316_p;
			if (((((t13316_p = schema!.getItem("nullable")) != null) && (t13316_p!.kind == 1)) && (t13316_p!.boolean_ == true)) || OpenApiSchemas.isNullIn(schema!.getItem("type"))) {
				nullable[0] = true;
			}
			MermaidValue? next = null;
			if (schema!.getItem("properties") == null) {
				for (int c = 0; (c < OpenApiSchemas.Combiners.length) && (next == null); c++) {
					MermaidValue? parts = null;
					if (!(((parts = schema!.getItem(OpenApiSchemas.Combiners[c]!)) != null) && (parts!.kind == 4))) {
						continue;
					}
					if (parts!.items.length == 1) {
						next = parts!.items[0];
					} else if (((c > 0) && (parts!.items.length == 2)) && (this.isNull(parts!.items[0]) || this.isNull(parts!.items[1]))) {
						nullable[0] = true;
						next = this.isNull(parts!.items[0]) ? parts!.items[1] : parts!.items[0];
					}
				}
			}
			if (next == null) {
				return schema!;
			}
			schema = next!;
		}
		return schema;
	}

	bool isNull(MermaidValue schema) {
		MermaidValue? resolved = null;
		MermaidValue? type = null;
		return ((((resolved = this.spec.deref(schema)) != null) && (resolved!.kind == 5)) && ((type = resolved!.getItem("type")) != null)) && ((OpenApiSpec.text(type!) == "null") || (((type!.kind == 4) && (type!.items.length == 1)) && (OpenApiSpec.text(type!.items[0]) == "null")));
	}

	static bool isNullIn(MermaidValue? type) {
		if ((!((type != null) && (type!.kind == 4))) || (type!.items.length < 2)) {
			return false;
		}
		List<MermaidValue> t13325_l = type!.items;
		int t13326_n = t13325_l.length;
		for (int t13327_i = 0; t13327_i < t13326_n; t13327_i++) {
			MermaidValue item = t13325_l[t13327_i];
			{
				if (OpenApiSpec.text(item) == "null") {
					return true;
				}
			}
		}
		return false;
	}

	List<LevelMark> values(MermaidValue? schema) {
		List<LevelMark> chips = <LevelMark>[];
		if (!((schema != null) && (schema!.kind == 5))) {
			return chips;
		}
		MermaidValue? values = null;
		if (((values = schema!.getItem("enum")) != null) && (values!.kind == 4)) {
			List<MermaidValue> t13331_l = values!.items;
			int t13332_n = t13331_l.length;
			for (int t13333_i = 0; t13333_i < t13332_n; t13333_i++) {
				MermaidValue value = t13331_l[t13333_i];
				{
					chips.add(LevelMark.ofStringLevelTone(OpenApiSchemas.valueText(value), 0));
				}
			}
		} else {
			MermaidValue? constant = null;
			if ((constant = schema!.getItem("const")) != null) {
				chips.add(LevelMark.ofStringLevelTone(OpenApiSchemas.valueText(constant!), 0));
			} else if ((OpenApiSchemas.typeName(schema!) == "array") && (this.schemaOf(schema!) == null)) {
				return this.values(this.spec.deref(schema!.getItem("items")));
			}
		}
		return chips;
	}

	static String valueText(MermaidValue value) {
		return (value.kind == 0) ? "null" : (OpenApiSpec.text(value) ?? "\u2026");
	}

	List<LevelRow> valueRows(MermaidValue schema) {
		List<LevelRow> rows = <LevelRow>[];
		List<LevelMark> values = this.values(schema);
		if (values.length > 0) {
			Set<String> seen = <String>{};
			List<LevelMark> t13335_l = values;
			int t13336_n = t13335_l.length;
			for (int t13337_i = 0; t13337_i < t13336_n; t13337_i++) {
				LevelMark value = t13335_l[t13337_i];
				{
					if (seen.add(value.text)) {
						LevelRow t13338_new = LevelRow();
						t13338_new.name = value.text;
						rows.add(t13338_new);
					}
				}
			}
			return rows;
		}
		String? type = this.typeOfMermaidValue(schema);
		String? format = null;
		if (((format = OpenApiSpec.text(schema.getItem("format"))) != null) && (format!.length > 0)) {
			type = "${type ?? ""} <${format!}>";
		}
		LevelRow t13341_new = LevelRow();
		t13341_new.name = "value";
		t13341_new.type = type;
		rows.add(t13341_new);
		return rows;
	}

	String? schemaOf(MermaidValue? schema) {
		String? name = OpenApiSpec.schemaName(schema);
		if ((name == null) && (OpenApiSpec.text(OpenApiSpec.get(schema, "type")) == "array")) {
			name = OpenApiSpec.schemaName(OpenApiSpec.get(schema, "items"));
		}
		return ((name != null) && this.names.contains(name!)) ? name! : null;
	}

	bool isStructuredMermaidValue(MermaidValue? schema) {
		return this.isStructuredMermaidValueInt(schema, 0);
	}

	bool isStructuredMermaidValueInt(MermaidValue? schema, int depth) {
		MermaidValue? resolved = this.spec.deref(schema);
		if ((!((resolved != null) && (resolved!.kind == 5))) || (depth > 32)) {
			return false;
		}
		if ((((resolved!.getItem("properties") != null) || (resolved!.getItem("allOf") != null)) || (resolved!.getItem("oneOf") != null)) || (resolved!.getItem("anyOf") != null)) {
			return true;
		}
		String? t13343_s;
		return ((t13343_s = OpenApiSchemas.typeName(resolved!)) == "object") ? true : ((t13343_s == "array") ? this.isStructuredMermaidValueInt(resolved!.getItem("items"), depth + 1) : false);
	}

	String? typeOfMermaidValue(MermaidValue? schema) {
		return this.typeOfMermaidValueInt(schema, 0);
	}

	String? typeOfMermaidValueInt(MermaidValue? schema, int depth) {
		if ((schema == null) || (depth > 32)) {
			return null;
		}
		String? reference = null;
		if ((reference = OpenApiSpec.refOf(schema!)) != null) {
			return OpenApiSpec.schemaName(schema!) ?? OpenApiSchemas.lastToken(reference!);
		}
		if (schema!.kind != 5) {
			return null;
		}
		String? type = OpenApiSchemas.typeName(schema!);
		if (type == "array") {
			return "${this.typeOfMermaidValueInt(this.core(schema!.getItem("items"), List<bool>.filled(1, false)), depth + 1) ?? "any"}[]";
		}
		if (type != null) {
			return type!;
		}
		List<String?> t13345_a = OpenApiSchemas.Combiners;
		int t13346_o = 0;
		int t13347_n = OpenApiSchemas.Combiners.length;
		for (int t13348_i = 0; t13348_i < t13347_n; t13348_i++) {
			String combiner = t13345_a[t13346_o + t13348_i]!;
			{
				MermaidValue? parts = null;
				if (((parts = schema!.getItem(combiner)) != null) && (parts!.kind == 4)) {
					return (parts!.items.length == 1) ? this.typeOfMermaidValueInt(parts!.items[0], depth + 1) : combiner;
				}
			}
		}
		return (schema!.getItem("properties") != null) ? "object" : null;
	}

	static String? typeName(MermaidValue schema) {
		MermaidValue? type = schema.getItem("type");
		if ((type != null) && (type!.kind == 4)) {
			List<MermaidValue> t13352_l = type!.items;
			int t13353_n = t13352_l.length;
			for (int t13354_i = 0; t13354_i < t13353_n; t13354_i++) {
				MermaidValue item = t13352_l[t13354_i];
				{
					String? name = null;
					if (((name = OpenApiSpec.text(item)) != null) && (name! != "null")) {
						return name!;
					}
				}
			}
			return null;
		}
		return OpenApiSpec.text(type);
	}

	static String lastToken(String reference) {
		int slash = reference.lastIndexOf(String.fromCharCode(47));
		return ((slash >= 0) && (slash < (reference.length - 1))) ? reference.substring(slash + 1, reference.length) : reference;
	}
}
