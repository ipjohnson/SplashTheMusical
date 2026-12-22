// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GitTransform {
	int turn = 0;
	double angle = 0.0;
	double cx = 0.0;
	double cy = 0.0;
	double tx = 0.0;
	double ty = 0.0;
	static final GitTransform None = GitTransform();

	GitTransform.ofGitTurnDoubleDoubleDoubleDoubleDouble(int Turn, double Angle, double Cx, double Cy, double Tx, double Ty) {
		this.turn = Turn;
		this.angle = Angle;
		this.cx = Cx;
		this.cy = Cy;
		this.tx = Tx;
		this.ty = Ty;
	}

	GitTransform();

	GitTransform._copy(GitTransform other) {
		this.turn = other.turn;
		this.angle = other.angle;
		this.cx = other.cx;
		this.cy = other.cy;
		this.tx = other.tx;
		this.ty = other.ty;
	}

	GitTransform copy() {
		return GitTransform._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is GitTransform && this.turn == other.turn && (this.angle == other.angle || (this.angle.isNaN && other.angle.isNaN)) && (this.cx == other.cx || (this.cx.isNaN && other.cx.isNaN)) && (this.cy == other.cy || (this.cy.isNaN && other.cy.isNaN)) && (this.tx == other.tx || (this.tx.isNaN && other.tx.isNaN)) && (this.ty == other.ty || (this.ty.isNaN && other.ty.isNaN));
	}

	@override
	int get hashCode => Object.hash(this.turn, this.angle, this.cx, this.cy, this.tx, this.ty);

	GitBox apply(GitBox box) {
		return (this.turn == 0) ? box : box.rotated(this.angle, this.cx, this.cy, this.tx, this.ty);
	}
}
