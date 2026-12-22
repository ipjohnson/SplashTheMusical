// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class FcoseSvd {
	static const int MaxIterations = 100000;

	static FcoseSvdResult decompose(List<Float64List?> a, LayoutCheck check) {
		int m = a.length;
		int n = a[0]!.length;
		int nu = math.min(m, n);
		Float64List s = Float64List(math.min(m + 1, n));
		List<Float64List?> u = FcoseSvd.zeros(m, nu);
		List<Float64List?> v = FcoseSvd.zeros(n, n);
		Float64List e = Float64List(n);
		Float64List work = Float64List(m);
		int nct = math.min(m - 1, n);
		int nrt = math.max(0, math.min(n - 2, m));
		for (int k = 0; k < math.max(nct, nrt); k++) {
			check.tick();
			if (k < nct) {
				s[k] = 0.0;
				for (int i = k; i < m; i++) {
					s[k] = FcoseSvd.hypot(s[k], a[i]![k]);
				}
				if (s[k] != 0.0) {
					if (a[k]![k] < 0.0) {
						s[k] = -s[k];
					}
					for (int i = k; i < m; i++) {
						a[i]![k] /= s[k];
					}
					a[k]![k] += 1.0;
				}
				s[k] = -s[k];
			}
			for (int j = k + 1; j < n; j++) {
				if ((k < nct) && (s[k] != 0.0)) {
					double t = 0.0;
					for (int i = k; i < m; i++) {
						t += a[i]![k] * a[i]![j];
					}
					t = (-t) / a[k]![k];
					for (int i = k; i < m; i++) {
						a[i]![j] += t * a[i]![k];
					}
				}
				e[j] = a[k]![j];
			}
			if (k < nct) {
				for (int i = k; i < m; i++) {
					u[i]![k] = a[i]![k];
				}
			}
			if (k < nrt) {
				e[k] = 0.0;
				for (int i = k + 1; i < n; i++) {
					e[k] = FcoseSvd.hypot(e[k], e[i]);
				}
				if (e[k] != 0.0) {
					if (e[k + 1] < 0.0) {
						e[k] = -e[k];
					}
					for (int i = k + 1; i < n; i++) {
						e[i] /= e[k];
					}
					e[k + 1] += 1.0;
				}
				e[k] = -e[k];
				if (((k + 1) < m) && (e[k] != 0.0)) {
					for (int i = k + 1; i < m; i++) {
						work[i] = 0.0;
					}
					for (int j = k + 1; j < n; j++) {
						for (int i = k + 1; i < m; i++) {
							work[i] += e[j] * a[i]![j];
						}
					}
					for (int j = k + 1; j < n; j++) {
						double t = (-e[j]) / e[k + 1];
						for (int i = k + 1; i < m; i++) {
							a[i]![j] += t * work[i];
						}
					}
				}
				for (int i = k + 1; i < n; i++) {
					v[i]![k] = e[i];
				}
			}
		}
		int p = math.min(n, m + 1);
		if (nct < n) {
			s[nct] = a[nct]![nct];
		}
		if (m < p) {
			s[p - 1] = 0.0;
		}
		if ((nrt + 1) < p) {
			e[nrt] = a[nrt]![p - 1];
		}
		e[p - 1] = 0.0;
		for (int j = nct; j < nu; j++) {
			for (int i = 0; i < m; i++) {
				u[i]![j] = 0.0;
			}
			u[j]![j] = 1.0;
		}
		for (int k = nct - 1; k >= 0; k--) {
			check.tick();
			if (s[k] != 0.0) {
				for (int j = k + 1; j < nu; j++) {
					double t = 0.0;
					for (int i = k; i < m; i++) {
						t += u[i]![k] * u[i]![j];
					}
					t = (-t) / u[k]![k];
					for (int i = k; i < m; i++) {
						u[i]![j] += t * u[i]![k];
					}
				}
				for (int i = k; i < m; i++) {
					u[i]![k] = -u[i]![k];
				}
				u[k]![k] = 1.0 + u[k]![k];
				for (int i = 0; i < (k - 1); i++) {
					u[i]![k] = 0.0;
				}
			} else {
				for (int i = 0; i < m; i++) {
					u[i]![k] = 0.0;
				}
				u[k]![k] = 1.0;
			}
		}
		for (int k = n - 1; k >= 0; k--) {
			check.tick();
			if ((k < nrt) && (e[k] != 0.0)) {
				for (int j = k + 1; j < nu; j++) {
					double t = 0.0;
					for (int i = k + 1; i < n; i++) {
						t += v[i]![k] * v[i]![j];
					}
					t = (-t) / v[k + 1]![k];
					for (int i = k + 1; i < n; i++) {
						v[i]![j] += t * v[i]![k];
					}
				}
			}
			for (int i = 0; i < n; i++) {
				v[i]![k] = 0.0;
			}
			v[k]![k] = 1.0;
		}
		int pp = p - 1;
		double eps = JsMath.pow(2.0, -52.0);
		double tiny = JsMath.pow(2.0, -966.0);
		int passes = 0;
		while (p > 0) {
			check.tick();
			if ((++passes) > 100000) {
				throw FcoseException("The singular value decomposition does not converge in 100000 passes.");
			}
			int k;
			int kase;
			for (k = p - 2; k >= (-1); k--) {
				if (k == (-1)) {
					break;
				}
				if (e[k].abs() <= (tiny + (eps * (s[k].abs() + s[k + 1].abs())))) {
					e[k] = 0.0;
					break;
				}
			}
			if (k == (p - 2)) {
				kase = 4;
			} else {
				int ks;
				for (ks = p - 1; ks >= k; ks--) {
					if (ks == k) {
						break;
					}
					double t = ((ks != p) ? e[ks].abs() : 0.0) + ((ks != (k + 1)) ? e[ks - 1].abs() : 0.0);
					if (s[ks].abs() <= (tiny + (eps * t))) {
						s[ks] = 0.0;
						break;
					}
				}
				if (ks == k) {
					kase = 3;
				} else if (ks == (p - 1)) {
					kase = 1;
				} else {
					kase = 2;
					k = ks;
				}
			}
			k++;
			if (kase == 1) {
				double f = e[p - 2];
				e[p - 2] = 0.0;
				for (int j = p - 2; j >= k; j--) {
					double t = FcoseSvd.hypot(s[j], f);
					double cs = s[j] / t;
					double sn = f / t;
					s[j] = t;
					if (j != k) {
						f = (-sn) * e[j - 1];
						e[j - 1] = cs * e[j - 1];
					}
					for (int i = 0; i < n; i++) {
						t = (cs * v[i]![j]) + (sn * v[i]![p - 1]);
						v[i]![p - 1] = ((-sn) * v[i]![j]) + (cs * v[i]![p - 1]);
						v[i]![j] = t;
					}
				}
			} else if (kase == 2) {
				double f = e[k - 1];
				e[k - 1] = 0.0;
				for (int j = k; j < p; j++) {
					double t = FcoseSvd.hypot(s[j], f);
					double cs = s[j] / t;
					double sn = f / t;
					s[j] = t;
					f = (-sn) * e[j];
					e[j] = cs * e[j];
					for (int i = 0; i < m; i++) {
						t = (cs * u[i]![j]) + (sn * u[i]![k - 1]);
						u[i]![k - 1] = ((-sn) * u[i]![j]) + (cs * u[i]![k - 1]);
						u[i]![j] = t;
					}
				}
			} else if (kase == 3) {
				double scale = math.max(math.max(math.max(math.max(s[p - 1].abs(), s[p - 2].abs()), e[p - 2].abs()), s[k].abs()), e[k].abs());
				double sp = s[p - 1] / scale;
				double spm1 = s[p - 2] / scale;
				double epm1 = e[p - 2] / scale;
				double sk = s[k] / scale;
				double ek = e[k] / scale;
				double b = (((spm1 + sp) * (spm1 - sp)) + (epm1 * epm1)) / 2.0;
				double c = (sp * epm1) * (sp * epm1);
				double shift = 0.0;
				if ((b != 0.0) || (c != 0.0)) {
					shift = math.sqrt((b * b) + c);
					if (b < 0.0) {
						shift = -shift;
					}
					shift = c / (b + shift);
				}
				double f = ((sk + sp) * (sk - sp)) + shift;
				double g = sk * ek;
				for (int j = k; j < (p - 1); j++) {
					double t = FcoseSvd.hypot(f, g);
					double cs = f / t;
					double sn = g / t;
					if (j != k) {
						e[j - 1] = t;
					}
					f = (cs * s[j]) + (sn * e[j]);
					e[j] = (cs * e[j]) - (sn * s[j]);
					g = sn * s[j + 1];
					s[j + 1] = cs * s[j + 1];
					for (int i = 0; i < n; i++) {
						t = (cs * v[i]![j]) + (sn * v[i]![j + 1]);
						v[i]![j + 1] = ((-sn) * v[i]![j]) + (cs * v[i]![j + 1]);
						v[i]![j] = t;
					}
					t = FcoseSvd.hypot(f, g);
					cs = f / t;
					sn = g / t;
					s[j] = t;
					f = (cs * e[j]) + (sn * s[j + 1]);
					s[j + 1] = ((-sn) * e[j]) + (cs * s[j + 1]);
					g = sn * e[j + 1];
					e[j + 1] = cs * e[j + 1];
					if (j < (m - 1)) {
						for (int i = 0; i < m; i++) {
							t = (cs * u[i]![j]) + (sn * u[i]![j + 1]);
							u[i]![j + 1] = ((-sn) * u[i]![j]) + (cs * u[i]![j + 1]);
							u[i]![j] = t;
						}
					}
				}
				e[p - 2] = f;
			} else {
				if (s[k] <= 0.0) {
					s[k] = (s[k] < 0.0) ? (-s[k]) : 0.0;
					for (int i = 0; i <= pp; i++) {
						v[i]![k] = -v[i]![k];
					}
				}
				while (k < pp) {
					if (s[k] >= s[k + 1]) {
						break;
					}
					double t = s[k];
					s[k] = s[k + 1];
					s[k + 1] = t;
					if (k < (n - 1)) {
						for (int i = 0; i < n; i++) {
							t = v[i]![k + 1];
							v[i]![k + 1] = v[i]![k];
							v[i]![k] = t;
						}
					}
					if (k < (m - 1)) {
						for (int i = 0; i < m; i++) {
							t = u[i]![k + 1];
							u[i]![k + 1] = u[i]![k];
							u[i]![k] = t;
						}
					}
					k++;
				}
				p--;
			}
		}
		return FcoseSvdResult(u, v, s);
	}

	static double hypot(double a, double b) {
		if (a.abs() > b.abs()) {
			double r = b / a;
			return a.abs() * math.sqrt(1.0 + (r * r));
		}
		if (b != 0.0) {
			double r = a / b;
			return b.abs() * math.sqrt(1.0 + (r * r));
		}
		return 0.0;
	}

	static List<Float64List?> zeros(int rows, int columns) {
		List<Float64List?> result = List<Float64List?>.filled(rows, null);
		for (int i = 0; i < rows; i++) {
			result[i] = Float64List(columns);
		}
		return result;
	}
}
