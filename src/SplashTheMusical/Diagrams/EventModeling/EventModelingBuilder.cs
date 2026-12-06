namespace SplashTheMusical.Diagrams.EventModeling;

/// <summary>A short fluent way to build an <see cref="EventModelingDocument"/>: its time and reset frames and its data statements.</summary>
/// <example>
/// <code>
/// var document = new EventModelingBuilder()
///     .TimeFrame("01", EventModelingEntityType.Ui, "CartUI")
///     .TimeFrame("02", EventModelingEntityType.Cmd, "AddItem")
///     .TimeFrame("03", EventModelingEntityType.Evt, "Cart.ItemAdded", "02")
///     .Build();
/// </code>
/// </example>
public sealed class EventModelingBuilder
{
	private readonly EventModelingDocument _document = new();

	/// <summary>Adds a <c>tf</c> frame, with a relation from each frame of <paramref name="sources"/>.</summary>
	public EventModelingBuilder TimeFrame(string name, EventModelingEntityType type, string entity, params string[] sources) =>
		Frame(EventModelingFrameKind.TimeFrame, name, type, entity, sources);

	/// <summary>Adds an <c>rf</c> frame, with a relation from each frame of <paramref name="sources"/>.</summary>
	public EventModelingBuilder ResetFrame(string name, EventModelingEntityType type, string entity, params string[] sources) =>
		Frame(EventModelingFrameKind.ResetFrame, name, type, entity, sources);

	/// <summary>Adds the statement <c>data <paramref name="name"/> <paramref name="block"/></c>.</summary>
	/// <param name="block">The block from its <c>{</c> to its <c>}</c>, each on a line of its own.</param>
	public EventModelingBuilder Data(string name, string block)
	{
		ArgumentNullException.ThrowIfNull(name);
		ArgumentNullException.ThrowIfNull(block);
		_document.Data.Add(new EventModelingData { Name = name, Block = block });
		return this;
	}

	public EventModelingDocument Build() => _document;

	private EventModelingBuilder Frame(EventModelingFrameKind kind, string name, EventModelingEntityType type, string entity, string[] sources)
	{
		ArgumentNullException.ThrowIfNull(name);
		ArgumentNullException.ThrowIfNull(entity);
		ArgumentNullException.ThrowIfNull(sources);
		var frame = new EventModelingFrame { Kind = kind, Name = name, EntityType = type, EntityIdentifier = entity };
		foreach (var source in sources)
		{
			ArgumentNullException.ThrowIfNull(source, nameof(sources));
			frame.SourceFrames.Add(source);
		}

		_document.Frames.Add(frame);
		return this;
	}
}
