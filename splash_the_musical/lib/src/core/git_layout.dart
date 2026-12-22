// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class GitLayout extends DiagramLayout {
	(String, String)? gradient = null;
	String? dropShadow = null;
	List<GitBranchPart> branches = <GitBranchPart>[];
	List<GitArrow> arrows = <GitArrow>[];
	List<GitCommitPart> commits = <GitCommitPart>[];
	GitTitle? title = null;

	GitLayout(double width, double? height, SvgViewBox? viewBox) : super(width, height) {
		this.viewBox = viewBox;
	}
}
