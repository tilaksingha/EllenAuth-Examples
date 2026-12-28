#pragma once
// Stable per-machine HWID for the example app.
//
// A real app should derive its HWID from the machine (volume serial, machine
// GUID, ...). For this example we persist a random id in a local ".hwid"
// file next to the executable on first run — what matters for the demo is
// that it is STABLE across restarts, otherwise every run looks like a new
// device and login fails with "hwid_mismatch".
#include <fstream>
#include <random>
#include <sstream>
#include <string>

namespace ellen_example {

inline std::string loadOrCreateHwid() {
    const char* path = ".hwid";
    {
        std::ifstream in(path);
        std::string existing;
        if (in && std::getline(in, existing) && !existing.empty()) return existing;
    }
    std::random_device rd;
    std::mt19937_64 gen(rd());
    std::ostringstream oss;
    oss << "exampleapp-" << std::hex << gen();
    std::string hwid = oss.str();
    std::ofstream out(path);
    out << hwid << "\n";
    return hwid;
}

} // namespace ellen_example
