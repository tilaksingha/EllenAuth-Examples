"""EllenAuth Python DLL example — sample host.

Consumes dll_usage.py (the library module in this folder) the way a real
host would: configure once, call bool-returning functions, and read
last_message()/last_code() on failure. Run it standalone to prove the
library works before embedding it:

    pip install -r requirements.txt
    python host_example.py

Embedding in a C# host via pythonnet (see README.md) uses the exact same
configure()/authenticate()/login() surface.
"""
import dll_usage

# ---- CONFIG: replace with your app's values from the dashboard --------------
APP_NAME = "MyApp"
OWNERID = "your_ownerid_here"
SECRET = "paste_secret_here"
VERSION = "1.0"
API_URL = "https://auth.ellencloud.app"
# ------------------------------------------------------------------------------


def main() -> None:
    dll_usage.configure(APP_NAME, OWNERID, SECRET, VERSION, API_URL)

    choice = input("Login [1], Register [2], License only [3]? ").strip()
    if choice == "2":
        ok = dll_usage.register(
            input("Username: ").strip(),
            input("Password: "),
            input("License key: ").strip(),
        )
        action = "Register"
    elif choice == "3":
        ok = dll_usage.authenticate(input("License key: ").strip())
        action = "License"
    else:
        ok = dll_usage.login(
            input("Username: ").strip(),
            input("Password: "),
        )
        action = "Login"

    if not ok:
        print(f"{action} failed: {dll_usage.last_message()} (code={dll_usage.last_code()})")
        print("Check the CONFIG values at the top of host_example.py.")
        return

    print(f"{action} OK: {dll_usage.last_message()}")
    print(f"validate_session() -> {dll_usage.validate_session()}")
    print(f"get_var('test')    -> {dll_usage.get_var('test')!r}")
    print("Access granted — run your protected code here.")


if __name__ == "__main__":
    main()
