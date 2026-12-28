"""
ELLEN AUTH — Python DLL/Class Library Example
Target: WITHIN windows apps: dll (used as library imported by host EXE, C# via pythonnet, or other Python app)
Expose simple functions for host to call. All failures return False and put the
real server reason in last_message() / last_code() (KeyAuth-style response).

Host EXE (C#) via pythonnet:
  dynamic auth = Py.Import("dll_usage");
  auth.configure("MyApp", "OWNERID", "secret", "1.0", "https://auth.ellencloud.app");
  bool ok = auth.authenticate("ELLEN-XXXX-...");
  if (!ok) Show(auth.last_message());

Or pure Python host:
  import dll_usage
  dll_usage.configure(...)
  dll_usage.authenticate("ELLEN-XXXX-...")
"""
import os as _os
import sys as _sys

# Vendored SDK lives in ./EllenAuth next to this file (copy of
# ../../../sdk/python/EllenAuth) so the project works standalone.
_sys.path.insert(0, _os.path.dirname(_os.path.abspath(__file__)))

from EllenAuth import EllenAuth, EllenAuthError

# Config (host should call configure() at runtime instead of hard-coding)
_NAME = "MyApp"
_OWNERID = "your_ownerid_here"
_SECRET = "paste_secret_here"
_VERSION = "1.0"
_API_URL = "https://auth.ellencloud.app"

_auth_instance: EllenAuth | None = None


def configure(name, ownerid, secret, version="1.0", api_url="https://auth.ellencloud.app"):
    """Called by the host first. Resets the shared client with host-supplied credentials."""
    global _NAME, _OWNERID, _SECRET, _VERSION, _API_URL, _auth_instance
    _NAME, _OWNERID, _SECRET, _VERSION, _API_URL = name, ownerid, secret, version, api_url
    _auth_instance = None


def _get_auth() -> EllenAuth:
    global _auth_instance
    if _auth_instance is None:
        _auth_instance = EllenAuth(name=_NAME, ownerid=_OWNERID, secret=_SECRET, version=_VERSION, api_url=_API_URL)
        _auth_instance.init()
    return _auth_instance


def last_message() -> str:
    """Human-readable reason for the last failure (or success message)."""
    if _auth_instance is None:
        return ""
    return _auth_instance.response.get("message", "") or ""


def last_code() -> str:
    """Stable machine code for the last failure, e.g. 'invalid_login', 'license_used'."""
    if _auth_instance is None:
        return ""
    return _auth_instance.response.get("code", "") or ""


def authenticate(key: str, hwid: str | None = None) -> bool:
    """Called by host EXE/DLL loader. Returns True if license valid and HWID matches."""
    try:
        auth = _get_auth()
        auth.license(key, hwid=hwid)
        return auth.validate()
    except EllenAuthError as e:
        print(f"[EllenAuth DLL] {e}")
        return False


def login(username: str, password: str, hwid: str | None = None) -> bool:
    """Username/password login for the host. Reason via last_message()/last_code()."""
    try:
        auth = _get_auth()
        auth.login(username, password, hwid=hwid)
        return True
    except EllenAuthError as e:
        print(f"[EllenAuth DLL] {e}")
        return False


def register(username: str, password: str, key: str, hwid: str | None = None) -> bool:
    """Register with a license key. Reason via last_message()/last_code()."""
    try:
        auth = _get_auth()
        auth.register(username, password, key, hwid=hwid)
        return True
    except EllenAuthError as e:
        print(f"[EllenAuth DLL] {e}")
        return False


def validate_session() -> bool:
    """Host can poll this to check session still valid."""
    if _auth_instance is None: return False
    return _auth_instance.validate()


def get_var(var_id: str) -> str | None:
    try: return _get_auth().var(var_id)
    except Exception: return None


# For testing as standalone
if __name__ == "__main__":
    k = input("Key: ").strip()
    print("authenticate:", authenticate(k))
    print("validate:", validate_session())
