#include <stdint.h>
#include <stdlib.h>

// This bootstrap has no managed EH. Arithmetic faults terminate the process.
int32_t vita_div(int32_t x, int32_t y) {
    if (!y || (x == INT32_MIN && y == -1)) abort();
    return x / y;
}

uint32_t vita_udiv(uint32_t x, uint32_t y) {
    if (!y) abort();
    return x / y;
}
