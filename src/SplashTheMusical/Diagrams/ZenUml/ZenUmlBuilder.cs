namespace SplashTheMusical.Diagrams.ZenUml;

/// <summary>
/// A short fluent way to build a <see cref="ZenUmlDocument"/> for the common case: a title, participants, sync and
/// async messages, returns and dividers at the top level. Each call adds what the source would have, in order. For
/// groups, creations, fragments and nested blocks, add them to <see cref="ZenUmlDocument.Declarations"/> and
/// <see cref="ZenUmlDocument.Statements"/>.
/// </summary>
/// <example>
/// <code>
/// var document = new ZenUmlBuilder()
///     .Title("Checkout")
///     .Participant("Customer", type: "Actor")
///     .Participant("Shop", label: "Web Shop")
///     .Call("Customer", "Shop", "checkout(cart)")
///     .Message("Shop", "Customer", "receipt")
///     .Build();
/// </code>
/// </example>
public sealed class ZenUmlBuilder
{
	private readonly ZenUmlDocument _document = new();

	/// <summary>Sets the <c>title</c>.</summary>
	public ZenUmlBuilder Title(string title)
	{
		_document.DiagramTitle = title;
		return this;
	}

	/// <summary>Declares a participant, with an annotation such as <c>Actor</c> or <c>Database</c> and an <c>as</c> label.</summary>
	public ZenUmlBuilder Participant(string name, string? type = null, string? label = null, string? color = null)
	{
		ArgumentException.ThrowIfNullOrEmpty(name);
		_document.Declarations.Add(new ZenUmlParticipant(name) { Type = type, Label = label, Color = color });
		return this;
	}

	/// <summary>Adds the sync message <c>from-&gt;to.signature</c>, or <c>to.signature</c> when <paramref name="from"/> is <c>null</c>.</summary>
	public ZenUmlBuilder Call(string? from, string to, string signature) =>
		Add(new ZenUmlMessage { From = from, To = to, Signature = signature });

	/// <summary>Adds the async message <c>from-&gt;to: text</c>.</summary>
	public ZenUmlBuilder Message(string from, string to, string text) =>
		Add(new ZenUmlAsyncMessage { From = from, To = to, Content = " " + text });

	/// <summary>Adds <c>return expression</c>.</summary>
	public ZenUmlBuilder Return(string expression) => Add(new ZenUmlReturn { Expression = expression });

	/// <summary>Adds the divider <c>== text ==</c>.</summary>
	public ZenUmlBuilder Divider(string text) => Add(new ZenUmlDivider("== " + text + " =="));

	public ZenUmlDocument Build() => _document;

	private ZenUmlBuilder Add(ZenUmlStatement statement)
	{
		_document.Statements.Add(statement);
		return this;
	}
}
