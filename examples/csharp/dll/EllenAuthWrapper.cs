// EllenAuth — C# DLL example (class library + native exports for C/C++ hosts)
//
// Two ways to consume this DLL:
//  1. .NET host: reference the library and call EllenAuthWrapper directly.
//  2. Native host (C/C++/game DLL): P/Invoke the Ellen_* exports below
//     (built with [UnmanagedCallersOnly] — no extra packages needed).
//
// On failure every method returns false and LastMessage/LastCode carry the
// real server reason (e.g. "Invalid username or password" / "invalid_login").
//
// Native host usage:
//   [DllImport("EllenAuthDll.dll")] static extern bool Ellen_Init(string name, string ownerid, string secret, string version, string apiUrl);
//   [DllImport("EllenAuthDll.dll")] static extern bool Ellen_Login(string user, string pass);
//   [DllImport("EllenAuthDll.dll")] static extern IntPtr Ellen_LastMessage(); // free with Marshal.FreeCoTaskMem
using System;
using System.Runtime.InteropServices;
using EllenAuthSDK;

public static class EllenAuthWrapper
{
    private static EllenAuth _auth;

    public static string LastMessage { get; private set; } = "";
    public static string LastCode { get; private set; } = "";

    private static bool Fail(Exception e)
    {
        LastMessage = _auth?.response?.message ?? e.Message;
        LastCode = _auth?.response?.code ?? "";
        return false;
    }

    private static bool Ok()
    {
        LastMessage = _auth?.response?.message ?? "";
        LastCode = _auth?.response?.code ?? "";
        return true;
    }

    public static bool Init(string name, string ownerid, string secret, string version = "1.0", string apiUrl = "https://auth.ellencloud.app")
    {
        try
        {
            _auth = new EllenAuth(name, ownerid, secret, version, apiUrl);
            _auth.init();
            return Ok();
        }
        catch (Exception e) { return Fail(e); }
    }

    public static bool Login(string username, string password)
    {
        if (_auth == null) { LastMessage = "Call Init first"; LastCode = "not_initialized"; return false; }
        try { _auth.login(username, password); return Ok(); }
        catch (Exception e) { return Fail(e); }
    }

    public static bool Register(string username, string password, string key)
    {
        if (_auth == null) { LastMessage = "Call Init first"; LastCode = "not_initialized"; return false; }
        try { _auth.register(username, password, key); return Ok(); }
        catch (Exception e) { return Fail(e); }
    }

    private static bool ValidateSync() => _auth.Validate().GetAwaiter().GetResult();

    public static bool Authenticate(string licenseKey)
    {
        if (_auth == null) { LastMessage = "Call Init first"; LastCode = "not_initialized"; return false; }
        try { _auth.license(licenseKey); return ValidateSync() ? Ok() : Fail(new Exception("Session invalid")); }
        catch (Exception e) { return Fail(e); }
    }

    public static bool Validate()
    {
        if (_auth == null) return false;
        bool ok = ValidateSync();
        if (!ok) Fail(new Exception(_auth.response?.message ?? "Session invalid"));
        return ok;
    }

    public static string GetVar(string varId)
    {
        if (_auth == null) return null;
        try { return _auth.var(varId); }
        catch (Exception e) { Fail(e); return null; }
    }
}

/// Native (C/C++) facing exports. Strings are UTF-8, null-terminated.
public static unsafe class EllenAuthNative
{
    private static string U8(byte* p) => p == null ? null : Marshal.PtrToStringUTF8((IntPtr)p);
    private static byte* ToUtf8(string s) => (byte*)Marshal.StringToCoTaskMemUTF8(s ?? "");

    [UnmanagedCallersOnly(EntryPoint = "Ellen_Init")]
    public static bool Ellen_Init(byte* name, byte* ownerid, byte* secret, byte* version, byte* apiUrl)
        => EllenAuthWrapper.Init(U8(name), U8(ownerid), U8(secret), U8(version) ?? "1.0", U8(apiUrl) ?? "https://auth.ellencloud.app");

    [UnmanagedCallersOnly(EntryPoint = "Ellen_Login")]
    public static bool Ellen_Login(byte* username, byte* password)
        => EllenAuthWrapper.Login(U8(username), U8(password));

    [UnmanagedCallersOnly(EntryPoint = "Ellen_Register")]
    public static bool Ellen_Register(byte* username, byte* password, byte* key)
        => EllenAuthWrapper.Register(U8(username), U8(password), U8(key));

    [UnmanagedCallersOnly(EntryPoint = "Ellen_Authenticate")]
    public static bool Ellen_Authenticate(byte* licenseKey)
        => EllenAuthWrapper.Authenticate(U8(licenseKey));

    [UnmanagedCallersOnly(EntryPoint = "Ellen_Validate")]
    public static bool Ellen_Validate() => EllenAuthWrapper.Validate();

    // Host frees the returned pointer with Marshal.FreeCoTaskMem / CoTaskMemFree.
    [UnmanagedCallersOnly(EntryPoint = "Ellen_LastMessage")]
    public static byte* Ellen_LastMessage() => ToUtf8(EllenAuthWrapper.LastMessage);

    [UnmanagedCallersOnly(EntryPoint = "Ellen_LastCode")]
    public static byte* Ellen_LastCode() => ToUtf8(EllenAuthWrapper.LastCode);
}
