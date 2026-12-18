using CsCheck;
using SplashTheMusical.Mockups;

namespace SplashTheMusical.Tests.Generation;

/// <summary><see cref="MockupGenerator"/> reaches every tag, attribute and key the writer writes, and texts that need quotes.</summary>
public class MockupGeneratorTests
{
	[VerifyTest]
	public void ReachesEveryTagAttributeAndKey()
	{
		var seen = new HashSet<string>(StringComparer.Ordinal);
		MockupGenerator.Document.Sample(
			document =>
			{
				var found = new List<string>();
				Collect(document.Body, found);
				found.Add(document.States.Count > 0 ? "states" : "no states");
				found.Add(document.CanvasHeight is null ? "no height" : "height");
				found.Add("preset " + document.Preset);
				found.Add(document.StyleText.Length == 0 ? "no style" : document.StyleText.EndsWith("\n\n", StringComparison.Ordinal) ? "style kept" : "style");
				found.Add(document.Title is null ? "no title" : "title");
				lock (seen)
				{
					seen.UnionWith(found);
				}
			},
			iter: 3_000,
			threads: 1);

		string[] expected =
		[
			"div", "p", "h1", "h2", "h3", "h4", "h5", "h6", "button", "header", "nav", "main", "section", "aside", "footer", "article", "label",
			"span", "a", "strong", "em", "small", "input", "select", "textarea", "img", "icon", "hr",
			"id", "classes", "text", "empty text", "quoted text", "children", "style", "in", "in of two", "value", "placeholder", "type", "checked",
			"name", "alt", "states", "no states", "height", "no height", "preset wireframe", "preset none", "no style", "style", "style kept",
			"title", "no title",
		];
		expected.Except(seen).Should().BeEmpty();
	}

	private static void Collect(List<MockupElement> elements, List<string> found)
	{
		foreach (var element in elements)
		{
			found.Add(element.Tag);
			Add(found, "id", element.Id is not null);
			Add(found, "classes", element.Classes.Count > 0);
			Add(found, "text", element.Text is not null);
			Add(found, "empty text", element.Text == "");
			Add(found, "quoted text", element.Text is { } text && !MockupWriter.IsPlain(text, flow: false));
			Add(found, "children", element.Children.Count > 0);
			Add(found, "style", element.StyleText is not null);
			Add(found, "in", element.In is not null);
			Add(found, "in of two", element.In is { Count: > 1 });
			Add(found, "value", element.Value is not null);
			Add(found, "placeholder", element.Placeholder is not null);
			Add(found, "type", element.Type is not null);
			Add(found, "checked", element.Checked);
			Add(found, "name", element.Name is not null);
			Add(found, "alt", element.Alt is not null);
			Collect(element.Children, found);
		}
	}

	private static void Add(List<string> found, string name, bool when)
	{
		if (when)
		{
			found.Add(name);
		}
	}
}
