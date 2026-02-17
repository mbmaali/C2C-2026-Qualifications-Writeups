#include <stdio.h>
#include <stdlib.h>

typedef struct _object PyObject;

void Py_Initialize(void);
void Py_Finalize(void);
int PyRun_SimpleString(const char *);

int main(int argc, char **argv) {
    Py_Initialize();
    if (argc <= 1) {
        fprintf(stderr, "usage: %s \"code\" [\"code2\" ...]\n", argv[0]);
        Py_Finalize();
        return 1;
    }
    int rc = 0;
    for (int i = 1; i < argc; i++) {
        int r = PyRun_SimpleString(argv[i]);
        if (r != 0) rc = r;
    }
    Py_Finalize();
    return rc;
}
