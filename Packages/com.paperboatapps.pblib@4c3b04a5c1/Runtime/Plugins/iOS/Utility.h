
#pragma once

#if defined(__cplusplus)
extern "C" {
#endif
static char* cStringCopy(const char* string) {
    if (string == NULL)
        return NULL;

    char* res = (char*)malloc(strlen(string) + 1);
    strcpy(res, string);

    return res;
}
#if defined(__cplusplus)
}
#endif
