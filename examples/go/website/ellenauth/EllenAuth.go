// Package ellenauth is the EllenAuth Go SDK (stdlib only).
//
//	auth := ellenauth.New("myapp", "OWNER_ID", "APP_SECRET", "1.0", "https://auth.ellencloud.app")
//	_ = auth.Init()
//	_, _ = auth.License("ELLEN-XXXX-XXXX-XXXX-XXXX")
//	_, _ = auth.Login("username", "password")
package ellenauth

import (
	"bytes"
	"crypto/sha256"
	"encoding/hex"
	"encoding/json"
	"fmt"
	"net/http"
	"os"
	"strings"
	"time"
)

type Client struct {
	Name         string
	OwnerID      string
	Secret       string
	Version      string
	APIBase      string
	SessionToken string
	SessionID    string
	Initialized  bool
	HTTP         *http.Client
	HWIDValue    string
}

func New(name, ownerid, secret, version, apiBase string) *Client {
	if version == "" {
		version = "1.0"
	}
	if apiBase == "" {
		apiBase = "https://auth.ellencloud.app"
	}
	hostname, _ := os.Hostname()
	sum := sha256.Sum256([]byte(hostname + "-go-client"))
	return &Client{
		Name: name, OwnerID: ownerid, Secret: secret, Version: version,
		APIBase:   strings.TrimRight(apiBase, "/"),
		HTTP:      &http.Client{Timeout: 15 * time.Second},
		HWIDValue: hex.EncodeToString(sum[:16]),
	}
}

func (c *Client) HWID() string { return c.HWIDValue }

func (c *Client) post(action string, payload map[string]any) (map[string]any, error) {
	if payload == nil {
		payload = map[string]any{}
	}
	if _, ok := payload["ownerid"]; !ok {
		payload["ownerid"] = c.OwnerID
	}
	body, _ := json.Marshal(payload)
	req, err := http.NewRequest(http.MethodPost, c.APIBase+"/api/v1/"+c.Name+"/"+action, bytes.NewReader(body))
	if err != nil {
		return nil, err
	}
	req.Header.Set("Content-Type", "application/json")
	req.Header.Set("X-App-Secret", c.Secret)
	req.Header.Set("X-Owner-Id", c.OwnerID)
	resp, err := c.HTTP.Do(req)
	if err != nil {
		return nil, err
	}
	defer resp.Body.Close()
	var out map[string]any
	if err := json.NewDecoder(resp.Body).Decode(&out); err != nil {
		return nil, fmt.Errorf("bad response (%d)", resp.StatusCode)
	}
	if ok, _ := out["success"].(bool); !ok {
		msg, _ := out["message"].(string)
		if msg == "" {
			msg, _ = out["detail"].(string)
		}
		return out, fmt.Errorf("%s", msg)
	}
	return out, nil
}

func (c *Client) Init() error {
	d, err := c.post("init", map[string]any{"version": c.Version})
	if err != nil {
		return err
	}
	c.Initialized = true
	if s, ok := d["sessionid"].(string); ok {
		c.SessionID = s
	}
	return nil
}

func (c *Client) License(key string, hwid ...string) (map[string]any, error) {
	h := c.HWIDValue
	if len(hwid) > 0 && hwid[0] != "" {
		h = hwid[0]
	}
	d, err := c.post("license", map[string]any{"key": key, "hwid": h, "version": c.Version})
	if err == nil {
		if s, ok := d["session_token"].(string); ok {
			c.SessionToken = s
		}
	}
	return d, err
}

func (c *Client) Register(username, password, key string, emailAndHwid ...string) (map[string]any, error) {
	email, h := "", c.HWIDValue
	if len(emailAndHwid) > 0 {
		email = emailAndHwid[0]
	}
	if len(emailAndHwid) > 1 && emailAndHwid[1] != "" {
		h = emailAndHwid[1]
	}
	d, err := c.post("register", map[string]any{"username": username, "pass": password, "key": key, "email": email, "hwid": h})
	if err == nil {
		if s, ok := d["session_token"].(string); ok {
			c.SessionToken = s
		}
	}
	return d, err
}

func (c *Client) Login(username, password string, hwidAndCode ...string) (map[string]any, error) {
	h, code := c.HWIDValue, ""
	if len(hwidAndCode) > 0 && hwidAndCode[0] != "" {
		h = hwidAndCode[0]
	}
	if len(hwidAndCode) > 1 {
		code = hwidAndCode[1]
	}
	d, err := c.post("login", map[string]any{"username": username, "pass": password, "hwid": h, "code": code})
	if err == nil {
		if s, ok := d["session_token"].(string); ok {
			c.SessionToken = s
		}
	}
	return d, err
}

func (c *Client) Check() error {
	_, err := c.post("check", map[string]any{"session_token": c.SessionToken})
	return err
}

func (c *Client) Logout() error {
	_, err := c.post("logout", map[string]any{"session_token": c.SessionToken})
	c.SessionToken = ""
	return err
}

func (c *Client) Var(varID string) (string, error) {
	d, err := c.post("var", map[string]any{"var_id": varID, "session_token": c.SessionToken})
	if err != nil {
		return "", err
	}
	if data, ok := d["data"].(map[string]any); ok {
		if v, ok := data["value"].(string); ok {
			return v, nil
		}
	}
	return "", nil
}

func (c *Client) SetVar(name, data string) error {
	_, err := c.post("setvar", map[string]any{"var": name, "data": data, "session_token": c.SessionToken})
	return err
}

func (c *Client) GetVar(name string) (string, error) {
	d, err := c.post("getvar", map[string]any{"var": name, "session_token": c.SessionToken})
	if err != nil {
		return "", err
	}
	if v, ok := d["response"].(string); ok {
		return v, nil
	}
	v, _ := d["message"].(string)
	return v, nil
}

func (c *Client) FetchStats() (map[string]any, error) {
	d, err := c.post("fetchStats", map[string]any{"secret": c.Secret})
	if err != nil {
		return nil, err
	}
	if ai, ok := d["appinfo"].(map[string]any); ok {
		return ai, nil
	}
	return d, nil
}

func (c *Client) Upgrade(username, key string) error {
	_, err := c.post("upgrade", map[string]any{"username": username, "key": key})
	return err
}

func (c *Client) Log(message, pcuser string) error {
	_, err := c.post("log", map[string]any{"message": message, "pcuser": pcuser, "session_token": c.SessionToken})
	return err
}

func (c *Client) Download(fileID string) (map[string]any, error) {
	return c.post("file", map[string]any{"fileid": fileID, "session_token": c.SessionToken})
}

func (c *Client) ChatSend(message, channel string) error {
	if channel == "" {
		channel = "general"
	}
	_, err := c.post("chatsend", map[string]any{"message": message, "channel": channel, "session_token": c.SessionToken})
	return err
}

func (c *Client) ChatGet(channel string) ([]any, error) {
	if channel == "" {
		channel = "general"
	}
	d, err := c.post("chatget", map[string]any{"channel": channel, "session_token": c.SessionToken})
	if err != nil {
		return nil, err
	}
	msgs, _ := d["messages"].([]any)
	return msgs, nil
}

func (c *Client) Forgot(username, email string) error {
	_, err := c.post("forgot", map[string]any{"username": username, "email": email})
	return err
}

func (c *Client) ChangeUsername(newUsername string) error {
	_, err := c.post("changeusername", map[string]any{"session_token": c.SessionToken, "newUsername": newUsername})
	return err
}

