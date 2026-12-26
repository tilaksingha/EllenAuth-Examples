// ELLEN AUTH — C++ EXE Example (Windows executable)
// Target: within Windows apps and executables: exe
// Build (Visual Studio): create a Console App, add EllenAuth.hpp, build.
// Build (CMake):         cmake -B build && cmake --build build
// On Windows the SDK uses WinHTTP only — no curl/JSON dependencies.

#include "../../../sdk/cpp/EllenAuth.hpp"
#include <iostream>

int main() {
    // Replace with your app credentials from the EllenAuth dashboard.
    EllenAuth::EllenAuth auth(
        "MyApp",                    // App name
        "123456789012345678",       // Owner ID
        "paste_secret_64_hex",      // Secret key (64 hex chars)
        "1.0",                      // Version
        "https://auth.ellencloud.app");

    try {
        auth.init();
        std::cout << "[EllenAuth] Init OK: " << auth.response.message << "\n";
    } catch (const std::exception& e) {
        std::cerr << "Init failed: " << e.what()
                  << " (code=" << auth.response.code << ")\n";
        return 1;
    }

    std::cout << "Login [1] or Register [2]? ";
    char choice = '1';
    std::cin >> choice;

    try {
        if (choice == '2') {
            std::string username, password, key;
            std::cout << "Username: "; std::cin >> username;
            std::cout << "Password: "; std::cin >> password;
            std::cout << "License key: "; std::cin >> key;
            auth.registerUser(username, password, key);
            std::cout << "[EllenAuth] Registered: " << auth.response.message << "\n";
        } else {
            std::string username, password;
            std::cout << "Username: "; std::cin >> username;
            std::cout << "Password: "; std::cin >> password;
            auth.login(username, password);
            std::cout << "[EllenAuth] Login OK: " << auth.response.message << "\n";
        }
    } catch (const std::exception& e) {
        // Real server reason, e.g. "Invalid username or password", "HWID mismatch",
        // "Username already taken", "License already used (one-time key)".
        std::cerr << "Auth failed: " << e.what()
                  << " (code=" << auth.response.code
                  << ", HTTP " << auth.response.status << ")\n";
        return 1;
    }

    std::cout << "[EllenAuth] Access granted for " << auth.user_data.username
              << " — run protected EXE code now\n";
    return 0;
}
