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
		List<UsecaseStatement> t16646_l = statements;
		int t16647_n = t16646_l.length;
		for (int t16648_i = 0; t16648_i < t16647_n; t16648_i++) {
			UsecaseStatement statement = t16646_l[t16648_i];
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
				UsecaseStatement t16649_s = statement;
				if ((direction = t16649_s is UsecaseDirectionStatement ? t16649_s as UsecaseDirectionStatement : null) != null) {
					this._direction = direction!.direction;
				} else if ((actors = t16649_s is UsecaseActorStatement ? t16649_s as UsecaseActorStatement : null) != null) {
					UsecaseModelBuilderName? first = null;
					List<UsecaseNode> t16650_l = actors!.actors;
					int t16651_n = t16650_l.length;
					for (int t16652_i = 0; t16652_i < t16651_n; t16652_i++) {
						UsecaseNode actor = t16650_l[t16652_i];
						{
							UsecaseModelBuilderName name = this.nameOf(actor);
							first = first ?? name;
							this.addElement(name, true, 0, parent);
						}
					}
					UsecaseRelation? relation = null;
					UsecaseModelBuilderName? t16654_p = null;
					if (((relation = actors!.relation) != null) && ((t16654_p = first) != null)) {
						this.addRelationship(t16654_p!, true, relation!, parent);
					}
				} else if ((node = t16649_s is UsecaseNodeStatement ? t16649_s as UsecaseNodeStatement : null) != null) {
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
				} else if ((boundary = t16649_s is UsecaseBoundaryStatement ? t16649_s as UsecaseBoundaryStatement : null) != null) {
					UsecaseModelBuilderName name = this.nameOf(boundary!.boundary);
					this._declarations.add(UsecaseModelBuilderDeclaration.ofUsecaseModelBuilderDeclarationKindInt(1, this._boundaries.count));
					this._boundaries.add(name);
					this.collect(boundary!.children, name.id);
					List<UsecaseProperty>? metadata = null;
					if ((metadata = boundary!.boundary.metadata) != null) {
						this._assignments.add(UsecaseModelBuilderAssignment.ofIntList(name.id, metadata!));
					}
				} else if ((note = t16649_s is UsecaseNoteStatement ? t16649_s as UsecaseNoteStatement : null) != null) {
					this._notes.add(UsecaseModelBuilderNoteDraft.ofIntUsecaseText(this.symbolOf(chars(note!.target), 0, note!.target.length), note!.text));
				} else if ((json = t16649_s is UsecaseJsonStatement ? t16649_s as UsecaseJsonStatement : null) != null) {
					int id = this.symbolOf(chars(json!.id), 0, json!.id.length);
					this.recordFirst(id, this._position++);
					this._declarations.add(UsecaseModelBuilderDeclaration.ofUsecaseModelBuilderDeclarationKindInt(2, this._json.count));
					this._json.add(UsecaseModelBuilderJsonDraft.ofUsecaseJsonStatementInt(json!, id));
				} else if ((classes = t16649_s is UsecaseClassStatement ? t16649_s as UsecaseClassStatement : null) != null) {
					List<String> t16657_l = classes!.targets;
					int t16658_n = t16657_l.length;
					for (int t16659_i = 0; t16659_i < t16658_n; t16659_i++) {
						String target = t16657_l[t16659_i];
						{
							this._stylables.add(this.symbolOf(chars(target), 0, target.length));
						}
					}
				} else if ((style = t16649_s is UsecaseStyleStatement ? t16649_s as UsecaseStyleStatement : null) != null) {
					this._stylables.add(this.symbolOf(chars(style!.target), 0, style!.target.length));
				} else if ((metadata = t16649_s is UsecaseMetadataStatement ? t16649_s as UsecaseMetadataStatement : null) != null) {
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
			UsecaseModelBuilderSymbol t16663_new = UsecaseModelBuilderSymbol();
			t16663_new.First = 2147483647;
			t16663_new.Parent = -1;
			t16663_new.Business = -1;
			t16663_new.LabelText = "";
			this._symbols.add(t16663_new.copy());
		}
		return id;
	}

	void recordFirst(int id, int position) {
		UsecaseModelBuilderSymbol symbol = this._symbols.getItem(id);
		symbol.First = math.min(symbol.First, position);
	}

	void resolve() {
		int t16667_p = this._declarations.asSpan();
		List<UsecaseModelBuilderDeclaration?> t16664_a = this._declarations._items ?? (const <UsecaseModelBuilderDeclaration?>[]);
		int t16665_o = t16667_p ~/ 67108864;
		int t16666_n = t16667_p % 67108864;
		List<UsecaseModelBuilderDeclaration?> t16668_a = t16664_a;
		int t16669_o = t16665_o;
		int t16670_n = t16666_n;
		for (int t16671_i = 0; t16671_i < t16670_n; t16671_i++) {
			UsecaseModelBuilderDeclaration declaration = t16668_a[t16669_o + t16671_i]!;
			{
				int t16672_s = declaration.kind;
				if (t16672_s == 0) {
					this.collectElement(this._elements.getItem(declaration.index));
				} else if (t16672_s == 1) {
					this.collectBoundary(this._boundaries.getItem(declaration.index));
				} else if (t16672_s == 2) {
					this.registerUnique(this._json.getItem(declaration.index).id, 4);
				} else if (t16672_s == 3) {
					this.registerUnique(this._relationships.getItem(declaration.index).edge, 5);
				}
				if (this._problem != null) {
					return;
				}
			}
		}
		int t16676_p = this._relationships.asSpan();
		List<UsecaseModelBuilderRelationshipDraft?> t16673_a = this._relationships._items ?? (const <UsecaseModelBuilderRelationshipDraft?>[]);
		int t16674_o = t16676_p ~/ 67108864;
		int t16675_n = t16676_p % 67108864;
		List<UsecaseModelBuilderRelationshipDraft?> t16677_a = t16673_a;
		int t16678_o = t16674_o;
		int t16679_n = t16675_n;
		for (int t16680_i = 0; t16680_i < t16679_n; t16680_i++) {
			UsecaseModelBuilderRelationshipDraft relationship = t16677_a[t16678_o + t16680_i]!;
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
		int t16684_p = this._assignments.asSpan();
		List<UsecaseModelBuilderAssignment?> t16681_a = this._assignments._items ?? (const <UsecaseModelBuilderAssignment?>[]);
		int t16682_o = t16684_p ~/ 67108864;
		int t16683_n = t16684_p % 67108864;
		List<UsecaseModelBuilderAssignment?> t16685_a = t16681_a;
		int t16686_o = t16682_o;
		int t16687_n = t16683_n;
		for (int t16688_i = 0; t16688_i < t16687_n; t16688_i++) {
			UsecaseModelBuilderAssignment assignment = t16685_a[t16686_o + t16688_i]!;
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
		int t16692_p = this._notes.asSpan();
		List<UsecaseModelBuilderNoteDraft?> t16689_a = this._notes._items ?? (const <UsecaseModelBuilderNoteDraft?>[]);
		int t16690_o = t16692_p ~/ 67108864;
		int t16691_n = t16692_p % 67108864;
		List<UsecaseModelBuilderNoteDraft?> t16693_a = t16689_a;
		int t16694_o = t16690_o;
		int t16695_n = t16691_n;
		for (int t16696_i = 0; t16696_i < t16695_n; t16696_i++) {
			UsecaseModelBuilderNoteDraft note = t16693_a[t16694_o + t16696_i]!;
			{
				int kind = this._symbols.getItem(note.target).Kind;
				if (kind == 0) {
					this.refuse("Note target '${this.idText(note.target)}' is unresolved");
				} else if ((!(kind == 1)) && (!(kind == 2))) {
					this.refuse("Note target '${this.idText(note.target)}' must be an actor or use case, not ${UsecaseModelBuilder.kindName(kind)}");
				}
			}
		}
		int t16700_p = this._stylables.asSpan();
		Int32List t16697_a = this._stylables._items ?? emptyI32;
		int t16698_o = t16700_p ~/ 67108864;
		int t16699_n = t16700_p % 67108864;
		Int32List t16701_a = t16697_a;
		int t16702_o = t16698_o;
		int t16703_n = t16699_n;
		for (int t16704_i = 0; t16704_i < t16703_n; t16704_i++) {
			int target = t16701_a[t16702_o + t16704_i];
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
			int t16706_p = 0;
			if (((type == 0) && ((source == 4) || (target == 4))) && (((!((t16706_p = draft.relation.arrow) == 0)) && (!(t16706_p == 1))) && (!(t16706_p == 2)))) {
				this.refuse("JSON relationship '${this.idText(draft.source.id)}' to '${this.idText(draft.target.id)}' permits only point, reversed-point, or markerless solid association");
			}
		}
	}

	void applyMetadata(UsecaseModelBuilderAssignment assignment) {
		UsecaseModelBuilderSymbol symbol = this._symbols.getItem(assignment.target);
		int t16707_s = symbol.Kind;
		if (t16707_s == 0) {
			this.refuse("Metadata target '${this.idText(assignment.target)}' is unresolved");
			return;
		} else if (t16707_s == 1) {
			List<UsecaseProperty> t16708_l = assignment.properties;
			int t16709_n = t16708_l.length;
			for (int t16710_i = 0; t16710_i < t16709_n; t16710_i++) {
				UsecaseProperty property = t16708_l[t16710_i];
				{
					this.applyActorProperty(symbol, assignment.target, property, true);
				}
			}
			return;
		} else if (t16707_s == 2) {
			List<UsecaseProperty> t16711_l = assignment.properties;
			int t16712_n = t16711_l.length;
			for (int t16713_i = 0; t16713_i < t16712_n; t16713_i++) {
				UsecaseProperty property = t16711_l[t16713_i];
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
		} else if (t16707_s == 3) {
			List<UsecaseProperty> t16715_l = assignment.properties;
			int t16716_n = t16715_l.length;
			for (int t16717_i = 0; t16717_i < t16716_n; t16717_i++) {
				UsecaseProperty property = t16715_l[t16717_i];
				{
					String? t16719_p;
					if (((property != null) && (property.key == "type")) && (((t16719_p = property.value) == "rect") || (t16719_p == "package"))) {
						symbol.Package = property.value! == "package";
					} else {
						this.invalid(assignment.target, symbol.Kind, property);
					}
				}
			}
			return;
		} else if (t16707_s == 5) {
			List<UsecaseProperty> t16720_l = assignment.properties;
			int t16721_n = t16720_l.length;
			for (int t16722_i = 0; t16722_i < t16721_n; t16722_i++) {
				UsecaseProperty property = t16720_l[t16722_i];
				{
					String? t16726_p;
					if ((!(((property != null) && (property.key == "animate")) && (property.flag != null))) && (!(((property != null) && (property.key == "animation")) && (((t16726_p = property.value) == "fast") || (t16726_p == "slow"))))) {
						this.invalid(assignment.target, symbol.Kind, property);
					}
				}
			}
			return;
		} else {
			List<UsecaseProperty> t16727_l = assignment.properties;
			int t16728_n = t16727_l.length;
			for (int t16729_i = 0; t16729_i < t16728_n; t16729_i++) {
				UsecaseProperty property = t16727_l[t16729_i];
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
		List<UsecaseProperty> t16730_l = metadata!;
		int t16731_n = t16730_l.length;
		for (int t16732_i = 0; t16732_i < t16731_n; t16732_i++) {
			UsecaseProperty property = t16730_l[t16732_i];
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
		String? t16735_p;
		if (((property != null) && (property.key == "type")) && ((((t16735_p = property.value) == "normal") || (t16735_p == "hollow")) || (t16735_p == "awesome"))) {
			String t16736_s;
			int type = ((t16736_s = property.value!) == "normal") ? 1 : ((t16736_s == "hollow") ? 2 : 3);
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
			int t16740_p = 0;
			if ((symbol.Icon != null) && ((!((t16740_p = symbol.ActorType) == 0)) && (!(t16740_p == 1)))) {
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
		(Uint16List, int, int) t16744_r = this._ids.getItem(id);
		Uint16List t16741_a = t16744_r.$1;
		int t16742_o = t16744_r.$2;
		int t16743_n = t16744_r.$3;
		return String.fromCharCodes(t16741_a, t16742_o, t16742_o + t16743_n);
	}

	static String kindName(int kind) {
		return (kind == 1) ? "actor" : ((kind == 2) ? "usecase" : ((kind == 3) ? "boundary" : ((kind == 4) ? "json" : "edge")));
	}

	static String actorTypeName(int type) {
		return (type == 2) ? "hollow" : ((type == 3) ? "awesome" : "normal");
	}

	UsecaseDb materialize(UsecaseDocument document) {
		void addUnique(List<String> target, List<String> values) {
			List<String> t16745_l = values;
			int t16746_n = t16745_l.length;
			for (int t16747_i = 0; t16747_i < t16746_n; t16747_i++) {
				String value = t16745_l[t16747_i];
				{
					if (!target.contains(value)) {
						target.add(value);
					}
				}
			}
		}
		UsecaseDb db = UsecaseDb();
		int? t16748_s;
		db.direction = ((((t16748_s = this._direction) != null) && (t16748_s! == 0)) || ((t16748_s != null) && (t16748_s! == 1))) ? "TB" : (((t16748_s != null) && (t16748_s! == 2)) ? "BT" : (((t16748_s != null) && (t16748_s! == 4)) ? "RL" : "LR"));
		int symbolCount = this._symbols.count;
		List<String?> ids = List<String?>.filled(symbolCount, null);
		List<List<String>?> classes = List<List<String>?>.filled(symbolCount, null);
		List<String> classesFn(int id) => classes[id] = classes[id] ?? (<String>[]);
		List<List<String>?> styles = List<List<String>?>.filled(symbolCount, null);
		List<String> stylesFn(int id) => styles[id] = styles[id] ?? (<String>[]);
		for (int id = 0; id < symbolCount; id++) {
			(Uint16List, int, int) t16752_r = this._ids.getItem(id);
			Uint16List t16749_a = t16752_r.$1;
			int t16750_o = t16752_r.$2;
			int t16751_n = t16752_r.$3;
			ids[id] = String.fromCharCodes(t16749_a, t16750_o, t16750_o + t16751_n);
		}
		List<List<String>?> members = List<List<String>?>.filled(symbolCount, null);
		int t16756_p = this._declarations.asSpan();
		List<UsecaseModelBuilderDeclaration?> t16753_a = this._declarations._items ?? (const <UsecaseModelBuilderDeclaration?>[]);
		int t16754_o = t16756_p ~/ 67108864;
		int t16755_n = t16756_p % 67108864;
		List<UsecaseModelBuilderDeclaration?> t16757_a = t16753_a;
		int t16758_o = t16754_o;
		int t16759_n = t16755_n;
		for (int t16760_i = 0; t16760_i < t16759_n; t16760_i++) {
			UsecaseModelBuilderDeclaration declaration = t16757_a[t16758_o + t16760_i]!;
			{
				int t16761_s = declaration.kind;
				if (t16761_s == 0) {
					addUnique(classesFn(this._elements.getItem(declaration.index).name.id), this._elements.getItem(declaration.index).name.node.classes);
				} else if (t16761_s == 1) {
					addUnique(classesFn(this._boundaries.getItem(declaration.index).id), this._boundaries.getItem(declaration.index).node.classes);
				} else if (t16761_s == 2) {
					addUnique(classesFn(this._json.getItem(declaration.index).id), this._json.getItem(declaration.index).statement.classes);
				}
			}
		}
		int t16765_p = this._elements.asSpan();
		List<UsecaseModelBuilderElementDraft?> t16762_a = this._elements._items ?? (const <UsecaseModelBuilderElementDraft?>[]);
		int t16763_o = t16765_p ~/ 67108864;
		int t16764_n = t16765_p % 67108864;
		List<UsecaseModelBuilderElementDraft?> t16766_a = t16762_a;
		int t16767_o = t16763_o;
		int t16768_n = t16764_n;
		for (int t16769_i = 0; t16769_i < t16768_n; t16769_i++) {
			UsecaseModelBuilderElementDraft element = t16766_a[t16767_o + t16769_i]!;
			{
				if (element.parent >= 0) {
					List<String> list = members[element.parent] = members[element.parent] ?? (<String>[]);
					if (!list.contains(ids[element.name.id]!)) {
						list.add(ids[element.name.id]!);
					}
				}
			}
		}
		List<UsecaseStatement> t16770_l = document.statements;
		int t16771_n = t16770_l.length;
		for (int t16772_i = 0; t16772_i < t16771_n; t16772_i++) {
			UsecaseStatement statement = t16770_l[t16772_i];
			{
				UsecaseClassStatement? assignment = null;
				UsecaseClassDefStatement? definition = null;
				UsecaseStatement t16773_s = statement;
				if ((assignment = t16773_s is UsecaseClassStatement ? t16773_s as UsecaseClassStatement : null) != null) {
					List<String> t16774_l = assignment!.targets;
					int t16775_n = t16774_l.length;
					for (int t16776_i = 0; t16776_i < t16775_n; t16776_i++) {
						String target = t16774_l[t16776_i];
						{
							addUnique(classesFn(this._ids.indexOf(chars(target), 0, target.length)), assignment!.classes);
						}
					}
				} else if ((definition = t16773_s is UsecaseClassDefStatement ? t16773_s as UsecaseClassDefStatement : null) != null) {
					List<String> t16777_l = definition!.names;
					int t16778_n = t16777_l.length;
					for (int t16779_i = 0; t16779_i < t16778_n; t16779_i++) {
						String name = t16777_l[t16779_i];
						{
							db.classDefs[name] = <String>[...definition!.styles];
						}
					}
				}
			}
		}
		List<UsecaseStatement> t16780_l = document.statements;
		int t16781_n = t16780_l.length;
		for (int t16782_i = 0; t16782_i < t16781_n; t16782_i++) {
			UsecaseStatement statement = t16780_l[t16782_i];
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
		List<int> t16783_l = order;
		int t16784_n = t16783_l.length;
		for (int t16785_i = 0; t16785_i < t16784_n; t16785_i++) {
			int id = t16783_l[t16785_i];
			{
				UsecaseModelBuilderSymbol symbol = this._symbols.getItem(id).copy();
				UsecaseText label = UsecaseText(symbol.LabelText, symbol.LabelMarkdown);
				String? parent = (symbol.Parent >= 0) ? ids[symbol.Parent]! : null;
				int t16786_s = symbol.Kind;
				if (t16786_s == 1) {
					db.actors.add(UsecaseDbActor(ids[id]!, label, (symbol.Icon != null) ? "icon" : UsecaseModelBuilder.actorTypeName(symbol.ActorType), symbol.Icon, symbol.Business == 1, symbol.Stereotype, parent, classesFn(id), stylesFn(id)));
				} else if (t16786_s == 2) {
					db.useCases.add(UsecaseDbUseCase(ids[id]!, label, (symbol.Shape == 2) ? "rect" : "ellipse", symbol.Business == 1, symbol.Stereotype, parent, classesFn(id), stylesFn(id)));
				} else if (t16786_s == 3) {
					db.boundaries.add(UsecaseDbBoundary(ids[id]!, label, symbol.Package ? "package" : "rect", members[id] ?? (<String>[]), classesFn(id), stylesFn(id)));
				}
			}
		}
		List<int> t16787_l = order;
		int t16788_n = t16787_l.length;
		for (int t16789_i = 0; t16789_i < t16788_n; t16789_i++) {
			int id = t16787_l[t16789_i];
			{
				if (this._symbols.getItem(id).Kind == 4) {
					UsecaseModelBuilderJsonDraft json = this.jsonDraftOf(id);
					db.jsonNodes.add(UsecaseDbJson(ids[id]!, UsecaseJson.rows(json.statement.json), classesFn(id), stylesFn(id)));
				}
			}
		}
		int anonymous = 0;
		int t16793_p = this._relationships.asSpan();
		List<UsecaseModelBuilderRelationshipDraft?> t16790_a = this._relationships._items ?? (const <UsecaseModelBuilderRelationshipDraft?>[]);
		int t16791_o = t16793_p ~/ 67108864;
		int t16792_n = t16793_p % 67108864;
		List<UsecaseModelBuilderRelationshipDraft?> t16794_a = t16790_a;
		int t16795_o = t16791_o;
		int t16796_n = t16792_n;
		for (int t16797_i = 0; t16797_i < t16796_n; t16797_i++) {
			UsecaseModelBuilderRelationshipDraft draft = t16794_a[t16795_o + t16797_i]!;
			{
				UsecaseRelation relation = draft.relation;
				bool animate = false;
				String? animation = null;
				if (draft.edge >= 0) {
					int t16801_p = this._assignments.asSpan();
					List<UsecaseModelBuilderAssignment?> t16798_a = this._assignments._items ?? (const <UsecaseModelBuilderAssignment?>[]);
					int t16799_o = t16801_p ~/ 67108864;
					int t16800_n = t16801_p % 67108864;
					List<UsecaseModelBuilderAssignment?> t16802_a = t16798_a;
					int t16803_o = t16799_o;
					int t16804_n = t16800_n;
					for (int t16805_i = 0; t16805_i < t16804_n; t16805_i++) {
						UsecaseModelBuilderAssignment assignment = t16802_a[t16803_o + t16805_i]!;
						{
							if (assignment.target != draft.edge) {
								continue;
							}
							List<UsecaseProperty> t16806_l = assignment.properties;
							int t16807_n = t16806_l.length;
							for (int t16808_i = 0; t16808_i < t16807_n; t16808_i++) {
								UsecaseProperty property = t16806_l[t16808_i];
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
				int t16812_s;
				UsecaseText? label = ((t16812_s = relation.type) == 1) ? (UsecaseText("include", false)) : ((t16812_s == 2) ? (UsecaseText("extend", false)) : ((t16812_s == 3) ? null : relation.label));
				int arrow = (relation.type == 0) ? relation.arrow : 0;
				int minlen = (relation.type == 0) ? relation.length : 1;
				db.relationships.add(UsecaseDbRelationship((draft.edge >= 0) ? ids[draft.edge]! : "edge-${anonymous++}", draft.edge >= 0, ids[draft.source.id]!, ids[draft.target.id]!, relation.type, arrow, label, minlen, animate || (animation != null), animation, (draft.edge >= 0) ? classesFn(draft.edge) : (<String>[]), (draft.edge >= 0) ? stylesFn(draft.edge) : (<String>[])));
			}
		}
		int noteCount = 0;
		int t16816_p = this._notes.asSpan();
		List<UsecaseModelBuilderNoteDraft?> t16813_a = this._notes._items ?? (const <UsecaseModelBuilderNoteDraft?>[]);
		int t16814_o = t16816_p ~/ 67108864;
		int t16815_n = t16816_p % 67108864;
		List<UsecaseModelBuilderNoteDraft?> t16817_a = t16813_a;
		int t16818_o = t16814_o;
		int t16819_n = t16815_n;
		for (int t16820_i = 0; t16820_i < t16819_n; t16820_i++) {
			UsecaseModelBuilderNoteDraft note = t16817_a[t16818_o + t16820_i]!;
			{
				db.notes.add(UsecaseDbNote("note-${noteCount++}", ids[note.target]!, note.text));
			}
		}
		return db;
	}

	UsecaseModelBuilderJsonDraft jsonDraftOf(int id) {
		int t16824_p = this._json.asSpan();
		List<UsecaseModelBuilderJsonDraft?> t16821_a = this._json._items ?? (const <UsecaseModelBuilderJsonDraft?>[]);
		int t16822_o = t16824_p ~/ 67108864;
		int t16823_n = t16824_p % 67108864;
		List<UsecaseModelBuilderJsonDraft?> t16825_a = t16821_a;
		int t16826_o = t16822_o;
		int t16827_n = t16823_n;
		for (int t16828_i = 0; t16828_i < t16827_n; t16828_i++) {
			UsecaseModelBuilderJsonDraft json = t16825_a[t16826_o + t16828_i]!;
			{
				if (json.id == id) {
					return json;
				}
			}
		}
		throw StateError("Sequence contains no matching element");
	}
}
