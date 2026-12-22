// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../layout.dart';

abstract final class FcoseMatrix {

	static List<Float64List?> multMat(List<Float64List?> array1, List<Float64List?> array2) {
		List<Float64List?> result = List<Float64List?>.filled(array1.length, null);
		for (int i = 0; i < array1.length; i++) {
			result[i] = Float64List(array2[0]!.length);
			for (int j = 0; j < array2[0]!.length; j++) {
				for (int k = 0; k < array1[0]!.length; k++) {
					result[i]![j] += array1[i]![k] * array2[k]![j];
				}
			}
		}
		return result;
	}

	static List<Float64List?> transpose(List<Float64List?> array) {
		List<Float64List?> result = List<Float64List?>.filled(array[0]!.length, null);
		for (int i = 0; i < array[0]!.length; i++) {
			result[i] = Float64List(array.length);
			for (int j = 0; j < array.length; j++) {
				result[i]![j] = array[j]![i];
			}
		}
		return result;
	}

	static Float64List multCons(Float64List array, double constant) {
		Float64List result = Float64List(array.length);
		for (int i = 0; i < array.length; i++) {
			result[i] = array[i] * constant;
		}
		return result;
	}

	static Float64List minusOp(Float64List array1, Float64List array2) {
		Float64List result = Float64List(array1.length);
		for (int i = 0; i < array1.length; i++) {
			result[i] = array1[i] - array2[i];
		}
		return result;
	}

	static double dotProduct(Float64List array1, Float64List array2) {
		double product = 0.0;
		for (int i = 0; i < array1.length; i++) {
			product += array1[i] * array2[i];
		}
		return product;
	}

	static double mag(Float64List array) {
		return math.sqrt(FcoseMatrix.dotProduct(array, array));
	}

	static Float64List normalize(Float64List array) {
		Float64List result = Float64List(array.length);
		double magnitude = FcoseMatrix.mag(array);
		for (int i = 0; i < array.length; i++) {
			result[i] = array[i] / magnitude;
		}
		return result;
	}

	static Float64List multGamma(Float64List array) {
		double sum = 0.0;
		for (int i = 0; i < array.length; i++) {
			sum += array[i];
		}
		sum *= (-1.0) / (array.length.toDouble());
		Float64List result = Float64List(array.length);
		for (int i = 0; i < array.length; i++) {
			result[i] = sum + array[i];
		}
		return result;
	}

	static Float64List multL(Float64List array, List<Float64List?> c, List<Float64List?> inv) {
		Float64List temp1 = Float64List(c[0]!.length);
		for (int i = 0; i < c[0]!.length; i++) {
			double sum = 0.0;
			for (int j = 0; j < c.length; j++) {
				sum += ((-0.5) * c[j]![i]) * array[j];
			}
			temp1[i] = sum;
		}
		Float64List temp2 = Float64List(inv.length);
		for (int i = 0; i < inv.length; i++) {
			double sum = 0.0;
			for (int j = 0; j < inv.length; j++) {
				sum += inv[i]![j] * temp1[j];
			}
			temp2[i] = sum;
		}
		Float64List result = Float64List(c.length);
		for (int i = 0; i < c.length; i++) {
			double sum = 0.0;
			for (int j = 0; j < c[0]!.length; j++) {
				sum += c[i]![j] * temp2[j];
			}
			result[i] = sum;
		}
		return result;
	}
}
