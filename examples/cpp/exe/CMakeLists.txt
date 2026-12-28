cmake_minimum_required(VERSION 3.16)
project(EllenAuthCppExeExample LANGUAGES CXX)

set(CMAKE_CXX_STANDARD 17)
set(CMAKE_CXX_STANDARD_REQUIRED ON)

# EllenAuth.hpp uses WinHTTP on Windows (zero external dependencies).
if(NOT WIN32)
    message(WARNING "EllenAuth C++ SDK targets Windows (WinHTTP). Build the DLL/EXE examples on Windows.")
endif()

add_executable(EllenAuthExeExample
    src/main.cpp
)

target_include_directories(EllenAuthExeExample PRIVATE include src)
target_compile_definitions(EllenAuthExeExample PRIVATE _CRT_SECURE_NO_WARNINGS)

if(WIN32)
    target_link_libraries(EllenAuthExeExample PRIVATE winhttp)
endif()
