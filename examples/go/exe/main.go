// EllenAuth — Go EXE example (command-line app)
// Replace the credentials below with your app's from the EllenAuth dashboard.
// Build & run:
//   go run .                 (interactive menu)
//   go run . login <user> <pass>
//   go run . register <user> <pass> <license-key>
//   go run . license <license-key>
// On failure the real server reason is printed (err + response code).
package main

import (
	"bufio"
	"fmt"
	"os"
	"strings"

	ellenauth "ellen-auth-sdk"
)

const (
	appName  = "MyApp"
	ownerID  = "your_ownerid_here"
	secret   = "paste_secret_here"
	version  = "1.0"
	apiURL   = "https://auth.ellencloud.app"
)

var reader = bufio.NewReader(os.Stdin)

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

func main() {
	auth := ellenauth.New(appName, ownerID, secret, version, apiURL)
	if err := auth.Init(); err != nil {
		fmt.Println("Init failed:", err)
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
			resp, err := auth.Login(args[1], args[2])
			report("Login", resp, err)
		case "register":
			if len(args) < 4 {
				fmt.Println("usage: register <username> <password> <license-key>")
				return
			}
			resp, err := auth.Register(args[1], args[2], args[3])
			report("Register", resp, err)
		case "license":
			if len(args) < 2 {
				fmt.Println("usage: license <license-key>")
				return
			}
			resp, err := auth.License(args[1])
			report("License", resp, err)
		default:
			fmt.Println("unknown command:", args[0])
		}
		return
	}

	fmt.Print("Login [1], Register [2], License only [3]? ")
	switch strings.TrimSpace(prompt("")) {
	case "2":
		user := prompt("Username: ")
		pass := prompt("Password: ")
		key := prompt("License key: ")
		resp, err := auth.Register(user, pass, key)
		report("Register", resp, err)
	case "3":
		key := prompt("License key: ")
		resp, err := auth.License(key)
		report("License", resp, err)
	default:
		user := prompt("Username: ")
		pass := prompt("Password: ")
		resp, err := auth.Login(user, pass)
		report("Login", resp, err)
	}
}
