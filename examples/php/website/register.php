<?php
session_start();
require_once __DIR__ . '/config.php';

if (!empty($_SESSION['logged_in'])) {
    header('Location: dashboard.php');
    exit;
}

$error = '';
if ($_SERVER['REQUEST_METHOD'] === 'POST') {
    $username = trim($_POST['Username'] ?? '');
    $password = $_POST['Password'] ?? '';
    $key = trim($_POST['License'] ?? '');
    if ($username === '' || $password === '' || $key === '') {
        $error = 'Fill username, password and license key';
    } else {
        try {
            $auth = ellen_auth();
            if (!$auth->initialized) $auth->init();
            $auth->register($username, $password, $key);
            $auth->login($username, $password); // auto-login after register
            $_SESSION['logged_in'] = true;
            $_SESSION['Username'] = $auth->response['info']['username'] ?? $username;
            $_SESSION['Subscription'] = $auth->response['info']['subscription'] ?? 'default';
            $_SESSION['UserExpiresAt'] = $auth->response['info']['user_expires_at'] ?? null;
            header('Location: dashboard.php');
            exit;
        } catch (Exception $e) {
            $error = ellen_reason($e);
        }
    }
}
?>
<!doctype html>
<html lang="en">
<head><meta charset="utf-8"><title>EllenAuth — Register</title>
<style>body{font-family:system-ui;background:#0b0f14;color:#e6edf3;display:flex;justify-content:center;padding-top:8vh}
.card{background:#111826;border:1px solid #263244;border-radius:16px;padding:28px;width:340px}
input{width:100%;box-sizing:border-box;margin:6px 0 14px;padding:10px;border-radius:8px;border:1px solid #263244;background:#0b0f14;color:#e6edf3}
button{width:100%;padding:11px;border:0;border-radius:8px;background:#2ea043;color:#fff;font-weight:700;cursor:pointer}
.err{color:#ff7b72;margin-bottom:12px;text-align:center}a{color:#58a6ff}</style></head>
<body><div class="card">
<h2>Create account</h2>
<?php if ($error): ?><div class="err"><?= htmlspecialchars($error) ?></div><?php endif; ?>
<form method="post">
<input name="Username" placeholder="Username" required>
<input name="Password" type="password" placeholder="Password" required>
<input name="License" placeholder="License key — ELLEN-XXXX-XXXX-XXXX-XXXX" required>
<button type="submit">Register</button>
</form>
<p>Already have an account? <a href="login.php">Sign in</a></p>
</div></body></html>
