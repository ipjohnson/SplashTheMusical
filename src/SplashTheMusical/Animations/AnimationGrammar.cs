using System.Globalization;
using SplashTheMusical.Rendering;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Animations;

/// <summary>
/// A time of an animation block: <see cref="Offset"/> from the start of the cycle, or from the begin or end of the
/// track <see cref="Track"/> names.
/// </summary>
internal readonly struct AnimationTime(string? track, bool end, TimeSpan offset)
{
	public string? Track { get; } = track;

	public bool End { get; } = end;

	public TimeSpan Offset { get; } = offset;
}

/// <summary>The grammar of an animation block's durations, times, eases and colours, read without a regex.</summary>
internal static class AnimationGrammar
{
	private const decimal TicksPerSecond = TimeSpan.TicksPerSecond;
	private const decimal TicksPerMillisecond = TimeSpan.TicksPerMillisecond;

	/// <summary>Seconds such as <c>0.5s</c>, or milliseconds such as <c>500ms</c>.</summary>
	public static bool TryDuration(ReadOnlySpan<char> text, out TimeSpan duration)
	{
		duration = default;
		decimal perUnit;
		if (text.EndsWith("ms", StringComparison.Ordinal))
		{
			perUnit = TicksPerMillisecond;
			text = text[..^2];
		}
		else if (text.EndsWith('s'))
		{
			perUnit = TicksPerSecond;
			text = text[..^1];
		}
		else
		{
			return false;
		}

		var digits = 0;
		while (digits < text.Length && char.IsAsciiDigit(text[digits]))
		{
			digits++;
		}

		if (digits == 0 || digits > 15)
		{
			return false;
		}

		if (digits < text.Length)
		{
			if (text[digits] != '.' || digits + 1 == text.Length)
			{
				return false;
			}

			for (var i = digits + 1; i < text.Length; i++)
			{
				if (!char.IsAsciiDigit(text[i]))
				{
					return false;
				}
			}
		}

		if (!decimal.TryParse(text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out var value))
		{
			return false;
		}

		var ticks = decimal.Round(value * perUnit, MidpointRounding.AwayFromZero);
		if (ticks > TimeSpan.MaxValue.Ticks)
		{
			return false;
		}

		duration = TimeSpan.FromTicks((long)ticks);
		return true;
	}

	/// <summary>
	/// A duration from the start of the cycle, or <c>name.begin</c> or <c>name.end</c> with an optional <c>+</c> or
	/// <c>-</c> and a duration, as SMIL's <c>begin</c> takes it.
	/// </summary>
	public static bool TryTime(string text, out AnimationTime time)
	{
		time = default;
		var span = text.AsSpan().Trim();
		if (TryDuration(span, out var absolute))
		{
			time = new AnimationTime(null, false, absolute);
			return true;
		}

		for (var dot = span.LastIndexOf('.'); dot > 0; dot = span[..dot].LastIndexOf('.'))
		{
			var rest = span[(dot + 1)..];
			bool end;
			if (rest.StartsWith("begin", StringComparison.Ordinal))
			{
				end = false;
				rest = rest["begin".Length..];
			}
			else if (rest.StartsWith("end", StringComparison.Ordinal))
			{
				end = true;
				rest = rest["end".Length..];
			}
			else
			{
				continue;
			}

			var name = span[..dot];
			if (name.ContainsAny(' ', '\t') || !TryOffset(rest, out var offset))
			{
				continue;
			}

			time = new AnimationTime(name.ToString(), end, offset);
			return true;
		}

		return false;
	}

	/// <summary>Nothing, or space, <c>+</c> or <c>-</c>, space and a duration.</summary>
	private static bool TryOffset(ReadOnlySpan<char> text, out TimeSpan offset)
	{
		offset = TimeSpan.Zero;
		text = text.Trim(" \t");
		if (text.IsEmpty)
		{
			return true;
		}

		var negative = text[0] == '-';
		if (!negative && text[0] != '+')
		{
			return false;
		}

		if (!TryDuration(text[1..].TrimStart(" \t"), out var duration))
		{
			return false;
		}

		offset = negative ? -duration : duration;
		return true;
	}

	/// <summary><c>linear</c>, <c>ease</c>, <c>ease-in</c>, <c>ease-out</c>, <c>ease-in-out</c> or <c>cubic-bezier(x1, y1, x2, y2)</c> with x1 and x2 from 0 to 1.</summary>
	public static bool TryEase(string text, out AnimationEase ease)
	{
		ease = AnimationEase.Linear;
		switch (text.Trim())
		{
			case "linear":
				return true;
			case "ease":
				ease = AnimationEase.Ease;
				return true;
			case "ease-in":
				ease = AnimationEase.EaseIn;
				return true;
			case "ease-out":
				ease = AnimationEase.EaseOut;
				return true;
			case "ease-in-out":
				ease = AnimationEase.EaseInOut;
				return true;
		}

		var span = text.AsSpan().Trim();
		if (!span.StartsWith("cubic-bezier(", StringComparison.Ordinal) || !span.EndsWith(')'))
		{
			return false;
		}

		span = span["cubic-bezier(".Length..^1];
		Span<double> values = stackalloc double[4];
		for (var i = 0; i < 4; i++)
		{
			var comma = span.IndexOf(',');
			if ((comma < 0) != (i == 3))
			{
				return false;
			}

			var part = (comma < 0 ? span : span[..comma]).Trim(" \t");
			if (!TryNumber(part, out values[i]))
			{
				return false;
			}

			span = comma < 0 ? default : span[(comma + 1)..];
		}

		if (values[0] is < 0 or > 1 || values[2] is < 0 or > 1)
		{
			return false;
		}

		ease = new AnimationEase(values[0], values[1], values[2], values[3]);
		return true;
	}

	/// <summary>An optional <c>-</c>, digits, and an optional <c>.</c> with digits.</summary>
	private static bool TryNumber(ReadOnlySpan<char> text, out double value)
	{
		value = 0;
		var start = text.StartsWith('-') ? 1 : 0;
		var digits = start;
		while (digits < text.Length && char.IsAsciiDigit(text[digits]))
		{
			digits++;
		}

		if (digits == start)
		{
			return false;
		}

		if (digits < text.Length)
		{
			if (text[digits] != '.' || digits + 1 == text.Length)
			{
				return false;
			}

			for (var i = digits + 1; i < text.Length; i++)
			{
				if (!char.IsAsciiDigit(text[i]))
				{
					return false;
				}
			}
		}

		return double.TryParse(text, NumberStyles.AllowLeadingSign | NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out value)
			&& double.IsFinite(value);
	}

	/// <summary>
	/// <c>inherit</c>, or a colour as a site config's theme variable takes it: the stylesheet's grammar must take it and
	/// khroma must read it. The value is <c>#rrggbb</c>, or <c>#rrggbbaa</c> when it is not opaque.
	/// </summary>
	public static bool TryColor(string text, out string color)
	{
		color = "";
		var trimmed = text.Trim();
		if (trimmed == AnimationColor.InheritValue)
		{
			color = AnimationColor.InheritValue;
			return true;
		}

		if (trimmed.Length == 0
			|| CssDeclaration.FromTheme("fill", trimmed) is null
			|| !Khroma.TryRgba(trimmed, out var r, out var g, out var b, out var a))
		{
			return false;
		}

		color = a >= 1
			? $"#{Channel(r)}{Channel(g)}{Channel(b)}"
			: $"#{Channel(r)}{Channel(g)}{Channel(b)}{Channel(a * 255)}";
		return true;

		static string Channel(double value) =>
			((int)Math.Round(Math.Clamp(value, 0, 255), MidpointRounding.AwayFromZero)).ToString("x2", CultureInfo.InvariantCulture);
	}

	/// <summary>A meter's value, <c>&lt;filled&gt;/&lt;slots&gt;</c> in whole numbers, with spaces around the slash allowed, such as <c>6/8</c>.</summary>
	public static bool TryMeter(string text, out int filled, out int slots)
	{
		filled = 0;
		slots = 0;
		var span = text.AsSpan().Trim();
		var slash = span.IndexOf('/');
		return slash > 0
			&& Whole(span[..slash].TrimEnd(), out filled)
			&& Whole(span[(slash + 1)..].TrimStart(), out slots);

		static bool Whole(ReadOnlySpan<char> digits, out int value)
		{
			value = 0;
			if (digits.Length is 0 or > 6)
			{
				return false;
			}

			foreach (var c in digits)
			{
				if (!char.IsAsciiDigit(c))
				{
					return false;
				}

				value = (value * 10) + (c - '0');
			}

			return true;
		}
	}

	/// <summary>A time as a message writes it, such as <c>1.5s</c>.</summary>
	public static string Seconds(TimeSpan time) =>
		time.TotalSeconds.ToString("0.###", CultureInfo.InvariantCulture) + "s";

	/// <summary>A time to the tick, as an expansion writes it, such as <c>0.4s</c>, which <see cref="TryDuration"/> reads back as the same time.</summary>
	public static string ExactSeconds(TimeSpan time) =>
		(time.Ticks / TicksPerSecond).ToString("0.#######", CultureInfo.InvariantCulture) + "s";
}
