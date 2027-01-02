// Upstream: @zenuml/core 3.50.1 src/svg/buildGeometry.ts, src/svg/buildStatementGeometry.ts,
// src/svg/buildFragmentGeometry.ts, src/svg/buildParticipantGeometry.ts, src/svg/walkStatements.ts,
// src/svg/computeReturnDebt.ts, src/svg/renderToSvg.ts, src/positioning/Coordinates.ts,
// src/positioning/david/DavidEisenstat.ts, src/positioning/VerticalCoordinates.ts, src/positioning/vertical/vm/*.ts,
// src/positioning/FrameBorder.ts and src/parser/FrameBuilder.ts
using SplashTheMusical.Config;
using SplashTheMusical.Layout.Dagre;
using SplashTheMusical.Rendering;
using SplashTheMusical.Text;

namespace SplashTheMusical.Diagrams.ZenUml;

/// <summary>
/// The layout of <c>renderToSvg</c> in @zenuml/core, which mermaid-zenuml 1.0.1 calls: <c>Coordinates</c> places the
/// participants left to right with <c>find_optimal</c>, <c>VerticalCoordinates</c> gives each statement its top and
/// height, and <c>buildGeometry</c> turns both into the participants, messages, occurrences, fragments and the rest.
/// </summary>
/// <remarks>
/// @zenuml/core walks its ANTLR parse tree. The port walks <see cref="ZenUmlDocument"/> with a <see cref="Scope"/>
/// that stands for what a statement's context finds above it: <c>Owner()</c> of the enclosing message or creation,
/// <c>Origin()</c>, which is that owner or the <c>@Starter</c>, and the <c>ReturnTo()</c> of a <c>return</c>. The
/// senders, receivers and labels are those of <see cref="ZenUmlData"/>.
/// </remarks>
internal sealed class ZenUmlLayoutStep
{
	private const string Starter = ZenUmlData.DefaultStarter;
	private const string FontFamily = "Helvetica, Verdana, serif";

	private const double FragmentPaddingX = 10;
	private const double FragmentMinWidth = 100;
	private const double Margin = 20;
	private const double ArrowHeadWidth = 10;
	private const double OccurrenceWidth = 15;
	private const double OccurrenceBarSideWidth = (OccurrenceWidth - 1) / 2;
	private const double MinParticipantWidth = 80;
	private const double ParticipantIconWidth = 40;
	private const double LifelineWidth = 1;
	private const double OccurrenceEmptyHeight = 24;
	private const double StatementMarginY = 16;
	private const double FragmentHeaderHeight = 25;
	private const double FragmentPaddingBottom = 10;

	private const double ParticipantTopSpace = 28;
	private const double ParticipantBoxPadding = 16;
	private const double ParticipantIconRowWidth = 28;
	internal const double ParticipantEmojiWidth = 20;
	internal const double ParticipantVisualHeight = 40;
	private const double ParticipantMaxWidth = 250;
	private const double ReturnVisualHeight = 16;
	private const double CommentFontAscent = 15;

	internal const double FrameHeaderHeight = 28;
	internal const double ContentPaddingTop = 6;
	internal const double FramePadding = 10;

	private readonly ZenUmlDocument _document;
	private readonly ZenUmlData _data;
	private readonly ITextMeasurer _measurer;
	private readonly Checkpoint _checkpoint;
	private readonly string? _starter;
	private readonly Dictionary<ZenUmlStatement, ZenUmlDataStatement> _drawn = new(ReferenceEqualityComparer.Instance);
	private readonly Dictionary<ZenUmlStatement, (double Top, double Height)> _coordinates = new(ReferenceEqualityComparer.Instance);
	private readonly Dictionary<string, double> _creationTops = new(StringComparer.Ordinal);
	private readonly List<ZenUmlDataParticipant> _ordered;
	private readonly Dictionary<string, int> _index = new(StringComparer.Ordinal);
	private readonly Dictionary<string, double> _widths = new(StringComparer.Ordinal);
	private readonly List<OwnableMessage> _messages = [];
	private readonly List<CssRule> _elementRules = [];
	private double[] _positions = [];

	private ZenUmlLayoutStep(ZenUmlDocument document, ITextMeasurer measurer, Checkpoint checkpoint)
	{
		_document = document;
		_measurer = measurer;
		_checkpoint = checkpoint;
		_data = ZenUmlData.From(document);
		_starter = _data.Starter;
		_ordered = _data.Participants;
		for (var i = 0; i < _ordered.Count; i++)
		{
			_index.TryAdd(_ordered[i].Name, i);
		}

		foreach (var statement in _data.Statements)
		{
			checkpoint.Check();
			_drawn.TryAdd(statement.Statement, statement);
		}
	}

	/// <summary>A message <c>MessageCollector</c> collects: <c>From()</c>, <c>Owner()</c> and <c>SignatureText()</c>.</summary>
	private sealed class OwnableMessage(string? from, string? to, string signature, bool creation)
	{
		public string? From { get; } = from;

		public string? To { get; } = to;

		public string Signature { get; } = signature;

		public bool Creation { get; } = creation;
	}

	/// <summary>What a statement's context finds above it.</summary>
	private readonly struct Scope(string? owner, string? returnTo, bool inOccurrence)
	{
		/// <summary><c>getOwnerFromAncestor</c>: the receiver of the nearest enclosing message or creation that has one.</summary>
		public string? Owner { get; } = owner;

		/// <summary><c>ReturnTo()</c> of a <c>return</c> in the block.</summary>
		public string? ReturnTo { get; } = returnTo;

		/// <summary>Whether a message or a creation encloses the block.</summary>
		public bool InOccurrence { get; } = inOccurrence;
	}

	/// <summary>A statement as <c>walkStatements</c> gives it.</summary>
	private sealed class StatementInfo
	{
		public required ZenUmlStatement Statement { get; init; }

		public required ZenUmlDataStatement Drawn { get; init; }

		public ZenUmlDrawnKind Kind => Drawn.Kind;

		public string From { get; init; } = "";

		public string To { get; init; } = "";

		public bool IsSelf { get; init; }

		public bool HasBlock { get; init; }

		public int SenderDepth { get; init; }

		public bool TargetHasOccurrence { get; init; }

		public int? TargetDepth { get; init; }

		public required string Number { get; init; }

		public int Depth { get; init; }

		public string? ParentBlockKind { get; init; }

		public bool SectionReset { get; set; }

		public Scope Scope { get; init; }
	}

	private sealed class Frame
	{
		public required string Left { get; init; }

		public required string Right { get; init; }

		public List<Frame> Children { get; } = [];
	}

	public static ZenUmlLayout Run(ZenUmlDocument document, DiagramRenderContext context)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(context);
		return new ZenUmlLayoutStep(document, context.TextMeasurer, context.Checkpoint).Layout(context.Config, context.TitleInFrame);
	}

	private Scope Root => new(null, _starter, false);

	private static string? Origin(Scope scope, string? starter) => scope.Owner ?? starter;

	private string? OriginOf(Scope scope) => Origin(scope, _starter);

	private ZenUmlLayout Layout(MermaidConfig config, bool titleInFrame)
	{
		CollectMessages(_document.Statements, Root, _messages);
		SolvePositions();
		var origin = _messages.Count == 0 ? Starter : _messages[0].From ?? Starter;
		var totalHeight = LayoutBlock(_document.Statements, origin, 56, Root, null);

		var infos = new List<StatementInfo>();
		WalkBlock(_document.Statements, Starter, new Dictionary<string, int>(StringComparer.Ordinal), "", 0, null, 0, Root, infos);

		var frameBorder = Border(FirstFrame(_document.Statements, Root));
		var participants = BuildParticipants();
		var built = BuildMessages(infos, participants);

		var maxOccurrenceBottom = 0.0;
		var maxOtherY = 0.0;
		foreach (var o in built.Occurrences)
		{
			maxOccurrenceBottom = Math.Max(maxOccurrenceBottom, o.Y + o.Height);
		}

		foreach (var m in built.Messages)
		{
			maxOtherY = Math.Max(maxOtherY, m.Y);
		}

		foreach (var s in built.SelfCalls)
		{
			maxOtherY = Math.Max(maxOtherY, s.Y + s.Height);
		}

		foreach (var c in built.Creations)
		{
			maxOtherY = Math.Max(maxOtherY, c.Message.Y + ParticipantVisualHeight);
		}

		foreach (var f in built.Fragments)
		{
			maxOtherY = Math.Max(maxOtherY, f.Y + f.Height);
		}

		foreach (var d in built.Dividers)
		{
			maxOtherY = Math.Max(maxOtherY, d.Y);
		}

		var diagramHeight = Math.Max(Math.Max(totalHeight + 28, maxOccurrenceBottom + 13), Math.Max(maxOtherY + 13, built.MaxReturnBottom));
		var lifelineBottom = diagramHeight + ParticipantVisualHeight - 28;
		var lifelines = new List<ZenUmlLifelineGeometry>(participants.Count);
		foreach (var p in participants)
		{
			lifelines.Add(new ZenUmlLifelineGeometry(p.Name, p.X, p.Y + p.Height, lifelineBottom));
		}

		var leftParticipant = _ordered.Count > 0 ? _ordered[0].Name : "";
		var rightParticipant = _ordered.Count > 0 ? _ordered[^1].Name : "";
		var participantWidth = Distance(leftParticipant, rightParticipant) + Half(leftParticipant) + Half(rightParticipant);
		var diagramWidth = Math.Max(participantWidth, FragmentMinWidth) + SelfMessageExtra(_messages, rightParticipant);

		const double LabelPad = 10;
		foreach (var m in built.Messages)
		{
			diagramWidth = Math.Max(diagramWidth, ((m.FromX + m.ToX) / 2) + (CanvasWidth(m.Label) / 2) + LabelPad);
		}

		foreach (var r in built.Returns)
		{
			diagramWidth = Math.Max(diagramWidth, ((r.FromX + r.ToX) / 2) + (CanvasWidth(r.Label) / 2) + LabelPad);
		}

		foreach (var c in built.Creations)
		{
			diagramWidth = Math.Max(diagramWidth, ((c.Message.FromX + c.Message.ToX) / 2) + (CanvasWidth(c.Message.Label) / 2) + LabelPad);
		}

		foreach (var f in built.Fragments)
		{
			f.X -= frameBorder.Left;
		}

		foreach (var c in built.Comments)
		{
			if (c.FragmentComment)
			{
				c.X -= frameBorder.Left;
			}
		}

		var nestDepths = new Dictionary<ZenUmlFragmentGeometry, int>(ReferenceEqualityComparer.Instance);
		foreach (var inner in built.Fragments)
		{
			var depth = 0;
			foreach (var outer in built.Fragments)
			{
				if (!ReferenceEquals(outer, inner) && outer.X <= inner.X && outer.Y <= inner.Y
					&& outer.X + outer.Width >= inner.X + inner.Width && outer.Y + outer.Height >= inner.Y + inner.Height)
				{
					depth++;
				}
			}

			nestDepths[inner] = depth;
			inner.X += depth * FragmentPaddingX;
		}

		var contentRightEdge = diagramWidth + frameBorder.Right;
		foreach (var f in built.Fragments)
		{
			var targetRight = contentRightEdge - (nestDepths[f] * FragmentPaddingX);
			var currentRight = f.X + f.Width;
			if (currentRight >= targetRight - 20 && currentRight < targetRight)
			{
				f.Width = targetRight - f.X;
			}
		}

		var groups = BuildGroups(participants, diagramHeight);

		var contentX = 1 + FramePadding + frameBorder.Left;
		var viewWidth = diagramWidth + contentX + FramePadding + frameBorder.Right + 1;

		// The header holds the title alone, so a frame that has the title leaves no header.
		var headerHeight = titleInFrame ? 0 : FrameHeaderHeight;
		var viewHeight = diagramHeight + (FramePadding * 2) + headerHeight - 1;
		var contentY = headerHeight + ContentPaddingTop;
		var useMaxWidth = config.Sequence.UseMaxWidth ?? true;
		var layout = new ZenUmlLayout(viewWidth, useMaxWidth ? null : viewHeight, new SvgViewBox(0, 0, viewWidth, viewHeight), _elementRules)
		{
			ContentX = contentX,
			ContentY = contentY,
			Title = titleInFrame ? null : _data.Title,
			HasHeader = !titleInFrame,
			Participants = participants,
			Lifelines = lifelines,
			Messages = built.Messages,
			SelfCalls = built.SelfCalls,
			Occurrences = built.Occurrences,
			Creations = built.Creations,
			Returns = built.Returns,
			Fragments = built.Fragments,
			Dividers = built.Dividers,
			Comments = built.Comments,
			Groups = groups,
			Sent = Order(infos),
		};
		layout.Boxes.AddRange(ZenUmlBoxes.Of(layout, _measurer));
		return layout;
	}

	/// <summary>The messages <paramref name="document"/> draws, in the order they happen, as <see cref="Order"/> gives them.</summary>
	internal static List<ZenUmlSent> Sent(ZenUmlDocument document, Checkpoint checkpoint) => Order(Walk(document, checkpoint));

	/// <summary>The statements <paramref name="document"/> draws, in the order they stand in it, and its messages as <see cref="Sent"/> gives them.</summary>
	internal static (List<ZenUmlNumbered> Statements, List<ZenUmlSent> Sent) Numbered(ZenUmlDocument document, Checkpoint checkpoint)
	{
		var infos = Walk(document, checkpoint);
		var statements = new List<ZenUmlNumbered>(infos.Count);
		foreach (var info in infos)
		{
			statements.Add(new ZenUmlNumbered(info.Statement, info.Number, info.From, info.To, info.Drawn.Label, info.Kind == ZenUmlDrawnKind.Fragment ? info.Drawn.FragmentKind : null));
		}

		return (statements, Order(infos));
	}

	private static List<StatementInfo> Walk(ZenUmlDocument document, Checkpoint checkpoint)
	{
		ArgumentNullException.ThrowIfNull(document);
		var step = new ZenUmlLayoutStep(document, new FontTableTextMeasurer(), checkpoint);
		var infos = new List<StatementInfo>();
		step.WalkBlock(document.Statements, Starter, new Dictionary<string, int>(StringComparer.Ordinal), "", 0, null, 0, step.Root, infos);
		return infos;
	}

	/// <summary>
	/// The messages of <paramref name="statements"/> in the order they happen, each by the number its geometry carries:
	/// each sync, async and creation message and each return, and after a sync message to another participant or a
	/// creation with an assignment, once its block ends, the return the assignment draws back to its sender, numbered
	/// as <see cref="BuildMessages"/> numbers it.
	/// </summary>
	private static List<ZenUmlSent> Order(List<StatementInfo> statements)
	{
		var children = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (var s in statements)
		{
			var lastDot = s.Number.LastIndexOf('.');
			var parent = lastDot >= 0 ? s.Number[..lastDot] : "";
			var ordinal = int.Parse(s.Number.AsSpan(lastDot + 1), System.Globalization.CultureInfo.InvariantCulture);
			children[parent] = Math.Max(children.GetValueOrDefault(parent), ordinal);
		}

		var sent = new List<ZenUmlSent>();
		var waiting = new Stack<(string Call, ZenUmlSent Return)>();
		foreach (var info in statements)
		{
			if (info.Kind is not (ZenUmlDrawnKind.Sync or ZenUmlDrawnKind.Async or ZenUmlDrawnKind.Creation or ZenUmlDrawnKind.Return))
			{
				continue;
			}

			while (waiting.Count > 0 && !info.Number.StartsWith(waiting.Peek().Call + ".", StringComparison.Ordinal))
			{
				sent.Add(waiting.Pop().Return);
			}

			var occurs = info.Kind is ZenUmlDrawnKind.Sync or ZenUmlDrawnKind.Creation;
			sent.Add(new ZenUmlSent(info.Number, info.From, info.To, info.Drawn.Label, occurs));
			if (occurs && info.Drawn.AssignmentReturn is { } assignee && (info.Kind == ZenUmlDrawnKind.Creation || !info.IsSelf))
			{
				var number = info.Number + "." + (children.GetValueOrDefault(info.Number) + 1).ToString(System.Globalization.CultureInfo.InvariantCulture);
				waiting.Push((info.Number, new ZenUmlSent(number, info.To, info.From, assignee, false)));
			}
		}

		while (waiting.Count > 0)
		{
			sent.Add(waiting.Pop().Return);
		}

		return sent;
	}

	// Text measurement.

	/// <summary><c>WidthProviderOnCanvas</c>: the trimmed text in 16px, rounded, whatever its kind.</summary>
	private double CanvasWidth(string text) => JsRound(_measurer.Measure(ZenUmlText.Trim(text), new FontSpec(FontFamily, 16)).Width);

	/// <summary><c>measureTextWithFont</c>: the trimmed text at the size, not rounded.</summary>
	private double FontWidth(string text, double size)
	{
		var measured = ZenUmlText.Trim(text);
		return measured.IsEmpty ? 0 : _measurer.Measure(measured, new FontSpec(FontFamily, size)).Width;
	}

	private static double JsRound(double value) => Math.Floor(value + 0.5);

	// Coordinates.

	private ZenUmlDataParticipant? Participant(string? name) =>
		name is not null && _index.TryGetValue(name, out var i) ? _ordered[i] : null;

	private double ParticipantWidth(ZenUmlDataParticipant participant)
	{
		if (_widths.TryGetValue(participant.Name, out var cached))
		{
			return cached;
		}

		var iconWidth = participant.Type is not null ? ParticipantIconWidth : 0;
		var emojiWidth = string.IsNullOrEmpty(participant.Emoji) ? 0 : 24;
		var labelWidth = CanvasWidth(participant.DisplayName);
		var width = Math.Max(labelWidth + iconWidth + emojiWidth, MinParticipantWidth) + Margin;
		_widths[participant.Name] = width;
		return width;
	}

	private double Half(string? name) => Participant(name) is { } p ? ParticipantWidth(p) / 2 : 0;

	private double Position(string? name)
	{
		if (string.IsNullOrEmpty(name) || !_index.TryGetValue(name, out var i))
		{
			return 0;
		}

		return Half(_ordered[0].Name) + _positions[i];
	}

	private double Distance(string left, string right) => Position(right) - Position(left);

	/// <summary><c>getWidth</c>: the right edge of the last participant, and at least 200.</summary>
	private double CoordinatesWidth() =>
		_ordered.Count == 0 ? 200 : Math.Max(Position(_ordered[^1].Name) + Half(_ordered[^1].Name), 200);

	private double MessageWidth(OwnableMessage message)
	{
		var width = CanvasWidth(message.Signature);
		return message.Creation ? width + Half(message.To) : width;
	}

	/// <summary><c>withParticipantGaps</c> and <c>withMessageGaps</c>, then <c>find_optimal</c>.</summary>
	private void SolvePositions()
	{
		var n = _ordered.Count;
		var matrix = new double[n, n];
		for (var j = 1; j < n; j++)
		{
			matrix[j - 1, j] = Half(_ordered[j - 1].Name) + Half(_ordered[j].Name);
		}

		foreach (var message in _messages)
		{
			_checkpoint.Check();
			var from = message.From ?? Starter;
			if (message.To is null || !_index.TryGetValue(from, out var indexFrom) || !_index.TryGetValue(message.To, out var indexTo))
			{
				continue;
			}

			var left = Math.Min(indexFrom, indexTo);
			var right = Math.Max(indexFrom, indexTo);
			matrix[left, right] = Math.Max(MessageWidth(message) + ArrowHeadWidth + OccurrenceWidth, matrix[left, right]);
		}

		_positions = FindOptimal(matrix, n);
	}

	/// <summary>
	/// <c>find_optimal</c> of <c>DavidEisenstat.ts</c>: the longest path over the gaps between neighbours, where each
	/// gap that is not on a critical path grows at the same speed until another path becomes critical.
	/// </summary>
	internal static double[] FindOptimal(double[,] matrix, int n)
	{
		// Number.EPSILON's square root.
		var epsilon = Math.Sqrt(2.220446049250313e-16);
		var edges = new List<(int From, double Length)>[n];
		for (var j = 0; j < n; j++)
		{
			edges[j] = [];
			for (var i = 0; i < j; i++)
			{
				if (matrix[i, j] > 0)
				{
					edges[j].Add((i, matrix[i, j]));
				}
			}
		}

		var gapPosition = new double[Math.Max(n - 1, 0)];
		var gapVelocity = new double[Math.Max(n - 1, 0)];
		Array.Fill(gapVelocity, 1);
		var argument = new int[n];
		var position = new double[n];
		var velocity = new double[n];
		for (var iteration = 0; ; iteration++)
		{
			var delta = double.PositiveInfinity;
			bool LessThan(double xp, double xv, double yp, double yv)
			{
				var d = xp - yp;
				var lessThan = d < -epsilon || (Math.Abs(d) <= epsilon && xv < yv);
				if (lessThan)
				{
					(xp, xv, yp, yv) = (yp, yv, xp, xv);
				}

				if (xv < yv)
				{
					delta = Math.Min(delta, (xp - yp) / (yv - xv));
				}

				return lessThan;
			}

			double maxP = 0, maxV = 0;
			for (var j = 0; j < n; j++)
			{
				var arg = -1;
				if (j > 0)
				{
					maxP += gapPosition[j - 1];
					maxV += gapVelocity[j - 1];
				}

				foreach (var (from, length) in edges[j])
				{
					var xp = position[from] + length;
					var xv = velocity[from];
					if (LessThan(maxP, maxV, xp, xv))
					{
						arg = from;
						maxP = xp;
						maxV = xv;
					}
				}

				argument[j] = arg;
				position[j] = maxP;
				velocity[j] = maxV;
			}

			if (double.IsPositiveInfinity(delta) || iteration > (4 * n * n) + 100)
			{
				return position;
			}

			if (velocity[n - 1] > 0)
			{
				var k = n - 1;
				while (k > 0)
				{
					if (argument[k] >= 0)
					{
						k = argument[k];
					}
					else
					{
						k--;
						gapVelocity[k] = 0;
					}
				}
			}
			else
			{
				for (var i = 0; i < gapPosition.Length; i++)
				{
					gapPosition[i] += gapVelocity[i] * delta;
				}
			}
		}
	}

	/// <summary>The extra width a self message gives a frame: <c>extraWidthDueToSelfMessage</c> of <c>TotalWidth</c>.</summary>
	private double SelfMessageExtra(List<OwnableMessage> messages, string rightParticipant)
	{
		var extra = 0.0;
		foreach (var m in messages)
		{
			_checkpoint.Check();
			if (m.From == m.To)
			{
				extra = Math.Max(extra, MessageWidth(m) - Distance(m.From ?? Starter, rightParticipant) - Half(rightParticipant));
			}
		}

		return extra;
	}

	// The parse tree walks.

	internal static List<List<ZenUmlStatement>?> Blocks(ZenUmlStatement statement)
	{
		var blocks = new List<List<ZenUmlStatement>?>();
		switch (statement)
		{
			case ZenUmlMessage m:
				blocks.Add(m.Statements);
				break;
			case ZenUmlCreation c:
				blocks.Add(c.Statements);
				break;
			case ZenUmlAlt alt:
				blocks.Add(alt.Statements);
				foreach (var branch in alt.ElseIfs)
				{
					blocks.Add(branch.Statements);
				}

				blocks.Add(alt.Else?.Statements);
				break;
			case ZenUmlTry tcf:
				blocks.Add(tcf.Statements);
				foreach (var branch in tcf.Catches)
				{
					blocks.Add(branch.Statements);
				}

				blocks.Add(tcf.Finally);
				break;
			case ZenUmlFragment f:
				blocks.Add(f.Statements);
				break;
		}

		return blocks;
	}

	/// <summary>The scope of the statements in a statement's blocks.</summary>
	private Scope Inner(ZenUmlStatement statement, Scope scope) =>
		statement switch
		{
			ZenUmlMessage m => new Scope(m.To ?? scope.Owner, m.From ?? OriginOf(scope), true),
			ZenUmlCreation c => new Scope(ZenUmlData.CreationOwner(c), OriginOf(scope), true),
			_ => scope,
		};

	private static bool IsFragment(ZenUmlStatement statement) => statement is ZenUmlAlt or ZenUmlTry or ZenUmlFragment or ZenUmlRef;

	/// <summary><c>MessageCollector</c>: every message, creation and return, in the order the tree walk enters them.</summary>
	private void CollectMessages(List<ZenUmlStatement>? statements, Scope scope, List<OwnableMessage> into)
	{
		foreach (var statement in statements ?? [])
		{
			_checkpoint.Check();
			CollectMessages(statement, scope, into);
		}
	}

	private void CollectMessages(ZenUmlStatement statement, Scope scope, List<OwnableMessage> into)
	{
		var origin = OriginOf(scope);
		switch (statement)
		{
			case ZenUmlMessage m:
				{
					var from = m.From ?? origin;
					var owner = m.To ?? scope.Owner;
					var signature = ZenUmlData.SignatureLabel(m.Signature);
					if (from == owner && m.Assignment is { } assignment)
					{
						signature = assignment.Type + assignment.Assignee + "= = " + signature;
					}

					into.Add(new OwnableMessage(from, owner, signature, false));
					break;
				}

			case ZenUmlAsyncMessage a:
				into.Add(new OwnableMessage(a.From ?? origin, a.To ?? scope.Owner, ZenUmlText.Format(a.Content ?? ""), false));
				break;
			case ZenUmlCreation c:
				{
					var owner = ZenUmlData.CreationOwner(c);
					var parameters = ZenUmlData.ParametersLabel(c.Parameters);
					var signature = "«" + (parameters.Length > 0 ? parameters : "create") + "»";
					if (origin == owner && c.Assignment is { } assignment)
					{
						signature = assignment.Type + assignment.Assignee + "= = " + signature;
					}

					into.Add(new OwnableMessage(origin, owner, signature, true));
					break;
				}

			case ZenUmlReturn r:
				into.Add(new OwnableMessage(origin, scope.ReturnTo ?? scope.Owner, ZenUmlText.Format(r.Expression ?? ""), false));
				break;
			case ZenUmlReturnMessage r:
				into.Add(new OwnableMessage(r.From, r.To ?? scope.Owner, ZenUmlText.Format(r.Content ?? ""), false));
				break;
		}

		var inner = Inner(statement, scope);
		foreach (var block in Blocks(statement))
		{
			CollectMessages(block, inner, into);
		}
	}

	/// <summary>
	/// <c>getLocalParticipantNames</c> of a statement's context: its <c>Origin()</c>, or <c>_STARTER_</c>, then the
	/// participants <c>ToCollector</c> finds in it, which does not look into conditions and parameters.
	/// </summary>
	private HashSet<string> LocalNames(ZenUmlStatement statement, Scope scope)
	{
		var names = new HashSet<string>(StringComparer.Ordinal) { OriginOf(scope) ?? Starter };
		CollectNames(statement, scope, names);
		return names;
	}

	private void CollectNames(ZenUmlStatement statement, Scope scope, HashSet<string> names)
	{
		void Add(string? name)
		{
			if (!string.IsNullOrEmpty(name))
			{
				names.Add(name);
			}
		}

		switch (statement)
		{
			case ZenUmlMessage m:
				Add(m.From);
				Add(m.To);
				break;
			case ZenUmlAsyncMessage a:
				Add(a.From);
				Add(a.To);
				break;
			case ZenUmlCreation c:
				Add(ZenUmlData.CreationOwner(c));
				break;
			case ZenUmlReturn r:
				Add(OriginOf(scope));
				Add(scope.ReturnTo);
				foreach (var name in ZenUmlData.ExpressionParticipants(r.Expression))
				{
					Add(name);
				}

				break;
			case ZenUmlReturnMessage r:
				Add(r.From);
				Add(r.To ?? scope.ReturnTo);
				Add(r.To);
				break;
			case ZenUmlRef @ref:
				var refNames = ZenUmlData.RefNames(@ref.Text);
				for (var i = 1; i < refNames.Count; i++)
				{
					Add(refNames[i]);
				}

				break;
		}

		var inner = Inner(statement, scope);
		foreach (var block in Blocks(statement))
		{
			foreach (var child in block ?? [])
			{
				CollectNames(child, inner, names);
			}
		}
	}

	/// <summary><c>findLeftParticipant</c>: the first ordered participant among the local ones.</summary>
	private string FindLeftParticipant(ZenUmlStatement statement, Scope scope)
	{
		var local = LocalNames(statement, scope);
		foreach (var p in _ordered)
		{
			if (local.Contains(p.Name))
			{
				return p.Name;
			}
		}

		return OriginOf(scope) ?? Starter;
	}

	private (string Left, string Right) LeftRight(HashSet<string> local)
	{
		var left = "";
		var right = "";
		foreach (var p in _ordered)
		{
			if (local.Contains(p.Name))
			{
				if (left.Length == 0)
				{
					left = p.Name;
				}

				right = p.Name;
			}
		}

		return (left, right);
	}

	// FrameBuilder and FrameBorder.

	/// <summary>
	/// <c>FrameBuilder.getFrame</c> of a context: the first fragment the walk enters, with the fragments inside it as
	/// its children. A later fragment beside the first has no parent on the stack, so it is in no frame.
	/// </summary>
	private Frame? FirstFrame(List<ZenUmlStatement>? statements, Scope scope)
	{
		foreach (var statement in statements ?? [])
		{
			_checkpoint.Check();
			if (IsFragment(statement))
			{
				return FrameOf(statement, scope);
			}

			var inner = Inner(statement, scope);
			foreach (var block in Blocks(statement))
			{
				if (FirstFrame(block, inner) is { } frame)
				{
					return frame;
				}
			}
		}

		return null;
	}

	private Frame FrameOf(ZenUmlStatement fragment, Scope scope)
	{
		var (left, right) = LeftRight(LocalNames(fragment, scope));
		var frame = new Frame { Left = left, Right = right };
		foreach (var block in Blocks(fragment))
		{
			ChildFrames(block, Inner(fragment, scope), frame.Children);
		}

		return frame;
	}

	private void ChildFrames(List<ZenUmlStatement>? statements, Scope scope, List<Frame> into)
	{
		foreach (var statement in statements ?? [])
		{
			_checkpoint.Check();
			if (IsFragment(statement))
			{
				into.Add(FrameOf(statement, scope));
				continue;
			}

			var inner = Inner(statement, scope);
			foreach (var block in Blocks(statement))
			{
				ChildFrames(block, inner, into);
			}
		}
	}

	private static (double Left, double Right) Border(Frame? frame)
	{
		if (frame is null)
		{
			return (0, 0);
		}

		static int LongestPath(Frame frame, bool left)
		{
			var max = 0;
			foreach (var child in frame.Children)
			{
				if ((left && child.Left != frame.Left) || (!left && child.Right != frame.Right))
				{
					continue;
				}

				max = Math.Max(max, LongestPath(child, left));
			}

			return frame.Children.Count == 0 ? 1 : max + 1;
		}

		return (FragmentPaddingX * LongestPath(frame, true), FragmentPaddingX * LongestPath(frame, false));
	}

	// VerticalCoordinates.

	private double CommentHeight(ZenUmlStatement statement) =>
		statement.Comment is { } raw && ZenUmlData.CommentText(raw) is not null
			? ZenUmlText.Trim(raw).ToString().Split('\n').Length * 20
			: 0;

	/// <summary><c>BlockVM.layout</c>: each statement 16px below the last.</summary>
	private double LayoutBlock(List<ZenUmlStatement>? statements, string origin, double startTop, Scope scope, string? parentKind)
	{
		if (statements is not { Count: > 0 })
		{
			return startTop;
		}

		var cursor = startTop + StatementMarginY;
		for (var i = 0; i < statements.Count; i++)
		{
			if (parentKind == "par" && i != 0)
			{
				cursor += 1;
			}

			var statement = statements[i];
			var height = Measure(statement, cursor, origin, scope, statements);
			_coordinates[statement] = (cursor, height);
			cursor += height + StatementMarginY;
		}

		return cursor;
	}

	/// <summary>The <c>measure</c> of the statement's VM: its height when it starts at <paramref name="top"/>.</summary>
	private double Measure(ZenUmlStatement statement, double top, string origin, Scope scope, List<ZenUmlStatement> block)
	{
		var comment = CommentHeight(statement);
		var originOf = OriginOf(scope);
		switch (statement)
		{
			case ZenUmlCreation c:
				{
					var participant = ZenUmlData.CreationOwner(c);
					_creationTops[participant] = top + comment - 8;
					var cursor = top + comment + 40;
					if (c.Statements is { Count: > 0 })
					{
						cursor = LayoutBlock(c.Statements, FindLeftParticipant(c, scope), cursor, Inner(c, scope), "creation") + 2;
					}
					else
					{
						cursor += 22;
					}

					if (c.Assignment is not null)
					{
						cursor += 12;
					}

					return cursor - top;
				}

			case ZenUmlMessage m:
				{
					var source = m.From ?? originOf ?? Starter;
					var target = m.To ?? scope.Owner ?? Starter;
					var isSelf = source == target;
					var cursor = top + comment + (isSelf ? 30 : 16);
					if (m.Statements is { Count: > 0 })
					{
						cursor = LayoutBlock(m.Statements, FindLeftParticipant(m, scope), cursor, Inner(m, scope), "sync") + 2;
					}
					else
					{
						cursor += 22;
					}

					if (m.Assignment is not null && !isSelf)
					{
						cursor += 12;
					}

					return cursor - top;
				}

			case ZenUmlAsyncMessage { Reply: false } a:
				{
					var source = a.From ?? originOf ?? origin;
					var target = a.To ?? scope.Owner ?? source;
					return comment + (source == target ? 44 : 16);
				}

			case ZenUmlAsyncMessage or ZenUmlReturn or ZenUmlReturnMessage:
				{
					var (source, target) = ReturnEnds(statement, scope);
					var cursor = top + comment;
					if (source == target)
					{
						cursor += 20;
					}
					else if (!ReferenceEquals(block[^1], statement) || !scope.InOccurrence)
					{
						cursor += 16;
					}

					return cursor - top;
				}

			case ZenUmlDivider:
				return 40;
			case ZenUmlFragment f:
				{
					var cursor = top + 1 + FragmentHeaderHeight + comment;
					if (f.Kind != ZenUmlFragmentKind.Section && f.Condition is not null)
					{
						cursor += 20;
					}

					if (f.Statements is { Count: > 0 })
					{
						cursor = LayoutBlock(f.Statements, FindLeftParticipant(f, scope), cursor, scope, f.Kind == ZenUmlFragmentKind.Par ? "par" : null);
					}

					return cursor + FragmentPaddingBottom + 1 - top;
				}

			case ZenUmlAlt alt:
				{
					var left = FindLeftParticipant(alt, scope);
					var cursor = top + 1 + FragmentHeaderHeight + comment + 20;
					cursor = LayoutBlock(alt.Statements, left, cursor, scope, null);
					foreach (var branch in alt.ElseIfs)
					{
						cursor = LayoutBlock(branch.Statements, left, cursor + 29, scope, null);
					}

					if (alt.Else?.Statements is { Count: > 0 } otherwise)
					{
						cursor = LayoutBlock(otherwise, left, cursor + 29, scope, null);
					}

					return cursor + FragmentPaddingBottom + 1 - top;
				}

			case ZenUmlTry tcf:
				{
					var left = FindLeftParticipant(tcf, scope);
					var cursor = top + 1 + FragmentHeaderHeight + comment;
					cursor = LayoutBlock(tcf.Statements, left, cursor, scope, null);
					foreach (var branch in tcf.Catches)
					{
						cursor = LayoutBlock(branch.Statements, left, cursor + 29, scope, null);
					}

					if (tcf.Finally is { Count: > 0 } finallyBlock)
					{
						cursor = LayoutBlock(finallyBlock, left, cursor + 29, scope, null);
					}

					return cursor + FragmentPaddingBottom + 1 - top;
				}

			case ZenUmlRef:
				return comment + FragmentHeaderHeight + FragmentPaddingBottom;
			default:
				return 0;
		}
	}

	/// <summary>The sender and receiver <c>ReturnStatementVM</c> reads of a return.</summary>
	private (string Source, string Target) ReturnEnds(ZenUmlStatement statement, Scope scope) =>
		statement switch
		{
			ZenUmlAsyncMessage a => (a.From ?? OriginOf(scope) ?? Starter, a.To ?? scope.ReturnTo ?? Starter),
			ZenUmlReturnMessage r => (r.From, r.To ?? scope.ReturnTo ?? Starter),
			_ => (OriginOf(scope) ?? Starter, scope.ReturnTo ?? Starter),
		};

	// walkStatements.

	private void WalkBlock(
		List<ZenUmlStatement>? statements,
		string currentOrigin,
		Dictionary<string, int> occurrences,
		string parentNumber,
		int depth,
		string? parentBlockKind,
		int indexOffset,
		Scope scope,
		List<StatementInfo> into)
	{
		var index = 0;
		foreach (var statement in statements ?? [])
		{
			_checkpoint.Check();
			index++;
			var ordinal = (indexOffset + index).ToString(System.Globalization.CultureInfo.InvariantCulture);
			var number = parentNumber.Length > 0 ? parentNumber + "." + ordinal : ordinal;
			if (!_drawn.TryGetValue(statement, out var drawn))
			{
				continue;
			}

			int DepthOf(string name) => occurrences.GetValueOrDefault(name);
			switch (drawn.Kind)
			{
				case ZenUmlDrawnKind.Sync:
					{
						var block = ((ZenUmlMessage)statement).Statements;
						var hasBlock = block is { Count: > 0 };
						into.Add(new StatementInfo
						{
							Statement = statement,
							Drawn = drawn,
							From = drawn.From,
							To = drawn.To,
							IsSelf = drawn.From == drawn.To,
							HasBlock = hasBlock,
							SenderDepth = DepthOf(drawn.From),
							TargetHasOccurrence = occurrences.ContainsKey(drawn.To),
							TargetDepth = DepthOf(drawn.To),
							Number = number,
							Depth = depth,
							ParentBlockKind = parentBlockKind,
							Scope = scope,
						});
						if (hasBlock)
						{
							var inner = new Dictionary<string, int>(occurrences, StringComparer.Ordinal);
							inner[drawn.To] = inner.GetValueOrDefault(drawn.To) + 1;
							WalkBlock(block, drawn.To, inner, number, depth + 1, "sync", 0, Inner(statement, scope), into);
						}

						break;
					}

				case ZenUmlDrawnKind.Async:
					into.Add(new StatementInfo
					{
						Statement = statement,
						Drawn = drawn,
						From = drawn.From,
						To = drawn.To,
						IsSelf = drawn.From == drawn.To,
						SenderDepth = DepthOf(drawn.From),
						TargetHasOccurrence = occurrences.ContainsKey(drawn.To),
						Number = number,
						Depth = depth,
						Scope = scope,
					});
					break;
				case ZenUmlDrawnKind.Creation:
					{
						var block = ((ZenUmlCreation)statement).Statements;
						var hasBlock = block is { Count: > 0 };
						into.Add(new StatementInfo
						{
							Statement = statement,
							Drawn = drawn,
							From = drawn.From,
							To = drawn.To,
							HasBlock = hasBlock,
							SenderDepth = DepthOf(drawn.From),
							TargetHasOccurrence = occurrences.ContainsKey(drawn.To),
							Number = number,
							Depth = depth,
							ParentBlockKind = parentBlockKind,
							Scope = scope,
						});
						if (hasBlock)
						{
							var inner = new Dictionary<string, int>(occurrences, StringComparer.Ordinal);
							inner[drawn.To] = inner.GetValueOrDefault(drawn.To) + 1;
							WalkBlock(block, drawn.To.Length > 0 ? drawn.To : currentOrigin, inner, number, depth + 1, "creation", 0, Inner(statement, scope), into);
						}

						break;
					}

				case ZenUmlDrawnKind.Return:
					into.Add(new StatementInfo
					{
						Statement = statement,
						Drawn = drawn,
						From = drawn.From,
						To = drawn.To,
						IsSelf = drawn.From == drawn.To,
						SenderDepth = DepthOf(drawn.From),
						TargetDepth = DepthOf(drawn.To),
						Number = number,
						Depth = depth,
						ParentBlockKind = parentBlockKind,
						Scope = scope,
					});
					break;
				case ZenUmlDrawnKind.Divider:
					into.Add(new StatementInfo { Statement = statement, Drawn = drawn, Number = number, Depth = depth, Scope = scope });
					break;
				case ZenUmlDrawnKind.Fragment:
					into.Add(new StatementInfo
					{
						Statement = statement,
						Drawn = drawn,
						From = currentOrigin,
						SenderDepth = DepthOf(currentOrigin),
						Number = number,
						Depth = depth,
						Scope = scope,
					});
					WalkFragment(statement, currentOrigin, occurrences, number, depth, scope, into);
					break;
			}
		}
	}

	private void WalkFragment(ZenUmlStatement statement, string origin, Dictionary<string, int> occurrences, string number, int depth, Scope scope, List<StatementInfo> into)
	{
		var offset = 0;
		var first = true;
		foreach (var block in Blocks(statement))
		{
			if (block is { Count: > 0 })
			{
				var start = into.Count;
				WalkBlock(block, origin, occurrences, number, depth + 1, null, offset, scope, into);
				if (!first && into.Count > start)
				{
					into[start].SectionReset = true;
				}

				offset += block.Count;
			}

			first = false;
		}
	}

	// computeReturnDebt.

	private sealed class ReturnDebt
	{
		public Dictionary<StatementInfo, double> Adjust { get; } = new(ReferenceEqualityComparer.Instance);

		public Dictionary<StatementInfo, double> Inner { get; } = new(ReferenceEqualityComparer.Instance);
	}

	/// <summary>
	/// <c>computeReturnDebt</c>: how far each statement moves down for the returns before it that
	/// <c>ReturnStatementVM</c> gives no height, and how much taller each occurrence grows for the ones inside it.
	/// </summary>
	private ReturnDebt ComputeReturnDebt(List<StatementInfo> statements)
	{
		var result = new ReturnDebt();
		var debt = new List<double> { 0 };
		var directDebt = new List<double> { 0 };
		var owners = new List<StatementInfo?> { null };
		var ownerKinds = new List<ZenUmlDrawnKind?> { null };
		var hasNonReturn = new List<bool> { false };
		var hasAssignment = new List<bool> { false };

		// A JavaScript array that the block owner's push leaves behind the others, so it is read with holes as 0.
		var shift = new List<double?> { 0 };
		double Shift(int d) => d < shift.Count ? shift[d] ?? 0 : 0;
		void SetShift(int d, double value)
		{
			while (shift.Count <= d)
			{
				shift.Add(null);
			}

			shift[d] = value;
		}

		static void Pop<T>(List<T> list)
		{
			if (list.Count > 0)
			{
				list.RemoveAt(list.Count - 1);
			}
		}

		var maxDepth = 0;
		void Close(bool popShift)
		{
			var closed = debt[maxDepth];
			var owner = owners[maxDepth];
			var ownerKind = ownerKinds[maxDepth];
			var direct = directDebt[maxDepth];
			var occurrenceInner = closed - direct + Math.Max(direct - ReturnVisualHeight, 0);
			if (owner is not null && occurrenceInner > 0)
			{
				result.Inner[owner] = occurrenceInner;
			}

			var assigned = hasAssignment[maxDepth];
			Pop(debt);
			Pop(directDebt);
			Pop(owners);
			Pop(ownerKinds);
			Pop(hasNonReturn);
			Pop(hasAssignment);
			if (popShift)
			{
				Pop(shift);
			}

			maxDepth--;
			if (owner is not null && ownerKind.HasValue && ownerKind.Value == ZenUmlDrawnKind.Sync)
			{
				debt[maxDepth] += occurrenceInner + (assigned ? 4 : 0);
			}
		}

		foreach (var info in statements)
		{
			var depth = info.Depth;
			while (maxDepth > depth)
			{
				Close(true);
			}

			while (maxDepth < depth)
			{
				maxDepth++;
				debt.Add(0);
				directDebt.Add(0);
				owners.Add(null);
				ownerKinds.Add(null);
				hasNonReturn.Add(false);
				hasAssignment.Add(false);
				shift.Add(0);
			}

			if (info.SectionReset && depth < debt.Count)
			{
				debt[depth] = 0;
				directDebt[depth] = 0;
			}

			var total = 0.0;
			for (var d = 0; d <= depth; d++)
			{
				total += (d < debt.Count ? debt[d] : 0) + Shift(d);
			}

			result.Adjust[info] = total;
			if (info.Kind == ZenUmlDrawnKind.Return && !info.IsSelf)
			{
				if (!(_coordinates.TryGetValue(info.Statement, out var coordinate) && coordinate.Height > 0))
				{
					var isFirst = directDebt[depth] == 0;
					debt[depth] += ReturnVisualHeight;
					directDebt[depth] += ReturnVisualHeight;
					if (isFirst && total != 0 && info.ParentBlockKind == "sync")
					{
						SetShift(depth, Shift(depth) + 1);
					}
				}
			}
			else if (info.Kind != ZenUmlDrawnKind.Return && depth < hasNonReturn.Count)
			{
				hasNonReturn[depth] = true;
			}

			if (info.Kind is ZenUmlDrawnKind.Sync or ZenUmlDrawnKind.Creation && info.HasBlock)
			{
				var assigned = info.Statement is ZenUmlMessage { Assignment: not null } && !info.IsSelf;
				if (depth + 1 > maxDepth)
				{
					maxDepth = depth + 1;
					debt.Add(0);
					directDebt.Add(0);
					owners.Add(info);
					ownerKinds.Add(info.Kind);
					hasNonReturn.Add(false);
					hasAssignment.Add(assigned);
				}
				else
				{
					owners[depth + 1] = info;
					ownerKinds[depth + 1] = info.Kind;
					debt[depth + 1] = 0;
					directDebt[depth + 1] = 0;
					hasNonReturn[depth + 1] = false;
					hasAssignment[depth + 1] = assigned;
				}
			}
		}

		while (maxDepth > 0)
		{
			Close(false);
		}

		return result;
	}

	// buildParticipants and buildGroups.

	private List<ZenUmlParticipantGeometry> BuildParticipants()
	{
		var result = new List<ZenUmlParticipantGeometry>(_ordered.Count);
		foreach (var m in _ordered)
		{
			_checkpoint.Check();
			var isStarter = m.Name == Starter;
			double width;
			double? textWidth = null;
			double? stereotypeWidth = null;
			if (!isStarter)
			{
				textWidth = FontWidth(m.DisplayName, 16);
				var iconWidth = m.Type is not null ? ParticipantIconRowWidth : 0;
				var emojiWidth = string.IsNullOrEmpty(m.Emoji) ? 0 : ParticipantEmojiWidth;
				if (!string.IsNullOrEmpty(m.Stereotype))
				{
					stereotypeWidth = FontWidth("«" + m.Stereotype + "»", 16);
				}

				var stereotypeBox = stereotypeWidth is { } s ? s + 8 : 0;
				width = Math.Min(Math.Max(Math.Max(textWidth.Value + ParticipantBoxPadding + iconWidth + emojiWidth, stereotypeBox), MinParticipantWidth), ParticipantMaxWidth);
			}
			else
			{
				width = Math.Min(Math.Min((Half(m.Name) * 2) - Margin, ParticipantMaxWidth), 80);
			}

			var y = _creationTops.TryGetValue(m.Name, out var creationTop) ? Math.Max(ParticipantTopSpace, creationTop + 8) : ParticipantTopSpace;
			string? colorClass = null;
			if (!string.IsNullOrEmpty(m.Color)
				&& CssDeclaration.FromTheme("fill", m.Color.StartsWith('#') ? m.Color : "#" + m.Color) is { } fill)
			{
				colorClass = "stm-style-" + _elementRules.Count.ToString(System.Globalization.CultureInfo.InvariantCulture);
				_elementRules.Add(new CssStyleRule(CssSelector.Parse("." + colorClass), fill));
			}

			result.Add(new ZenUmlParticipantGeometry
			{
				Name = m.Name,
				Label = m.DisplayName,
				X = Position(m.Name),
				Y = y,
				Width = width,
				Height = ParticipantVisualHeight,
				IsStarter = isStarter,
				LabelWidth = textWidth,
				Type = m.Type,
				Stereotype = string.IsNullOrEmpty(m.Stereotype) ? null : m.Stereotype,
				StereotypeWidth = stereotypeWidth,
				Color = m.Color,
				ColorClass = colorClass,
				Emoji = string.IsNullOrEmpty(m.Emoji) ? null : m.Emoji,
				GroupId = m.GroupId,
			});
		}

		return result;
	}

	private static List<ZenUmlGroupGeometry> BuildGroups(List<ZenUmlParticipantGeometry> participants, double diagramHeight)
	{
		const double OutlineMargin = -2;
		var groups = new List<ZenUmlGroupGeometry>();
		var order = new List<string>();
		var members = new Dictionary<string, List<ZenUmlParticipantGeometry>>(StringComparer.Ordinal);
		foreach (var p in participants)
		{
			if (p.GroupId is not { } id)
			{
				continue;
			}

			if (!members.TryGetValue(id, out var list))
			{
				list = [];
				members[id] = list;
				order.Add(id);
			}

			list.Add(p);
		}

		foreach (var id in order)
		{
			var minLeft = double.PositiveInfinity;
			var maxRight = double.NegativeInfinity;
			var minY = double.PositiveInfinity;
			foreach (var m in members[id])
			{
				minLeft = Math.Min(minLeft, m.X - (m.Width / 2));
				maxRight = Math.Max(maxRight, m.X + (m.Width / 2));
				minY = Math.Min(minY, m.Y);
			}

			var y = minY - 20 + 1.5;
			groups.Add(new ZenUmlGroupGeometry(id, minLeft + OutlineMargin, y, maxRight - minLeft - (2 * OutlineMargin), Math.Max(0, diagramHeight - y + 13)));
		}

		return groups;
	}

	// buildMessages.

	private sealed class Built
	{
		public List<ZenUmlMessageGeometry> Messages { get; } = [];

		public List<ZenUmlSelfCallGeometry> SelfCalls { get; } = [];

		public List<ZenUmlOccurrenceGeometry> Occurrences { get; } = [];

		public List<ZenUmlCreationGeometry> Creations { get; } = [];

		public List<ZenUmlFragmentGeometry> Fragments { get; } = [];

		public List<ZenUmlReturnGeometry> Returns { get; set; } = [];

		public List<ZenUmlDividerGeometry> Dividers { get; } = [];

		public List<ZenUmlCommentGeometry> Comments { get; } = [];

		public double MaxReturnBottom { get; set; }
	}

	private Built BuildMessages(List<StatementInfo> statements, List<ZenUmlParticipantGeometry> participants)
	{
		var built = new Built();
		var diagramWidth = CoordinatesWidth();

		var blockChildCount = new Dictionary<string, int>(StringComparer.Ordinal);
		foreach (var s in statements)
		{
			_checkpoint.Check();
			var lastDot = s.Number.LastIndexOf('.');
			var parent = lastDot >= 0 ? s.Number[..lastDot] : "";
			var ordinal = int.Parse(s.Number.AsSpan(lastDot + 1), System.Globalization.CultureInfo.InvariantCulture);
			if (ordinal > blockChildCount.GetValueOrDefault(parent))
			{
				blockChildCount[parent] = ordinal;
			}
		}

		var debt = ComputeReturnDebt(statements);
		var returns = new List<ZenUmlReturnGeometry>();
		foreach (var info in statements)
		{
			if (!_coordinates.TryGetValue(info.Statement, out var coord))
			{
				continue;
			}

			var adjust = debt.Adjust.GetValueOrDefault(info);
			var commentText = info.Kind == ZenUmlDrawnKind.Divider ? null : info.Drawn.Comment;
			var commentHeight = commentText is not null ? ZenUmlText.Trim(info.Statement.Comment!).ToString().Split('\n').Length * 20 : 0;
			if (commentText is not null && info.Kind != ZenUmlDrawnKind.Fragment)
			{
				var commentParticipant = info.From;
				if (info.Kind == ZenUmlDrawnKind.Creation && info.From.Length > 0 && info.To.Length > 0 && Position(info.From) > Position(info.To))
				{
					commentParticipant = info.To;
				}

				var commentX = commentParticipant.Length > 0 ? Position(commentParticipant) : 10;
				var offset = info.SenderDepth >= 1 ? OccurrenceBarSideWidth + 1 : 1;
				var codePadding = ZenUmlText.Trim(commentText).StartsWith("`") ? 2 : 0;
				built.Comments.Add(new ZenUmlCommentGeometry
				{
					X = commentX + offset + codePadding,
					Y = coord.Top + adjust + CommentFontAscent,
					Lines = ZenUmlText.MarkdownLines(commentText),
				});
			}

			var number = info.Number;
			switch (info.Kind)
			{
				case ZenUmlDrawnKind.Sync or ZenUmlDrawnKind.Async:
					{
						var fromX = Position(info.From);
						var toX = Position(info.To);
						var messageHeight = info.IsSelf ? 30 : 16;
						var messageY = coord.Top + adjust + commentHeight + messageHeight - 0.5;
						if (info.SenderDepth >= 1 && !info.IsSelf)
						{
							var depth = info.SenderDepth;
							fromX = fromX < toX
								? fromX + (depth * OccurrenceBarSideWidth)
								: fromX - OccurrenceBarSideWidth + ((depth - 1) * OccurrenceBarSideWidth);
						}

						var targetDepth = info.TargetDepth is > 0 ? info.TargetDepth.Value : info.TargetHasOccurrence ? 1 : 0;
						var nestingOffset = targetDepth * OccurrenceBarSideWidth;
						var isAsync = info.Kind == ZenUmlDrawnKind.Async;
						if (info.IsSelf)
						{
							var selfX = info.SenderDepth >= 1 ? fromX + OccurrenceBarSideWidth + ((info.SenderDepth - 1) * OccurrenceBarSideWidth) : fromX;
							built.SelfCalls.Add(new ZenUmlSelfCallGeometry(selfX, coord.Top + commentHeight, isAsync ? 28 : OccurrenceWidth, isAsync ? 44 : messageHeight, info.Drawn.Label, isAsync, number, info.From));
						}
						else
						{
							var isLtr = fromX < toX;
							var arrowToX = !isAsync
								? (isLtr ? toX - OccurrenceBarSideWidth + nestingOffset : toX + OccurrenceBarSideWidth + nestingOffset)
								: targetDepth > 0 ? (isLtr ? toX - nestingOffset : toX + nestingOffset) : toX;
							built.Messages.Add(new ZenUmlMessageGeometry(fromX, arrowToX, messageY, info.Drawn.Label, isAsync, arrowToX < fromX, number, info.From, info.To));
						}

						if (!isAsync)
						{
							var occX = toX - OccurrenceBarSideWidth;
							var occY = messageY - 1.5;
							var occHeight = coord.Height - messageHeight - commentHeight + 2 + debt.Inner.GetValueOrDefault(info);
							var assignee = info.Drawn.AssignmentReturn;
							if (assignee is not null && !info.IsSelf && info.HasBlock)
							{
								occHeight += 4;
							}

							var returnArrowY = occY + occHeight - 2;
							if (occHeight > 0)
							{
								built.Occurrences.Add(new ZenUmlOccurrenceGeometry(occX, occY, OccurrenceWidth, occHeight, info.To, number));
								if (assignee is not null && !info.IsSelf)
								{
									var isLtr = fromX < toX;
									var returnFromX = isLtr ? toX - OccurrenceBarSideWidth + nestingOffset + 1 : toX + OccurrenceBarSideWidth + nestingOffset + 1;
									var senderX = fromX;
									if (info.SenderDepth == 0)
									{
										senderX += isLtr ? LifelineWidth + 1 : LifelineWidth;
									}
									else if (isLtr)
									{
										senderX += 2;
									}

									returns.Add(new ZenUmlReturnGeometry(returnFromX, senderX, returnArrowY, assignee, fromX < toX, false, number + "." + (blockChildCount.GetValueOrDefault(number) + 1).ToString(System.Globalization.CultureInfo.InvariantCulture), info.To, info.From));
									built.MaxReturnBottom = Math.Max(built.MaxReturnBottom, returnArrowY + 46);
								}
							}
						}

						break;
					}

				case ZenUmlDrawnKind.Creation:
					{
						var fromX = Position(info.From);
						var toX = Position(info.To);
						if (info.SenderDepth >= 1)
						{
							var occOffset = OccurrenceBarSideWidth + ((info.SenderDepth - 1) * OccurrenceBarSideWidth);
							fromX = fromX < toX ? fromX + occOffset : fromX - occOffset;
						}

						var target = participants.Find(p => p.Name == info.To);
						var messageY = target is not null ? target.Y + (ParticipantVisualHeight / 2) : coord.Top + 20;
						if (target is not null)
						{
							built.Creations.Add(new ZenUmlCreationGeometry(target, new ZenUmlMessageGeometry(fromX, toX, messageY, info.Drawn.Label, true, toX < fromX, number, info.From, info.To)));
						}

						var occX = toX - OccurrenceBarSideWidth;
						var occY = target is not null ? target.Y + ParticipantVisualHeight - 2 : coord.Top + 38;
						var occHeight = Math.Max(coord.Top + coord.Height - occY, OccurrenceEmptyHeight);
						built.Occurrences.Add(new ZenUmlOccurrenceGeometry(occX, occY, OccurrenceWidth, occHeight, info.To, number));
						if (info.Drawn.AssignmentReturn is { } assignee)
						{
							var occBottom = occY + occHeight - 2;
							var rawFromX = Position(info.From);
							var isLtr = rawFromX < toX;
							var senderNest = Math.Max(info.SenderDepth - 1, 0) * OccurrenceBarSideWidth;
							var senderX = info.SenderDepth >= 1 ? rawFromX + senderNest + (isLtr ? OccurrenceBarSideWidth + 2 : -OccurrenceBarSideWidth) : rawFromX;
							var createdX = isLtr ? toX - OccurrenceBarSideWidth + 1 : toX + OccurrenceBarSideWidth + 1;
							returns.Add(new ZenUmlReturnGeometry(createdX, senderX, occBottom, assignee, createdX > senderX, false, number + "." + (blockChildCount.GetValueOrDefault(number) + 1).ToString(System.Globalization.CultureInfo.InvariantCulture), info.To, info.From));
							built.MaxReturnBottom = Math.Max(built.MaxReturnBottom, occBottom + 46);
						}

						break;
					}

				case ZenUmlDrawnKind.Fragment:
					{
						var (fragment, comment) = BuildFragment(info, coord.Top + adjust, coord.Height, commentHeight, commentText);
						built.Fragments.Add(fragment);
						if (comment is not null)
						{
							built.Comments.Add(comment);
						}

						break;
					}

				case ZenUmlDrawnKind.Return:
					{
						var rawFromX = Position(info.From);
						var rawToX = Position(info.To);
						var isReverse = rawToX < rawFromX;
						var fromLayers = info.SenderDepth;
						double fromX;
						if (isReverse)
						{
							fromX = fromLayers == 0 ? rawFromX : (fromLayers <= 1 ? rawFromX : rawFromX + (OccurrenceBarSideWidth * (fromLayers - 1))) - OccurrenceBarSideWidth;
						}
						else
						{
							fromX = rawFromX + (OccurrenceBarSideWidth * fromLayers) + 1;
						}

						var toLayers = info.TargetDepth ?? 0;
						double toX;
						if (isReverse)
						{
							toX = rawToX + (OccurrenceBarSideWidth * toLayers) + LifelineWidth;
						}
						else
						{
							toX = toLayers == 0 ? rawToX : (toLayers <= 1 ? rawToX : rawToX + (OccurrenceBarSideWidth * (toLayers - 1))) - OccurrenceBarSideWidth;
						}

						var returnY = coord.Top + adjust + (coord.Height == 0 ? 16.5 : 15.5);
						returns.Add(new ZenUmlReturnGeometry(fromX, toX, returnY, info.Drawn.Label, isReverse, info.IsSelf, number, info.From, info.To));
						built.MaxReturnBottom = Math.Max(built.MaxReturnBottom, returnY + (coord.Height == 0 ? 45.5 : 44.5));
						break;
					}

				case ZenUmlDrawnKind.Divider:
					built.Dividers.Add(new ZenUmlDividerGeometry(coord.Top + adjust + (coord.Height / 2), diagramWidth, info.Drawn.Label, FontWidth(info.Drawn.Label, 14)) { Number = number });
					break;
			}
		}

		const double MinReturnGap = 16;
		var sorted = new List<ZenUmlReturnGeometry>(returns);
		JsSort.Sort(sorted, (a, b) => a.Y.CompareTo(b.Y));
		for (var i = 1; i < sorted.Count; i++)
		{
			if (sorted[i].Y - sorted[i - 1].Y < MinReturnGap)
			{
				var r = sorted[i];
				sorted[i] = new ZenUmlReturnGeometry(r.FromX, r.ToX, sorted[i - 1].Y + MinReturnGap, r.Label, r.IsReverse, r.IsSelf, r.Number, r.From, r.To);
			}
		}

		built.Returns = sorted;

		var occurrences = built.Occurrences;
		var shifted = new List<ZenUmlOccurrenceGeometry>(occurrences.Count);
		for (var i = 0; i < occurrences.Count; i++)
		{
			var inner = occurrences[i];
			var depth = 0;
			for (var j = 0; j < occurrences.Count; j++)
			{
				var outer = occurrences[j];
				if (i != j && outer.Participant == inner.Participant && outer.Y <= inner.Y && outer.Y + outer.Height >= inner.Y + inner.Height)
				{
					depth++;
				}
			}

			if (depth > 0)
			{
				shifted.Add(new ZenUmlOccurrenceGeometry(inner.X + (depth * OccurrenceBarSideWidth), inner.Y, inner.Width, inner.Height, inner.Participant, inner.Number));
			}
			else
			{
				shifted.Add(inner);
			}
		}

		occurrences.Clear();
		occurrences.AddRange(shifted);
		return built;
	}

	/// <summary><c>buildFragmentGeometry</c>: the frame around the fragment's local participants, and its sections.</summary>
	private (ZenUmlFragmentGeometry Fragment, ZenUmlCommentGeometry? Comment) BuildFragment(StatementInfo info, double top, double height, double commentHeight, string? commentText)
	{
		var statement = info.Statement;
		var local = LocalNames(statement, info.Scope);
		var (left, right) = LeftRight(local);
		var border = Border(FrameOf(statement, info.Scope));
		double width;
		double x;
		if (left.Length > 0 && right.Length > 0)
		{
			var participantWidth = Distance(left, right) + Half(left) + Half(right);
			var messages = new List<OwnableMessage>();
			CollectMessages(statement, info.Scope, messages);
			width = Math.Max(participantWidth, FragmentMinWidth) + border.Left + border.Right + SelfMessageExtra(messages, right);
			x = Position(left) - Half(left);
		}
		else
		{
			width = Math.Max(FragmentMinWidth, CoordinatesWidth());
			x = 0;
		}

		var sections = new List<ZenUmlSectionGeometry>();
		var labels = SectionLabels(statement);
		if (labels.Count > 1)
		{
			var sectionY = top;
			for (var i = 0; i < labels.Count; i++)
			{
				var (label, block) = labels[i];
				if (i > 0 && block is { Count: > 0 } && _coordinates.TryGetValue(block[0], out var innerCoord))
				{
					sectionY = innerCoord.Top - 20 - 8 - 8 - 1;
				}

				sections.Add(Section(label, sectionY));
			}
		}

		if (statement is ZenUmlFragment { Kind: ZenUmlFragmentKind.Par } par && par.Statements is { } inner && inner.Count > 1 && sections.Count == 0)
		{
			sections.Add(new ZenUmlSectionGeometry { Y = top });
			for (var i = 1; i < inner.Count; i++)
			{
				if (_coordinates.TryGetValue(inner[i], out var innerCoord))
				{
					sections.Add(new ZenUmlSectionGeometry { Y = innerCoord.Top - 1, ContentInsetLeft = border.Left + Half(left) });
				}
			}
		}

		var fragment = new ZenUmlFragmentGeometry
		{
			Kind = info.Drawn.FragmentKind!,
			Label = info.Drawn.Label,
			LabelWidth = info.Drawn.Label.Length > 0 ? FontWidth(info.Drawn.Label, 14) : null,
			X = x,
			Y = top,
			Width = width,
			Height = height,
			HeaderY = top + 1 + commentHeight,
			Sections = sections,
			Number = info.Number,
		};
		ZenUmlCommentGeometry? comment = null;
		if (commentText is not null)
		{
			comment = new ZenUmlCommentGeometry
			{
				X = x + 1,
				Y = top + 1 + CommentFontAscent,
				Lines = ZenUmlText.MarkdownLines(commentText),
				FragmentComment = true,
			};
		}

		return (fragment, comment);
	}

	/// <summary><c>extractFragmentInfo</c>'s sections of an alt or a try, each with its block.</summary>
	private static List<(string Label, List<ZenUmlStatement>? Block)> SectionLabels(ZenUmlStatement statement)
	{
		var sections = new List<(string, List<ZenUmlStatement>?)>();
		if (statement is ZenUmlAlt alt)
		{
			sections.Add(("Alt", alt.Statements));
			foreach (var branch in alt.ElseIfs)
			{
				sections.Add(("[ " + ZenUmlData.ConditionLabel(branch.Condition) + " ]", branch.Statements));
			}

			if (alt.Else is { } otherwise)
			{
				sections.Add(("[else]", otherwise.Statements));
			}
		}
		else if (statement is ZenUmlTry tcf)
		{
			sections.Add(("Try", tcf.Statements));
			foreach (var branch in tcf.Catches)
			{
				sections.Add(("catch " + ZenUmlData.ParametersLabel(branch.Condition), branch.Statements));
			}

			if (tcf.Finally is not null)
			{
				sections.Add(("finally", tcf.Finally));
			}
		}

		return sections;
	}

	private ZenUmlSectionGeometry Section(string label, double y)
	{
		var bracketed = label.Length >= 2 && label[0] == '[' && label[^1] == ']';
		var inner = bracketed ? ZenUmlText.Trim(label.AsSpan(1, label.Length - 2)).ToString() : null;
		var space = label.IndexOf(' ', StringComparison.Ordinal);
		var split = space > 0 && !label.StartsWith("finally", StringComparison.Ordinal) && !label.StartsWith('[');
		return new ZenUmlSectionGeometry
		{
			Label = label,
			Y = y,
			LabelWidth = label.Length > 0 ? FontWidth(label, 14) : null,
			InnerLabel = inner,
			InnerLabelWidth = inner is null ? null : FontWidth(inner, 14),
			Keyword = split ? label[..space] : null,
			KeywordWidth = split ? FontWidth(label[..space], 14) : null,
			Detail = split ? label[(space + 1)..] : null,
			DetailWidth = split ? FontWidth(label[(space + 1)..], 14) : null,
		};
	}
}
