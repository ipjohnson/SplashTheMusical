using System.Buffers;
using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.Usecase;

/// <summary>
/// The port of <c>UsecaseModelBuilder.finalize</c> in <c>usecaseModelBuilder.ts</c> at mermaid 12.3.0. It reads a
/// document's statements as the visitor hands them over: declarations of actors, use cases, boundaries, JSON nodes and
/// named relationships in source order, then the relationships, whose undeclared ends become use cases, then metadata,
/// notes, classes and styles. Each step refuses what mermaid.js refuses, such as an id declared as two kinds, a
/// generated id that collides, metadata a kind does not take or a note on a boundary.
/// <see cref="Check"/> runs on the parser's document with pooled arrays, so a parse allocates only its model, and
/// <see cref="Build"/> also makes the <see cref="UsecaseDb"/>.
/// </summary>
internal struct UsecaseModelBuilder : IDisposable
{
	private enum SymbolKind : byte
	{
		None,
		Actor,
		Usecase,
		Boundary,
		Json,
		Edge,
	}

	private enum Shape : byte
	{
		None,
		Ellipse,
		Rect,
	}

	private enum ActorType : byte
	{
		None,
		Normal,
		Hollow,
		Awesome,
	}

	private enum DeclarationKind : byte
	{
		Element,
		Boundary,
		Json,
		Edge,
	}

	/// <summary>An id's entry of <c>symbols</c>, and of the element or boundary states when it has one.</summary>
	private struct Symbol
	{
		public SymbolKind Kind;
		public bool Generated;
		public int First;
		public string LabelText;
		public bool LabelMarkdown;
		public Shape Shape;
		public int Parent;
		public string? Stereotype;
		public ActorType ActorType;
		public string? Icon;
		public sbyte Business;
		public bool Package;
	}

	/// <summary>A node where a statement names it: its id, the place of the name and its label.</summary>
	private readonly struct Name(UsecaseNode node, int id, int position, bool generated, string labelText, bool labelMarkdown)
	{
		public UsecaseNode Node { get; } = node;

		public int Id { get; } = id;

		public int Position { get; } = position;

		public bool Generated { get; } = generated;

		public string LabelText { get; } = labelText;

		public bool LabelMarkdown { get; } = labelMarkdown;
	}

	private readonly struct ElementDraft(Name name, bool actor, Shape shape, int parent)
	{
		public Name Name { get; } = name;

		public bool Actor { get; } = actor;

		public Shape Shape { get; } = shape;

		public int Parent { get; } = parent;
	}

	private readonly struct RelationshipDraft(Name source, bool sourceDeclared, Name target, bool targetDeclared, UsecaseRelation relation,
		int edge)
	{
		public Name Source { get; } = source;

		public bool SourceDeclared { get; } = sourceDeclared;

		public Name Target { get; } = target;

		public bool TargetDeclared { get; } = targetDeclared;

		public UsecaseRelation Relation { get; } = relation;

		public int Edge { get; } = edge;
	}

	private readonly struct JsonDraft(UsecaseJsonStatement statement, int id)
	{
		public UsecaseJsonStatement Statement { get; } = statement;

		public int Id { get; } = id;
	}

	private readonly struct Declaration(DeclarationKind kind, int index)
	{
		public DeclarationKind Kind { get; } = kind;

		public int Index { get; } = index;
	}

	private readonly struct Assignment(int target, List<UsecaseProperty> properties)
	{
		public int Target { get; } = target;

		public List<UsecaseProperty> Properties { get; } = properties;
	}

	private readonly struct NoteDraft(int target, UsecaseText text)
	{
		public int Target { get; } = target;

		public UsecaseText Text { get; } = text;
	}

	private IdMap _ids;
	private PooledList<Symbol> _symbols;
	private PooledList<ElementDraft> _elements;
	private PooledList<Name> _boundaries;
	private PooledList<JsonDraft> _json;
	private PooledList<RelationshipDraft> _relationships;
	private PooledList<Declaration> _declarations;
	private PooledList<Assignment> _assignments;
	private PooledList<NoteDraft> _notes;
	private PooledInts _stylables;
	private UsecaseDirection? _direction;
	private int _position;
	private string? _problem;

	/// <summary>What mermaid.js refuses in <paramref name="document"/>'s statements, or <c>null</c>.</summary>
	public static string? Check(UsecaseDocument document)
	{
		var builder = new UsecaseModelBuilder();
		try
		{
			builder.Collect(document.Statements, -1);
			builder.Resolve();
			return builder._problem;
		}
		finally
		{
			builder.Dispose();
		}
	}

	/// <summary>The db of <paramref name="document"/>, or <c>null</c> when <see cref="Check"/> refuses it.</summary>
	public static UsecaseDb? Build(UsecaseDocument document)
	{
		var builder = new UsecaseModelBuilder();
		try
		{
			builder.Collect(document.Statements, -1);
			builder.Resolve();
			return builder._problem is null ? builder.Materialize(document) : null;
		}
		finally
		{
			builder.Dispose();
		}
	}

	public void Dispose()
	{
		_ids.Dispose();
		_symbols.Dispose();
		_elements.Dispose();
		_boundaries.Dispose();
		_json.Dispose();
		_relationships.Dispose();
		_declarations.Dispose();
		_assignments.Dispose();
		_notes.Dispose();
		_stylables.Dispose();
	}

	private void Collect(List<UsecaseStatement> statements, int parent)
	{
		foreach (var statement in statements)
		{
			switch (statement)
			{
				case UsecaseDirectionStatement direction:
					_direction = direction.Direction;
					break;
				case UsecaseActorStatement actors:
					{
						Name? first = null;
						foreach (var actor in actors.Actors)
						{
							var name = NameOf(actor);
							first ??= name;
							AddElement(name, actor: true, Shape.None, parent);
						}

						if (actors.Relation is { } relation && first is { } source)
						{
							AddRelationship(source, sourceDeclared: true, relation, parent);
						}

						break;
					}

				case UsecaseNodeStatement node:
					{
						var name = NameOf(node.Node);
						var declared = node.Relation is null || Declared(node.Node);
						if (declared)
						{
							var shape = ShapeOf(node.Node);
							AddElement(name, actor: false, node.Relation is null && shape == Shape.None ? Shape.Ellipse : shape, parent);
						}

						if (node.Relation is { } relation)
						{
							AddRelationship(name, declared, relation, parent);
						}

						break;
					}

				case UsecaseBoundaryStatement boundary:
					{
						var name = NameOf(boundary.Boundary);
						_declarations.Add(new Declaration(DeclarationKind.Boundary, _boundaries.Count));
						_boundaries.Add(name);
						Collect(boundary.Children, name.Id);
						if (boundary.Boundary.Metadata is { } metadata)
						{
							_assignments.Add(new Assignment(name.Id, metadata));
						}

						break;
					}

				case UsecaseNoteStatement note:
					_notes.Add(new NoteDraft(SymbolOf(note.Target), note.Text));
					break;
				case UsecaseJsonStatement json:
					{
						var id = SymbolOf(json.Id);
						RecordFirst(id, _position++);
						_declarations.Add(new Declaration(DeclarationKind.Json, _json.Count));
						_json.Add(new JsonDraft(json, id));
						break;
					}

				case UsecaseClassStatement classes:
					foreach (var target in classes.Targets)
					{
						_stylables.Add(SymbolOf(target));
					}

					break;
				case UsecaseStyleStatement style:
					_stylables.Add(SymbolOf(style.Target));
					break;
				case UsecaseMetadataStatement metadata:
					_assignments.Add(new Assignment(metadata.Id is { } written ? SymbolOf(written) : GeneratedSymbolOf(metadata.Name?.Text ?? ""), metadata.Properties));
					break;
			}
		}
	}

	private void AddElement(Name name, bool actor, Shape shape, int parent)
	{
		_declarations.Add(new Declaration(DeclarationKind.Element, _elements.Count));
		_elements.Add(new ElementDraft(name, actor, shape, parent));
	}

	private void AddRelationship(Name source, bool sourceDeclared, UsecaseRelation relation, int parent)
	{
		var edge = -1;
		if (relation.Id is { } id)
		{
			edge = SymbolOf(id);
			_position++;
			_declarations.Add(new Declaration(DeclarationKind.Edge, _relationships.Count));
		}

		var target = NameOf(relation.Target);
		var declared = Declared(relation.Target);
		if (declared)
		{
			AddElement(target, actor: false, ShapeOf(relation.Target), parent);
		}

		_relationships.Add(new RelationshipDraft(source, sourceDeclared, target, declared, relation, edge));
	}

	/// <summary>A node's id and label, at the next place, which is where the id first appears if it has not yet.</summary>
	private Name NameOf(UsecaseNode node)
	{
		var id = node.Id is { } written ? SymbolOf(written) : GeneratedSymbolOf(node.Label?.Text ?? "");
		var position = _position++;
		RecordFirst(id, position);
		var label = node.Label;
		return new Name(node, id, position, node.Id is null, label?.Text ?? node.Id ?? "", label?.Markdown ?? false);
	}

	/// <summary><c>explicitDeclaration</c>: a label in brackets after an id, metadata or a stereotype.</summary>
	private static bool Declared(UsecaseNode node) =>
		(node.Id is not null && node.Label is not null) || node.Metadata is not null || node.Stereotype is not null;

	private static Shape ShapeOf(UsecaseNode node) =>
		node.Id is null || node.Label is null ? Shape.None : node.Square ? Shape.Rect : Shape.Ellipse;

	private int SymbolOf(ReadOnlySpan<char> id) => Added(_ids.GetOrAdd(id));

	/// <summary><c>generateId</c>: the label with each character outside <c>[A-Za-z0-9_]</c> read as <c>_</c>.</summary>
	private int GeneratedSymbolOf(ReadOnlySpan<char> label) => Added(_ids.GetOrAddGenerated(label));

	private int Added(int id)
	{
		if (id == _symbols.Count)
		{
			_symbols.Add(new Symbol { First = int.MaxValue, Parent = -1, Business = -1, LabelText = "" });
		}

		return id;
	}

	private readonly void RecordFirst(int id, int position)
	{
		ref var symbol = ref _symbols[id];
		symbol.First = Math.Min(symbol.First, position);
	}

	private void Resolve()
	{
		foreach (var declaration in _declarations.AsSpan())
		{
			switch (declaration.Kind)
			{
				case DeclarationKind.Element:
					CollectElement(_elements[declaration.Index]);
					break;
				case DeclarationKind.Boundary:
					CollectBoundary(_boundaries[declaration.Index]);
					break;
				case DeclarationKind.Json:
					RegisterUnique(_json[declaration.Index].Id, SymbolKind.Json);
					break;
				case DeclarationKind.Edge:
					RegisterUnique(_relationships[declaration.Index].Edge, SymbolKind.Edge);
					break;
			}

			if (_problem is not null)
			{
				return;
			}
		}

		foreach (var relationship in _relationships.AsSpan())
		{
			var source = ResolveEndpoint(relationship.Source, relationship.SourceDeclared);
			var target = ResolveEndpoint(relationship.Target, relationship.TargetDeclared);
			if (_problem is not null)
			{
				return;
			}

			ValidateRelationship(relationship, source, target);
			if (_problem is not null)
			{
				return;
			}
		}

		foreach (var assignment in _assignments.AsSpan())
		{
			ApplyMetadata(assignment);
			if (_problem is not null)
			{
				return;
			}
		}

		for (var id = 0; id < _symbols.Count && _problem is null; id++)
		{
			ValidateElement(id);
		}

		foreach (var note in _notes.AsSpan())
		{
			var kind = _symbols[note.Target].Kind;
			if (kind == SymbolKind.None)
			{
				Refuse($"Note target '{IdText(note.Target)}' is unresolved");
			}
			else if (kind is not SymbolKind.Actor and not SymbolKind.Usecase)
			{
				Refuse($"Note target '{IdText(note.Target)}' must be an actor or use case, not {KindName(kind)}");
			}
		}

		foreach (var target in _stylables.AsSpan())
		{
			if (_symbols[target].Kind == SymbolKind.None)
			{
				Refuse($"Class/style target '{IdText(target)}' is unresolved or anonymous");
			}
		}
	}

	private void CollectElement(ElementDraft draft)
	{
		var kind = draft.Actor ? SymbolKind.Actor : SymbolKind.Usecase;
		ref var symbol = ref _symbols[draft.Name.Id];
		if (symbol.Kind != SymbolKind.None && symbol.Kind != kind)
		{
			Refuse($"ID '{IdText(draft.Name.Id)}' is declared as both {KindName(symbol.Kind)} and {KindName(kind)}");
			return;
		}

		if (symbol.Kind != SymbolKind.None && (symbol.Generated || draft.Name.Generated))
		{
			Refuse($"Generated ID '{IdText(draft.Name.Id)}' collides with another declaration");
			return;
		}

		if (symbol.Kind == SymbolKind.None)
		{
			symbol.Kind = kind;
			symbol.Generated = draft.Name.Generated;
			symbol.LabelText = draft.Name.LabelText;
			symbol.LabelMarkdown = draft.Name.LabelMarkdown;
			symbol.Parent = draft.Parent;
			symbol.Shape = draft.Shape;
			symbol.Stereotype = draft.Name.Node.Stereotype;
			ApplyDeclarationMetadata(ref symbol, draft.Name.Id, draft.Name.Node.Metadata);
			return;
		}

		if (symbol.LabelText != draft.Name.LabelText || symbol.LabelMarkdown != draft.Name.LabelMarkdown)
		{
			Refuse($"ID '{IdText(draft.Name.Id)}' has conflicting labels");
		}
		else if (draft.Shape != Shape.None && symbol.Shape != Shape.None && draft.Shape != symbol.Shape)
		{
			Refuse($"Use case '{IdText(draft.Name.Id)}' has conflicting shapes");
		}
		else if (draft.Parent >= 0 && symbol.Parent >= 0 && draft.Parent != symbol.Parent)
		{
			Refuse($"Element '{IdText(draft.Name.Id)}' belongs to more than one system boundary");
		}
		else if (draft.Name.Node.Stereotype is { } stereotype && symbol.Stereotype is not null && stereotype != symbol.Stereotype)
		{
			Refuse($"Element '{IdText(draft.Name.Id)}' has conflicting stereotypes");
		}

		if (_problem is not null)
		{
			return;
		}

		if (symbol.Shape == Shape.None)
		{
			symbol.Shape = draft.Shape;
		}

		if (symbol.Parent < 0)
		{
			symbol.Parent = draft.Parent;
		}

		symbol.Stereotype ??= draft.Name.Node.Stereotype;
		ApplyDeclarationMetadata(ref symbol, draft.Name.Id, draft.Name.Node.Metadata);
	}

	private void CollectBoundary(Name draft)
	{
		ref var symbol = ref _symbols[draft.Id];
		if (symbol.Kind != SymbolKind.None && symbol.Kind != SymbolKind.Boundary)
		{
			Refuse($"ID '{IdText(draft.Id)}' is declared as both {KindName(symbol.Kind)} and boundary");
		}
		else if (symbol.Kind != SymbolKind.None && (symbol.Generated || draft.Generated))
		{
			Refuse($"Generated ID '{IdText(draft.Id)}' collides with another declaration");
		}
		else if (symbol.Kind == SymbolKind.Boundary)
		{
			if (symbol.LabelText != draft.LabelText || symbol.LabelMarkdown != draft.LabelMarkdown)
			{
				Refuse($"Boundary '{IdText(draft.Id)}' has conflicting titles");
			}
		}
		else
		{
			symbol.Kind = SymbolKind.Boundary;
			symbol.Generated = draft.Generated;
			symbol.LabelText = draft.LabelText;
			symbol.LabelMarkdown = draft.LabelMarkdown;
		}
	}

	private void RegisterUnique(int id, SymbolKind kind)
	{
		ref var symbol = ref _symbols[id];
		if (symbol.Kind != SymbolKind.None)
		{
			Refuse($"ID '{IdText(id)}' is declared more than once ({KindName(symbol.Kind)} and {KindName(kind)})");
			return;
		}

		symbol.Kind = kind;
	}

	private SymbolKind ResolveEndpoint(Name endpoint, bool declared)
	{
		if (endpoint.Node.Classes.Count > 0 && !declared)
		{
			Refuse($"Relationship endpoint '{IdText(endpoint.Id)}' uses ::: without declaring the node");
			return SymbolKind.None;
		}

		ref var symbol = ref _symbols[endpoint.Id];
		if (symbol.Kind == SymbolKind.None)
		{
			symbol.Kind = SymbolKind.Usecase;
			symbol.Generated = endpoint.Generated;
			symbol.LabelText = endpoint.LabelText;
			symbol.LabelMarkdown = endpoint.LabelMarkdown;
			symbol.Shape = Shape.Ellipse;
		}

		return symbol.Kind;
	}

	private void ValidateRelationship(RelationshipDraft draft, SymbolKind source, SymbolKind target)
	{
		static bool Allowed(SymbolKind kind) => kind is SymbolKind.Actor or SymbolKind.Usecase or SymbolKind.Json;
		var type = draft.Relation.Type;
		if (!Allowed(source))
		{
			Refuse($"Relationship source '{IdText(draft.Source.Id)}' cannot be {KindName(source)}");
		}
		else if (!Allowed(target))
		{
			Refuse($"Relationship target '{IdText(draft.Target.Id)}' cannot be {KindName(target)}");
		}
		else if (type is UsecaseRelationshipType.Include or UsecaseRelationshipType.Extend
			&& (source != SymbolKind.Usecase || target != SymbolKind.Usecase))
		{
			Refuse($"{(type == UsecaseRelationshipType.Include ? "include" : "extend")} relationship requires use-case endpoints");
		}
		else if (type == UsecaseRelationshipType.Generalization && (source is not SymbolKind.Actor and not SymbolKind.Usecase || source != target))
		{
			Refuse("Generalization requires actor-to-actor or use-case-to-use-case endpoints");
		}
		else if (type == UsecaseRelationshipType.Association && (source == SymbolKind.Json || target == SymbolKind.Json)
			&& draft.Relation.Arrow is not UsecaseArrowType.SolidArrow and not UsecaseArrowType.BackArrow and not UsecaseArrowType.LineSolid)
		{
			Refuse($"JSON relationship '{IdText(draft.Source.Id)}' to '{IdText(draft.Target.Id)}' permits only point, reversed-point, or markerless solid association");
		}
	}

	private void ApplyMetadata(Assignment assignment)
	{
		ref var symbol = ref _symbols[assignment.Target];
		switch (symbol.Kind)
		{
			case SymbolKind.None:
				Refuse($"Metadata target '{IdText(assignment.Target)}' is unresolved");
				return;
			case SymbolKind.Actor:
				foreach (var property in assignment.Properties)
				{
					ApplyActorProperty(ref symbol, assignment.Target, property, replace: true);
				}

				return;
			case SymbolKind.Usecase:
				foreach (var property in assignment.Properties)
				{
					if (property is { Key: "business" } && property.Flag.HasValue)
					{
						var business = property.Flag.Value;
						symbol.Business = business ? (sbyte)1 : (sbyte)0;
					}
					else
					{
						Invalid(assignment.Target, symbol.Kind, property);
					}
				}

				return;
			case SymbolKind.Boundary:
				foreach (var property in assignment.Properties)
				{
					if (property is { Key: "type", Value: "rect" or "package" })
					{
						symbol.Package = property.Value == "package";
					}
					else
					{
						Invalid(assignment.Target, symbol.Kind, property);
					}
				}

				return;
			case SymbolKind.Edge:
				foreach (var property in assignment.Properties)
				{
					if (property is not { Key: "animate", Flag: not null } and not { Key: "animation", Value: "fast" or "slow" })
					{
						Invalid(assignment.Target, symbol.Kind, property);
					}
				}

				return;
			default:
				foreach (var property in assignment.Properties)
				{
					Invalid(assignment.Target, symbol.Kind, property);
				}

				return;
		}
	}

	private void ApplyDeclarationMetadata(ref Symbol symbol, int id, List<UsecaseProperty>? metadata)
	{
		if (metadata is null)
		{
			return;
		}

		foreach (var property in metadata)
		{
			if (symbol.Kind == SymbolKind.Actor)
			{
				ApplyActorProperty(ref symbol, id, property, replace: false);
			}
			else if (property is { Key: "business" } && property.Flag.HasValue)
			{
				var business = property.Flag.Value;
				if (symbol.Business >= 0 && symbol.Business != (business ? 1 : 0))
				{
					Refuse($"Use case '{IdText(id)}' has conflicting business metadata");
				}

				symbol.Business = business ? (sbyte)1 : (sbyte)0;
			}
			else
			{
				Invalid(id, symbol.Kind, property);
			}
		}
	}

	private void ApplyActorProperty(ref Symbol symbol, int id, UsecaseProperty property, bool replace)
	{
		if (property is { Key: "type", Value: "normal" or "hollow" or "awesome" })
		{
			var type = property.Value switch
			{
				"normal" => ActorType.Normal,
				"hollow" => ActorType.Hollow,
				_ => ActorType.Awesome,
			};
			if (!replace && symbol.ActorType != ActorType.None && symbol.ActorType != type)
			{
				Refuse($"Actor '{IdText(id)}' has conflicting type metadata");
			}

			symbol.ActorType = type;
		}
		else if (property is { Key: "icon" } && property.Value is { } icon)
		{
			if (!replace && symbol.Icon is not null && symbol.Icon != icon)
			{
				Refuse($"Actor '{IdText(id)}' has conflicting icon metadata");
			}

			symbol.Icon = icon;
		}
		else if (property is { Key: "business" } && property.Flag.HasValue)
		{
			var business = property.Flag.Value;
			if (!replace && symbol.Business >= 0 && symbol.Business != (business ? 1 : 0))
			{
				Refuse($"Actor '{IdText(id)}' has conflicting business metadata");
			}

			symbol.Business = business ? (sbyte)1 : (sbyte)0;
		}
		else
		{
			Invalid(id, symbol.Kind, property);
		}
	}

	private void ValidateElement(int id)
	{
		var symbol = _symbols[id];
		if (symbol.Kind == SymbolKind.Actor)
		{
			if (symbol.Icon is not null && symbol.ActorType is not ActorType.None and not ActorType.Normal)
			{
				Refuse($"Actor '{IdText(id)}' cannot combine icon with type '{ActorTypeName(symbol.ActorType)}'");
			}
			else if (symbol.Business == 1 && (symbol.Icon is not null || symbol.ActorType == ActorType.Awesome))
			{
				Refuse($"Business actor '{IdText(id)}' must use normal or hollow geometry");
			}
		}
		else if (symbol.Kind == SymbolKind.Usecase && symbol.Shape == Shape.Rect && symbol.Business == 1)
		{
			Refuse($"Rectangular use case '{IdText(id)}' cannot be a business use case");
		}
	}

	private void Invalid(int id, SymbolKind kind, UsecaseProperty property) =>
		Refuse($"Metadata property '{property.Key}' is invalid for {KindName(kind)} '{IdText(id)}'");

	private void Refuse(string message) => _problem ??= message;

	private readonly string IdText(int id) => _ids[id].ToString();

	private static string KindName(SymbolKind kind) => kind switch
	{
		SymbolKind.Actor => "actor",
		SymbolKind.Usecase => "usecase",
		SymbolKind.Boundary => "boundary",
		SymbolKind.Json => "json",
		_ => "edge",
	};

	private static string ActorTypeName(ActorType type) => type switch
	{
		ActorType.Hollow => "hollow",
		ActorType.Awesome => "awesome",
		_ => "normal",
	};

	/// <summary>The db: the steps of <c>finalize</c> that only order, number and copy what <see cref="Resolve"/> accepted.</summary>
	private readonly UsecaseDb Materialize(UsecaseDocument document)
	{
		var db = new UsecaseDb
		{
			Direction = _direction switch
			{
				UsecaseDirection.TD or UsecaseDirection.TB => "TB",
				UsecaseDirection.BT => "BT",
				UsecaseDirection.RL => "RL",
				_ => "LR",
			},
		};
		var symbolCount = _symbols.Count;
		var ids = new string[symbolCount];
		var classes = new List<string>?[symbolCount];
		var styles = new List<string>?[symbolCount];
		for (var id = 0; id < symbolCount; id++)
		{
			ids[id] = _ids[id].ToString();
		}

		List<string> Classes(int id) => classes[id] ??= [];
		List<string> Styles(int id) => styles[id] ??= [];
		void AddUnique(List<string> target, List<string> values)
		{
			foreach (var value in values)
			{
				if (!target.Contains(value))
				{
					target.Add(value);
				}
			}
		}

		var members = new List<string>?[symbolCount];
		foreach (var declaration in _declarations.AsSpan())
		{
			switch (declaration.Kind)
			{
				case DeclarationKind.Element:
					AddUnique(Classes(_elements[declaration.Index].Name.Id), _elements[declaration.Index].Name.Node.Classes);
					break;
				case DeclarationKind.Boundary:
					AddUnique(Classes(_boundaries[declaration.Index].Id), _boundaries[declaration.Index].Node.Classes);
					break;
				case DeclarationKind.Json:
					AddUnique(Classes(_json[declaration.Index].Id), _json[declaration.Index].Statement.Classes);
					break;
			}
		}

		foreach (var element in _elements.AsSpan())
		{
			if (element.Parent >= 0)
			{
				var list = members[element.Parent] ??= [];
				if (!list.Contains(ids[element.Name.Id]))
				{
					list.Add(ids[element.Name.Id]);
				}
			}
		}

		foreach (var statement in document.Statements)
		{
			switch (statement)
			{
				case UsecaseClassStatement assignment:
					foreach (var target in assignment.Targets)
					{
						AddUnique(Classes(_ids.IndexOf(target)), assignment.Classes);
					}

					break;
				case UsecaseClassDefStatement definition:
					foreach (var name in definition.Names)
					{
						db.ClassDefs[name] = [.. definition.Styles];
					}

					break;
			}
		}

		foreach (var statement in document.Statements)
		{
			if (statement is UsecaseStyleStatement style)
			{
				Styles(_ids.IndexOf(style.Target)).AddRange(style.Styles);
			}
		}

		var order = new List<int>();
		for (var id = 0; id < symbolCount; id++)
		{
			order.Add(id);
		}

		var firsts = new int[symbolCount];
		for (var id = 0; id < symbolCount; id++)
		{
			firsts[id] = _symbols[id].First;
		}

		order.Sort((a, b) =>
		{
			var byFirst = firsts[a].CompareTo(firsts[b]);
			return byFirst != 0 ? byFirst : a.CompareTo(b);
		});
		foreach (var id in order)
		{
			var symbol = _symbols[id];
			var label = new UsecaseText(symbol.LabelText, symbol.LabelMarkdown);
			var parent = symbol.Parent >= 0 ? ids[symbol.Parent] : null;
			switch (symbol.Kind)
			{
				case SymbolKind.Actor:
					db.Actors.Add(new UsecaseDbActor(
						ids[id],
						label,
						symbol.Icon is not null ? "icon" : ActorTypeName(symbol.ActorType),
						symbol.Icon,
						symbol.Business == 1,
						symbol.Stereotype,
						parent,
						Classes(id),
						Styles(id)));
					break;
				case SymbolKind.Usecase:
					db.UseCases.Add(new UsecaseDbUseCase(
						ids[id],
						label,
						symbol.Shape == Shape.Rect ? "rect" : "ellipse",
						symbol.Business == 1,
						symbol.Stereotype,
						parent,
						Classes(id),
						Styles(id)));
					break;
				case SymbolKind.Boundary:
					db.Boundaries.Add(new UsecaseDbBoundary(ids[id], label, symbol.Package ? "package" : "rect", members[id] ?? [], Classes(id), Styles(id)));
					break;
			}
		}

		foreach (var id in order)
		{
			if (_symbols[id].Kind == SymbolKind.Json)
			{
				var json = JsonDraftOf(id);
				db.JsonNodes.Add(new UsecaseDbJson(ids[id], UsecaseJson.Rows(json.Statement.Json), Classes(id), Styles(id)));
			}
		}

		var anonymous = 0;
		foreach (var draft in _relationships.AsSpan())
		{
			var relation = draft.Relation;
			var animate = false;
			string? animation = null;
			if (draft.Edge >= 0)
			{
				foreach (var assignment in _assignments.AsSpan())
				{
					if (assignment.Target != draft.Edge)
					{
						continue;
					}

					foreach (var property in assignment.Properties)
					{
						if (property is { Key: "animate" } && property.Flag.HasValue)
						{
							animate = property.Flag.Value;
						}
						else if (property is { Key: "animation" } && property.Value is { } speed)
						{
							animation = speed;
							animate = true;
						}
					}
				}
			}

			var label = relation.Type switch
			{
				UsecaseRelationshipType.Include => new UsecaseText("include"),
				UsecaseRelationshipType.Extend => new UsecaseText("extend"),
				UsecaseRelationshipType.Generalization => null,
				_ => relation.Label,
			};
			var arrow = relation.Type == UsecaseRelationshipType.Association ? relation.Arrow : UsecaseArrowType.SolidArrow;
			var minlen = relation.Type == UsecaseRelationshipType.Association ? relation.Length : 1;
			db.Relationships.Add(new UsecaseDbRelationship(
				draft.Edge >= 0 ? ids[draft.Edge] : $"edge-{anonymous++}",
				draft.Edge >= 0,
				ids[draft.Source.Id],
				ids[draft.Target.Id],
				relation.Type,
				arrow,
				label,
				minlen,
				animate || animation is not null,
				animation,
				draft.Edge >= 0 ? Classes(draft.Edge) : [],
				draft.Edge >= 0 ? Styles(draft.Edge) : []));
		}

		var noteCount = 0;
		foreach (var note in _notes.AsSpan())
		{
			db.Notes.Add(new UsecaseDbNote($"note-{noteCount++}", ids[note.Target], note.Text));
		}

		return db;
	}

	private readonly JsonDraft JsonDraftOf(int id)
	{
		foreach (var json in _json.AsSpan())
		{
			if (json.Id == id)
			{
				return json;
			}
		}

		throw new InvalidOperationException("Sequence contains no matching element");
	}

	/// <summary>
	/// Each id of one diagram, written or generated, mapped to its index in the order the ids are first added, in an
	/// open addressing table over pooled arrays. A generated id is written into the table's own characters, so a lookup
	/// allocates nothing.
	/// </summary>
	private struct IdMap : IDisposable
	{
		private PooledChars _chars;
		private PooledList<(int Start, int Length)> _keys;
		private int[]? _buckets;
		private int _mask;

		public readonly ReadOnlySpan<char> this[int index] => _chars.AsSpan().Slice(_keys[index].Start, _keys[index].Length);

		public int GetOrAdd(ReadOnlySpan<char> id)
		{
			var start = _chars.Count;
			_chars.AddRange(id);
			return Commit(start);
		}

		public int GetOrAddGenerated(ReadOnlySpan<char> label)
		{
			var start = _chars.Count;
			foreach (var c in label)
			{
				_chars.Add(UsecaseLexer.IsWordChar(c) ? c : '_');
			}

			return Commit(start);
		}

		public readonly int IndexOf(ReadOnlySpan<char> id) => Find(id, out _);

		public void Dispose()
		{
			_chars.Dispose();
			_keys.Dispose();
			if (_buckets is not null)
			{
				ArrayPool<int>.Shared.Return(_buckets);
				_buckets = null;
			}
		}

		/// <summary>The index of the key written from <paramref name="start"/> to the end, which is dropped when it is not new.</summary>
		private int Commit(int start)
		{
			var key = _chars.AsSpan()[start..];
			var index = Find(key, out var bucket);
			if (index >= 0)
			{
				_chars.Truncate(start);
				return index;
			}

			index = _keys.Count;
			_keys.Add((start, key.Length));
			if (_buckets is null || _keys.Count * 2 > _mask + 1)
			{
				Rehash();
			}
			else
			{
				_buckets[bucket] = index + 1;
			}

			return index;
		}

		private readonly int Find(ReadOnlySpan<char> key, out int bucket)
		{
			bucket = -1;
			if (_buckets is null)
			{
				return -1;
			}

			bucket = string.GetHashCode(key) & _mask;
			while (_buckets[bucket] != 0)
			{
				var index = _buckets[bucket] - 1;
				if (this[index].SequenceEqual(key))
				{
					return index;
				}

				bucket = (bucket + 1) & _mask;
			}

			return -1;
		}

		private void Rehash()
		{
			var size = 16;
			while (size < _keys.Count * 4)
			{
				size *= 2;
			}

			if (_buckets is not null)
			{
				ArrayPool<int>.Shared.Return(_buckets);
			}

			_buckets = ArrayPool<int>.Shared.Rent(size);
			Array.Clear(_buckets, 0, size);
			_mask = size - 1;
			for (var index = 0; index < _keys.Count; index++)
			{
				var bucket = string.GetHashCode(this[index]) & _mask;
				while (_buckets[bucket] != 0)
				{
					bucket = (bucket + 1) & _mask;
				}

				_buckets[bucket] = index + 1;
			}
		}
	}
}
