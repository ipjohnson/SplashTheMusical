// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class Fmin {

	static double bisect(double Function(double) f, double a, double b) {
		int MaxIterations = 100;
		double Tolerance = 1E-10;
		double fA = f(a);
		double fB = f(b);
		double delta = b - a;
		if ((fA * fB) > 0.0) {
			throw VennException("Initial bisect points must have opposite signs");
		}
		if (fA == 0.0) {
			return a;
		}
		if (fB == 0.0) {
			return b;
		}
		for (int i = 0; i < 100; ++i) {
			delta /= 2.0;
			double mid = a + delta;
			double fMid = f(mid);
			if ((fMid * fA) >= 0.0) {
				a = mid;
			}
			if ((delta.abs() < 1E-10) || (fMid == 0.0)) {
				return mid;
			}
		}
		return a + delta;
	}

	static double dot(Float64List a, Float64List b) {
		double result = 0.0;
		for (int i = 0; i < a.length; ++i) {
			result += a[i] * b[i];
		}
		return result;
	}

	static double norm2(Float64List a) {
		return math.sqrt(Fmin.dot(a, a));
	}

	static void scale(Float64List result, Float64List value, double c) {
		for (int i = 0; i < value.length; ++i) {
			result[i] = value[i] * c;
		}
	}

	static void weightedSum(Float64List result, double w1, Float64List v1, double w2, Float64List v2) {
		for (int j = 0; j < result.length; ++j) {
			result[j] = (w1 * v1[j]) + (w2 * v2[j]);
		}
	}

	static (double, Float64List) nelderMead(double Function(Float64List) f, Float64List x0, int maxIterations, double minErrorDelta, double minTolerance) {
		double sortOrder(FminVertex a, FminVertex b) => a.Fx - b.Fx;
		double NonZeroDelta = 1.05;
		double ZeroDelta = 0.001;
		double Rho = 1.0;
		double Chi = 2.0;
		double Psi = -0.5;
		double Sigma = 0.5;
		int n = x0.length;
		List<FminVertex> simplex = <FminVertex>[FminVertex(x0)];
		void updateSimplex(Float64List value, double fx) {
			for (int i = 0; i < value.length; i++) {
				simplex[n].X[i] = value[i];
			}
			simplex[n].Fx = fx;
		}
		simplex[0].Fx = f(x0);
		for (int i = 0; i < n; ++i) {
			Float64List point = x0.sublist(0);
			point[i] = ((point[i] != 0.0) && (!point[i].isNaN)) ? (point[i] * 1.05) : 0.001;
			FminVertex vertex = FminVertex(point);
			vertex.Fx = f(point);
			simplex.add(vertex);
		}
		Float64List centroid = x0.sublist(0);
		Float64List reflected = x0.sublist(0);
		Float64List contracted = x0.sublist(0);
		Float64List expanded = x0.sublist(0);
		for (int iteration = 0; iteration < maxIterations; ++iteration) {
			JsSort.sort<FminVertex>(simplex, (FminVertex t2956_v, FminVertex t2957_v) => sortOrder(t2956_v, t2957_v));
			double maxDiff = 0.0;
			for (int i = 0; i < n; ++i) {
				maxDiff = math.max(maxDiff, (simplex[0].X[i] - simplex[1].X[i]).abs());
			}
			if (((simplex[0].Fx - simplex[n].Fx).abs() < minErrorDelta) && (maxDiff < minTolerance)) {
				break;
			}
			for (int i = 0; i < n; ++i) {
				centroid[i] = 0.0;
				for (int j = 0; j < n; ++j) {
					centroid[i] += simplex[j].X[i];
				}
				centroid[i] /= n.toDouble();
			}
			FminVertex worst = simplex[n];
			Fmin.weightedSum(reflected, 2.0, centroid, -1.0, worst.X);
			double reflectedFx = f(reflected);
			if (reflectedFx < simplex[0].Fx) {
				Fmin.weightedSum(expanded, 3.0, centroid, -2.0, worst.X);
				double expandedFx = f(expanded);
				if (expandedFx < reflectedFx) {
					updateSimplex(expanded, expandedFx);
				} else {
					updateSimplex(reflected, reflectedFx);
				}
			} else if (reflectedFx >= simplex[n - 1].Fx) {
				bool shouldReduce = false;
				if (reflectedFx > worst.Fx) {
					Fmin.weightedSum(contracted, 0.5, centroid, 0.5, worst.X);
					double contractedFx = f(contracted);
					if (contractedFx < worst.Fx) {
						updateSimplex(contracted, contractedFx);
					} else {
						shouldReduce = true;
					}
				} else {
					Fmin.weightedSum(contracted, 1.5, centroid, -0.5, worst.X);
					double contractedFx = f(contracted);
					if (contractedFx < reflectedFx) {
						updateSimplex(contracted, contractedFx);
					} else {
						shouldReduce = true;
					}
				}
				if (shouldReduce) {
					for (int i = 1; i < simplex.length; ++i) {
						Fmin.weightedSum(simplex[i].X, 0.5, simplex[0].X, 0.5, simplex[i].X);
						simplex[i].Fx = f(simplex[i].X);
					}
				}
			} else {
				updateSimplex(reflected, reflectedFx);
			}
		}
		JsSort.sort<FminVertex>(simplex, (FminVertex t2958_v, FminVertex t2959_v) => sortOrder(t2958_v, t2959_v));
		return (simplex[0].Fx, simplex[0].X);
	}

	static double wolfeLineSearch(FminGradient f, Float64List pk, FminLineState current, FminLineState next, double a) {
		double phi0 = current.Fx;
		double phiPrime0 = Fmin.dot(current.FxPrime, pk);
		double phi = phi0;
		double phiOld = phi0;
		double phiPrime = phiPrime0;
		double a0 = 0.0;
		a = ((a != 0.0) && (!a.isNaN)) ? a : 1.0;
		double C1 = 1E-06;
		double C2 = 0.1;
		double zoom(double aLo, double aHigh, double phiLo) {
			for (int iteration = 0; iteration < 16; ++iteration) {
				a = (aLo + aHigh) / 2.0;
				Fmin.weightedSum(next.X, 1.0, current.X, a, pk);
				phi = next.Fx = f(next.X, next.FxPrime);
				phiPrime = Fmin.dot(next.FxPrime, pk);
				if ((phi > (phi0 + ((1E-06 * a) * phiPrime0))) || (phi >= phiLo)) {
					aHigh = a;
				} else {
					if (phiPrime.abs() <= ((-0.1) * phiPrime0)) {
						return a;
					}
					if ((phiPrime * (aHigh - aLo)) >= 0.0) {
						aHigh = aLo;
					}
					aLo = a;
					phiLo = phi;
				}
			}
			return 0.0;
		}
		for (int iteration = 0; iteration < 10; ++iteration) {
			Fmin.weightedSum(next.X, 1.0, current.X, a, pk);
			phi = next.Fx = f(next.X, next.FxPrime);
			phiPrime = Fmin.dot(next.FxPrime, pk);
			if ((phi > (phi0 + ((1E-06 * a) * phiPrime0))) || ((iteration != 0) && (phi >= phiOld))) {
				return zoom(a0, a, phiOld);
			}
			if (phiPrime.abs() <= ((-0.1) * phiPrime0)) {
				return a;
			}
			if (phiPrime >= 0.0) {
				return zoom(a, a0, phi);
			}
			phiOld = phi;
			a0 = a;
			a *= 2.0;
		}
		return a;
	}

	static (double, Float64List) conjugateGradient(FminGradient f, Float64List initial, int maxIterations) {
		FminLineState current = FminLineState(initial);
		FminLineState next = FminLineState(initial);
		Float64List yk = initial.sublist(0);
		double a = 1.0;
		current.Fx = f(current.X, current.FxPrime);
		Float64List pk = current.FxPrime.sublist(0);
		Fmin.scale(pk, current.FxPrime, -1.0);
		for (int i = 0; i < maxIterations; ++i) {
			a = Fmin.wolfeLineSearch(f, pk, current, next, a);
			if ((a == 0.0) || a.isNaN) {
				Fmin.scale(pk, current.FxPrime, -1.0);
			} else {
				Fmin.weightedSum(yk, 1.0, next.FxPrime, -1.0, current.FxPrime);
				double deltaK = Fmin.dot(current.FxPrime, current.FxPrime);
				double betaK = math.max(0.0, Fmin.dot(yk, next.FxPrime) / deltaK);
				Fmin.weightedSum(pk, betaK, pk, -1.0, next.FxPrime);
				FminLineState t2961_d = next;
				FminLineState t2962_d = current;
				current = t2961_d;
				next = t2962_d;
			}
			if (Fmin.norm2(current.FxPrime) <= 1E-05) {
				break;
			}
		}
		return (current.Fx, current.X);
	}
}
