// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../viewer.dart';

final class ViewerRequest {
	String? state = null;
	bool allStates = false;
	String? ending = null;
	String? look = null;
	bool collapsible = false;
	List<String>? collapsedGroups = null;
	String? focus = null;
	int? levelPage = null;
	String? levelFilter = null;

	ViewerRequest();

	ViewerRequest._copy(ViewerRequest other) {
		this.state = other.state;
		this.allStates = other.allStates;
		this.ending = other.ending;
		this.look = other.look;
		this.collapsible = other.collapsible;
		this.collapsedGroups = other.collapsedGroups;
		this.focus = other.focus;
		this.levelPage = other.levelPage;
		this.levelFilter = other.levelFilter;
	}

	ViewerRequest copy() {
		return ViewerRequest._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ViewerRequest && this.state == other.state && this.allStates == other.allStates && this.ending == other.ending && this.look == other.look && this.collapsible == other.collapsible && this.collapsedGroups == other.collapsedGroups && this.focus == other.focus && this.levelPage == other.levelPage && this.levelFilter == other.levelFilter;
	}

	@override
	int get hashCode => Object.hash(this.state, this.allStates, this.ending, this.look, this.collapsible, this.collapsedGroups, this.focus, this.levelPage, this.levelFilter);
}
