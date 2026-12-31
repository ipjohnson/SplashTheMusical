using InauguralSwim;

namespace SplashTheMusical.Animations;

/// <summary>
/// A screen's walk and its actions <c>type</c> and <c>press</c>, as the sections A walk and Pace of docs/mockup.md give
/// them: the controls a person uses in the order of the Tab key, each step timed by what a person takes to read, point,
/// click and type, and drawn by tracks the players already have.
/// </summary>
internal sealed partial class AnimationReader
{
	/// <summary>The time to read each word before the first control, about 240 words a minute.</summary>
	private const double WalkReadingPerWord = 0.25;

	private const double WalkReadingLeast = 0.8;
	private const double WalkReadingMost = 4;

	/// <summary>Fitts's law: a move takes <see cref="FittsStart"/> plus <see cref="FittsSlope"/> times log2(1 + d / w).</summary>
	private const double FittsStart = 0.25;

	private const double FittsSlope = 0.15;
	private const double MoveLeast = 0.3;
	private const double MoveMost = 1.2;

	/// <summary>The time between the pointer's arrival and the click.</summary>
	private const double Settle = 0.15;

	/// <summary>The time the focus ring takes to fade in, and a button's pressed look holds.</summary>
	private const double Click = 0.12;

	private const double BeforeTyping = 0.3;
	private const double AfterTyping = 0.3;

	/// <summary>The mean time between two typed characters, about 65 words a minute.</summary>
	private const double TypingMean = 0.18;

	/// <summary>How far a gap between two characters is from <see cref="TypingMean"/> at most, so each is between 0.1 s and 0.26 s.</summary>
	private const double TypingSpread = 0.08;

	/// <summary>What a gap after a space or a punctuation mark adds.</summary>
	private const double TypingPause = 0.12;

	/// <summary>The time between the click on a select and the value it shows.</summary>
	private const double SelectOpens = 0.4;

	/// <summary>The time each control takes that the focus moves through with the Tab key.</summary>
	private const double TabStep = 0.35;

	private const double AfterPress = 0.3;

	/// <summary>How far the pointer fades in over at the walk's start.</summary>
	private const double PointerFade = 0.3;

	/// <summary>How small a pressed button's look is.</summary>
	private const double PressedScale = 0.96;

	/// <summary>How long a caret shows, and then hides, while it blinks after the typing stops.</summary>
	private const double CaretBlink = 0.5;

	/// <summary>The seed the gaps between typed characters are chosen by, as a made-up value's is.</summary>
	private const uint WalkSeed = 1;

	private static readonly string[] TypeKeys = BuildTypeKeys();
	private static string[] BuildTypeKeys() => ["at", "text"];

	// The factor on every time of a walk, and whether its pointer is drawn, as the preset's pace and pointer give them.
	private double _pace = 1;
	private bool _pointer = true;

	/// <summary>Whether <paramref name="key"/> is an option of the preset <c>walk</c> on a screen alone.</summary>
	private static bool IsWalkOption(string key) => key is "then" or "pointer" or "pace";

	/// <summary>Whether the block's preset is <c>walk</c> on a screen, or <c>auto</c> that picks it.</summary>
	private bool WalksScreen(Node root) =>
		_scope.Screen && Entry(root, "preset")?.Value is { Kind: MermaidValueKind.String } preset
		&& (preset.String == "walk" || (preset.String == "auto" && _order?.Auto() == "walk"));

	/// <summary>
	/// The steps of a screen's walk: a <c>type</c> of each field or textarea with a value, a <c>press</c> of each checked
	/// toggle and each select with a value, in the order of the Tab key, and last a press of the first primary button or
	/// link, or else of the last button. <c>path</c> names the controls and their order, <c>only</c> keeps the controls it
	/// names, <c>from</c> starts at a control, and <c>then</c> adds a step that shows a state after the press.
	/// </summary>
	private List<StepDraft> WalkSteps(Node node, Dictionary<string, Node> options)
	{
		(_pace, _pointer) = (1, true);
		var steps = new List<StepDraft>();
		if (options.TryGetValue("reveal", out var reveal))
		{
			Report(AnimationProblemCode.OptionNotApplicable, reveal, $"reveal shows a diagram as a request reaches it, and a walk on a {_scope.TypeName} fills its form in: remove reveal", onKey: true);
		}

		if (options.TryGetValue("pace", out var paceNode))
		{
			_pace = ReadPace(paceNode) ?? 1;
		}

		if (options.TryGetValue("pointer", out var pointerNode))
		{
			if (pointerNode.Value.Kind == MermaidValueKind.Boolean)
			{
				_pointer = pointerNode.Value.Boolean;
			}
			else
			{
				Report(AnimationProblemCode.InvalidValue, pointerNode, "write pointer: true, or pointer: false to move the focus with the Tab key");
			}
		}

		var then = options.TryGetValue("then", out var thenNode) ? ReadScreenState(thenNode) : null;
		if (_order!.Walk() is not { } walk)
		{
			return steps;
		}

		var tabs = new List<ScreenControl>();
		foreach (var control in walk.Controls)
		{
			if (control.State == 0 && !control.Disabled)
			{
				tabs.Add(control);
			}
		}

		var visited = tabs;
		var ordered = false;
		if (options.TryGetValue("path", out var pathNode))
		{
			visited = WalkControls(pathNode, "path", walk);
			ordered = true;
		}

		if (options.TryGetValue("only", out var onlyNode))
		{
			var kept = WalkControls(onlyNode, "only", walk);
			visited = visited.FindAll(x => kept.Contains(x));
		}

		if (options.TryGetValue("from", out var fromNode) && WalkControls(fromNode, "from", walk) is [var start, ..])
		{
			var at = visited.IndexOf(start);
			visited = at >= 0 ? visited.GetRange(at, visited.Count - at) : [];
		}

		ScreenControl? pressed = null;
		if (!ordered)
		{
			pressed = visited.Find(c => c.Kind is ScreenControlKind.Button or ScreenControlKind.Link && c.Primary)
				?? visited.FindLast(c => c.Kind == ScreenControlKind.Button);
		}

		foreach (var control in visited)
		{
			var acts = control.Kind switch
			{
				ScreenControlKind.Field or ScreenControlKind.Area => control.Value is not null,
				ScreenControlKind.Toggle or ScreenControlKind.Select => control.Value is not null,
				_ => ordered,
			};
			if (!acts)
			{
				continue;
			}

			var type = control.Kind is ScreenControlKind.Field or ScreenControlKind.Area;
			var controlState = new StateDraft { Text = control.Value };
			var action = new ActionDraft(type ? ActionKind.Type : ActionKind.Press, node, Targets([control.Element]), controlState);
			steps.Add(new StepDraft(node, null, null, [action]));
		}

		if (pressed is not null)
		{
			steps.Add(new StepDraft(node, null, null, [new ActionDraft(ActionKind.Press, node, Targets([pressed.Element]), new StateDraft())]));
		}

		if (then is { } state && steps.Count > 0)
		{
			var shown = new StepDraft(node, null, null, [], state);
			steps.Add(new StepDraft(node, Paced(Reading(shown).TotalSeconds), null, shown.Actions, state));
		}

		return steps;
	}

	/// <summary>The controls of <paramref name="walk"/> that the option <paramref name="name"/> names, in its order.</summary>
	private List<ScreenControl> WalkControls(Node node, string name, ScreenWalk walk)
	{
		var controls = new List<ScreenControl>();
		foreach (var target in ReadTargets(node, name, null))
		{
			foreach (var element in target.Elements)
			{
				if (walk.Of(element.Element) is { State: 0 } control)
				{
					if (!controls.Contains(control))
					{
						controls.Add(control);
					}
				}
				else
				{
					Report(AnimationProblemCode.InvalidValue, node, $"{_scope.Describe(element)} is not a control of the default state: {name} names inputs, selects, textareas, buttons and links");
				}
			}
		}

		return controls;
	}

	/// <summary>The factor of <c>pace</c>, a number above 0, or <c>null</c> after reporting why it is not one.</summary>
	private double? ReadPace(Node node)
	{
		if (Number(node.Value) is { } pace && pace > 0 && pace <= 100)
		{
			return pace;
		}

		Report(AnimationProblemCode.InvalidValue, node, $"{Describe(node.Value)} is not a pace: write a factor on every time above 0 and up to 100, such as 2 for twice as long");
		return null;
	}

	/// <summary>
	/// The actions of <c>type</c>: a control, <c>{ at, text }</c>, or a list of them. A control is a field or a textarea,
	/// and <c>text</c> is what it types, or its <c>value</c> when left out.
	/// </summary>
	private void ReadType(Node node, List<ActionDraft> actions)
	{
		var items = new List<Node>();
		if (node.Value.Kind == MermaidValueKind.Sequence && node.Value.Items.Count > 0)
		{
			for (var i = 0; i < node.Value.Items.Count; i++)
			{
				items.Add(Item(node, i));
			}
		}
		else
		{
			items.Add(node);
		}

		foreach (var item in items)
		{
			Node? at = null;
			string? text = null;
			if (item.Value.Kind == MermaidValueKind.Mapping)
			{
				foreach (var (key, value) in Entries(item))
				{
					switch (key)
					{
						case "at":
							at = value;
							break;
						case "text" when Scalar(value.Value) is { } written:
							text = written;
							break;
						case "text":
							Report(AnimationProblemCode.InvalidValue, value, $"{Describe(value.Value)} is not a text: write what the control types, such as Alex Morgan");
							break;
						default:
							Report(AnimationProblemCode.InvalidValue, value, $"'{key}' is not a key of type: write at and text", Suggestions.Closest(key, TypeKeys), onKey: true);
							break;
					}
				}
			}
			else if (Scalar(item.Value) is not null)
			{
				at = item;
			}

			if (at is not { } control)
			{
				Report(AnimationProblemCode.InvalidValue, item, "write type: and a field, or { at, text }, such as { at: Display name, text: Alex Morgan }");
				continue;
			}

			if (text == "auto")
			{
				Report(AnimationProblemCode.InvalidValue, item, "text: auto makes a value up, which is not built yet: write the text the control types");
				continue;
			}

			foreach (var target in ReadTargets(control, "type", null))
			{
				var element = target.Elements[0];
				var found = ControlOf(element.Element);
				if (found is not { Kind: ScreenControlKind.Field or ScreenControlKind.Area })
				{
					Report(AnimationProblemCode.PropertyNotApplicable, control, $"type writes in an input or a textarea, and {_scope.Describe(element)} is not one: {(found is null ? "name a field" : "write press")}");
					continue;
				}

				if ((text ?? found.Value) is not { } typed)
				{
					Report(AnimationProblemCode.InvalidValue, item, $"{_scope.Describe(element)} has no value to type: write text, as type: {{ at: {target.Target}, text: Alex Morgan }}");
					continue;
				}

				actions.Add(new ActionDraft(ActionKind.Type, item, [target], new StateDraft { Text = typed }));
			}
		}
	}

	/// <summary>The actions of <c>press</c>: a button, a link, a checkbox, a radio or a select, or a list of them.</summary>
	private void ReadPress(Node node, List<ActionDraft> actions)
	{
		foreach (var target in ReadTargets(node, "press", null))
		{
			var element = target.Elements[0];
			var found = ControlOf(element.Element);
			if (found is null || found.Kind is ScreenControlKind.Field or ScreenControlKind.Area)
			{
				Report(AnimationProblemCode.PropertyNotApplicable, node, $"press clicks a button, a link, a checkbox, a radio or a select, and {_scope.Describe(element)} is not one: {(found is null ? "name a control" : "write type")}");
				continue;
			}

			var shows = found.Kind switch
			{
				ScreenControlKind.Toggle => "on",
				ScreenControlKind.Select => found.Value,
				_ => null,
			};
			actions.Add(new ActionDraft(ActionKind.Press, node, [target], new StateDraft { Text = shows }));
		}
	}

	/// <summary>The control of <paramref name="element"/> in the screen's walk, or <c>null</c> when it is no control or the diagram has no walk.</summary>
	private ScreenControl? ControlOf(AnimationElement element)
	{
		var walk = _order?.Walk();
		return walk is null ? null : walk.Of(element);
	}

	/// <summary>Whether a step types or presses, so a walk times it.</summary>
	private static bool Walks(StepDraft step) => step.Actions.Exists(static a => a.Kind is ActionKind.Type or ActionKind.Press);

	/// <summary>The label of a step whose first action types or presses: "Type Alex Morgan in Display name" or "Press Save changes".</summary>
	private string? WalkLabel(StepDraft step)
	{
		if (step.Actions.Count == 0 || step.Actions[0] is not { Kind: ActionKind.Type or ActionKind.Press } action || action.Targets.Count == 0)
		{
			return null;
		}

		var element = action.Targets[0].Elements[0];
		var name = element.Label.Length > 0 ? element.Label : _scope.CaptionOf(element) ?? action.Targets[0].Target;
		if (action.Kind == ActionKind.Press)
		{
			return $"Press {name}";
		}

		var text = action.State?.Text ?? "";
		if (ControlOf(element.Element) is { Password: true })
		{
			text = new string('•', text.Length);
		}

		return $"Type {text} in {name}";
	}

	/// <summary><paramref name="seconds"/> times the walk's pace, to the millisecond.</summary>
	private TimeSpan Paced(double seconds) => TimeSpan.FromMilliseconds(Math.Round(seconds * _pace * 1000));

	/// <summary>
	/// The times of the walk's acts, each a type or a press of one control, step by step: the pointer moves from where it
	/// stands by Fitts's law, or the focus moves with the Tab key, then the click, and the typing or the press. The first
	/// act begins with the time to read the text before its control. A step's duration is the sum of its acts, scaled to
	/// its own <c>duration</c> when it names one.
	/// </summary>
	private WalkPlan PlanWalk(List<StepDraft> steps)
	{
		var walk = _order?.Walk();
		var plan = new WalkPlan(steps.Count);
		if (walk is null)
		{
			return plan;
		}

		var (x, y) = (walk.CornerX, walk.CornerY);
		ScreenControl? focused = null;
		var random = new WalkRandom(WalkSeed);
		for (var i = 0; i < steps.Count; i++)
		{
			if (!Walks(steps[i]))
			{
				continue;
			}

			var acts = new List<WalkAct>();
			var t = TimeSpan.Zero;
			foreach (var action in steps[i].Actions)
			{
				if (action.Kind is not (ActionKind.Type or ActionKind.Press))
				{
					continue;
				}

				foreach (var target in action.Targets)
				{
					if (walk.Of(target.Elements[0].Element) is not { } control)
					{
						continue;
					}

					var act = new WalkAct(control, action.Kind == ActionKind.Type, action.State?.Text);
					if (plan.Acts == 0)
					{
						t += Paced(Math.Clamp(WalkReadingPerWord * control.Words, WalkReadingLeast, WalkReadingMost));
					}

					act.Start = t;
					if (_pointer)
					{
						var distance = Math.Sqrt(((control.X - x) * (control.X - x)) + ((control.Y - y) * (control.Y - y)));
						var move = FittsStart + (FittsSlope * JsMath.Log2(1 + (distance / Math.Max(1, control.Width))));
						t += Paced(Math.Clamp(Math.Round(move, 3), MoveLeast, MoveMost));
						act.Arrive = t;
						t += Paced(Settle);
					}
					else
					{
						var from = focused is null ? -1 : walk.IndexOf(focused);
						var to = walk.IndexOf(control);
						foreach (var passed in Passed(walk, from, to))
						{
							t += Paced(TabStep);
							act.Tabs.Add((t, passed));
						}

						act.Arrive = t;
					}

					act.Click = t;
					t += Paced(Click);
					if (act.Types)
					{
						t += Paced(BeforeTyping);
						var text = act.Text ?? "";
						for (var k = 0; k < text.Length; k++)
						{
							act.Characters.Add(t);
							if (k + 1 < text.Length)
							{
								t += Paced(random.Gap(k, text.Length - 1) + (char.IsWhiteSpace(text[k]) || char.IsPunctuation(text[k]) || char.IsSymbol(text[k]) ? TypingPause : 0));
							}
						}

						act.Typed = t;
						act.After = t;
						t += Paced(AfterTyping);
					}
					else
					{
						if (control.Kind == ScreenControlKind.Select)
						{
							t = act.Click + Paced(SelectOpens);
						}

						act.Shows = control.Kind == ScreenControlKind.Toggle ? act.Click : t;
						act.After = t;
						t += Paced(AfterPress);
					}

					act.End = t;
					(x, y) = (control.X, control.Y);
					focused = control;
					acts.Add(act);
					plan.Acts++;
				}
			}

			plan.Steps[i] = acts;
			plan.Natural[i] = t;
		}

		return plan;
	}

	/// <summary>The controls the focus moves through from the one at <paramref name="from"/>, or the start, to the one at <paramref name="to"/>, the last of them that one.</summary>
	private static List<ScreenControl> Passed(ScreenWalk walk, int from, int to)
	{
		var passed = new List<ScreenControl>();
		if (from == to)
		{
			return passed;
		}

		var target = walk.Controls[to];
		var step = to >= from ? 1 : -1;
		for (var i = from + step; i >= 0 && i < walk.Controls.Count; i += step)
		{
			var control = walk.Controls[i];
			if (control.State == target.State && !control.Disabled)
			{
				passed.Add(control);
			}

			if (i == to)
			{
				break;
			}
		}

		return passed;
	}

	/// <summary>
	/// Adds the tracks of the walk's acts to <paramref name="builders"/>, with each step's acts scaled from
	/// <see cref="WalkPlan.Natural"/> to its duration: the pointer's <c>translate</c> and <c>opacity</c>, each control's
	/// focus ring's <c>opacity</c>, the <c>text</c> and <c>caret</c> of each field and the <c>text</c> of each toggle and
	/// select, and a pressed button's <c>scale</c>. The rings and carets are off by the last act's end.
	/// </summary>
	private void WalkTracks(List<StepDraft> steps, TimeSpan[] begins, TimeSpan[] durations, WalkPlan plan, List<TrackBuilder> builders)
	{
		var all = new List<WalkAct>();
		TimeSpan? walkBegin = null;
		for (var i = 0; i < steps.Count; i++)
		{
			if (plan.Steps[i] is not { } acts)
			{
				continue;
			}

			walkBegin ??= begins[i];
			var factor = plan.Natural[i].Ticks > 0 ? durations[i].Ticks / (double)plan.Natural[i].Ticks : 1;
			foreach (var act in acts)
			{
				act.Place(begins[i], factor);
				act.Node = steps[i].Node;
				all.Add(act);
			}
		}

		if (all.Count == 0 || _order?.Walk() is not { } walk)
		{
			return;
		}

		var first = all[0];
		var last = all[^1];
		var origin = first.Node;
		var fade = Paced(Click);
		if (_pointer && _scope.Layer(PointerLayer) is { } pointer)
		{
			// The pointer fades in at the canvas's corner as the walk begins, while the viewer reads.
			var opacity = new TrackBuilder(PointerLayer, AnimationProperty.Opacity, origin, [pointer.Element]);
			var fadeStart = walkBegin!.Value;
			opacity.Key(fadeStart, MermaidValue.FromNumber(0), null);
			opacity.Key(Min(first.Start, fadeStart + Paced(PointerFade)), MermaidValue.FromNumber(1), "linear");
			opacity.Key(last.After, MermaidValue.FromNumber(1), null);
			opacity.Key(last.End, MermaidValue.FromNumber(0), "linear");
			builders.Add(opacity);

			var moves = new TrackBuilder(PointerLayer, AnimationProperty.Translate, origin, [pointer.Element]);
			var (x, y) = (walk.CornerX, walk.CornerY);
			moves.Key(fadeStart, Point(x, y), null);
			foreach (var act in all)
			{
				moves.Key(act.Start, Point(x, y), null);
				(x, y) = (act.Control.X, act.Control.Y);
				moves.Key(act.Arrive, Point(x, y), "ease-in-out");
			}

			builders.Add(moves);
		}

		// The focus moves at each click, or each press of the Tab key, and a click on a button, a link or a toggle shows no ring.
		var focus = new List<(TimeSpan At, ScreenControl? Control)>();
		void Focus(TimeSpan at, ScreenControl? control)
		{
			if (focus.Count == 0 || focus[^1].Control != control)
			{
				focus.Add((at, control));
			}
		}

		foreach (var act in all)
		{
			foreach (var (at, passed) in act.Tabs)
			{
				Focus(at, passed);
			}

			Focus(act.Click, _pointer && act.Control.Kind is ScreenControlKind.Button or ScreenControlKind.Link or ScreenControlKind.Toggle ? null : act.Control);
		}

		var released = last.Control.Kind is ScreenControlKind.Button or ScreenControlKind.Link && _pointer ? last.Click : last.End - fade;
		Focus(released < last.Click ? last.Click : released, null);
		var rings = new Dictionary<string, TrackBuilder>(StringComparer.Ordinal);
		for (var f = 0; f + 1 < focus.Count; f++)
		{
			if (focus[f].Control is not { } control || _scope.Layer(RingOf(control)) is not { } ring)
			{
				continue;
			}

			var (from, to) = (focus[f].At, focus[f + 1].At);
			if (!rings.TryGetValue(ring.Element.Id, out var builder))
			{
				rings[ring.Element.Id] = builder = new TrackBuilder(ring.Element.Id, AnimationProperty.Opacity, origin, [ring.Element]);
				builders.Add(builder);
			}

			builder.Key(from, MermaidValue.FromNumber(0), null);
			builder.Key(Min(from + fade, to), MermaidValue.FromNumber(1), "linear");
			builder.Key(to, MermaidValue.FromNumber(1), null);
			builder.Key(to + fade, MermaidValue.FromNumber(0), "linear");
		}

		var texts = new Dictionary<string, TrackBuilder>(StringComparer.Ordinal);
		var carets = new Dictionary<string, TrackBuilder>(StringComparer.Ordinal);
		TrackBuilder Of(Dictionary<string, TrackBuilder> made, WalkAct act, AnimationProperty property, MermaidValue initial)
		{
			var element = act.Control.Element;
			var target = TargetOf(element);
			if (!made.TryGetValue(target, out var builder))
			{
				made[target] = builder = new TrackBuilder(target, property, act.Node, [element.Element]);
				builders.Add(builder);
				builder.Key(TimeSpan.Zero, initial, null);
			}

			return builder;
		}

		foreach (var act in all)
		{
			var empty = act.Control.Placeholder ? MermaidValue.FromString("") : None;
			if (act.Types)
			{
				var text = act.Text ?? "";
				var shown = Of(texts, act, AnimationProperty.Text, empty);
				for (var k = 0; k < act.Characters.Count; k++)
				{
					shown.Set(act.Characters[k], MermaidValue.FromString(text[..(k + 1)]), null);
				}

				// The caret stands after what is typed while the control has the focus, and blinks once the typing stops.
				var leaves = FocusLeaves(focus, act);
				var caret = Of(carets, act, AnimationProperty.Caret, None);
				caret.Set(act.Click, MermaidValue.FromNumber(0), null);
				for (var k = 0; k < act.Characters.Count; k++)
				{
					caret.Set(act.Characters[k], MermaidValue.FromNumber(k + 1), null);
				}

				var on = true;
				for (var at = act.Typed + Paced(CaretBlink); at < leaves; at += Paced(CaretBlink))
				{
					on = !on;
					caret.Set(at, on ? MermaidValue.FromNumber(text.Length) : None, null);
				}

				caret.Set(leaves, None, null);
				continue;
			}

			switch (act.Control.Kind)
			{
				case ScreenControlKind.Toggle or ScreenControlKind.Select when act.Text is { } value:
					Of(texts, act, AnimationProperty.Text, act.Control.Kind == ScreenControlKind.Select ? empty : None).Set(act.Shows, MermaidValue.FromString(value), null);
					break;
				case ScreenControlKind.Button or ScreenControlKind.Link:
					var element = act.Control.Element;
					var press = new TrackBuilder(TargetOf(element), AnimationProperty.Scale, act.Node, [element.Element]);
					press.Key(act.Click, MermaidValue.FromNumber(1), null);
					press.Key(act.Click + Paced(Click / 6), MermaidValue.FromNumber(PressedScale), "ease-out");
					press.Key(act.Click + Paced(Click), MermaidValue.FromNumber(PressedScale), null);
					press.Key(act.Click + Paced(Click * 1.5), MermaidValue.FromNumber(1), "ease-out");
					builders.Add(press);
					break;
			}
		}

		static MermaidValue Point(double x, double y) => MermaidValue.FromItems([MermaidValue.FromNumber(Math.Round(x, 2)), MermaidValue.FromNumber(Math.Round(y, 2))]);
	}

	/// <summary>When the control of <paramref name="act"/> loses the focus: at the first focus change after its click.</summary>
	private static TimeSpan FocusLeaves(List<(TimeSpan At, ScreenControl? Control)> focus, WalkAct act)
	{
		foreach (var (at, control) in focus)
		{
			if (at > act.Click && control != act.Control)
			{
				return at;
			}
		}

		return act.End;
	}

	/// <summary>The id of the scope's layer of the pointer.</summary>
	private const string PointerLayer = "pointer";

	/// <summary>The id of the scope's layer of the focus ring of <paramref name="control"/>.</summary>
	private static string RingOf(ScreenControl control) => control.Element.Element.Id + "~ring-0";

	/// <summary>The acts of each step that walks, the natural time of each such step, and how many acts there are.</summary>
	private sealed class WalkPlan(int steps)
	{
		public List<WalkAct>?[] Steps { get; } = new List<WalkAct>?[steps];

		public TimeSpan[] Natural { get; } = new TimeSpan[steps];

		public int Acts { get; set; }
	}

	/// <summary>
	/// One type or press of a control: its times from its step's begin until <see cref="Place"/> moves them into the
	/// cycle. The pointer moves from <see cref="Start"/> to <see cref="Arrive"/>, clicks at <see cref="Click"/>, each
	/// character appears at its time of <see cref="Characters"/>, a toggle or a select shows its value at
	/// <see cref="Shows"/>, and the act holds still from <see cref="After"/> to <see cref="End"/>.
	/// </summary>
	private sealed class WalkAct(ScreenControl control, bool types, string? text)
	{
		public ScreenControl Control { get; } = control;

		public bool Types { get; } = types;

		/// <summary>What a field types, or what a toggle or a select shows after the press.</summary>
		public string? Text { get; } = text;

		public Node Node { get; set; }

		public TimeSpan Start { get; set; }

		public TimeSpan Arrive { get; set; }

		public TimeSpan Click { get; set; }

		public List<TimeSpan> Characters { get; } = [];

		public TimeSpan Typed { get; set; }

		public TimeSpan Shows { get; set; }

		public TimeSpan After { get; set; }

		public TimeSpan End { get; set; }

		/// <summary>Each press of the Tab key on the way to the control, and the control the focus moves to.</summary>
		public List<(TimeSpan At, ScreenControl Control)> Tabs { get; } = [];

		/// <summary>Moves the times from the step's begin to <paramref name="begin"/>, scaled by <paramref name="factor"/>.</summary>
		public void Place(TimeSpan begin, double factor)
		{
			TimeSpan At(TimeSpan t) => begin + (factor == 1 ? t : TimeSpan.FromTicks((long)Math.Round(t.Ticks * factor)));
			(Start, Arrive, Click, Typed, Shows, After, End) = (At(Start), At(Arrive), At(Click), At(Typed), At(Shows), At(After), At(End));
			for (var i = 0; i < Characters.Count; i++)
			{
				Characters[i] = At(Characters[i]);
			}

			for (var i = 0; i < Tabs.Count; i++)
			{
				Tabs[i] = (At(Tabs[i].At), Tabs[i].Control);
			}
		}
	}

	/// <summary>
	/// The gaps between typed characters: each pair of gaps is <see cref="TypingMean"/> plus and minus the same share of
	/// <see cref="TypingSpread"/>, in an order the seed chooses, so a text's gaps keep the mean and the same source types
	/// the same way.
	/// </summary>
	private struct WalkRandom(uint seed)
	{
		private uint _state = (seed * 0x9E3779B9u) + 0x7F4A7C15u;
		private double _pair;

		/// <summary>The gap after the character at <paramref name="index"/>, of <paramref name="count"/> gaps.</summary>
		public double Gap(int index, int count)
		{
			if (index % 2 == 1)
			{
				return TypingMean - _pair;
			}

			if (index + 1 >= count)
			{
				return TypingMean;
			}

			var spread = Math.Round(Next() * TypingSpread, 3);
			_pair = Next() < 0.5 ? spread : -spread;
			return TypingMean + _pair;
		}

		private double Next()
		{
			_state ^= _state << 13;
			_state ^= _state >> 17;
			_state ^= _state << 5;
			return _state / 4294967296.0;
		}
	}
}
