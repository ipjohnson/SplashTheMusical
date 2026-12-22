// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class SwimlaneRouter {
	static const double Eps = 1E-06;
	static const double NodePadding = 8.0;
	static const double HorizontalPipeMargin = 15.0;
	static const double VerticalPipeMargin = 15.0;
	static const double RoutingMargin = 25.0;
	static const double AnchorOffset = 20.0;
	static const double TrackSpacing = 10.0;
	static const double CrossingPenalty = 1000.0;
	static const double MinPortSpacing = 8.0;
	static const double MaxPortSpacing = 20.0;
	static const int MaxIterations = 10;

	static void routeEdgesOrthogonal(SwimlaneGraph layout, String direction) {
		(SwimlaneRouterRouter(layout, direction)).run();
	}

	static int chooseOrthogonalSide(SwimlaneNode node, SwimlanePoint target, int fallback) {
		double dx = target.x - (node.x ?? 0.0);
		double dy = target.y - (node.y ?? 0.0);
		double absDx = dx.abs();
		double absDy = dy.abs();
		if ((absDx < 1E-06) && (absDy < 1E-06)) {
			return fallback;
		}
		double VerticalBias = 3.0;
		if ((absDy > 1E-06) && ((absDy * 3.0) >= absDx)) {
			return (dy > 0.0) ? 1 : 0;
		}
		if (absDx > 1E-06) {
			return (dx > 0.0) ? 3 : 2;
		}
		return fallback;
	}

	static (double, double) drawnSize(SwimlaneNode node, double fallback) {
		return (node.width ?? fallback, node.height ?? fallback);
	}

	static SwimlanePoint portForSide(SwimlaneNode node, int side) {
		(double, double) t2583_t = SwimlaneRouter.drawnSize(node, 10.0);
		double w = t2583_t.$1;
		double h = t2583_t.$2;
		double cx = node.x ?? 0.0;
		double cy = node.y ?? 0.0;
		return (side == 0) ? (SwimlanePoint(cx, cy - (h / 2.0))) : ((side == 1) ? (SwimlanePoint(cx, cy + (h / 2.0))) : ((side == 2) ? (SwimlanePoint(cx - (w / 2.0), cy)) : (SwimlanePoint(cx + (w / 2.0), cy))));
	}

	static double sharedLineEndpointCoord(SwimlaneRouterRoutedLine line, SwimlaneRouterRoutedLine nextLine) {
		return (((line.to - nextLine.from).abs() < 1E-06) || ((line.to - nextLine.to).abs() < 1E-06)) ? line.to : line.from;
	}

	static SwimlanePoint pointOnLine(SwimlaneRouterRoutedLine line, double along) {
		return (line.orient == 1) ? (SwimlanePoint(line.coord, along)) : (SwimlanePoint(along, line.coord));
	}

	static SwimlanePoint nodeBoundaryClamp(SwimlanePoint p, SwimlaneNode node) {
		double cx = node.x ?? 0.0;
		double cy = node.y ?? 0.0;
		(double, double) t2584_t = SwimlaneRouter.drawnSize(node, 0.0);
		double w = t2584_t.$1;
		double h = t2584_t.$2;
		if ((w <= 0.0) || (h <= 0.0)) {
			return p;
		}
		double left = cx - (w / 2.0);
		double right = cx + (w / 2.0);
		double top = cy - (h / 2.0);
		double bottom = cy + (h / 2.0);
		if ((((p.x < left) || (p.x > right)) || (p.y < top)) || (p.y > bottom)) {
			return p;
		}
		double dLeft = p.x - left;
		double dRight = right - p.x;
		double dTop = p.y - top;
		double dBottom = bottom - p.y;
		double minD = math.min(math.min(dLeft, dRight), math.min(dTop, dBottom));
		if (minD == dLeft) {
			return SwimlanePoint(left, p.y);
		}
		if (minD == dRight) {
			return SwimlanePoint(right, p.y);
		}
		if (minD == dTop) {
			return SwimlanePoint(p.x, top);
		}
		return SwimlanePoint(p.x, bottom);
	}
}
