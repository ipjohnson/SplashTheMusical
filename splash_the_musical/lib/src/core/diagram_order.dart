// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class DiagramOrder {
	late DiagramModuleBase module;
	late MermaidDocument document;
	late AnimationScope scope;
	ResourceLimits? limits = null;
	ScreenWalk? _walk = null;

	DiagramOrder(DiagramModuleBase module, MermaidDocument document, AnimationScope scope, ResourceLimits? limits) {
		this.module = module;
		this.document = document;
		this.scope = scope;
		this.limits = limits;
	}

	AnimationOrder natural(String? from) {
		return this.module.naturalOrder(this.document, this.scope, from);
	}

	String auto() {
		return this.module.auto(this.document, this.scope);
	}

	PointPick? point() {
		return this.module.point(this.document, this.scope);
	}

	List<String>? flowPath() {
		return this.module.flowPath(this.document, this.scope);
	}

	ScreenWalk? walk() {
		return this._walk = this._walk ?? this.module.walk(this.document, this.scope, this.limits ?? ResourceLimits.default_);
	}
}
