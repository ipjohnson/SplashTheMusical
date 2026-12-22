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
		List<RequirementStatement> t14196_l = document.statements;
		int t14197_n = t14196_l.length;
		for (int t14198_i = 0; t14198_i < t14197_n; t14198_i++) {
			RequirementStatement statement = t14196_l[t14198_i];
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
		RequirementStatement t14199_s = statement;
		if ((definition = t14199_s is RequirementDefinition ? t14199_s as RequirementDefinition : null) != null) {
			RequirementDbNode t14200_new = RequirementDbNode(definition!.name, true);
			t14200_new.kind = definition!.kind;
			t14200_new.id = definition!.id ?? "";
			t14200_new.text = definition!.text ?? "";
			t14200_new.risk = definition!.risk;
			t14200_new.verifyMethod = definition!.verifyMethod;
			RequirementDb.add(this._requirementLookup, this.requirements, t14200_new);
			List<String>? requirementClasses = null;
			if ((requirementClasses = definition!.classes) != null) {
				this.setClass(<String>[definition!.name], requirementClasses!);
			}
		} else if ((element = t14199_s is RequirementElement ? t14199_s as RequirementElement : null) != null) {
			RequirementDbNode t14202_new = RequirementDbNode(element!.name, false);
			t14202_new.type = element!.type ?? "";
			t14202_new.docRef = element!.docRef ?? "";
			RequirementDb.add(this._elementLookup, this.elements, t14202_new);
			List<String>? elementClasses = null;
			if ((elementClasses = element!.classes) != null) {
				this.setClass(<String>[element!.name], elementClasses!);
			}
		} else if ((relationship = t14199_s is RequirementRelationship ? t14199_s as RequirementRelationship : null) != null) {
			this.relationships.add(relationship!);
		} else if ((style = t14199_s is RequirementStyle ? t14199_s as RequirementStyle : null) != null) {
			this.setCssStyle(style!.ids, style!.styles);
		} else if ((assignment = t14199_s is RequirementClassAssignment ? t14199_s as RequirementClassAssignment : null) != null) {
			this.setClass(assignment!.ids, assignment!.classes);
		} else if ((definition_2 = t14199_s is RequirementClassDefinition ? t14199_s as RequirementClassDefinition : null) != null) {
			this.defineClass(definition_2!.names, definition_2!.styles);
		} else if ((direction = t14199_s is RequirementDirection ? t14199_s as RequirementDirection : null) != null) {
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
		List<String> t14204_l = ids;
		int t14205_n = t14204_l.length;
		for (int t14206_i = 0; t14206_i < t14205_n; t14206_i++) {
			String id = t14204_l[t14206_i];
			{
				RequirementDbNode? node = null;
				if ((node = this.node(id)) == null) {
					return;
				}
				List<String> t14208_l = styles;
				int t14209_n = t14208_l.length;
				for (int t14210_i = 0; t14210_i < t14209_n; t14210_i++) {
					String style = t14208_l[t14210_i];
					{
						listAddRange(node!.cssStyles, style.split(String.fromCharCode(44)).cast<String>());
					}
				}
			}
		}
	}

	void setClass(List<String> ids, List<String> classNames) {
		List<String> t14211_l = ids;
		int t14212_n = t14211_l.length;
		for (int t14213_i = 0; t14213_i < t14212_n; t14213_i++) {
			String id = t14211_l[t14213_i];
			{
				RequirementDbNode? node = null;
				if ((node = this.node(id)) == null) {
					continue;
				}
				List<String> t14215_l = classNames;
				int t14216_n = t14215_l.length;
				for (int t14217_i = 0; t14217_i < t14216_n; t14217_i++) {
					String name = t14215_l[t14217_i];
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
		List<String> t14219_l = ids;
		int t14220_n = t14219_l.length;
		for (int t14221_i = 0; t14221_i < t14220_n; t14221_i++) {
			String id = t14219_l[t14221_i];
			{
				List<RequirementDbClass?> styleClass = List<RequirementDbClass?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, RequirementDbClass>(this._classLookup, id, styleClass, null))) {
					styleClass[0] = RequirementDbClass(id);
					dictionaryAdd(this._classLookup, id, styleClass[0]!);
					this.classes.add(styleClass[0]!);
				}
				List<String> t14222_l = styles;
				int t14223_n = t14222_l.length;
				for (int t14224_i = 0; t14224_i < t14223_n; t14224_i++) {
					String style = t14222_l[t14224_i];
					{
						if (style.contains("color")) {
							int fill = style.indexOf("fill");
							styleClass[0]!.textStyles.add((fill < 0) ? style : "${style.substring(0, 0 + fill)}bgFill${style.substring(fill + 4)}");
						}
						styleClass[0]!.styles.add(style);
					}
				}
				List<List<RequirementDbNode>?> t14225_a = <List<RequirementDbNode>?>[this.requirements, this.elements];
				int t14226_o = 0;
				int t14227_n = t14225_a.length;
				for (int t14228_i = 0; t14228_i < t14227_n; t14228_i++) {
					List<RequirementDbNode> nodes = t14225_a[t14226_o + t14228_i]!;
					{
						List<RequirementDbNode> t14229_l = nodes;
						int t14230_n = t14229_l.length;
						for (int t14231_i = 0; t14231_i < t14230_n; t14231_i++) {
							RequirementDbNode node = t14229_l[t14231_i];
							{
								if (node.classes.contains(id)) {
									List<String> t14232_l = styles;
									int t14233_n = t14232_l.length;
									for (int t14234_i = 0; t14234_i < t14233_n; t14234_i++) {
										String style = t14232_l[t14234_i];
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
