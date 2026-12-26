// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class RequirementDb {
	final Map<String, RequirementDbNode> _requirementLookup = <String, RequirementDbNode>{};
	final Map<String, RequirementDbNode> _elementLookup = <String, RequirementDbNode>{};
	final Map<String, RequirementDbClass> _classLookup = <String, RequirementDbClass>{};
	final List<RequirementDbNode> requirements = <RequirementDbNode>[];
	final List<RequirementDbNode> elements = <RequirementDbNode>[];
	final List<RequirementRelationship> relationships = <RequirementRelationship>[];
	final List<RequirementDbClass> classes = <RequirementDbClass>[];
	String direction = "TB";

	RequirementDb() {
	}

	static RequirementDb from(RequirementDocument document) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		RequirementDb db = RequirementDb();
		List<RequirementStatement> t14365_l = document.statements;
		int t14366_n = t14365_l.length;
		for (int t14367_i = 0; t14367_i < t14366_n; t14367_i++) {
			RequirementStatement statement = t14365_l[t14367_i];
			{
				db.run(statement);
			}
		}
		return db;
	}

	void run(RequirementStatement statement) {
		RequirementDefinition? definition = null;
		RequirementElement? element = null;
		RequirementRelationship? relationship = null;
		RequirementStyle? style = null;
		RequirementClassAssignment? assignment = null;
		RequirementClassDefinition? definition_2 = null;
		RequirementDirection? direction = null;
		RequirementStatement t14368_s = statement;
		if ((definition = t14368_s is RequirementDefinition ? t14368_s as RequirementDefinition : null) != null) {
			RequirementDbNode t14369_new = RequirementDbNode(definition!.name, true);
			t14369_new.kind = definition!.kind;
			t14369_new.id = definition!.id ?? "";
			t14369_new.text = definition!.text ?? "";
			t14369_new.risk = definition!.risk;
			t14369_new.verifyMethod = definition!.verifyMethod;
			RequirementDb.add(this._requirementLookup, this.requirements, t14369_new);
			List<String>? requirementClasses = null;
			if ((requirementClasses = definition!.classes) != null) {
				this.setClass(<String>[definition!.name], requirementClasses!);
			}
		} else if ((element = t14368_s is RequirementElement ? t14368_s as RequirementElement : null) != null) {
			RequirementDbNode t14371_new = RequirementDbNode(element!.name, false);
			t14371_new.type = element!.type ?? "";
			t14371_new.docRef = element!.docRef ?? "";
			RequirementDb.add(this._elementLookup, this.elements, t14371_new);
			List<String>? elementClasses = null;
			if ((elementClasses = element!.classes) != null) {
				this.setClass(<String>[element!.name], elementClasses!);
			}
		} else if ((relationship = t14368_s is RequirementRelationship ? t14368_s as RequirementRelationship : null) != null) {
			this.relationships.add(relationship!);
		} else if ((style = t14368_s is RequirementStyle ? t14368_s as RequirementStyle : null) != null) {
			this.setCssStyle(style!.ids, style!.styles);
		} else if ((assignment = t14368_s is RequirementClassAssignment ? t14368_s as RequirementClassAssignment : null) != null) {
			this.setClass(assignment!.ids, assignment!.classes);
		} else if ((definition_2 = t14368_s is RequirementClassDefinition ? t14368_s as RequirementClassDefinition : null) != null) {
			this.defineClass(definition_2!.names, definition_2!.styles);
		} else if ((direction = t14368_s is RequirementDirection ? t14368_s as RequirementDirection : null) != null) {
			this.direction = direction!.direction;
		}
	}

	static void add(Map<String, RequirementDbNode> lookup, List<RequirementDbNode> nodes, RequirementDbNode node) {
		if (dictionaryTryAdd(lookup, node.name, node)) {
			nodes.add(node);
		}
	}

	RequirementDbNode? node(String id) {
		return (this._requirementLookup[id]) ?? (this._elementLookup[id]);
	}

	void setCssStyle(List<String> ids, List<String> styles) {
		List<String> t14373_l = ids;
		int t14374_n = t14373_l.length;
		for (int t14375_i = 0; t14375_i < t14374_n; t14375_i++) {
			String id = t14373_l[t14375_i];
			{
				RequirementDbNode? node = null;
				if ((node = this.node(id)) == null) {
					return;
				}
				List<String> t14377_l = styles;
				int t14378_n = t14377_l.length;
				for (int t14379_i = 0; t14379_i < t14378_n; t14379_i++) {
					String style = t14377_l[t14379_i];
					{
						listAddRange(node!.cssStyles, style.split(String.fromCharCode(44)).cast<String>());
					}
				}
			}
		}
	}

	void setClass(List<String> ids, List<String> classNames) {
		List<String> t14380_l = ids;
		int t14381_n = t14380_l.length;
		for (int t14382_i = 0; t14382_i < t14381_n; t14382_i++) {
			String id = t14380_l[t14382_i];
			{
				RequirementDbNode? node = null;
				if ((node = this.node(id)) == null) {
					continue;
				}
				List<String> t14384_l = classNames;
				int t14385_n = t14384_l.length;
				for (int t14386_i = 0; t14386_i < t14385_n; t14386_i++) {
					String name = t14384_l[t14386_i];
					{
						node!.classes.add(name);
						RequirementDbClass? styleClass = null;
						if (((styleClass = this._classLookup[name]) != null) && (styleClass!.styles.length > 0)) {
							listAddRange(node!.cssStyles, styleClass!.styles);
						}
					}
				}
			}
		}
	}

	void defineClass(List<String> ids, List<String> styles) {
		List<String> t14388_l = ids;
		int t14389_n = t14388_l.length;
		for (int t14390_i = 0; t14390_i < t14389_n; t14390_i++) {
			String id = t14388_l[t14390_i];
			{
				List<RequirementDbClass?> styleClass = List<RequirementDbClass?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, RequirementDbClass>(this._classLookup, id, styleClass, null))) {
					styleClass[0] = RequirementDbClass(id);
					dictionaryAdd(this._classLookup, id, styleClass[0]!);
					this.classes.add(styleClass[0]!);
				}
				List<String> t14391_l = styles;
				int t14392_n = t14391_l.length;
				for (int t14393_i = 0; t14393_i < t14392_n; t14393_i++) {
					String style = t14391_l[t14393_i];
					{
						if (style.contains("color")) {
							int fill = style.indexOf("fill");
							styleClass[0]!.textStyles.add((fill < 0) ? style : "${style.substring(0, 0 + fill)}bgFill${style.substring(fill + 4)}");
						}
						styleClass[0]!.styles.add(style);
					}
				}
				List<List<RequirementDbNode>?> t14394_a = <List<RequirementDbNode>?>[this.requirements, this.elements];
				int t14395_o = 0;
				int t14396_n = t14394_a.length;
				for (int t14397_i = 0; t14397_i < t14396_n; t14397_i++) {
					List<RequirementDbNode> nodes = t14394_a[t14395_o + t14397_i]!;
					{
						List<RequirementDbNode> t14398_l = nodes;
						int t14399_n = t14398_l.length;
						for (int t14400_i = 0; t14400_i < t14399_n; t14400_i++) {
							RequirementDbNode node = t14398_l[t14400_i];
							{
								if (node.classes.contains(id)) {
									List<String> t14401_l = styles;
									int t14402_n = t14401_l.length;
									for (int t14403_i = 0; t14403_i < t14402_n; t14403_i++) {
										String style = t14401_l[t14403_i];
										{
											listAddRange(node.cssStyles, style.split(String.fromCharCode(44)).cast<String>());
										}
									}
								}
							}
						}
					}
				}
			}
		}
	}
}
