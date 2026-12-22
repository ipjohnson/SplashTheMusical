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
		List<ErStatement> t8848_l = statements;
		int t8849_n = t8848_l.length;
		for (int t8850_i = 0; t8850_i < t8849_n; t8850_i++) {
			ErStatement statement = t8848_l[t8850_i];
			{
				ErEntity? entity = null;
				ErRelationship? relationship = null;
				ErClassDefinition? definition = null;
				ErStyle? style = null;
				ErClassAssignment? assignment = null;
				ErDirection? direction = null;
				ErSubgraph? subgraph = null;
				ErStatement t8851_s = statement;
				if ((entity = t8851_s is ErEntity ? t8851_s as ErEntity : null) != null) {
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
				} else if ((relationship = t8851_s is ErRelationship ? t8851_s as ErRelationship : null) != null) {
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
				} else if ((definition = t8851_s is ErClassDefinition ? t8851_s as ErClassDefinition : null) != null) {
					this.addClass(definition!.names, definition!.styles);
				} else if ((style = t8851_s is ErStyle ? t8851_s as ErStyle : null) != null) {
					this.addCssStyles(style!.ids, style!.styles);
				} else if ((assignment = t8851_s is ErClassAssignment ? t8851_s as ErClassAssignment : null) != null) {
					List<String> t8856_l = assignment!.ids;
					int t8857_n = t8856_l.length;
					for (int t8858_i = 0; t8858_i < t8857_n; t8858_i++) {
						String id = t8856_l[t8858_i];
						{
							this.setClass(id, assignment!.classes);
						}
					}
				} else if (((direction = t8851_s is ErDirection ? t8851_s as ErDirection : null) != null) && (members == null)) {
					this.direction = direction!.direction;
				} else if ((subgraph = t8851_s is ErSubgraph ? t8851_s as ErSubgraph : null) != null) {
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
		ErDbEntity t8859_new = ErDbEntity(name, "entity-${name}-${this.entities.length}");
		t8859_new.alias = alias;
		entity[0] = t8859_new;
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
			List<String> t8860_l = classes;
			int t8861_n = t8860_l.length;
			for (int t8862_i = 0; t8862_i < t8861_n; t8862_i++) {
				String name = t8860_l[t8862_i];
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
		List<String> t8863_l = ids;
		int t8864_n = t8863_l.length;
		for (int t8865_i = 0; t8865_i < t8864_n; t8865_i++) {
			String id = t8863_l[t8865_i];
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
		List<String> t8866_l = ids;
		int t8867_n = t8866_l.length;
		for (int t8868_i = 0; t8868_i < t8867_n; t8868_i++) {
			String id = t8866_l[t8868_i];
			{
				List<ErDbClass?> definition = List<ErDbClass?>.filled(1, null);
				if (!(dictionaryTryGetValue<String, ErDbClass>(this._classLookup, id, definition, null))) {
					definition[0] = ErDbClass(id);
					this.classes.add(definition[0]!);
					this._classLookup[id] = definition[0]!;
				}
				List<String> t8869_l = styles;
				int t8870_n = t8869_l.length;
				for (int t8871_i = 0; t8871_i < t8870_n; t8871_i++) {
					String style = t8869_l[t8871_i];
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
		List<ErDbSubgraph> t8872_l = this.subgraphs;
		int t8873_n = t8872_l.length;
		for (int t8874_i = 0; t8874_i < t8873_n; t8874_i++) {
			ErDbSubgraph earlier = t8872_l[t8874_i];
			{
				List<String> t8875_b = earlier.nodes;
				held.addAll(t8875_b);
			}
		}
		ErDbSubgraph result = ErDbSubgraph(id, StringTrim.trimString(subgraph.title ?? subgraph.id));
		List<String> t8876_l = list;
		int t8877_n = t8876_l.length;
		for (int t8878_i = 0; t8878_i < t8877_n; t8878_i++) {
			String item = t8876_l[t8878_i];
			{
				String trimmed = StringTrim.trimString(item);
				if (((trimmed.length > 0) && seen.add(trimmed)) && (!held.contains(item))) {
					result.nodes.add(item);
				}
			}
		}
		List<ErStatement> t8879_l = subgraph.statements;
		int t8880_n = t8879_l.length;
		for (int t8881_i = 0; t8881_i < t8880_n; t8881_i++) {
			ErStatement statement = t8879_l[t8881_i];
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
