// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlDataParticipant {
	late final String name;
	String? label = null;
	String? type = null;
	String? stereotype = null;
	String? emoji = null;
	String? color = null;
	String? groupId = null;
	bool isStarter = false;

	ZenUmlDataParticipant(String name) {
		this.name = name;
	}

	String get displayName {
		return ((this.label ?? "").isEmpty) ? this.name : this.label!;
	}

	void merge(String? type, String? stereotype, String? emoji, String? label, String? color, String? groupId, bool isStarter) {
		this.type = ZenUmlDataParticipant.truthy(this.type) ? this.type : (type ?? this.type);
		this.stereotype = ZenUmlDataParticipant.truthy(this.stereotype) ? this.stereotype : (stereotype ?? this.stereotype);
		this.emoji = ZenUmlDataParticipant.truthy(this.emoji) ? this.emoji : (emoji ?? this.emoji);
		this.label = ZenUmlDataParticipant.truthy(this.label) ? this.label : (label ?? this.label);
		this.color = ZenUmlDataParticipant.truthy(this.color) ? this.color : (color ?? this.color);
		this.groupId = ZenUmlDataParticipant.truthy(this.groupId) ? this.groupId : (groupId ?? this.groupId);
		this.isStarter |= isStarter;
	}

	static bool truthy(String? value) {
		return !((value ?? "").isEmpty);
	}
}
