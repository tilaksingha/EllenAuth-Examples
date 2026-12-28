// ============================================================================
// EllenAuth — C++ DLL example (exported C functions)
// ----------------------------------------------------------------------------
// Builds EllenAuthDll.dll: a small C-ABI wrapper around the vendored
// EllenAuth.hpp (../include) so any host (C++ EXE, injected DLL, C# via
// P/Invoke, Python via ctypes…) can authenticate without linking the SDK.
//
// Hosts call Ellen_Init first. On failure every call returns false and
// Ellen_LastMessage()/Ellen_LastCode() carry the real server reason —
// e.g. "Invalid username or password" / "invalid_login".
// See ../include/ellen_auth_dll.h for the full ABI, ../src/host.cpp for a
// LoadLibrary host demo, and ../README.md for build steps.
// ============================================================================

#include "EllenAuth.hpp"

#include <string>

#define EXPORT extern "C" __declspec(dllexport)

static EllenAuth::EllenAuth* g_auth = nullptr;
static std::string g_last_message;
static std::string g_last_code;

static void remember(const EllenAuth::EllenAuth* a, const std::exception& e) {
    g_last_message = a && !a->response.message.empty() ? a->response.message : e.what();
    g_last_code = a ? a->response.code : "";
}

static void rememberOk(const EllenAuth::EllenAuth* a) {
    g_last_message = a ? a->response.message : "";
    g_last_code = a ? a->response.code : "";
}

// Host must call this first (creates + initialises the client).
EXPORT int Ellen_Init(const char* name, const char* ownerid, const char* secret,
                      const char* version, const char* api_url) {
    try {
        delete g_auth;
        g_auth = nullptr;
        g_auth = new EllenAuth::EllenAuth(
            name, ownerid, secret,
            version ? version : "1.0",
            api_url ? api_url : "https://auth.ellencloud.app");
        bool ok = g_auth->init();
        if (ok) rememberOk(g_auth);
        return ok ? 1 : 0;
    } catch (const std::exception& e) {
        remember(g_auth, e);
        return 0;
    }
}

// Key-only login. On failure returns 0; reason is in Ellen_LastMessage().
EXPORT int Ellen_Authenticate(const char* key) {
    if (!g_auth || !key) return 0;
    try {
        g_auth->license(key);
        bool ok = g_auth->validate();
        if (ok) rememberOk(g_auth);
        return ok ? 1 : 0;
    } catch (const std::exception& e) {
        remember(g_auth, e);
        return 0;
    }
}

EXPORT int Ellen_Login(const char* username, const char* password) {
    if (!g_auth || !username || !password) return 0;
    try {
        g_auth->login(username, password);
        rememberOk(g_auth);
        return 1;
    } catch (const std::exception& e) {
        remember(g_auth, e);
        return 0;
    }
}

EXPORT int Ellen_Register(const char* username, const char* password, const char* key) {
    if (!g_auth || !username || !password || !key) return 0;
    try {
        g_auth->registerUser(username, password, key);
        rememberOk(g_auth);
        return 1;
    } catch (const std::exception& e) {
        remember(g_auth, e);
        return 0;
    }
}

EXPORT int Ellen_Validate() {
    if (!g_auth) return 0;
    bool ok = g_auth->validate();
    if (!ok) {
        g_last_message = g_auth->response.message;
        g_last_code = g_auth->response.code;
    }
    return ok ? 1 : 0;
}

// Human-readable reason for the last call (success message or failure).
EXPORT const char* Ellen_LastMessage() { return g_last_message.c_str(); }
EXPORT const char* Ellen_LastCode() { return g_last_code.c_str(); }

EXPORT const char* Ellen_GetVar(const char* var_id) {
    if (!g_auth || !var_id) return nullptr;
    static std::string cache;
    try {
        cache = g_auth->var(var_id);
        rememberOk(g_auth);
        return cache.c_str();
    } catch (const std::exception& e) {
        remember(g_auth, e);
        cache.clear();
        return nullptr;
    }
}

// --- Minimal thread entry point note --------------------------------------
// A DLL loaded into a host process usually authenticates from its own init
// thread; the exports above are synchronous and safe to call from any
// thread once Ellen_Init has completed.
