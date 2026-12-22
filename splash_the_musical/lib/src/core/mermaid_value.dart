// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class MermaidValue {
	bool _boolean = false;
	double _number = 0.0;
	String? _string = null;
	List<MermaidValue>? _items = null;
	Map<String, MermaidValue>? _entries = null;
	static final MermaidValue null_ = MermaidValue.of();
	static final MermaidValue true_ = MermaidValue.ofBool(true);
	static final MermaidValue false_ = MermaidValue.ofBool(false);
	int kind = 0;
	static final MermaidValue emptyMapping = MermaidValue.ofOrderedDictionary(<String, MermaidValue>{});
	static final MermaidValue defaultConfig = MermaidValue.makeDefaultConfig();
	static final MermaidValue assignedDefaultConfig = MermaidValue.makeAssignedDefaultConfig();
	static final MermaidValue? defaultThemeVariables = MermaidValue.makeDefaultThemeVariables();

	MermaidValue.of() {
		this.initOfMermaidValueKind(0);
	}

	MermaidValue.ofMermaidValueKind(int kind) {
		this.initOfMermaidValueKind(kind);
	}

	MermaidValue.ofBool(bool value) {
		this.initOfMermaidValueKind(1);
		this._boolean = value;
	}

	MermaidValue.ofDouble(double value) {
		this.initOfMermaidValueKind(2);
		this._number = value;
	}

	MermaidValue.ofString(String value) {
		this.initOfMermaidValueKind(3);
		this._string = value;
	}

	MermaidValue.ofList(List<MermaidValue> items) {
		this.initOfMermaidValueKind(4);
		this._items = items;
	}

	MermaidValue.ofOrderedDictionary(Map<String, MermaidValue> entries) {
		this.initOfMermaidValueKind(5);
		this._entries = entries;
	}

	bool get boolean_ {
		return (this.kind == 1) ? this._boolean : (throw this.wrongKind(1));
	}

	double get number {
		return (this.kind == 2) ? this._number : (throw this.wrongKind(2));
	}

	String get string {
		return this._string ?? (throw this.wrongKind(3));
	}

	List<MermaidValue> get items {
		return this._items ?? (throw this.wrongKind(4));
	}

	Map<String, MermaidValue> get entries {
		return this._entries ?? (throw this.wrongKind(5));
	}

	MermaidValue? getItem(String key) {
		List<MermaidValue?> value = List<MermaidValue?>.filled(1, null);
		return ((this._entries != null) && (dictionaryTryGetValue<String, MermaidValue>(this._entries!, key, value, null))) ? value[0]! : null;
	}

	int indexOfKey(String key) {
		return (this._entries == null) ? (-1) : (orderedDictionaryIndexOf<String, MermaidValue>(this._entries!, key));
	}

	(String, MermaidValue) entryAt(int index) {
		return orderedDictionaryGetAt<String, MermaidValue>(this._entries!, index);
	}

	static MermaidValue fromBoolean(bool value) {
		return value ? MermaidValue.true_ : MermaidValue.false_;
	}

	static MermaidValue fromNumber(double value) {
		return MermaidValue.ofDouble(value);
	}

	static MermaidValue fromString(String value) {
		return MermaidValue.ofString(value);
	}

	static MermaidValue fromItems(List<MermaidValue> items) {
		return MermaidValue.ofList(items);
	}

	static MermaidValue fromEntries(Map<String, MermaidValue> entries) {
		return MermaidValue.ofOrderedDictionary(entries);
	}

	bool equalsMermaidValue(MermaidValue? other) {
		if (identical(this, other)) {
			return true;
		}
		if ((other == null) || (other!.kind != this.kind)) {
			return false;
		}
		int t19127_s = this.kind;
		if (t19127_s == 1) {
			return this._boolean == other!._boolean;
		} else if (t19127_s == 2) {
			return DoubleTests.equals(this._number, other!._number);
		} else if (t19127_s == 3) {
			return this._string == other!._string;
		} else if (t19127_s == 4) {
			if (this._items!.length != other!._items!.length) {
				return false;
			}
			for (int i = 0; i < this._items!.length; i++) {
				if (!this._items![i].equalsMermaidValue(other!._items![i])) {
					return false;
				}
			}
			return true;
		} else if (t19127_s == 5) {
			if (this._entries!.length != other!._entries!.length) {
				return false;
			}
			for (int i = 0; i < this._entries!.length; i++) {
				(String, MermaidValue) entry = orderedDictionaryGetAt<String, MermaidValue>(this._entries!, i);
				(String, MermaidValue) otherEntry = orderedDictionaryGetAt<String, MermaidValue>(other!._entries!, i);
				if ((!(entry.$1 == otherEntry.$1)) || (!entry.$2.equalsMermaidValue(otherEntry.$2))) {
					return false;
				}
			}
			return true;
		} else {
			return true;
		}
	}

	bool equals(Object? obj) {
		MermaidValue? other = null;
		return ((other = obj is MermaidValue ? obj as MermaidValue : null) != null) && this.equalsMermaidValue(other!);
	}

	@override
	bool operator ==(Object other) => equals(other);

	int getHashCode() {
		int t19128_s;
		return ((t19128_s = this.kind) == 1) ? HashCodeCombine.combineIntInt(this.kind, this._boolean ? 1 : 0) : ((t19128_s == 2) ? HashCodeCombine.combineIntInt(this.kind, HashCodeCombine.hashDouble(this._number)) : ((t19128_s == 3) ? HashCodeCombine.combineIntInt(this.kind, HashCodeCombine.hashString(this._string!)) : ((t19128_s == 4) ? HashCodeCombine.combineIntInt(this.kind, this._items!.length) : ((t19128_s == 5) ? HashCodeCombine.combineIntInt(this.kind, this._entries!.length) : this.kind))));
	}

	@override
	int get hashCode => getHashCode();

	StateError wrongKind(int wanted) {
		return StateError("The value is a ${(this.kind == 0) ? "Null" : ((this.kind == 1) ? "Boolean" : ((this.kind == 2) ? "Number" : ((this.kind == 3) ? "String" : ((this.kind == 4) ? "Sequence" : ((this.kind == 5) ? "Mapping" : NumberFormat.toDecimal(this.kind, 0))))))}, not a ${(wanted == 0) ? "Null" : ((wanted == 1) ? "Boolean" : ((wanted == 2) ? "Number" : ((wanted == 3) ? "String" : ((wanted == 4) ? "Sequence" : ((wanted == 5) ? "Mapping" : NumberFormat.toDecimal(wanted, 0))))))}.");
	}

	static MermaidValue makeDefaultConfig() {
		return (MermaidConfig()).toValue();
	}

	static MermaidValue makeAssignedDefaultConfig() {
		return ConfigMerge.assignToEmpty(MermaidValue.defaultConfig);
	}

	static MermaidValue? makeDefaultThemeVariables() {
		return Theme.variables("default", null);
	}

	void initOfMermaidValueKind(int kind) {
		this.kind = kind;
	}
}
