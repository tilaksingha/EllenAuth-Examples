// ============================================================================
// EllenAuth — C++ EXE example (full console project)
// ----------------------------------------------------------------------------
// A complete, buildable console app: init -> login / register / license ->
// user panel -> session check -> app variables. Mirrors the flow of the
// KeyAuth C++ example, against the EllenAuth API + the vendored SDK header
// in ../include (a copy of ../../../sdk/cpp/EllenAuth.hpp — edit credentials
// in the CONFIG block below, then build with CMake or Visual Studio).
//
// Build (Visual Studio 2022):
//   cmake -B build -G "Visual Studio 17 2022" -A x64
//   cmake --build build --config Release
//   build\Release\EllenAuthExeExample.exe
// Build (other generators):  cmake -B build && cmake --build build
//
// On failure the real server reason is shown — auth.response.message / .code
// (e.g. "Invalid username or password" / "invalid_login", "HWID mismatch").
// ============================================================================

#include "EllenAuth.hpp"
#include "hwid.hpp"

#include <iostream>
#include <string>

namespace {

// ---- CONFIG: replace with your app's values from the dashboard -----------
const char* APP_NAME  = "MyApp";
const char* OWNERID   = "your_ownerid_here";
const char* SECRET    = "paste_secret_here";
const char* VERSION   = "1.0";
const char* API_URL   = "https://auth.ellencloud.app";
// ---------------------------------------------------------------------------

using Auth = EllenAuth::EllenAuth;

std::string prompt(const char* label) {
    std::cout << label;
    std::string line;
    std::getline(std::cin, line);
    return line;
}

void report(const Auth& auth, const char* action, const std::exception* err) {
    if (err) {
        std::cout << action << " failed: "
                  << (!auth.response.message.empty() ? auth.response.message : err->what())
                  << " (code=" << auth.response.code
                  << ", HTTP " << auth.response.status << ")\n";
    } else {
        std::cout << action << " OK: " << auth.response.message << "\n";
    }
}

void showUserPanel(const Auth& auth, const std::string& hwid) {
    std::cout << "\n--- User panel ------------------------------------------------\n"
              << "Username      : " << auth.user_data.username << "\n"
              << "Subscription  : " << auth.user_data.subscription << "\n"
              << "Expiry        : " << (auth.user_data.expires_at.empty() ? "(none / lifetime)" : auth.user_data.expires_at) << "\n"
              << "IP (at login) : " << auth.user_data.ip << "\n"
              << "HWID (this PC): " << hwid << "\n";
    for (const auto& sub : auth.user_data.subscriptions) {
        std::cout << "Subscription  : " << sub.subscription
                  << " (expiry=" << sub.expiry << ", timeleft=" << sub.timeleft << ")\n";
    }
    std::cout << "----------------------------------------------------------------\n\n";
}

} // namespace

int main() {
#ifdef _WIN32
    system(""); // keep the console handle happy on Windows
#endif

    const std::string hwid = ellen_example::loadOrCreateHwid();
    Auth auth(APP_NAME, OWNERID, SECRET, VERSION, API_URL);

    try {
        auth.init();
        report(auth, "Init", nullptr);
    } catch (const std::exception& e) {
        report(auth, "Init", &e);
        std::cout << "Check the CONFIG values at the top of src/main.cpp, then rebuild.\n";
        return 1;
    }

    bool loggedIn = false;
    while (true) {
        std::cout << (loggedIn ? "(logged in) " : "(not logged in) ")
                  << "[1] Login  [2] Register  [3] License only  [4] Check session  "
                  << "[5] My info  [6] App variable  [0] Exit\nChoice: ";
        std::string choice;
        std::getline(std::cin, choice);

        try {
            if (choice == "1") {
                std::string user = prompt("Username: ");
                std::string pass = prompt("Password: ");
                auth.login(user, pass, hwid);
                loggedIn = true;
                report(auth, "Login", nullptr);
                showUserPanel(auth, hwid);
            } else if (choice == "2") {
                std::string user = prompt("Username: ");
                std::string pass = prompt("Password: ");
                std::string key  = prompt("License key: ");
                auth.registerUser(user, pass, key, hwid);
                loggedIn = true;
                report(auth, "Register", nullptr);
                showUserPanel(auth, hwid);
            } else if (choice == "3") {
                std::string key = prompt("License key: ");
                auth.license(key, hwid);
                loggedIn = true;
                report(auth, "License", nullptr);
                showUserPanel(auth, hwid);
            } else if (choice == "4") {
                if (auth.validate()) {
                    std::cout << "Session valid (check OK).\n\n";
                } else {
                    loggedIn = false;
                    std::cout << "Session invalid: " << auth.response.message << "\n\n";
                }
            } else if (choice == "5") {
                if (loggedIn) showUserPanel(auth, hwid);
                else std::cout << "(log in first — user info arrives with the login response)\n\n";
            } else if (choice == "6") {
                std::string id = prompt("Variable id: ");
                std::string value = auth.var(id);
                std::cout << "var(" << id << ") = " << value << "\n\n";
            } else if (choice == "0") {
                break;
            } else if (!choice.empty()) {
                std::cout << "Unknown choice.\n";
            }
        } catch (const std::exception& e) {
            report(auth, "Action", &e);
            std::cout << "\n";
        }
    }
    return 0;
}
