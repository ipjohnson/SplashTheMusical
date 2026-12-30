// Upstream: @zenuml/core 3.50.1 src/svg/icons.ts, src/assets/actor.svg, src/assets/Robustness_Diagram_*.svg,
// src/svg/components/return.ts and src/svg/components/fragment.ts
using System.Collections.Frozen;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Diagrams.ZenUml;

internal sealed class ZenUmlIconPath(string d, double? strokeWidth)
{
	/// <summary>The path data.</summary>
	public string D { get; } = d;

	/// <summary>The path's <c>stroke-width</c> in the icon's units, or <c>null</c> for 1.</summary>
	public double? StrokeWidth { get; } = strokeWidth;
}

/// <summary>An icon's viewBox size and its paths, each stroked in <c>currentColor</c> and not filled.</summary>
internal sealed class ZenUmlIcon(double width, double height, ZenUmlIconPath[] paths)
{
	public double Width { get; } = width;

	public double Height { get; } = height;

	public ZenUmlIconPath[] Paths { get; } = paths;
}

/// <summary>The icons of <c>icons.ts</c> STM draws, and the icons of a self return and of the fragment kinds.</summary>
internal static class ZenUmlIcons
{
	/// <summary>The keys of <c>ICONS</c>: the annotators, lower-cased, that @zenuml/core draws an icon for.</summary>
	private static readonly FrozenSet<string> Keys = FrozenSet.Create(
		StringComparer.Ordinal, "actor", "database", "ec2", "lambda", "azurefunction", "sqs", "sns", "iam", "boundary", "control", "entity");

	private static readonly FrozenDictionary<string, ZenUmlIcon> Drawn = new Dictionary<string, ZenUmlIcon>(StringComparer.Ordinal)
	{
		["actor"] = new(24, 24,
		[
			new("M15.5489 4.19771C15.5489 5.18773 15.1485 6.13721 14.4358 6.83726C13.7231 7.53731 12.7565 7.93058 11.7486 7.93058C10.7407 7.93058 9.77403 7.53731 9.06133 6.83726C8.34863 6.13721 7.94824 5.18773 7.94824 4.19771C7.94824 3.20768 8.34863 2.25822 9.06133 1.55818C9.77403 0.858126 10.7407 0.464844 11.7486 0.464844C12.7565 0.464844 13.7231 0.858126 14.4358 1.55818C15.1485 2.25822 15.5489 3.20768 15.5489 4.19771Z", null),
			new("M6.54883 11.2152L17.2025 11.2073M11.7471 8.06641V19.5806V8.06641ZM11.7471 19.4385L6.79789 23.5738L11.7471 19.4385ZM11.7551 19.4385L17.1864 23.3055L11.7551 19.4385Z", null),
		]),
		["boundary"] = new(101, 78,
		[
			new("M96.3563 39.4479C96.3563 48.4904 92.6755 57.1625 86.1237 63.5566C79.5718 69.9506 70.6856 73.5427 61.4199 73.5427C52.1541 73.5427 43.2679 69.9506 36.7161 63.5566C30.1642 57.1625 26.4834 48.4904 26.4834 39.4479C26.4834 30.147 30.1642 21.2271 36.7161 14.6504C43.2679 8.07366 52.1541 4.37891 61.4199 4.37891C70.6856 4.37891 79.5718 8.07366 86.1237 14.6504C92.6755 21.2271 96.3563 30.147 96.3563 39.4479V39.4479Z", 4),
			new("M27.3611 39.4482H3.93945", 4),
			new("M4.91504 4.37891V74.5168", 4),
		]),
		["control"] = new(77, 86,
		[
			new("M74.0149 46.8888C74.0149 51.5755 73.0918 56.2163 71.2983 60.5463C69.5048 64.8762 66.876 68.8105 63.562 72.1245C60.248 75.4385 56.3137 78.0673 51.9838 79.8608C47.6538 81.6543 43.013 82.5774 38.3263 82.5774C33.6396 82.5774 28.9988 81.6543 24.6689 79.8608C20.3389 78.0673 16.4046 75.4385 13.0907 72.1245C9.77666 68.8105 7.14785 64.8762 5.35433 60.5463C3.56081 56.2163 2.6377 51.5755 2.6377 46.8888C2.6377 42.2021 3.56081 37.5613 5.35433 33.2314C7.14785 28.9014 9.77666 24.9671 13.0907 21.6532C16.4046 18.3392 20.3389 15.7104 24.6689 13.9168C28.9988 12.1233 33.6396 11.2002 38.3263 11.2002C43.013 11.2002 47.6538 12.1233 51.9838 13.9168C56.3137 15.7104 60.248 18.3392 63.562 21.6532C66.876 24.9671 69.5048 28.9014 71.2983 33.2314C73.0918 37.5613 74.0149 42.2021 74.0149 46.8888V46.8888Z", 4.98203),
			new("M47.5352 2.30371L37.5352 11.5001L47.5352 20.6966", 6),
		]),
		["entity"] = new(77, 80,
		[
			new("M74.0149 38.8888C74.0149 43.5755 73.0918 48.2163 71.2983 52.5463C69.5048 56.8762 66.876 60.8105 63.562 64.1245C60.248 67.4385 56.3137 70.0673 51.9838 71.8608C47.6538 73.6543 43.013 74.5774 38.3263 74.5774C33.6396 74.5774 28.9988 73.6543 24.6689 71.8608C20.3389 70.0673 16.4046 67.4385 13.0907 64.1245C9.77666 60.8105 7.14785 56.8762 5.35433 52.5463C3.56081 48.2163 2.6377 43.5755 2.6377 38.8888C2.6377 34.2021 3.56081 29.5613 5.35433 25.2314C7.14785 20.9014 9.77666 16.9671 13.0907 13.6532C16.4046 10.3392 20.3389 7.71035 24.6689 5.91683C28.9988 4.12331 33.6396 3.2002 38.3263 3.2002C43.013 3.2002 47.6538 4.12331 51.9838 5.91683C56.3137 7.71035 60.248 10.3392 63.562 13.6532C66.876 16.9671 69.5048 20.9014 71.2983 25.2314C73.0918 29.5613 74.0149 34.2021 74.0149 38.8888V38.8888Z", 4.98203),
			new("M2.69922 75.4727L75.6992 75.5154", 4),
		]),
	}.ToFrozenDictionary(StringComparer.Ordinal);

	/// <summary>The circular arrow of <c>renderSelfReturn</c>, in a 512 by 512 box.</summary>
	public static readonly string[] SelfReturn = BuildSelfReturn();

	private static string[] BuildSelfReturn() =>
	[
		"M256 0C114.84 0 0 114.84 0 256s114.84 256 256 256 256-114.84 256-256S397.16 0 256 0Zm0 469.33c-117.63 0-213.33-95.7-213.33-213.33S138.37 42.67 256 42.67 469.33 138.37 469.33 256 373.63 469.33 256 469.33Z",
		"M288 192h-87.16l27.58-27.58a21.33 21.33 0 1 0-30.17-30.17l-64 64a21.33 21.33 0 0 0 0 30.17l64 64a21.33 21.33 0 0 0 30.17-30.17l-27.58-27.58H288a53.33 53.33 0 0 1 0 106.67h-32a21.33 21.33 0 0 0 0 42.66h32a96 96 0 0 0 0-192Z",
	];

	/// <summary><c>getIcon</c>: whether @zenuml/core draws an icon for the annotator, which moves the label.</summary>
	public static bool Has(string? type) => type is not null && Keys.Contains(type.ToLowerInvariant());

	/// <summary>The icon STM draws for the annotator, or <c>null</c>.</summary>
	public static ZenUmlIcon? Get(string? type) => type is not null && Drawn.TryGetValue(type.ToLowerInvariant(), out var icon) ? icon : null;

	/// <summary><c>getFragmentIcon</c>: the icon of the fragment's kind in a 20 by 24 box at <paramref name="x"/>, <paramref name="y"/>.</summary>
	public static void WriteFragmentIcon(SvgWriter svg, string kind, double x, double y)
	{
		svg.StartElement("svg");
		svg.WriteAttribute("x", x);
		svg.WriteAttribute("y", y);
		svg.WriteAttribute("width", "20");
		svg.WriteAttribute("height", "24");
		switch (kind)
		{
			case "loop":
				Filled(svg, "0 0 1024 1024", "M960 101.84l-896.002.002c-35.344 0-64 28.656-64 64v576c0 35.36 28.656 64 64 64h160c20.496 0 32-26.32 32-31.984v-.016c0-5.824-10.88-32.416-32-32.416h-120.96c-21.376 0-38.72-17.344-38.72-38.72V206.002c0-21.391 17.328-38.72 38.72-38.72l818.272-1.007c21.376 0 38.72 17.328 38.72 38.72V702.69c0 21.376-17.344 38.72-38.72 38.72H518.142l75.984-68.912c9.344-8.944 12.369-23.408 3.025-32.336l-5.472-8.064c-9.376-8.945-24.496-8.945-33.84 0L428.111 750.53c-.192.16-.368.224-.528.368l-8.48 8.096c-4.672 4.431-7.008 10.335-6.976 16.223-.032 5.904 2.288 11.777 6.977 16.288l8.48 8.096c.16.16.368.192.528.336L555.84 915.44c9.344 8.944 24.464 8.944 33.84 0l5.472-8.065c9.344-8.944 6.32-23.44-3.025-32.368l-77.135-69.168H960c35.343 0 64-28.64 64-64v-576c0-35.344-28.657-64-64-64z");
				break;
			case "opt":
				svg.WriteAttribute("viewBox", "0 0 24 24");
				svg.WriteAttribute("fill", "none");
				svg.StartElement("circle");
				svg.WriteAttribute("cx", "12");
				svg.WriteAttribute("cy", "12");
				svg.WriteAttribute("r", "7");
				svg.WriteAttribute("stroke", "#000");
				svg.WriteAttribute("stroke-width", "1.5");
				svg.WriteAttribute("stroke-dasharray", "3 2");
				svg.WriteAttribute("stroke-linecap", "round");
				svg.EndElement();
				break;
			case "par":
				Stroked(svg, "M5 10H19", "M5 14H19");
				break;
			case "critical":
				Stroked(svg, "M12 5L19 12L12 19L5 12L12 5Z", "M12 9V13", "M12 15V15.5");
				break;
			case "tcf":
				Filled(svg, "0 0 76 76", "M 26,22.0001L 27,21.9998L 27,27L 26.0001,27.0003C 23.2386,27.0003 21.0001,29.2389 21.0001,32.0003L 21,46.0002C 21,48.7616 23.2386,51.0002 25.9999,51.0002L 27,51.0002L 27,47L 33.75,53.5L 27,60L 27,56L 26,56C 20.4771,56 16,51.5229 16,46L 16,32.0001C 16,26.4773 20.4771,22.0001 26,22.0001 Z M 33,27L 59,27L 59,32L 33,32L 33,27 Z M 36,35L 59,35L 59,40L 36,40L 36,35 Z M 33,43L 59,43L 59,48L 33,48L 33,43 Z");
				break;
			case "ref":
				Stroked(svg, "M10 6H18C19.1046 6 20 6.89543 20 8V16C20 17.1046 19.1046 18 18 18H10", "M10 6L6 12L10 18");
				break;
			case "section":
				Filled(svg, "0 0 15 15", "M2 1.5C2 1.77614 1.77614 2 1.5 2C1.22386 2 1 1.77614 1 1.5C1 1.22386 1.22386 1 1.5 1C1.77614 1 2 1.22386 2 1.5ZM2 5L2 10H13V5H2ZM2 4C1.44772 4 1 4.44772 1 5V10C1 10.5523 1.44772 11 2 11H13C13.5523 11 14 10.5523 14 10V5C14 4.44772 13.5523 4 13 4H2ZM1.5 14C1.77614 14 2 13.7761 2 13.5C2 13.2239 1.77614 13 1.5 13C1.22386 13 1 13.2239 1 13.5C1 13.7761 1.22386 14 1.5 14ZM4 1.5C4 1.77614 3.77614 2 3.5 2C3.22386 2 3 1.77614 3 1.5C3 1.22386 3.22386 1 3.5 1C3.77614 1 4 1.22386 4 1.5ZM3.5 14C3.77614 14 4 13.7761 4 13.5C4 13.2239 3.77614 13 3.5 13C3.22386 13 3 13.2239 3 13.5C3 13.7761 3.22386 14 3.5 14ZM6 1.5C6 1.77614 5.77614 2 5.5 2C5.22386 2 5 1.77614 5 1.5C5 1.22386 5.22386 1 5.5 1C5.77614 1 6 1.22386 6 1.5ZM5.5 14C5.77614 14 6 13.7761 6 13.5C6 13.2239 5.77614 13 5.5 13C5.22386 13 5 13.2239 5 13.5C5 13.7761 5.22386 14 5.5 14ZM8 1.5C8 1.77614 7.77614 2 7.5 2C7.22386 2 7 1.77614 7 1.5C7 1.22386 7.22386 1 7.5 1C7.77614 1 8 1.22386 8 1.5ZM7.5 14C7.77614 14 8 13.7761 8 13.5C8 13.2239 7.77614 13 7.5 13C7.22386 13 7 13.2239 7 13.5C7 13.7761 7.22386 14 7.5 14ZM10 1.5C10 1.77614 9.77614 2 9.5 2C9.22386 2 9 1.77614 9 1.5C9 1.22386 9.22386 1 9.5 1C9.77614 1 10 1.22386 10 1.5ZM9.5 14C9.77614 14 10 13.7761 10 13.5C10 13.2239 9.77614 13 9.5 13C9.22386 13 9 13.2239 9 13.5C9 13.7761 9.22386 14 9.5 14ZM12 1.5C12 1.77614 11.7761 2 11.5 2C11.2239 2 11 1.77614 11 1.5C11 1.22386 11.2239 1 11.5 1C11.7761 1 12 1.22386 12 1.5ZM11.5 14C11.7761 14 12 13.7761 12 13.5C12 13.2239 11.7761 13 11.5 13C11.2239 13 11 13.2239 11 13.5C11 13.7761 11.2239 14 11.5 14ZM14 1.5C14 1.77614 13.7761 2 13.5 2C13.2239 2 13 1.77614 13 1.5C13 1.22386 13.2239 1 13.5 1C13.7761 1 14 1.22386 14 1.5ZM13.5 14C13.7761 14 14 13.7761 14 13.5C14 13.2239 13.7761 13 13.5 13C13.2239 13 13 13.2239 13 13.5C13 13.7761 13.2239 14 13.5 14Z", evenOdd: true);
				break;
			default:
				Stroked(svg, "M12 8L20 12L12 16L4 12L12 8Z");
				break;
		}

		svg.EndElement();
	}

	private static void Filled(SvgWriter svg, string viewBox, string d, bool evenOdd = false)
	{
		svg.WriteAttribute("viewBox", viewBox);
		svg.WriteAttribute("fill", "#000");
		svg.WriteAttribute("stroke", "none");
		svg.StartElement("path");
		// The upstream icon also sets clip-rule, which draws nothing outside a clipPath and which the attribute output refuses.
		if (evenOdd)
		{
			svg.WriteAttribute("fill-rule", "evenodd");
		}

		svg.WriteAttribute("d", d);
		svg.EndElement();
	}

	private static void Stroked(SvgWriter svg, params ReadOnlySpan<string> paths)
	{
		svg.WriteAttribute("viewBox", "0 0 24 24");
		svg.WriteAttribute("fill", "none");
		foreach (var d in paths)
		{
			svg.StartElement("path");
			svg.WriteAttribute("d", d);
			svg.WriteAttribute("stroke", "#000");
			svg.WriteAttribute("stroke-width", "1.5");
			svg.WriteAttribute("stroke-linecap", "round");
			svg.WriteAttribute("stroke-linejoin", "round");
			svg.EndElement();
		}
	}
}
