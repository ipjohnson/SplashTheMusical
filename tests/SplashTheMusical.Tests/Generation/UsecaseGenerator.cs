using CsCheck;
using SplashTheMusical.Diagrams.Usecase;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random use case diagrams in the form <see cref="UsecaseParser"/> gives them, and which mermaid.js accepts: actors of
/// every type, with icons, business flags, stereotypes and classes, alone or listed in one statement; use cases named
/// by an id, an id with a round or square label, or a string; boundaries of both types holding actors and use cases;
/// JSON tables; relationships of every type and arrow, with labels, lengths and ids; notes; metadata statements on
/// actors, use cases, boundaries and relationships; class definitions, classes and styles; directions and the
/// accessibility text. The statements come in any order, since mermaid.js resolves them after reading them all.
/// </summary>
/// <remarks>
/// Each node is declared once and every id is of one kind, because mermaid.js refuses two declarations that differ. A
/// node that a statement starts with an id or a string and metadata is a metadata statement at the top level, so such
/// a declaration is only made inside a boundary. Only the last actor of a list has classes, because a class list takes
/// every name after it. Text labels hold no line break and not both quotes, and Markdown labels hold no <c>`</c>, which
/// could end them, and no <c>%</c>, which starts a comment at the start of a line. No relationship joins a node to
/// itself, and no boundary is empty.
/// </remarks>
public static class UsecaseGenerator
{
	private static readonly string[] ActorIds = ["User", "Admin", "Guest", "a1", "Bot", "Clerk"];
	private static readonly string[] UseCaseIds = ["Login", "Pay", "Ship", "b", "Search", "Review", "u_2", "Order"];
	private static readonly string[] BoundaryIds = ["Shop", "Back", "Sys"];
	private static readonly string[] JsonIds = ["Data", "Payload"];
	private static readonly string[] EdgeIds = ["e1", "e2", "link", "starts"];
	private static readonly string[] ClassNames = ["hot", "cold", "c1", "data_x"];
	private static readonly string[] Icons = ["fa:user", "user", "not-registered:user"];
	private static readonly string[] Styles = ["fill:#f9f", "stroke:#333", "stroke-width:2px", "color:red", "font-family:a,b", "--accent:1"];

	/// <summary>Strings that name use cases, whose generated ids differ from each other and from every id above.</summary>
	private static readonly UsecaseText[] UseCaseNames =
		[new("Place order"), new("Check out!"), new("Ünïcödé case"), new("**Bold** step", Markdown: true), new("it's done"), new("say \"hi\"")];

	private static readonly UsecaseText[] BoundaryNames = [new("Order system"), new("Payments & refunds"), new("**Core**", Markdown: true)];

	private static readonly string[] JsonKeys = ["a", "b2", "name", "2", "1", "x y", "a.b"];

	private static readonly string[] JsonValues =
		["1", "2.50", "-0.5e2", "\"text\"", "true", "false", "null", "[]", "{}", "[1, \"a\", null]", "{\"x\": 1, \"y\": [true]}", "[{\"k\": \"v\"}]"];

	private static readonly Gen<string> Text =
		GenText.Line.Select(t => t.Contains('"', StringComparison.Ordinal) || t.StartsWith('`') ? GenText.Without(t, "'") : t);

	private static readonly Gen<string> Markdown = GenText.Label.Select(t => GenText.WithoutTags(GenText.Without(t, "`%")));

	// The written << and >> can close a tag the stereotype opens, such as <br, whose ="" mermaid.js turns into =''.
	private static readonly Gen<string> Stereotype = GenText.Line.Select(t => GenText.Without(t, ">\""));

	public static Gen<UsecaseDocument> Document { get; } =
		Gen.Select(
			Gen.Int,
			Text.Array[12],
			Markdown.Array[4],
			Stereotype.Array[4],
			GenText.Line.OrNull(),
			Gen.OneOf(GenText.Line, GenText.Lines).OrNull(),
			(seed, texts, markdown, stereotypes, accTitle, accDescr) => new Builder(new Random(seed), texts, markdown, stereotypes).Build(accTitle, accDescr));

	/// <summary>A node the diagram declares: its id or name, its kind, and the forms a reference to it can take.</summary>
	private sealed record Declared(string? Id, UsecaseText? Name, bool Actor, bool Labelled, bool Square, bool Icon)
	{
		public UsecaseNode Reference() => new() { Id = Id, Label = Id is null ? Name : null };
	}

	private sealed class Builder(Random random, string[] texts, string[] markdown, string[] stereotypes)
	{
		private readonly List<UsecaseStatement> _statements = [];
		private readonly List<Declared> _nodes = [];
		private readonly List<string> _stylables = [];
		private readonly List<string> _edges = [];
		private readonly List<string> _boundaries = [];
		private readonly List<string> _json = [];

		public UsecaseDocument Build(string? accTitle, string? accDescr)
		{
			var document = new UsecaseDocument { AccessibilityTitle = accTitle, AccessibilityDescription = accDescr };
			for (var i = random.Next(3); i > 0; i--)
			{
				_statements.Add(new UsecaseDirectionStatement { Direction = (UsecaseDirection)random.Next(5) });
			}

			var children = new List<(UsecaseNode Node, bool Actor)>();
			foreach (var id in Pick(ActorIds, 1, 3))
			{
				children.Add((Actor(new Declared(id, null, true, random.Next(2) == 0, false, random.Next(4) == 0)), true));
			}

			foreach (var id in Pick(UseCaseIds, 1, 4))
			{
				children.Add((UseCase(id, null), false));
			}

			foreach (var name in Pick(UseCaseNames, 0, 2))
			{
				children.Add((UseCase(null, name), false));
			}

			Shuffle(children);
			UsecaseNode[] boundaryNames =
			[
				.. BoundaryIds.Select(id => new UsecaseNode { Id = id }),
				.. BoundaryNames.Select(name => new UsecaseNode { Label = name }),
			];
			foreach (var boundaryName in Pick(boundaryNames, 0, 2))
			{
				var count = Math.Min(children.Count, random.Next(1, 4));
				if (count == 0)
				{
					break;
				}

				var boundary = new UsecaseBoundaryStatement { Boundary = BoundaryNode(boundaryName.Id, boundaryName.Id is null ? boundaryName.Label : null) };
				var held = children.GetRange(0, count);
				children.RemoveRange(0, count);
				AddDeclarations(boundary.Children, held, inBoundary: true);
				_statements.Add(boundary);
			}

			AddDeclarations(_statements, children, inBoundary: false);
			foreach (var id in Pick(JsonIds, 0, 2))
			{
				var json = new UsecaseJsonStatement { Id = id, Json = Json() };
				json.Classes.AddRange(Classes());
				_statements.Add(json);
				_json.Add(id);
				_stylables.Add(id);
			}

			for (var i = random.Next(6); i > 0; i--)
			{
				AddRelationship();
			}

			AddNotes();
			AddMetadata();
			AddStyling();
			Shuffle(_statements);
			document.Statements.AddRange(_statements);
			return document;
		}

		private UsecaseNode Actor(Declared declared)
		{
			var node = new UsecaseNode { Id = declared.Id, Label = declared.Labelled ? Label() : null };
			var properties = new List<UsecaseProperty>();
			var business = random.Next(4) == 0;
			if (declared.Icon)
			{
				properties.Add(new UsecaseProperty(Key("icon"), Icons[random.Next(Icons.Length)]));
				if (random.Next(2) == 0)
				{
					properties.Add(new UsecaseProperty(Key("type"), "normal"));
				}
			}
			else if (random.Next(2) == 0)
			{
				properties.Add(new UsecaseProperty(Key("type"), business ? Pick("normal", "hollow") : Pick("normal", "hollow", "awesome")));
			}

			if (business && !declared.Icon)
			{
				properties.Add(new UsecaseProperty(Key("business"), true));
			}

			if (properties.Count > 0 || random.Next(8) == 0)
			{
				node.Metadata = properties;
			}

			Decorate(node);
			_nodes.Add(declared);
			_stylables.Add(declared.Id!);
			return node;
		}

		private UsecaseNode UseCase(string? id, UsecaseText? name)
		{
			var labelled = id is not null && random.Next(3) > 0;
			var square = labelled && random.Next(3) == 0;
			var node = new UsecaseNode { Id = id, Label = id is null ? name : labelled ? Label() : null, Square = square };
			if (random.Next(4) == 0)
			{
				node.Metadata = square || random.Next(3) == 0 ? [] : [new UsecaseProperty(Key("business"), random.Next(2) == 0)];
			}

			Decorate(node);
			var declared = new Declared(id, name, false, labelled, square, false);
			_nodes.Add(declared);
			if (id is not null)
			{
				_stylables.Add(id);
			}

			return node;
		}

		private UsecaseNode BoundaryNode(string? id, UsecaseText? name)
		{
			var labelled = id is not null && random.Next(2) == 0;
			var node = new UsecaseNode { Id = id, Label = id is null ? name : labelled ? Label() : null, Square = labelled && random.Next(2) == 0 };
			if (random.Next(3) == 0)
			{
				node.Metadata = [new UsecaseProperty(Key("type"), Pick("rect", "package"))];
			}

			node.Classes.AddRange(Classes());
			if (id is not null)
			{
				_boundaries.Add(id);
				_stylables.Add(id);
			}

			return node;
		}

		private void Decorate(UsecaseNode node)
		{
			if (random.Next(4) == 0)
			{
				node.Stereotype = stereotypes[random.Next(stereotypes.Length)];
			}

			node.Classes.AddRange(Classes());
		}

		/// <summary>
		/// The declarations, as actor lists and use case statements. A node with metadata and no label, which would
		/// read as a metadata statement at the top level, stays in a boundary or gets a label there.
		/// </summary>
		private void AddDeclarations(List<UsecaseStatement> statements, List<(UsecaseNode Node, bool Actor)> nodes, bool inBoundary)
		{
			UsecaseActorStatement? list = null;
			foreach (var (node, actor) in nodes)
			{
				if (actor)
				{
					if (list is null || list.Actors[^1].Classes.Count > 0 || random.Next(2) == 0)
					{
						list = new UsecaseActorStatement();
						statements.Add(list);
					}

					list.Actors.Add(node);
					continue;
				}

				if (!inBoundary && node.Metadata is not null && (node.Id is null || node.Label is null))
				{
					node.Metadata = null;
				}

				statements.Add(new UsecaseNodeStatement { Node = node });
			}
		}

		private void AddRelationship()
		{
			var type = (UsecaseRelationshipType)random.Next(4);
			var useCases = _nodes.Where(n => !n.Actor).ToList();
			var actors = _nodes.Where(n => n.Actor).ToList();
			Declared[] ends = type switch
			{
				UsecaseRelationshipType.Include or UsecaseRelationshipType.Extend => [.. useCases],
				UsecaseRelationshipType.Generalization => random.Next(2) == 0 && actors.Count > 1 ? [.. actors] : [.. useCases],
				_ => [.. _nodes],
			};
			var jsonEnd = type == UsecaseRelationshipType.Association && _json.Count > 0 && random.Next(3) == 0;
			if (ends.Length < (jsonEnd ? 1 : 2))
			{
				return;
			}

			Shuffle(ends);
			var source = ends[0].Reference();
			var target = jsonEnd ? new UsecaseNode { Id = _json[random.Next(_json.Count)] } : ends[1].Reference();
			if (jsonEnd && random.Next(2) == 0)
			{
				(source, target) = (target, source);
			}

			var relation = new UsecaseRelation { Type = type, Target = target };
			if (type == UsecaseRelationshipType.Association)
			{
				relation.Arrow = jsonEnd ? (UsecaseArrowType)random.Next(3) : (UsecaseArrowType)random.Next(7);
				relation.Length = relation.Arrow is UsecaseArrowType.SolidArrow or UsecaseArrowType.BackArrow or UsecaseArrowType.LineSolid ? random.Next(1, 4) : 1;
				relation.Label = random.Next(2) == 0 ? Label() : null;
			}

			var free = EdgeIds.Except(_edges).ToList();
			if (free.Count > 0 && random.Next(3) == 0)
			{
				relation.Id = free[random.Next(free.Count)];
				_edges.Add(relation.Id);
				_stylables.Add(relation.Id);
			}

			var first = ends[0];
			if (!jsonEnd && first.Actor && !first.Labelled && source.Id == first.Id && random.Next(2) == 0)
			{
				var statement = new UsecaseActorStatement { Relation = relation };
				statement.Actors.Add(source);
				_statements.Add(statement);
			}
			else
			{
				_statements.Add(new UsecaseNodeStatement { Node = source, Relation = relation });
			}
		}

		private void AddNotes()
		{
			var targets = _nodes.Where(n => n.Id is not null).ToList();
			for (var i = random.Next(3); i > 0 && targets.Count > 0; i--)
			{
				_statements.Add(new UsecaseNoteStatement { Target = targets[random.Next(targets.Count)].Id!, Text = Label() });
			}
		}

		private void AddMetadata()
		{
			for (var i = random.Next(4); i > 0; i--)
			{
				var statement = new UsecaseMetadataStatement();
				switch (random.Next(4))
				{
					case 0 when _nodes.Where(n => !n.Actor && !n.Square).ToList() is { Count: > 0 } ellipses:
						{
							var target = ellipses[random.Next(ellipses.Count)];
							statement.Id = target.Id;
							statement.Name = target.Id is null ? target.Name : null;
							statement.Properties.Add(new UsecaseProperty(Key("business"), random.Next(2) == 0));
							break;
						}

					case 1 when _nodes.Where(n => n.Actor && !n.Icon).ToList() is { Count: > 0 } plain:
						statement.Id = plain[random.Next(plain.Count)].Id;
						statement.Properties.Add(new UsecaseProperty(Key("type"), Pick("normal", "hollow")));
						break;
					case 2 when _edges.Count > 0:
						statement.Id = _edges[random.Next(_edges.Count)];
						statement.Properties.Add(random.Next(2) == 0 ? new UsecaseProperty(Key("animate"), random.Next(2) == 0) : new UsecaseProperty(Key("animation"), Pick("fast", "slow")));
						break;
					case 3 when _boundaries.Count > 0:
						statement.Id = _boundaries[random.Next(_boundaries.Count)];
						statement.Properties.Add(new UsecaseProperty(Key("type"), Pick("rect", "package")));
						break;
					default:
						continue;
				}

				_statements.Add(statement);
			}
		}

		private void AddStyling()
		{
			for (var i = random.Next(3); i > 0; i--)
			{
				var definition = new UsecaseClassDefStatement();
				definition.Names.AddRange(Pick(ClassNames, 1, 2));
				definition.Styles.AddRange(Pick(Styles, 1, 3));
				_statements.Add(definition);
			}

			for (var i = random.Next(3); i > 0 && _stylables.Count > 0; i--)
			{
				var assignment = new UsecaseClassStatement();
				assignment.Targets.AddRange(Pick([.. _stylables], 1, 2));
				assignment.Classes.AddRange(Pick(ClassNames, 1, 2));
				_statements.Add(assignment);
			}

			for (var i = random.Next(3); i > 0 && _stylables.Count > 0; i--)
			{
				var style = new UsecaseStyleStatement { Target = _stylables[random.Next(_stylables.Count)] };
				style.Styles.AddRange(Pick(Styles, 1, 2));
				_statements.Add(style);
			}
		}

		private string Json()
		{
			var members = Enumerable.Range(0, random.Next(5))
				.Select(_ => $"\"{JsonKeys[random.Next(JsonKeys.Length)]}\": {JsonValues[random.Next(JsonValues.Length)]}");
			return "{" + string.Join(", ", members) + "}";
		}

		private UsecaseText Label() => random.Next(4) == 0
			? new UsecaseText(markdown[random.Next(markdown.Length)], Markdown: true)
			: new UsecaseText(texts[random.Next(texts.Length)]);

		/// <summary>A metadata key, which the writer writes bare.</summary>
		private static string Key(string key) => key;

		private List<string> Classes() => random.Next(4) == 0 ? Pick(ClassNames, 1, 2) : [];

		private string Pick(params string[] values) => values[random.Next(values.Length)];

		private List<T> Pick<T>(T[] values, int min, int max)
		{
			var copy = values.ToArray();
			Shuffle(copy);
			return [.. copy.Take(Math.Min(copy.Length, random.Next(min, max + 1)))];
		}

		private void Shuffle<T>(IList<T> items)
		{
			for (var i = items.Count - 1; i > 0; i--)
			{
				var j = random.Next(i + 1);
				(items[i], items[j]) = (items[j], items[i]);
			}
		}
	}
}
