using SplashTheMusical.Animations;
using SplashTheMusical.Text;

namespace SplashTheMusical.Mockups;

/// <summary>
/// The controls of a mockup that <c>walk</c>, <c>type</c> and <c>press</c> visit, as the section A walk of docs/mockup.md
/// gives them: the <c>input</c>, <c>select</c>, <c>textarea</c>, <c>button</c> and <c>a</c> elements of each state in
/// document order, which is the order of the Tab key. Where each is drawn comes from a layout of the source in STM's
/// default text measure with every state stacked, as an animated render draws them, so a step's times are the same
/// wherever the source is read. The file is outside the type's swim unit.
/// </summary>
internal static class MockupWalk
{
	/// <summary>The id of the layer of the pointer a walk moves.</summary>
	public const string PointerId = "pointer";

	/// <summary>The id of the layer of the focus ring of the control with the animation id <paramref name="controlId"/>.</summary>
	public static string RingId(string controlId) => controlId + "~ring-0";

	/// <summary>Whether an element of <paramref name="tag"/> is a control the Tab key stops at.</summary>
	public static bool IsControl(string tag) => tag is "input" or "select" or "textarea" or "button" or "a";

	/// <summary>The controls of <paramref name="document"/>, which <paramref name="scope"/> names, in each state's Tab order.</summary>
	public static ScreenWalk Of(MockupDocument document, AnimationScope scope, ResourceLimits limits)
	{
		ArgumentNullException.ThrowIfNull(document);
		ArgumentNullException.ThrowIfNull(scope);
		HashSet<string>? names = null;
		if (document.States.Count > 0)
		{
			names = new HashSet<string>(StringComparer.Ordinal);
			foreach (var state in document.States)
			{
				names.Add(state.Name);
			}
		}

		var context = new MockupRenderContext(Checkpoint.Start(limits, CancellationToken.None), TextMeasurer.Default, "stm", null, null)
		{
			Limits = limits,
			Shown = names,
		};
		var layout = MockupLayoutStep.Run(document, context);
		var controls = new List<ScreenControl>();
		foreach (var frame in layout.Frames)
		{
			var state = frame.State is { } named ? document.States.IndexOf(named) : 0;
			var words = 0;
			Visit(frame.Root, 0, 0);

			void Visit(MockupNode node, double originX, double originY)
			{
				if (node.Box.Hidden || node.Run >= 0)
				{
					return;
				}

				var (x, y) = node.Element is null ? (originX, originY) : MockupRenderer.Origin(node, originX, originY);
				if (node.Element is { } element)
				{
					var kind = KindOf(element);
					if (kind is null)
					{
						words += Words(MockupAnimation.OwnText(element));
					}
					else if (scope.Find(MockupAnimation.IdOf(node, frame.Prefix)) is { } scoped)
					{
						var box = node.Box;
						controls.Add(new ScreenControl(scoped, kind.Value, ValueOf(element, kind.Value), Math.Max(0, state), x + (box.BoxWidth / 2), y + (box.BoxHeight / 2), box.BoxWidth, words)
						{
							Password = element.Type == "password",
							Primary = element.Classes.Contains("primary"),
							Disabled = element.Classes.Contains("disabled"),
							Placeholder = !string.IsNullOrEmpty(element.Placeholder),
						});
					}

					// A select's options are what it shows and not boxes.
					if (element.Tag == "select")
					{
						return;
					}
				}

				foreach (var child in node.Children)
				{
					Visit(child, x, y);
				}
			}
		}

		return new ScreenWalk(controls, layout.CanvasWidth, layout.CanvasHeight);
	}

	/// <summary>
	/// Whether the walk of <paramref name="document"/>'s default state would type a value: whether a field or a
	/// textarea the state draws has a <c>value</c> and not the class <c>disabled</c>.
	/// </summary>
	public static bool Types(MockupDocument document)
	{
		ArgumentNullException.ThrowIfNull(document);
		var slug = document.States.Count > 0 ? document.States[0].Slug : null;
		return Any(document.Drawn, null);

		bool Any(List<MockupElement> children, MockupElement? parent)
		{
			for (var i = 0; i < children.Count; i++)
			{
				var element = children[i];
				if ((slug is not null && element.In is { } shown && !shown.Contains(slug))
					|| (element.Tag == "dialog" && !element.Open)
					|| (parent is { Tag: "details", Open: false } && i > 0))
				{
					continue;
				}

				if (KindOf(element) is ScreenControlKind.Field or ScreenControlKind.Area
					&& !string.IsNullOrEmpty(element.Value)
					&& !element.Classes.Contains("disabled"))
				{
					return true;
				}

				if (element.Tag != "select" && Any(element.Children, element))
				{
					return true;
				}
			}

			return false;
		}
	}

	private static ScreenControlKind? KindOf(MockupElement element) => element.Tag switch
	{
		"input" when element.IsToggle => ScreenControlKind.Toggle,
		"input" => ScreenControlKind.Field,
		"textarea" => ScreenControlKind.Area,
		"select" => ScreenControlKind.Select,
		"button" => ScreenControlKind.Button,
		"a" => ScreenControlKind.Link,
		_ => null,
	};

	/// <summary>The text a field types, the option a select shows when it has a value, <c>on</c> for a checked toggle, or <c>null</c>.</summary>
	private static string? ValueOf(MockupElement element, ScreenControlKind kind) => kind switch
	{
		ScreenControlKind.Field or ScreenControlKind.Area => string.IsNullOrEmpty(element.Value) ? null : element.Value,
		ScreenControlKind.Toggle => element.Checked ? "on" : null,
		ScreenControlKind.Select when !string.IsNullOrEmpty(element.Value) || element.Children.Exists(static option => option.Selected) => MockupRenderer.ShownText(element),
		_ => null,
	};

	/// <summary>The words of <paramref name="text"/>, each a run of characters other than white space.</summary>
	public static int Words(string text)
	{
		var count = 0;
		var inWord = false;
		foreach (var c in text)
		{
			var letter = !char.IsWhiteSpace(c);
			count += letter && !inWord ? 1 : 0;
			inWord = letter;
		}

		return count;
	}
}
