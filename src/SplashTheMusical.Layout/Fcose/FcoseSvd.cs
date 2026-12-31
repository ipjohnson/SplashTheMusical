using InauguralSwim;

namespace SplashTheMusical.Layout.Fcose;

/// <summary>The singular value decomposition <c>A = U S V^T</c>, with the singular values in falling order.</summary>
internal sealed class FcoseSvdResult(double[][] u, double[][] v, double[] s)
{
	public double[][] U { get; } = u;

	public double[][] V { get; } = v;

	public double[] S { get; } = s;
}

/// <summary>
/// layout-base 2.0.1's <c>SVD.svd</c>, which adopts JAMA's singular value decomposition through JamaJS, with the
/// JavaScript's order of operations. It changes its argument in place, as the JavaScript does. This file translates
/// that JavaScript into C# and adds <see cref="MaxIterations"/>, under the Apache License 2.0 that
/// THIRD-PARTY-NOTICES.md holds.
/// </summary>
internal static class FcoseSvd
{
	/// <summary>
	/// The passes of the iteration that refines the singular values before <see cref="Decompose"/> gives up. JAMA has no
	/// limit, and loops forever on a matrix that holds NaN.
	/// </summary>
	public const int MaxIterations = 100_000;

	public static FcoseSvdResult Decompose(double[][] a, LayoutCheck check)
	{
		var m = a.Length;
		var n = a[0].Length;
		var nu = Math.Min(m, n);
		var s = new double[Math.Min(m + 1, n)];
		var u = Zeros(m, nu);
		var v = Zeros(n, n);
		var e = new double[n];
		var work = new double[m];
		var nct = Math.Min(m - 1, n);
		var nrt = Math.Max(0, Math.Min(n - 2, m));
		for (var k = 0; k < Math.Max(nct, nrt); k++)
		{
			check.Tick();
			if (k < nct)
			{
				s[k] = 0;
				for (var i = k; i < m; i++)
				{
					s[k] = Hypot(s[k], a[i][k]);
				}

				if (s[k] != 0.0)
				{
					if (a[k][k] < 0.0)
					{
						s[k] = -s[k];
					}

					for (var i = k; i < m; i++)
					{
						a[i][k] /= s[k];
					}

					a[k][k] += 1.0;
				}

				s[k] = -s[k];
			}

			for (var j = k + 1; j < n; j++)
			{
				if (k < nct && s[k] != 0.0)
				{
					var t = 0.0;
					for (var i = k; i < m; i++)
					{
						t += a[i][k] * a[i][j];
					}

					t = -t / a[k][k];
					for (var i = k; i < m; i++)
					{
						a[i][j] += t * a[i][k];
					}
				}

				e[j] = a[k][j];
			}

			if (k < nct)
			{
				for (var i = k; i < m; i++)
				{
					u[i][k] = a[i][k];
				}
			}

			if (k < nrt)
			{
				e[k] = 0;
				for (var i = k + 1; i < n; i++)
				{
					e[k] = Hypot(e[k], e[i]);
				}

				if (e[k] != 0.0)
				{
					if (e[k + 1] < 0.0)
					{
						e[k] = -e[k];
					}

					for (var i = k + 1; i < n; i++)
					{
						e[i] /= e[k];
					}

					e[k + 1] += 1.0;
				}

				e[k] = -e[k];
				if (k + 1 < m && e[k] != 0.0)
				{
					for (var i = k + 1; i < m; i++)
					{
						work[i] = 0.0;
					}

					for (var j = k + 1; j < n; j++)
					{
						for (var i = k + 1; i < m; i++)
						{
							work[i] += e[j] * a[i][j];
						}
					}

					for (var j = k + 1; j < n; j++)
					{
						var t = -e[j] / e[k + 1];
						for (var i = k + 1; i < m; i++)
						{
							a[i][j] += t * work[i];
						}
					}
				}

				for (var i = k + 1; i < n; i++)
				{
					v[i][k] = e[i];
				}
			}
		}

		var p = Math.Min(n, m + 1);
		if (nct < n)
		{
			s[nct] = a[nct][nct];
		}

		if (m < p)
		{
			s[p - 1] = 0.0;
		}

		if (nrt + 1 < p)
		{
			e[nrt] = a[nrt][p - 1];
		}

		e[p - 1] = 0.0;
		for (var j = nct; j < nu; j++)
		{
			for (var i = 0; i < m; i++)
			{
				u[i][j] = 0.0;
			}

			u[j][j] = 1.0;
		}

		for (var k = nct - 1; k >= 0; k--)
		{
			check.Tick();
			if (s[k] != 0.0)
			{
				for (var j = k + 1; j < nu; j++)
				{
					var t = 0.0;
					for (var i = k; i < m; i++)
					{
						t += u[i][k] * u[i][j];
					}

					t = -t / u[k][k];
					for (var i = k; i < m; i++)
					{
						u[i][j] += t * u[i][k];
					}
				}

				for (var i = k; i < m; i++)
				{
					u[i][k] = -u[i][k];
				}

				u[k][k] = 1.0 + u[k][k];
				for (var i = 0; i < k - 1; i++)
				{
					u[i][k] = 0.0;
				}
			}
			else
			{
				for (var i = 0; i < m; i++)
				{
					u[i][k] = 0.0;
				}

				u[k][k] = 1.0;
			}
		}

		for (var k = n - 1; k >= 0; k--)
		{
			check.Tick();
			if (k < nrt && e[k] != 0.0)
			{
				for (var j = k + 1; j < nu; j++)
				{
					var t = 0.0;
					for (var i = k + 1; i < n; i++)
					{
						t += v[i][k] * v[i][j];
					}

					t = -t / v[k + 1][k];
					for (var i = k + 1; i < n; i++)
					{
						v[i][j] += t * v[i][k];
					}
				}
			}

			for (var i = 0; i < n; i++)
			{
				v[i][k] = 0.0;
			}

			v[k][k] = 1.0;
		}

		var pp = p - 1;
		var eps = JsMath.Pow(2.0, -52.0);
		var tiny = JsMath.Pow(2.0, -966.0);
		var passes = 0;
		while (p > 0)
		{
			check.Tick();
			if (++passes > MaxIterations)
			{
				throw new FcoseException($"The singular value decomposition does not converge in {MaxIterations} passes.");
			}

			int k;
			int kase;
			for (k = p - 2; k >= -1; k--)
			{
				if (k == -1)
				{
					break;
				}

				if (Math.Abs(e[k]) <= tiny + eps * (Math.Abs(s[k]) + Math.Abs(s[k + 1])))
				{
					e[k] = 0.0;
					break;
				}
			}

			if (k == p - 2)
			{
				kase = 4;
			}
			else
			{
				int ks;
				for (ks = p - 1; ks >= k; ks--)
				{
					if (ks == k)
					{
						break;
					}

					var t = (ks != p ? Math.Abs(e[ks]) : 0.0) + (ks != k + 1 ? Math.Abs(e[ks - 1]) : 0.0);
					if (Math.Abs(s[ks]) <= tiny + eps * t)
					{
						s[ks] = 0.0;
						break;
					}
				}

				if (ks == k)
				{
					kase = 3;
				}
				else if (ks == p - 1)
				{
					kase = 1;
				}
				else
				{
					kase = 2;
					k = ks;
				}
			}

			k++;
			switch (kase)
			{
				case 1:
					{
						var f = e[p - 2];
						e[p - 2] = 0.0;
						for (var j = p - 2; j >= k; j--)
						{
							var t = Hypot(s[j], f);
							var cs = s[j] / t;
							var sn = f / t;
							s[j] = t;
							if (j != k)
							{
								f = -sn * e[j - 1];
								e[j - 1] = cs * e[j - 1];
							}

							for (var i = 0; i < n; i++)
							{
								t = cs * v[i][j] + sn * v[i][p - 1];
								v[i][p - 1] = -sn * v[i][j] + cs * v[i][p - 1];
								v[i][j] = t;
							}
						}

						break;
					}

				case 2:
					{
						var f = e[k - 1];
						e[k - 1] = 0.0;
						for (var j = k; j < p; j++)
						{
							var t = Hypot(s[j], f);
							var cs = s[j] / t;
							var sn = f / t;
							s[j] = t;
							f = -sn * e[j];
							e[j] = cs * e[j];
							for (var i = 0; i < m; i++)
							{
								t = cs * u[i][j] + sn * u[i][k - 1];
								u[i][k - 1] = -sn * u[i][j] + cs * u[i][k - 1];
								u[i][j] = t;
							}
						}

						break;
					}

				case 3:
					{
						var scale = Math.Max(Math.Max(Math.Max(Math.Max(Math.Abs(s[p - 1]), Math.Abs(s[p - 2])), Math.Abs(e[p - 2])), Math.Abs(s[k])), Math.Abs(e[k]));
						var sp = s[p - 1] / scale;
						var spm1 = s[p - 2] / scale;
						var epm1 = e[p - 2] / scale;
						var sk = s[k] / scale;
						var ek = e[k] / scale;
						var b = ((spm1 + sp) * (spm1 - sp) + epm1 * epm1) / 2.0;
						var c = sp * epm1 * (sp * epm1);
						var shift = 0.0;
						if (b != 0.0 || c != 0.0)
						{
							shift = Math.Sqrt(b * b + c);
							if (b < 0.0)
							{
								shift = -shift;
							}

							shift = c / (b + shift);
						}

						var f = (sk + sp) * (sk - sp) + shift;
						var g = sk * ek;
						for (var j = k; j < p - 1; j++)
						{
							var t = Hypot(f, g);
							var cs = f / t;
							var sn = g / t;
							if (j != k)
							{
								e[j - 1] = t;
							}

							f = cs * s[j] + sn * e[j];
							e[j] = cs * e[j] - sn * s[j];
							g = sn * s[j + 1];
							s[j + 1] = cs * s[j + 1];
							for (var i = 0; i < n; i++)
							{
								t = cs * v[i][j] + sn * v[i][j + 1];
								v[i][j + 1] = -sn * v[i][j] + cs * v[i][j + 1];
								v[i][j] = t;
							}

							t = Hypot(f, g);
							cs = f / t;
							sn = g / t;
							s[j] = t;
							f = cs * e[j] + sn * s[j + 1];
							s[j + 1] = -sn * e[j] + cs * s[j + 1];
							g = sn * e[j + 1];
							e[j + 1] = cs * e[j + 1];
							if (j < m - 1)
							{
								for (var i = 0; i < m; i++)
								{
									t = cs * u[i][j] + sn * u[i][j + 1];
									u[i][j + 1] = -sn * u[i][j] + cs * u[i][j + 1];
									u[i][j] = t;
								}
							}
						}

						e[p - 2] = f;
						break;
					}

				default:
					{
						if (s[k] <= 0.0)
						{
							s[k] = s[k] < 0.0 ? -s[k] : 0.0;
							for (var i = 0; i <= pp; i++)
							{
								v[i][k] = -v[i][k];
							}
						}

						while (k < pp)
						{
							if (s[k] >= s[k + 1])
							{
								break;
							}

							var t = s[k];
							s[k] = s[k + 1];
							s[k + 1] = t;
							if (k < n - 1)
							{
								for (var i = 0; i < n; i++)
								{
									t = v[i][k + 1];
									v[i][k + 1] = v[i][k];
									v[i][k] = t;
								}
							}

							if (k < m - 1)
							{
								for (var i = 0; i < m; i++)
								{
									t = u[i][k + 1];
									u[i][k + 1] = u[i][k];
									u[i][k] = t;
								}
							}

							k++;
						}

						p--;
						break;
					}
			}
		}

		return new FcoseSvdResult(u, v, s);
	}

	/// <summary><c>sqrt(a^2 + b^2)</c> without under- or overflow, as layout-base computes it.</summary>
	public static double Hypot(double a, double b)
	{
		if (Math.Abs(a) > Math.Abs(b))
		{
			var r = b / a;
			return Math.Abs(a) * Math.Sqrt(1 + r * r);
		}

		if (b != 0)
		{
			var r = a / b;
			return Math.Abs(b) * Math.Sqrt(1 + r * r);
		}

		return 0.0;
	}

	private static double[][] Zeros(int rows, int columns)
	{
		var result = new double[rows][];
		for (var i = 0; i < rows; i++)
		{
			result[i] = new double[columns];
		}

		return result;
	}
}
