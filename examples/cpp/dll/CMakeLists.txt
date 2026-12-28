cmake_minimum_required(VERSION 3.16)
project(EllenAuthCppDllExample LANGUAGES CXX)

set(CMAKE_CXX_STANDARD 17)
set(CMAKE_CXX_STANDARD_REQUIRED ON)

if(NOT WIN32)
    message(WARNING "EllenAuth C++ SDK targets Windows (WinHTTP). Build on Windows/MSVC.")
endif()

# --- The library: EllenAuthDll.dll with a plain C ABI -----------------------
add_library(EllenAuthDll SHARED
    src/dll_main.cpp
)
target_include_directories(EllenAuthDll PRIVATE include src)
target_compile_definitions(EllenAuthDll PRIVATE ELLEN_AUTH_DLL_BUILD _CRT_SECURE_NO_WARNINGS)
if(WIN32)
    target_link_libraries(EllenAuthDll PRIVATE winhttp)
endif()

# --- Host demo: loads the DLL at runtime and calls it -----------------------
add_executable(EllenAuthHostExample
    src/host.cpp
)
target_include_directories(EllenAuthHostExample PRIVATE include)
# Host finds EllenAuthDll.dll next to the exe when built via multi-config
# generators (both land in build/<config>/). No link dependency needed:
# host.cpp uses LoadLibrary/GetProcAddress on purpose.
