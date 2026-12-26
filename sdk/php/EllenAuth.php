<?php
/**
 * EllenAuth — PHP SDK (web-hosted products)
 * Usage:
 *   require 'EllenAuth.php';
 *   $auth = new EllenAuth("myapp", "OWNER_ID", "APP_SECRET", "1.0", "https://auth.ellencloud.app");
 *   $auth->init();
 *   $auth->license("ELLEN-XXXX-XXXX-XXXX-XXXX");
 *   $auth->login("username", "password");
 *   $auth->check();
 */
class EllenAuthException extends Exception {}

class EllenAuth
{
    private string $name;
    private string $ownerid;
    private string $secret;
    private string $version;
    private string $apiUrl;
    public ?string $sessionToken = null;
    public ?string $sessionid = null;
    public bool $initialized = false;
    public array $response = [];
    private string $hwid;

    public function __construct(string $name, string $ownerid, string $secret, string $version = "1.0", string $apiUrl = "https://auth.ellencloud.app")
    {
        $this->name = $name;
        $this->ownerid = $ownerid;
        $this->secret = $secret;
        $this->version = $version;
        $this->apiUrl = rtrim($apiUrl, "/");
        $this->hwid = substr(hash("sha256", gethostname() . "-" . ($_SERVER["REMOTE_ADDR"] ?? "web")), 0, 32);
    }

    public function getHWID(): string { return $this->hwid; }

    private function post(string $action, array $payload): array
    {
        $url = $this->apiUrl . "/api/v1/" . urlencode($this->name) . "/" . $action;
        $body = json_encode($payload);
        $headers = [
            "Content-Type: application/json",
            "X-App-Secret: " . $this->secret,
            "X-Owner-Id: " . $this->ownerid,
        ];
        if (function_exists("curl_init")) {
            $ch = curl_init($url);
            curl_setopt($ch, CURLOPT_POST, true);
            curl_setopt($ch, CURLOPT_POSTFIELDS, $body);
            curl_setopt($ch, CURLOPT_HTTPHEADER, $headers);
            curl_setopt($ch, CURLOPT_RETURNTRANSFER, true);
            curl_setopt($ch, CURLOPT_TIMEOUT, 15);
            $raw = curl_exec($ch);
            $code = curl_getinfo($ch, CURLINFO_RESPONSE_CODE);
            $curlError = curl_error($ch);
            curl_close($ch);
            if ($raw === false) {
                $msg = "Network error: " . ($curlError !== "" ? $curlError : "could not reach the EllenAuth server");
                $this->response = ["success" => false, "message" => $msg];
                throw new EllenAuthException($msg);
            }
        } else {
            $ctx = stream_context_create(["http" => [
                "method" => "POST", "header" => implode("\r\n", $headers),
                "content" => $body, "ignore_errors" => true, "timeout" => 15,
            ]]);
            $raw = @file_get_contents($url, false, $ctx);
            $code = 200;
            if (isset($http_response_header[0]) && preg_match("{HTTP/\S+\s+(\d+)}", $http_response_header[0], $m)) {
                $code = (int)$m[1];
            }
            if ($raw === false) {
                $msg = "Network error: could not reach the EllenAuth server";
                $this->response = ["success" => false, "message" => $msg];
                throw new EllenAuthException($msg);
            }
        }
        $data = json_decode($raw ?: "{}", true) ?: [];
        $this->response = $data;
        if (($data["success"] ?? false) !== true) {
            throw new EllenAuthException($data["message"] ?? $data["detail"] ?? ("Request failed ($code)"));
        }
        return $data;
    }

    private function checkInit(): void
    {
        if (!$this->initialized) throw new EllenAuthException("Call init() first");
    }

    public function init(): bool
    {
        $d = $this->post("init", ["version" => $this->version, "ownerid" => $this->ownerid, "secret" => $this->secret]);
        $this->initialized = true;
        $this->sessionid = $d["sessionid"] ?? null;
        return true;
    }

    public function license(string $key, ?string $hwid = null): array
    {
        $this->checkInit();
        $d = $this->post("license", ["key" => $key, "hwid" => $hwid ?? $this->hwid, "version" => $this->version, "ownerid" => $this->ownerid]);
        $this->sessionToken = $d["session_token"] ?? null;
        return $d;
    }

    public function register(string $username, string $password, string $key, string $email = "", ?string $hwid = null): array
    {
        $this->checkInit();
        $d = $this->post("register", ["username" => $username, "pass" => $password, "key" => $key, "email" => $email ?: null, "hwid" => $hwid ?? $this->hwid, "ownerid" => $this->ownerid]);
        $this->sessionToken = $d["session_token"] ?? null;
        return $d;
    }

    public function login(string $username, string $password, ?string $hwid = null, string $code = "", string $token = ""): array
    {
        $this->checkInit();
        $d = $this->post("login", ["username" => $username, "pass" => $password, "hwid" => $hwid ?? $this->hwid, "ownerid" => $this->ownerid, "code" => $code ?: null, "token" => $token ?: null]);
        $this->sessionToken = $d["session_token"] ?? null;
        return $d;
    }

    public function check(): bool
    {
        $this->checkInit();
        $this->post("check", ["session_token" => $this->sessionToken, "ownerid" => $this->ownerid]);
        return true;
    }

    public function logout(): bool
    {
        try { $this->post("logout", ["session_token" => $this->sessionToken, "ownerid" => $this->ownerid]); } catch (Exception $e) {}
        $this->sessionToken = null;
        return true;
    }

    public function var(string $varId): ?string
    {
        $d = $this->post("var", ["var_id" => $varId, "session_token" => $this->sessionToken, "ownerid" => $this->ownerid]);
        return $d["data"]["value"] ?? null;
    }

    public function setvar(string $name, string $data): bool
    {
        $this->checkInit();
        $this->post("setvar", ["var" => $name, "data" => $data, "session_token" => $this->sessionToken, "ownerid" => $this->ownerid]);
        return true;
    }

    public function getvar(string $name): ?string
    {
        $this->checkInit();
        $d = $this->post("getvar", ["var" => $name, "session_token" => $this->sessionToken, "ownerid" => $this->ownerid]);
        return $d["response"] ?? $d["message"] ?? null;
    }

    public function fetchStats(): array
    {
        $d = $this->post("fetchStats", ["ownerid" => $this->ownerid, "secret" => $this->secret]);
        return $d["appinfo"] ?? [];
    }

    public function fetchOnline(): array
    {
        $d = $this->post("fetchOnline", ["session_token" => $this->sessionToken, "ownerid" => $this->ownerid]);
        return $d["users"] ?? [];
    }

    public function upgrade(string $username, string $key): bool
    {
        $this->post("upgrade", ["username" => $username, "key" => $key, "ownerid" => $this->ownerid]);
        return true;
    }

    public function changeUsername(string $newUsername): bool
    {
        $this->post("changeusername", ["session_token" => $this->sessionToken, "newUsername" => $newUsername, "ownerid" => $this->ownerid]);
        return true;
    }

    public function forgot(string $username, string $email): bool
    {
        $this->post("forgot", ["username" => $username, "email" => $email, "ownerid" => $this->ownerid]);
        return true;
    }

    public function log(string $message, string $pcuser = ""): bool
    {
        $this->post("log", ["message" => $message, "pcuser" => $pcuser, "session_token" => $this->sessionToken, "ownerid" => $this->ownerid]);
        return true;
    }

    public function webhook(string $webid, string $param = "", string $body = "", string $conttype = "application/json"): ?string
    {
        $d = $this->post("webhook", ["webid" => $webid, "param" => $param, "body" => $body, "conttype" => $conttype, "session_token" => $this->sessionToken, "ownerid" => $this->ownerid]);
        return $d["response"] ?? null;
    }

    public function download(string $fileid): array
    {
        $this->checkInit();
        return $this->post("file", ["fileid" => $fileid, "session_token" => $this->sessionToken, "ownerid" => $this->ownerid]);
    }

    public function chatsend(string $message, string $channel = "general"): bool
    {
        $this->checkInit();
        $this->post("chatsend", ["message" => $message, "channel" => $channel, "session_token" => $this->sessionToken, "ownerid" => $this->ownerid]);
        return true;
    }

    public function chatget(string $channel = "general", int $limit = 50): array
    {
        $this->checkInit();
        $d = $this->post("chatget", ["channel" => $channel, "limit" => $limit, "session_token" => $this->sessionToken, "ownerid" => $this->ownerid]);
        return $d["messages"] ?? [];
    }

    public function ban(string $reason = ""): bool
    {
        $this->post("ban", ["session_token" => $this->sessionToken, "reason" => $reason, "ownerid" => $this->ownerid]);
        return true;
    }

    public function enable2fa(string $code = ""): array
    {
        $this->checkInit();
        return $this->post("enable2fa", ["session_token" => $this->sessionToken, "code" => $code ?: null, "ownerid" => $this->ownerid]);
    }

    public function disable2fa(string $code): bool
    {
        $this->checkInit();
        $this->post("disable2fa", ["session_token" => $this->sessionToken, "code" => $code, "ownerid" => $this->ownerid]);
        return true;
    }

    public function resetHwid(): bool
    {
        $this->checkInit();
        $this->post("reset-hwid", ["session_token" => $this->sessionToken, "ownerid" => $this->ownerid]);
        $this->sessionToken = null;
        return true;
    }

    public function changePassword(string $newPass): bool
    {
        $this->checkInit();
        $this->post("change-password", ["session_token" => $this->sessionToken, "newpass" => $newPass, "ownerid" => $this->ownerid]);
        return true;
    }
}

