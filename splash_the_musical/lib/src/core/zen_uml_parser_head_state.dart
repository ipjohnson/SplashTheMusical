// Written by InauguralSwim from C#. Do not edit.
// ignore_for_file: non_constant_identifier_names, unused_local_variable, unnecessary_this, constant_identifier_names, unnecessary_non_null_assertion, unnecessary_cast, dead_null_aware_expression, unnecessary_null_comparison, invalid_null_aware_operator, equal_elements_in_set
part of '../../core.dart';

abstract final class ZenUmlParserHeadState {
	static const int None = 0;
	static const int Boundary = 1;
	static const int Name = 2;
	static const int Width = 4;
	static const int As = 8;
	static const int Label = 16;
	static const int StereotypeOpen = 32;
	static const int StereotypeName = 64;
	static const int Less = 128;
	static const int EmojiOpen = 256;
	static const int EmojiName = 512;
	static const int EmojiClose = 1024;
	static const int Group = 2048;
	static const int GroupName = 4096;
	static const int Starter = 8192;
	static const int StarterOpen = 16384;
	static const int StarterName = 32768;
	static const int Ended = 65536;
	static const int Incomplete = 50944;
	static const int Boundaries = 6399;
}
