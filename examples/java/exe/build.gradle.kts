plugins {
    java
    application
}

group = "com.ellenauth.example"
version = "1.0.0"

// Open this folder in IntelliJ IDEA / Android Studio and it imports as a
// ready-to-run project (main class: Main). Command line: `gradle run`.

repositories {
    mavenCentral()
}

dependencies {
    // The SDK's only dependency (also bundled by the APK example's Gradle build).
    implementation("com.google.code.gson:gson:2.10.1")
}

java {
    toolchain {
        languageVersion.set(JavaLanguageVersion.of(17))
    }
}

application {
    mainClass.set("Main")
}
