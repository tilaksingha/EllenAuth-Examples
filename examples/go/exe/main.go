// EllenAuth — Go EXE example: full console project.
//
// A complete, runnable CLI app: init -> login / register / license -> user
// panel -> session check -> variables -> upgrade -> log -> logout.
// The SDK is vendored in ./ellenauth (a copy of ../../../sdk/go, referenced
// via the replace directive in go.mod) so the project builds standalone:
//
//	go run .                (interactive menu)
//	go run . login <user> <pass>
//	go run . register <user> <pass> <license-key>
//	go run . license <license-key>
//
// On failure the real server reason is printed (err + response code).
package main

import (
	"bufio"
	"fmt"
	"os"
	"strings"

	ellenauth "ellen-auth-sdk"
)

// ---- CONFIG: replace with your app's values from the dashboard --------------
const (
	appName = "MyApp"
	ownerID = "your_ownerid_here"
	secret  = "paste_secret_here"
	version = "1.0"
	apiURL  = "https://auth.ellencloud.app"
)

// ------------------------------------------------------------------------------

var reader = bufio.NewReader(os.Stdin)
var auth *ellenauth.Client
var hwid string
var lastInfo map[string]any

func prompt(label string) string {
	fmt.Print(label)
	line, _ := reader.ReadString('\n')
	return strings.TrimSpace(line)
}

func report(action string, resp map[string]any, err error) {
	if err != nil {
		msg, _ := resp["message"].(string)
		code, _ := resp["code"].(string)
		if msg == "" {
			msg = err.Error()
		}
		fmt.Printf("%s failed: %s (code=%s)\n", action, msg, code)
		return
	}
	msg, _ := resp["message"].(string)
	fmt.Printf("%s OK: %s\n", action, msg)
}

func remember(resp map[string]any) {
	if resp == nil {
		return
	}
	if info, ok := resp["info"].(map[string]any); ok {
		lastInfo = info
	}
}

func showPanel() {
	str := func(k string) string {
		if v, ok := lastInfo[k].(string); ok {
			return v
		}
		return "-"
	}
	exp := str("user_expires_at")
	if exp == "-" {
		exp = str("expires_at")
	}
	fmt.Println("\n--- User panel ------------------------------------------------")
	fmt.Printf("Username     : %s\n", firstNonDash(str("username"), "(license session)"))
	fmt.Printf("Subscription : %s\n", str("subscription"))
	fmt.Printf("Level        : %v\n", valueOr(lastInfo["level"], "-"))
	fmt.Printf("Status       : %s\n", firstNonDash(str("status"), "active"))
	fmt.Printf("Expiry       : %s\n", firstNonDash(exp, "lifetime (no expiry)"))
	fmt.Printf("HWID         : %s\n", hwid)
	fmt.Println("----------------------------------------------------------------\n")
}

func firstNonDash(v, fallback string) string {
	if v == "-" || v == "" {
		return fallback
	}
	return v
}

func valueOr(v any, fallback string) any {
	if v == nil {
		return fallback
	}
	return v
}

func main() {
	auth = ellenauth.New(appName, ownerID, secret, version, apiURL)
	hwid = auth.HWID()

	if err := auth.Init(); err != nil {
		fmt.Println("Init failed:", err)
		fmt.Println("Check the CONFIG values at the top of main.go, then re-run.")
		return
	}
	fmt.Println("Init OK")

	args := os.Args[1:]
	if len(args) >= 1 {
		switch args[0] {
		case "login":
			if len(args) < 3 {
				fmt.Println("usage: login <username> <password>")
				return
			}
			resp, err := auth.Login(args[1], args[2], hwid)
			remember(resp)
			report("Login", resp, err)
			if err == nil {
				showPanel()
			}
		case "register":
			if len(args) < 4 {
				fmt.Println("usage: register <username> <password> <license-key>")
				return
			}
			resp, err := auth.Register(args[1], args[2], args[3], "", hwid)
			remember(resp)
			report("Register", resp, err)
			if err == nil {
				showPanel()
			}
		case "license":
			if len(args) < 2 {
				fmt.Println("usage: license <license-key>")
				return
			}
			resp, err := auth.License(args[1], hwid)
			remember(resp)
			report("License", resp, err)
			if err == nil {
				showPanel()
			}
		default:
			fmt.Println("unknown command:", args[0])
		}
		return
	}

	loggedIn := false
	for {
		who := "not logged in"
		if loggedIn {
			who = "logged in"
		}
		fmt.Printf("(%s) [1] Login [2] Register [3] License only [4] Check session [5] My info " +
			"[6] Variables [7] Upgrade [8] Log event [9] Forgot [10] App info [11] Logout [0] Exit\n", who)
		switch prompt("Choice: ") {
		case "1":
			resp, err := auth.Login(prompt("Username: "), prompt("Password: "), hwid)
			remember(resp)
			report("Login", resp, err)
			if err == nil {
				loggedIn = true
				showPanel()
			}
		case "2":
			resp, err := auth.Register(prompt("Username: "), prompt("Password: "), prompt("License key: "), "", hwid)
			remember(resp)
			report("Register", resp, err)
			if err == nil {
				loggedIn = true
				showPanel()
			}
		case "3":
			resp, err := auth.License(prompt("License key: "), hwid)
			remember(resp)
			report("License", resp, err)
			if err == nil {
				loggedIn = true
				showPanel()
			}
		case "4":
			if err := auth.Check(); err != nil {
				loggedIn = false
				fmt.Println("Session invalid:", err, "\n")
			} else {
				fmt.Println("Session valid (check OK).\n")
			}
		case "5":
			if loggedIn {
				showPanel()
			} else {
				fmt.Println("(log in first — user info arrives with the login response)\n")
			}
		case "6":
			if !loggedIn {
				fmt.Println("(not logged in)\n")
				continue
			}
			name := prompt("Variable name [settings]: ")
			if name == "" {
				name = "settings"
			}
			if prompt("Set [2] or Get [1]? ") == "2" {
				if err := auth.SetVar(name, prompt("Value: ")); err != nil {
					fmt.Println("setvar failed:", err, "\n")
				} else {
					fmt.Printf("setvar %s OK\n\n", name)
				}
			} else if v, err := auth.GetVar(name); err != nil {
				fmt.Println("getvar failed:", err, "\n")
			} else {
				fmt.Printf("%s = %s\n\n", name, v)
			}
		case "7":
			if err := auth.Upgrade(prompt("Username: "), prompt("New license key: ")); err != nil {
				fmt.Println("Upgrade failed:", err, "\n")
			} else {
				fmt.Println("Upgrade OK (log in again to refresh your panel)\n")
			}
		case "8":
			if !loggedIn {
				fmt.Println("(not logged in)\n")
				continue
			}
			msg := prompt("Log message: ")
			if msg == "" {
				msg = "Hello from the Go example"
			}
			if err := auth.Log(msg, ""); err != nil {
				fmt.Println("Log failed:", err, "\n")
			} else {
				fmt.Println("Log OK\n")
			}
		case "9":
			if err := auth.Forgot(prompt("Username: "), prompt("Email: ")); err != nil {
				fmt.Println("Forgot failed:", err, "\n")
			} else {
				fmt.Println("Forgot OK (check your inbox)\n")
			}
		case "10":
			stats, err := auth.FetchStats()
			if err != nil {
				fmt.Println("fetchStats failed:", err, "\n")
			} else {
				fmt.Printf("App info (fetchStats): %+v\n\n", stats)
			}
		case "11":
			if err := auth.Logout(); err != nil {
				fmt.Println("Logout failed:", err, "\n")
			} else {
				loggedIn = false
				lastInfo = nil
				fmt.Println("Logout OK\n")
			}
		case "0":
			return
		case "":
		default:
			fmt.Println("Unknown choice.\n")
		}
	}
}
