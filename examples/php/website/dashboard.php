<?php
session_start();
if (empty($_SESSION['logged_in'])) {
    header('Location: login.php');
    exit;
}
$user = htmlspecialchars($_SESSION['Username'] ?? 'user');
?>
<!doctype html>
<html lang="en">
<head><meta charset="utf-8"><title>EllenAuth — Dashboard</title></head>
<body style="font-family:system-ui">
<h2>Welcome, <?= $user ?></h2>
<p>Authenticated with EllenAuth.</p>
<a href="logout.php">Log out</a>
</body>
</html>
