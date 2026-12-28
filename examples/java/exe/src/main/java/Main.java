import com.ellenauth.EllenAuth;
import com.google.gson.JsonObject;

import java.util.Scanner;

/**
 * EllenAuth — Java EXE example: full console project (desktop JAR app).
 *
 * A complete, runnable console app: init -> login / register / license ->
 * user panel -> session check -> variables -> upgrade -> log -> logout.
 * The SDK is vendored in com/ellenauth/EllenAuth.java next to this file
 * (a copy of ../../../sdk/java/com/ellenauth/EllenAuth.java) so the project
 * builds standalone with only the Gson jar on the classpath:
 *
 *   javac -cp gson-2.10.1.jar -d out src/main/java/com/ellenauth/EllenAuth.java src/main/java/Main.java
 *   java  -cp gson-2.10.1.jar:out Main
 * Or open this folder in IntelliJ/Android Studio (Gradle project) and run Main.
 * (Download Gson from https://repo1.maven.org/maven2/com/google/code/gson/gson/2.10.1/gson-2.10.1.jar)
 *
 * On failure the real server reason is shown (responseMessage + responseCode),
 * e.g. "Invalid username or password" / "invalid_login".
 */
public class Main {
    // ---- CONFIG: replace with your app's values from the dashboard ----------
    private static final String APP_NAME = "MyApp";
    private static final String OWNERID = "your_ownerid_here";
    private static final String SECRET = "paste_secret_here";
    private static final String VERSION = "1.0";
    private static final String API_URL = "https://auth.ellencloud.app";
    // --------------------------------------------------------------------------

    private static final Scanner IN = new Scanner(System.in);
    private static EllenAuth auth;
    private static String hwid;
    private static JsonObject info; // `info` object from the last login/register/license
    private static boolean loggedIn;

    private static String prompt(String label) {
        System.out.print(label);
        return IN.nextLine().trim();
    }

    private static void report(String action, Exception e) {
        if (e == null) {
            System.out.println(action + " OK: " + auth.responseMessage);
        } else {
            String msg = (auth.responseMessage != null && !auth.responseMessage.isEmpty())
                    ? auth.responseMessage : e.getMessage();
            System.out.println(action + " failed: " + msg
                    + " (code=" + auth.responseCode + ", HTTP " + auth.responseStatus + ")");
        }
    }

    private static String str(JsonObject o, String key) {
        return (o != null && o.has(key) && o.get(key).isJsonPrimitive()) ? o.get(key).getAsString() : "";
    }

    private static void remember(JsonObject response) {
        if (response != null && response.has("info") && response.get("info").isJsonObject()) {
            info = response.getAsJsonObject("info");
        }
    }

    private static void showPanel() {
        System.out.println("\n--- User panel ------------------------------------------------");
        System.out.println("Username     : " + (str(info, "username").isEmpty() ? "(license session)" : str(info, "username")));
        System.out.println("Subscription : " + str(info, "subscription"));
        System.out.println("Level        : " + str(info, "level"));
        System.out.println("Status       : " + (str(info, "status").isEmpty() ? "active" : str(info, "status")));
        String exp = str(info, "user_expires_at");
        if (exp.isEmpty()) exp = str(info, "expires_at");
        System.out.println("Expiry       : " + (exp.isEmpty() ? "lifetime (no expiry)" : exp));
        System.out.println("HWID         : " + hwid);
        System.out.println("----------------------------------------------------------------\n");
    }

    public static void main(String[] args) {
        hwid = EllenAuth.getHWID();
        auth = new EllenAuth(APP_NAME, OWNERID, SECRET, VERSION, API_URL);

        try {
            auth.init();
            report("Init", null);
        } catch (Exception e) {
            report("Init", e);
            System.out.println("Check the CONFIG values at the top of Main.java, then rebuild.");
            return;
        }

        while (true) {
            System.out.println((loggedIn ? "(logged in) " : "(not logged in) ")
                    + "[1] Login [2] Register [3] License only [4] Check session [5] My info "
                    + "[6] Variables [7] Upgrade [8] Log event [9] App variable [10] Logout [0] Exit");
            String choice = prompt("Choice: ");

            try {
                switch (choice) {
                    case "1":
                        remember(auth.login(prompt("Username: "), prompt("Password: "), hwid));
                        loggedIn = true; report("Login", null); showPanel();
                        break;
                    case "2":
                        remember(auth.register(prompt("Username: "), prompt("Password: "), prompt("License key: "), hwid));
                        loggedIn = true; report("Register", null); showPanel();
                        break;
                    case "3":
                        remember(auth.license(prompt("License key: "), hwid));
                        loggedIn = true; report("License", null); showPanel();
                        break;
                    case "4":
                        if (auth.validate()) {
                            System.out.println("Session valid (check OK).\n");
                        } else {
                            loggedIn = false;
                            System.out.println("Session invalid: " + auth.responseMessage + "\n");
                        }
                        break;
                    case "5":
                        if (loggedIn) showPanel();
                        else System.out.println("(log in first — user info arrives with the login response)\n");
                        break;
                    case "6":
                        if (!loggedIn) { System.out.println("(not logged in)\n"); break; }
                        String name = prompt("Variable name [settings]: ");
                        if (name.isEmpty()) name = "settings";
                        if (prompt("Set [2] or Get [1]? ").equals("2")) {
                            auth.setvar(name, prompt("Value: "));
                            report("setvar " + name, null);
                        } else {
                            System.out.println(name + " = " + auth.getvar(name) + "\n");
                        }
                        break;
                    case "7":
                        auth.upgrade(prompt("Username: "), prompt("New license key: "));
                        report("Upgrade", null);
                        System.out.println("(log in again to see the new subscription/expiry)\n");
                        break;
                    case "8":
                        if (!loggedIn) { System.out.println("(not logged in)\n"); break; }
                        String msg = prompt("Log message: ");
                        auth.log(msg.isEmpty() ? "Hello from the Java example" : msg);
                        report("Log", null);
                        break;
                    case "9": {
                        String id = prompt("Variable id: ");
                        System.out.println("var(" + id + ") = " + auth.var(id) + "\n");
                        break;
                    }
                    case "10":
                        auth.logout();
                        loggedIn = false; info = null;
                        report("Logout", null);
                        break;
                    case "0":
                        return;
                    case "":
                        break;
                    default:
                        System.out.println("Unknown choice.\n");
                }
            } catch (Exception e) {
                report("Action", e);
                System.out.println();
            }
        }
    }
}
