#pragma once

#pragma unmanaged
#include "Base.h"
#include "Export.h"

#pragma managed

#ifndef CS_CPP_Bridge_h
#define CS_CPP_Bridge_h

using namespace System;
using namespace System::IO;
using namespace System::Reflection;
using namespace System::Collections::Generic;

public ref class ProxyObject : public MarshalByRefObject
{
private:
	Assembly^ assembly = nullptr;
	Dictionary<String^, Type^>^ types;
	Dictionary<String^, MethodInfo^>^ methods;
	Dictionary<String^, Object^>^ objects;

public:
	ProxyObject()
	{
		assembly = Assembly::LoadFile(Path::GetFullPath("RDR2Script.dll"));
		types = gcnew Dictionary<String^, Type^>();
		methods = gcnew Dictionary<String^, MethodInfo^>();
		objects = gcnew Dictionary<String^, Object^>();
	}

	~ProxyObject() {
		types->Clear();
		methods->Clear();
		objects->Clear();
		types = nullptr;
		methods = nullptr;
		objects = nullptr;
		assembly = nullptr;
	}

	void Invoke(String^ fullClassName, String^ methodName)
	{
		Type^ tp = nullptr;
		MethodInfo^ method = nullptr;
		Object^ obj = nullptr;
		if (!types->TryGetValue(fullClassName, tp))
		{
			tp = assembly->GetType(fullClassName);
			types->Add(fullClassName, tp);
		}
		if (!methods->TryGetValue(fullClassName + methodName, method))
		{
			method = tp->GetMethod(methodName);
			methods->Add(fullClassName + methodName, method);
		}

		if (!objects->TryGetValue(fullClassName + methodName, obj))
		{

			obj = Activator::CreateInstance(tp);
			objects->Add(fullClassName + methodName, obj);
		}
		method->Invoke(obj, nullptr);
	}

	void Invoke(String^ fullClassName, String^ methodName, array<Object^>^ args)
	{
		Type^ tp = nullptr;
		MethodInfo^ method = nullptr;
		Object^ obj = nullptr;
		if (!types->TryGetValue(fullClassName, tp))
		{
			tp = assembly->GetType(fullClassName);
			types->Add(fullClassName, tp);
		}
		if (!methods->TryGetValue(fullClassName + methodName, method))
		{
			method = tp->GetMethod(methodName);
			methods->Add(fullClassName + methodName, method);
		}
		if (!objects->TryGetValue(fullClassName + methodName, obj))
		{
			obj = Activator::CreateInstance(tp);
			objects->Add(fullClassName + methodName, obj);
		}
		method->Invoke(obj, args);
	}
};

public enum ScriptState {
	Loading,
	Loaded,
	Unloading,
	Unloaded
};

public ref class Bridge
{
private:
	static ProxyObject^ _obj = nullptr;
	static long long _operateTime = 0;
	static ScriptState _scriptState = ScriptState::Unloaded;
	static String^ callingDomainName = Path::GetFullPath("RDR2Asi.asi");
	static array<Object^>^ args = { 0, false };
public:

	static void Unload()
	{
		long long time = GetTimeTicks();
		if (_scriptState == ScriptState::Loaded && time - _operateTime > 3000)
		{
			_operateTime = time;
			_scriptState = ScriptState::Unloading;
		}
	}

	static void OnUnload()
	{
		_obj->Invoke("Entry", "OnClose");
		delete _obj;
		_obj = nullptr;
		_operateTime = GetTimeTicks();
		_scriptState = ScriptState::Unloaded;
	}

	static void Load()
	{
		long long time = GetTimeTicks();
		if (_scriptState == ScriptState::Unloaded && time - _operateTime > 3000)
		{
			_operateTime = time;
			_scriptState = ScriptState::Loading;
		}
	}

	static void OnLoad()
	{
		_obj = static_cast<ProxyObject^>(AppDomain::CurrentDomain->CreateInstanceFromAndUnwrap(callingDomainName, "ProxyObject"));
		_obj->Invoke("Entry", "OnStart");
		_operateTime = GetTimeTicks();
		_scriptState = ScriptState::Loaded;
	}


	static void OnTick()
	{
		try {
			switch (_scriptState)
			{
			case ScriptState::Loaded:
				_obj->Invoke("Entry", "OnGameFrame");
				break;
			case ScriptState::Loading:
				OnLoad();
				break;
			case ScriptState::Unloading:
				OnUnload();
				break;
			}
		}
		catch (Exception^ e) {
			File::AppendAllText("RDR2TrainerError.log", e->Message + "\n" + e->StackTrace + "\n");
		}
	}

	static void SendKeyoardMessage(uint key, ushort repeats, byte scanCode, int isExtended, int isWithAlt, int wasDownBefore, int isUpNow)
	{
		switch (_scriptState)
		{
		case ScriptState::Loaded:
			if (key == VK_F8)
			{
				Unload();
			}
			else if (0 < key && key < 256)
			{
				args[0] = key;
				args[1] = isUpNow == 1;
				_obj->Invoke("Entry", "OnReceiveInputMessage", args);
			}
			break;
		case ScriptState::Unloaded:
			if (key == VK_F8)
			{
				Load();
			}
			break;
		}
	}
};

static void Execute() {
	while (true) {
		Bridge::OnTick();
		scriptWait(0);
	}
}

static void Release() {
	Bridge::OnUnload();
	File::AppendAllText("RDR2Trainer.log", "Quit Asi");
}

static void ScriptMain() {
	File::AppendAllText("RDR2Trainer.log", "Load Asi");
	Bridge::Load();
	Execute();
}

static void ScriptKeyboardMessage(uint key, ushort repeats, byte scanCode, int isExtended, int isWithAlt, int wasDownBefore, int isUpNow) {
	Bridge::SendKeyoardMessage(key, repeats, scanCode, isExtended, isWithAlt, wasDownBefore, isUpNow);
}

#endif // !CS_CPP_Bridge_h
