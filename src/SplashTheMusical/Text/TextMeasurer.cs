namespace SplashTheMusical.Text;

/// <summary>The measurer STM uses when the host supplies none.</summary>
public static class TextMeasurer
{
	public static ITextMeasurer Default => DefaultTextMeasurer.Instance.Measurer;
}

/// <summary>Holds the measurer of <see cref="TextMeasurer.Default"/>, so <see cref="FontTableTextMeasurer"/> keeps no static state.</summary>
internal sealed class DefaultTextMeasurer
{
	public static DefaultTextMeasurer Instance { get; } = new();

	public FontTableTextMeasurer Measurer { get; } = new();
}
