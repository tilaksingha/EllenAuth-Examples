<script setup>
// EllenAuth — Vue 3 example component.
// The browser calls ONLY this app's /api/* endpoints (Vite-proxy to
// server/server.js in dev); the server holds the app secret and talks to
// EllenAuth with the SDK. On failure the exact server reason is shown.
import { ref } from "vue";

const mode = ref("login"); // login | register | license
const username = ref("");
const password = ref("");
const key = ref("");
const msg = ref("");
const msgOk = ref(false);
const user = ref(null);

const titles = { login: "Sign in", register: "Create account", license: "License only" };

async function submit(targetMode) {
  mode.value = targetMode;
  msg.value = "";
  try {
    const r = await fetch("/api/" + targetMode, {
      method: "POST",
      headers: { "Content-Type": "application/json" },
      body: JSON.stringify({ username: username.value, password: password.value, key: key.value }),
    });
    const d = await r.json();
    msg.value = d.message || (d.ok ? "OK" : "Authentication failed");
    msgOk.value = !!d.ok;
    user.value = d.ok ? d.user : null;
  } catch {
    msg.value = "Connection error — is `npm run server` running?";
    msgOk.value = false;
    user.value = null;
  }
}
</script>

<template>
  <div class="card">
    <h2>{{ titles[mode] }}</h2>
    <form @submit.prevent="submit(mode)">
      <input v-model="username" placeholder="Username" required />
      <input v-model="password" type="password" placeholder="Password" required />
      <input v-show="mode !== 'login'" v-model="key" placeholder="License key (register / license only)" />
      <button type="submit">{{ titles[mode] }}</button>
    </form>

    <div>
      <a href="#" @click.prevent="mode = 'login'">Sign in</a> ·
      <a href="#" @click.prevent="mode = 'register'">Register</a> ·
      <a href="#" @click.prevent="mode = 'license'">License only</a>
    </div>

    <div id="msg" :class="msgOk ? 'ok' : 'err'">{{ msg }}</div>

    <div v-if="user" class="panel">
      <b>Signed in</b>
      <div>User: {{ user.username || username }}</div>
      <div>
        Subscription: {{ user.subscription || "-" }} · level {{ user.level ?? "-" }} ·
        expiry: {{ user.user_expires_at || "lifetime" }}
      </div>
    </div>
  </div>
</template>
