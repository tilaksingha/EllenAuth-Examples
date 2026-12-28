<?php
// ============================================================================
// EllenAuth — PHP CLI example: full console project
// ----------------------------------------------------------------------------
// A complete, runnable CLI app: init -> login / register / license -> user
// panel -> session check -> variables -> upgrade -> password tools -> logout.
// The SDK is vendored in EllenAuth.php next to this file (a copy of
// ../../../sdk/php/EllenAuth.php) so the project runs standalone:
//
//   php cli.php            (interactive menu)
//   php cli.php login <user> <pass>
//   php cli.php register <user> <pass> <license-key>
//   php cli.php license <license-key>
//
// Requires PHP >= 8.0 (cURL extension recommended; SDK falls back to streams).
// On failure the real server reason is shown (response["message"] / ["code"]).
// ============================================================================

require_once __DIR__ . '/EllenAuth.php';

// ---- CONFIG: replace with your app's values from the dashboard --------------
define('APP_NAME', 'MyApp');
define('OWNERID', 'your_ownerid_here');
define('SECRET', getenv('ELLEN_SECRET') ?: 'paste_secret_here');
define('VERSION', '1.0');
define('API_URL', 'https://auth.ellencloud.app');
// ------------------------------------------------------------------------------

$auth = new EllenAuth(APP_NAME, OWNERID, SECRET, VERSION, API_URL);
$hwid = $auth->getHWID();
$info = null; // `info` object from the last login/register/license

function reason(EllenAuth $auth, Exception $e): string
{
    $msg = trim((string)($auth->response['message'] ?? ''));
    return $msg !== '' ? $msg : trim($e->getMessage());
}

function report(EllenAuth $auth, string $action, ?Exception $e = null): void
{
    if ($e === null) {
        echo "$action OK: " . ($auth->response['message'] ?? '') . "\n";
    } else {
        echo "$action failed: " . reason($auth, $e)
            . " (code=" . ($auth->response['code'] ?? '') . ", HTTP " . ($auth->response['status'] ?? '') . ")\n";
    }
}

function showPanel(EllenAuth $auth, ?array $info, string $hwid): void
{
    $info = $info ?? [];
    echo "\n--- User panel ------------------------------------------------\n";
    echo "Username     : " . ($info['username'] ?? $auth->response['info']['username'] ?? '(license session)') . "\n";
    echo "Subscription : " . ($info['subscription'] ?? '-') . "\n";
    echo "Level        : " . ($info['level'] ?? '-') . "\n";
    echo "Status       : " . ($info['status'] ?? 'active') . "\n";
    echo "Expiry       : " . ($info['user_expires_at'] ?? 'lifetime (no expiry)') . "\n";
    echo "HWID         : $hwid\n";
    echo "----------------------------------------------------------------\n\n";
}

function ask(string $label): string
{
    echo $label;
    $line = fgets(STDIN);
    return $line === false ? '' : trim($line);
}

try {
    $auth->init();
    report($auth, 'Init');
} catch (Exception $e) {
    report($auth, 'Init', $e);
    echo "Check the CONFIG values at the top of cli.php, then re-run.\n";
    exit(1);
}

// One-shot argv mode (same calls the menu makes).
$cmd = $argv[1] ?? null;
try {
    if ($cmd === 'login') {
        $auth->login($argv[2] ?? '', $argv[3] ?? '', $hwid);
        $info = $auth->response['info'] ?? null;
        report($auth, 'Login'); showPanel($auth, $info, $hwid);
        exit(0);
    }
    if ($cmd === 'register') {
        $auth->register($argv[2] ?? '', $argv[3] ?? '', $argv[4] ?? '', '', $hwid);
        $info = $auth->response['info'] ?? null;
        report($auth, 'Register'); showPanel($auth, $info, $hwid);
        exit(0);
    }
    if ($cmd === 'license') {
        $auth->license($argv[2] ?? '', $hwid);
        $info = $auth->response['info'] ?? null;
        report($auth, 'License'); showPanel($auth, $info, $hwid);
        exit(0);
    }
    if ($cmd !== null) {
        echo "Unknown command \"$cmd\". Run without arguments for the interactive menu.\n";
        exit(1);
    }
} catch (Exception $e) {
    report($auth, ucfirst((string)$cmd), $e);
    exit(1);
}

// Interactive menu.
$loggedIn = false;
while (true) {
    echo $loggedIn ? "(logged in) " : "(not logged in) ";
    echo "[1] Login [2] Register [3] License only [4] Check session [5] My info "
        . "[6] Variables [7] Upgrade [8] Log event [9] Forgot password "
        . "[10] Change password [11] App info [12] Reset HWID [13] Logout [0] Exit\n";
    $choice = ask('Choice: ');

    try {
        switch ($choice) {
            case '1':
                $auth->login(ask('Username: '), ask('Password: '), $hwid);
                $info = $auth->response['info'] ?? null; $loggedIn = true;
                report($auth, 'Login'); showPanel($auth, $info, $hwid);
                break;
            case '2':
                $auth->register(ask('Username: '), ask('Password: '), ask('License key: '), '', $hwid);
                $info = $auth->response['info'] ?? null; $loggedIn = true;
                report($auth, 'Register'); showPanel($auth, $info, $hwid);
                break;
            case '3':
                $auth->license(ask('License key: '), $hwid);
                $info = $auth->response['info'] ?? null; $loggedIn = true;
                report($auth, 'License'); showPanel($auth, $info, $hwid);
                break;
            case '4':
                if ($auth->check()) {
                    report($auth, 'Session check');
                } else {
                    $loggedIn = false;
                    echo "Session invalid: " . ($auth->response['message'] ?? '') . "\n\n";
                }
                break;
            case '5':
                if ($loggedIn) showPanel($auth, $info, $hwid);
                else echo "(log in first — user info arrives with the login response)\n\n";
                break;
            case '6':
                if (!$loggedIn) { echo "(not logged in)\n\n"; break; }
                $name = ask('Variable name [settings]: ') ?: 'settings';
                if (ask('Set [2] or Get [1]? ') === '2') {
                    $auth->setvar($name, ask('Value: '));
                    report($auth, "setvar $name");
                } else {
                    echo "$name = " . var_export($auth->getvar($name), true) . "\n\n";
                }
                break;
            case '7':
                $auth->upgrade(ask('Username: '), ask('New license key: '));
                report($auth, 'Upgrade');
                echo "(log in again to see the new subscription/expiry)\n\n";
                break;
            case '8':
                if (!$loggedIn) { echo "(not logged in)\n\n"; break; }
                $auth->log(ask('Log message: ') ?: 'Hello from the PHP CLI example');
                report($auth, 'Log');
                break;
            case '9':
                $auth->forgot(ask('Username: '), ask('Email: '));
                report($auth, 'Forgot password (check your inbox)');
                break;
            case '10':
                if (!$loggedIn) { echo "(not logged in)\n\n"; break; }
                $auth->changePassword(ask('New password: '));
                report($auth, 'Change password');
                break;
            case '11':
                print_r($auth->fetchStats());
                if ($loggedIn) print_r($auth->fetchOnline());
                break;
            case '12':
                if (!$loggedIn) { echo "(not logged in)\n\n"; break; }
                $auth->resetHwid();
                $loggedIn = false; $info = null;
                report($auth, 'HWID reset (now logged out)');
                break;
            case '13':
                $auth->logout();
                $loggedIn = false; $info = null;
                report($auth, 'Logout');
                break;
            case '0':
                break 2;
            case '':
                break;
            default:
                echo "Unknown choice.\n\n";
        }
    } catch (Exception $e) {
        report($auth, 'Action', $e);
        echo "\n";
    }
}
