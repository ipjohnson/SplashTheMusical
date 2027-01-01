using SplashTheMusical.Schemas;

namespace SplashTheMusical.Diagrams.AsyncApi;

/// <summary>
/// The channels of an AsyncAPI document with the operations, messages and parameters of each, as
/// <see cref="AsyncApiLevels"/> draws them. It does not show which version of AsyncAPI the document is written in.
/// </summary>
/// <param name="defaultContentType">The content type of a message that names none, or <c>null</c>.</param>
internal sealed class AsyncApiModel(SchemaReferences references, IReadOnlyList<AsyncApiChannel> channels, string? defaultContentType)
{
	public SchemaReferences References { get; } = references;

	public IReadOnlyList<AsyncApiChannel> Channels { get; } = channels;

	public string? DefaultContentType { get; } = defaultContentType;
}

/// <summary>A channel of the document.</summary>
/// <param name="name">The channel's key in the document, which a focus names it by.</param>
/// <param name="address">Where its messages go, such as a topic, or <c>null</c> when the document does not know it.</param>
internal sealed class AsyncApiChannel(string name, string? address, MermaidValue value)
{
	public string Name { get; } = name;

	public string? Address { get; } = address;

	/// <summary>The address, or the name of a channel without one.</summary>
	public string Label => Address ?? Name;

	/// <summary>The channel's object, which holds its summary.</summary>
	public MermaidValue Value { get; } = value;

	public List<AsyncApiOperation> Operations { get; } = [];

	public List<AsyncApiMessage> Messages { get; } = [];

	public List<AsyncApiParameter> Parameters { get; } = [];
}

/// <summary>A parameter of a channel's address.</summary>
/// <param name="schema">The schema of its values, or <c>null</c> for a string whose <c>enum</c> is the parameter's own.</param>
internal sealed class AsyncApiParameter(string name, MermaidValue value, MermaidValue? schema = null)
{
	public string Name { get; } = name;

	public MermaidValue Value { get; } = value;

	public MermaidValue? Schema { get; } = schema;
}

/// <summary>What the application does on a channel.</summary>
/// <param name="action"><see cref="Send"/> or <see cref="Receive"/>, as the application does it.</param>
/// <param name="value">The operation's object with its traits, which holds its summary.</param>
internal sealed class AsyncApiOperation(string name, string action, AsyncApiObject value, IReadOnlyList<AsyncApiMessage> messages, AsyncApiReply? reply)
{
	public const string Send = "send";

	public const string Receive = "receive";

	public string Name { get; } = name;

	public string Action { get; } = action;

	public AsyncApiObject Value { get; } = value;

	public IReadOnlyList<AsyncApiMessage> Messages { get; } = messages;

	public AsyncApiReply? Reply { get; } = reply;
}

/// <summary>The reply of an operation.</summary>
/// <param name="address">Where a message says the reply goes, such as <c>$message.header#/replyTo</c>, or <c>null</c>.</param>
/// <param name="channel">The channel the reply is on, or <c>null</c>.</param>
internal sealed class AsyncApiReply(string? address, AsyncApiChannel? channel, IReadOnlyList<AsyncApiMessage> messages)
{
	public string? Address { get; } = address;

	public AsyncApiChannel? Channel { get; } = channel;

	public IReadOnlyList<AsyncApiMessage> Messages { get; } = messages;
}

/// <summary>A message of a channel.</summary>
/// <param name="name">The message's key in the document, which a focus names it by.</param>
/// <param name="value">The message's object with its traits, which holds its headers, content type and summary.</param>
internal sealed class AsyncApiMessage(string name, AsyncApiObject value, AsyncApiSchema? payload)
{
	public string Name { get; } = name;

	public AsyncApiObject Value { get; } = value;

	public AsyncApiSchema? Payload { get; } = payload;
}
