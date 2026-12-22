// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract base class MermaidDocument {
	String? title = null;
	String? displayMode = null;
	MermaidValue? frontMatterConfig = null;
	MermaidValue? frontMatterAnimation = null;
	DiagramAnimation? animation = null;
	List<MermaidDirective> directives = <MermaidDirective>[];
	String? accessibilityTitle = null;
	String? accessibilityDescription = null;

	String get diagramType;

	T copyPreambleTo<T extends MermaidDocument>(T target) {
		target.title = this.title;
		target.displayMode = this.displayMode;
		target.frontMatterConfig = this.frontMatterConfig;
		target.frontMatterAnimation = this.frontMatterAnimation;
		target.animation = this.animation;
		listAddRange(target.directives, this.directives);
		target.accessibilityTitle = this.accessibilityTitle;
		target.accessibilityDescription = this.accessibilityDescription;
		return target;
	}
}
