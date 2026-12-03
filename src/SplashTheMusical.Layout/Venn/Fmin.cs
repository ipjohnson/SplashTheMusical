using SplashTheMusical.Layout.Dagre;

namespace SplashTheMusical.Layout.Venn;

/// <summary>
/// The optimizers of fmin 0.0.4 that @upsetjs/venn.js 2.0.0 bundles: <c>nelderMead</c>, <c>bisect</c> and
/// <c>conjugateGradient</c> with its <c>wolfeLineSearch</c>. Each follows fmin's arithmetic in its order, because the
/// optimizers amplify a difference in the last bit.
/// </summary>
internal static class Fmin
{
	/// <summary>A function of a point that also writes its gradient at the point.</summary>
	public delegate double Gradient(double[] x, double[] gradient);

	/// <summary>
	/// <c>bisect</c> with fmin's defaults: a zero of <paramref name="f"/> between <paramref name="a"/> and
	/// <paramref name="b"/>, where it has opposite signs.
	/// </summary>
	public static double Bisect(Func<double, double> f, double a, double b)
	{
		const int MaxIterations = 100;
		const double Tolerance = 1e-10;
		var fA = f(a);
		var fB = f(b);
		var delta = b - a;

		if (fA * fB > 0)
		{
			throw new VennException("Initial bisect points must have opposite signs");
		}

		if (fA == 0)
		{
			return a;
		}

		if (fB == 0)
		{
			return b;
		}

		for (var i = 0; i < MaxIterations; ++i)
		{
			delta /= 2;
			var mid = a + delta;
			var fMid = f(mid);

			if (fMid * fA >= 0)
			{
				a = mid;
			}

			if (Math.Abs(delta) < Tolerance || fMid == 0)
			{
				return mid;
			}
		}

		return a + delta;
	}

	public static double Dot(double[] a, double[] b)
	{
		var result = 0.0;
		for (var i = 0; i < a.Length; ++i)
		{
			result += a[i] * b[i];
		}

		return result;
	}

	public static double Norm2(double[] a) => Math.Sqrt(Dot(a, a));

	private static void Scale(double[] result, double[] value, double c)
	{
		for (var i = 0; i < value.Length; ++i)
		{
			result[i] = value[i] * c;
		}
	}

	private static void WeightedSum(double[] result, double w1, double[] v1, double w2, double[] v2)
	{
		for (var j = 0; j < result.Length; ++j)
		{
			result[j] = (w1 * v1[j]) + (w2 * v2[j]);
		}
	}

	private sealed class Vertex(double[] x)
	{
		public readonly double[] X = x;
		public double Fx;
	}

	/// <summary>
	/// <c>nelderMead</c>: minimizes <paramref name="f"/> with the downhill simplex method from <paramref name="x0"/>.
	/// fmin reads its <c>minErrorDelta</c> parameter for both of its stopping tolerances, so a caller that sets it
	/// passes it as both.
	/// </summary>
	public static (double Fx, double[] X) NelderMead(
		Func<double[], double> f, double[] x0, int maxIterations, double minErrorDelta, double minTolerance)
	{
		const double NonZeroDelta = 1.05;
		const double ZeroDelta = 0.001;
		const double Rho = 1;
		const double Chi = 2;
		const double Psi = -0.5;
		const double Sigma = 0.5;

		var n = x0.Length;
		var simplex = new List<Vertex>(n + 1) { new(x0) };
		simplex[0].Fx = f(x0);
		for (var i = 0; i < n; ++i)
		{
			var point = (double[])x0.Clone();
			point[i] = point[i] != 0 && !double.IsNaN(point[i]) ? point[i] * NonZeroDelta : ZeroDelta;
			var vertex = new Vertex(point);
			vertex.Fx = f(point);
			simplex.Add(vertex);
		}

		var centroid = (double[])x0.Clone();
		var reflected = (double[])x0.Clone();
		var contracted = (double[])x0.Clone();
		var expanded = (double[])x0.Clone();

		void UpdateSimplex(double[] value, double fx)
		{
			for (var i = 0; i < value.Length; i++)
			{
				simplex[n].X[i] = value[i];
			}

			simplex[n].Fx = fx;
		}

		static double SortOrder(Vertex a, Vertex b) => a.Fx - b.Fx;

		for (var iteration = 0; iteration < maxIterations; ++iteration)
		{
			JsSort.Sort(simplex, SortOrder);

			var maxDiff = 0.0;
			for (var i = 0; i < n; ++i)
			{
				maxDiff = Math.Max(maxDiff, Math.Abs(simplex[0].X[i] - simplex[1].X[i]));
			}

			if (Math.Abs(simplex[0].Fx - simplex[n].Fx) < minErrorDelta && maxDiff < minTolerance)
			{
				break;
			}

			for (var i = 0; i < n; ++i)
			{
				centroid[i] = 0;
				for (var j = 0; j < n; ++j)
				{
					centroid[i] += simplex[j].X[i];
				}

				centroid[i] /= n;
			}

			var worst = simplex[n];
			WeightedSum(reflected, 1 + Rho, centroid, -Rho, worst.X);
			var reflectedFx = f(reflected);

			if (reflectedFx < simplex[0].Fx)
			{
				WeightedSum(expanded, 1 + Chi, centroid, -Chi, worst.X);
				var expandedFx = f(expanded);
				if (expandedFx < reflectedFx)
				{
					UpdateSimplex(expanded, expandedFx);
				}
				else
				{
					UpdateSimplex(reflected, reflectedFx);
				}
			}
			else if (reflectedFx >= simplex[n - 1].Fx)
			{
				var shouldReduce = false;

				if (reflectedFx > worst.Fx)
				{
					WeightedSum(contracted, 1 + Psi, centroid, -Psi, worst.X);
					var contractedFx = f(contracted);
					if (contractedFx < worst.Fx)
					{
						UpdateSimplex(contracted, contractedFx);
					}
					else
					{
						shouldReduce = true;
					}
				}
				else
				{
					WeightedSum(contracted, 1 - (Psi * Rho), centroid, Psi * Rho, worst.X);
					var contractedFx = f(contracted);
					if (contractedFx < reflectedFx)
					{
						UpdateSimplex(contracted, contractedFx);
					}
					else
					{
						shouldReduce = true;
					}
				}

				if (shouldReduce)
				{
					for (var i = 1; i < simplex.Count; ++i)
					{
						WeightedSum(simplex[i].X, 1 - Sigma, simplex[0].X, Sigma, simplex[i].X);
						simplex[i].Fx = f(simplex[i].X);
					}
				}
			}
			else
			{
				UpdateSimplex(reflected, reflectedFx);
			}
		}

		JsSort.Sort(simplex, SortOrder);
		return (simplex[0].Fx, simplex[0].X);
	}

	private sealed class LineState(double[] initial)
	{
		public double[] X = (double[])initial.Clone();
		public double Fx;
		public double[] FxPrime = (double[])initial.Clone();
	}

	/// <summary>
	/// <c>wolfeLineSearch</c>: a step along <paramref name="pk"/> from <paramref name="current"/> that meets the Wolfe
	/// conditions, with the point it reaches in <paramref name="next"/>, or 0 when its zoom finds none.
	/// </summary>
	private static double WolfeLineSearch(Gradient f, double[] pk, LineState current, LineState next, double a)
	{
		var phi0 = current.Fx;
		var phiPrime0 = Dot(current.FxPrime, pk);
		var phi = phi0;
		var phiOld = phi0;
		var phiPrime = phiPrime0;
		var a0 = 0.0;

		a = a != 0 && !double.IsNaN(a) ? a : 1;
		const double C1 = 1e-6;
		const double C2 = 0.1;

		double Zoom(double aLo, double aHigh, double phiLo)
		{
			for (var iteration = 0; iteration < 16; ++iteration)
			{
				a = (aLo + aHigh) / 2;
				WeightedSum(next.X, 1.0, current.X, a, pk);
				phi = next.Fx = f(next.X, next.FxPrime);
				phiPrime = Dot(next.FxPrime, pk);

				if (phi > phi0 + (C1 * a * phiPrime0) || phi >= phiLo)
				{
					aHigh = a;
				}
				else
				{
					if (Math.Abs(phiPrime) <= -C2 * phiPrime0)
					{
						return a;
					}

					if (phiPrime * (aHigh - aLo) >= 0)
					{
						aHigh = aLo;
					}

					aLo = a;
					phiLo = phi;
				}
			}

			return 0;
		}

		for (var iteration = 0; iteration < 10; ++iteration)
		{
			WeightedSum(next.X, 1.0, current.X, a, pk);
			phi = next.Fx = f(next.X, next.FxPrime);
			phiPrime = Dot(next.FxPrime, pk);
			if (phi > phi0 + (C1 * a * phiPrime0) || (iteration != 0 && phi >= phiOld))
			{
				return Zoom(a0, a, phiOld);
			}

			if (Math.Abs(phiPrime) <= -C2 * phiPrime0)
			{
				return a;
			}

			if (phiPrime >= 0)
			{
				return Zoom(a, a0, phi);
			}

			phiOld = phi;
			a0 = a;
			a *= 2;
		}

		return a;
	}

	/// <summary>
	/// <c>conjugateGradient</c>: minimizes <paramref name="f"/> from <paramref name="initial"/> with the Polak–Ribière
	/// method, and returns the loss and the point it stops at.
	/// </summary>
	public static (double Fx, double[] X) ConjugateGradient(Gradient f, double[] initial, int maxIterations)
	{
		var current = new LineState(initial);
		var next = new LineState(initial);
		var yk = (double[])initial.Clone();
		var a = 1.0;

		current.Fx = f(current.X, current.FxPrime);
		var pk = (double[])current.FxPrime.Clone();
		Scale(pk, current.FxPrime, -1);

		for (var i = 0; i < maxIterations; ++i)
		{
			a = WolfeLineSearch(f, pk, current, next, a);

			if (a == 0 || double.IsNaN(a))
			{
				Scale(pk, current.FxPrime, -1);
			}
			else
			{
				WeightedSum(yk, 1, next.FxPrime, -1, current.FxPrime);

				var deltaK = Dot(current.FxPrime, current.FxPrime);
				var betaK = Math.Max(0, Dot(yk, next.FxPrime) / deltaK);

				WeightedSum(pk, betaK, pk, -1, next.FxPrime);

				(current, next) = (next, current);
			}

			if (Norm2(current.FxPrime) <= 1e-5)
			{
				break;
			}
		}

		return (current.Fx, current.X);
	}
}
