#pragma once

#pragma unmanaged

#ifndef Base_h
#define Base_h

#define WIN32_LEAN_AND_MEAN
#include <Windows.h>

#define null nullptr
#define var auto

typedef unsigned char byte;
typedef signed char sbyte;
typedef unsigned short ushort;
typedef unsigned long uint;
typedef unsigned long long ulong;
typedef long long i64;

// uint key, ushort repeats, byte scanCode, int isExtended, int isWithAlt, int wasDownBefore, int isUpNow
typedef void(*KeyboardHandler)(uint, ushort, byte, int, int, int, int);
typedef void(*FunctionPtr)();

#endif // !Base_h


