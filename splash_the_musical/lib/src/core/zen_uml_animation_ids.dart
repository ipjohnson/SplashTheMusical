// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class ZenUmlAnimationIds {
	final Map<String, int> _messages = <String, int>{};
	final Map<String, int> _activations = <String, int>{};

	ZenUmlAnimationIds(ZenUmlLayout layout) {
		if (layout == null) {
			throw ArgumentError("ArgumentNullException: layout");
		}
		List<ZenUmlSent> t18043_l = layout.sent;
		int t18044_n = t18043_l.length;
		for (int t18045_i = 0; t18045_i < t18044_n; t18045_i++) {
			ZenUmlSent message = t18043_l[t18045_i];
			{
				dictionaryTryAdd(this._messages, message.number, this._messages.length);
				if (message.occurs) {
					dictionaryTryAdd(this._activations, message.number, this._activations.length);
				}
			}
		}
	}

	int message(String? number) {
		Int32List index = Int32List(1);
		return ((number != null) && (dictionaryTryGetValue<String, int>(this._messages, number!, index, 0))) ? index[0] : (-1);
	}

	int activation(String? number) {
		Int32List index = Int32List(1);
		return ((number != null) && (dictionaryTryGetValue<String, int>(this._activations, number!, index, 0))) ? index[0] : (-1);
	}
}
