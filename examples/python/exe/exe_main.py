"""EllenAuth — Python EXE example (console app, PyInstaller-ready).

Replace the credentials below with your app's from the EllenAuth dashboard.
Run:  python exe_main.py
On failure the real server reason is shown (response["message"] / ["code"]),
e.g. "Invalid username or password" / "invalid_login".
"""
import os
import sys

# Use the unified SDK from this repo (../../sdk/python). When frozen with
# PyInstaller, bundle that folder (--add-data / hidden import) or install the
# SDK package from the dashboard instead.
sys.path.insert(0, os.path.join(os.path.dirname(os.path.abspath(__file__)), "..", "..", "..", "sdk", "python"))

from EllenAuth import EllenAuth, EllenAuthError

# TODO: your app credentials from the EllenAuth dashboard.
NAME = "MyApp"
OWNERID = "your_ownerid_here"
SECRET = "paste_secret_here"
VERSION = "1.0"
API_URL = "https://auth.ellencloud.app"


def main():
    auth = EllenAuth(NAME, OWNERID, SECRET, VERSION, API_URL)
    try:
        auth.init()
        print(f"Init OK: {auth.response.get('message')}")
    except EllenAuthError as e:
        print(f"Init failed: {auth.response.get('message') or e} (code={auth.response.get('code')})")
        return

    choice = input("Login [1], Register [2], License only [3]? ").strip()
    try:
        if choice == "2":
            user = input("Username: ").strip()
            pw = input("Password: ")
            key = input("License key: ").strip()
            auth.register(user, pw, key)
            print(f"Registered: {auth.response.get('message')}")
        elif choice == "3":
            key = input("License key: ").strip()
            auth.license(key)
            print(f"License OK: {auth.response.get('message')}")
        else:
            user = input("Username: ").strip()
            pw = input("Password: ")
            auth.login(user, pw)
            print(f"Login OK: {auth.response.get('message')} (user={auth.user_data.username})")
        print("Access granted — run your protected code here.")
    except EllenAuthError as e:
        print(f"Failed: {auth.response.get('message') or e} "
              f"(code={auth.response.get('code')}, HTTP {auth.response.get('status')})")


if __name__ == "__main__":
    main()
