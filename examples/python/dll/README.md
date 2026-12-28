# EllenAuth — Python DLL / Library Example Project

A complete, buildable **library project**: `dll_usage.py` exposes a small
bool-returning API (`configure / authenticate / login / register /
validate_session / get_var`, with `last_message()` / `last_code()` for the
exact failure reason) so a host app — Python script, C# via pythonnet, or
any embedder — can authenticate through EllenAuth without touching HTTP.
Includes a runnable sample host (`host_example.py`).

## Run the sample host

Requirements: Python ≥ 3.10.

```bash
# 1. Put your credentials in host_example.py (CONFIG block).

pip install -r requirements.txt
python host_example.py
```

## Using it from your own host

```python
import dll_usage

dll_usage.configure("MyApp", "OWNERID", "secret")     # once, with your values
if not dll_usage.authenticate("ELLEN-XXXX-XXXX-XXXX-XXXX"):
    print("failed:", dll_usage.last_message(), dll_usage.last_code())
elif not dll_usage.validate_session():
    print("session dropped:", dll_usage.last_message())
```

From C# with pythonnet the same surface works:

```csharp
dynamic auth = Py.Import("dll_usage");
auth.configure("MyApp", "OWNERID", "secret", "1.0", "https://auth.ellencloud.app");
bool ok = auth.authenticate("ELLEN-XXXX-…");
if (!ok) Show(auth.last_message());
```

## Project layout

```text
python/dll/
├── dll_usage.py          the library module (configure + bool API)
├── host_example.py       sample host proving the library works
├── EllenAuth/
│   └── __init__.py       vendored SDK copy (mirror of ../../../sdk/python/)
├── requirements.txt      requests
└── README.md
```

> **Vendored SDK:** `EllenAuth/` mirrors
> [`sdk/python/EllenAuth/`](../../../sdk/python/EllenAuth). Refresh copies
> with the repo-root `scripts/sync-vendored-sdk.ps1`.

## Notes

- Every failure returns `False` (never raises across the host boundary)
  with the real server reason in `last_message()` and the stable machine
  code (`invalid_login`, `hwid_mismatch`, …) in `last_code()`.
- `dll_usage.py` can also be run directly (`python dll_usage.py`) for a
  quick license-key check.
- Need a native `.dll` instead? Build the C++ DLL project
  (`../../cpp/dll/`) and call it from Python with `ctypes`.
