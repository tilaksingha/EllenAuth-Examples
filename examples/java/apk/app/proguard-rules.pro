# EllenAuth APK test — debug builds don't need obfuscation rules.
# Keep Gson model parsing safe if minification is ever enabled:
-keep class com.ellenauth.** { *; }
