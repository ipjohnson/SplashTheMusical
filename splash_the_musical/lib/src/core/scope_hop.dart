// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ScopeHop {
	late ScopeElement from;
	late ScopeElement to;
	late List<ScopeElement> links;
	bool reply = false;
	String? text = null;

	ScopeHop(ScopeElement From, ScopeElement To, List<ScopeElement> Links, bool Reply, String? Text) {
		this.from = From;
		this.to = To;
		this.links = Links;
		this.reply = Reply;
		this.text = Text;
	}

	ScopeHop._copy(ScopeHop other) {
		this.from = other.from;
		this.to = other.to;
		this.links = other.links;
		this.reply = other.reply;
		this.text = other.text;
	}

	ScopeHop copy() {
		return ScopeHop._copy(this);
	}

	@override
	bool operator ==(Object other) {
		return other is ScopeHop && this.from == other.from && this.to == other.to && this.links == other.links && this.reply == other.reply && this.text == other.text;
	}

	@override
	int get hashCode => Object.hash(this.from, this.to, this.links, this.reply, this.text);

	String get target {
		String? id = null;
		ScopeElement t4744_p;
		List<ScopeElement> t4743_p;
		return (((!this.reply) && (((t4743_p = this.links) != null) && ((t4743_p.length == 1) && ((identical(t4744_p = t4743_p[0], t4744_p)) || true)))) && ((id = t4744_p.sourceId ?? ((t4744_p.element.kind == 4) ? t4744_p.element.id : null)) != null)) ? id! : "${"${this.from.sourceId ?? ""}-->${this.to.sourceId ?? ""}"}${(this.text == null) ? "" : " |${this.text!}|"}";
	}
}
