// ============================================================================
// ExampleLoginUI — minimal Unity UI wiring for EllenAuthManager.
// ----------------------------------------------------------------------------
// Hook-up (30 seconds in the Editor):
//   1. Create a Canvas with: username InputField, password InputField,
//      license-key InputField, Login / Register / License Buttons, and a
//      status Text (TextMeshPro or legacy UI Text both work via the fields
//      below — assign the components in the Inspector).
//   2. Add EllenAuthManager to an empty GameObject ("EllenAuthManager") and
//      fill in your dashboard credentials there.
//   3. Add this component to the Canvas (or any UI parent), assign its
//      fields in the Inspector, and call its On*Button methods from the
//      Buttons' OnClick events (or leave unassigned — it wires clicks itself
//      when the Button fields are set).
//
// On success it loads the scene named `NextSceneName` — set that to your
// menu/game scene, or replace LoadNextScene() with your own gating logic.
// ============================================================================
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

public class ExampleLoginUI : MonoBehaviour
{
    [Header("Refs (assign in Inspector)")]
    public EllenAuthManager Manager;
    public InputField UsernameField;
    public InputField PasswordField;
    public InputField KeyField;
    public Text StatusText;
    public Button LoginButton;
    public Button RegisterButton;
    public Button LicenseButton;

    [Header("Flow")]
    public string NextSceneName = "Menu";

    void Start()
    {
        if (Manager == null)
            Manager = FindFirstObjectByType<EllenAuthManager>();
        if (Manager == null)
        {
            SetStatus("EllenAuthManager not found in scene.", false);
            return;
        }

        if (LoginButton != null) LoginButton.onClick.AddListener(OnLoginButton);
        if (RegisterButton != null) RegisterButton.onClick.AddListener(OnRegisterButton);
        if (LicenseButton != null) LicenseButton.onClick.AddListener(OnLicenseButton);

        SetStatus("Ready. Enter your credentials.", true);
    }

    public void OnLoginButton()
    {
        Manager.Login(UsernameField.text.Trim(), PasswordField.text, OnAuthDone);
    }

    public void OnRegisterButton()
    {
        Manager.Register(UsernameField.text.Trim(), PasswordField.text, KeyField.text.Trim(), OnAuthDone);
    }

    public void OnLicenseButton()
    {
        Manager.License(KeyField.text.Trim(), OnAuthDone);
    }

    private void OnAuthDone(bool ok)
    {
        if (!ok)
        {
            SetStatus($"Failed: {Manager.LastMessage} (code={Manager.LastCode})", false);
            return;
        }

        SetStatus(
            $"Welcome, {Manager.Username}\nSubscription: {Manager.Subscription} · expiry: {Manager.Expiry}",
            true);
        LoadNextScene();
    }

    private void LoadNextScene()
    {
        if (!string.IsNullOrEmpty(NextSceneName))
            SceneManager.LoadScene(NextSceneName);
        // else: stay on the login scene — replace with your own gating code.
    }

    private void SetStatus(string msg, bool ok)
    {
        if (StatusText != null)
        {
            StatusText.text = msg;
            StatusText.color = ok ? new Color(0.18f, 0.63f, 0.26f) : new Color(0.85f, 0.15f, 0.15f);
        }
    }
}
