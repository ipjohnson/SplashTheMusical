// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class OpenApiLevelsMapper {
	late OpenApiSpec spec;
	late final OpenApiSchemas schemas;

	OpenApiLevelsMapper(OpenApiSpec spec) {
		this.spec = spec;
		this.schemas = OpenApiSchemas(spec, OpenApiLevelsMapper.schemaNames(spec.root));
	}

	static Set<String> schemaNames(MermaidValue root) {
		Set<String> names = <String>{};
		MermaidValue? schemas = null;
		if (((schemas = OpenApiSpec.get(OpenApiSpec.get(root, "components"), "schemas")) != null) && (schemas!.kind == 5)) {
			for (final MapEntry(key: name) in schemas!.entries.entries) {
				{
					names.add(name);
				}
			}
		}
		return names;
	}

	OpenApiLevelsPathNode pathTree(MermaidValue? paths) {
		OpenApiLevelsPathNode root = OpenApiLevelsPathNode("", "/");
		if (!((paths != null) && (paths!.kind == 5))) {
			return root;
		}
		for (final MapEntry(key: path, value: value) in paths!.entries.entries) {
			{
				MermaidValue? item = null;
				if (!(((item = this.spec.deref(value)) != null) && (item!.kind == 5))) {
					continue;
				}
				OpenApiLevelsPathNode node = root;
				int at = 0;
				while (at < path.length) {
					int end = path.indexOf(String.fromCharCode(47), at);
					if (end < 0) {
						end = path.length;
					}
					if (end > at) {
						node = node.child(path.substring(at, end));
					}
					at = end + 1;
				}
				node.item = item!;
				for (final MapEntry(key: key, value: operation) in item!.entries.entries) {
					{
						if ((ArrayIndexOf.indexOfStringArrayString(OpenApiReader.Methods, key) >= 0) && (operation.kind == 5)) {
							node.operations.add(OpenApiLevelsOperation(InvariantCase.toUpperInvariantString(key), path, item!, operation));
						}
					}
				}
			}
		}
		root.count();
		return root;
	}

	List<LevelRow> pathRows(OpenApiLevelsPathNode node) {
		List<LevelRow> rows = <LevelRow>[];
		List<OpenApiLevelsPathNode> t13145_l = node.children;
		int t13146_n = t13145_l.length;
		for (int t13147_i = 0; t13147_i < t13146_n; t13147_i++) {
			OpenApiLevelsPathNode child = t13145_l[t13147_i];
			{
				rows.add(this.pathRow(child));
			}
		}
		List<OpenApiLevelsOperation> t13148_l = node.operations;
		int t13149_n = t13148_l.length;
		for (int t13150_i = 0; t13150_i < t13149_n; t13150_i++) {
			OpenApiLevelsOperation operation = t13148_l[t13150_i];
			{
				rows.add(this.operationRow(operation));
			}
		}
		return rows;
	}

	LevelRow pathRow(OpenApiLevelsPathNode first) {
		StringBuffer joined = StringBuffer(first.segment ?? "");
		OpenApiLevelsPathNode end = first;
		while ((end.operations.length == 0) && (end.children.length == 1)) {
			end = end.children[0];
			((joined..writeCharCode(47))..write(end.segment ?? ""));
		}
		String key = "/${joined.toString()}";
		String name = first.segment.startsWith(String.fromCharCode(123)) ? joined.toString() : key;
		List<LevelMark> chips = <LevelMark>[];
		List<OpenApiLevelsOperation> t13151_l = end.operations;
		int t13152_n = t13151_l.length;
		for (int t13153_i = 0; t13153_i < t13152_n; t13153_i++) {
			OpenApiLevelsOperation operation = t13151_l[t13153_i];
			{
				LevelMark mark = LevelMark.ofStringLevelTone(operation.method, LevelTones.ofMethod(operation.method));
				if (!(ListMembers.findIndex<LevelMark>(chips, (LevelMark t13154_e) => t13154_e == mark) >= 0)) {
					chips.add(mark);
				}
			}
		}
		LevelRow t13155_new = LevelRow();
		t13155_new.name = name;
		t13155_new.key = key;
		t13155_new.continues = true;
		t13155_new.pills = OpenApiLevelsMapper.parameters(name);
		t13155_new.chips = chips;
		t13155_new.preview = OpenApiLevelsMapper.counts(end.operations.length, end.total - end.operations.length);
		t13155_new.child = () {
			Level t13156_new = Level();
			t13156_new.title = end.path;
			t13156_new.crumb = name;
			t13156_new.note = OpenApiSpec.firstLine(OpenApiSpec.get(end.item, "summary")) ?? OpenApiSpec.firstLine(OpenApiSpec.get(end.item, "description"));
			t13156_new.rows = this.pathRows(end);
			return t13156_new;
		};
		return t13155_new;
	}

	static List<String> parameters(String path) {
		List<String> pills = <String>[];
		int at = 0;
		while (at < path.length) {
			int open = path.indexOf(String.fromCharCode(123), at);
			int close = (open < 0) ? (-1) : path.indexOf(String.fromCharCode(125), open);
			if (close < 0) {
				break;
			}
			String pill = path.substring(open, close + 1);
			if (!pills.contains(pill)) {
				pills.add(pill);
			}
			at = close + 1;
		}
		return pills;
	}

	static String? counts(int own, int below) {
		if ((own == 0) && (below == 0)) {
			return null;
		}
		StringBuffer text = StringBuffer();
		if (own > 0) {
			((text..write(own))..write(((own == 1) ? " operation" : " operations") ?? ""));
		}
		if (below > 0) {
			((((text..write(((own > 0) ? " \u00b7 " : "") ?? "")))..write(below))..write(" below" ?? ""));
		}
		return text.toString();
	}

	LevelRow operationRow(OpenApiLevelsOperation operation) {
		List<OpenApiLevelsResponse> responses = this.responses(operation.value);
		OpenApiLevelsResponse? main = OpenApiLevelsMapper.mainResponse(responses);
		OpenApiLevelsResponse? response = null;
		OpenApiLevelsResponse? typed = null;
		LevelRow t13157_new = LevelRow();
		t13157_new.name = operation.method;
		t13157_new.chips = <LevelMark>[LevelMark.ofStringLevelTone(operation.method, LevelTones.ofMethod(operation.method))];
		t13157_new.badges = ((response = main) != null) ? (<LevelMark>[LevelMark.ofStringLevelTone(response!.code, LevelTones.ofStatus(response!.code))]) : (<LevelMark>[]);
		t13157_new.type = ((typed = main) != null) ? this.schemas.typeOfMermaidValue(OpenApiLevelsMapper.firstSchema(typed!.value)) : null;
		t13157_new.preview = OpenApiLevelsMapper.summary(operation.value);
		t13157_new.flags = OpenApiLevelsMapper.deprecated(operation.value);
		t13157_new.child = () => this.operationLevel(operation);
		return t13157_new;
	}

	static String? summary(MermaidValue operation) {
		return OpenApiSpec.firstLine(OpenApiSpec.get(operation, "summary")) ?? (OpenApiSpec.firstLine(OpenApiSpec.get(operation, "operationId")) ?? OpenApiSpec.firstLine(OpenApiSpec.get(operation, "description")));
	}

	static int deprecated(MermaidValue? value) {
		MermaidValue? t13158_p;
		return ((((t13158_p = OpenApiSpec.get(value, "deprecated")) != null) && (t13158_p!.kind == 1)) && (t13158_p!.boolean_ == true)) ? 16 : 0;
	}

	Level operationLevel(OpenApiLevelsOperation operation) {
		List<LevelRow> rows = <LevelRow>[];
		List<MermaidValue> parameters = this.parametersOf(operation);
		if (parameters.length > 0) {
			rows.add(this.parametersRow(parameters));
		}
		MermaidValue? body = null;
		if (((body = this.spec.deref(OpenApiSpec.get(operation.value, "requestBody"))) != null) && (body!.kind == 5)) {
			rows.add(this.bodyRow(body!));
		}
		listAddRange(rows, this.responseRows(this.responses(operation.value)));
		Level t13163_new = Level();
		t13163_new.title = "${operation.method} ${operation.path}";
		t13163_new.crumb = operation.method;
		t13163_new.note = OpenApiLevelsMapper.summary(operation.value);
		t13163_new.rows = rows;
		return t13163_new;
	}

	List<MermaidValue> parametersOf(OpenApiLevelsOperation operation) {
		List<MermaidValue> parameters = <MermaidValue>[];
		this.addParameters(parameters, OpenApiSpec.get(operation.item, "parameters"));
		this.addParameters(parameters, OpenApiSpec.get(operation.value, "parameters"));
		return parameters;
	}

	void addParameters(List<MermaidValue> parameters, MermaidValue? list) {
		if (!((list != null) && (list!.kind == 4))) {
			return;
		}
		List<MermaidValue> t13165_l = list!.items;
		int t13166_n = t13165_l.length;
		for (int t13167_i = 0; t13167_i < t13166_n; t13167_i++) {
			MermaidValue item = t13165_l[t13167_i];
			{
				MermaidValue? parameter = null;
				String? name = null;
				String? location = null;
				if (((!(((parameter = this.spec.deref(item)) != null) && (parameter!.kind == 5))) || ((name = OpenApiSpec.text(parameter!.getItem("name"))) == null)) || ((location = OpenApiSpec.text(parameter!.getItem("in"))) == null)) {
					continue;
				}
				int index = parameters.indexWhere((MermaidValue p) => (OpenApiSpec.text(p.getItem("name")) == name!) && (OpenApiSpec.text(p.getItem("in")) == location!));
				if (index >= 0) {
					parameters[index] = parameter!;
				} else {
					parameters.add(parameter!);
				}
			}
		}
	}

	LevelRow parametersRow(List<MermaidValue> parameters) {
		Int32List counts = Int32List(OpenApiLevels.Locations.length);
		List<LevelMark> chips = <LevelMark>[];
		List<MermaidValue> t13172_l = parameters;
		int t13173_n = t13172_l.length;
		for (int t13174_i = 0; t13174_i < t13173_n; t13174_i++) {
			MermaidValue parameter = t13172_l[t13174_i];
			{
				int index = ArrayIndexOf.indexOfStringArrayString(OpenApiLevels.Locations, OpenApiSpec.text(parameter.getItem("in")));
				if (index >= 0) {
					counts[index]++;
				}
				chips.add(LevelMark.ofStringLevelTone(OpenApiSpec.text(parameter.getItem("name"))!, 0));
			}
		}
		StringBuffer preview = StringBuffer();
		for (int i = 0; i < OpenApiLevels.Locations.length; i++) {
			if (counts[i] > 0) {
				(((((preview..write(((preview.length > 0) ? ", " : "") ?? "")))..write(counts[i]))..writeCharCode(32))..write(OpenApiLevels.Locations[i]! ?? ""));
			}
		}
		LevelRow t13175_new = LevelRow();
		t13175_new.name = "parameters";
		t13175_new.chips = chips;
		t13175_new.preview = preview.toString();
		t13175_new.child = () {
			List<LevelRow> rows = <LevelRow>[];
			List<MermaidValue> t13176_l = parameters;
			int t13177_n = t13176_l.length;
			for (int t13178_i = 0; t13178_i < t13177_n; t13178_i++) {
				MermaidValue parameter = t13176_l[t13178_i];
				{
					rows.add(this.parameterRow(parameter));
				}
			}
			Level t13179_new = Level();
			t13179_new.title = "Parameters";
			t13179_new.crumb = "parameters";
			t13179_new.rows = rows;
			return t13179_new;
		};
		return t13175_new;
	}

	LevelRow parameterRow(MermaidValue parameter) {
		String name = OpenApiSpec.text(parameter.getItem("name"))!;
		String location = OpenApiSpec.text(parameter.getItem("in"))!;
		MermaidValue? schema = parameter.getItem("schema") ?? OpenApiLevelsMapper.firstSchema(parameter);
		String? reference = this.schemas.schemaOf(schema);
		int flags = OpenApiLevelsMapper.deprecated(parameter);
		MermaidValue? t13180_p;
		if ((((t13180_p = parameter.getItem("required")) != null) && (t13180_p!.kind == 1)) && (t13180_p!.boolean_ == true)) {
			flags |= 1;
		}
		LevelRow t13183_new = LevelRow();
		t13183_new.name = name;
		t13183_new.badges = (name == location) ? (<LevelMark>[]) : (<LevelMark>[LevelMark.ofStringLevelTone(location, 0)]);
		t13183_new.type = this.schemas.typeOfMermaidValue(schema);
		t13183_new.preview = OpenApiSpec.firstLine(parameter.getItem("description"));
		t13183_new.flags = flags;
		t13183_new.reference = reference;
		t13183_new.child = ((reference == null) && this.schemas.isStructuredMermaidValue(schema)) ? (() => this.schemas.inline(name, null, schema)) : null;
		return t13183_new;
	}

	LevelRow bodyRow(MermaidValue body) {
		MermaidValue? content = OpenApiSpec.get(body, "content");
		StringBuffer media = StringBuffer();
		if ((content != null) && (content!.kind == 5)) {
			for (final MapEntry(key: type) in content!.entries.entries) {
				{
					(((media..write(((media.length > 0) ? ", " : "") ?? "")))..write(type ?? ""));
				}
			}
		}
		MermaidValue? t13186_p;
		bool required_ = (((t13186_p = body.getItem("required")) != null) && (t13186_p!.kind == 1)) && (t13186_p!.boolean_ == true);
		LevelRow t13189_new = LevelRow();
		t13189_new.name = "body";
		t13189_new.type = this.schemas.typeOfMermaidValue(OpenApiLevelsMapper.firstSchema(body));
		t13189_new.preview = (media.length > 0) ? media.toString() : null;
		t13189_new.flags = required_ ? 1 : 0;
		t13189_new.child = OpenApiLevelsMapper.hasContent(body) ? (() {
			Level t13190_new = Level();
			t13190_new.title = "Request body";
			t13190_new.crumb = "body";
			t13190_new.note = OpenApiSpec.firstLine(body.getItem("description"));
			t13190_new.rows = this.mediaRows(content);
			return t13190_new;
		}) : null;
		return t13189_new;
	}

	List<OpenApiLevelsResponse> responses(MermaidValue operation) {
		List<OpenApiLevelsResponse> responses = <OpenApiLevelsResponse>[];
		MermaidValue? map = null;
		if (!(((map = OpenApiSpec.get(operation, "responses")) != null) && (map!.kind == 5))) {
			return responses;
		}
		for (final MapEntry(key: code, value: value) in map!.entries.entries) {
			{
				MermaidValue? response = null;
				if (((response = this.spec.deref(value)) != null) && (response!.kind == 5)) {
					responses.add(OpenApiLevelsResponse(code, response!, OpenApiSpec.refOf(value)));
				}
			}
		}
		return responses;
	}

	static OpenApiLevelsResponse? mainResponse(List<OpenApiLevelsResponse> responses) {
		List<OpenApiLevelsResponse> t13196_l = responses;
		int t13197_n = t13196_l.length;
		for (int t13198_i = 0; t13198_i < t13197_n; t13198_i++) {
			OpenApiLevelsResponse response = t13196_l[t13198_i];
			{
				if (response.code.startsWith(String.fromCharCode(50))) {
					return response;
				}
			}
		}
		List<OpenApiLevelsResponse> t13199_l = responses;
		int t13200_n = t13199_l.length;
		for (int t13201_i = 0; t13201_i < t13200_n; t13201_i++) {
			OpenApiLevelsResponse response = t13199_l[t13201_i];
			{
				if (response.code == "default") {
					return response;
				}
			}
		}
		return (responses.length > 0) ? responses[0] : null;
	}

	List<LevelRow> responseRows(List<OpenApiLevelsResponse> responses) {
		Map<String, List<OpenApiLevelsResponse>> groups = <String, List<OpenApiLevelsResponse>>{};
		List<String?> keys = List<String?>.filled(responses.length, null);
		for (int i = 0; i < responses.length; i++) {
			OpenApiLevelsResponse response = responses[i];
			String? errorClass = null;
			String? signature = null;
			if (((errorClass = OpenApiLevelsMapper.errorClass(response.code)) == null) || ((signature = OpenApiLevelsMapper.signature(response)) == null)) {
				continue;
			}
			String key = "${errorClass!}\n${signature!}";
			keys[i] = key;
			List<List<OpenApiLevelsResponse>?> members = List<List<OpenApiLevelsResponse>?>.filled(1, null);
			if (!(dictionaryTryGetValue<String, List<OpenApiLevelsResponse>>(groups, key, members, null))) {
				members[0] = <OpenApiLevelsResponse>[];
				groups[key] = members[0]!;
			}
			members[0]!.add(response);
		}
		Map<String, int> folds = <String, int>{};
		for (final MapEntry(key: key, value: members) in groups.entries) {
			{
				if (members.length > 1) {
					String errorClass = key.substring(0, 3);
					folds[errorClass] = (dictionaryGetValueOrDefault<String, int>(folds, errorClass, 0)) + 1;
				}
			}
		}
		List<LevelRow> rows = <LevelRow>[];
		Set<String> written = <String>{};
		for (int i = 0; i < responses.length; i++) {
			String? key = null;
			List<OpenApiLevelsResponse>? members = null;
			if (((key = keys[i]) != null) && (((members = dictionaryGet<String, List<OpenApiLevelsResponse>>(groups, key!)) != null) && (members!.length > 1))) {
				if (written.add(key!)) {
					rows.add(this.foldRow(key!.substring(0, 3), members!, (dictionaryGet<String, int>(folds, key!.substring(0, 3))) > 1));
				}
				continue;
			}
			rows.add(this.responseRow(responses[i]));
		}
		return rows;
	}

	static String? errorClass(String code) {
		int t13208_p = 0;
		return ((((code.length == 3) && (((t13208_p = code.codeUnitAt(0)) == 52) || (t13208_p == 53))) && CharIsAscii.isAsciiDigit(code.codeUnitAt(1))) && CharIsAscii.isAsciiDigit(code.codeUnitAt(2))) ? "${String.fromCharCode(code.codeUnitAt(0))}xx" : null;
	}

	static String? signature(OpenApiLevelsResponse response) {
		String? shared = null;
		if ((shared = response.ref_) != null) {
			return "response ${shared!}";
		}
		MermaidValue? content = null;
		if ((!(((content = OpenApiSpec.get(response.value, "content")) != null) && (content!.kind == 5))) || (content!.entries.length == 0)) {
			return null;
		}
		StringBuffer signature = StringBuffer();
		for (final MapEntry(key: type, value: media) in content!.entries.entries) {
			{
				MermaidValue? schema = OpenApiSpec.get(media, "schema");
				String? reference = OpenApiSpec.refOf(schema);
				if ((reference == null) && (OpenApiSpec.text(OpenApiSpec.get(schema, "type")) == "array")) {
					String? items = null;
					reference = ((items = OpenApiSpec.refOf(OpenApiSpec.get(schema, "items"))) != null) ? "[]${items!}" : null;
				}
				if (reference == null) {
					return null;
				}
				((((((signature..write(type ?? "")))..writeCharCode(32))..write(reference! ?? "")))..writeCharCode(10));
			}
		}
		return signature.toString();
	}

	LevelRow foldRow(String errorClass, List<OpenApiLevelsResponse> members, bool severalOfClass) {
		StringBuffer codes = StringBuffer();
		List<OpenApiLevelsResponse> t13214_l = members;
		int t13215_n = t13214_l.length;
		for (int t13216_i = 0; t13216_i < t13215_n; t13216_i++) {
			OpenApiLevelsResponse member = t13214_l[t13216_i];
			{
				(((codes..write(((codes.length > 0) ? " " : "") ?? "")))..write(member.code ?? ""));
			}
		}
		String? type = this.schemas.typeOfMermaidValue(OpenApiLevelsMapper.firstSchema(members[0].value));
		LevelRow t13217_new = LevelRow();
		t13217_new.name = errorClass;
		t13217_new.key = (severalOfClass && (type != null)) ? "${errorClass} ${type!}" : null;
		t13217_new.badges = <LevelMark>[LevelMark.ofStringLevelTone(errorClass, LevelTones.ofStatus(members[0].code))];
		t13217_new.type = type;
		t13217_new.preview = "${codes.toString()}, one schema";
		t13217_new.child = () {
			List<LevelRow> rows = <LevelRow>[];
			List<OpenApiLevelsResponse> t13218_l = members;
			int t13219_n = t13218_l.length;
			for (int t13220_i = 0; t13220_i < t13219_n; t13220_i++) {
				OpenApiLevelsResponse member = t13218_l[t13220_i];
				{
					rows.add(this.responseRow(member));
				}
			}
			Level t13221_new = Level();
			t13221_new.title = errorClass;
			t13221_new.note = "The responses ${codes.toString()}, which share one schema";
			t13221_new.rows = rows;
			return t13221_new;
		};
		return t13217_new;
	}

	LevelRow responseRow(OpenApiLevelsResponse response) {
		LevelRow t13222_new = LevelRow();
		t13222_new.name = response.code;
		t13222_new.badges = <LevelMark>[LevelMark.ofStringLevelTone(response.code, LevelTones.ofStatus(response.code))];
		t13222_new.type = this.schemas.typeOfMermaidValue(OpenApiLevelsMapper.firstSchema(response.value));
		t13222_new.preview = OpenApiSpec.firstLine(response.value.getItem("description"));
		t13222_new.child = OpenApiLevelsMapper.hasContent(response.value) ? (() {
			Level t13223_new = Level();
			t13223_new.title = response.code;
			t13223_new.note = OpenApiSpec.firstLine(response.value.getItem("description"));
			t13223_new.rows = this.mediaRows(response.value.getItem("content"));
			return t13223_new;
		}) : null;
		return t13222_new;
	}

	static bool hasContent(MermaidValue value) {
		MermaidValue? content = null;
		return (((content = OpenApiSpec.get(value, "content")) != null) && (content!.kind == 5)) && (content!.entries.length > 0);
	}

	List<LevelRow> mediaRows(MermaidValue? content) {
		List<LevelRow> rows = <LevelRow>[];
		if (!((content != null) && (content!.kind == 5))) {
			return rows;
		}
		for (final MapEntry(key: type, value: media) in content!.entries.entries) {
			{
				MermaidValue? schema = OpenApiSpec.get(media, "schema");
				String? reference = this.schemas.schemaOf(schema);
				String? typeText = this.schemas.typeOfMermaidValue(schema);
				LevelRow t13227_new = LevelRow();
				t13227_new.name = type;
				t13227_new.type = typeText;
				t13227_new.reference = reference;
				t13227_new.child = ((reference == null) && this.schemas.isStructuredMermaidValue(schema)) ? (() => this.schemas.inline(typeText ?? "schema", null, schema)) : null;
				rows.add(t13227_new);
			}
		}
		return rows;
	}

	static MermaidValue? firstSchema(MermaidValue value) {
		MermaidValue? content = null;
		if (((content = OpenApiSpec.get(value, "content")) != null) && (content!.kind == 5)) {
			for (final MapEntry(value: media) in content!.entries.entries) {
				{
					return OpenApiSpec.get(media, "schema");
				}
			}
		}
		return null;
	}
}
