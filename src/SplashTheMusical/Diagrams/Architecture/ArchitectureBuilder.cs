namespace SplashTheMusical.Diagrams.Architecture;

/// <summary>
/// A short fluent way to build an <see cref="ArchitectureDocument"/>: groups, services, junctions, edges and
/// alignments, each kept in the order it is added.
/// </summary>
/// <example>
/// <code>
/// var document = new ArchitectureBuilder("Storage")
///     .Group("api", icon: "cloud", title: "API")
///     .Service("db", icon: "database", title: "Database", parent: "api")
///     .Service("server", icon: "server", title: "Server", parent: "api")
///     .Edge("db", ArchitectureDirection.Left, "server", ArchitectureDirection.Right)
///     .Build();
/// </code>
/// </example>
public sealed class ArchitectureBuilder
{
	private readonly ArchitectureDocument _document = new();

	/// <param name="title">The title, or <c>null</c> for none.</param>
	public ArchitectureBuilder(string? title = null) => _document.DiagramTitle = title;

	/// <summary>Adds <c>group id(icon)[title] in parent</c>, leaving out each part that is <c>null</c>.</summary>
	public ArchitectureBuilder Group(string id, string? icon = null, string? title = null, string? parent = null)
	{
		ArgumentNullException.ThrowIfNull(id);
		_document.Groups.Add(new ArchitectureGroup(id) { Icon = icon, Title = title, Parent = parent });
		return this;
	}

	/// <summary>Adds <c>service id(icon)[title] in parent</c>, leaving out each part that is <c>null</c>.</summary>
	public ArchitectureBuilder Service(string id, string? icon = null, string? title = null, string? parent = null)
	{
		ArgumentNullException.ThrowIfNull(id);
		_document.Services.Add(new ArchitectureService(id) { Icon = icon, Title = title, Parent = parent });
		return this;
	}

	/// <summary>Adds <c>junction id in parent</c>, without <c>in</c> when <paramref name="parent"/> is <c>null</c>.</summary>
	public ArchitectureBuilder Junction(string id, string? parent = null)
	{
		ArgumentNullException.ThrowIfNull(id);
		_document.Junctions.Add(new ArchitectureJunction(id) { Parent = parent });
		return this;
	}

	/// <summary>Adds the edge <c>lhsId:lhsDir -- rhsDir:rhsId</c>, with an arrowhead at the right-hand node when <paramref name="arrow"/> is set.</summary>
	public ArchitectureBuilder Edge(string lhsId, ArchitectureDirection lhsDir, string rhsId, ArchitectureDirection rhsDir, string? title = null, bool arrow = false)
	{
		ArgumentNullException.ThrowIfNull(lhsId);
		ArgumentNullException.ThrowIfNull(rhsId);
		_document.Edges.Add(new ArchitectureEdge(lhsId, lhsDir, rhsId, rhsDir) { Title = title, RhsInto = arrow });
		return this;
	}

	/// <summary>Adds <c>align row</c> or <c>align column</c> of two or more services or junctions.</summary>
	public ArchitectureBuilder Align(ArchitectureAlignmentDirection direction, params string[] members)
	{
		ArgumentNullException.ThrowIfNull(members);
		var alignment = new ArchitectureAlignment(direction);
		alignment.Members.AddRange(members);
		_document.Alignments.Add(alignment);
		return this;
	}

	public ArchitectureDocument Build() => _document;
}
