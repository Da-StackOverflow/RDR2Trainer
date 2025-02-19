#pragma once

#pragma unmanaged

#include "Base.h"

#ifndef Import_h
#define Import_h

#pragma comment(lib, "ScriptHookRDR2.lib")

#define IMPORT __declspec(dllimport)

IMPORT void keyboardHandlerRegister(KeyboardHandler handler);
IMPORT void keyboardHandlerUnregister(KeyboardHandler handler);

IMPORT void scriptWait(uint time);

IMPORT void scriptRegister(HMODULE module, FunctionPtr);
IMPORT void scriptUnregister(HMODULE module);

#endif
