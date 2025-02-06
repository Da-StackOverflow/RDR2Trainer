#pragma once

#define WIN32_LEAN_AND_MEAN
import <windows.h>;
import "Base.h";

#ifndef Import_h
#define Import_h

#pragma comment(lib, "ScriptHookRDR2.lib")

// Register keyboard handler
// must be called on dll attach
__declspec(dllimport) void keyboardHandlerRegister(KeyboardHandler handler);

// Unregister keyboard handler
// must be called on dll detach
__declspec(dllimport) void keyboardHandlerUnregister(KeyboardHandler handler);

/* scripts */

__declspec(dllimport) void scriptWait(uint time);
__declspec(dllimport) void scriptRegister(HMODULE module, FunctionPtr);
__declspec(dllimport) void scriptRegisterAdditionalThread(HMODULE module, FunctionPtr);
__declspec(dllimport) void scriptUnregister(HMODULE module);
__declspec(dllimport) void scriptUnregister(FunctionPtr); // deprecated

__declspec(dllimport) void nativeInit(ulong hash);
__declspec(dllimport) void nativePush64(ulong val);
__declspec(dllimport) ulong* nativeCall();

// Returns pointer to global variable
// make sure that you check game version before accessing globals because
// ids may differ between patches
__declspec(dllimport) ulong* getGlobalPtr(int globalId);

/* world */

// Get entities from internal pools
// return value represents filled array elements count
// can be called only in the same thread as natives
__declspec(dllimport) int worldGetAllVehicles(int* arr, int arrSize);
__declspec(dllimport) int worldGetAllPeds(int* arr, int arrSize);
__declspec(dllimport) int worldGetAllObjects(int* arr, int arrSize);
__declspec(dllimport) int worldGetAllPickups(int* arr, int arrSize);

/* misc */

// Returns base object pointer using it's script handle
// make sure that you check game version before accessing object fields because
// offsets may differ between patches
__declspec(dllimport) byte* getScriptHandleBaseAddress(int handle);

enum eGameVersion : int
{
	VER_AUTO,
	VER_1_0_1207_60_RGS,
	VER_1_0_1207_69_RGS,

	VER_SIZE,
	VER_UNK = -1
};

__declspec(dllimport) eGameVersion getGameVersion();

#endif
