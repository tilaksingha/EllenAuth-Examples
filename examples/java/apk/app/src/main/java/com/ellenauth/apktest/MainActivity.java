package com.ellenauth.apktest;

import android.app.Activity;
import android.graphics.Color;
import android.os.Bundle;
import android.provider.Settings;
import android.text.InputType;
import android.view.View;
import android.widget.Button;
import android.widget.EditText;
import android.widget.LinearLayout;
import android.widget.TextView;

import com.ellenauth.EllenAuth;
import com.google.gson.JsonObject;

import java.util.concurrent.ExecutorService;
import java.util.concurrent.Executors;

/**
 * EllenAuth APK live-test screen.
 * Auth part only uses the unified SDK (com.ellenauth.EllenAuth).
 * HWID = ANDROID_ID (stable per device/app signing key), passed via the
 * hwid overloads of login/register/license.
 */
public class MainActivity extends Activity {

    // TODO: replace with your own app credentials from the EllenAuth dashboard.
    private static final String APP_NAME = "MyApp";
    private static final String OWNERID = "your_ownerid_here";
    private static final String SECRET = "paste_secret_here";
    private static final String VERSION = "1.0";
    private static final String API_URL = "https://auth.ellencloud.app";

    private EllenAuth auth;
    private volatile boolean initialized = false;
    private String hwid;

    private final ExecutorService bg = Executors.newSingleThreadExecutor();

    private EditText userEntry, passEntry, keyEntry;
    private TextView statusView, hwidView;
    private Button loginBtn, registerBtn, licenseBtn;

    @Override
    protected void onCreate(Bundle savedInstanceState) {
        super.onCreate(savedInstanceState);

        hwid = Settings.Secure.getString(getContentResolver(), Settings.Secure.ANDROID_ID);
        if (hwid == null || hwid.isEmpty()) hwid = "unknown-android-id";

        LinearLayout root = new LinearLayout(this);
        root.setOrientation(LinearLayout.VERTICAL);
        root.setPadding(48, 64, 48, 48);

        TextView title = new TextView(this);
        title.setText("EllenAuth APK Test");
        title.setTextSize(22);
        root.addView(title);

        hwidView = new TextView(this);
        hwidView.setText("HWID: " + hwid);
        hwidView.setTextSize(12);
        root.addView(hwidView);

        userEntry = new EditText(this);
        userEntry.setHint("Username");
        root.addView(userEntry);

        passEntry = new EditText(this);
        passEntry.setHint("Password");
        passEntry.setInputType(InputType.TYPE_CLASS_TEXT | InputType.TYPE_TEXT_VARIATION_PASSWORD);
        root.addView(passEntry);

        keyEntry = new EditText(this);
        keyEntry.setHint("License Key (register only) — ELLEN-XXXX-XXXX-XXXX-XXXX");
        root.addView(keyEntry);

        statusView = new TextView(this);
        statusView.setText("Initializing…");
        statusView.setPadding(0, 32, 0, 32);
        root.addView(statusView);

        loginBtn = new Button(this);
        loginBtn.setText("LOGIN");
        loginBtn.setOnClickListener(v -> onLogin());
        root.addView(loginBtn);

        registerBtn = new Button(this);
        registerBtn.setText("REGISTER");
        registerBtn.setOnClickListener(v -> onRegister());
        root.addView(registerBtn);

        licenseBtn = new Button(this);
        licenseBtn.setText("LICENSE ONLY");
        licenseBtn.setOnClickListener(v -> onLicense());
        root.addView(licenseBtn);

        setContentView(root);
        setBusy(true);

        bg.execute(() -> {
            try {
                auth = new EllenAuth(APP_NAME, OWNERID, SECRET, VERSION, API_URL);
                auth.init();
                initialized = true;
                runOnUiThread(() -> {
                    setBusy(false);
                    showOk(auth.responseMessage != null ? auth.responseMessage : "Initialized");
                });
            } catch (Exception e) {
                runOnUiThread(() -> {
                    setBusy(false);
                    showErr("Init failed: " + reason(e));
                });
            }
        });
    }

    private void onLogin() {
        String user = userEntry.getText().toString().trim();
        String pass = passEntry.getText().toString();
        if (user.isEmpty() || pass.isEmpty()) {
            showErr("Enter username & password");
            return;
        }
        setBusy(true);
        showInfo("Contacting EllenAuth…");
        bg.execute(() -> {
            try {
                ensureInit();
                JsonObject r = auth.login(user, pass, hwid);
                runOnUiThread(() -> {
                    setBusy(false);
                    showOk("Login successful — " + auth.responseMessage + infoLine(r));
                });
            } catch (Exception e) {
                runOnUiThread(() -> {
                    setBusy(false);
                    showErr(reason(e));
                });
            }
        });
    }

    private void onRegister() {
        String user = userEntry.getText().toString().trim();
        String pass = passEntry.getText().toString();
        String key = keyEntry.getText().toString().trim();
        if (user.isEmpty() || pass.isEmpty() || key.isEmpty()) {
            showErr("Fill username, password and license key");
            return;
        }
        setBusy(true);
        showInfo("Contacting EllenAuth…");
        bg.execute(() -> {
            try {
                ensureInit();
                auth.register(user, pass, key, hwid);
                String registeredMsg = auth.responseMessage;
                // Auto-login (same flow as the other live-test sources).
                try {
                    JsonObject r = auth.login(user, pass, hwid);
                    runOnUiThread(() -> {
                        setBusy(false);
                        showOk("Registered! Login successful — " + auth.responseMessage + infoLine(r));
                    });
                } catch (Exception e2) {
                    runOnUiThread(() -> {
                        setBusy(false);
                        showErr("Registered but login failed: " + reason(e2));
                    });
                }
            } catch (Exception e) {
                runOnUiThread(() -> {
                    setBusy(false);
                    showErr(reason(e));
                });
            }
        });
    }

    private void onLicense() {
        String key = keyEntry.getText().toString().trim();
        if (key.isEmpty()) {
            showErr("Enter a license key (License Key field above)");
            return;
        }
        setBusy(true);
        showInfo("Contacting EllenAuth…");
        bg.execute(() -> {
            try {
                ensureInit();
                JsonObject r = auth.license(key, hwid);
                runOnUiThread(() -> {
                    setBusy(false);
                    showOk("License OK — " + auth.responseMessage + infoLine(r));
                });
            } catch (Exception e) {
                runOnUiThread(() -> {
                    setBusy(false);
                    showErr(reason(e));
                });
            }
        });
    }

    /** Subscription + expiry from the login/register/license `info` object, for display. */
    private String infoLine(JsonObject r) {
        try {
            if (r == null || !r.has("info") || !r.get("info").isJsonObject()) return "";
            JsonObject info = r.getAsJsonObject("info");
            String sub = info.has("subscription") && info.get("subscription").isJsonPrimitive()
                    ? info.get("subscription").getAsString() : "";
            String exp = "";
            if (info.has("user_expires_at") && info.get("user_expires_at").isJsonPrimitive())
                exp = info.get("user_expires_at").getAsString();
            else if (info.has("expires_at") && info.get("expires_at").isJsonPrimitive())
                exp = info.get("expires_at").getAsString();
            if (sub.isEmpty() && exp.isEmpty()) return "";
            return "\nSubscription: " + (sub.isEmpty() ? "-" : sub)
                    + " · expiry: " + (exp.isEmpty() ? "lifetime" : exp);
        } catch (Exception e) {
            return "";
        }
    }

    private void ensureInit() throws Exception {
        if (!initialized) {
            if (auth == null) auth = new EllenAuth(APP_NAME, OWNERID, SECRET, VERSION, API_URL);
            auth.init();
            initialized = true;
        }
    }

    /** Clean server reason: responseMessage (set by the SDK) wins over the exception prefix. */
    private String reason(Exception e) {
        if (auth != null && auth.responseMessage != null && !auth.responseMessage.trim().isEmpty()) {
            return auth.responseMessage;
        }
        String m = e.getMessage();
        return (m == null || m.trim().isEmpty()) ? "Authentication failed" : m;
    }

    private void setBusy(boolean busy) {
        loginBtn.setEnabled(!busy);
        registerBtn.setEnabled(!busy);
        licenseBtn.setEnabled(!busy);
    }

    private void showInfo(String msg) {
        statusView.setText(msg);
        statusView.setTextColor(Color.parseColor("#9ca3af"));
    }

    private void showOk(String msg) {
        statusView.setText(msg);
        statusView.setTextColor(Color.parseColor("#00c853"));
    }

    private void showErr(String msg) {
        statusView.setText(msg);
        statusView.setTextColor(Color.parseColor("#ff1a1a"));
    }

    @Override
    protected void onDestroy() {
        bg.shutdownNow();
        super.onDestroy();
    }
}
