namespace SplashTheMusical.Diagrams.Quadrant;

/// <summary>
/// A quadrant chart without the styling <see cref="StrictStyling"/> drops: <c>classDef</c> statements, the styles
/// after a point, and the classes of <c>:::</c> outside the allowed ones.
/// </summary>
internal static class QuadrantStrict
{
	public static QuadrantDocument Strip(QuadrantDocument document, StrictStyler styler)
	{
		var copy = document.CopyPreambleTo(new QuadrantDocument { DiagramTitle = document.DiagramTitle });
		foreach (var statement in document.Statements)
		{
			switch (statement)
			{
				case QuadrantClassDef definition:
					styler.Drop("classDef " + definition.Name);
					break;
				case QuadrantPoint point:
					if (point.Styles.Count > 0)
					{
						styler.Drop("style on " + point.Text);
					}

					var className = styler.Class(point.ClassName, point.Text);
					if (point.Styles.Count == 0 && className == point.ClassName)
					{
						copy.Statements.Add(point);
					}
					else
					{
						var styledPoint = new QuadrantPoint(point.Text, point.X, point.Y) { ClassName = className };
						copy.Statements.Add(styledPoint);
					}

					break;
				default:
					copy.Statements.Add(statement);
					break;
			}
		}

		return copy;
	}
}
