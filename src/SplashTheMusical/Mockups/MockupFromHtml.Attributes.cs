using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Mockups;

internal sealed partial class MockupFromHtml
{
	/// <summary>
	/// Adds the attributes of <paramref name="html"/>, an element of the tag <paramref name="name"/>, to
	/// <paramref name="element"/> as the html form reads them. <c>hidden</c> and an img's <c>width</c> and <c>height</c>
	/// are declarations before its style. A flag is true when it is present, as in HTML, and a <c>$</c> in a text is
	/// doubled. The attributes of a mockup's data, states and components are dropped, and any other attribute is left for
	/// the html form, which drops one it does not take with a warning.
	/// </summary>
	private void PrepareAttributes(HtmlElement html, string name, HtmlElement element)
	{
		var tag = element.Name;
		var picture = tag == "img" && name != "img";
		var button = name == "input" && tag == "button";
		List<MockupDeclaration>? hints = null;
		foreach (var attribute in html.Attributes)
		{
			var key = Lower(attribute.Name);
			switch (key)
			{
				case "type" or "value" when button:
					break;
				case "type" when tag == "input":
					element.Attributes.Add(attribute.With(attribute.Name, attribute.Value.Trim().ToLowerInvariant(), attribute.HasValue));
					break;
				case "hidden":
					hints ??= [];
					hints.Insert(0, new MockupDeclaration("display", "none", attribute.Line, attribute.Column, attribute.Name.Length));
					break;
				case "width" or "height" when tag == "img":
					hints ??= [];
					ReadSize(attribute, key, hints);
					break;
				case "aria-label" when picture:
					element.Attributes.Add(attribute.With("alt", Escape(attribute.Value), attribute.HasValue));
					break;
				case not ("id" or "class" or "style" or "alt" or "src") when picture:
					// The other attributes of an svg or a canvas draw the picture the placeholder stands for.
					break;
				case "class":
					element.Attributes.Add(attribute.With(attribute.Name, Collapse(attribute.Value), attribute.HasValue));
					break;
				case "checked" or "selected" or "open":
					element.Attributes.Add(attribute.With(attribute.Name, "", hasValue: false));
					break;
				case "value" or "placeholder" or "alt" or "href" or "name":
					element.Attributes.Add(attribute.With(attribute.Name, Escape(attribute.Value), attribute.HasValue));
					break;
				case "in" or "each" or "if" or "slot":
					Warn(MockupProblems.UnknownAttribute, $"The attribute '{attribute.Name}' of '<{html.Name}>' is dropped, because '{key}' is a mockup's attribute of states, data or components, and a mockup converted from HTML has none.", attribute);
					break;
				default:
					element.Attributes.Add(attribute);
					break;
			}
		}

		if (hints is not null)
		{
			_hints[element] = hints;
		}
	}

	/// <summary>An img's <c>width</c> or <c>height</c> in pixels as a declaration, which the element's style comes after.</summary>
	private void ReadSize(HtmlAttribute attribute, string key, List<MockupDeclaration> hints)
	{
		var value = attribute.Value.Trim();
		var number = value.EndsWith("px", StringComparison.OrdinalIgnoreCase) ? value[..^2] : value;
		if (MockupElement.TryNumber(number, out _))
		{
			hints.Add(new MockupDeclaration(key, number + "px", attribute.Line, attribute.Column, attribute.Name.Length));
		}
		else
		{
			WarnValue(attribute, $"The {key} '{attribute.Value}' is dropped, because it is not a number of pixels. Set the size in a rule or a style attribute.");
		}
	}

	/// <summary>The body's style, which the converter writes as a rule for <c>:root</c>, the canvas. Its other attributes are dropped.</summary>
	private void ReadBodyAttributes(HtmlElement body)
	{
		foreach (var attribute in body.Attributes)
		{
			if (Lower(attribute.Name) == "style")
			{
				var rule = new MockupRule { Line = attribute.Line, Column = attribute.Column };
				MockupSelector.TryParse(":root", out var root, out _);
				root.Text = ":root";
				rule.Selectors.Add(root);
				ReadDeclarations(attribute.Value, new MockupTextPlace(attribute.ValueLine, attribute.ValueColumn, 0), rule.Declarations);
				_rootRules.Add(rule);
			}
			else
			{
				Warn(MockupProblems.UnknownAttribute, $"The attribute '{attribute.Name}' of '<body>' is dropped, because the canvas takes none. Style the canvas with a rule for 'body' or ':root'.", attribute);
			}
		}
	}

	private void WarnValue(HtmlAttribute attribute, string message) =>
		Warn(MockupProblems.InvalidValue, message, attribute.ValueLine, attribute.ValueColumn, attribute.ValueLength);
}
