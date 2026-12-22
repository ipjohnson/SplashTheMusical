// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class PictureLabelBackground {
	String? faded = null;
	late String paint;

	PictureLabelBackground(String? Faded, String Paint) {
		this.faded = Faded;
		this.paint = Paint;
	}

	PictureLabelBackground._copy(PictureLabelBackground other) {
		this.faded = other.faded;
		this.paint = other.paint;
	}

	PictureLabelBackground copy() {
		return PictureLabelBackground._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is PictureLabelBackground && this.faded == other.faded && this.paint == other.paint;
	}

	@override
	int get hashCode => Object.hash(this.faded, this.paint);

	static PictureLabelBackground? of(String? edgeLabelBackground) {
		if (edgeLabelBackground == null) {
			return null;
		}
		String? faded;
		try {
			faded = Khroma.fade(edgeLabelBackground!, 0.5);
		} catch (t10410_e) {
			if (t10410_e is MermaidFormatException) {
				faded = null;
			} else {
				rethrow;
			}
		}
		return PictureLabelBackground(faded, edgeLabelBackground!);
	}
}
