// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class StrictStyler {
	static final List<String?> ConfigKeys = StrictStyler.buildConfigKeys();
	late final StrictStyling _policy;
	List<MermaidDiagnostic>? _diagnostics = null;
	bool _report = false;

	StrictStyler(StrictStyling policy, List<MermaidDiagnostic>? diagnostics, bool report) {
		this._policy = policy;
		this._diagnostics = diagnostics;
		this._report = report;
	}

	static List<String?> buildConfigKeys() {
		return <String?>["theme", "themeVariables", "themeCSS", "look", "fontFamily"];
	}

	bool allows(String className) {
		List<String>? collection = null;
		if ((collection = this._policy.allowedClasses) != null) {
			return collection!.contains(className);
		}
		List<String> t15653_l = this._policy.allowedClasses;
		int t15654_n = t15653_l.length;
		for (int t15655_i = 0; t15655_i < t15654_n; t15655_i++) {
			String allowed = t15653_l[t15655_i];
			{
				if (allowed == className) {
					return true;
				}
			}
		}
		return false;
	}

	void drop(String item) {
		if (!this._report) {
			return;
		}
		if (this._policy.mode == 1) {
			throw MermaidParseException.ofMermaidDiagnostic(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(0, "Strict styling refuses ${item}.", 0, 0));
		}
		if (this._diagnostics != null) {
			this._diagnostics!.add(MermaidDiagnostic.ofDiagnosticSeverityStringIntInt(1, "Strict styling dropped ${item}.", 0, 0));
		}
	}

	List<String>? classes(List<String>? classes, String target) {
		if ((classes == null) || classes!.every(this.allows)) {
			return classes;
		}
		List<String> kept = <String>[];
		List<String> t15656_l = classes!;
		int t15657_n = t15656_l.length;
		for (int t15658_i = 0; t15658_i < t15657_n; t15658_i++) {
			String className = t15656_l[t15658_i];
			{
				if (this.allows(className)) {
					kept.add(className);
				} else {
					this.drop("class ${className} on ${target}");
				}
			}
		}
		return kept;
	}

	String? class_(String? className, String target) {
		if ((className == null) || this.allows(className!)) {
			return className;
		}
		this.drop("class ${className!} on ${target}");
		return null;
	}

	MermaidValue config(MermaidValue config) {
		return this.strip(config, "");
	}

	MermaidValue strip(MermaidValue value, String path) {
		if (value.kind == 4) {
			List<MermaidValue>? items = null;
			for (int i = 0; i < value.items.length; i++) {
				MermaidValue item = this.strip(value.items[i], path);
				if ((items == null) && (!(identical(item, value.items[i])))) {
					items = <MermaidValue>[];
					for (int j = 0; j < i; j++) {
						items!.add(value.items[j]);
					}
				}
				if (items != null) {
					items!.add(item);
				}
			}
			return (items == null) ? value : MermaidValue.fromItems(items!);
		}
		if (value.kind != 5) {
			return value;
		}
		Map<String, MermaidValue>? entries = null;
		int index = 0;
		for (final MapEntry(key: key, value: item) in value.entries.entries) {
			{
				String keyPath = (path.length == 0) ? key : "${path}.${key}";
				if (ArrayIndexOf.indexOfStringArrayString(StrictStyler.ConfigKeys, key) >= 0) {
					this.drop("config key ${keyPath}");
					entries = entries ?? StrictStyler.prefix(value, index);
				} else {
					MermaidValue stripped = this.strip(item, keyPath);
					if ((entries == null) && (!(identical(stripped, item)))) {
						entries = StrictStyler.prefix(value, index);
					}
					if (entries != null) {
						dictionaryAdd(entries!, key, stripped);
					}
				}
				index++;
			}
		}
		return (entries == null) ? value : MermaidValue.fromEntries(entries!);
	}

	static Map<String, MermaidValue> prefix(MermaidValue mapping, int count) {
		Map<String, MermaidValue> entries = <String, MermaidValue>{};
		for (final MapEntry(key: key, value: item) in mapping.entries.entries) {
			{
				if (entries.length == count) {
					break;
				}
				dictionaryAdd(entries, key, item);
			}
		}
		return entries;
	}
}
