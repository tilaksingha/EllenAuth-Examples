<?php
// EllenAuth — PHP website example configuration.
// Replace with your app's credentials from the EllenAuth dashboard.
// NEVER commit a real secret to a public repo — load it from the environment in production.
define('ELLEN_APP_NAME', 'MyApp');
define('ELLEN_OWNER_ID', 'your_ownerid_here');
define('ELLEN_SECRET', getenv('ELLEN_SECRET') ?: 'paste_secret_here');
define('ELLEN_VERSION', '1.0');
define('ELLEN_API_URL', 'https://auth.ellencloud.app');

// Vendored SDK copy in ./lib (mirror of ../../../sdk/php/EllenAuth.php) —
// keeps this project self-contained.
require_once __DIR__ . '/lib/EllenAuth.php';

function ellen_auth(): EllenAuth
{
    static $auth = null;
    if ($auth === null) {
        $auth = new EllenAuth(ELLEN_APP_NAME, ELLEN_OWNER_ID, ELLEN_SECRET, ELLEN_VERSION, ELLEN_API_URL);
    }
    return $auth;
}

function ellen_reason(Exception $e): string
{
    $auth = ellen_auth();
    $msg = trim((string)($auth->response['message'] ?? ''));
    return $msg !== '' ? $msg : trim($e->getMessage());
}
