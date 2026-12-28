# EllenAuth — Unity Example Project

A ready-to-open **Unity project** (2022.3 LTS) showing the full EllenAuth
flow in a game: credentials on a manager component, a login UI wired to
Login / Register / License-only, subscription + expiry display, HWID from
`SystemInfo.deviceUniqueIdentifier`, and gating into your next scene.
Follows the classic Unity login-manager pattern (manager + login UI scripts + scene).

## Open & run

Requirements: Unity Hub + Unity 2022.3 (any recent LTS works — the editor
will offer to upgrade the project version).

1. **Add the project:** Unity Hub → Add → select this folder
   (`examples/csharp/unity/`). First open generates the `Library/` folder
   (gitignored) and imports the scripts.
2. **Credentials:** select the `EllenAuthManager` GameObject you'll create
   (step 3) and fill its Inspector fields (`AppName / OwnerId / Secret /
   Version`) from your dashboard Application.
3. **Scene:** create a scene with a Canvas containing: username +
   password + license-key `InputField`s, Login/Register/License
   `Button`s, and a status `Text`. Add an empty GameObject named
   `EllenAuthManager` with the `EllenAuthManager` component, add
   `ExampleLoginUI` to the Canvas, and assign the fields in the Inspector
   (the script also self-wires the buttons when assigned). Create a
   `Menu` scene (or set `NextSceneName`) for the post-login gate.
4. Press **Play**.

## What it demonstrates

| Piece | File | Notes |
|---|---|---|
| SDK | `Assets/EllenAuth/EllenAuth.cs` | Vendored C# SDK copy (mirror of `../../../sdk/csharp/`) |
| Manager | `Assets/EllenAuth/EllenAuthManager.cs` | `Init / Login / Register / License / Check / Logout / GetVar / SetVar`; bool callbacks + `LastMessage`/`LastCode`; HWID = device id; network on `Task.Run`, callbacks marshalled to the main thread |
| Login UI | `Assets/EllenAuth/ExampleLoginUI.cs` | Buttons → manager → status text (green/red with the exact server reason) → loads `NextSceneName` on success |
| Project shell | `Packages/manifest.json`, `ProjectSettings/ProjectVersion.txt` | Minimal Unity 2022.3 project so the folder opens directly in Unity Hub |

Every failure surfaces the real server reason in the status text:
`Failed: HWID mismatch (code=hwid_mismatch)` — read
`Manager.LastMessage` / `Manager.LastCode` in your own code the same way.
After login, `Manager.Username / Subscription / Expiry` carry the user
panel info from the login response.

## Project layout

```text
csharp/unity/
├── Assets/EllenAuth/
│   ├── EllenAuth.cs            vendored SDK copy (mirror of ../../../sdk/csharp/)
│   ├── EllenAuthManager.cs     MonoBehaviour auth manager (CONFIG in Inspector)
│   └── ExampleLoginUI.cs       login UI wiring + scene gate
├── Packages/manifest.json
├── ProjectSettings/ProjectVersion.txt
└── README.md
```

> **Not build-verified in our env:** no Unity editor is available here, so
> this project was authored against the SDK's public API (the same code
> that builds as the C# console/Form/WPF examples) and Unity's standard
> project layout, but not compiled by Unity itself. First open in Unity
> will import and compile the scripts; fix any version-upgrade prompts by
> accepting the editor's defaults.

> **Vendored SDK:** `Assets/EllenAuth/EllenAuth.cs` mirrors
> [`sdk/csharp/EllenAuth.cs`](../../../sdk/csharp/EllenAuth.cs). Refresh it
> from `sdk/` whenever the SDK changes.
