plugins {
    id("com.android.application")
}

android {
    namespace = "com.ellenauth.apktest"
    compileSdk = 34

    defaultConfig {
        applicationId = "com.ellenauth.apktest"
        minSdk = 26
        targetSdk = 34
        versionCode = 1
        versionName = "1.0"
    }

    buildTypes {
        release {
            isMinifyEnabled = false
            proguardFiles(
                getDefaultProguardFile("proguard-android-optimize.txt"),
                "proguard-rules.pro"
            )
        }
    }
    compileOptions {
        sourceCompatibility = JavaVersion.VERSION_17
        targetCompatibility = JavaVersion.VERSION_17
    }
}

dependencies {
    // Only dependency: Gson (used by the unified EllenAuth Java SDK). No AndroidX needed.
    implementation("com.google.code.gson:gson:2.10.1")
}
