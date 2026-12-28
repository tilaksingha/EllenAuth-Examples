// ============================================================================
// EllenAuthHostExample — tiny host that loads EllenAuthDll.dll at runtime.
//
// Demonstrates the intended consumption pattern for the DLL project:
// LoadLibrary + GetProcAddress, no link-time dependency on the SDK.
// Put your credentials in the CONFIG block, build the whole project
// (cmake --build build), then run this exe from the same output folder.
//
// This file also doubles as the pattern for injected DLLs: resolve the
// exports once in DllMain/init, call Ellen_Init, then gate your code on
// Ellen_Login/Ellen_Authenticate.
// ============================================================================

#include <windows.h>

#include <iostream>
#include <string>

namespace {
// ---- CONFIG ---------------------------------------------------------------
const char* APP_NAME = "MyApp";
const char* OWNERID  = "your_ownerid_here";
const char* SECRET   = "paste_secret_here";
const char* VERSION  = "1.0";
const char* API_URL  = "https://auth.ellencloud.app";
// ---------------------------------------------------------------------------

typedef int (*FnInit)(const char*, const char*, const char*, const char*, const char*);
typedef int (*FnBool1)(const char*);
typedef int (*FnBool2)(const char*, const char*);
typedef int (*FnBool3)(const char*, const char*, const char*);
typedef int (*FnBool0)(void);
typedef const char* (*FnStr)(void);
typedef const char* (*FnStr1)(const char*);

template <typename T>
T resolve(HMODULE m, const char* name) {
    T fn = reinterpret_cast<T>(GetProcAddress(m, name));
    if (!fn) std::cerr << "missing export: " << name << "\n";
    return fn;
}

std::string prompt(const char* label) {
    std::cout << label;
    std::string line;
    std::getline(std::cin, line);
    return line;
}
} // namespace

int main() {
    HMODULE dll = LoadLibraryA("EllenAuthDll.dll");
    if (!dll) {
        std::cerr << "Could not load EllenAuthDll.dll (build the DLL target first,\n"
                     "and run this host from the same output folder).\n";
        return 1;
    }

    FnInit init = resolve<FnInit>(dll, "Ellen_Init");
    FnBool2 login = resolve<FnBool2>(dll, "Ellen_Login");
    FnBool3 reg = resolve<FnBool3>(dll, "Ellen_Register");
    FnBool1 auth = resolve<FnBool1>(dll, "Ellen_Authenticate");
    FnBool0 validate = resolve<FnBool0>(dll, "Ellen_Validate");
    FnStr lastMsg = resolve<FnStr>(dll, "Ellen_LastMessage");
    FnStr lastCode = resolve<FnStr>(dll, "Ellen_LastCode");
    FnStr1 getVar = resolve<FnStr1>(dll, "Ellen_GetVar");
    if (!init || !login || !reg || !auth || !validate || !lastMsg) return 1;

    if (!init(APP_NAME, OWNERID, SECRET, VERSION, API_URL)) {
        std::cout << "Init failed: " << lastMsg() << " (code=" << (lastCode ? lastCode() : "") << ")\n";
        return 1;
    }
    std::cout << "Init OK: " << lastMsg() << "\n";

    std::cout << "Login [1], Register [2], License only [3]? ";
    std::string choice;
    std::getline(std::cin, choice);

    bool ok = false;
    if (choice == "2") {
        std::string user = prompt("Username: ");
        std::string pass = prompt("Password: ");
        std::string key = prompt("License key: ");
        ok = reg(user.c_str(), pass.c_str(), key.c_str()) != 0;
        std::cout << (ok ? "Registered: " : "Register failed: ") << lastMsg() << "\n";
    } else if (choice == "3") {
        std::string key = prompt("License key: ");
        ok = auth(key.c_str()) != 0;
        std::cout << (ok ? "License OK: " : "License failed: ") << lastMsg() << "\n";
    } else {
        std::string user = prompt("Username: ");
        std::string pass = prompt("Password: ");
        ok = login(user.c_str(), pass.c_str()) != 0;
        std::cout << (ok ? "Login OK: " : "Login failed: ") << lastMsg() << "\n";
    }

    if (ok) {
        std::cout << "Validate: " << (validate() ? "session valid" : "session INVALID") << "\n";
        if (getVar) {
            const char* v = getVar("test");
            std::cout << "var(test) = " << (v ? v : "(null)") << "\n";
        }
        std::cout << "Access granted — run protected code here.\n";
    }

    FreeLibrary(dll);
    return ok ? 0 : 1;
}
