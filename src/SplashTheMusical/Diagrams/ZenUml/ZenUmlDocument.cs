namespace SplashTheMusical.Diagrams.ZenUml;

/// <summary>
/// A ZenUML diagram: the <c>prog</c> rule of <c>sequenceParser.g4</c> in <c>@zenuml/core</c>. The title, the head of
/// participant and group declarations with an optional <c>@Starter</c>, then the statements in source order.
/// </summary>
/// <remarks>
/// A name, such as a participant's, is kept as <c>getFormattedText</c> gives it, with the quotes of a string taken off,
/// because that is the participant @zenuml/core draws. Text that @zenuml/core formats differently in different places,
/// such as a signature, a condition or parameters, is kept as written, from its first token to its last.
/// </remarks>
public sealed class ZenUmlDocument : MermaidDocument
{
	public override string DiagramType => "zenuml";

	/// <summary>The text after <c>title</c>, trimmed, or <c>null</c> when there is no <c>title</c>.</summary>
	public string? DiagramTitle { get; set; }

	/// <summary>The participants and groups of the head, in source order.</summary>
	public List<ZenUmlDeclaration> Declarations { get; init; } = [];

	/// <summary>The <c>@Starter</c> that ends the head, or <c>null</c> when there is none.</summary>
	public ZenUmlStarter? Starter { get; set; }

	public List<ZenUmlStatement> Statements { get; init; } = [];
}

/// <summary>A participant or a group of the head.</summary>
public abstract class ZenUmlDeclaration
{
	/// <summary>The annotations above the declaration, such as <c>%% @note Made once a day</c>, in source order. A write puts them above it again.</summary>
	public IReadOnlyList<MermaidAnnotation> Annotations { get; set; } = [];
}

/// <summary>
/// <c>participantType? stereotype? emoji? name width? label? COLOR?</c>, or a stereotype or participant type alone,
/// which @zenuml/core draws as a participant named <c>Missing `Participant`</c>.
/// </summary>
public sealed class ZenUmlParticipant : ZenUmlDeclaration
{
	public ZenUmlParticipant(string? name) => Name = name;

	/// <summary>The name, or <c>null</c> for a stereotype or participant type alone.</summary>
	public string? Name { get; }

	/// <summary>The annotation without its <c>@</c>, such as <c>Actor</c>, or <c>null</c>.</summary>
	public string? Type { get; init; }

	/// <summary>The name between <c>&lt;&lt;</c> and <c>&gt;&gt;</c>, <c>""</c> for a stereotype without one, or <c>null</c>.</summary>
	public string? Stereotype { get; init; }

	/// <summary>The name between <c>[</c> and <c>]</c>, or <c>null</c>.</summary>
	public string? Emoji { get; init; }

	/// <summary>The digits of the width, or <c>null</c>.</summary>
	public string? Width { get; init; }

	/// <summary>The name after <c>as</c>, or <c>null</c>.</summary>
	public string? Label { get; init; }

	/// <summary>The colour with its <c>#</c>, such as <c>#ff0000</c>, or <c>null</c>.</summary>
	public string? Color { get; init; }
}

/// <summary><c>group name? { participant* }</c>. The braces are optional.</summary>
public sealed class ZenUmlGroup : ZenUmlDeclaration
{
	public string? Name { get; init; }

	/// <summary>The participants inside the braces, or <c>null</c> when the group has no braces.</summary>
	public List<ZenUmlParticipant>? Participants { get; init; }
}

/// <summary><c>@Starter(name)</c>, or <c>@Starter</c> without a name.</summary>
public sealed class ZenUmlStarter
{
	public string? Name { get; init; }

	/// <inheritdoc cref="ZenUmlDeclaration.Annotations"/>
	public IReadOnlyList<MermaidAnnotation> Annotations { get; set; } = [];
}

/// <summary>One <c>stat</c> of a block.</summary>
public abstract class ZenUmlStatement
{
	/// <summary>
	/// The <c>//</c> comments right before the statement, each without its <c>//</c>, joined by line breaks, as
	/// <c>getComment</c> gives them, or <c>null</c>.
	/// </summary>
	public string? Comment { get; init; }

	/// <summary>
	/// The annotations above the statement and on lines inside it, such as <c>%% @note Made once a day</c>, in source
	/// order. A write puts them all above it, before its <see cref="Comment"/>.
	/// </summary>
	public IReadOnlyList<MermaidAnnotation> Annotations { get; set; } = [];
}

/// <summary><c>type? assignee =</c> before a message or a creation. Both are kept as written.</summary>
public sealed class ZenUmlAssignment
{
	public ZenUmlAssignment(string assignee)
	{
		ArgumentException.ThrowIfNullOrEmpty(assignee);
		Assignee = assignee;
	}

	public string Assignee { get; }

	public string? Type { get; init; }
}

/// <summary>
/// A sync message, <c>message</c>: <c>assignment? ((from -&gt;)? to .)? func (; | { block })?</c>, such as
/// <c>ret = A-&gt;B.method(x) { … }</c>. A message whose <c>messageBody</c> ANTLR's recovery left empty, at the end of a
/// <c>{</c> that is never closed, has no assignment, receiver or signature, and @zenuml/core draws it as a self-call
/// with an empty label.
/// </summary>
public sealed class ZenUmlMessage : ZenUmlStatement
{
	public ZenUmlAssignment? Assignment { get; init; }

	/// <summary>The name before <c>-&gt;</c>, or <c>null</c>.</summary>
	public string? From { get; init; }

	public string? FromEmoji { get; init; }

	/// <summary>The name before the <c>.</c>, or <c>null</c> when the message has none.</summary>
	public string? To { get; init; }

	public string? ToEmoji { get; init; }

	/// <summary>The <c>func</c> as written, such as <c>load().parse(x)</c>, or <c>null</c>.</summary>
	public string? Signature { get; init; }

	/// <summary>The statements between the braces, or <c>null</c> when the message has no braces.</summary>
	public List<ZenUmlStatement>? Statements { get; init; }
}

/// <summary>
/// An async message, <c>asyncMessage</c>: <c>(from -&gt;)? to : content</c>, or <c>from -&gt; to</c> without a colon.
/// With <see cref="Reply"/> it is <c>@return</c> before one, a reply.
/// </summary>
public sealed class ZenUmlAsyncMessage : ZenUmlStatement
{
	public string? From { get; init; }

	public string? FromEmoji { get; init; }

	/// <summary>The receiver, or <c>null</c> for <c>from -</c> alone.</summary>
	public string? To { get; init; }

	public string? ToEmoji { get; init; }

	/// <summary>
	/// The text after the colon to the end of the line, with the space after the colon, or <c>null</c> when there is no
	/// colon. An async message's label is the text trimmed, and a reply's the text formatted, then trimmed.
	/// </summary>
	public string? Content { get; init; }

	/// <summary>Whether the message follows <c>@return</c> or <c>@reply</c>.</summary>
	public bool Reply { get; init; }
}

/// <summary><c>return expr? ;?</c>.</summary>
public sealed class ZenUmlReturn : ZenUmlStatement
{
	/// <summary>The expression as written, or <c>null</c>.</summary>
	public string? Expression { get; init; }
}

/// <summary><c>returnAsyncMessage</c>: <c>from --&gt; to : content</c>, with the receiver and the colon optional.</summary>
public sealed class ZenUmlReturnMessage : ZenUmlStatement
{
	public ZenUmlReturnMessage(string from)
	{
		ArgumentException.ThrowIfNullOrEmpty(from);
		From = from;
	}

	public string From { get; }

	public string? FromEmoji { get; init; }

	public string? To { get; init; }

	public string? ToEmoji { get; init; }

	/// <summary>The text after the colon to the end of the line, or <c>null</c> when there is no colon.</summary>
	public string? Content { get; init; }
}

/// <summary><c>creation</c>: <c>assignment? new Constructor(parameters)? (; | { block })?</c>.</summary>
public sealed class ZenUmlCreation : ZenUmlStatement
{
	public ZenUmlAssignment? Assignment { get; init; }

	/// <summary>The name after <c>new</c>, or <c>null</c> for <c>new</c> alone.</summary>
	public string? Constructor { get; init; }

	/// <summary>The text between the parentheses as written, or <c>null</c> when there are no parentheses.</summary>
	public string? Parameters { get; init; }

	public List<ZenUmlStatement>? Statements { get; init; }
}

/// <summary>A divider, a line that starts with <c>==</c>.</summary>
public sealed class ZenUmlDivider : ZenUmlStatement
{
	public ZenUmlDivider(string text)
	{
		ArgumentNullException.ThrowIfNull(text);
		if (!text.StartsWith("==", StringComparison.Ordinal) || text.AsSpan().ContainsAny('\r', '\n'))
		{
			throw new ArgumentException("A divider is one line that starts with ==.", nameof(text));
		}

		Text = text;
	}

	/// <summary>The line from its first <c>=</c>, such as <c>== Phase two ==</c>.</summary>
	public string Text { get; }
}

/// <summary>The fragments of one block, with their keyword.</summary>
public enum ZenUmlFragmentKind
{
	/// <summary><c>while</c>, <c>for</c>, <c>foreach</c>, <c>forEach</c> or <c>loop</c>.</summary>
	Loop,

	/// <summary><c>opt</c>.</summary>
	Opt,

	/// <summary><c>par</c>.</summary>
	Par,

	/// <summary><c>critical</c>.</summary>
	Critical,

	/// <summary><c>section</c> or <c>frame</c>, or braces alone.</summary>
	Section,
}

/// <summary><c>loop</c>, <c>opt</c>, <c>par</c>, <c>critical</c> and <c>section</c>.</summary>
public sealed class ZenUmlFragment : ZenUmlStatement
{
	public ZenUmlFragment(ZenUmlFragmentKind kind) => Kind = kind;

	public ZenUmlFragmentKind Kind { get; }

	/// <summary>
	/// The text between the parentheses as written, or <c>null</c> when there are none or they are empty. A section's
	/// is its <c>atom</c>, which @zenuml/core does not draw.
	/// </summary>
	public string? Condition { get; init; }

	/// <summary>The statements between the braces, or <c>null</c> when the fragment has no braces.</summary>
	public List<ZenUmlStatement>? Statements { get; init; }
}

/// <summary><c>if (condition) { … } else if (condition) { … } else { … }</c>.</summary>
public sealed class ZenUmlAlt : ZenUmlStatement
{
	public string? Condition { get; init; }

	public List<ZenUmlStatement>? Statements { get; init; }

	public List<ZenUmlBranch> ElseIfs { get; init; } = [];

	/// <summary>The <c>else</c> branch, whose <see cref="ZenUmlBranch.Condition"/> is <c>null</c>, or <c>null</c>.</summary>
	public ZenUmlBranch? Else { get; init; }
}

/// <summary>An <c>else if</c> or <c>else</c> of a <see cref="ZenUmlAlt"/>, or a <c>catch</c> of a <see cref="ZenUmlTry"/>.</summary>
public sealed class ZenUmlBranch
{
	/// <summary>The condition, or a catch's parameters, as written, or <c>null</c>.</summary>
	public string? Condition { get; init; }

	/// <summary>The statements between the braces, or <c>null</c> when the branch has no braces.</summary>
	public List<ZenUmlStatement>? Statements { get; init; }
}

/// <summary><c>try { … } catch(e) { … } finally { … }</c>.</summary>
public sealed class ZenUmlTry : ZenUmlStatement
{
	public List<ZenUmlStatement> Statements { get; init; } = [];

	/// <summary>The catches, each with its parameters in <see cref="ZenUmlBranch.Condition"/>.</summary>
	public List<ZenUmlBranch> Catches { get; init; } = [];

	/// <summary>The statements of <c>finally</c>, or <c>null</c> when there is no <c>finally</c>.</summary>
	public List<ZenUmlStatement>? Finally { get; init; }
}

/// <summary><c>ref(content, participant, …)</c>.</summary>
public sealed class ZenUmlRef : ZenUmlStatement
{
	public ZenUmlRef(string text)
	{
		ArgumentException.ThrowIfNullOrEmpty(text);
		Text = text;
	}

	/// <summary>The text between the parentheses as written.</summary>
	public string Text { get; }
}
