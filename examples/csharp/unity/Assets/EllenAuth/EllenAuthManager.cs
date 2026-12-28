// ============================================================================
// EllenAuthManager — Unity MonoBehaviour wrapper around the EllenAuth C# SDK
// ----------------------------------------------------------------------------
// The Unity counterpart of KeyAuth's KeyAuthManager: attach this component
// to a GameObject, point your UI at it (see ExampleLoginUI.cs), and gate
// your game behind Login/Register/License.
//
// Network calls run on the SDK's async API off the Unity main thread
// (Task.Run); results marshal back through the captured
// SynchronizationContext so callbacks touch Unity objects safely.
//
// HWID = SystemInfo.deviceUniqueIdentifier (stable per device/install).
// On failure every method reports false and LastMessage/LastCode carry the
// exact server reason (e.g. "Invalid username or password" / "invalid_login").
// ============================================================================
using System;
using System.Threading;
using System.Threading.Tasks;
using EllenAuthSDK;
using UnityEngine;

public class EllenAuthManager : MonoBehaviour
{
    [Header("EllenAuth credentials (from your dashboard Application)")]
    public string AppName = "MyApp";
    public string OwnerId = "your_ownerid_here";
    public string Secret = "paste_secret_here";
    public string Version = "1.0";
    public string ApiUrl = "https://auth.ellencloud.app";

    public bool IsInitialized { get; private set; }
    public bool IsLoggedIn { get; private set; }
    public string LastMessage { get; private set; } = "";
    public string LastCode { get; private set; } = "";
    public string Username { get; private set; } = "";
    public string Subscription { get; private set; } = "";
    public string Expiry { get; private set; } = "";

    private EllenAuth auth;
    private SynchronizationContext mainThread;

    void Awake()
    {
        mainThread = SynchronizationContext.Current;
        auth = new EllenAuth(AppName, OwnerId, Secret, Version, ApiUrl);
    }

    void Start()
    {
        Init();
    }

    string Hwid() => SystemInfo.deviceUniqueIdentifier;

    void Post(Action action)
    {
        if (mainThread != null) mainThread.Post(_ => action(), null);
        else action();
    }

    void Fail(Exception e, Action<bool> done)
    {
        LastMessage = auth.response?.message ?? e.Message;
        LastCode = auth.response?.code ?? "";
        IsLoggedIn = false;
        Post(() => done?.Invoke(false));
    }

    void Succeed(Action<bool> done)
    {
        LastMessage = auth.response?.message ?? "";
        LastCode = auth.response?.code ?? "";
        Username = auth.user_data?.username ?? Username;
        if (auth.user_data?.subscriptions != null && auth.user_data.subscriptions.Count > 0)
        {
            Subscription = auth.user_data.subscriptions[0].subscription;
            Expiry = auth.user_data.subscriptions[0].expiry;
        }
        Post(() => done?.Invoke(true));
    }

    public void Init(Action<bool> done = null)
    {
        _ = Task.Run(async () =>
        {
            try { await auth.Init(); IsInitialized = true; Succeed(done); }
            catch (Exception e) { Fail(e, done); }
        });
    }

    public void Login(string username, string password, Action<bool> done = null)
    {
        _ = Task.Run(async () =>
        {
            try { await auth.Login(username, password, Hwid()); IsLoggedIn = true; Succeed(done); }
            catch (Exception e) { Fail(e, done); }
        });
    }

    public void Register(string username, string password, string key, Action<bool> done = null)
    {
        _ = Task.Run(async () =>
        {
            try { await auth.Register(username, password, key, Hwid()); IsLoggedIn = true; Succeed(done); }
            catch (Exception e) { Fail(e, done); }
        });
    }

    public void License(string key, Action<bool> done = null)
    {
        _ = Task.Run(async () =>
        {
            try { await auth.License(key, Hwid()); IsLoggedIn = true; Succeed(done); }
            catch (Exception e) { Fail(e, done); }
        });
    }

    public void Check(Action<bool> done = null)
    {
        _ = Task.Run(async () =>
        {
            try
            {
                bool ok = await auth.Validate();
                IsLoggedIn = ok;
                if (ok) Succeed(done);
                else { LastMessage = auth.response?.message ?? "Session invalid"; LastCode = auth.response?.code ?? ""; Post(() => done?.Invoke(false)); }
            }
            catch (Exception e) { Fail(e, done); }
        });
    }

    public void Logout(Action<bool> done = null)
    {
        _ = Task.Run(async () =>
        {
            try { await auth.logout(); } catch { /* already gone server-side */ }
            IsLoggedIn = false;
            LastMessage = auth.response?.message ?? "Logged out.";
            Post(() => done?.Invoke(true));
        });
    }

    public void GetVar(string name, Action<string> done = null)
    {
        _ = Task.Run(async () =>
        {
            try { string v = await auth.getvar(name); Post(() => done?.Invoke(v)); }
            catch (Exception e) { LastMessage = auth.response?.message ?? e.Message; Post(() => done?.Invoke(null)); }
        });
    }

    public void SetVar(string name, string data, Action<bool> done = null)
    {
        _ = Task.Run(async () =>
        {
            try { await auth.setvar(name, data); Succeed(done); }
            catch (Exception e) { Fail(e, done); }
        });
    }
}
