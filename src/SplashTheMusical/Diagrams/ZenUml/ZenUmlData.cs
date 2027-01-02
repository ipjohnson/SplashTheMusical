using SplashTheMusical.Parsing;

namespace SplashTheMusical.Diagrams.ZenUml;

/// <summary>What @zenuml/core draws a statement as, with <c>walkStatements</c>'s kinds.</summary>
internal enum ZenUmlDrawnKind
{
	Sync,
	Async,
	Creation,
	Return,
	Divider,
	Fragment,
}

/// <summary>A participant as <c>OrderedParticipants</c> gives it.</summary>
internal sealed class ZenUmlDataParticipant(string name)
{
	public string Name { get; } = name;

	public string? Label { get; set; }

	public string? Type { get; set; }

	public string? Stereotype { get; set; }

	public string? Emoji { get; set; }

	public string? Color { get; set; }

	public string? GroupId { get; set; }

	public bool IsStarter { get; set; }

	/// <summary><c>getDisplayName</c>: the label, or the name when the label is empty.</summary>
	public string DisplayName => string.IsNullOrEmpty(Label) ? Name : Label;

	internal void Merge(string? type = null, string? stereotype = null, string? emoji = null, string? label = null, string? color = null, string? groupId = null, bool isStarter = false)
	{
		// mergeOptions keeps the first truthy value of each option.
		Type = Truthy(Type) ? Type : type ?? Type;
		Stereotype = Truthy(Stereotype) ? Stereotype : stereotype ?? Stereotype;
		Emoji = Truthy(Emoji) ? Emoji : emoji ?? Emoji;
		Label = Truthy(Label) ? Label : label ?? Label;
		Color = Truthy(Color) ? Color : color ?? Color;
		GroupId = Truthy(GroupId) ? GroupId : groupId ?? GroupId;
		IsStarter |= isStarter;
	}

	private static bool Truthy(string? value) => !string.IsNullOrEmpty(value);
}

/// <summary>A statement as <c>walkStatements</c> gives it, with what <c>buildStatementGeometry</c> draws for it.</summary>
internal sealed class ZenUmlDataStatement(ZenUmlDrawnKind kind, ZenUmlStatement statement)
{
	public ZenUmlDrawnKind Kind { get; } = kind;

	public ZenUmlStatement Statement { get; } = statement;

	public string From { get; init; } = "";

	public string To { get; init; } = "";

	/// <summary>The label, trimmed, as the renderer draws it.</summary>
	public string Label { get; init; } = "";

	/// <summary>The comment's text, as <c>Comment.ts</c> reads it, or <c>null</c> when nothing is drawn.</summary>
	public string? Comment { get; init; }

	/// <summary>The assignee of a sync message or a creation, drawn as a return to the sender, or <c>null</c>.</summary>
	public string? AssignmentReturn { get; init; }

	/// <summary>A fragment's kind as the renderer names it: <c>loop</c>, <c>alt</c>, <c>tcf</c> and so on.</summary>
	public string? FragmentKind { get; init; }

	/// <summary>The labels of a fragment's later sections, each drawn after a separator line.</summary>
	public List<string> Sections { get; init; } = [];

	public int Depth { get; init; }
}

/// <summary>
/// The parse results @zenuml/core's renderer reads: the participants of <c>ToCollector</c> in the order of
/// <c>OrderedParticipants</c>, with <c>_STARTER_</c> first when a message has no sender, and the statements of
/// <c>walkStatements</c> with their senders, receivers and labels.
/// </summary>
internal sealed class ZenUmlData
{
	public const string DefaultStarter = "_STARTER_";

	internal const string MissingParticipant = "Missing `Participant`";
	private const string MissingConstructor = "Missing Constructor";

	private readonly Dictionary<string, ZenUmlDataParticipant> _byName = new(StringComparer.Ordinal);
	private readonly List<ZenUmlDataParticipant> _collected = [];
	private bool _someMessageHasNoSender;
	private int _messages;

	private ZenUmlData(ZenUmlDocument document)
	{
		Title = document.DiagramTitle is { Length: > 0 } title ? title : null;
		Starter = document.Starter?.Name is { Length: > 0 } starter ? starter : null;
	}

	public string? Title { get; }

	/// <summary>The name in <c>@Starter(name)</c>, or <c>null</c>.</summary>
	public string? Starter { get; }

	public List<ZenUmlDataParticipant> Participants { get; } = [];

	public List<ZenUmlDataStatement> Statements { get; } = [];

	public static ZenUmlData From(ZenUmlDocument document)
	{
		ArgumentNullException.ThrowIfNull(document);
		var data = new ZenUmlData(document);
		data.Collect(document);
		data.Walk(document.Statements, DefaultStarter, data.Starter, owner: null, data.Starter, depth: 0);
		if ((data._messages == 0 && data._collected.Count == 0) || data._someMessageHasNoSender)
		{
			data.Participants.Add(new ZenUmlDataParticipant(DefaultStarter) { IsStarter = true });
		}

		data.Participants.AddRange(data._collected);
		return data;
	}

	private void Add(string name, string? type = null, string? stereotype = null, string? emoji = null, string? label = null, string? color = null, string? groupId = null, bool isStarter = false)
	{
		if (name.Length == 0)
		{
			return;
		}

		if (!_byName.TryGetValue(name, out var participant))
		{
			participant = new ZenUmlDataParticipant(name);
			_byName[name] = participant;
			_collected.Add(participant);
		}

		participant.Merge(type, stereotype, emoji, label, color, groupId, isStarter);
	}

	/// <summary><c>ToCollector</c>'s walk of the parse tree: declarations, the starter, then each sender and receiver.</summary>
	private void Collect(ZenUmlDocument document)
	{
		foreach (var declaration in document.Declarations)
		{
			if (declaration is ZenUmlGroup group)
			{
				foreach (var participant in group.Participants ?? [])
				{
					Declare(participant, group.Name);
				}
			}
			else
			{
				Declare((ZenUmlParticipant)declaration, null);
			}
		}

		if (Starter is { } starter)
		{
			Add(starter, isStarter: true);
		}

		CollectStatements(document.Statements, owner: null);
	}

	private void Declare(ZenUmlParticipant participant, string? groupId)
	{
		var name = string.IsNullOrEmpty(participant.Name) ? MissingParticipant : participant.Name;
		Add(name, participant.Type, participant.Stereotype, participant.Emoji, participant.Label, participant.Color, groupId);
	}

	/// <summary>The participants of the statements, and each message <c>MessageCollector</c> counts whose <c>From()</c> is empty.</summary>
	private void CollectStatements(List<ZenUmlStatement>? statements, string? owner)
	{
		foreach (var statement in statements ?? [])
		{
			var origin = owner ?? Starter;
			switch (statement)
			{
				case ZenUmlMessage message:
					Message(message.From ?? origin);
					AddEndpoint(message.From, message.FromEmoji);
					AddEndpoint(message.To, message.ToEmoji);
					CollectStatements(message.Statements, message.To ?? owner);
					break;
				case ZenUmlAsyncMessage async:
					Message(async.From ?? origin);
					AddEndpoint(async.From, async.FromEmoji);
					AddEndpoint(async.To, async.ToEmoji);
					break;
				case ZenUmlCreation creation:
					var created = CreationOwner(creation);
					Add(created);
					Message(origin);
					CollectStatements(creation.Statements, created);
					break;
				case ZenUmlReturnMessage reply:
					Message(reply.From);
					AddEndpoint(reply.From, reply.FromEmoji);
					AddEndpoint(reply.To, reply.ToEmoji);
					break;
				case ZenUmlReturn @return:
					Message(origin);
					if (origin is not null)
					{
						Add(origin);
					}

					CollectExpression(@return.Expression);
					break;
				case ZenUmlAlt alt:
					CollectStatements(alt.Statements, owner);
					foreach (var branch in alt.ElseIfs)
					{
						CollectStatements(branch.Statements, owner);
					}

					CollectStatements(alt.Else?.Statements, owner);
					break;
				case ZenUmlTry @try:
					CollectStatements(@try.Statements, owner);
					foreach (var branch in @try.Catches)
					{
						CollectStatements(branch.Statements, owner);
					}

					CollectStatements(@try.Finally, owner);
					break;
				case ZenUmlFragment fragment:
					CollectStatements(fragment.Statements, owner);
					break;
				case ZenUmlRef @ref:
					var names = RefNames(@ref.Text);
					for (var i = 1; i < names.Count; i++)
					{
						Add(names[i]);
					}

					break;
			}
		}
	}

	private void Message(string? from)
	{
		_messages++;
		_someMessageHasNoSender |= string.IsNullOrEmpty(from);
	}

	private void AddEndpoint(string? name, string? emoji)
	{
		if (name is not null)
		{
			Add(name, emoji: emoji);
		}
	}

	/// <summary>
	/// The participants an expression adds: the <c>to</c> of each <c>to.func</c> and the owner of each <c>new</c>,
	/// outside parentheses, which make <c>ToCollector</c> blind.
	/// </summary>
	private void CollectExpression(string? expression)
	{
		foreach (var name in ExpressionParticipants(expression))
		{
			Add(name);
		}
	}

	/// <summary>The names <see cref="CollectExpression"/> adds, in order.</summary>
	internal static List<string> ExpressionParticipants(string? expression)
	{
		var names = new List<string>();
		if (expression is null)
		{
			return names;
		}

		var tokens = new PooledList<ZenUmlToken>(16);
		try
		{
			ZenUmlLexer.Lex(expression, ref tokens);
			var depth = 0;
			ZenUmlToken? previous = null;
			for (var i = 0; i < tokens.Count; i++)
			{
				var token = tokens[i];
				if (!token.IsVisible)
				{
					continue;
				}

				if (token.Kind == ZenUmlTokenKind.OpenParen)
				{
					depth++;
				}
				else if (token.Kind == ZenUmlTokenKind.CloseParen)
				{
					depth--;
				}
				else if (depth == 0 && IsName(token.Kind) && (!previous.HasValue || previous.Value.Kind != ZenUmlTokenKind.Dot))
				{
					var next = NextVisible(tokens.AsSpan(), i + 1);
					if (next.Kind == ZenUmlTokenKind.Dot || (previous.HasValue && previous.Value.Kind == ZenUmlTokenKind.New))
					{
						var text = expression.AsSpan(token.Start, token.Length);
						names.Add(token.Kind is ZenUmlTokenKind.Id or ZenUmlTokenKind.DigitLeadingName ? text.ToString() : ZenUmlText.Format(text));
					}
				}

				previous = token;
			}
		}
		finally
		{
			tokens.Dispose();
		}

		return names;
	}

	/// <summary>
	/// <c>walkStatements</c>: each statement with the sender the renderer draws, which is the provided one, then the
	/// receiver of the enclosing message, then the starter, then <c>_STARTER_</c>.
	/// </summary>
	/// <param name="origin">The sender of a statement that names none: <c>currentOrigin</c>.</param>
	/// <param name="parsedOrigin">The <c>Origin()</c> of the parse tree, which is <c>null</c> at the top without a starter.</param>
	/// <param name="owner">The receiver of the enclosing message or creation, which a message without one goes to.</param>
	/// <param name="returnTo">Where <c>return</c> goes: the sender of the enclosing message, or the starter.</param>
	private void Walk(List<ZenUmlStatement>? statements, string origin, string? parsedOrigin, string? owner, string? returnTo, int depth)
	{
		foreach (var statement in statements ?? [])
		{
			var comment = CommentText(statement.Comment);
			switch (statement)
			{
				case ZenUmlMessage message:
					{
						var from = message.From ?? parsedOrigin ?? origin;
						var to = message.To ?? owner ?? DefaultStarter;
						Statements.Add(new ZenUmlDataStatement(ZenUmlDrawnKind.Sync, statement)
						{
							From = from,
							To = to,
							Label = SignatureLabel(message.Signature),
							Comment = comment,
							AssignmentReturn = message.Assignment is { } assignment ? ZenUmlText.Format(assignment.Assignee) : null,
							Depth = depth,
						});
						Walk(message.Statements, to, message.To ?? owner ?? parsedOrigin, message.To ?? owner, message.From ?? parsedOrigin, depth + 1);
						break;
					}

				case ZenUmlAsyncMessage async:
					{
						var from = async.From ?? parsedOrigin ?? origin;
						var label = ZenUmlText.Trim(async.Content ?? "").ToString();
						if (async.Reply)
						{
							Statements.Add(new ZenUmlDataStatement(ZenUmlDrawnKind.Return, statement)
							{
								From = from,
								To = async.To ?? returnTo ?? DefaultStarter,
								Label = ZenUmlText.Trim(ZenUmlText.Format(async.Content ?? "")).ToString(),
								Comment = comment,
								Depth = depth,
							});
						}
						else
						{
							Statements.Add(new ZenUmlDataStatement(ZenUmlDrawnKind.Async, statement)
							{
								From = from,
								To = async.To ?? owner ?? from,
								Label = label,
								Comment = comment,
								Depth = depth,
							});
						}

						break;
					}

				case ZenUmlCreation creation:
					{
						var to = CreationOwner(creation);
						Statements.Add(new ZenUmlDataStatement(ZenUmlDrawnKind.Creation, statement)
						{
							From = parsedOrigin ?? origin,
							To = to,
							Label = "«" + (ParametersLabel(creation.Parameters) is { Length: > 0 } parameters ? parameters : "create") + "»",
							Comment = comment,
							AssignmentReturn = creation.Assignment is { } assignment ? ZenUmlText.Format(assignment.Assignee) : null,
							Depth = depth,
						});
						Walk(creation.Statements, to, to, to, parsedOrigin, depth + 1);
						break;
					}

				case ZenUmlReturnMessage reply:
					Statements.Add(new ZenUmlDataStatement(ZenUmlDrawnKind.Return, statement)
					{
						From = reply.From,
						To = reply.To ?? returnTo ?? DefaultStarter,
						Label = ZenUmlText.Trim(ZenUmlText.Format(reply.Content ?? "")).ToString(),
						Comment = comment,
						Depth = depth,
					});
					break;
				case ZenUmlReturn @return:
					Statements.Add(new ZenUmlDataStatement(ZenUmlDrawnKind.Return, statement)
					{
						From = parsedOrigin ?? origin,
						To = returnTo ?? DefaultStarter,
						Label = @return.Expression is { } expression ? ZenUmlText.Trim(ZenUmlText.Format(expression)).ToString() : "",
						Comment = comment,
						Depth = depth,
					});
					break;
				case ZenUmlDivider divider:
					Statements.Add(new ZenUmlDataStatement(ZenUmlDrawnKind.Divider, statement)
					{
						Label = DividerLabel(divider.Text),
						Depth = depth,
					});
					break;
				case ZenUmlAlt alt:
					{
						var sections = new List<string>();
						foreach (var branch in alt.ElseIfs)
						{
							sections.Add(ConditionLabel(branch.Condition));
						}

						if (alt.Else is not null)
						{
							sections.Add("else");
						}

						Statements.Add(Fragment(statement, "alt", ConditionLabel(alt.Condition), sections, comment, depth));
						Walk(alt.Statements, origin, parsedOrigin, owner, returnTo, depth + 1);
						foreach (var branch in alt.ElseIfs)
						{
							Walk(branch.Statements, origin, parsedOrigin, owner, returnTo, depth + 1);
						}

						Walk(alt.Else?.Statements, origin, parsedOrigin, owner, returnTo, depth + 1);
						break;
					}

				case ZenUmlTry @try:
					{
						var sections = new List<string>();
						foreach (var branch in @try.Catches)
						{
							var parameters = ParametersLabel(branch.Condition);
							sections.Add(parameters.Length > 0 ? "catch(" + parameters + ")" : "catch");
						}

						if (@try.Finally is not null)
						{
							sections.Add("finally");
						}

						Statements.Add(Fragment(statement, "tcf", "", sections, comment, depth));
						Walk(@try.Statements, origin, parsedOrigin, owner, returnTo, depth + 1);
						foreach (var branch in @try.Catches)
						{
							Walk(branch.Statements, origin, parsedOrigin, owner, returnTo, depth + 1);
						}

						Walk(@try.Finally, origin, parsedOrigin, owner, returnTo, depth + 1);
						break;
					}

				case ZenUmlFragment fragment:
					{
						var kind = fragment.Kind switch
						{
							ZenUmlFragmentKind.Loop => "loop",
							ZenUmlFragmentKind.Opt => "opt",
							ZenUmlFragmentKind.Par => "par",
							ZenUmlFragmentKind.Critical => "critical",
							_ => "section",
						};
						var label = fragment.Kind == ZenUmlFragmentKind.Section ? "" : ConditionLabel(fragment.Condition);
						var sections = new List<string>();
						if (fragment.Kind == ZenUmlFragmentKind.Par && fragment.Statements is { Count: > 1 } inner)
						{
							for (var i = 1; i < inner.Count; i++)
							{
								sections.Add("");
							}
						}

						Statements.Add(Fragment(statement, kind, label, sections, comment, depth));
						Walk(fragment.Statements, origin, parsedOrigin, owner, returnTo, depth + 1);
						break;
					}

				case ZenUmlRef @ref:
					Statements.Add(Fragment(statement, "ref", ZenUmlText.Format("ref(" + @ref.Text + ")"), [], comment, depth));
					break;
			}
		}
	}

	private static ZenUmlDataStatement Fragment(ZenUmlStatement statement, string kind, string label, List<string> sections, string? comment, int depth) =>
		new(ZenUmlDrawnKind.Fragment, statement) { FragmentKind = kind, Label = label, Sections = sections, Comment = comment, Depth = depth };

	/// <summary><c>Owner()</c> of a creation: <c>assignee:Constructor</c>, the constructor, or <c>Missing Constructor</c>.</summary>
	internal static string CreationOwner(ZenUmlCreation creation)
	{
		if (creation.Constructor is not { Length: > 0 } constructor)
		{
			return MissingConstructor;
		}

		return creation.Assignment is { } assignment ? ZenUmlText.Format(assignment.Assignee) + ":" + constructor : constructor;
	}

	/// <summary><c>SignatureText</c> of a message: each signature formatted on its own, joined by <c>.</c>.</summary>
	internal static string SignatureLabel(string? signature)
	{
		if (signature is null)
		{
			return "";
		}

		var tokens = new PooledList<ZenUmlToken>(16);
		try
		{
			ZenUmlLexer.Lex(signature, ref tokens);
			var label = new System.Text.StringBuilder();
			var depth = 0;
			var start = -1;
			var end = 0;
			foreach (var token in tokens.AsSpan())
			{
				if (!token.IsVisible || token.Kind == ZenUmlTokenKind.EndOfFile)
				{
					continue;
				}

				if (depth == 0 && token.Kind == ZenUmlTokenKind.Dot && start >= 0)
				{
					label.Append(ZenUmlText.Format(signature.AsSpan(start, end - start))).Append('.');
					start = -1;
					continue;
				}

				if (start < 0)
				{
					start = token.Start;
				}

				end = token.End;
				depth += token.Kind == ZenUmlTokenKind.OpenParen ? 1 : token.Kind == ZenUmlTokenKind.CloseParen ? -1 : 0;
			}

			if (start >= 0)
			{
				label.Append(ZenUmlText.Format(signature.AsSpan(start, end - start)));
			}

			return ZenUmlText.Trim(label.ToString()).ToString();
		}
		finally
		{
			tokens.Dispose();
		}
	}

	/// <summary>
	/// <c>formatParameters</c>: each parameter at the top level, split at its commas, as <c>name=value</c> for a named
	/// parameter, <c>type name</c> for a declaration and formatted otherwise, joined by <c>,</c>.
	/// </summary>
	internal static string ParametersLabel(string? parameters)
	{
		if (string.IsNullOrEmpty(parameters))
		{
			return "";
		}

		var tokens = new PooledList<ZenUmlToken>(16);
		try
		{
			ZenUmlLexer.Lex(parameters, ref tokens);
			var visible = new List<ZenUmlToken>();
			foreach (var token in tokens.AsSpan())
			{
				if (token.IsVisible && token.Kind != ZenUmlTokenKind.EndOfFile)
				{
					visible.Add(token);
				}
			}

			var parts = new List<string>();
			var depth = 0;
			var first = 0;
			for (var i = 0; i <= visible.Count; i++)
			{
				if (i < visible.Count)
				{
					var kind = visible[i].Kind;
					depth += kind == ZenUmlTokenKind.OpenParen ? 1 : kind == ZenUmlTokenKind.CloseParen ? -1 : 0;
					if (kind != ZenUmlTokenKind.Comma || depth != 0)
					{
						continue;
					}
				}

				if (i > first)
				{
					parts.Add(Parameter(parameters, visible.GetRange(first, i - first)));
				}

				first = i + 1;
			}

			return string.Join(',', parts);
		}
		finally
		{
			tokens.Dispose();
		}
	}

	private static string Parameter(string text, List<ZenUmlToken> tokens)
	{
		string Text(ZenUmlToken token) => text.Substring(token.Start, token.Length);
		if (tokens.Count >= 2 && tokens[0].Kind is ZenUmlTokenKind.Id or ZenUmlTokenKind.DigitLeadingName && tokens[1].Kind == ZenUmlTokenKind.Assign)
		{
			var value = tokens.Count > 2 ? ZenUmlText.Format(text.AsSpan(tokens[2].Start, tokens[^1].End - tokens[2].Start)) : "";
			return Text(tokens[0]) + "=" + value;
		}

		if (tokens.Count == 2 && IsName(tokens[0].Kind) && tokens[1].Kind is ZenUmlTokenKind.Id or ZenUmlTokenKind.DigitLeadingName)
		{
			return Text(tokens[0]) + " " + Text(tokens[1]);
		}

		return ZenUmlText.Format(text.AsSpan(tokens[0].Start, tokens[^1].End - tokens[0].Start));
	}

	/// <summary>A condition as the renderer draws it, formatted, or <c>""</c>.</summary>
	internal static string ConditionLabel(string? condition) => condition is null ? "" : ZenUmlText.Format(condition);

	/// <summary>A divider's text without the <c>=</c> at either end.</summary>
	internal static string DividerLabel(string text)
	{
		var label = ZenUmlText.Trim(ZenUmlText.Format(text));
		var start = 0;
		while (start < label.Length && label[start] == '=')
		{
			start++;
		}

		var end = label.Length;
		while (end > start && label[end - 1] == '=')
		{
			end--;
		}

		return ZenUmlText.Trim(label[start..end]).ToString();
	}

	/// <summary>
	/// The text <c>Comment.ts</c> takes from a comment: the style brackets at the start of its last line go, and the
	/// rest is trimmed. <c>null</c> when that leaves nothing.
	/// </summary>
	internal static string? CommentText(string? raw)
	{
		if (raw is null)
		{
			return null;
		}

		var lines = ZenUmlText.Trim(raw).ToString().Split('\n');
		var last = lines[^1];
		var text = StripStyles(last);
		var joined = string.Join('\n', lines[..^1]) + "\n" + text;
		var trimmed = ZenUmlText.Trim(joined).ToString();
		return trimmed.Length > 0 ? trimmed : null;
	}

	/// <summary>
	/// <c>parseLine</c>: <c>&lt;…&gt;</c>, <c>(…)</c> and <c>[…]</c> at the start of the line are styles. The text starts
	/// at the first word after them, or is the whole line when it starts with a word. Its pattern finds each match
	/// anywhere after the last, so space and a bracket that does not close are passed over.
	/// </summary>
	private static string StripStyles(string line)
	{
		var at = 0;
		int? lastMatch = null;
		while (at < line.Length)
		{
			var c = line[at];
			var close = c switch { '<' => '>', '(' => ')', '[' => ']', _ => '\0' };
			if (close != '\0')
			{
				var end = line.IndexOf(close, at + 1);
				if (end < 0)
				{
					at++;
					continue;
				}

				lastMatch = end + 1;
				at = end + 1;
			}
			else if (c is '>' or ')' or ']' || PreambleParser.IsSpace(c))
			{
				at++;
			}
			else
			{
				if (lastMatch is not null)
				{
					lastMatch = at;
				}

				break;
			}
		}

		return lastMatch is { } start ? line[start..] : line;
	}

	/// <summary>The names of <c>ref(…)</c>, each as its token's text.</summary>
	internal static List<string> RefNames(string text)
	{
		var names = new List<string>();
		var tokens = new PooledList<ZenUmlToken>(8);
		try
		{
			ZenUmlLexer.Lex(text, ref tokens);
			foreach (var token in tokens.AsSpan())
			{
				if (IsName(token.Kind))
				{
					names.Add(text.Substring(token.Start, token.Length));
				}
			}
		}
		finally
		{
			tokens.Dispose();
		}

		return names;
	}

	private static ZenUmlToken NextVisible(ReadOnlySpan<ZenUmlToken> tokens, int from)
	{
		for (var i = from; i < tokens.Length; i++)
		{
			if (tokens[i].IsVisible)
			{
				return tokens[i];
			}
		}

		return default;
	}

	private static bool IsName(ZenUmlTokenKind kind) => kind is ZenUmlTokenKind.Id or ZenUmlTokenKind.DigitLeadingName or ZenUmlTokenKind.ClosedString or ZenUmlTokenKind.UnclosedString;
}
