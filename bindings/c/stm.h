/*
 * The C interface of SplashTheMusical (STM), which the shared library of src/SplashTheMusical.Native exports.
 * docs/native-library.md describes the options and the report.
 *
 * Every function may be called from many threads at once. All text is UTF-8. The library cannot be unloaded: a dlclose
 * or FreeLibrary of it is not supported.
 */
#ifndef STM_H
#define STM_H

#include <stddef.h>
#include <stdint.h>

#ifdef __cplusplus
extern "C" {
#endif

/* The version of this interface, which stm_abi_version gives. It goes up when a change breaks an old caller. */
#define STM_ABI_VERSION 1

enum {
	STM_DRAWN = 0,
	/* The source is not a diagram STM draws, or it is past a limit. */
	STM_DIAGRAM_ERROR = 1,
	/* An option, a pointer or the encoding of the source is wrong. */
	STM_ARGUMENT_ERROR = 2,
	/* A fault of STM. */
	STM_INTERNAL_ERROR = 3
};

/*
 * Text the library allocated. The caller gives it to stm_free, and never to free. A zero follows the text, which
 * length does not count.
 */
typedef struct stm_buffer {
	uint8_t *data;
	size_t length;
} stm_buffer;

int32_t stm_abi_version(void);

/* The version of STM, such as 0.6.0, as text that ends with a zero. The caller does not free it. */
const char *stm_version(void);

/*
 * Draws a source and gives one of the statuses above.
 *
 * options is a JSON object, or NULL with the length 0 for none.
 * svg is not NULL. It gets the SVG, and is empty unless the status is STM_DRAWN.
 * report may be NULL. It gets a JSON object: its diagnostics, which a drawn diagram may have too, and its message when
 * nothing was drawn. It is empty when the library had no memory to write it.
 *
 * Both buffers are written over without being read, and both are given to stm_free whatever the status.
 */
int32_t stm_render(
	const uint8_t *source, size_t source_length,
	const uint8_t *options, size_t options_length,
	stm_buffer *svg, stm_buffer *report);

/* Releases the text and empties the buffer. A buffer that is empty, or NULL, is left as it is. */
void stm_free(stm_buffer *buffer);

#ifdef __cplusplus
}
#endif

#endif
