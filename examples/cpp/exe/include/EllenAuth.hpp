/*
 * ELLEN AUTH — C++ SDK (universal, header-only, single file for EXE and DLL)
 * Spec: EllenAuth(name, ownerid, secret, version, api_url)
 * Targets: EXE, DLL (Class Library/injected), Web, APK (NDK)
 * DLL-safe: stateless HTTP, no file DB.
 * Windows: uses WinHTTP (built-in, no external dependencies).
 * Other platforms: uses libcurl when available.
 *
 * KeyAuth-style result handling (habituated pattern):
 *   EllenAuth::EllenAuth AuthApp("MyApp", "OWNERID", "secret", "1.0");
 *   AuthApp.init();
 *   try { AuthApp.login(username, password); }
 *   catch (const std::exception& e) { /* e.what() == AuthApp.response.message — the real server reason *\/ }
 * After every call, AuthApp.response.{success,message,detail,code,status} and
 * AuthApp.user_data.{username,subscription,expires_at} describe what happened.
 */
#pragma once
#include <string>
#include <stdexcept>
#include <vector>
#ifdef _WIN32
#include <windows.h>
#include <winhttp.h>
#pragma comment(lib, "winhttp.lib")
#pragma comment(lib, "advapi32.lib")
#else
#include <unistd.h>
#if __has_include(<curl/curl.h>)
#include <curl/curl.h>
#define ELLENAUTH_HAS_CURL 1
#endif
#endif

namespace EllenAuth {

class EllenAuthError : public std::runtime_error {
public:
    std::string error_code;
    explicit EllenAuthError(const std::string& m, const std::string& c = "")
        : std::runtime_error(m), error_code(c) {}
};

class EllenAuth {
public:
    // KeyAuth-style result object: always describes the last operation.
    struct Response {
        bool success = false;
        std::string message; // human-readable reason (server message)
        std::string detail;  // server detail (same as message on most routes)
        std::string code;    // stable machine code, e.g. "invalid_login", "hwid_mismatch"
        long status = 0;     // HTTP status of the last response
    };
    struct Subscription {
        std::string subscription;
        std::string expiry;    // ISO-8601 expiry from the server
        long long timeleft = 0;
    };
    struct UserData {
        std::string username;
        std::string subscription;
        std::string expires_at;
        std::string ip;
        std::string hwid;
        std::vector<Subscription> subscriptions;
    };

    Response response;
    UserData user_data;

private:
    std::string name, ownerid, secret, version, apiUrl, sessionToken;
    bool inited = false;
    long lastStatus = 0;

    static std::string esc(const std::string& s) {
        std::string out;
        out.reserve(s.size() + 8);
        for (char c : s) {
            switch (c) {
                case '"': out += "\\\""; break;
                case '\\': out += "\\\\"; break;
                case '\n': out += "\\n"; break;
                case '\r': out += "\\r"; break;
                case '\t': out += "\\t"; break;
                default: out += c; break;
            }
        }
        return out;
    }

    // Minimal top-level JSON string extractor (no external deps on Windows).
    static std::string jstr(const std::string& body, const std::string& key) {
        std::string pat = "\"" + key + "\"";
        size_t p = body.find(pat);
        if (p == std::string::npos) return "";
        p = body.find(':', p);
        if (p == std::string::npos) return "";
        size_t q = body.find('"', p + 1);
        if (q == std::string::npos) return "";
        size_t r = q + 1;
        std::string out;
        while (r < body.size()) {
            if (body[r] == '\\' && r + 1 < body.size()) { out += body[r + 1]; r += 2; continue; }
            if (body[r] == '"') break;
            out += body[r++];
        }
        return out;
    }

    static bool jbool(const std::string& body, const std::string& key) {
        std::string pat = "\"" + key + "\"";
        size_t p = body.find(pat);
        if (p == std::string::npos) return false;
        p = body.find(':', p);
        if (p == std::string::npos) return false;
        size_t i = p + 1;
        while (i < body.size() && (body[i] == ' ' || body[i] == '\t')) i++;
        return body.compare(i, 4, "true") == 0;
    }

    void setFailure(const std::string& msg, const std::string& code) {
        response.success = false;
        response.message = msg;
        response.detail = msg;
        response.code = code;
        response.status = lastStatus;
    }

    // Parse success/message/detail/code/status from a response body into `response`.
    bool parseResponse(const std::string& body) {
        response.success = jbool(body, "success");
        response.message = jstr(body, "message");
        response.detail = jstr(body, "detail");
        response.code = jstr(body, "code");
        response.status = lastStatus;
        if (response.message.empty()) response.message = response.detail;
        if (response.detail.empty()) response.detail = response.message;
        return response.success;
    }

    // Fill response from the server body and throw (by value) with the real reason.
    [[noreturn]] void failFromServer(const std::string& body, const std::string& fallback) {
        parseResponse(body);
        std::string reason = !response.message.empty() ? response.message
                           : !response.detail.empty() ? response.detail : fallback;
        if (lastStatus >= 400 && reason == fallback)
            reason += " (HTTP " + std::to_string(lastStatus) + ")";
        setFailure(reason, response.code);
        throw EllenAuthError(reason, response.code);
    }

    void succeedWith(const std::string& body, const std::string& defaultMsg) {
        parseResponse(body);
        response.success = true;
        if (response.message.empty()) response.message = defaultMsg;
        if (response.detail.empty()) response.detail = response.message;
    }

    void fillUserData(const std::string& body, const std::string& fallbackUser) {
        std::string u = jstr(body, "username");
        if (!u.empty()) user_data.username = u;
        else if (!fallbackUser.empty()) user_data.username = fallbackUser;
        std::string sub = jstr(body, "subscription");
        if (!sub.empty()) user_data.subscription = sub;
        std::string exp = jstr(body, "expires_at");
        if (!exp.empty()) user_data.expires_at = exp;
        std::string ip = jstr(body, "ip");
        if (!ip.empty()) user_data.ip = ip;
        user_data.subscriptions.clear();
        if (!user_data.subscription.empty() || !user_data.expires_at.empty())
            user_data.subscriptions.push_back(Subscription{user_data.subscription, user_data.expires_at, 0});
    }

    void storeSession(const std::string& body) {
        std::string t = jstr(body, "session_token");
        if (t.empty()) t = jstr(body, "sessionToken");
        if (!t.empty()) sessionToken = t;
    }

    void requireInit() {
        if (!inited) {
            setFailure("Call init() first", "not_initialized");
            throw EllenAuthError(response.message, response.code);
        }
    }

    std::string post(const std::string& ep, const std::string& payload) {
#ifdef _WIN32
        std::string base = apiUrl;
        bool secure = true;
        INTERNET_PORT port = INTERNET_DEFAULT_HTTPS_PORT;
        if (base.rfind("https://", 0) == 0) { base = base.substr(8); }
        else if (base.rfind("http://", 0) == 0) { base = base.substr(7); secure = false; port = INTERNET_DEFAULT_HTTP_PORT; }
        std::string pathStr = "/";
        size_t slash = base.find('/');
        if (slash != std::string::npos) { pathStr = base.substr(slash); base = base.substr(0, slash); }
        if (pathStr.size() > 1 && pathStr.back() == '/') pathStr.pop_back();
        if (pathStr == "/") pathStr = ep;
        else pathStr += ep;
        std::wstring whost(base.begin(), base.end());
        std::wstring wpath(pathStr.begin(), pathStr.end());

        lastStatus = 0;
        HINTERNET ses = WinHttpOpen(L"EllenAuth/1.0", WINHTTP_ACCESS_TYPE_DEFAULT_PROXY, WINHTTP_NO_PROXY_NAME, WINHTTP_NO_PROXY_BYPASS, 0);
        if (!ses) { setFailure("Network error: WinHttpOpen failed", "network_error"); throw EllenAuthError(response.message, response.code); }
        HINTERNET con = WinHttpConnect(ses, whost.c_str(), port, 0);
        if (!con) { WinHttpCloseHandle(ses); setFailure("Network error: could not connect to the EllenAuth server", "network_error"); throw EllenAuthError(response.message, response.code); }
        HINTERNET req = WinHttpOpenRequest(con, L"POST", wpath.c_str(), NULL, WINHTTP_NO_REFERER, WINHTTP_DEFAULT_ACCEPT_TYPES,
                                           secure ? WINHTTP_FLAG_SECURE : 0);
        if (!req) { WinHttpCloseHandle(con); WinHttpCloseHandle(ses); setFailure("Network error: could not open the request", "network_error"); throw EllenAuthError(response.message, response.code); }

        std::wstring hdr = L"Content-Type: application/json\r\n";
        if (!secret.empty()) { std::string h = "X-App-Secret: " + secret; hdr += std::wstring(h.begin(), h.end()) + L"\r\n"; }
        if (!ownerid.empty()) { std::string h = "X-Owner-Id: " + ownerid; hdr += std::wstring(h.begin(), h.end()) + L"\r\n"; }

        BOOL ok = WinHttpSendRequest(req, hdr.c_str(), (DWORD)hdr.size(), (LPVOID)payload.c_str(), (DWORD)payload.size(), (DWORD)payload.size(), 0);
        std::string resp;
        if (ok && WinHttpReceiveResponse(req, NULL)) {
            DWORD statusCode = 0, sz = sizeof(statusCode);
            if (WinHttpQueryHeaders(req, WINHTTP_QUERY_STATUS_CODE | WINHTTP_QUERY_FLAG_NUMBER,
                                    WINHTTP_HEADER_NAME_BY_INDEX, &statusCode, &sz, WINHTTP_NO_HEADER_INDEX))
                lastStatus = (long)statusCode;
            DWORD avail = 0;
            do {
                if (!WinHttpQueryDataAvailable(req, &avail)) break;
                if (avail == 0) break;
                std::vector<char> buf(avail + 1);
                DWORD read = 0;
                if (WinHttpReadData(req, buf.data(), avail, &read)) resp.append(buf.data(), read);
            } while (avail > 0);
        }
        WinHttpCloseHandle(req);
        WinHttpCloseHandle(con);
        WinHttpCloseHandle(ses);
        if (!ok) { setFailure("Network error: could not reach the EllenAuth server", "network_error"); throw EllenAuthError(response.message, response.code); }
        return resp;
#elif defined(ELLENAUTH_HAS_CURL)
        lastStatus = 0;
        CURL* curl = curl_easy_init();
        if (!curl) { setFailure("Network error: curl init failed", "network_error"); throw EllenAuthError(response.message, response.code); }
        std::string url = apiUrl + ep, resp;
        struct curl_slist* h = nullptr;
        h = curl_slist_append(h, "Content-Type: application/json");
        if (!secret.empty()) { std::string hs = "X-App-Secret: " + secret; h = curl_slist_append(h, hs.c_str()); }
        if (!ownerid.empty()) { std::string ho = "X-Owner-Id: " + ownerid; h = curl_slist_append(h, ho.c_str()); }
        curl_easy_setopt(curl, CURLOPT_URL, url.c_str());
        curl_easy_setopt(curl, CURLOPT_POSTFIELDS, payload.c_str());
        curl_easy_setopt(curl, CURLOPT_HTTPHEADER, h);
        curl_easy_setopt(curl, CURLOPT_WRITEFUNCTION, +[](void* c, size_t s, size_t n, void* ud) -> size_t {
            ((std::string*)ud)->append((char*)c, s * n); return s * n;
        });
        curl_easy_setopt(curl, CURLOPT_WRITEDATA, &resp);
        curl_easy_setopt(curl, CURLOPT_TIMEOUT, 15L);
        CURLcode rc = curl_easy_perform(curl);
        long status = 0;
        curl_easy_getinfo(curl, CURLINFO_RESPONSE_CODE, &status);
        lastStatus = status;
        curl_slist_free_all(h);
        curl_easy_cleanup(curl);
        if (rc != CURLE_OK) {
            setFailure(std::string("Network error: ") + curl_easy_strerror(rc), "network_error");
            throw EllenAuthError(response.message, response.code);
        }
        return resp;
#else
        (void)ep; (void)payload;
        setFailure("Network transport is not available on this platform (libcurl required)", "network_error");
        throw EllenAuthError(response.message, response.code);
#endif
    }

public:
    EllenAuth(const std::string& n, const std::string& oid, const std::string& s,
              const std::string& v = "1.0", const std::string& url = "https://auth.ellencloud.app")
        : name(n), ownerid(oid), secret(s), version(v), apiUrl(url) {
        if (!apiUrl.empty() && apiUrl.back() == '/') apiUrl.pop_back();
    }

    static std::string GetHWID() {
#ifdef _WIN32
        char buf[256] = {0};
        DWORD sz = sizeof(buf);
        // MachineGuid is stable per Windows install and avoids VM hostname collisions.
        if (RegGetValueA(HKEY_LOCAL_MACHINE, "SOFTWARE\\Microsoft\\Cryptography", "MachineGuid",
                         RRF_RT_REG_SZ, nullptr, buf, &sz) == ERROR_SUCCESS && buf[0]) {
            return std::string(buf);
        }
        sz = sizeof(buf); memset(buf, 0, sizeof(buf));
        if (GetComputerNameA(buf, &sz) && buf[0]) return std::string(buf);
        return "unknown-hwid";
#else
        char buf[256] = {0};
        if (gethostname(buf, sizeof(buf)) == 0 && buf[0]) return std::string(buf);
        return "unknown-hwid";
#endif
    }

    bool isInitialized() const { return inited; }
    std::string getSessionToken() const { return sessionToken; }

    bool init() {
        std::string payload = "{\"version\":\"" + esc(version) + "\",\"secret\":\"" + esc(secret) +
                              "\",\"ownerid\":\"" + esc(ownerid) + "\",\"hash\":\"\",\"enckey\":\"\"}";
        auto r = post("/api/v1/" + name + "/init", payload);
        if (jbool(r, "success") && lastStatus < 400) {
            inited = true;
            succeedWith(r, "Application initialized");
            return true;
        }
        failFromServer(r, "Init failed");
    }
    void initSync() { init(); }

    bool license(const std::string& key, const std::string& hwid = "") {
        std::string hw = hwid.empty() ? GetHWID() : hwid;
        user_data.hwid = hw;
        std::string payload = "{\"key\":\"" + esc(key) + "\",\"hwid\":\"" + esc(hw) +
                              "\",\"version\":\"" + esc(version) + "\",\"ownerid\":\"" + esc(ownerid) + "\"}";
        auto r = post("/api/v1/" + name + "/license", payload);
        if (jbool(r, "success") && lastStatus < 400) {
            storeSession(r);
            succeedWith(r, "License validated");
            fillUserData(r, "");
            return true;
        }
        failFromServer(r, "License failed");
    }

    bool login(const std::string& username, const std::string& password, const std::string& hwid = "") {
        requireInit();
        std::string hw = hwid.empty() ? GetHWID() : hwid;
        user_data.hwid = hw;
        std::string payload = "{\"username\":\"" + esc(username) + "\",\"pass\":\"" + esc(password) +
                              "\",\"hwid\":\"" + esc(hw) + "\",\"ownerid\":\"" + esc(ownerid) + "\"}";
        auto r = post("/api/v1/" + name + "/login", payload);
        if (jbool(r, "success") && lastStatus < 400) {
            storeSession(r);
            succeedWith(r, "Login successful");
            fillUserData(r, username);
            return true;
        }
        failFromServer(r, "Login failed");
    }

    // `register` is a C++ keyword, so the KeyAuth-style name is spelled registerUser/registeruser.
    bool registerUser(const std::string& username, const std::string& password, const std::string& key, const std::string& hwid = "") {
        requireInit();
        std::string hw = hwid.empty() ? GetHWID() : hwid;
        user_data.hwid = hw;
        std::string payload = "{\"username\":\"" + esc(username) + "\",\"pass\":\"" + esc(password) +
                              "\",\"key\":\"" + esc(key) + "\",\"hwid\":\"" + esc(hw) +
                              "\",\"ownerid\":\"" + esc(ownerid) + "\"}";
        auto r = post("/api/v1/" + name + "/register", payload);
        if (jbool(r, "success") && lastStatus < 400) {
            storeSession(r);
            succeedWith(r, "Registered");
            fillUserData(r, username);
            return true;
        }
        failFromServer(r, "Register failed");
    }
    bool registeruser(const std::string& u, const std::string& p, const std::string& k, const std::string& h = "") {
        return registerUser(u, p, k, h);
    }

    bool validate() {
        if (sessionToken.empty()) {
            setFailure("Session invalid: not logged in. Log in first, then validate.", "no_session");
            return false;
        }
        std::string payload = "{\"session_token\":\"" + esc(sessionToken) + "\",\"ownerid\":\"" + esc(ownerid) + "\"}";
        try {
            auto r = post("/api/v1/" + name + "/session/validate", payload);
            bool okv = parseResponse(r);
            if (okv && response.message.empty()) response.message = "Session valid";
            return okv && lastStatus < 400;
        } catch (const std::exception& e) {
            if (response.message.empty()) setFailure(e.what(), "network_error");
            return false;
        }
    }

    void check() {
        if (!validate())
            throw EllenAuthError(response.message.empty() ? "Session invalid" : response.message, response.code);
    }

    std::string var(const std::string& var_id) {
        requireInit();
        std::string payload = "{\"var_id\":\"" + esc(var_id) + "\",\"session_token\":\"" + esc(sessionToken) +
                              "\",\"ownerid\":\"" + esc(ownerid) + "\"}";
        auto r = post("/api/v1/" + name + "/var", payload);
        if (jbool(r, "success") && lastStatus < 400) {
            succeedWith(r, "Var fetched");
            std::string v = jstr(r, "value");
            if (v.empty()) v = jstr(r, "response");
            return v;
        }
        failFromServer(r, "Var failed");
    }
};

} // namespace EllenAuth
