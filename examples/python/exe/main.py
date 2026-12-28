"""EllenAuth — Python EXE example: full console project.

A complete, runnable CLI app: init -> login / register / license -> user
panel -> session check -> variables -> upgrade -> log -> logout.
The SDK is vendored in the EllenAuth/ package next to this file (a copy of
../../../sdk/python/EllenAuth) so the project runs standalone:

    pip install -r requirements.txt   # requests (the SDK's only dependency)
    python main.py

PyInstaller:  pyinstaller --onefile main.py   (the EllenAuth/ package beside
main.py is picked up automatically; add --hidden-import EllenAuth if needed)
On failure the real server reason is shown (response["message"] / ["code"]).
"""
import pprint

from EllenAuth import EllenAuth, EllenAuthError

# ---- CONFIG: replace with your app's values from the dashboard --------------
APP_NAME = "MyApp"
OWNERID = "your_ownerid_here"
SECRET = "paste_secret_here"
VERSION = "1.0"
API_URL = "https://auth.ellencloud.app"
# ------------------------------------------------------------------------------


def report(auth: EllenAuth, action: str, err: Exception | None = None) -> None:
    r = auth.response or {}
    if err is not None:
        print(f"{action} failed: {r.get('message') or err} "
              f"(code={r.get('code', '')}, HTTP {r.get('status', '')})")
    else:
        print(f"{action} OK: {r.get('message')}")


def show_panel(auth: EllenAuth) -> None:
    u = auth.user_data
    print("\n--- User panel ------------------------------------------------")
    print(f"Username     : {u.username}")
    print(f"Subscription : {u.subscription}")
    print(f"Expiry (unix): {u.expires or 'lifetime (no expiry)'}")
    print(f"IP (at login): {u.ip}")
    print(f"HWID         : {auth.get_hwid()}")
    for s in u.subscriptions or []:
        print(f"Subscription : {s.get('subscription')} (expiry={s.get('expiry')}, timeleft={s.get('timeleft')}s)")
    print("----------------------------------------------------------------\n")


def main() -> None:
    auth = EllenAuth(APP_NAME, OWNERID, SECRET, VERSION, API_URL)
    hwid = auth.get_hwid()  # stable per-machine hash built into the SDK
    try:
        auth.init()
        report(auth, "Init")
    except EllenAuthError as e:
        report(auth, "Init", e)
        print("Check the CONFIG values at the top of main.py, then re-run.")
        return

    logged_in = False
    while True:
        who = f"logged in as {auth.user_data.username}" if logged_in else "not logged in"
        print(f"({who}) [1] Login [2] Register [3] License only [4] Check session "
              f"[5] My info [6] Variables [7] Upgrade [8] Log event "
              f"[9] Online users [10] Logout [0] Exit")
        choice = input("Choice: ").strip()

        try:
            if choice == "1":
                auth.login(input("Username: ").strip(), input("Password: "), hwid=hwid)
                logged_in = True
                report(auth, "Login"); show_panel(auth)
            elif choice == "2":
                auth.register(input("Username: ").strip(), input("Password: "),
                              input("License key: ").strip(), hwid=hwid)
                logged_in = True
                report(auth, "Register"); show_panel(auth)
            elif choice == "3":
                auth.license(input("License key: ").strip(), hwid=hwid)
                logged_in = True
                report(auth, "License"); show_panel(auth)
            elif choice == "4":
                if auth.check():
                    report(auth, "Session check")
                else:
                    logged_in = False
                    print(f"Session invalid: {auth.response.get('message')}\n")
            elif choice == "5":
                if logged_in:
                    show_panel(auth)
                else:
                    print("(log in first — user info arrives with the login response)\n")
            elif choice == "6":
                if not logged_in:
                    print("(not logged in)\n"); continue
                name = input("Variable name [settings]: ").strip() or "settings"
                if input("Set [2] or Get [1]? ").strip() == "2":
                    auth.setvar(name, input("Value: "))
                    report(auth, f"setvar {name}")
                else:
                    print(f"{name} = {auth.getvar(name)!r}\n")
            elif choice == "7":
                auth.upgrade(input("Username: ").strip(), input("New license key: ").strip())
                report(auth, "Upgrade")
                print("(log in again to see the new subscription/expiry)\n")
            elif choice == "8":
                if not logged_in:
                    print("(not logged in)\n"); continue
                auth.log(input("Log message: ").strip() or "Hello from the Python example")
                report(auth, "Log")
            elif choice == "9":
                print("fetchStats:"); pprint.pprint(auth.fetchStats())
                if logged_in:
                    print("Online now:"); pprint.pprint(auth.fetchOnline())
                print()
            elif choice == "10":
                if logged_in:
                    auth.logout()
                    logged_in = False
                    report(auth, "Logout")
            elif choice == "0":
                break
            elif choice:
                print("Unknown choice.\n")
        except EllenAuthError as e:
            report(auth, "Action", e)
            print()


if __name__ == "__main__":
    main()
