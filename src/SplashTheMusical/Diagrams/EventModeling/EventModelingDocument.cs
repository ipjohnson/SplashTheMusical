namespace SplashTheMusical.Diagrams.EventModeling;

/// <summary>
/// An event modeling diagram: <c>eventmodeling</c>, then entities, time and reset frames, data blocks, notes and
/// given-when-then blocks, as <c>packages/parser/src/language/eventmodeling/event-modeling.langium</c> reads them. The
/// grammar keeps each kind of statement in a list of its own, so the order between kinds is not kept. mermaid.js has no
/// title or accessibility statement for this diagram: its lexer reads <c>title</c>, <c>accTitle</c> and
/// <c>accDescr</c> as names.
/// </summary>
public sealed class EventModelingDocument : MermaidDocument
{
	public override string DiagramType => "eventmodeling";

	/// <summary>The names of the <c>entity</c> statements, in source order, each a qualified name such as <c>Cart.Item</c>.</summary>
	public List<string> Entities { get; init; } = [];

	/// <summary>The annotations above statements of <see cref="Entities"/>, in the order of the statements, or <c>null</c> when none has one.</summary>
	public List<EventModelingEntityAnnotations>? EntityAnnotations { get; set; }

	/// <summary>The <c>tf</c>, <c>timeframe</c>, <c>rf</c> and <c>resetframe</c> statements in source order, the order mermaid.js draws them in.</summary>
	public List<EventModelingFrame> Frames { get; init; } = [];

	/// <summary>The <c>data</c> statements in source order.</summary>
	public List<EventModelingData> Data { get; init; } = [];

	/// <summary>The <c>note</c> statements in source order. mermaid.js draws no note.</summary>
	public List<EventModelingNote> Notes { get; init; } = [];

	/// <summary>The <c>gwt</c> statements in source order. mermaid.js draws no given-when-then block.</summary>
	public List<EventModelingGwt> Gwts { get; init; } = [];
}

/// <summary>The annotations above one <c>entity</c> statement of an <see cref="EventModelingDocument"/>.</summary>
public sealed class EventModelingEntityAnnotations
{
	/// <param name="index">The index of the statement in <see cref="EventModelingDocument.Entities"/>.</param>
	/// <param name="annotations">The annotations, in source order.</param>
	public EventModelingEntityAnnotations(int index, IReadOnlyList<MermaidAnnotation> annotations)
	{
		ArgumentOutOfRangeException.ThrowIfNegative(index);
		ArgumentNullException.ThrowIfNull(annotations);
		Index = index;
		Annotations = annotations;
	}

	public int Index { get; }

	public IReadOnlyList<MermaidAnnotation> Annotations { get; }
}

/// <summary>Which keyword starts a frame.</summary>
public enum EventModelingFrameKind
{
	/// <summary><c>tf</c> or <c>timeframe</c>: a frame that follows the frame before it.</summary>
	TimeFrame,

	/// <summary>
	/// <c>rf</c> or <c>resetframe</c>: a frame that has no relation from the frame before it unless its sources name
	/// one.
	/// </summary>
	ResetFrame,
}

/// <summary>
/// The grammar's <c>EmModelEntityType</c>, as written. The short and the long keyword of a type draw the same, and the
/// db's facts keep the keyword.
/// </summary>
public enum EventModelingEntityType
{
	/// <summary><c>rmo</c>, a read model.</summary>
	Rmo,

	/// <summary><c>readmodel</c>.</summary>
	ReadModel,

	/// <summary><c>ui</c>, a user interface.</summary>
	Ui,

	/// <summary><c>cmd</c>, a command.</summary>
	Cmd,

	/// <summary><c>command</c>.</summary>
	Command,

	/// <summary><c>evt</c>, an event.</summary>
	Evt,

	/// <summary><c>event</c>.</summary>
	Event,

	/// <summary><c>pcr</c>, a processor.</summary>
	Pcr,

	/// <summary><c>processor</c>.</summary>
	Processor,
}

/// <summary>The grammar's <c>EmDataType</c>, written between backticks before a frame's inline data or a data block.</summary>
public enum EventModelingDataType
{
	Json,
	Jsobj,
	Figma,
	Salt,
	Uri,
	Md,
	Html,
	Text,
}

/// <summary>
/// A frame: <c>tf</c> or <c>rf</c>, its name, its entity type and the entity's qualified name, then the frames it comes
/// from after <c>-&gt;&gt;</c>, a data reference in <c>[[ ]]</c> and inline data.
/// </summary>
public sealed class EventModelingFrame
{
	public EventModelingFrameKind Kind { get; set; }

	/// <summary>The frame's name, one to three ASCII digits. The db refuses two frames of one name.</summary>
	public required string Name { get; set; }

	public required EventModelingEntityType EntityType { get; set; }

	/// <summary>
	/// The entity's qualified name, such as <c>AddItem</c> or <c>Cart.ItemAdded</c>: names of letters, digits and
	/// <c>_</c> joined by <c>.</c>, none of them a keyword. A name of two parts puts the frame in a lane of its first part.
	/// </summary>
	public required string EntityIdentifier { get; set; }

	/// <summary>The names after each <c>-&gt;&gt;</c>, in source order. A name no frame has adds no relation.</summary>
	public List<string> SourceFrames { get; init; } = [];

	/// <summary>The name in <c>[[ ]]</c>, or <c>null</c> when there is none. It names a <c>data</c> statement, or nothing.</summary>
	public string? DataReference { get; set; }

	/// <summary>The type between backticks before <see cref="DataInline"/>, or <c>null</c> when there is none.</summary>
	public EventModelingDataType? DataType { get; set; }

	/// <summary>
	/// The inline data with its delimiters, as the grammar's <c>EM_DATA_INLINE</c> reads it: <c>{ ... }</c>,
	/// <c>"..."</c> or <c>'...'</c> on one line, to the last closing delimiter of the line. <c>null</c> when there is
	/// none.
	/// </summary>
	public string? DataInline { get; set; }

	/// <summary>The annotations above the frame, such as <c>%% @note Made once a day</c>, in source order. A write puts them above it again.</summary>
	public IReadOnlyList<MermaidAnnotation> Annotations { get; set; } = [];
}

/// <summary>A data statement: <c>data</c>, its name and a data block.</summary>
public sealed class EventModelingData
{
	/// <summary>The name a frame's data reference names: letters, digits and <c>_</c>, not a keyword.</summary>
	public required string Name { get; set; }

	/// <summary>The type between backticks before the block, or <c>null</c> when there is none.</summary>
	public EventModelingDataType? DataType { get; set; }

	/// <inheritdoc cref="EventModelingNote.Block"/>
	public required string Block { get; set; }

	/// <summary>The annotations above the statement, such as <c>%% @note Made once a day</c>, in source order. A write puts them above it again.</summary>
	public IReadOnlyList<MermaidAnnotation> Annotations { get; set; } = [];
}

/// <summary>A note statement: <c>note</c>, the name of a frame and a data block.</summary>
public sealed class EventModelingNote
{
	/// <summary>The name of the frame the note is on.</summary>
	public required string Frame { get; set; }

	/// <summary>The type between backticks before the block, or <c>null</c> when there is none.</summary>
	public EventModelingDataType? DataType { get; set; }

	/// <summary>
	/// The block from its <c>{</c> to its <c>}</c>, as the grammar's <c>EM_DATA_BLOCK</c> reads it: the <c>{</c> ends
	/// its line but for spaces and tabs, and the <c>}</c> starts a line and is followed by space or the end. The line
	/// break the token takes after the <c>}</c> is not kept.
	/// </summary>
	public required string Block { get; set; }

	/// <summary>The annotations above the statement, such as <c>%% @note Made once a day</c>, in source order. A write puts them above it again.</summary>
	public IReadOnlyList<MermaidAnnotation> Annotations { get; set; } = [];
}

/// <summary>A given-when-then statement: <c>gwt</c>, the name of a frame, and its <c>given</c>, <c>when</c> and <c>then</c> statements.</summary>
public sealed class EventModelingGwt
{
	/// <summary>The name of the frame the block is on.</summary>
	public required string Frame { get; set; }

	/// <summary>The statements after <c>given</c>, at least one.</summary>
	public List<EventModelingGwtStatement> Given { get; init; } = [];

	/// <summary>The statements after <c>when</c>, none when the block has no <c>when</c>.</summary>
	public List<EventModelingGwtStatement> When { get; init; } = [];

	/// <summary>The statements after <c>then</c>, at least one.</summary>
	public List<EventModelingGwtStatement> Then { get; init; } = [];

	/// <summary>
	/// The annotations above the statement, such as <c>%% @note Made once a day</c>, and above the lines inside it, in
	/// source order. A write puts them all above the statement.
	/// </summary>
	public IReadOnlyList<MermaidAnnotation> Annotations { get; set; } = [];
}

/// <summary>One statement of a given-when-then block: an entity type and the name of an entity.</summary>
public sealed class EventModelingGwtStatement
{
	public required EventModelingEntityType EntityType { get; set; }

	/// <summary>The entity's name: letters, digits and <c>_</c>, not a keyword.</summary>
	public required string Entity { get; set; }
}
