using SplashTheMusical.Rendering;

namespace SplashTheMusical.Animations;

/// <summary>What the animation of a diagram draws on it, and the layer and group each part of an element plays in.</summary>
internal readonly struct AnimationPlayers(AnimationStylesheet? sheet, StateDrawing? states, MessageDrawing? messages, IReadOnlySet<string>? scaled, bool recorded)
{
	public AnimationStylesheet? Sheet { get; } = sheet;

	public StateDrawing? States { get; } = states;

	public MessageDrawing? Messages { get; } = messages;

	/// <summary>Whether any part needs the animation id of what is drawn.</summary>
	public bool Plays { get; } = recorded || sheet is not null || states is not null || messages is not null;

	/// <summary>Whether a track scales the element, so its group needs the box that the scale is about.</summary>
	public bool Scales(string element) => scaled is not null && scaled.Contains(element);

	/// <summary>Starts the layer and the group of an element, and returns whether the element has a group.</summary>
	public bool Start(SvgWriter svg, string? element)
	{
		svg.BeginLayer(element ?? "");
		return AnimationStylesheet.StartGroup(svg, element is null ? null : Sheet?.ClassOf(element));
	}

	public static void End(SvgWriter svg, bool started)
	{
		AnimationStylesheet.EndGroup(svg, started);
		svg.EndLayer();
	}

	/// <summary>Starts a part of an element, such as a participant's lifeline, that fades with it, and that no paint and no scale of it is about.</summary>
	public bool StartFade(SvgWriter svg, string element)
	{
		svg.BeginLayer(element);
		svg.BeginEffect(apart: true);
		return AnimationStylesheet.StartGroup(svg, Sheet?.ClassOf(element, AnimationPart.Fade));
	}

	public static void EndFade(SvgWriter svg, bool started)
	{
		AnimationStylesheet.EndGroup(svg, started);
		svg.EndEffect(apart: true);
		svg.EndLayer();
	}
}
