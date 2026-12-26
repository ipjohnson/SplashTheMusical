// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ErDb {
	final Map<String, ErDbEntity> _entityLookup = <String, ErDbEntity>{};
	final Map<String, ErDbSubgraph> _subgraphLookup = <String, ErDbSubgraph>{};
	final Map<String, ErDbClass> _classLookup = <String, ErDbClass>{};
	final List<ErDbEntity> entities = <ErDbEntity>[];
	final List<ErDbRelationship> relationships = <ErDbRelationship>[];
	final List<ErDbClass> classes = <ErDbClass>[];
	final List<ErDbSubgraph> subgraphs = <ErDbSubgraph>[];
	String direction = "TB";

	ErDb() {
	}

	static ErDb from(ErDocument document) {
		if (document == null) {
			throw ArgumentError("ArgumentNullException: document");
		}
		ErDb db = ErDb();
		db.run(document.statements, null);
		return db;
	}

	ErDbEntity? entity(String name) {
		return this._entityLookup[name];
	}

	ErDbClass? class_(String id) {
		return this._classLookup[id];
	}

	bool isSubgraph(String id) {
		return this._subgraphLookup.containsKey(id);
	}

	void run(List<ErStatement> statements, List<String>? members) {
		List<ErStatement> t8714_l = statements;
		int t8715_n = t8714_l.length;
		for (int t8716_i = 0; t8716_i < t8715_n; t8716_i++) {
			ErStatement statement = t8714_l[t8716_i];
			{
				ErEntity? entity = null;
				ErRelationship? relationship = null;
				ErClassDefinition? definition = null;
				ErStyle? style = null;
				ErClassAssignment? assignment = null;
				ErDirection? direction = null;
				ErSubgraph? subgraph = null;
				ErStatement t8717_s = statement;
				if ((entity = t8717_s is ErEntity ? t8717_s as ErEntity : null) != null) {
					this.addEntity(entity!.name, entity!.alias ?? "");
					List<ErAttribute>? attributes = null;
					if ((attributes = entity!.attributes) != null) {
						listAddRange(this.addEntity(entity!.name, "").attributes, attributes!);
					}
					List<String>? classes = null;
					if ((classes = entity!.classes) != null) {
						this.setClass(entity!.name, classes!);
					}
					if (members != null) {
						members!.add(entity!.name);
					}
				} else if ((relationship = t8717_s is ErRelationship ? t8717_s as ErRelationship : null) != null) {
					this.addEntity(relationship!.entityA, "");
					this.addEntity(relationship!.entityB, "");
					this.addRelationship(relationship!);
					List<String>? classesA = null;
					if ((classesA = relationship!.classesA) != null) {
						this.setClass(relationship!.entityA, classesA!);
					}
					List<String>? classesB = null;
					if ((classesB = relationship!.classesB) != null) {
						this.setClass(relationship!.entityB, classesB!);
					}
					if (members != null) {
						members!.add(relationship!.entityA);
					}
					if (members != null) {
						members!.add(relationship!.entityB);
					}
				} else if ((definition = t8717_s is ErClassDefinition ? t8717_s as ErClassDefinition : null) != null) {
					this.addClass(definition!.names, definition!.styles);
				} else if ((style = t8717_s is ErStyle ? t8717_s as ErStyle : null) != null) {
					this.addCssStyles(style!.ids, style!.styles);
				} else if ((assignment = t8717_s is ErClassAssignment ? t8717_s as ErClassAssignment : null) != null) {
					List<String> t8722_l = assignment!.ids;
					int t8723_n = t8722_l.length;
					for (int t8724_i = 0; t8724_i < t8723_n; t8724_i++) {
						String id = t8722_l[t8724_i];
						{
							this.setClass(id, assignment!.classes);
						}
					}
				} else if (((direction = t8717_s is ErDirection ? t8717_s as ErDirection : null) != null) && (members == null)) {
					this.direction = direction!.direction;
				} else if ((subgraph = t8717_s is ErSubgraph ? t8717_s as ErSubgraph : null) != null) {
					String subgraphId = this.addSubgraph(subgraph!);
					if (members != null) {
						members!.add(subgraphId);
					}
				}
			}
		}
	}

	ErDbEntity addEntity(String name, String alias) {
		List<ErDbEntity?> entity = List<ErDbEntity?>.filled(1, null);
		if (dictionaryTryGetValue<String, ErDbEntity>(this._entityLookup, name, entity, null)) {
			if ((entity[0]!.alias.length == 0) && (alias.length > 0)) {
				entity[0]!.alias = alias;
			}
			return entity[0]!;
		}
		ErDbEntity t8725_new = ErDbEntity(name, "entity-${name}-${this.entities.length}");
		t8725_new.alias = alias;
		entity[0] = t8725_new;
		this.entities.add(entity[0]!);
		this._entityLookup[name] = entity[0]!;
		return entity[0]!;
	}

	void addRelationship(ErRelationship relationship) {
		ErDbEntity? a = this._subgraphLookup.containsKey(relationship.entityA) ? null : this.addEntity(relationship.entityA, "");
		ErDbEntity? b = this._subgraphLookup.containsKey(relationship.entityB) ? null : this.addEntity(relationship.entityB, "");
		this.relationships.add(ErDbRelationship(relationship, (a == null) ? relationship.entityA : a!.id, (b == null) ? relationship.entityB : b!.id, a == null, b == null));
	}

	void setClass(String id, List<String> classes) {
		List<ErDbEntity?> entity = List<ErDbEntity?>.filled(1, null);
		if (dictionaryTryGetValue<String, ErDbEntity>(this._entityLookup, id, entity, null)) {
			List<String> t8726_l = classes;
			int t8727_n = t8726_l.length;
			for (int t8728_i = 0; t8728_i < t8727_n; t8728_i++) {
				String name = t8726_l[t8728_i];
				{
					entity[0]!.cssClasses = "${entity[0]!.cssClasses}${" ${name}"}";
				}
			}
		}
		List<ErDbSubgraph?> subgraph = List<ErDbSubgraph?>.filled(1, null);
		if (dictionaryTryGetValue<String, ErDbSubgraph>(this._subgraphLookup, id, subgraph, null)) {
			listAddRange(subgraph[0]!.classes, classes);
		}
	}

	void addCssStyles(List<String> ids, List<String> styles) {
		List<String> t8729_l = ids;
		int t8730_n = t8729_l.length;
		for (int t8731_i = 0; t8731_i < t8730_n; t8731_i++) {
			String id = t8729_l[t8731_i];
			{
				List<ErDbEntity?> entity = List<ErDbEntity?>.filled(1, null);
				if (dictionaryTryGetValue<String, ErDbEntity>(this._entityLookup, id, entity, null)) {
					listAddRange(entity[0]!.cssStyles, styles);
				}
				List<ErDbSubgraph?> subgraph = List<ErDbSubgraph?>.filled(1, null);
				if (dictionaryTryGetValue<String, ErDbSubgraph>(this._subgraphLookup, id, subgraph, null)) {
					listAddRange(subgraph[0]!.cssStyles, styles);
				}
			}
		}
	}

	void addClass(List<String> ids, List<String> styles) {
		List<String> t8732_l = ids;
		int t8733_n = t8732_l.length;
		for (int t8734_i = 0; t8734_i < t8733_n; t8734_i++) {
			String id = t8732_l[t8734_i];
			{
				List<ErDbClass?> definition = List<ErDbClass?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, ErDbClass>(this._classLookup, id, definition, null))) {
					definition[0] = ErDbClass(id);
					this.classes.add(definition[0]!);
					this._classLookup[id] = definition[0]!;
				}
				List<String> t8735_l = styles;
				int t8736_n = t8735_l.length;
				for (int t8737_i = 0; t8737_i < t8736_n; t8737_i++) {
					String style = t8735_l[t8737_i];
					{
						if (style.contains("color")) {
							int fill = style.indexOf("fill");
							definition[0]!.textStyles.add((fill < 0) ? style : "${style.substring(0, 0 + fill)}bgFill${style.substring(fill + 4)}");
						}
						definition[0]!.styles.add(style);
					}
				}
			}
		}
	}

	String addSubgraph(ErSubgraph subgraph) {
		List<String> list = <String>[];
		this.run(subgraph.statements, list);
		String id = StringTrim.trimString(subgraph.id);
		Set<String> seen = <String>{};
		Set<String> held = <String>{};
		List<ErDbSubgraph> t8738_l = this.subgraphs;
		int t8739_n = t8738_l.length;
		for (int t8740_i = 0; t8740_i < t8739_n; t8740_i++) {
			ErDbSubgraph earlier = t8738_l[t8740_i];
			{
				List<String> t8741_b = earlier.nodes;
				held.addAll(t8741_b);
			}
		}
		ErDbSubgraph result = ErDbSubgraph(id, StringTrim.trimString(subgraph.title ?? subgraph.id));
		List<String> t8742_l = list;
		int t8743_n = t8742_l.length;
		for (int t8744_i = 0; t8744_i < t8743_n; t8744_i++) {
			String item = t8742_l[t8744_i];
			{
				String trimmed = StringTrim.trimString(item);
				if (((trimmed.length > 0) && seen.add(trimmed)) && (!held.contains(item))) {
					result.nodes.add(item);
				}
			}
		}
		List<ErStatement> t8745_l = subgraph.statements;
		int t8746_n = t8745_l.length;
		for (int t8747_i = 0; t8747_i < t8746_n; t8747_i++) {
			ErStatement statement = t8745_l[t8747_i];
			{
				ErDirection? direction = null;
				if ((direction = statement is ErDirection ? statement as ErDirection : null) != null) {
					result.direction = direction!.direction;
				}
			}
		}
		this.subgraphs.add(result);
		this._subgraphLookup[id] = result;
		return id;
	}
}
