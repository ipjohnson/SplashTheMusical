// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../commands.dart';

abstract interface class IStmHost {

	String get version;

	IIconProvider? get icons;

	String readStdin();

	String readText(String path);

	Int32List readBytes(String path);

	void writeText(String path, String text);

	void createFolder(String path);

	void writeStdout(String text);

	void writeStderr(String text);

	String jsonMessage(JsonException exception);

	String? writePng(String path, String svg, double scale, List<String> fonts);
}
