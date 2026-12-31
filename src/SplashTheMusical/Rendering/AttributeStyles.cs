using System.Globalization;
using SplashTheMusical.Themes;

namespace SplashTheMusical.Rendering;

/// <summary>
/// The styles of the attribute output. It holds a document's rules, matches each element against them, resolves the
/// cascade as CSS does, and gives the attributes that draw the element as the stylesheet would.
/// </summary>
/// <remarks>
/// <c>!important</c> wins, then the higher specificity, then the later rule and declaration. A presentation attribute
/// the renderer wrote ranks below every rule. The inherited values a viewer derives from the attributes are tracked
/// per element, so a colour's alpha, a <c>currentColor</c>, an <c>em</c> or a <c>bolder</c> is written as the value
/// it computes to, and a <c>stroke-dashoffset</c> is folded into the dash array.
/// </remarks>
internal sealed class AttributeStyles
{
	private const int PropertyCount = (int)Property.StopOpacity + 1;

	private static ComputedStyle Initial => ComputedStyle.Initial;

	// The inherited properties whose written value is the value the cascade gives, as Outputs converts it. font-family
	// is not written: SvgWriter writes SvgOutput.FontFamily on each text.
	private static readonly Property[] InheritedSimple =
	[
		Property.StrokeWidth, Property.StrokeLinecap, Property.StrokeLinejoin, Property.StrokeMiterlimit, Property.FillRule,
		Property.TextAnchor, Property.Visibility,
	];

	// Every inherited property the attribute output writes.
	private static readonly Property[] Inherited =
	[
		Property.Fill, Property.FillOpacity, Property.Stroke, Property.StrokeOpacity, Property.StrokeDasharray, Property.FontSize,
		Property.FontWeight, .. InheritedSimple,
	];

	/// <summary>
	/// The order the rules of each part of a stylesheet that <see cref="SetRules(string, CompiledRules[], IEnumerable{CssRule})"/>
	/// takes count from: the shared rules before the type's from 0, then the type's, the shared rules after them, the font
	/// rules and the document's own. Parts compiled apart keep the stylesheet's order this way, and a part holds fewer than
	/// 65,536 rules. The cascade packs an order in 20 bits.
	/// </summary>
	internal const int TypeOrder = 1 << 16;

	/// <inheritdoc cref="TypeOrder"/>
	internal const int AfterOrder = 2 << 16;

	/// <inheritdoc cref="TypeOrder"/>
	internal const int FontOrder = 3 << 16;

	/// <inheritdoc cref="TypeOrder"/>
	internal const int OwnOrder = 4 << 16;

	// Each cache holds results of pure functions of its key, kept from one render to the next by the SvgScratch that
	// holds this instance, and emptied when it grows past this many entries.
	private const int MaxCached = 4096;

	private CompiledRules[] _shared = [];
	private CompiledRules _own = CompiledRules.Empty;
	private readonly long[] _keys = new long[PropertyCount];
	private readonly string?[] _values = new string?[PropertyCount];
	private readonly string?[] _outputs = new string?[PropertyCount];
	private readonly Dictionary<string, string> _strings = new(StringComparer.Ordinal);
	private readonly Dictionary<NumberKey, string> _numbers = [];
	private readonly Dictionary<string, Paint> _paints = new(StringComparer.Ordinal);
	private readonly Dictionary<(string Value, string Suffix, string? After), string> _references = [];
	private readonly Dictionary<(string Value, double FontSize), (double[]? Dashes, string? Raw)> _dashes = [];
	private readonly Dictionary<(double[] Dashes, double Offset), string> _folded = [];
	private string _referencesId = string.Empty;
	private string _svgId = string.Empty;

	internal enum Property
	{
		Fill,
		FillOpacity,
		Stroke,
		StrokeOpacity,
		StrokeWidth,
		StrokeDasharray,
		StrokeDashoffset,
		StrokeLinecap,
		StrokeLinejoin,
		StrokeMiterlimit,
		FillRule,
		Opacity,
		FontFamily,
		FontSize,
		FontWeight,
		FontStyle,
		TextAnchor,
		TextDecoration,
		Display,
		Visibility,
		Color,
		StopColor,
		StopOpacity,
	}

	/// <summary>Drops the rules of the last document.</summary>
	public void Reset()
	{
		_shared = [];
		_own = CompiledRules.Empty;
		_svgId = string.Empty;
		Bound(_strings);
		Bound(_numbers);
		Bound(_paints);
		Bound(_references);
		if (_dashes.Count > MaxCached || _folded.Count > MaxCached)
		{
			_dashes.Clear();
			_folded.Clear();
		}

		static void Bound<TKey, TValue>(Dictionary<TKey, TValue> cache)
			where TKey : notnull
		{
			if (cache.Count > MaxCached)
			{
				cache.Clear();
			}
		}
	}

	/// <summary>Reads the document's style rules, as <see cref="CompiledRules.Compile"/> does.</summary>
	/// <exception cref="ArgumentException">A selector holds a form <see cref="CompiledSelector.Compile"/> does not read.</exception>
	public void SetRules(string svgId, IEnumerable<CssRule> rules)
	{
		SetId(svgId);
		_shared = [];
		_own = CompiledRules.Compile(rules);
	}

	/// <summary>
	/// Takes <paramref name="shared"/>, the parts of the stylesheet read once for many documents, counted from the orders
	/// of <see cref="TypeOrder"/>, and reads the document's own <paramref name="rules"/>, which follow them.
	/// </summary>
	/// <exception cref="ArgumentException">A selector holds a form <see cref="CompiledSelector.Compile"/> does not read.</exception>
	public void SetRules(string svgId, CompiledRules[] shared, IEnumerable<CssRule> rules)
	{
		SetId(svgId);
		_shared = shared;
		_own = rules is IReadOnlyCollection<CssRule> { Count: 0 } ? CompiledRules.Empty : CompiledRules.Compile(rules, OwnOrder);
	}

	// The references a cascade wrote name the SVG's id, so they are kept while the id stays.
	private void SetId(string svgId)
	{
		_svgId = svgId;
		if (_referencesId != svgId)
		{
			_references.Clear();
			_referencesId = svgId;
		}
	}

	/// <summary>
	/// Style rules read once for matching. Each selector goes to a list by the id, first class or type of its last
	/// compound, so an element is matched only against the selectors that can match it. A <c>CssKeyframesRule</c> and a
	/// <c>CssReducedMotionRule</c> are not kept, because the attribute output plays no animation. Once compiled it is not changed, so one instance serves any number of documents and threads.
	/// </summary>
	internal sealed class CompiledRules
	{
		private readonly Dictionary<string, List<Candidate>> _byId = new(StringComparer.Ordinal);
		private readonly Dictionary<string, List<Candidate>> _byClass = new(StringComparer.Ordinal);
		private readonly Dictionary<string, List<Candidate>> _byType = new(StringComparer.Ordinal);
		private readonly List<Candidate> _bySvgId = [];
		private readonly List<Candidate> _universal = [];
		private readonly List<Candidate> _root = [];

		private readonly Dictionary<string, List<Candidate>>.AlternateLookup<ReadOnlySpan<char>> _byIdSpan;
		private readonly Dictionary<string, List<Candidate>>.AlternateLookup<ReadOnlySpan<char>> _byClassSpan;

		private CompiledRules()
		{
			_byIdSpan = _byId.GetAlternateLookup<ReadOnlySpan<char>>();
			_byClassSpan = _byClass.GetAlternateLookup<ReadOnlySpan<char>>();
		}

		public static CompiledRules Empty { get; } = new();

		/// <summary>The order of the last style rule, which the rules that follow count on from.</summary>
		public int Order { get; private set; }

		/// <param name="order">The order of the style rule before the first of <paramref name="rules"/>.</param>
		/// <exception cref="ArgumentException">A selector holds a form <see cref="CompiledSelector.Compile"/> does not read.</exception>
		public static CompiledRules Compile(IEnumerable<CssRule> rules, int order = 0)
		{
			var compiled = new CompiledRules();
			compiled.Add(rules, order);
			return compiled;
		}

		/// <summary>Applies the candidates that can match <paramref name="element"/>.</summary>
		public void Cascade(AttributeStyles styles, CssElement element)
		{
			if (element.Parent is null)
			{
				styles.Apply(_root, element);
				return;
			}

			if (element.HasId)
			{
				if (_byId.Count > 0 && _byIdSpan.TryGetValue(element.Id, out var byId))
				{
					styles.Apply(byId, element);
				}

				if (_bySvgId.Count > 0)
				{
					styles.Apply(_bySvgId, element);
				}
			}

			if (_byClass.Count > 0)
			{
				for (var i = 0; i < element.ClassCount; i++)
				{
					if (_byClassSpan.TryGetValue(element.Class(i), out var byClass))
					{
						styles.Apply(byClass, element);
					}
				}
			}

			if (_byType.TryGetValue(element.Name, out var byType))
			{
				styles.Apply(byType, element);
			}

			styles.Apply(_universal, element);
		}

		private void Add(IEnumerable<CssRule> rules, int order)
		{
			foreach (var rule in rules)
			{
				if (rule is not CssStyleRule style)
				{
					continue;
				}

				order++;
				if (style.Declarations.Count == 0)
				{
					continue;
				}

				foreach (var selector in style.Selectors)
				{
					var compiled = CompiledSelector.Compile(selector);
					var candidate = new Candidate(compiled, style, order);
					if (compiled.Subject is not { } subject)
					{
						_root.Add(candidate);
					}
					else if (subject.Never)
					{
						continue;
					}
					else if (subject.Ids.Length > 0)
					{
						Add(_byId, subject.Ids[0], candidate);
					}
					else if (subject.SvgIdSuffixes.Length > 0)
					{
						_bySvgId.Add(candidate);
					}
					else if (subject.Classes.Length > 0)
					{
						Add(_byClass, subject.Classes[0], candidate);
					}
					else if (subject.Type is { } type)
					{
						Add(_byType, type, candidate);
					}
					else
					{
						_universal.Add(candidate);
					}
				}
			}

			Order = order;

			static void Add(Dictionary<string, List<Candidate>> lists, string key, Candidate candidate)
			{
				if (!lists.TryGetValue(key, out var list))
				{
					lists[key] = list = [];
				}

				list.Add(candidate);
			}
		}
	}

	/// <summary>
	/// Resolves <paramref name="element"/>, whose parent is resolved, and adds the attributes to write to
	/// <paramref name="output"/>: the renderer's own, with each styled one replaced by the value the cascade gives, then
	/// the styles the renderer did not write.
	/// </summary>
	/// <param name="clip">
	/// For an <c>svg</c> inside the root with a width and height, the box of its viewport in its content's coordinates,
	/// which a viewer clips the content to. Otherwise <c>null</c>.
	/// </param>
	/// <returns>The name to write, <c>g</c> for an <c>svg</c> inside the root.</returns>
	public string Resolve(CssElement element, ResolvedAttributes output, out ViewportClip? clip)
	{
		clip = null;
		Cascade(element);
		var parent = element.Parent?.Style ?? Initial;
		var style = Compute(parent, element.Document);
		element.Style = style;
		element.OwnsStyle = !ReferenceEquals(style, parent);
		Outputs(parent, style);
		var nested = element.Parent is not null && element.Name == "svg";

		// flutter_svg gives a group of opacity 0 to its children's fills alone, and draws their strokes and their own
		// opacities. It draws nothing of a group with display="none", as Chromium draws nothing of either.
		if ((nested || element.Name == "g") && _outputs[(int)Property.Opacity] == "0")
		{
			_outputs[(int)Property.Display] = "none";
		}

		for (var i = 0; i < element.AttributeCount; i++)
		{
			var name = element.AttributeName(i);
			if (PropertyOf(name) is { } property)
			{
				TakeOutput(output, property);
			}
			else if (SvgValues.AttributeOutputFoldedAttributes.Contains(name) || (nested && name is "x" or "y" or "width" or "height" or "viewBox" or "preserveAspectRatio" or "transform"))
			{
				// SvgWriter reads the folded attributes from the element: it draws markers and moves text. A nested svg's
				// viewport becomes a transform, because flutter_svg draws a nested svg as nothing.
			}
			else
			{
				output.Add(name, element.AttributeRange(i));
			}
		}

		for (var i = 0; i < PropertyCount; i++)
		{
			TakeOutput(output, (Property)i);
		}

		if (nested)
		{
			var transform = Viewport(element, out clip);
			if (transform is not null)
			{
				output.Add("transform", transform);
			}
		}

		return nested ? "g" : element.Name;
	}

	/// <summary>
	/// Adds the attributes that give an element drawn under <paramref name="context"/> the inherited values of
	/// <paramref name="style"/>: each one whose written value differs. A marker's shapes are drawn this way, because
	/// they inherit from the marker and not from the element that names it.
	/// </summary>
	public static void Restore(ComputedStyle style, ComputedStyle context, ResolvedAttributes output)
	{
		foreach (var property in Inherited)
		{
			if (style.Written(property) is { } value && value != context.Written(property))
			{
				output.Add(AttributeName(property), value);
			}
		}
	}

	private void TakeOutput(ResolvedAttributes output, Property property)
	{
		// stroke-dashoffset is folded into stroke-dasharray, the attribute output writes no color or font-style, and
		// SvgWriter writes the one font-family on each text.
		var text = property is Property.StrokeDashoffset or Property.Color or Property.FontStyle or Property.FontFamily ? null : _outputs[(int)property];
		if (text is not null)
		{
			output.Add(AttributeName(property), text);
			_outputs[(int)property] = null;
		}
	}

	private void Cascade(CssElement element)
	{
		Array.Fill(_keys, long.MinValue);
		Array.Clear(_values);
		for (var i = 0; i < element.AttributeCount; i++)
		{
			if (PropertyOf(element.AttributeName(i)) is { } property)
			{
				var value = Intern(element.AttributeValue(i));
				if (IsValid(property, value))
				{
					_keys[(int)property] = -1;
					_values[(int)property] = value;
				}
			}
		}

		foreach (var part in _shared)
		{
			part.Cascade(this, element);
		}

		_own.Cascade(this, element);
	}

	private void Apply(List<Candidate> candidates, CssElement element)
	{
		foreach (var candidate in candidates)
		{
			if (!candidate.Selector.Matches(element))
			{
				continue;
			}

			var declarations = candidate.Rule.Declarations;
			for (var i = 0; i < declarations.Count; i++)
			{
				var declaration = declarations[i];
				if (PropertyOf(declaration.Property) is not { } property || (declaration.ReferenceSuffix is null && !IsValid(property, declaration.Value)))
				{
					continue;
				}

				var key = (declaration.Important ? 1L << 56 : 0) | ((long)candidate.Selector.Specificity << 32) | ((long)candidate.Order << 12) | (uint)Math.Min(i, 4095);
				if (key > _keys[(int)property])
				{
					_keys[(int)property] = key;
					_values[(int)property] = declaration.ReferenceSuffix is null ? declaration.Value : Reference(declaration);
				}
			}
		}
	}

	/// <summary>The text as a string, the same one each time while the cache keeps it.</summary>
	internal string Intern(ReadOnlySpan<char> text)
	{
		var lookup = _strings.GetAlternateLookup<ReadOnlySpan<char>>();
		if (!lookup.TryGetValue(text, out var value))
		{
			value = text.ToString();
			_strings[value] = value;
		}

		return value;
	}

	private string Reference(CssDeclaration declaration)
	{
		var key = (declaration.Value, declaration.ReferenceSuffix!, declaration.After);
		if (!_references.TryGetValue(key, out var value))
		{
			value = string.Concat(declaration.Value, "url(#", _svgId, declaration.ReferenceSuffix, ")", declaration.After);
			_references[key] = value;
		}

		return value;
	}

	private double[]? CachedDashes(string value, double fontSize, out string? raw)
	{
		if (!_dashes.TryGetValue((value, fontSize), out var dashes))
		{
			dashes = (Dashes(value, fontSize, out var text), text);
			_dashes[(value, fontSize)] = dashes;
		}

		raw = dashes.Raw;
		return dashes.Dashes;
	}

	private string CachedFold(double[]? dashes, double offset)
	{
		if (dashes is null)
		{
			return FoldDashes(null, offset);
		}

		if (!_folded.TryGetValue((dashes, offset), out var text))
		{
			text = FoldDashes(dashes, offset);
			_folded[(dashes, offset)] = text;
		}

		return text;
	}

	/// <summary><see cref="CssText.Number"/>, kept for the next element that writes the same number.</summary>
	private string Number(double value)
	{
		if (!_numbers.TryGetValue(new NumberKey(value), out var text))
		{
			text = CssText.Number(value);
			_numbers[new NumberKey(value)] = text;
		}

		return text;
	}

	/// <summary>
	/// A number as a key of <see cref="_numbers"/>. It compares with <see cref="double.Equals(double)"/>, where NaN equals
	/// NaN and 0 equals -0, as a dictionary of doubles does in .NET and not in every target.
	/// </summary>
	private readonly record struct NumberKey(double Value);

	/// <summary><see cref="Paint.Parse"/>, kept for the next element with the same value when it does not name the current colour.</summary>
	private Paint ParsePaint(string value, Rgba color)
	{
		if (_paints.TryGetValue(value, out var paint))
		{
			return paint;
		}

		paint = Paint.Parse(value, color);
		if (!value.Contains("currentcolor", StringComparison.OrdinalIgnoreCase))
		{
			_paints[value] = paint;
		}

		return paint;
	}

	private string? Value(Property property) => _values[(int)property];

	// Whether the cascade set the property to something other than inherit, unset or revert, which leave it to the
	// parent as the viewer inherits it.
	private bool Specified(Property property) => Value(property) is { } value && !Inherits(value);

	private ComputedStyle Compute(ComputedStyle parent, CssDocument document)
	{
		// An element the cascade gives nothing inherits every value, so it shares its parent's style, which nothing
		// changes once computed.
		if (!AnySpecified())
		{
			return parent;
		}

		var style = document.Copy(parent);
		if (Specified(Property.Color))
		{
			var value = Value(Property.Color)!;
			style.Color = IsInitial(value) ? Rgba.Black
				: value.Equals("currentcolor", StringComparison.OrdinalIgnoreCase) ? parent.Color
				: Rgba.TryParse(value, out var color) ? color : parent.Color;
		}

		if (Specified(Property.FontSize))
		{
			var value = Value(Property.FontSize)!;
			style.FontSize = IsInitial(value) ? 16 : FontSize(value, parent.FontSize) ?? parent.FontSize;
		}

		if (Specified(Property.FontWeight))
		{
			var value = Value(Property.FontWeight)!;
			style.FontWeight = IsInitial(value) ? 400 : FontWeight(value, parent.FontWeight) ?? parent.FontWeight;
		}

		if (Specified(Property.Fill))
		{
			var value = Value(Property.Fill)!;
			style.Fill = IsInitial(value) ? Paint.Black : ParsePaint(value, style.Color);
		}

		if (Specified(Property.Stroke))
		{
			var value = Value(Property.Stroke)!;
			style.Stroke = IsInitial(value) ? Paint.None : ParsePaint(value, style.Color);
		}

		if (Specified(Property.FillOpacity))
		{
			var value = Value(Property.FillOpacity)!;
			style.FillOpacity = IsInitial(value) ? 1 : Alpha(value) ?? parent.FillOpacity;
		}

		if (Specified(Property.StrokeOpacity))
		{
			var value = Value(Property.StrokeOpacity)!;
			style.StrokeOpacity = IsInitial(value) ? 1 : Alpha(value) ?? parent.StrokeOpacity;
		}

		if (Specified(Property.StrokeDasharray))
		{
			var value = Value(Property.StrokeDasharray)!;
			string? raw = null;
			style.Dashes = IsInitial(value) ? null : CachedDashes(value, style.FontSize, out raw);
			style.DashText = raw;
		}

		if (Specified(Property.StrokeDashoffset))
		{
			var value = Value(Property.StrokeDashoffset)!;
			style.DashOffset = IsInitial(value) ? 0 : Length(value, style.FontSize) ?? parent.DashOffset;
		}

		// The copy holds the parent's written values, which stand while the values they are written from are the parent's.
		style.WrittenFill = style.Fill.Text;
		if (style.FillOpacity * style.Fill.Alpha != parent.FillOpacity * parent.Fill.Alpha)
		{
			style.WrittenFillOpacity = Number(style.FillOpacity * style.Fill.Alpha);
		}

		style.WrittenStroke = style.Stroke.Text;
		if (style.StrokeOpacity * style.Stroke.Alpha != parent.StrokeOpacity * parent.Stroke.Alpha)
		{
			style.WrittenStrokeOpacity = Number(style.StrokeOpacity * style.Stroke.Alpha);
		}

		if (style.DashText is not null || !ReferenceEquals(style.Dashes, parent.Dashes) || style.DashOffset != parent.DashOffset || parent.DashText is not null)
		{
			style.WrittenDashes = style.DashText ?? CachedFold(style.Dashes, style.DashOffset);
		}

		if (style.FontSize != parent.FontSize)
		{
			style.WrittenFontSize = Number(style.FontSize);
		}

		if (style.FontWeight != parent.FontWeight)
		{
			style.WrittenFontWeight = Number(style.FontWeight);
		}

		return style;
	}

	private bool AnySpecified()
	{
		foreach (var value in _values)
		{
			if (value is not null && !Inherits(value))
			{
				return true;
			}
		}

		return false;
	}

	// Each inherited value is written where the cascade set it, and where what the viewer would inherit differs from it.
	private void Outputs(ComputedStyle parent, ComputedStyle style)
	{
		Array.Clear(_outputs);
		Derived(Property.Fill, Specified(Property.Fill), style.WrittenFill, parent.WrittenFill);
		Derived(Property.FillOpacity, Specified(Property.FillOpacity), style.WrittenFillOpacity, parent.WrittenFillOpacity);
		Derived(Property.Stroke, Specified(Property.Stroke), style.WrittenStroke, parent.WrittenStroke);
		Derived(Property.StrokeOpacity, Specified(Property.StrokeOpacity), style.WrittenStrokeOpacity, parent.WrittenStrokeOpacity);
		Derived(Property.StrokeDasharray, Specified(Property.StrokeDasharray) || Specified(Property.StrokeDashoffset), style.WrittenDashes, parent.WrittenDashes);
		Derived(Property.FontSize, Specified(Property.FontSize), style.WrittenFontSize, parent.WrittenFontSize);
		if (Specified(Property.FontWeight) || style.WrittenFontWeight != parent.WrittenFontWeight)
		{
			_outputs[(int)Property.FontWeight] = Value(Property.FontWeight) is "normal" or "bold" ? Value(Property.FontWeight) : style.WrittenFontWeight;
		}

		Simple(Property.StrokeWidth, "1", static (styles, value, fontSize) => Length(value, fontSize) is { } width ? styles.Number(width) : value, style.FontSize);
		Simple(Property.StrokeLinecap, "butt", static (_, value, _) => value);
		Simple(Property.StrokeLinejoin, "miter", static (_, value, _) => value);
		Simple(Property.StrokeMiterlimit, "4", static (styles, value, _) => Alpha(value, clamp: false) is { } number ? styles.Number(number) : value);
		Simple(Property.FillRule, "nonzero", static (_, value, _) => value);
		Simple(Property.Opacity, "1", static (styles, value, _) => Alpha(value) is { } number ? styles.Number(number) : value);
		Simple(Property.TextAnchor, "start", static (_, value, _) => value);
		Simple(Property.TextDecoration, "none", static (_, value, _) => value);
		Simple(Property.Display, "inline", static (_, value, _) => value.Equals("none", StringComparison.OrdinalIgnoreCase) ? "none" : "inline");
		Simple(Property.Visibility, "visible", static (_, value, _) => value.Equals("collapse", StringComparison.OrdinalIgnoreCase) ? "hidden" : value);
		foreach (var property in InheritedSimple)
		{
			if (Specified(property))
			{
				style.SetWritten(property, _outputs[(int)property]);
			}
		}

		// flutter_svg reads a stroke-opacity only beside another stroke attribute, and drops it alone, as on sankey's links
		// group. The stroke the element inherits draws the same.
		if (_outputs[(int)Property.StrokeOpacity] is not null && _outputs[(int)Property.Stroke] is null && _outputs[(int)Property.StrokeWidth] is null
			&& _outputs[(int)Property.StrokeLinecap] is null && _outputs[(int)Property.StrokeLinejoin] is null
			&& _outputs[(int)Property.StrokeMiterlimit] is null && _outputs[(int)Property.StrokeDasharray] is null)
		{
			_outputs[(int)Property.Stroke] = style.WrittenStroke;
		}

		// stop-color and stop-opacity are not inherited, so an alpha goes to stop-opacity on the same element.
		var stopColor = Specified(Property.StopColor) ? ParsePaint(IsInitial(Value(Property.StopColor)!) ? "#000000" : Value(Property.StopColor)!, style.Color) : (Paint?)null;
		var stopOpacity = Specified(Property.StopOpacity) && !IsInitial(Value(Property.StopOpacity)!) ? Alpha(Value(Property.StopOpacity)!) ?? 1 : 1;
		if (stopColor is { } stop)
		{
			_outputs[(int)Property.StopColor] = stop.Text;
		}

		if (Specified(Property.StopOpacity) || stopColor is { Alpha: < 1 })
		{
			_outputs[(int)Property.StopOpacity] = Number(stopOpacity * (stopColor?.Alpha ?? 1));
		}

		void Derived(Property property, bool specified, string written, string inherited)
		{
			if (specified || written != inherited)
			{
				_outputs[(int)property] = written;
			}
		}

		void Simple(Property property, string? initial, Func<AttributeStyles, string, double, string> convert, double fontSize = 0)
		{
			if (Specified(property))
			{
				var value = Value(property)!;
				_outputs[(int)property] = IsInitial(value) ? initial : convert(this, value, fontSize);
			}
		}
	}

	// The transform that puts a nested svg's viewBox in its viewport, as preserveAspectRatio says, and the viewport in
	// the content's coordinates.
	private static string? Viewport(CssElement element, out ViewportClip? clip)
	{
		clip = null;
		var x = ParseNumber(element.AttributeText("x")) ?? 0;
		var y = ParseNumber(element.AttributeText("y")) ?? 0;
		var width = ParseNumber(element.AttributeText("width"));
		var height = ParseNumber(element.AttributeText("height"));
		var parts = new List<string>();
		if (element.AttributeText("transform") is { } own)
		{
			parts.Add(own);
		}

		var viewBox = element.AttributeText("viewBox");
		var box = viewBox?.Split([' ', ','], StringSplitOptions.RemoveEmptyEntries);
		if (box is { Length: 4 } && width is { } w && height is { } h
			&& ParseNumber(box[0]) is { } bx && ParseNumber(box[1]) is { } by && ParseNumber(box[2]) is { } bw and > 0 && ParseNumber(box[3]) is { } bh and > 0)
		{
			var aspect = (element.AttributeText("preserveAspectRatio") ?? "xMidYMid meet").Split(' ', StringSplitOptions.RemoveEmptyEntries);
			double sx = w / bw, sy = h / bh, tx = 0, ty = 0;
			if (aspect.Length > 0 && aspect[0].Length == 8)
			{
				sx = sy = aspect.Length > 1 && aspect[1] == "slice" ? Math.Max(sx, sy) : Math.Min(sx, sy);
				tx = Align(aspect[0].AsSpan(0, 4), w - (bw * sx));
				ty = Align(aspect[0].AsSpan(4), h - (bh * sy));
			}

			parts.Add(FormattableString.Invariant($"translate({JsNumber.ToString(x + tx - (bx * sx))}, {JsNumber.ToString(y + ty - (by * sy))}) scale({JsNumber.ToString(sx)}, {JsNumber.ToString(sy)})"));
			clip = new(bx - (tx / sx), by - (ty / sy), w / sx, h / sy);
		}
		else
		{
			if (x != 0 || y != 0)
			{
				parts.Add(FormattableString.Invariant($"translate({JsNumber.ToString(x)}, {JsNumber.ToString(y)})"));
			}

			if (width is { } w2 && height is { } h2)
			{
				clip = new(0, 0, w2, h2);
			}
		}

		return parts.Count == 0 ? null : string.Join(' ', parts);

		static double Align(ReadOnlySpan<char> align, double space) =>
			align.EndsWith("Mid", StringComparison.OrdinalIgnoreCase) ? space / 2 : align.EndsWith("Max", StringComparison.OrdinalIgnoreCase) ? space : 0;
	}

	// A browser drops a colour it cannot read, such as the quadrant chart's hsl(240, 100%, NaN%), so the value below it
	// in the cascade, or the inherited one, applies.
	private static bool IsValid(Property property, string value)
	{
		if (property is not (Property.Fill or Property.Stroke or Property.StopColor or Property.Color))
		{
			return true;
		}

		var text = value.Trim();
		return Inherits(text) || IsInitial(text) || text.Equals("none", StringComparison.OrdinalIgnoreCase)
			|| text.Equals("currentcolor", StringComparison.OrdinalIgnoreCase) || text.StartsWith("url(", StringComparison.Ordinal)
			|| Rgba.TryParse(text, out _);
	}

	private static bool Inherits(string value) =>
		value.Equals("inherit", StringComparison.OrdinalIgnoreCase) || value.Equals("unset", StringComparison.OrdinalIgnoreCase)
		|| value.Equals("revert", StringComparison.OrdinalIgnoreCase);

	private static bool IsInitial(string value) => value.Equals("initial", StringComparison.OrdinalIgnoreCase);

	private static double? ParseNumber(string? text) =>
		text is not null && double.TryParse(text.AsSpan().Trim(), NumberStyles.Float, CultureInfo.InvariantCulture, out var number) && double.IsFinite(number) ? number : null;

	// A number, or a percentage of 1.
	private static double? Alpha(string value, bool clamp = true)
	{
		var text = value.AsSpan().Trim();
		var percent = text.EndsWith('%');
		if (!double.TryParse(percent ? text[..^1] : text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number) || !double.IsFinite(number))
		{
			return null;
		}

		number = percent ? number / 100 : number;
		return clamp ? Math.Clamp(number, 0, 1) : number;
	}

	/// <summary>A length in pixels: a plain number, or one in an absolute unit, <c>em</c> or <c>rem</c>.</summary>
	internal static double? Length(ReadOnlySpan<char> value, double fontSize)
	{
		var text = value.Trim();
		var end = text.Length;
		while (end > 0 && char.IsAsciiLetter(text[end - 1]))
		{
			end--;
		}

		if (!double.TryParse(text[..end], NumberStyles.Float, CultureInfo.InvariantCulture, out var number) || !double.IsFinite(number))
		{
			return null;
		}

		var unit = text[end..];
		return unit.IsEmpty || Is(unit, "px") ? number
			: Is(unit, "em") ? number * fontSize
			: Is(unit, "rem") ? number * 16
			: Is(unit, "pt") ? number * 96 / 72
			: Is(unit, "pc") ? number * 16
			: Is(unit, "in") ? number * 96
			: Is(unit, "cm") ? number * 96 / 2.54
			: Is(unit, "mm") ? number * 96 / 25.4
			: Is(unit, "q") ? number * 96 / 101.6
			: null;

		static bool Is(ReadOnlySpan<char> unit, string name) => unit.Equals(name, StringComparison.OrdinalIgnoreCase);
	}

	private static double? FontSize(string value, double parent)
	{
		var text = value.Trim().ToLowerInvariant();
		if (text.EndsWith('%'))
		{
			return Alpha(text, clamp: false) is { } share ? share * parent : null;
		}

		return text switch
		{
			"xx-small" => 9,
			"x-small" => 10,
			"small" => 13,
			"medium" => 16,
			"large" => 18,
			"x-large" => 24,
			"xx-large" => 32,
			"xxx-large" => 48,
			"smaller" => parent / 1.2,
			"larger" => parent * 1.2,
			_ => Length(text, parent),
		};
	}

	// CSS Fonts 4's table of bolder and lighter.
	private static double? FontWeight(string value, double parent)
	{
		var text = value.Trim().ToLowerInvariant();
		return text switch
		{
			"normal" => 400,
			"bold" => 700,
			"bolder" => parent < 350 ? 400 : parent < 550 ? 700 : 900,
			"lighter" => parent < 550 ? 100 : parent < 750 ? 400 : 700,
			_ => ParseNumber(text) is { } number and >= 1 and <= 1000 ? number : null,
		};
	}

	// The lengths of a dash array, repeated to an even count, or null for none. A value with a length this does not
	// convert, such as a percentage, is kept as text in raw.
	private static double[]? Dashes(string value, double fontSize, out string? raw)
	{
		raw = null;
		if (value.Trim().Equals("none", StringComparison.OrdinalIgnoreCase))
		{
			return null;
		}

		var parts = value.Split([' ', ',', '\t', '\n', '\r', '\f'], StringSplitOptions.RemoveEmptyEntries);
		var dashes = new double[parts.Length % 2 == 0 ? parts.Length : parts.Length * 2];
		for (var i = 0; i < parts.Length; i++)
		{
			if (Length(parts[i], fontSize) is not { } length || length < 0)
			{
				raw = value;
				return null;
			}

			dashes[i] = length;
			if (dashes.Length > parts.Length)
			{
				dashes[i + parts.Length] = length;
			}
		}

		return parts.Length == 0 || Sum(dashes) == 0 ? null : dashes;
	}

	private static double Sum(double[] values)
	{
		var sum = 0.0;
		foreach (var value in values)
		{
			sum += value;
		}

		return sum;
	}

	/// <summary>
	/// The dash array that draws <paramref name="dashes"/> started at <paramref name="offset"/>, as one starting at 0.
	/// It is <c>none</c> when every gap is 0, because flutter_svg cannot draw some of those. It holds no 0, because
	/// flutter_svg draws a pattern that starts with an empty dash solid, and stops dashing where a segment of the path
	/// starts on an empty length.
	/// </summary>
	internal static string FoldDashes(double[]? dashes, double offset)
	{
		if (dashes is null)
		{
			return "none";
		}

		var gaps = false;
		for (var i = 1; i < dashes.Length; i += 2)
		{
			gaps |= dashes[i] > 0;
		}

		if (!gaps)
		{
			return "none";
		}

		var total = Sum(dashes);
		var start = ((offset % total) + total) % total;
		var lengths = new List<double>(dashes.Length + 2);
		if (start == 0)
		{
			lengths.AddRange(dashes);
		}
		else
		{
			var at = 0;
			var before = 0.0;
			while (before + dashes[at] <= start)
			{
				before += dashes[at++];
			}

			// A pattern that starts inside a gap starts with an empty dash, and one that starts inside a dash ends with
			// that dash's first part and an empty gap.
			var into = start - before;
			if (at % 2 == 1)
			{
				lengths.Add(0);
			}

			lengths.Add(dashes[at] - into);
			for (var i = 1; i < dashes.Length; i++)
			{
				lengths.Add(dashes[(at + i) % dashes.Length]);
			}

			lengths.Add(into);
			if (at % 2 == 0)
			{
				lengths.Add(0);
			}
		}

		WithoutZeros(lengths);
		var numbers = new string[lengths.Count];
		for (var i = 0; i < lengths.Count; i++)
		{
			numbers[i] = CssText.Number(lengths[i]);
		}

		return string.Join(',', numbers);
	}

	// An empty dash beside an empty gap draws nothing, so the two go. Each other 0 becomes a length too short to see, taken
	// from the length after it, or from the one before at the end, so every later dash starts where it did.
	private static void WithoutZeros(List<double> lengths)
	{
		const double Short = 0.001;
		for (var i = 0; i + 1 < lengths.Count;)
		{
			if (lengths[i] == 0 && lengths[i + 1] == 0)
			{
				lengths.RemoveRange(i, 2);
			}
			else
			{
				i++;
			}
		}

		for (var i = 0; i < lengths.Count; i++)
		{
			if (lengths[i] != 0)
			{
				continue;
			}

			var from = i + 1 < lengths.Count ? i + 1 : i - 1;
			var length = Math.Min(Short, lengths[from] / 2);
			lengths[i] = length;
			lengths[from] -= length;
		}
	}

	private static Property? PropertyOf(string name) => name switch
	{
		"fill" => Property.Fill,
		"fill-opacity" => Property.FillOpacity,
		"stroke" => Property.Stroke,
		"stroke-opacity" => Property.StrokeOpacity,
		"stroke-width" => Property.StrokeWidth,
		"stroke-dasharray" => Property.StrokeDasharray,
		"stroke-dashoffset" => Property.StrokeDashoffset,
		"stroke-linecap" => Property.StrokeLinecap,
		"stroke-linejoin" => Property.StrokeLinejoin,
		"stroke-miterlimit" => Property.StrokeMiterlimit,
		"fill-rule" => Property.FillRule,
		"opacity" => Property.Opacity,
		"font-family" => Property.FontFamily,
		"font-size" => Property.FontSize,
		"font-weight" => Property.FontWeight,
		"font-style" => Property.FontStyle,
		"text-anchor" => Property.TextAnchor,
		"text-decoration" => Property.TextDecoration,
		"display" => Property.Display,
		"visibility" => Property.Visibility,
		"color" => Property.Color,
		"stop-color" => Property.StopColor,
		"stop-opacity" => Property.StopOpacity,
		_ => null,
	};

	private static string AttributeName(Property property) => property switch
	{
		Property.Fill => "fill",
		Property.FillOpacity => "fill-opacity",
		Property.Stroke => "stroke",
		Property.StrokeOpacity => "stroke-opacity",
		Property.StrokeWidth => "stroke-width",
		Property.StrokeDasharray => "stroke-dasharray",
		Property.StrokeDashoffset => "stroke-dashoffset",
		Property.StrokeLinecap => "stroke-linecap",
		Property.StrokeLinejoin => "stroke-linejoin",
		Property.StrokeMiterlimit => "stroke-miterlimit",
		Property.FillRule => "fill-rule",
		Property.Opacity => "opacity",
		Property.FontFamily => "font-family",
		Property.FontSize => "font-size",
		Property.FontWeight => "font-weight",
		Property.FontStyle => "font-style",
		Property.TextAnchor => "text-anchor",
		Property.TextDecoration => "text-decoration",
		Property.Display => "display",
		Property.Visibility => "visibility",
		Property.Color => "color",
		Property.StopColor => "stop-color",
		_ => "stop-opacity",
	};

	private readonly struct Candidate(CompiledSelector selector, CssStyleRule rule, int order)
	{
		public CompiledSelector Selector { get; } = selector;

		public CssStyleRule Rule { get; } = rule;

		public int Order { get; } = order;
	}
}

/// <summary>A nested <c>svg</c>'s viewport in the coordinates of its content.</summary>
internal readonly struct ViewportClip(double x, double y, double width, double height)
{
	public double X { get; } = x;

	public double Y { get; } = y;

	public double Width { get; } = width;

	public double Height { get; } = height;
}

/// <summary>A colour's channels, from 0 to 255, and its alpha.</summary>
internal readonly struct Rgba(double r, double g, double b, double a)
{
	public double R { get; } = r;

	public double G { get; } = g;

	public double B { get; } = b;

	public double A { get; } = a;

	public static Rgba Black { get; } = new(0, 0, 0, 1);

	public static bool TryParse(string text, out Rgba color)
	{
		var ok = Khroma.TryRgba(text.Trim(), out var r, out var g, out var b, out var a);
		color = new(r, g, b, a);
		return ok;
	}

	/// <summary><c>#rrggbb</c>, without the alpha.</summary>
	public string Hex() => string.Create(CultureInfo.InvariantCulture, $"#{Channel(R):x2}{Channel(G):x2}{Channel(B):x2}");

	private static int Channel(double value) => (int)Math.Clamp(Math.Round(value, MidpointRounding.AwayFromZero), 0, 255);
}

/// <summary>A computed <c>fill</c> or <c>stroke</c>, as the attribute output writes it.</summary>
internal readonly struct Paint(string text, double alpha)
{
	public string Text { get; } = text;

	public double Alpha { get; } = alpha;

	public static Paint None { get; } = new("none", 1);

	public static Paint Black { get; } = new("#000000", 1);

	/// <summary>
	/// <c>none</c> and a <c>url()</c> as they are, <c>currentColor</c> as <paramref name="color"/>, and a colour khroma
	/// reads as hex with its alpha apart. Any other value is kept as it is.
	/// </summary>
	public static Paint Parse(string value, Rgba color)
	{
		var text = value.Trim();
		if (text.Equals("none", StringComparison.OrdinalIgnoreCase))
		{
			return None;
		}

		if (text.StartsWith("url(", StringComparison.Ordinal))
		{
			return new(text, 1);
		}

		var rgba = text.Equals("currentcolor", StringComparison.OrdinalIgnoreCase) ? color : Rgba.TryParse(text, out var parsed) ? parsed : (Rgba?)null;
		return rgba is { } c ? new(c.Hex(), Math.Clamp(c.A, 0, 1)) : new(text, 1);
	}
}

/// <summary>The inherited values of an element that the attribute output derives attributes from.</summary>
internal sealed class ComputedStyle
{
	/// <summary>The style of an element without a parent: every property at its initial value.</summary>
	internal static ComputedStyle Initial { get; } = new();

	public Paint Fill { get; set; } = Paint.Black;

	public Paint Stroke { get; set; } = Paint.None;

	public double FillOpacity { get; set; } = 1;

	public double StrokeOpacity { get; set; } = 1;

	public double[]? Dashes { get; set; }

	public string? DashText { get; set; }

	public double DashOffset { get; set; }

	public double FontSize { get; set; } = 16;

	public double FontWeight { get; set; } = 400;

	public Rgba Color { get; set; } = Rgba.Black;

	public string WrittenFill { get; set; } = "#000000";

	public string WrittenFillOpacity { get; set; } = "1";

	public string WrittenStroke { get; set; } = "none";

	public string WrittenStrokeOpacity { get; set; } = "1";

	public string WrittenDashes { get; set; } = "none";

	public string WrittenFontSize { get; set; } = "16";

	public string WrittenFontWeight { get; set; } = "400";

	public string? WrittenStrokeWidth { get; set; } = "1";

	public string? WrittenLinecap { get; set; } = "butt";

	public string? WrittenLinejoin { get; set; } = "miter";

	public string? WrittenMiterlimit { get; set; } = "4";

	public string? WrittenFillRule { get; set; } = "nonzero";

	public string? WrittenTextAnchor { get; set; } = "start";

	public string? WrittenVisibility { get; set; } = "visible";

	/// <summary>The value a viewer derives for an inherited property, as the attribute output writes it.</summary>
	public string? Written(AttributeStyles.Property property) => property switch
	{
		AttributeStyles.Property.Fill => WrittenFill,
		AttributeStyles.Property.FillOpacity => WrittenFillOpacity,
		AttributeStyles.Property.Stroke => WrittenStroke,
		AttributeStyles.Property.StrokeOpacity => WrittenStrokeOpacity,
		AttributeStyles.Property.StrokeDasharray => WrittenDashes,
		AttributeStyles.Property.FontSize => WrittenFontSize,
		AttributeStyles.Property.FontWeight => WrittenFontWeight,
		AttributeStyles.Property.StrokeWidth => WrittenStrokeWidth,
		AttributeStyles.Property.StrokeLinecap => WrittenLinecap,
		AttributeStyles.Property.StrokeLinejoin => WrittenLinejoin,
		AttributeStyles.Property.StrokeMiterlimit => WrittenMiterlimit,
		AttributeStyles.Property.FillRule => WrittenFillRule,
		AttributeStyles.Property.TextAnchor => WrittenTextAnchor,
		AttributeStyles.Property.Visibility => WrittenVisibility,
		_ => throw new ArgumentOutOfRangeException(nameof(property), property, "Not an inherited property the attribute output tracks."),
	};

	public void SetWritten(AttributeStyles.Property property, string? value)
	{
		switch (property)
		{
			case AttributeStyles.Property.StrokeWidth:
				WrittenStrokeWidth = value;
				break;
			case AttributeStyles.Property.StrokeLinecap:
				WrittenLinecap = value;
				break;
			case AttributeStyles.Property.StrokeLinejoin:
				WrittenLinejoin = value;
				break;
			case AttributeStyles.Property.StrokeMiterlimit:
				WrittenMiterlimit = value;
				break;
			case AttributeStyles.Property.FillRule:
				WrittenFillRule = value;
				break;
			case AttributeStyles.Property.TextAnchor:
				WrittenTextAnchor = value;
				break;
			case AttributeStyles.Property.Visibility:
				WrittenVisibility = value;
				break;
			default:
				throw new ArgumentOutOfRangeException(nameof(property), property, "Not a property whose written value is set as it is.");
		}
	}

	/// <summary>Takes every value of <paramref name="style"/>.</summary>
	public void CopyFrom(ComputedStyle style)
	{
		WrittenStrokeWidth = style.WrittenStrokeWidth;
		WrittenLinecap = style.WrittenLinecap;
		WrittenLinejoin = style.WrittenLinejoin;
		WrittenMiterlimit = style.WrittenMiterlimit;
		WrittenFillRule = style.WrittenFillRule;
		WrittenTextAnchor = style.WrittenTextAnchor;
		WrittenVisibility = style.WrittenVisibility;
		Fill = style.Fill;
		Stroke = style.Stroke;
		FillOpacity = style.FillOpacity;
		StrokeOpacity = style.StrokeOpacity;
		Dashes = style.Dashes;
		DashText = style.DashText;
		DashOffset = style.DashOffset;
		FontSize = style.FontSize;
		FontWeight = style.FontWeight;
		Color = style.Color;
		WrittenFill = style.WrittenFill;
		WrittenFillOpacity = style.WrittenFillOpacity;
		WrittenStroke = style.WrittenStroke;
		WrittenStrokeOpacity = style.WrittenStrokeOpacity;
		WrittenDashes = style.WrittenDashes;
		WrittenFontSize = style.WrittenFontSize;
		WrittenFontWeight = style.WrittenFontWeight;
	}
}
