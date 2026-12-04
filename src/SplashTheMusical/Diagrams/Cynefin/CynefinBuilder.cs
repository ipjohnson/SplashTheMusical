namespace SplashTheMusical.Diagrams.Cynefin;

/// <summary>A short fluent way to build a <see cref="CynefinDocument"/>: a title, the domains' items and the transitions.</summary>
/// <example>
/// <code>
/// var document = new CynefinBuilder("Strategy")
///     .Domain(CynefinDomain.Complex, "Market research", "Experiments")
///     .Domain(CynefinDomain.Clear, "Standard pricing")
///     .Transition(CynefinDomain.Complex, CynefinDomain.Clear, "Pattern codified")
///     .Build();
/// </code>
/// </example>
public sealed class CynefinBuilder
{
	private readonly CynefinDocument _document = new();

	/// <param name="title">The title, or <c>null</c> for none.</param>
	public CynefinBuilder(string? title = null) => _document.DiagramTitle = title;

	/// <summary>Adds a block of <paramref name="domain"/> with <paramref name="items"/>.</summary>
	public CynefinBuilder Domain(CynefinDomain domain, params string[] items)
	{
		ArgumentNullException.ThrowIfNull(items);
		var block = new CynefinDomainBlock { Domain = domain };
		foreach (var item in items)
		{
			ArgumentNullException.ThrowIfNull(item, nameof(items));
			block.Items.Add(item);
		}

		_document.Domains.Add(block);
		return this;
	}

	/// <summary>Adds the transition <c>from --&gt; to</c>, with <c>: "label"</c> when <paramref name="label"/> is not <c>null</c>.</summary>
	public CynefinBuilder Transition(CynefinDomain from, CynefinDomain to, string? label = null)
	{
		_document.Transitions.Add(new CynefinTransition { From = from, To = to, Label = label });
		return this;
	}

	public CynefinDocument Build() => _document;
}
