// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

final class TomlValue {
	String? _text = null;
	int _integer = 0;
	double _float = 0.0;
	bool _boolean = false;
	TomlDateTime _dateTime = TomlDateTime();
	List<TomlValue>? _items = null;
	Map<String, TomlValue>? _entries = null;
	int kind = 0;
	int line = 0;
	int column = 0;
	int keyLine = 0;
	int keyColumn = 0;
	bool isArrayOfTables = false;
	int origin = 0;

	TomlValue.ofTomlValueKindIntInt(int kind, int line, int column) {
		this.initOfTomlValueKindIntInt(kind, line, column);
	}

	TomlValue.ofTomlValueKindIntIntString(int kind, int line, int column, String text) {
		this.initOfTomlValueKindIntIntString(kind, line, column, text);
	}

	TomlValue.ofLongIntInt(int value, int line, int column) {
		this.initOfTomlValueKindIntInt(1, line, column);
		this._integer = value;
	}

	TomlValue.ofDoubleIntInt(double value, int line, int column) {
		this.initOfTomlValueKindIntInt(2, line, column);
		this._float = value;
	}

	TomlValue.ofBoolIntInt(bool value, int line, int column) {
		this.initOfTomlValueKindIntInt(3, line, column);
		this._boolean = value;
	}

	TomlValue.ofTomlValueKindTomlDateTimeStringIntInt(int kind, TomlDateTime value, String text, int line, int column) {
		this.initOfTomlValueKindIntIntString(kind, line, column, text);
		this._dateTime = value;
	}

	TomlValue.ofListIntInt(List<TomlValue> items, int line, int column) {
		this.initOfTomlValueKindIntInt(8, line, column);
		this._items = items;
	}

	TomlValue.ofTomlTableOriginIntInt(int origin, int line, int column) {
		this.initOfTomlValueKindIntInt(9, line, column);
		this._entries = <String, TomlValue>{};
		this.origin = origin;
	}

	String get text {
		return this._text ?? (throw this.wrongKind(0));
	}

	int get integer {
		return (this.kind == 1) ? this._integer : (throw this.wrongKind(1));
	}

	double get float_ {
		return (this.kind == 2) ? this._float : (throw this.wrongKind(2));
	}

	bool get boolean_ {
		return (this.kind == 3) ? this._boolean : (throw this.wrongKind(3));
	}

	TomlDateTime get dateTime {
		return this.isDateTime ? this._dateTime : (throw this.wrongKind(4));
	}

	List<TomlValue> get items {
		return this._items ?? (throw this.wrongKind(8));
	}

	Map<String, TomlValue> get entries {
		return this._entries ?? (throw this.wrongKind(9));
	}

	bool get isDateTime {
		int t21298_p;
		return ((((t21298_p = this.kind) == 4) || (t21298_p == 5)) || (t21298_p == 6)) || (t21298_p == 7);
	}

	TomlValue? getItem(String key) {
		List<TomlValue?> value = List<TomlValue?>.filled(1, null);
		return ((this._entries != null) && (dictionaryTryGetValue<String, TomlValue>(this._entries!, key, value, null))) ? value[0]! : null;
	}

	(String, TomlValue) entryAt(int index) {
		return orderedDictionaryGetAt<String, TomlValue>(this._entries ?? (throw this.wrongKind(9)), index);
	}

	static TomlValue fromString(String value, int line, int column) {
		return TomlValue.ofTomlValueKindIntIntString(0, line, column, value);
	}

	static TomlValue fromInteger(int value, int line, int column) {
		return TomlValue.ofLongIntInt(value, line, column);
	}

	static TomlValue fromFloat(double value, int line, int column) {
		return TomlValue.ofDoubleIntInt(value, line, column);
	}

	static TomlValue fromBoolean(bool value, int line, int column) {
		return TomlValue.ofBoolIntInt(value, line, column);
	}

	static TomlValue fromDateTime(int kind, TomlDateTime value, String text, int line, int column) {
		return TomlValue.ofTomlValueKindTomlDateTimeStringIntInt(kind, value, text, line, column);
	}

	static TomlValue newArray(int line, int column) {
		return TomlValue.ofListIntInt(<TomlValue>[], line, column);
	}

	static TomlValue newTable(int origin, int line, int column) {
		return TomlValue.ofTomlTableOriginIntInt(origin, line, column);
	}

	void add(TomlValue item) {
		(this._items ?? (throw this.wrongKind(8))).add(item);
	}

	bool tryAdd(String key, TomlValue value, int keyLine, int keyColumn) {
		if (!dictionaryTryAdd(this._entries ?? (throw this.wrongKind(9)), key, value)) {
			return false;
		}
		value.keyLine = keyLine;
		value.keyColumn = keyColumn;
		return true;
	}

	void defineByHeader(int line, int column, int keyLine, int keyColumn) {
		this.origin = 2;
		this.line = line;
		this.column = column;
		this.keyLine = keyLine;
		this.keyColumn = keyColumn;
	}

	String get typeName {
		int t21299_s;
		return ((t21299_s = this.kind) == 0) ? "string" : ((t21299_s == 1) ? "integer" : ((t21299_s == 2) ? "float" : ((t21299_s == 3) ? "boolean" : ((t21299_s == 4) ? "offset date-time" : ((t21299_s == 5) ? "local date-time" : ((t21299_s == 6) ? "local date" : ((t21299_s == 7) ? "local time" : ((t21299_s == 8) ? (this.isArrayOfTables ? "array of tables" : "array") : ((this.origin == 4) ? "inline table" : "table")))))))));
	}

	StateError wrongKind(int expected) {
		return StateError("The TOML value's kind is ${(this.kind == 0) ? "String" : ((this.kind == 1) ? "Integer" : ((this.kind == 2) ? "Float" : ((this.kind == 3) ? "Boolean" : ((this.kind == 4) ? "OffsetDateTime" : ((this.kind == 5) ? "LocalDateTime" : ((this.kind == 6) ? "LocalDate" : ((this.kind == 7) ? "LocalTime" : ((this.kind == 8) ? "Array" : ((this.kind == 9) ? "Table" : NumberFormat.toDecimal(this.kind, 0))))))))))}, not ${(expected == 0) ? "String" : ((expected == 1) ? "Integer" : ((expected == 2) ? "Float" : ((expected == 3) ? "Boolean" : ((expected == 4) ? "OffsetDateTime" : ((expected == 5) ? "LocalDateTime" : ((expected == 6) ? "LocalDate" : ((expected == 7) ? "LocalTime" : ((expected == 8) ? "Array" : ((expected == 9) ? "Table" : NumberFormat.toDecimal(expected, 0))))))))))}.");
	}

	void initOfTomlValueKindIntInt(int kind, int line, int column) {
		this.kind = kind;
		this.line = line;
		this.column = column;
	}

	void initOfTomlValueKindIntIntString(int kind, int line, int column, String text) {
		this.initOfTomlValueKindIntInt(kind, line, column);
		this._text = text;
	}
}
