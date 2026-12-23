using System.Globalization;
using SplashTheMusical.Parsing;
using SplashTheMusical.Rendering;

namespace SplashTheMusical.Mockups;

internal sealed partial class MockupFromHtml
{
	/// <summary>
	/// Reads the attributes of an element the mockup takes, with <c>id</c>, <c>class</c> and <c>style</c>, and drops the
	/// others with a warning. <c>hidden</c> is <c>display: none</c>, and an img's <c>width</c> and <c>height</c> are its size.
	/// </summary>
	private void MapAttributes(HtmlElement html, string name, MockupElement element)
	{
		var tag = element.Tag;
		var button = name == "input" && tag == "button";
		if (name == "input" && !button && html.Attribute("type") is { } typed)
		{
			var type = typed.Value.Trim().ToLowerInvariant();
			if (MockupElement.IsInputType(type))
			{
				element.Type = type;
			}
			else
			{
				Warn(MockupProblems.InvalidValue, $"The type '{typed.Value}' is dropped, and the input is drawn as a text field. The types are {MockupProblems.List(MockupElement.InputTypes)}.", typed.ValueLine, typed.ValueColumn, typed.ValueLength);
			}
		}

		var hints = new List<MockupDeclaration>();
		HtmlAttribute? style = null;
		foreach (var attribute in html.Attributes)
		{
			var key = Lower(attribute.Name);
			switch (key)
			{
				case "type" when name == "input":
					break;
				case "value" when button:
					element.Text = attribute.Value.Length > 0 ? Escape(attribute.Value) : null;
					break;
				case "id":
					ReadId(attribute, element);
					break;
				case "class":
					ReadClasses(attribute, element);
					break;
				case "style":
					style = attribute;
					break;
				case "hidden":
					hints.Insert(0, new MockupDeclaration("display", "none", attribute.Line, attribute.Column, attribute.Name.Length));
					break;
				case "width" or "height" when tag == "img":
					ReadSize(attribute, key, hints);
					break;
				case "aria-label" when tag == "img" && name != "img":
					element.Alt = Escape(attribute.Value);
					break;
				case not ("alt" or "src") when tag == "img" && name != "img":
					// The other attributes of an svg or a canvas draw the picture the placeholder stands for.
					break;
				default:
					ReadAttribute(html, attribute, key, element);
					break;
			}
		}

		if (button && element.Text is null)
		{
			var type = html.Attribute("type")!.Value.Trim().ToLowerInvariant();
			element.Text = type == "reset" ? "Reset" : type == "submit" ? "Submit" : null;
		}

		element.Style.AddRange(hints);
		if (style is not null)
		{
			ReadDeclarations(style.Value, new MockupTextPlace(style.ValueLine, style.ValueColumn, 0), element.Style);
			DropTableSpacing(tag, element.Style);
		}
	}

	/// <summary>An attribute of <see cref="MockupParser.AttributeTable"/> that the element's tag takes, or a warning that it is dropped.</summary>
	private void ReadAttribute(HtmlElement html, HtmlAttribute attribute, string key, MockupElement element)
	{
		var tag = element.Tag;
		var toggle = element.IsToggle;
		var value = attribute.Value;
		switch (key)
		{
			case "colspan" when tag is "th" or "td":
				if (int.TryParse(value.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out var columns) && columns is >= 1 and <= 1000)
				{
					element.ColumnSpan = columns == 1 ? null : columns;
				}
				else
				{
					WarnValue(attribute, $"'colspan' is a whole number of columns from 1 to 1000, and '{value}' is not, so it is dropped.");
				}

				return;
			case "value" or "placeholder" when toggle:
				Warn(MockupProblems.UnknownAttribute, $"The {key} of an input of type {element.Type} is dropped, because a check box or a radio shows no text. Put its label beside it.", attribute);
				return;
			case "value" when tag == "input":
				element.Value = value.Length > 0 ? Escape(value) : null;
				return;
			case "placeholder" when tag is "input" or "textarea":
				element.Placeholder = value.Length > 0 ? Escape(value) : null;
				return;
			case "value" or "max" when tag == "progress":
				var text = value.Trim();
				if (MockupElement.TryNumber(text, out var number) && (key == "value" || number > 0))
				{
					if (key == "value")
					{
						element.Value = text;
					}
					else
					{
						element.Max = text;
					}
				}
				else
				{
					WarnValue(attribute, key == "value"
						? $"A progress bar's value is a number from 0, and '{value}' is not, so it is dropped."
						: $"A progress bar's max is a number above 0, and '{value}' is not, so it is dropped.");
				}

				return;
			case "checked" when toggle:
				element.Checked = true;
				return;
			case "checked" when tag == "input":
				Warn(MockupProblems.UnknownAttribute, "'checked' is dropped, because it is for an input of type checkbox or radio.", attribute);
				return;
			case "selected" when tag == "option":
				element.Selected = true;
				return;
			case "open" when tag is "details" or "dialog":
				element.Open = true;
				return;
			case "name" when tag == "icon":
				element.Name = Escape(value);
				return;
			case "alt" when tag == "img":
				element.Alt = value.Length > 0 ? Escape(value) : null;
				return;
			case "href" when tag == "a":
				element.Href = Escape(value);
				return;
			case "src" when tag == "img":
				Warn(MockupProblems.UnknownAttribute, $"'src' of '<{html.Name}>' is dropped, because STM never fetches an image. The placeholder shows its alt.", attribute);
				return;
			case "rowspan":
				Warn(MockupProblems.UnknownAttribute, "'rowspan' is dropped, because a cell spans one row. Write a cell in each row it would span.", attribute);
				return;
			default:
				Warn(MockupProblems.UnknownAttribute, $"The attribute '{attribute.Name}' of '<{html.Name}>' is dropped. {Takes(tag)}", attribute);
				return;
		}
	}

	/// <summary><c>A td takes id, class, style and colspan.</c></summary>
	private static string Takes(string tag)
	{
		var names = new List<string> { "id", "class", "style" };
		foreach (var (name, on, _) in MockupParser.AttributeTable)
		{
			if (Array.IndexOf(on, tag) >= 0)
			{
				names.Add(name);
			}
		}

		var all = names.ToArray();
		return $"A{(tag[0] is 'a' or 'e' or 'i' or 'o' or 'u' ? "n" : "")} {tag} takes {MockupProblems.List(all)}.";
	}

	private void ReadId(HtmlAttribute attribute, MockupElement element)
	{
		var id = attribute.Value.Trim();
		if (!CssText.IsIdentifier(id))
		{
			WarnValue(attribute, $"The id '{attribute.Value}' is dropped, because a mockup's id is a CSS identifier: letters, digits, '-' and '_', and not a digit first.");
		}
		else if (!_ids.Add(id))
		{
			Warn(MockupProblems.DuplicateId, $"The id '{id}' is dropped, because an element before it has the id. An id names one element.", attribute);
		}
		else
		{
			element.Id = id;
		}
	}

	private void ReadClasses(HtmlAttribute attribute, MockupElement element)
	{
		var value = attribute.Value;
		var start = 0;
		for (var i = 0; i <= value.Length; i++)
		{
			if (i < value.Length && !IsHtmlSpace(value[i]))
			{
				continue;
			}

			if (i > start)
			{
				var name = value[start..i];
				if (!CssText.IsIdentifier(name))
				{
					Warn(MockupProblems.InvalidValue, $"The class '{name}' is dropped, because a mockup's class is a CSS identifier: letters, digits, '-' and '_', and not a digit first.", attribute.ValueLine, attribute.ValueColumn + start, name.Length);
				}
				else if (!element.Classes.Contains(name))
				{
					element.Classes.Add(name);
				}
			}

			start = i + 1;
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
