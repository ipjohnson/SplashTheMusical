// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class UsecaseModelBuilder {
	UsecaseModelBuilderIdMap _ids = UsecaseModelBuilderIdMap();
	PooledList<UsecaseModelBuilderSymbol> _symbols = PooledList<UsecaseModelBuilderSymbol>();
	PooledList<UsecaseModelBuilderElementDraft> _elements = PooledList<UsecaseModelBuilderElementDraft>();
	PooledList<UsecaseModelBuilderName> _boundaries = PooledList<UsecaseModelBuilderName>();
	PooledList<UsecaseModelBuilderJsonDraft> _json = PooledList<UsecaseModelBuilderJsonDraft>();
	PooledList<UsecaseModelBuilderRelationshipDraft> _relationships = PooledList<UsecaseModelBuilderRelationshipDraft>();
	PooledList<UsecaseModelBuilderDeclaration> _declarations = PooledList<UsecaseModelBuilderDeclaration>();
	PooledList<UsecaseModelBuilderAssignment> _assignments = PooledList<UsecaseModelBuilderAssignment>();
	PooledList<UsecaseModelBuilderNoteDraft> _notes = PooledList<UsecaseModelBuilderNoteDraft>();
	PooledInts _stylables = PooledInts();
	int? _direction = null;
	int _position = 0;
	String? _problem = null;

	UsecaseModelBuilder();

	UsecaseModelBuilder._copy(UsecaseModelBuilder other) {
		this._ids = other._ids.copy();
		this._symbols = other._symbols.copy();
		this._elements = other._elements.copy();
		this._boundaries = other._boundaries.copy();
		this._json = other._json.copy();
		this._relationships = other._relationships.copy();
		this._declarations = other._declarations.copy();
		this._assignments = other._assignments.copy();
		this._notes = other._notes.copy();
		this._stylables = other._stylables.copy();
		this._direction = other._direction;
		this._position = other._position;
		this._problem = other._problem;
	}

	UsecaseModelBuilder copy() {
		return UsecaseModelBuilder._copy(this);
	}

	static String? check(UsecaseDocument document) {
		UsecaseModelBuilder builder = UsecaseModelBuilder();
		try {
			builder.collect(document.statements, -1);
			builder.resolve();
			return builder._problem;
		} finally {
			builder.dispose();
		}
	}

	static UsecaseDb? build(UsecaseDocument document) {
		UsecaseModelBuilder builder = UsecaseModelBuilder();
		try {
			builder.collect(document.statements, -1);
			builder.resolve();
			return (builder._problem == null) ? builder.materialize(document) : null;
		} finally {
			builder.dispose();
		}
	}

	void dispose() {
		this._ids.dispose();
		this._symbols.dispose();
		this._elements.dispose();
		this._boundaries.dispose();
		this._json.dispose();
		this._relationships.dispose();
		this._declarations.dispose();
		this._assignments.dispose();
		this._notes.dispose();
		this._stylables.dispose();
	}

	void collect(List<UsecaseStatement> statements, int parent) {
		List<UsecaseStatement> t16813_l = statements;
		int t16814_n = t16813_l.length;
		for (int t16815_i = 0; t16815_i < t16814_n; t16815_i++) {
			UsecaseStatement statement = t16813_l[t16815_i];
			{
				UsecaseDirectionStatement? direction = null;
				UsecaseActorStatement? actors = null;
				UsecaseNodeStatement? node = null;
				UsecaseBoundaryStatement? boundary = null;
				UsecaseNoteStatement? note = null;
				UsecaseJsonStatement? json = null;
				UsecaseClassStatement? classes = null;
				UsecaseStyleStatement? style = null;
				UsecaseMetadataStatement? metadata = null;
				UsecaseStatement t16816_s = statement;
				if ((direction = t16816_s is UsecaseDirectionStatement ? t16816_s as UsecaseDirectionStatement : null) != null) {
					this._direction = direction!.direction;
				} else if ((actors = t16816_s is UsecaseActorStatement ? t16816_s as UsecaseActorStatement : null) != null) {
					UsecaseModelBuilderName? first = null;
					List<UsecaseNode> t16817_l = actors!.actors;
					int t16818_n = t16817_l.length;
					for (int t16819_i = 0; t16819_i < t16818_n; t16819_i++) {
						UsecaseNode actor = t16817_l[t16819_i];
						{
							UsecaseModelBuilderName name = this.nameOf(actor);
							first = first ?? name;
							this.addElement(name, true, 0, parent);
						}
					}
					UsecaseRelation? relation = null;
					UsecaseModelBuilderName? t16821_p = null;
					if (((relation = actors!.relation) != null) && ((t16821_p = first) != null)) {
						this.addRelationship(t16821_p!, true, relation!, parent);
					}
				} else if ((node = t16816_s is UsecaseNodeStatement ? t16816_s as UsecaseNodeStatement : null) != null) {
					UsecaseModelBuilderName name = this.nameOf(node!.node);
					bool declared = (node!.relation == null) || UsecaseModelBuilder.declared(node!.node);
					if (declared) {
						int shape = UsecaseModelBuilder.shapeOf(node!.node);
						this.addElement(name, false, ((node!.relation == null) && (shape == 0)) ? 1 : shape, parent);
					}
					UsecaseRelation? relation = null;
					if ((relation = node!.relation) != null) {
						this.addRelationship(name, declared, relation!, parent);
					}
				} else if ((boundary = t16816_s is UsecaseBoundaryStatement ? t16816_s as UsecaseBoundaryStatement : null) != null) {
					UsecaseModelBuilderName name = this.nameOf(boundary!.boundary);
					this._declarations.add(UsecaseModelBuilderDeclaration.ofUsecaseModelBuilderDeclarationKindInt(1, this._boundaries.count));
					this._boundaries.add(name);
					this.collect(boundary!.children, name.id);
					List<UsecaseProperty>? metadata = null;
					if ((metadata = boundary!.boundary.metadata) != null) {
						this._assignments.add(UsecaseModelBuilderAssignment.ofIntList(name.id, metadata!));
					}
				} else if ((note = t16816_s is UsecaseNoteStatement ? t16816_s as UsecaseNoteStatement : null) != null) {
					this._notes.add(UsecaseModelBuilderNoteDraft.ofIntUsecaseText(this.symbolOf(chars(note!.target), 0, note!.target.length), note!.text));
				} else if ((json = t16816_s is UsecaseJsonStatement ? t16816_s as UsecaseJsonStatement : null) != null) {
					int id = this.symbolOf(chars(json!.id), 0, json!.id.length);
					this.recordFirst(id, this._position++);
					this._declarations.add(UsecaseModelBuilderDeclaration.ofUsecaseModelBuilderDeclarationKindInt(2, this._json.count));
					this._json.add(UsecaseModelBuilderJsonDraft.ofUsecaseJsonStatementInt(json!, id));
				} else if ((classes = t16816_s is UsecaseClassStatement ? t16816_s as UsecaseClassStatement : null) != null) {
					List<String> t16824_l = classes!.targets;
					int t16825_n = t16824_l.length;
					for (int t16826_i = 0; t16826_i < t16825_n; t16826_i++) {
						String target = t16824_l[t16826_i];
						{
							this._stylables.add(this.symbolOf(chars(target), 0, target.length));
						}
					}
				} else if ((style = t16816_s is UsecaseStyleStatement ? t16816_s as UsecaseStyleStatement : null) != null) {
					this._stylables.add(this.symbolOf(chars(style!.target), 0, style!.target.length));
				} else if ((metadata = t16816_s is UsecaseMetadataStatement ? t16816_s as UsecaseMetadataStatement : null) != null) {
					String? written = null;
					this._assignments.add(UsecaseModelBuilderAssignment.ofIntList(((written = metadata!.id) != null) ? this.symbolOf(chars(written!), 0, written!.length) : this.generatedSymbolOf(chars((metadata!.name == null) ? "" : metadata!.name!.text), 0, ((metadata!.name == null) ? "" : metadata!.name!.text).length), metadata!.properties));
				}
			}
		}
	}

	void addElement(UsecaseModelBuilderName name, bool actor, int shape, int parent) {
		this._declarations.add(UsecaseModelBuilderDeclaration.ofUsecaseModelBuilderDeclarationKindInt(0, this._elements.count));
		this._elements.add(UsecaseModelBuilderElementDraft.ofUsecaseModelBuilderNameBoolUsecaseModelBuilderShapeInt(name, actor, shape, parent));
	}

	void addRelationship(UsecaseModelBuilderName source, bool sourceDeclared, UsecaseRelation relation, int parent) {
		int edge = -1;
		String? id = null;
		if ((id = relation.id) != null) {
			edge = this.symbolOf(chars(id!), 0, id!.length);
			this._position++;
			this._declarations.add(UsecaseModelBuilderDeclaration.ofUsecaseModelBuilderDeclarationKindInt(3, this._relationships.count));
		}
		UsecaseModelBuilderName target = this.nameOf(relation.target);
		bool declared = UsecaseModelBuilder.declared(relation.target);
		if (declared) {
			this.addElement(target, false, UsecaseModelBuilder.shapeOf(relation.target), parent);
		}
		this._relationships.add(UsecaseModelBuilderRelationshipDraft.ofUsecaseModelBuilderNameBoolUsecaseModelBuilderNameBoolUsecaseRelationInt(source, sourceDeclared, target, declared, relation, edge));
	}

	UsecaseModelBuilderName nameOf(UsecaseNode node) {
		String? written = null;
		int id = ((written = node.id) != null) ? this.symbolOf(chars(written!), 0, written!.length) : this.generatedSymbolOf(chars((node.label == null) ? "" : node.label!.text), 0, ((node.label == null) ? "" : node.label!.text).length);
		int position = this._position++;
		this.recordFirst(id, position);
		UsecaseText? label = node.label;
		return UsecaseModelBuilderName.ofUsecaseNodeIntIntBoolStringBool(node, id, position, node.id == null, (label == null) ? (node.id ?? "") : label!.text, (label == null) ? false : label!.markdown);
	}

	static bool declared(UsecaseNode node) {
		return (((node.id != null) && (node.label != null)) || (node.metadata != null)) || (node.stereotype != null);
	}

	static int shapeOf(UsecaseNode node) {
		return ((node.id == null) || (node.label == null)) ? 0 : (node.square ? 2 : 1);
	}

	int symbolOf(Uint16List id_a, int id_o, int id_n) {
		return this.added(this._ids.getOrAdd(id_a, id_o, id_n));
	}

	int generatedSymbolOf(Uint16List label_a, int label_o, int label_n) {
		return this.added(this._ids.getOrAddGenerated(label_a, label_o, label_n));
	}

	int added(int id) {
		if (id == this._symbols.count) {
			UsecaseModelBuilderSymbol t16830_new = UsecaseModelBuilderSymbol();
			t16830_new.First = 2147483647;
			t16830_new.Parent = -1;
			t16830_new.Business = -1;
			t16830_new.LabelText = "";
			this._symbols.add(t16830_new.copy());
		}
		return id;
	}

	void recordFirst(int id, int position) {
		UsecaseModelBuilderSymbol symbol = this._symbols.getItem(id);
		symbol.First = math.min(symbol.First, position);
	}

	void resolve() {
		int t16834_p = this._declarations.asSpan();
		List<UsecaseModelBuilderDeclaration?> t16831_a = this._declarations._items ?? (const <UsecaseModelBuilderDeclaration?>[]);
		int t16832_o = t16834_p ~/ 67108864;
		int t16833_n = t16834_p % 67108864;
		List<UsecaseModelBuilderDeclaration?> t16835_a = t16831_a;
		int t16836_o = t16832_o;
		int t16837_n = t16833_n;
		for (int t16838_i = 0; t16838_i < t16837_n; t16838_i++) {
			UsecaseModelBuilderDeclaration declaration = t16835_a[t16836_o + t16838_i]!;
			{
				int t16839_s = declaration.kind;
				if (t16839_s == 0) {
					this.collectElement(this._elements.getItem(declaration.index));
				} else if (t16839_s == 1) {
					this.collectBoundary(this._boundaries.getItem(declaration.index));
				} else if (t16839_s == 2) {
					this.registerUnique(this._json.getItem(declaration.index).id, 4);
				} else if (t16839_s == 3) {
					this.registerUnique(this._relationships.getItem(declaration.index).edge, 5);
				}
				if (this._problem != null) {
					return;
				}
			}
		}
		int t16843_p = this._relationships.asSpan();
		List<UsecaseModelBuilderRelationshipDraft?> t16840_a = this._relationships._items ?? (const <UsecaseModelBuilderRelationshipDraft?>[]);
		int t16841_o = t16843_p ~/ 67108864;
		int t16842_n = t16843_p % 67108864;
		List<UsecaseModelBuilderRelationshipDraft?> t16844_a = t16840_a;
		int t16845_o = t16841_o;
		int t16846_n = t16842_n;
		for (int t16847_i = 0; t16847_i < t16846_n; t16847_i++) {
			UsecaseModelBuilderRelationshipDraft relationship = t16844_a[t16845_o + t16847_i]!;
			{
				int source = this.resolveEndpoint(relationship.source, relationship.sourceDeclared);
				int target = this.resolveEndpoint(relationship.target, relationship.targetDeclared);
				if (this._problem != null) {
					return;
				}
				this.validateRelationship(relationship, source, target);
				if (this._problem != null) {
					return;
				}
			}
		}
		int t16851_p = this._assignments.asSpan();
		List<UsecaseModelBuilderAssignment?> t16848_a = this._assignments._items ?? (const <UsecaseModelBuilderAssignment?>[]);
		int t16849_o = t16851_p ~/ 67108864;
		int t16850_n = t16851_p % 67108864;
		List<UsecaseModelBuilderAssignment?> t16852_a = t16848_a;
		int t16853_o = t16849_o;
		int t16854_n = t16850_n;
		for (int t16855_i = 0; t16855_i < t16854_n; t16855_i++) {
			UsecaseModelBuilderAssignment assignment = t16852_a[t16853_o + t16855_i]!;
			{
				this.applyMetadata(assignment);
				if (this._problem != null) {
					return;
				}
			}
		}
		for (int id = 0; (id < this._symbols.count) && (this._problem == null); id++) {
			this.validateElement(id);
		}
		int t16859_p = this._notes.asSpan();
		List<UsecaseModelBuilderNoteDraft?> t16856_a = this._notes._items ?? (const <UsecaseModelBuilderNoteDraft?>[]);
		int t16857_o = t16859_p ~/ 67108864;
		int t16858_n = t16859_p % 67108864;
		List<UsecaseModelBuilderNoteDraft?> t16860_a = t16856_a;
		int t16861_o = t16857_o;
		int t16862_n = t16858_n;
		for (int t16863_i = 0; t16863_i < t16862_n; t16863_i++) {
			UsecaseModelBuilderNoteDraft note = t16860_a[t16861_o + t16863_i]!;
			{
				int kind = this._symbols.getItem(note.target).Kind;
				if (kind == 0) {
					this.refuse("Note target '${this.idText(note.target)}' is unresolved");
				} else if ((!(kind == 1)) && (!(kind == 2))) {
					this.refuse("Note target '${this.idText(note.target)}' must be an actor or use case, not ${UsecaseModelBuilder.kindName(kind)}");
				}
			}
		}
		int t16867_p = this._stylables.asSpan();
		Int32List t16864_a = this._stylables._items ?? emptyI32;
		int t16865_o = t16867_p ~/ 67108864;
		int t16866_n = t16867_p % 67108864;
		Int32List t16868_a = t16864_a;
		int t16869_o = t16865_o;
		int t16870_n = t16866_n;
		for (int t16871_i = 0; t16871_i < t16870_n; t16871_i++) {
			int target = t16868_a[t16869_o + t16871_i];
			{
				if (this._symbols.getItem(target).Kind == 0) {
					this.refuse("Class/style target '${this.idText(target)}' is unresolved or anonymous");
				}
			}
		}
	}

	void collectElement(UsecaseModelBuilderElementDraft draft) {
		int kind = draft.actor ? 1 : 2;
		UsecaseModelBuilderSymbol symbol = this._symbols.getItem(draft.name.id);
		if ((symbol.Kind != 0) && (symbol.Kind != kind)) {
			this.refuse("ID '${this.idText(draft.name.id)}' is declared as both ${UsecaseModelBuilder.kindName(symbol.Kind)} and ${UsecaseModelBuilder.kindName(kind)}");
			return;
		}
		if ((symbol.Kind != 0) && (symbol.Generated || draft.name.generated)) {
			this.refuse("Generated ID '${this.idText(draft.name.id)}' collides with another declaration");
			return;
		}
		if (symbol.Kind == 0) {
			symbol.Kind = kind;
			symbol.Generated = draft.name.generated;
			symbol.LabelText = draft.name.labelText;
			symbol.LabelMarkdown = draft.name.labelMarkdown;
			symbol.Parent = draft.parent;
			symbol.Shape = draft.shape;
			symbol.Stereotype = draft.name.node.stereotype;
			this.applyDeclarationMetadata(symbol, draft.name.id, draft.name.node.metadata);
			return;
		}
		if ((symbol.LabelText != draft.name.labelText) || (symbol.LabelMarkdown != draft.name.labelMarkdown)) {
			this.refuse("ID '${this.idText(draft.name.id)}' has conflicting labels");
		} else if (((draft.shape != 0) && (symbol.Shape != 0)) && (draft.shape != symbol.Shape)) {
			this.refuse("Use case '${this.idText(draft.name.id)}' has conflicting shapes");
		} else if (((draft.parent >= 0) && (symbol.Parent >= 0)) && (draft.parent != symbol.Parent)) {
			this.refuse("Element '${this.idText(draft.name.id)}' belongs to more than one system boundary");
		} else {
			String? stereotype = null;
			if ((((stereotype = draft.name.node.stereotype) != null) && (symbol.Stereotype != null)) && (stereotype! != symbol.Stereotype!)) {
				this.refuse("Element '${this.idText(draft.name.id)}' has conflicting stereotypes");
			}
		}
		if (this._problem != null) {
			return;
		}
		if (symbol.Shape == 0) {
			symbol.Shape = draft.shape;
		}
		if (symbol.Parent < 0) {
			symbol.Parent = draft.parent;
		}
		symbol.Stereotype = symbol.Stereotype ?? draft.name.node.stereotype;
		this.applyDeclarationMetadata(symbol, draft.name.id, draft.name.node.metadata);
	}

	void collectBoundary(UsecaseModelBuilderName draft) {
		UsecaseModelBuilderSymbol symbol = this._symbols.getItem(draft.id);
		if ((symbol.Kind != 0) && (symbol.Kind != 3)) {
			this.refuse("ID '${this.idText(draft.id)}' is declared as both ${UsecaseModelBuilder.kindName(symbol.Kind)} and boundary");
		} else if ((symbol.Kind != 0) && (symbol.Generated || draft.generated)) {
			this.refuse("Generated ID '${this.idText(draft.id)}' collides with another declaration");
		} else if (symbol.Kind == 3) {
			if ((symbol.LabelText != draft.labelText) || (symbol.LabelMarkdown != draft.labelMarkdown)) {
				this.refuse("Boundary '${this.idText(draft.id)}' has conflicting titles");
			}
		} else {
			symbol.Kind = 3;
			symbol.Generated = draft.generated;
			symbol.LabelText = draft.labelText;
			symbol.LabelMarkdown = draft.labelMarkdown;
		}
	}

	void registerUnique(int id, int kind) {
		UsecaseModelBuilderSymbol symbol = this._symbols.getItem(id);
		if (symbol.Kind != 0) {
			this.refuse("ID '${this.idText(id)}' is declared more than once (${UsecaseModelBuilder.kindName(symbol.Kind)} and ${UsecaseModelBuilder.kindName(kind)})");
			return;
		}
		symbol.Kind = kind;
	}

	int resolveEndpoint(UsecaseModelBuilderName endpoint, bool declared) {
		if ((endpoint.node.classes.length > 0) && (!declared)) {
			this.refuse("Relationship endpoint '${this.idText(endpoint.id)}' uses ::: without declaring the node");
			return 0;
		}
		UsecaseModelBuilderSymbol symbol = this._symbols.getItem(endpoint.id);
		if (symbol.Kind == 0) {
			symbol.Kind = 2;
			symbol.Generated = endpoint.generated;
			symbol.LabelText = endpoint.labelText;
			symbol.LabelMarkdown = endpoint.labelMarkdown;
			symbol.Shape = 1;
		}
		return symbol.Kind;
	}

	void validateRelationship(UsecaseModelBuilderRelationshipDraft draft, int source, int target) {
		bool allowed(int kind) => ((kind == 1) || (kind == 2)) || (kind == 4);
		int type = draft.relation.type;
		if (!allowed(source)) {
			this.refuse("Relationship source '${this.idText(draft.source.id)}' cannot be ${UsecaseModelBuilder.kindName(source)}");
		} else if (!allowed(target)) {
			this.refuse("Relationship target '${this.idText(draft.target.id)}' cannot be ${UsecaseModelBuilder.kindName(target)}");
		} else if (((type == 1) || (type == 2)) && ((source != 2) || (target != 2))) {
			this.refuse("${(type == 1) ? "include" : "extend"} relationship requires use-case endpoints");
		} else if ((type == 3) && (((!(source == 1)) && (!(source == 2))) || (source != target))) {
			this.refuse("Generalization requires actor-to-actor or use-case-to-use-case endpoints");
		} else {
			int t16873_p = 0;
			if (((type == 0) && ((source == 4) || (target == 4))) && (((!((t16873_p = draft.relation.arrow) == 0)) && (!(t16873_p == 1))) && (!(t16873_p == 2)))) {
				this.refuse("JSON relationship '${this.idText(draft.source.id)}' to '${this.idText(draft.target.id)}' permits only point, reversed-point, or markerless solid association");
			}
		}
	}

	void applyMetadata(UsecaseModelBuilderAssignment assignment) {
		UsecaseModelBuilderSymbol symbol = this._symbols.getItem(assignment.target);
		int t16874_s = symbol.Kind;
		if (t16874_s == 0) {
			this.refuse("Metadata target '${this.idText(assignment.target)}' is unresolved");
			return;
		} else if (t16874_s == 1) {
			List<UsecaseProperty> t16875_l = assignment.properties;
			int t16876_n = t16875_l.length;
			for (int t16877_i = 0; t16877_i < t16876_n; t16877_i++) {
				UsecaseProperty property = t16875_l[t16877_i];
				{
					this.applyActorProperty(symbol, assignment.target, property, true);
				}
			}
			return;
		} else if (t16874_s == 2) {
			List<UsecaseProperty> t16878_l = assignment.properties;
			int t16879_n = t16878_l.length;
			for (int t16880_i = 0; t16880_i < t16879_n; t16880_i++) {
				UsecaseProperty property = t16878_l[t16880_i];
				{
					if (((property != null) && (property.key == "business")) && (property.flag != null)) {
						bool business = property.flag!;
						symbol.Business = business ? 1 : 0;
					} else {
						this.invalid(assignment.target, symbol.Kind, property);
					}
				}
			}
			return;
		} else if (t16874_s == 3) {
			List<UsecaseProperty> t16882_l = assignment.properties;
			int t16883_n = t16882_l.length;
			for (int t16884_i = 0; t16884_i < t16883_n; t16884_i++) {
				UsecaseProperty property = t16882_l[t16884_i];
				{
					String? t16886_p;
					if (((property != null) && (property.key == "type")) && (((t16886_p = property.value) == "rect") || (t16886_p == "package"))) {
						symbol.Package = property.value! == "package";
					} else {
						this.invalid(assignment.target, symbol.Kind, property);
					}
				}
			}
			return;
		} else if (t16874_s == 5) {
			List<UsecaseProperty> t16887_l = assignment.properties;
			int t16888_n = t16887_l.length;
			for (int t16889_i = 0; t16889_i < t16888_n; t16889_i++) {
				UsecaseProperty property = t16887_l[t16889_i];
				{
					String? t16893_p;
					if ((!(((property != null) && (property.key == "animate")) && (property.flag != null))) && (!(((property != null) && (property.key == "animation")) && (((t16893_p = property.value) == "fast") || (t16893_p == "slow"))))) {
						this.invalid(assignment.target, symbol.Kind, property);
					}
				}
			}
			return;
		} else {
			List<UsecaseProperty> t16894_l = assignment.properties;
			int t16895_n = t16894_l.length;
			for (int t16896_i = 0; t16896_i < t16895_n; t16896_i++) {
				UsecaseProperty property = t16894_l[t16896_i];
				{
					this.invalid(assignment.target, symbol.Kind, property);
				}
			}
			return;
		}
	}

	void applyDeclarationMetadata(UsecaseModelBuilderSymbol symbol, int id, List<UsecaseProperty>? metadata) {
		if (metadata == null) {
			return;
		}
		List<UsecaseProperty> t16897_l = metadata!;
		int t16898_n = t16897_l.length;
		for (int t16899_i = 0; t16899_i < t16898_n; t16899_i++) {
			UsecaseProperty property = t16897_l[t16899_i];
			{
				if (symbol.Kind == 1) {
					this.applyActorProperty(symbol, id, property, false);
				} else if (((property != null) && (property.key == "business")) && (property.flag != null)) {
					bool business = property.flag!;
					if ((symbol.Business >= 0) && (symbol.Business != (business ? 1 : 0))) {
						this.refuse("Use case '${this.idText(id)}' has conflicting business metadata");
					}
					symbol.Business = business ? 1 : 0;
				} else {
					this.invalid(id, symbol.Kind, property);
				}
			}
		}
	}

	void applyActorProperty(UsecaseModelBuilderSymbol symbol, int id, UsecaseProperty property, bool replace) {
		String? t16902_p;
		if (((property != null) && (property.key == "type")) && ((((t16902_p = property.value) == "normal") || (t16902_p == "hollow")) || (t16902_p == "awesome"))) {
			String t16903_s;
			int type = ((t16903_s = property.value!) == "normal") ? 1 : ((t16903_s == "hollow") ? 2 : 3);
			if (((!replace) && (symbol.ActorType != 0)) && (symbol.ActorType != type)) {
				this.refuse("Actor '${this.idText(id)}' has conflicting type metadata");
			}
			symbol.ActorType = type;
		} else {
			String? icon = null;
			if (((property != null) && (property.key == "icon")) && ((icon = property.value) != null)) {
				if (((!replace) && (symbol.Icon != null)) && (symbol.Icon! != icon!)) {
					this.refuse("Actor '${this.idText(id)}' has conflicting icon metadata");
				}
				symbol.Icon = icon!;
			} else if (((property != null) && (property.key == "business")) && (property.flag != null)) {
				bool business = property.flag!;
				if (((!replace) && (symbol.Business >= 0)) && (symbol.Business != (business ? 1 : 0))) {
					this.refuse("Actor '${this.idText(id)}' has conflicting business metadata");
				}
				symbol.Business = business ? 1 : 0;
			} else {
				this.invalid(id, symbol.Kind, property);
			}
		}
	}

	void validateElement(int id) {
		UsecaseModelBuilderSymbol symbol = this._symbols.getItem(id).copy();
		if (symbol.Kind == 1) {
			int t16907_p = 0;
			if ((symbol.Icon != null) && ((!((t16907_p = symbol.ActorType) == 0)) && (!(t16907_p == 1)))) {
				this.refuse("Actor '${this.idText(id)}' cannot combine icon with type '${UsecaseModelBuilder.actorTypeName(symbol.ActorType)}'");
			} else if ((symbol.Business == 1) && ((symbol.Icon != null) || (symbol.ActorType == 3))) {
				this.refuse("Business actor '${this.idText(id)}' must use normal or hollow geometry");
			}
		} else if (((symbol.Kind == 2) && (symbol.Shape == 2)) && (symbol.Business == 1)) {
			this.refuse("Rectangular use case '${this.idText(id)}' cannot be a business use case");
		}
	}

	void invalid(int id, int kind, UsecaseProperty property) {
		this.refuse("Metadata property '${property.key}' is invalid for ${UsecaseModelBuilder.kindName(kind)} '${this.idText(id)}'");
	}

	void refuse(String message) {
		this._problem = this._problem ?? message;
	}

	String idText(int id) {
		(Uint16List, int, int) t16911_r = this._ids.getItem(id);
		Uint16List t16908_a = t16911_r.$1;
		int t16909_o = t16911_r.$2;
		int t16910_n = t16911_r.$3;
		return String.fromCharCodes(t16908_a, t16909_o, t16909_o + t16910_n);
	}

	static String kindName(int kind) {
		return (kind == 1) ? "actor" : ((kind == 2) ? "usecase" : ((kind == 3) ? "boundary" : ((kind == 4) ? "json" : "edge")));
	}

	static String actorTypeName(int type) {
		return (type == 2) ? "hollow" : ((type == 3) ? "awesome" : "normal");
	}

	UsecaseDb materialize(UsecaseDocument document) {
		void addUnique(List<String> target, List<String> values) {
			List<String> t16912_l = values;
			int t16913_n = t16912_l.length;
			for (int t16914_i = 0; t16914_i < t16913_n; t16914_i++) {
				String value = t16912_l[t16914_i];
				{
					if (!target.contains(value)) {
						target.add(value);
					}
				}
			}
		}
		UsecaseDb db = UsecaseDb();
		int? t16915_s;
		db.direction = ((((t16915_s = this._direction) != null) && (t16915_s! == 0)) || ((t16915_s != null) && (t16915_s! == 1))) ? "TB" : (((t16915_s != null) && (t16915_s! == 2)) ? "BT" : (((t16915_s != null) && (t16915_s! == 4)) ? "RL" : "LR"));
		int symbolCount = this._symbols.count;
		List<String?> ids = List<String?>.filled(symbolCount, null);
		List<List<String>?> classes = List<List<String>?>.filled(symbolCount, null);
		List<String> classesFn(int id) => classes[id] = classes[id] ?? (<String>[]);
		List<List<String>?> styles = List<List<String>?>.filled(symbolCount, null);
		List<String> stylesFn(int id) => styles[id] = styles[id] ?? (<String>[]);
		for (int id = 0; id < symbolCount; id++) {
			(Uint16List, int, int) t16919_r = this._ids.getItem(id);
			Uint16List t16916_a = t16919_r.$1;
			int t16917_o = t16919_r.$2;
			int t16918_n = t16919_r.$3;
			ids[id] = String.fromCharCodes(t16916_a, t16917_o, t16917_o + t16918_n);
		}
		List<List<String>?> members = List<List<String>?>.filled(symbolCount, null);
		int t16923_p = this._declarations.asSpan();
		List<UsecaseModelBuilderDeclaration?> t16920_a = this._declarations._items ?? (const <UsecaseModelBuilderDeclaration?>[]);
		int t16921_o = t16923_p ~/ 67108864;
		int t16922_n = t16923_p % 67108864;
		List<UsecaseModelBuilderDeclaration?> t16924_a = t16920_a;
		int t16925_o = t16921_o;
		int t16926_n = t16922_n;
		for (int t16927_i = 0; t16927_i < t16926_n; t16927_i++) {
			UsecaseModelBuilderDeclaration declaration = t16924_a[t16925_o + t16927_i]!;
			{
				int t16928_s = declaration.kind;
				if (t16928_s == 0) {
					addUnique(classesFn(this._elements.getItem(declaration.index).name.id), this._elements.getItem(declaration.index).name.node.classes);
				} else if (t16928_s == 1) {
					addUnique(classesFn(this._boundaries.getItem(declaration.index).id), this._boundaries.getItem(declaration.index).node.classes);
				} else if (t16928_s == 2) {
					addUnique(classesFn(this._json.getItem(declaration.index).id), this._json.getItem(declaration.index).statement.classes);
				}
			}
		}
		int t16932_p = this._elements.asSpan();
		List<UsecaseModelBuilderElementDraft?> t16929_a = this._elements._items ?? (const <UsecaseModelBuilderElementDraft?>[]);
		int t16930_o = t16932_p ~/ 67108864;
		int t16931_n = t16932_p % 67108864;
		List<UsecaseModelBuilderElementDraft?> t16933_a = t16929_a;
		int t16934_o = t16930_o;
		int t16935_n = t16931_n;
		for (int t16936_i = 0; t16936_i < t16935_n; t16936_i++) {
			UsecaseModelBuilderElementDraft element = t16933_a[t16934_o + t16936_i]!;
			{
				if (element.parent >= 0) {
					List<String> list = members[element.parent] = members[element.parent] ?? (<String>[]);
					if (!list.contains(ids[element.name.id]!)) {
						list.add(ids[element.name.id]!);
					}
				}
			}
		}
		List<UsecaseStatement> t16937_l = document.statements;
		int t16938_n = t16937_l.length;
		for (int t16939_i = 0; t16939_i < t16938_n; t16939_i++) {
			UsecaseStatement statement = t16937_l[t16939_i];
			{
				UsecaseClassStatement? assignment = null;
				UsecaseClassDefStatement? definition = null;
				UsecaseStatement t16940_s = statement;
				if ((assignment = t16940_s is UsecaseClassStatement ? t16940_s as UsecaseClassStatement : null) != null) {
					List<String> t16941_l = assignment!.targets;
					int t16942_n = t16941_l.length;
					for (int t16943_i = 0; t16943_i < t16942_n; t16943_i++) {
						String target = t16941_l[t16943_i];
						{
							addUnique(classesFn(this._ids.indexOf(chars(target), 0, target.length)), assignment!.classes);
						}
					}
				} else if ((definition = t16940_s is UsecaseClassDefStatement ? t16940_s as UsecaseClassDefStatement : null) != null) {
					List<String> t16944_l = definition!.names;
					int t16945_n = t16944_l.length;
					for (int t16946_i = 0; t16946_i < t16945_n; t16946_i++) {
						String name = t16944_l[t16946_i];
						{
							db.classDefs[name] = <String>[...definition!.styles];
						}
					}
				}
			}
		}
		List<UsecaseStatement> t16947_l = document.statements;
		int t16948_n = t16947_l.length;
		for (int t16949_i = 0; t16949_i < t16948_n; t16949_i++) {
			UsecaseStatement statement = t16947_l[t16949_i];
			{
				UsecaseStyleStatement? style = null;
				if ((style = statement is UsecaseStyleStatement ? statement as UsecaseStyleStatement : null) != null) {
					listAddRange(stylesFn(this._ids.indexOf(chars(style!.target), 0, style!.target.length)), style!.styles);
				}
			}
		}
		List<int> order = <int>[];
		for (int id = 0; id < symbolCount; id++) {
			order.add(id);
		}
		Int32List firsts = Int32List(symbolCount);
		for (int id = 0; id < symbolCount; id++) {
			firsts[id] = this._symbols.getItem(id).First;
		}
		order.sort((int a, int b) {
			int byFirst = firsts[a].compareTo(firsts[b]);
			return (byFirst != 0) ? byFirst : a.compareTo(b);
		});
		List<int> t16950_l = order;
		int t16951_n = t16950_l.length;
		for (int t16952_i = 0; t16952_i < t16951_n; t16952_i++) {
			int id = t16950_l[t16952_i];
			{
				UsecaseModelBuilderSymbol symbol = this._symbols.getItem(id).copy();
				UsecaseText label = UsecaseText(symbol.LabelText, symbol.LabelMarkdown);
				String? parent = (symbol.Parent >= 0) ? ids[symbol.Parent]! : null;
				int t16953_s = symbol.Kind;
				if (t16953_s == 1) {
					db.actors.add(UsecaseDbActor(ids[id]!, label, (symbol.Icon != null) ? "icon" : UsecaseModelBuilder.actorTypeName(symbol.ActorType), symbol.Icon, symbol.Business == 1, symbol.Stereotype, parent, classesFn(id), stylesFn(id)));
				} else if (t16953_s == 2) {
					db.useCases.add(UsecaseDbUseCase(ids[id]!, label, (symbol.Shape == 2) ? "rect" : "ellipse", symbol.Business == 1, symbol.Stereotype, parent, classesFn(id), stylesFn(id)));
				} else if (t16953_s == 3) {
					db.boundaries.add(UsecaseDbBoundary(ids[id]!, label, symbol.Package ? "package" : "rect", members[id] ?? (<String>[]), classesFn(id), stylesFn(id)));
				}
			}
		}
		List<int> t16954_l = order;
		int t16955_n = t16954_l.length;
		for (int t16956_i = 0; t16956_i < t16955_n; t16956_i++) {
			int id = t16954_l[t16956_i];
			{
				if (this._symbols.getItem(id).Kind == 4) {
					UsecaseModelBuilderJsonDraft json = this.jsonDraftOf(id);
					db.jsonNodes.add(UsecaseDbJson(ids[id]!, UsecaseJson.rows(json.statement.json), classesFn(id), stylesFn(id)));
				}
			}
		}
		int anonymous = 0;
		int t16960_p = this._relationships.asSpan();
		List<UsecaseModelBuilderRelationshipDraft?> t16957_a = this._relationships._items ?? (const <UsecaseModelBuilderRelationshipDraft?>[]);
		int t16958_o = t16960_p ~/ 67108864;
		int t16959_n = t16960_p % 67108864;
		List<UsecaseModelBuilderRelationshipDraft?> t16961_a = t16957_a;
		int t16962_o = t16958_o;
		int t16963_n = t16959_n;
		for (int t16964_i = 0; t16964_i < t16963_n; t16964_i++) {
			UsecaseModelBuilderRelationshipDraft draft = t16961_a[t16962_o + t16964_i]!;
			{
				UsecaseRelation relation = draft.relation;
				bool animate = false;
				String? animation = null;
				if (draft.edge >= 0) {
					int t16968_p = this._assignments.asSpan();
					List<UsecaseModelBuilderAssignment?> t16965_a = this._assignments._items ?? (const <UsecaseModelBuilderAssignment?>[]);
					int t16966_o = t16968_p ~/ 67108864;
					int t16967_n = t16968_p % 67108864;
					List<UsecaseModelBuilderAssignment?> t16969_a = t16965_a;
					int t16970_o = t16966_o;
					int t16971_n = t16967_n;
					for (int t16972_i = 0; t16972_i < t16971_n; t16972_i++) {
						UsecaseModelBuilderAssignment assignment = t16969_a[t16970_o + t16972_i]!;
						{
							if (assignment.target != draft.edge) {
								continue;
							}
							List<UsecaseProperty> t16973_l = assignment.properties;
							int t16974_n = t16973_l.length;
							for (int t16975_i = 0; t16975_i < t16974_n; t16975_i++) {
								UsecaseProperty property = t16973_l[t16975_i];
								{
									if (((property != null) && (property.key == "animate")) && (property.flag != null)) {
										animate = property.flag!;
									} else {
										String? speed = null;
										if (((property != null) && (property.key == "animation")) && ((speed = property.value) != null)) {
											animation = speed!;
											animate = true;
										}
									}
								}
							}
						}
					}
				}
				int t16979_s;
				UsecaseText? label = ((t16979_s = relation.type) == 1) ? (UsecaseText("include", false)) : ((t16979_s == 2) ? (UsecaseText("extend", false)) : ((t16979_s == 3) ? null : relation.label));
				int arrow = (relation.type == 0) ? relation.arrow : 0;
				int minlen = (relation.type == 0) ? relation.length : 1;
				db.relationships.add(UsecaseDbRelationship((draft.edge >= 0) ? ids[draft.edge]! : "edge-${anonymous++}", draft.edge >= 0, ids[draft.source.id]!, ids[draft.target.id]!, relation.type, arrow, label, minlen, animate || (animation != null), animation, (draft.edge >= 0) ? classesFn(draft.edge) : (<String>[]), (draft.edge >= 0) ? stylesFn(draft.edge) : (<String>[])));
			}
		}
		int noteCount = 0;
		int t16983_p = this._notes.asSpan();
		List<UsecaseModelBuilderNoteDraft?> t16980_a = this._notes._items ?? (const <UsecaseModelBuilderNoteDraft?>[]);
		int t16981_o = t16983_p ~/ 67108864;
		int t16982_n = t16983_p % 67108864;
		List<UsecaseModelBuilderNoteDraft?> t16984_a = t16980_a;
		int t16985_o = t16981_o;
		int t16986_n = t16982_n;
		for (int t16987_i = 0; t16987_i < t16986_n; t16987_i++) {
			UsecaseModelBuilderNoteDraft note = t16984_a[t16985_o + t16987_i]!;
			{
				db.notes.add(UsecaseDbNote("note-${noteCount++}", ids[note.target]!, note.text));
			}
		}
		return db;
	}

	UsecaseModelBuilderJsonDraft jsonDraftOf(int id) {
		int t16991_p = this._json.asSpan();
		List<UsecaseModelBuilderJsonDraft?> t16988_a = this._json._items ?? (const <UsecaseModelBuilderJsonDraft?>[]);
		int t16989_o = t16991_p ~/ 67108864;
		int t16990_n = t16991_p % 67108864;
		List<UsecaseModelBuilderJsonDraft?> t16992_a = t16988_a;
		int t16993_o = t16989_o;
		int t16994_n = t16990_n;
		for (int t16995_i = 0; t16995_i < t16994_n; t16995_i++) {
			UsecaseModelBuilderJsonDraft json = t16992_a[t16993_o + t16995_i]!;
			{
				if (json.id == id) {
					return json;
				}
			}
		}
		throw StateError("Sequence contains no matching element");
	}
}
