namespace SplashTheMusical.Layout.Cose;

/// <summary>
/// The functions of layout-base's <c>IGeometry</c>, <c>IMath</c> and <c>RectangleD</c> the spring embedder calls, on
/// node boxes. The spring embedder calls them for every pair of near nodes in every iteration, so they take each box
/// as its left, top, width and height and give their results as <c>out</c> values, which a build without the JIT's
/// optimizations runs faster than reads of node properties and writes to a span.
/// </summary>
internal static class CoseGeometry
{
	/// <summary><c>IGeometry.TWO_PI</c>.</summary>
	public const double TwoPi = 2.0 * Math.PI;

	/// <summary><c>IMath.sign</c>: 1, -1 or 0, and 0 for NaN.</summary>
	public static double Sign(double value) => value > 0 ? 1 : value < 0 ? -1 : 0;

	/// <summary><c>RectangleD.intersects</c>: whether the boxes overlap or touch.</summary>
	public static bool Intersects(CoseNode a, CoseNode b) =>
		!(a.X + a.Width < b.X) && !(a.Y + a.Height < b.Y) && !(b.X + b.Width < a.X) && !(b.Y + b.Height < a.Y);

	/// <summary>
	/// <c>calcSeparationAmount</c>: half the move in x and y, each with <paramref name="separationBuffer"/> added, that
	/// takes two overlapping boxes apart along the line of their centres. The signs are those of the move of
	/// <paramref name="a"/>.
	/// </summary>
	public static (double X, double Y) SeparationAmount(CoseNode a, CoseNode b, double separationBuffer)
	{
		if (!Intersects(a, b))
		{
			throw new InvalidOperationException("The boxes do not overlap.");
		}

		SeparationAmount(a.X, a.Y, a.Width, a.Height, b.X, b.Y, b.Width, b.Height, separationBuffer, out var x, out var y);
		return (x, y);
	}

	/// <summary><c>calcSeparationAmount</c> of two boxes that overlap.</summary>
	public static void SeparationAmount(
		double aX, double aY, double aWidth, double aHeight,
		double bX, double bY, double bWidth, double bHeight,
		double separationBuffer, out double moveX, out double moveY)
	{
		var aRight = aX + aWidth;
		var aBottom = aY + aHeight;
		var bRight = bX + bWidth;
		var bBottom = bY + bHeight;
		var aCenterX = aX + aWidth / 2;
		var aCenterY = aY + aHeight / 2;
		var bCenterX = bX + bWidth / 2;
		var bCenterY = bY + bHeight / 2;

		var directionX = aCenterX < bCenterX ? -1 : 1;
		var directionY = aCenterY < bCenterY ? -1 : 1;

		var overlapX = Math.Min(aRight, bRight) - Math.Max(aX, bX);
		var overlapY = Math.Min(aBottom, bBottom) - Math.Max(aY, bY);

		if (aX <= bX && aRight >= bRight)
		{
			overlapX += Math.Min(bX - aX, aRight - bRight);
		}
		else if (bX <= aX && bRight >= aRight)
		{
			overlapX += Math.Min(aX - bX, bRight - aRight);
		}

		if (aY <= bY && aBottom >= bBottom)
		{
			overlapY += Math.Min(bY - aY, aBottom - bBottom);
		}
		else if (bY <= aY && bBottom >= aBottom)
		{
			overlapY += Math.Min(aY - bY, bBottom - aBottom);
		}

		var slope = Math.Abs((bCenterY - aCenterY) / (bCenterX - aCenterX));
		if (bCenterY == aCenterY && bCenterX == aCenterX)
		{
			slope = 1.0;
		}

		var moveByY = slope * overlapX;
		var moveByX = overlapY / slope;
		if (overlapX < moveByX)
		{
			moveByX = overlapX;
		}
		else
		{
			moveByY = overlapY;
		}

		moveX = -1 * directionX * ((moveByX / 2) + separationBuffer);
		moveY = -1 * directionY * ((moveByY / 2) + separationBuffer);
	}

	/// <summary>
	/// <c>getIntersection2</c>: the points where the line between the centres leaves <paramref name="a"/> and
	/// <paramref name="b"/>, written to <paramref name="result"/> as a's x and y, then b's. Returns true, with the
	/// centres, when the boxes overlap.
	/// </summary>
	public static bool Intersection(CoseNode a, CoseNode b, Span<double> result)
	{
		var overlap = Intersection(a.X, a.Y, a.Width, a.Height, b.X, b.Y, b.Width, b.Height, out var ax, out var ay, out var bx, out var by);
		result[0] = ax;
		result[1] = ay;
		result[2] = bx;
		result[3] = by;
		return overlap;
	}

	/// <summary><c>getIntersection2</c> of two boxes, with the clip points of a and of b as <c>out</c> values.</summary>
	public static bool Intersection(
		double aX, double aY, double aWidth, double aHeight,
		double bX, double bY, double bWidth, double bHeight,
		out double clipAX, out double clipAY, out double clipBX, out double clipBY)
	{
		var aRight = aX + aWidth;
		var aBottom = aY + aHeight;
		var bRight = bX + bWidth;
		var bBottom = bY + bHeight;
		var p1x = aX + aWidth / 2;
		var p1y = aY + aHeight / 2;
		var p2x = bX + bWidth / 2;
		var p2y = bY + bHeight / 2;
		clipAX = double.NaN;
		clipAY = double.NaN;
		clipBX = double.NaN;
		clipBY = double.NaN;

		if (!(aRight < bX) && !(aBottom < bY) && !(bRight < aX) && !(bBottom < aY))
		{
			clipAX = p1x;
			clipAY = p1y;
			clipBX = p2x;
			clipBY = p2y;
			return true;
		}

		var halfWidthA = aWidth / 2;
		var halfHeightA = aHeight / 2;
		var halfWidthB = bWidth / 2;
		var halfHeightB = bHeight / 2;
		var clipPointAFound = false;
		var clipPointBFound = false;

		if (p1x == p2x)
		{
			if (p1y > p2y)
			{
				clipAX = p1x;
				clipAY = aY;
				clipBX = p2x;
				clipBY = bBottom;
				return false;
			}

			if (p1y < p2y)
			{
				clipAX = p1x;
				clipAY = aBottom;
				clipBX = p2x;
				clipBY = bY;
				return false;
			}
		}
		else if (p1y == p2y)
		{
			if (p1x > p2x)
			{
				clipAX = aX;
				clipAY = p1y;
				clipBX = bRight;
				clipBY = p2y;
				return false;
			}

			if (p1x < p2x)
			{
				clipAX = aRight;
				clipAY = p1y;
				clipBX = bX;
				clipBY = p2y;
				return false;
			}
		}
		else
		{
			var slopeA = aHeight / aWidth;
			var slopeB = bHeight / bWidth;
			var slopePrime = (p2y - p1y) / (p2x - p1x);
			int cardinalDirectionA;
			int cardinalDirectionB;

			if (-slopeA == slopePrime)
			{
				if (p1x > p2x)
				{
					clipAX = aX;
					clipAY = aBottom;
				}
				else
				{
					clipAX = aRight;
					clipAY = aY;
				}

				clipPointAFound = true;
			}
			else if (slopeA == slopePrime)
			{
				if (p1x > p2x)
				{
					clipAX = aX;
					clipAY = aY;
				}
				else
				{
					clipAX = aRight;
					clipAY = aBottom;
				}

				clipPointAFound = true;
			}

			if (-slopeB == slopePrime)
			{
				if (p2x > p1x)
				{
					clipBX = bX;
					clipBY = bBottom;
				}
				else
				{
					clipBX = bRight;
					clipBY = bY;
				}

				clipPointBFound = true;
			}
			else if (slopeB == slopePrime)
			{
				if (p2x > p1x)
				{
					clipBX = bX;
					clipBY = bY;
				}
				else
				{
					clipBX = bRight;
					clipBY = bBottom;
				}

				clipPointBFound = true;
			}

			if (clipPointAFound && clipPointBFound)
			{
				return false;
			}

			// getCardinalDirection(slope, slopePrime, line): line when slope > slopePrime, else the next of north (1),
			// east (2), south (3) and west (4).
			if (p1x > p2x)
			{
				if (p1y > p2y)
				{
					cardinalDirectionA = slopeA > slopePrime ? 4 : 1;
					cardinalDirectionB = slopeB > slopePrime ? 2 : 3;
				}
				else
				{
					cardinalDirectionA = -slopeA > slopePrime ? 3 : 4;
					cardinalDirectionB = -slopeB > slopePrime ? 1 : 2;
				}
			}
			else if (p1y > p2y)
			{
				cardinalDirectionA = -slopeA > slopePrime ? 1 : 2;
				cardinalDirectionB = -slopeB > slopePrime ? 3 : 4;
			}
			else
			{
				cardinalDirectionA = slopeA > slopePrime ? 2 : 3;
				cardinalDirectionB = slopeB > slopePrime ? 4 : 1;
			}

			if (!clipPointAFound)
			{
				switch (cardinalDirectionA)
				{
					case 1:
						clipAX = p1x + (-halfHeightA) / slopePrime;
						clipAY = aY;
						break;
					case 2:
						clipAX = aRight;
						clipAY = p1y + halfWidthA * slopePrime;
						break;
					case 3:
						clipAX = p1x + halfHeightA / slopePrime;
						clipAY = aBottom;
						break;
					case 4:
						clipAX = aX;
						clipAY = p1y + (-halfWidthA) * slopePrime;
						break;
				}
			}

			if (!clipPointBFound)
			{
				switch (cardinalDirectionB)
				{
					case 1:
						clipBX = p2x + (-halfHeightB) / slopePrime;
						clipBY = bY;
						break;
					case 2:
						clipBX = bRight;
						clipBY = p2y + halfWidthB * slopePrime;
						break;
					case 3:
						clipBX = p2x + halfHeightB / slopePrime;
						clipBY = bBottom;
						break;
					case 4:
						clipBX = bX;
						clipBY = p2y + (-halfWidthB) * slopePrime;
						break;
				}
			}
		}

		return false;
	}
}
