// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class PreambleConfig {

	static MermaidValue get none {
		return MermaidValue.emptyMapping;
	}

	static MermaidValue resolve(MermaidDocument document, String diagramType) {
		MermaidValue? t20289_p;
		if (((!(((t20289_p = document.frontMatterConfig) != null) && (t20289_p!.kind == 5))) && (document.displayMode == null)) && (document.directives.length == 0)) {
			return PreambleConfig.none;
		}
		Map<String, MermaidValue> config = <String, MermaidValue>{};
		MermaidValue? frontMatter = null;
		if (((frontMatter = document.frontMatterConfig) != null) && (frontMatter!.kind == 5)) {
			PreambleConfig.merge(config, frontMatter!.entries);
		}
		if (document.displayMode != null) {
			List<MermaidValue?> existing = List<MermaidValue?>.filled(1, null);
			Map<String, MermaidValue> gantt = ((dictionaryTryGetValue<String, MermaidValue>(config, "gantt", existing, null)) && (existing[0]!.kind == 5)) ? (Map<String, MermaidValue>.of(existing[0]!.entries)) : (<String, MermaidValue>{});
			gantt["displayMode"] = MermaidValue.fromString(document.displayMode!);
			config["gantt"] = MermaidValue.fromEntries(gantt);
		}
		Map<String, MermaidValue> init = PreambleConfig.init(document.directives, diagramType);
		PreambleConfig.wrap(document.directives, init);
		PreambleConfig.merge(config, init);
		return MermaidValue.fromEntries(config);
	}

	static Map<String, MermaidValue> init(List<MermaidDirective> directives, String diagramType) {
		List<MermaidDirective> inits = <MermaidDirective>[];
		List<MermaidDirective> t20293_l = directives;
		int t20294_n = t20293_l.length;
		for (int t20295_i = 0; t20295_i < t20294_n; t20295_i++) {
			MermaidDirective directive = t20293_l[t20295_i];
			{
				if (PreambleConfig.isInit(directive.type)) {
					if (directive.invalidArguments != null) {
						return <String, MermaidValue>{};
					}
					inits.add(directive);
				}
			}
		}
		Map<String, MermaidValue> result = <String, MermaidValue>{};
		if (inits.length == 1) {
			MermaidValue? arguments_ = null;
			if (((arguments_ = inits[0].arguments_) != null) && (arguments_!.kind == 5)) {
				result = Map<String, MermaidValue>.of(arguments_!.entries);
			}
		} else {
			List<MermaidDirective> t20298_l = inits;
			int t20299_n = t20298_l.length;
			for (int t20300_i = 0; t20300_i < t20299_n; t20300_i++) {
				MermaidDirective init = t20298_l[t20300_i];
				{
					MermaidValue? arguments_ = null;
					if (((arguments_ = init.arguments_) != null) && (arguments_!.kind == 5)) {
						PreambleConfig.assignWithDepth(result, arguments_!.entries, 2);
					}
				}
			}
		}
		List<MermaidValue?> diagramConfig = List<MermaidValue?>.filled(1, null);
		if ((dictionaryTryGetValue<String, MermaidValue>(result, "config", diagramConfig, null)) && dictionaryRemove(result, "config")) {
			result[(diagramType == "flowchart-v2") ? "flowchart" : diagramType] = diagramConfig[0]!;
		}
		return result;
	}

	static bool isInit(String type) {
		return type.endsWith("init") || type.endsWith("initialize");
	}

	static void wrap(List<MermaidDirective> directives, Map<String, MermaidValue> init) {
		int count = 0;
		bool any = false;
		List<MermaidDirective> t20303_l = directives;
		int t20304_n = t20303_l.length;
		for (int t20305_i = 0; t20305_i < t20304_n; t20305_i++) {
			MermaidDirective directive = t20303_l[t20305_i];
			{
				if (!directive.type.contains("wrap")) {
					continue;
				}
				if (directive.invalidArguments != null) {
					return;
				}
				count++;
				any |= directive.type == "wrap";
			}
		}
		if ((count == 0) || ((count == 1) && (!any))) {
			return;
		}
		init["wrap"] = MermaidValue.fromBoolean(any);
	}

	static void assignWithDepth(Map<String, MermaidValue> target, Map<String, MermaidValue> source, int depth) {
		for (final MapEntry(key: key, value: value) in source.entries) {
			{
				List<MermaidValue?> existing = List<MermaidValue?>.filled(1, null);
				dictionaryTryGetValue<String, MermaidValue>(target, key, existing, null);
				if (value.kind == 0) {
					continue;
				}
				if (PreambleConfig.isObject(value)) {
					if (existing[0] == null) {
						target[key] = PreambleConfig.assignObject((value.kind == 4) ? MermaidValue.fromItems(<MermaidValue>[]) : MermaidValue.fromEntries(<String, MermaidValue>{}), value, depth - 1);
					} else if (PreambleConfig.isObject(existing[0]!)) {
						target[key] = PreambleConfig.assignObject(existing[0]!, value, depth - 1);
					}
				} else if ((existing[0] == null) || (!(PreambleConfig.isObject(existing[0]!) || (existing[0]!.kind == 0)))) {
					target[key] = value;
				}
			}
		}
	}

	static MermaidValue assignObject(MermaidValue target, MermaidValue source, int depth) {
		if (source.kind == 4) {
			if (target.kind == 4) {
				List<MermaidValue> items = List.of(target.items);
				List<MermaidValue> t20307_l = source.items;
				int t20308_n = t20307_l.length;
				for (int t20309_i = 0; t20309_i < t20308_n; t20309_i++) {
					MermaidValue item = t20307_l[t20309_i];
					{
						if (PreambleConfig.isObject(item) || (!(ListMembers.findIndex<MermaidValue>(items, (MermaidValue t20310_e) => t20310_e == item) >= 0))) {
							items.add(item);
						}
					}
				}
				return MermaidValue.fromItems(items);
			}
			List<MermaidValue> t20311_l = source.items;
			int t20312_n = t20311_l.length;
			for (int t20313_i = 0; t20313_i < t20312_n; t20313_i++) {
				MermaidValue item = t20311_l[t20313_i];
				{
					if (item.kind == 5) {
						target = PreambleConfig.assignObject(target, item, depth);
					}
				}
			}
			return target;
		}
		if (target.kind != 5) {
			return target;
		}
		Map<String, MermaidValue> entries = Map<String, MermaidValue>.of(target.entries);
		if (depth <= 0) {
			for (final MapEntry(key: key, value: item) in source.entries.entries) {
				{
					entries[key] = item;
				}
			}
		} else {
			PreambleConfig.assignWithDepth(entries, source.entries, depth);
		}
		return MermaidValue.fromEntries(entries);
	}

	static bool isObject(MermaidValue value) {
		int t20315_p;
		return ((t20315_p = value.kind) == 5) || (t20315_p == 4);
	}

	static void merge(Map<String, MermaidValue> target, Map<String, MermaidValue> source) {
		for (final MapEntry(key: key, value: value) in source.entries) {
			{
				List<MermaidValue?> existing = List<MermaidValue?>.filled(1, null);
				dictionaryTryGetValue<String, MermaidValue>(target, key, existing, null);
				target[key] = PreambleConfig.mergeValue(existing[0], value);
			}
		}
	}

	static MermaidValue mergeValue(MermaidValue? existing, MermaidValue value) {
		int t20317_s = value.kind;
		if (t20317_s == 5) {
			Map<String, MermaidValue> entries = ((existing != null) && (existing!.kind == 5)) ? (Map<String, MermaidValue>.of(existing!.entries)) : (<String, MermaidValue>{});
			PreambleConfig.merge(entries, value.entries);
			return MermaidValue.fromEntries(entries);
		} else if (t20317_s == 4) {
			List<MermaidValue> items = ((existing != null) && (existing!.kind == 4)) ? List.of(existing!.items) : (<MermaidValue>[]);
			for (int i = 0; i < value.items.length; i++) {
				MermaidValue merged = PreambleConfig.mergeValue((i < items.length) ? items[i] : null, value.items[i]);
				if (i < items.length) {
					items[i] = merged;
				} else {
					items.add(merged);
				}
			}
			return MermaidValue.fromItems(items);
		} else {
			return value;
		}
	}
}
