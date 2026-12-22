// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class CoseGeometry {
	static const double TwoPi = 6.283185307179586;

	static double sign(double value) {
		return ((value > 0.0) ? 1 : ((value < 0.0) ? (-1) : 0)).toDouble();
	}

	static bool intersects(CoseNode a, CoseNode b) {
		return (((!((a.X + a.Width) < b.X)) && (!((a.Y + a.Height) < b.Y))) && (!((b.X + b.Width) < a.X))) && (!((b.Y + b.Height) < a.Y));
	}

	static (double, double) separationAmountCoseNodeCoseNodeDouble(CoseNode a, CoseNode b, double separationBuffer) {
		if (!CoseGeometry.intersects(a, b)) {
			throw StateError("The boxes do not overlap.");
		}
		Float64List x = Float64List(1);
		Float64List y = Float64List(1);
		CoseGeometry.separationAmountDoubleDoubleDoubleDoubleDoubleDoubleDoubleDoubleDoubleOutDoubleOutDouble(a.X, a.Y, a.Width, a.Height, b.X, b.Y, b.Width, b.Height, separationBuffer, x, y);
		return (x[0], y[0]);
	}

	static void separationAmountDoubleDoubleDoubleDoubleDoubleDoubleDoubleDoubleDoubleOutDoubleOutDouble(double aX, double aY, double aWidth, double aHeight, double bX, double bY, double bWidth, double bHeight, double separationBuffer, Float64List moveX, Float64List moveY) {
		double aRight = aX + aWidth;
		double aBottom = aY + aHeight;
		double bRight = bX + bWidth;
		double bBottom = bY + bHeight;
		double aCenterX = aX + (aWidth / 2.0);
		double aCenterY = aY + (aHeight / 2.0);
		double bCenterX = bX + (bWidth / 2.0);
		double bCenterY = bY + (bHeight / 2.0);
		int directionX = (aCenterX < bCenterX) ? (-1) : 1;
		int directionY = (aCenterY < bCenterY) ? (-1) : 1;
		double overlapX = math.min(aRight, bRight) - math.max(aX, bX);
		double overlapY = math.min(aBottom, bBottom) - math.max(aY, bY);
		if ((aX <= bX) && (aRight >= bRight)) {
			overlapX += math.min(bX - aX, aRight - bRight);
		} else if ((bX <= aX) && (bRight >= aRight)) {
			overlapX += math.min(aX - bX, bRight - aRight);
		}
		if ((aY <= bY) && (aBottom >= bBottom)) {
			overlapY += math.min(bY - aY, aBottom - bBottom);
		} else if ((bY <= aY) && (bBottom >= aBottom)) {
			overlapY += math.min(aY - bY, bBottom - aBottom);
		}
		double slope = ((bCenterY - aCenterY) / (bCenterX - aCenterX)).abs();
		if ((bCenterY == aCenterY) && (bCenterX == aCenterX)) {
			slope = 1.0;
		}
		double moveByY = slope * overlapX;
		double moveByX = overlapY / slope;
		if (overlapX < moveByX) {
			moveByX = overlapX;
		} else {
			moveByY = overlapY;
		}
		moveX[0] = (((-1) * directionX).toDouble()) * ((moveByX / 2.0) + separationBuffer);
		moveY[0] = (((-1) * directionY).toDouble()) * ((moveByY / 2.0) + separationBuffer);
	}

	static bool intersectionCoseNodeCoseNodeDoubleSpan(CoseNode a, CoseNode b, Float64List result_a, int result_o, int result_n) {
		Float64List ax = Float64List(1);
		Float64List ay = Float64List(1);
		Float64List bx = Float64List(1);
		Float64List by = Float64List(1);
		bool overlap = CoseGeometry.intersectionDoubleDoubleDoubleDoubleDoubleDoubleDoubleDoubleOutDoubleOutDoubleOutDoubleOutDouble(a.X, a.Y, a.Width, a.Height, b.X, b.Y, b.Width, b.Height, ax, ay, bx, by);
		result_a[result_o] = ax[0];
		result_a[result_o + 1] = ay[0];
		result_a[result_o + 2] = bx[0];
		result_a[result_o + 3] = by[0];
		return overlap;
	}

	static bool intersectionDoubleDoubleDoubleDoubleDoubleDoubleDoubleDoubleOutDoubleOutDoubleOutDoubleOutDouble(double aX, double aY, double aWidth, double aHeight, double bX, double bY, double bWidth, double bHeight, Float64List clipAX, Float64List clipAY, Float64List clipBX, Float64List clipBY) {
		double aRight = aX + aWidth;
		double aBottom = aY + aHeight;
		double bRight = bX + bWidth;
		double bBottom = bY + bHeight;
		double p1x = aX + (aWidth / 2.0);
		double p1y = aY + (aHeight / 2.0);
		double p2x = bX + (bWidth / 2.0);
		double p2y = bY + (bHeight / 2.0);
		clipAX[0] = double.nan;
		clipAY[0] = double.nan;
		clipBX[0] = double.nan;
		clipBY[0] = double.nan;
		if ((((!(aRight < bX)) && (!(aBottom < bY))) && (!(bRight < aX))) && (!(bBottom < aY))) {
			clipAX[0] = p1x;
			clipAY[0] = p1y;
			clipBX[0] = p2x;
			clipBY[0] = p2y;
			return true;
		}
		double halfWidthA = aWidth / 2.0;
		double halfHeightA = aHeight / 2.0;
		double halfWidthB = bWidth / 2.0;
		double halfHeightB = bHeight / 2.0;
		bool clipPointAFound = false;
		bool clipPointBFound = false;
		if (p1x == p2x) {
			if (p1y > p2y) {
				clipAX[0] = p1x;
				clipAY[0] = aY;
				clipBX[0] = p2x;
				clipBY[0] = bBottom;
				return false;
			}
			if (p1y < p2y) {
				clipAX[0] = p1x;
				clipAY[0] = aBottom;
				clipBX[0] = p2x;
				clipBY[0] = bY;
				return false;
			}
		} else if (p1y == p2y) {
			if (p1x > p2x) {
				clipAX[0] = aX;
				clipAY[0] = p1y;
				clipBX[0] = bRight;
				clipBY[0] = p2y;
				return false;
			}
			if (p1x < p2x) {
				clipAX[0] = aRight;
				clipAY[0] = p1y;
				clipBX[0] = bX;
				clipBY[0] = p2y;
				return false;
			}
		} else {
			double slopeA = aHeight / aWidth;
			double slopeB = bHeight / bWidth;
			double slopePrime = (p2y - p1y) / (p2x - p1x);
			int cardinalDirectionA;
			int cardinalDirectionB;
			if ((-slopeA) == slopePrime) {
				if (p1x > p2x) {
					clipAX[0] = aX;
					clipAY[0] = aBottom;
				} else {
					clipAX[0] = aRight;
					clipAY[0] = aY;
				}
				clipPointAFound = true;
			} else if (slopeA == slopePrime) {
				if (p1x > p2x) {
					clipAX[0] = aX;
					clipAY[0] = aY;
				} else {
					clipAX[0] = aRight;
					clipAY[0] = aBottom;
				}
				clipPointAFound = true;
			}
			if ((-slopeB) == slopePrime) {
				if (p2x > p1x) {
					clipBX[0] = bX;
					clipBY[0] = bBottom;
				} else {
					clipBX[0] = bRight;
					clipBY[0] = bY;
				}
				clipPointBFound = true;
			} else if (slopeB == slopePrime) {
				if (p2x > p1x) {
					clipBX[0] = bX;
					clipBY[0] = bY;
				} else {
					clipBX[0] = bRight;
					clipBY[0] = bBottom;
				}
				clipPointBFound = true;
			}
			if (clipPointAFound && clipPointBFound) {
				return false;
			}
			if (p1x > p2x) {
				if (p1y > p2y) {
					cardinalDirectionA = (slopeA > slopePrime) ? 4 : 1;
					cardinalDirectionB = (slopeB > slopePrime) ? 2 : 3;
				} else {
					cardinalDirectionA = ((-slopeA) > slopePrime) ? 3 : 4;
					cardinalDirectionB = ((-slopeB) > slopePrime) ? 1 : 2;
				}
			} else if (p1y > p2y) {
				cardinalDirectionA = ((-slopeA) > slopePrime) ? 1 : 2;
				cardinalDirectionB = ((-slopeB) > slopePrime) ? 3 : 4;
			} else {
				cardinalDirectionA = (slopeA > slopePrime) ? 2 : 3;
				cardinalDirectionB = (slopeB > slopePrime) ? 4 : 1;
			}
			if (!clipPointAFound) {
				if (cardinalDirectionA == 1) {
					clipAX[0] = p1x + ((-halfHeightA) / slopePrime);
					clipAY[0] = aY;
				} else if (cardinalDirectionA == 2) {
					clipAX[0] = aRight;
					clipAY[0] = p1y + (halfWidthA * slopePrime);
				} else if (cardinalDirectionA == 3) {
					clipAX[0] = p1x + (halfHeightA / slopePrime);
					clipAY[0] = aBottom;
				} else if (cardinalDirectionA == 4) {
					clipAX[0] = aX;
					clipAY[0] = p1y + ((-halfWidthA) * slopePrime);
				}
			}
			if (!clipPointBFound) {
				if (cardinalDirectionB == 1) {
					clipBX[0] = p2x + ((-halfHeightB) / slopePrime);
					clipBY[0] = bY;
				} else if (cardinalDirectionB == 2) {
					clipBX[0] = bRight;
					clipBY[0] = p2y + (halfWidthB * slopePrime);
				} else if (cardinalDirectionB == 3) {
					clipBX[0] = p2x + (halfHeightB / slopePrime);
					clipBY[0] = bBottom;
				} else if (cardinalDirectionB == 4) {
					clipBX[0] = bX;
					clipBY[0] = p2y + ((-halfWidthB) * slopePrime);
				}
			}
		}
		return false;
	}
}
