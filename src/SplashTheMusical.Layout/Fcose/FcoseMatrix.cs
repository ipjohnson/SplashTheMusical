namespace SplashTheMusical.Layout.Fcose;

/// <summary>
/// layout-base 2.0.1's <c>Matrix</c>, the matrix and vector operations of fcose's spectral layout, with the
/// JavaScript's order of operations.
/// </summary>
internal static class FcoseMatrix
{
	public static double[][] MultMat(double[][] array1, double[][] array2)
	{
		var result = new double[array1.Length][];
		for (var i = 0; i < array1.Length; i++)
		{
			result[i] = new double[array2[0].Length];
			for (var j = 0; j < array2[0].Length; j++)
			{
				for (var k = 0; k < array1[0].Length; k++)
				{
					result[i][j] += array1[i][k] * array2[k][j];
				}
			}
		}

		return result;
	}

	public static double[][] Transpose(double[][] array)
	{
		var result = new double[array[0].Length][];
		for (var i = 0; i < array[0].Length; i++)
		{
			result[i] = new double[array.Length];
			for (var j = 0; j < array.Length; j++)
			{
				result[i][j] = array[j][i];
			}
		}

		return result;
	}

	public static double[] MultCons(double[] array, double constant)
	{
		var result = new double[array.Length];
		for (var i = 0; i < array.Length; i++)
		{
			result[i] = array[i] * constant;
		}

		return result;
	}

	public static double[] MinusOp(double[] array1, double[] array2)
	{
		var result = new double[array1.Length];
		for (var i = 0; i < array1.Length; i++)
		{
			result[i] = array1[i] - array2[i];
		}

		return result;
	}

	public static double DotProduct(double[] array1, double[] array2)
	{
		var product = 0.0;
		for (var i = 0; i < array1.Length; i++)
		{
			product += array1[i] * array2[i];
		}

		return product;
	}

	public static double Mag(double[] array) => Math.Sqrt(DotProduct(array, array));

	public static double[] Normalize(double[] array)
	{
		var result = new double[array.Length];
		var magnitude = Mag(array);
		for (var i = 0; i < array.Length; i++)
		{
			result[i] = array[i] / magnitude;
		}

		return result;
	}

	/// <summary>The array times the centering matrix.</summary>
	public static double[] MultGamma(double[] array)
	{
		var sum = 0.0;
		for (var i = 0; i < array.Length; i++)
		{
			sum += array[i];
		}

		sum *= -1.0 / array.Length;
		var result = new double[array.Length];
		for (var i = 0; i < array.Length; i++)
		{
			result[i] = sum + array[i];
		}

		return result;
	}

	/// <summary><c>0.5 * C * INV * C^T * array</c>, with the minus sign of layout-base on the first product.</summary>
	public static double[] MultL(double[] array, double[][] c, double[][] inv)
	{
		var temp1 = new double[c[0].Length];
		for (var i = 0; i < c[0].Length; i++)
		{
			var sum = 0.0;
			for (var j = 0; j < c.Length; j++)
			{
				sum += -0.5 * c[j][i] * array[j];
			}

			temp1[i] = sum;
		}

		var temp2 = new double[inv.Length];
		for (var i = 0; i < inv.Length; i++)
		{
			var sum = 0.0;
			for (var j = 0; j < inv.Length; j++)
			{
				sum += inv[i][j] * temp1[j];
			}

			temp2[i] = sum;
		}

		var result = new double[c.Length];
		for (var i = 0; i < c.Length; i++)
		{
			var sum = 0.0;
			for (var j = 0; j < c[0].Length; j++)
			{
				sum += c[i][j] * temp2[j];
			}

			result[i] = sum;
		}

		return result;
	}
}
