import com.ellenauth.EllenAuth;

import java.util.Scanner;

/**
 * EllenAuth — Java EXE example (desktop console app).
 * Replace the credentials below with your app's from the EllenAuth dashboard.
 *
 * Build & run (needs Gson on the classpath):
 *   javac -cp gson-2.10.1.jar -d out ../../sdk/java/com/ellenauth/EllenAuth.java Main.java
 *   java  -cp gson-2.10.1.jar:out Main
 * (Download Gson from https://repo1.maven.org/maven2/com/google/code/gson/gson/2.10.1/gson-2.10.1.jar)
 *
 * On failure the real server reason is shown (responseMessage + responseCode),
 * e.g. "Invalid username or password" / "invalid_login".
 */
public class Main {
    private static final Scanner IN = new Scanner(System.in);

    private static String prompt(String label) {
        System.out.print(label);
        return IN.nextLine().trim();
    }

    public static void main(String[] args) {
        EllenAuth auth = new EllenAuth(
            "MyApp",               // App name
            "your_ownerid_here",   // Owner ID
            "paste_secret_here",   // App secret
            "1.0",                 // App version
            "https://auth.ellencloud.app");

        try {
            auth.init();
            System.out.println("Init OK: " + auth.responseMessage);
        } catch (EllenAuth.EllenAuthBaseException e) {
            System.out.println("Init failed: " + auth.responseMessage + " (code=" + auth.responseCode + ")");
            return;
        }

        System.out.print("Login [1], Register [2], License only [3]? ");
        String choice = IN.nextLine().trim();

        try {
            if (choice.equals("2")) {
                String user = prompt("Username: ");
                String pass = prompt("Password: ");
                String key = prompt("License key: ");
                auth.register(user, pass, key);
                System.out.println("Registered: " + auth.responseMessage);
            } else if (choice.equals("3")) {
                String key = prompt("License key: ");
                auth.license(key);
                System.out.println("License OK: " + auth.responseMessage);
            } else {
                String user = prompt("Username: ");
                String pass = prompt("Password: ");
                auth.login(user, pass);
                System.out.println("Login OK: " + auth.responseMessage);
            }
            System.out.println("Access granted — run your protected code here.");
        } catch (EllenAuth.EllenAuthBaseException e) {
            System.out.println("Failed: " + auth.responseMessage
                + " (code=" + auth.responseCode + ", HTTP " + auth.responseStatus + ")");
        }
    }
}
