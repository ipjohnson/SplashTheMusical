namespace SplashTheMusical.Diagrams.Usecase;

/// <summary>
/// A short fluent way to build a <see cref="UsecaseDocument"/>: actors, use cases, boundaries around use cases, and
/// associations between them, as statements in the order of the calls.
/// </summary>
/// <example>
/// <code>
/// var document = new UsecaseBuilder(UsecaseDirection.LR)
///     .Actor("Customer")
///     .Boundary("Shop", "Online shop", b => b.UseCase("Checkout", "Place order"))
///     .Association("Customer", "Checkout")
///     .Build();
/// </code>
/// </example>
public sealed class UsecaseBuilder
{
	private readonly UsecaseDocument _document = new();

	/// <param name="direction">The direction, or <c>null</c> for mermaid.js's <c>LR</c> without a statement.</param>
	public UsecaseBuilder(UsecaseDirection? direction = null)
	{
		if (direction is { } value)
		{
			_document.Statements.Add(new UsecaseDirectionStatement { Direction = value });
		}
	}

	/// <summary>Declares the actor <c>actor id</c>, or <c>actor id("label")</c>.</summary>
	public UsecaseBuilder Actor(string id, string? label = null)
	{
		_document.Statements.Add(Actors(id, label));
		return this;
	}

	/// <summary>Declares the use case <c>id("label")</c>, or <c>id["label"]</c> as a rectangle.</summary>
	public UsecaseBuilder UseCase(string id, string label, bool rectangle = false)
	{
		_document.Statements.Add(UseCases(id, label, rectangle));
		return this;
	}

	/// <summary>
	/// Declares the boundary <c>systemBoundary id("title")</c> with the actors and use cases
	/// <paramref name="children"/> adds to it.
	/// </summary>
	public UsecaseBuilder Boundary(string id, string? title, Action<UsecaseBuilder> children)
	{
		ArgumentNullException.ThrowIfNull(children);
		var inner = new UsecaseBuilder();
		children(inner);
		var boundary = new UsecaseBoundaryStatement { Boundary = Node(id, title) };
		boundary.Children.AddRange(inner._document.Statements);
		_document.Statements.Add(boundary);
		return this;
	}

	/// <summary>Adds the association <c>source --&gt; target</c>, or <c>source -- "label" --&gt; target</c>.</summary>
	public UsecaseBuilder Association(string source, string target, string? label = null)
	{
		var sourceNode = Node(source, null);
		var relation = new UsecaseRelation { Label = label is null ? null : new UsecaseText(label), Target = Node(target, null) };
		_document.Statements.Add(new UsecaseNodeStatement { Node = sourceNode, Relation = relation });
		return this;
	}

	public UsecaseDocument Build() => _document;

	private static UsecaseActorStatement Actors(string id, string? label)
	{
		var statement = new UsecaseActorStatement();
		statement.Actors.Add(Node(id, label));
		return statement;
	}

	private static UsecaseNodeStatement UseCases(string id, string label, bool rectangle)
	{
		ArgumentNullException.ThrowIfNull(label);
		var node = Node(id, label);
		node.Square = rectangle;
		return new UsecaseNodeStatement { Node = node };
	}

	private static UsecaseNode Node(string id, string? label)
	{
		ArgumentNullException.ThrowIfNull(id);
		return new UsecaseNode { Id = id, Label = label is null ? null : new UsecaseText(label) };
	}
}
