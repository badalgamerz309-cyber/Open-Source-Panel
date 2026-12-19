# NFC Edge Panel

[![License](https://img.shields.io/badge/license-MIT-blue.svg)](LICENSE)
[![Version](https://img.shields.io/badge/version-1.0.0-brightgreen.svg)](https://github.com/yourusername/nfc-edge-panel/releases)
[![Platform](https://img.shields.io/badge/platform-Android%2011%2B-blue)](https://developer.android.com)
[![Status](https://img.shields.io/badge/status-active-success)](https://github.com/yourusername/nfc-edge-panel)

> A modern NFC-powered edge panel for Android — quick access to cards, tags, and automations from the edge of your screen.

---

## 📖 Table of Contents

- [About](#-about)
- [Features](#-features)
- [Screenshots](#-screenshots)
- [Tech Stack](#-tech-stack)
- [Architecture](#-architecture)
- [Prerequisites](#-prerequisites)
- [Installation](#-installation)
- [Configuration](#-configuration)
- [Usage](#-usage)
- [API Reference](#-api-reference)
- [Building from Source](#-building-from-source)
- [Contributing](#-contributing)
- [License](#-license)
- [Acknowledgements](#-acknowledgements)

---

## 🎯 About

**NFC Edge Panel** is an Android application that provides a floating edge panel for quick NFC operations. Swipe from the edge of your screen to:

- Read NFC tags
- Write NFC tags
- Launch NFC-based automations
- Manage saved NFC profiles

The app is designed to be lightweight, privacy-focused, and fully offline — no cloud, no tracking, no accounts.

---

## ✨ Features

| Feature | Status | Description |
|---------|--------|-------------|
| **Edge Panel** | ✅ | Swipe from screen edge to open |
| **NFC Read** | ✅ | Scan and display tag data |
| **NFC Write** | ✅ | Write NDEF records to tags |
| **Tag Profiles** | ✅ | Save and reuse tag configurations |
| **Automations** | ✅ | Trigger actions on tag scan |
| **Dark Mode** | ✅ | System / Light / Dark themes |
| **Offline First** | ✅ | No network required |
| **Backup / Restore** | ✅ | Export and import profiles as JSON |

---

## 📸 Screenshots

| Edge Panel | NFC Read | Tag Profiles |
|------------|----------|--------------|
| ![Edge Panel](docs/screenshots/edge-panel.png) | ![Read](docs/screenshots/nfc-read.png) | ![Profiles](docs/screenshots/profiles.png) |

---

## 🛠 Tech Stack

| Layer | Technology |
|-------|------------|
| **Language** | Kotlin |
| **UI** | Jetpack Compose |
| **NFC** | Android NFC API (`NfcAdapter`, `Ndef`) |
| **Storage** | Room (SQLite) |
| **Architecture** | MVVM + Coroutines + Flow |
| **Min SDK** | Android 11 (API 30) |
| **Target SDK** | Android 15 (API 35) |

---

## 🏗 Architecture
