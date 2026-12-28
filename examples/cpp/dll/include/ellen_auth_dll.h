#pragma once
// EllenAuth DLL — public C ABI for host EXEs/DLLs (C, C++, C#, Python ctypes…).
//
// Call Ellen_Init first. Every fallible call returns bool; on false, read
// Ellen_LastMessage() (human reason, e.g. "Invalid username or password")
// and Ellen_LastCode() (stable machine code, e.g. "hwid_mismatch").
//
// Strings returned by Ellen_LastMessage / Ellen_LastCode are owned by the
// DLL — copy them before the next call. Hosts in C# P/Invoke them as
// [return: MarshalAs(UnmanagedType.LPUTF8Str)] string.

#ifdef __cplusplus
extern "C" {
#endif

__declspec(dllexport) int Ellen_Init(const char* name, const char* ownerid,
                                     const char* secret, const char* version,
                                     const char* api_url);
__declspec(dllexport) int Ellen_Login(const char* username, const char* password);
__declspec(dllexport) int Ellen_Register(const char* username, const char* password,
                                         const char* key);
__declspec(dllexport) int Ellen_Authenticate(const char* key); // license-only
__declspec(dllexport) int Ellen_Validate(void);
__declspec(dllexport) const char* Ellen_LastMessage(void);
__declspec(dllexport) const char* Ellen_LastCode(void);
__declspec(dllexport) const char* Ellen_GetVar(const char* var_id);

#ifdef __cplusplus
}
#endif
