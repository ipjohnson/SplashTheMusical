/* Draws the Mermaid source of the standard input, in the attribute output when it has the argument "attributes". */
#include <stdio.h>
#include <stdlib.h>
#include <string.h>

#include "stm.h"

int main(int argc, char **argv)
{
	static uint8_t source[1 << 20];
	const size_t length = fread(source, 1, sizeof source, stdin);
	const char *options = argc > 1 && strcmp(argv[1], "attributes") == 0 ? "{\"output\":\"attributes\"}" : "{}";

	if (stm_abi_version() != STM_ABI_VERSION) {
		fprintf(stderr, "The library is not of this stm.h.\n");
		return 1;
	}

	stm_buffer svg;
	stm_buffer report;
	const int32_t status = stm_render(source, length, (const uint8_t *)options, strlen(options), &svg, &report);
	if (status == STM_DRAWN) {
		fwrite(svg.data, 1, svg.length, stdout);
	} else {
		fprintf(stderr, "%s\n", report.data != NULL ? (const char *)report.data : "out of memory");
	}

	stm_free(&svg);
	stm_free(&report);
	return status;
}
