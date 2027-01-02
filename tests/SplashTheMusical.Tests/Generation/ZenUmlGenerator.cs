using CsCheck;
using SplashTheMusical.Diagrams.ZenUml;

namespace SplashTheMusical.Tests.Generation;

/// <summary>
/// Random ZenUML diagrams in the form <see cref="ZenUmlParser"/> gives them: a title, participants with annotations,
/// stereotypes, emoji, widths, labels and colours, groups with and without braces, a starter, then sync messages with
/// assignments, senders and blocks, async messages and replies, return messages, returns, creations, dividers, refs,
/// every fragment and <c>if</c> with its branches and <c>try</c> with its catches, nested two deep, each with comments.
/// Names hold spaces, keywords, digits, dots and non-ASCII letters, so some are written in quotes.
/// </summary>
/// <remarks>
/// Line breaks do not end a statement, so the generator leaves out forms the writer cannot keep apart from the next
/// statement: a participant without a name, a group without a name or braces, a message without a receiver whose
/// method has no parentheses, which the head would read as a participant, and an async message or return message
/// without a receiver. A name is never <c>""</c>, on which mermaid.js's renderer throws.
/// </remarks>
public static class ZenUmlGenerator
{
	private static readonly string[] Names = ["Alice", "Bob", "A1", "x_y", "Ünïcödé", "日本語", "Book Service", "if", "1abc", "a.b"];

	private static readonly string[] Signatures = ["m()", "method(x, y + 1)", "load().parse()", "go", "get(\"a b\")", "run(int x)", "[rocket]fire()"];

	/// <summary>Methods of a message without a receiver, which start with a name and a parenthesis.</summary>
	private static readonly string[] OwnSignatures = ["m()", "selfCall()", "check(x).then()"];

	private static readonly string[] Conditions = ["x > 1", "is_sick", "true", "i < 10", "a == b && c", "user.isAdmin()", "\"quoted\""];

	private static readonly string[] Expressions = ["x", "\"out of stock\"", "a + b", "x.y", "-1"];

	private static readonly Gen<string> Name = Gen.OneOf(Names);

	private static readonly Gen<string?> Emoji = Gen.Frequency((5, Gen.Const((string?)null)), (1, Gen.OneOf("smile", "rocket").Select(e => (string?)e)));

	private static readonly Gen<string> Text = GenText.Line;

	/// <summary>Text after a colon: nothing, or a space and a line of text.</summary>
	private static readonly Gen<string> Content = Gen.Frequency((1, Gen.Const("")), (6, Text.Select(t => " " + t)));

	private static readonly Gen<string?> Comment = Gen.Frequency(
		(4, Gen.Const((string?)null)),
		(1, Text.Select(t => " " + t).List[1, 3].Select(lines => (string?)string.Join('\n', lines))));

	private static readonly Gen<ZenUmlAssignment?> Assignment = Gen.Frequency(
		(3, Gen.Const((ZenUmlAssignment?)null)),
		(1, Gen.Select(Gen.OneOf("ret", "a, b", "x1", "\"s\""), Gen.OneOf("int", "Result").OrNull(), (assignee, type) => (ZenUmlAssignment?)new ZenUmlAssignment(assignee) { Type = type })));

	private static readonly Gen<ZenUmlParticipant> Participant =
		Gen.Select(
			Name,
			Gen.OneOf("Actor", "Database", "EC2", "Boundary", "Foo").OrNull(),
			Gen.OneOf("Repo", "", "Service").OrNull(),
			Emoji,
			Gen.OneOf("200", "80").OrNull(),
			Name.OrNull(),
			Gen.OneOf("#ff0000", "#FFF").OrNull(),
			(name, type, stereotype, emoji, width, label, color) =>
				new ZenUmlParticipant(name) { Type = type, Stereotype = stereotype, Emoji = emoji, Width = width, Label = label, Color = color });

	private static readonly Gen<ZenUmlDeclaration> Declaration = Gen.Frequency(
		(4, Participant.Select(p => (ZenUmlDeclaration)p)),
		(1, Gen.Select(Name.OrNull(), Participant.List[0, 3], Gen.Bool, (name, participants, braces) =>
			(ZenUmlDeclaration)new ZenUmlGroup { Name = name ?? (braces ? null : "G"), Participants = braces || name is null ? participants : null })));

	public static Gen<ZenUmlDocument> Document { get; } =
		Gen.Select(
			Text.Select(t => t[0] is '.' or '=' or '(' ? "T " + t : t).OrNull(),
			Declaration.List[0, 4],
			Gen.Frequency((3, Gen.Const((ZenUmlStarter?)null)), (1, Name.OrNull().Select(n => (ZenUmlStarter?)new ZenUmlStarter { Name = n }))),
			Statements(2).List[0, 8],
			(title, declarations, starter, statements) => new ZenUmlDocument
			{
				DiagramTitle = title,
				Declarations = declarations,
				Starter = starter,
				Statements = starter is null && statements.Count > 0 ? [Untyped(statements[0]), .. statements.Skip(1)] : statements,
			}).WithNestedNotes();

	/// <summary>
	/// The statement without the type of its assignment. Without a starter, the head would read the type of a first
	/// statement's assignment as a participant, as mermaid.js does.
	/// </summary>
	private static ZenUmlStatement Untyped(ZenUmlStatement statement) => statement switch
	{
		ZenUmlMessage { Assignment.Type: not null } message => new ZenUmlMessage
		{
			Comment = message.Comment,
			Assignment = new ZenUmlAssignment(message.Assignment.Assignee),
			From = message.From,
			FromEmoji = message.FromEmoji,
			To = message.To,
			ToEmoji = message.ToEmoji,
			Signature = message.Signature,
			Statements = message.Statements,
		},
		ZenUmlCreation { Assignment.Type: not null } creation => new ZenUmlCreation
		{
			Comment = creation.Comment,
			Assignment = new ZenUmlAssignment(creation.Assignment.Assignee),
			Constructor = creation.Constructor,
			Parameters = creation.Parameters,
			Statements = creation.Statements,
		},
		_ => statement,
	};

	private static Gen<ZenUmlStatement> Leaf => Gen.Frequency(
		(4, Gen.Select(Comment, Assignment, Name.OrNull(), Emoji, Name, Emoji, Gen.OneOf(Signatures).OrNull(), (comment, assignment, from, fromEmoji, to, toEmoji, signature) =>
			(ZenUmlStatement)new ZenUmlMessage { Comment = comment, Assignment = assignment, From = from, FromEmoji = from is null ? null : fromEmoji, To = to, ToEmoji = toEmoji, Signature = signature })),
		(2, Gen.Select(Comment, Assignment, Gen.OneOf(OwnSignatures), (comment, assignment, signature) =>
			(ZenUmlStatement)new ZenUmlMessage { Comment = comment, Assignment = assignment, Signature = signature })),
		(4, Gen.Select(Comment, Name.OrNull(), Name, Emoji, Content.OrNull(), Gen.Bool, (comment, from, to, toEmoji, content, reply) =>
			(ZenUmlStatement)new ZenUmlAsyncMessage { Comment = comment, From = from, To = to, ToEmoji = toEmoji, Content = from is null ? content ?? "" : content, Reply = reply })),
		(1, Gen.Select(Comment, Name, Name, Content.OrNull(), (comment, from, to, content) =>
			(ZenUmlStatement)new ZenUmlReturnMessage(from) { Comment = comment, To = to, Content = content })),
		(2, Gen.Select(Comment, Gen.OneOf(Expressions).OrNull(), (comment, expression) =>
			(ZenUmlStatement)new ZenUmlReturn { Comment = comment, Expression = expression })),
		(2, Gen.Select(Comment, Assignment, Name.OrNull(), Gen.OneOf("", "1", "a, b", "int x", "name = 1").OrNull(), (comment, assignment, constructor, parameters) =>
			(ZenUmlStatement)new ZenUmlCreation { Comment = comment, Assignment = assignment, Constructor = constructor, Parameters = constructor is null ? null : parameters })),
		(1, Gen.Select(Comment, Text, Gen.Bool, (comment, text, spaced) =>
			(ZenUmlStatement)new ZenUmlDivider(spaced ? "== " + text + " ==" : "==" + text) { Comment = comment })),
		(1, Gen.Select(Comment, Gen.OneOf("Login, Alice", "Pay", "Login, Alice Bob"), (comment, text) =>
			(ZenUmlStatement)new ZenUmlRef(text) { Comment = comment })));

	/// <summary>Statements with blocks nested up to <paramref name="depth"/> deep.</summary>
	private static Gen<ZenUmlStatement> Statements(int depth)
	{
		if (depth == 0)
		{
			return Leaf;
		}

		var inner = Statements(depth - 1).List[0, 3];
		var block = Gen.Frequency((1, Gen.Const((List<ZenUmlStatement>?)null)), (2, inner.Select(s => (List<ZenUmlStatement>?)s)));
		var condition = Gen.OneOf(Conditions).OrNull();
		var message = Gen.Select(Comment, Assignment, Name.OrNull(), Name, Gen.OneOf(Signatures), inner, (comment, assignment, from, to, signature, statements) =>
			(ZenUmlStatement)new ZenUmlMessage { Comment = comment, Assignment = assignment, From = from, To = to, Signature = signature, Statements = statements });
		var creation = Gen.Select(Comment, Assignment, Name, inner, (comment, assignment, constructor, statements) =>
			(ZenUmlStatement)new ZenUmlCreation { Comment = comment, Assignment = assignment, Constructor = constructor, Parameters = "", Statements = statements });
		var fragment = Gen.Select(Comment, Gen.OneOf(Enum.GetValues<ZenUmlFragmentKind>()), condition, Gen.OneOf("s1", "1").OrNull(), block, (comment, kind, text, atom, statements) =>
		{
			var bare = kind is ZenUmlFragmentKind.Opt or ZenUmlFragmentKind.Par or ZenUmlFragmentKind.Critical && statements is null;
			return (ZenUmlStatement)new ZenUmlFragment(kind)
			{
				Comment = comment,
				Condition = bare ? null : kind == ZenUmlFragmentKind.Section ? atom : text,
				Statements = statements,
			};
		});
		var branch = Gen.Select(condition, block, (text, statements) => new ZenUmlBranch { Condition = text, Statements = statements });
		var alt = Gen.Select(Comment, condition, block, branch.List[0, 2], inner, Gen.Bool, (comment, text, statements, elseIfs, otherwise, hasElse) =>
			(ZenUmlStatement)new ZenUmlAlt
			{
				Comment = comment,
				Condition = text,
				Statements = statements,
				ElseIfs = elseIfs,
				Else = hasElse ? new ZenUmlBranch { Statements = otherwise } : null,
			});
		var @catch = Gen.Select(Gen.OneOf("Timeout e", "Exception").OrNull(), inner, (parameters, statements) => new ZenUmlBranch { Condition = parameters, Statements = statements });
		var @try = Gen.Select(Comment, inner, @catch.List[0, 2], block, (comment, statements, catches, @finally) =>
			(ZenUmlStatement)new ZenUmlTry { Comment = comment, Statements = statements, Catches = catches, Finally = @finally });
		return Gen.Frequency((8, Leaf), (2, message), (1, creation), (2, fragment), (1, alt), (1, @try));
	}
}
