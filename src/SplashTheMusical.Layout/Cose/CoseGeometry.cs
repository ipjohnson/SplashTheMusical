namespace SplashTheMusical.Layout.Cose;

/// <summary>The functions of layout-base's <c>IGeometry</c>, <c>IMath</c> and <c>RectangleD</c> the spring embedder calls, on node boxes.</summary>
internal static class CoseGeometry
{
	/// <summary><c>IGeometry.TWO_PI</c>.</summary>
	public const double TwoPi = 2.0 * Math.PI;

	/// <summary><c>IMath.sign</c>: 1, -1 or 0, and 0 for NaN.</summary>
	public static double Sign(double value) => value > 0 ? 1 : value < 0 ? -1 : 0;

	/// <summary><c>RectangleD.intersects</c>: whether the boxes overlap or touch.</summary>
	public static bool Intersects(CoseNode a, CoseNode b) =>
		!(a.Right < b.X) && !(a.Bottom < b.Y) && !(b.Right < a.X) && !(b.Bottom < a.Y);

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

		var directionX = a.CenterX < b.CenterX ? -1 : 1;
		var directionY = a.CenterY < b.CenterY ? -1 : 1;

		var overlapX = Math.Min(a.Right, b.Right) - Math.Max(a.X, b.X);
		var overlapY = Math.Min(a.Bottom, b.Bottom) - Math.Max(a.Y, b.Y);

		if (a.X <= b.X && a.Right >= b.Right)
		{
			overlapX += Math.Min(b.X - a.X, a.Right - b.Right);
		}
		else if (b.X <= a.X && b.Right >= a.Right)
		{
			overlapX += Math.Min(a.X - b.X, b.Right - a.Right);
		}

		if (a.Y <= b.Y && a.Bottom >= b.Bottom)
		{
			overlapY += Math.Min(b.Y - a.Y, a.Bottom - b.Bottom);
		}
		else if (b.Y <= a.Y && b.Bottom >= a.Bottom)
		{
			overlapY += Math.Min(a.Y - b.Y, b.Bottom - a.Bottom);
		}

		var slope = Math.Abs((b.CenterY - a.CenterY) / (b.CenterX - a.CenterX));
		if (b.CenterY == a.CenterY && b.CenterX == a.CenterX)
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

		return (-1 * directionX * ((moveByX / 2) + separationBuffer), -1 * directionY * ((moveByY / 2) + separationBuffer));
	}

	/// <summary>
	/// <c>getIntersection2</c>: the points where the line between the centres leaves <paramref name="a"/> and
	/// <paramref name="b"/>, written to <paramref name="result"/> as a's x and y, then b's. Returns true, with the
	/// centres, when the boxes overlap.
	/// </summary>
	public static bool Intersection(CoseNode a, CoseNode b, Span<double> result)
	{
		// The fields are read once, because the loops of the spring embedder call this for every pair of near nodes.
		var aX = a.X;
		var aY = a.Y;
		var aWidth = a.Width;
		var aHeight = a.Height;
		var bX = b.X;
		var bY = b.Y;
		var bWidth = b.Width;
		var bHeight = b.Height;
		var aRight = aX + aWidth;
		var aBottom = aY + aHeight;
		var bRight = bX + bWidth;
		var bBottom = bY + bHeight;
		var p1x = aX + aWidth / 2;
		var p1y = aY + aHeight / 2;
		var p2x = bX + bWidth / 2;
		var p2y = bY + bHeight / 2;

		if (!(aRight < bX) && !(aBottom < bY) && !(bRight < aX) && !(bBottom < aY))
		{
			result[0] = p1x;
			result[1] = p1y;
			result[2] = p2x;
			result[3] = p2y;
			return true;
		}

		var topLeftAx = aX;
		var topLeftAy = aY;
		var topRightAx = aRight;
		var bottomLeftAx = aX;
		var bottomLeftAy = aBottom;
		var bottomRightAx = aRight;
		var halfWidthA = aWidth / 2;
		var halfHeightA = aHeight / 2;
		var topLeftBx = bX;
		var topLeftBy = bY;
		var topRightBx = bRight;
		var bottomLeftBx = bX;
		var bottomLeftBy = bBottom;
		var bottomRightBx = bRight;
		var halfWidthB = bWidth / 2;
		var halfHeightB = bHeight / 2;

		var clipPointAFound = false;
		var clipPointBFound = false;

		if (p1x == p2x)
		{
			if (p1y > p2y)
			{
				result[0] = p1x;
				result[1] = topLeftAy;
				result[2] = p2x;
				result[3] = bottomLeftBy;
				return false;
			}

			if (p1y < p2y)
			{
				result[0] = p1x;
				result[1] = bottomLeftAy;
				result[2] = p2x;
				result[3] = topLeftBy;
				return false;
			}
		}
		else if (p1y == p2y)
		{
			if (p1x > p2x)
			{
				result[0] = topLeftAx;
				result[1] = p1y;
				result[2] = topRightBx;
				result[3] = p2y;
				return false;
			}

			if (p1x < p2x)
			{
				result[0] = topRightAx;
				result[1] = p1y;
				result[2] = topLeftBx;
				result[3] = p2y;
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
					result[0] = bottomLeftAx;
					result[1] = bottomLeftAy;
				}
				else
				{
					result[0] = topRightAx;
					result[1] = topLeftAy;
				}

				clipPointAFound = true;
			}
			else if (slopeA == slopePrime)
			{
				if (p1x > p2x)
				{
					result[0] = topLeftAx;
					result[1] = topLeftAy;
				}
				else
				{
					result[0] = bottomRightAx;
					result[1] = bottomLeftAy;
				}

				clipPointAFound = true;
			}

			if (-slopeB == slopePrime)
			{
				if (p2x > p1x)
				{
					result[2] = bottomLeftBx;
					result[3] = bottomLeftBy;
				}
				else
				{
					result[2] = topRightBx;
					result[3] = topLeftBy;
				}

				clipPointBFound = true;
			}
			else if (slopeB == slopePrime)
			{
				if (p2x > p1x)
				{
					result[2] = topLeftBx;
					result[3] = topLeftBy;
				}
				else
				{
					result[2] = bottomRightBx;
					result[3] = bottomLeftBy;
				}

				clipPointBFound = true;
			}

			if (clipPointAFound && clipPointBFound)
			{
				return false;
			}

			if (p1x > p2x)
			{
				if (p1y > p2y)
				{
					cardinalDirectionA = CardinalDirection(slopeA, slopePrime, 4);
					cardinalDirectionB = CardinalDirection(slopeB, slopePrime, 2);
				}
				else
				{
					cardinalDirectionA = CardinalDirection(-slopeA, slopePrime, 3);
					cardinalDirectionB = CardinalDirection(-slopeB, slopePrime, 1);
				}
			}
			else if (p1y > p2y)
			{
				cardinalDirectionA = CardinalDirection(-slopeA, slopePrime, 1);
				cardinalDirectionB = CardinalDirection(-slopeB, slopePrime, 3);
			}
			else
			{
				cardinalDirectionA = CardinalDirection(slopeA, slopePrime, 2);
				cardinalDirectionB = CardinalDirection(slopeB, slopePrime, 4);
			}

			if (!clipPointAFound)
			{
				switch (cardinalDirectionA)
				{
					case 1:
						result[0] = p1x + (-halfHeightA) / slopePrime;
						result[1] = topLeftAy;
						break;
					case 2:
						result[0] = bottomRightAx;
						result[1] = p1y + halfWidthA * slopePrime;
						break;
					case 3:
						result[0] = p1x + halfHeightA / slopePrime;
						result[1] = bottomLeftAy;
						break;
					case 4:
						result[0] = bottomLeftAx;
						result[1] = p1y + (-halfWidthA) * slopePrime;
						break;
				}
			}

			if (!clipPointBFound)
			{
				switch (cardinalDirectionB)
				{
					case 1:
						result[2] = p2x + (-halfHeightB) / slopePrime;
						result[3] = topLeftBy;
						break;
					case 2:
						result[2] = bottomRightBx;
						result[3] = p2y + halfWidthB * slopePrime;
						break;
					case 3:
						result[2] = p2x + halfHeightB / slopePrime;
						result[3] = bottomLeftBy;
						break;
					case 4:
						result[2] = bottomLeftBx;
						result[3] = p2y + (-halfWidthB) * slopePrime;
						break;
				}
			}
		}

		return false;
	}

	/// <summary><c>getCardinalDirection</c>: 1 north, 2 east, 3 south and 4 west.</summary>
	private static int CardinalDirection(double slope, double slopePrime, int line) => slope > slopePrime ? line : 1 + line % 4;
}
