// ELLEN AUTH — C++ DLL Example (Class Library, exported C functions)
// Target: within Windows apps: dll (injected into a host process)
// Build (Visual Studio): create a DLL project, add EllenAuth.hpp, build.
// Build (CMake):         cmake -B build && cmake --build build
// On Windows the SDK uses WinHTTP only — no curl/JSON dependencies.
//
// Host usage:
//   Ellen_Init("MyApp", "OWNERID", "secret", "1.0", "https://auth.ellencloud.app");
//   if (!Ellen_Login("user", "pass")) show Ellen_LastMessage();
//   Ellen_Register("user", "pass", "ELLEN-XXXX-XXXX-XXXX-XXXX");

#include "../../../sdk/cpp/EllenAuth.hpp"
#include <string>

#ifdef _WIN32
#define EXPORT extern "C" __declspec(dllexport)
#else
#define EXPORT extern "C"
#endif

static EllenAuth::EllenAuth* g_auth = nullptr;
static std::string g_last_message;
static std::string g_last_code;

static void remember(const EllenAuth::EllenAuth* a, const std::exception& e) {
    g_last_message = a && !a->response.message.empty() ? a->response.message : e.what();
    g_last_code = a ? a->response.code : "";
}

// Host EXE/DLL must call this first.
EXPORT bool Ellen_Init(const char* name, const char* ownerid, const char* secret,
                       const char* version, const char* api_url) {
    try {
        delete g_auth;
        g_auth = nullptr;
        g_auth = new EllenAuth::EllenAuth(
            name, ownerid, secret,
            version ? version : "1.0",
            api_url ? api_url : "https://auth.ellencloud.app");
        bool ok = g_auth->init();
        if (ok) { g_last_message = g_auth->response.message; g_last_code = g_auth->response.code; }
        return ok;
    } catch (const std::exception& e) {
        remember(g_auth, e);
        return false;
    }
}

// Key-only login. On failure returns false; reason is in Ellen_LastMessage()/Ellen_LastCode().
EXPORT bool Ellen_Authenticate(const char* key) {
    if (!g_auth || !key) return false;
    try {
        g_auth->license(key);
        return g_auth->validate();
    } catch (const std::exception& e) {
        remember(g_auth, e);
        return false;
    }
}

EXPORT bool Ellen_Login(const char* username, const char* password) {
    if (!g_auth || !username || !password) return false;
    try {
        g_auth->login(username, password);
        g_last_message = g_auth->response.message;
        g_last_code = g_auth->response.code;
        return true;
    } catch (const std::exception& e) {
        remember(g_auth, e);
        return false;
    }
}

EXPORT bool Ellen_Register(const char* username, const char* password, const char* key) {
    if (!g_auth || !username || !password || !key) return false;
    try {
        g_auth->registerUser(username, password, key);
        g_last_message = g_auth->response.message;
        g_last_code = g_auth->response.code;
        return true;
    } catch (const std::exception& e) {
        remember(g_auth, e);
        return false;
    }
}

EXPORT bool Ellen_Validate() {
    if (!g_auth) return false;
    bool ok = g_auth->validate();
    if (!ok) { g_last_message = g_auth->response.message; g_last_code = g_auth->response.code; }
    return ok;
}

// Human-readable reason for the last failure (KeyAuth-style response.message).
EXPORT const char* Ellen_LastMessage() { return g_last_message.c_str(); }
EXPORT const char* Ellen_LastCode() { return g_last_code.c_str(); }

EXPORT const char* Ellen_GetVar(const char* var_id) {
    if (!g_auth || !var_id) return nullptr;
    static std::string cache;
    try {
        cache = g_auth->var(var_id);
        return cache.c_str();
    } catch (const std::exception& e) {
        remember(g_auth, e);
        cache.clear();
        return nullptr;
    }
}

// Host C# EXE:  [DllImport("EllenAuth.dll")] static extern bool Ellen_Login(string user, string pass);
// Host C++ EXE: HMODULE m = LoadLibrary("EllenAuth.dll");
//               auto fn = (bool(*)(const char*,const char*))GetProcAddress(m, "Ellen_Login");
