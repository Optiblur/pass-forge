# PassForge — Password & PIN Generator

> 🇬🇧 **[English](#-english)** | 🇵🇱 **[Polski](#-polski)**

---

<a name="-english"></a>
## 🇬🇧 English

### 📌 Overview
**PassForge** is a desktop application written in **C# (Windows Forms / .NET)** designed to generate strong, customizable, and cryptographically secure passwords and PINs.

### 🔒 Technical Features & Security
* **Cryptographically Secure PRNG (CSPRNG):** Utilizes `RNGCryptoServiceProvider` to fetch entropy directly from the operating system.
* **Unbiased Index Mapping:** Converts raw byte buffers using `BitConverter.ToUInt32` and maps them via modulo operator (`%`) over the dynamic character pool.
* **Object-Oriented Architecture (OOP):** Strict separation of concerns between user interface (`Form1.cs`) and business logic (`PasswordGenerator.cs`).
* **Full Parameter Customization:**
  * Real-time password length control via `TrackBar` with dynamic label updates.
  * Independent selection toggles (`CheckBox`):
    * Lowercase letters (`a-z`)
    * Uppercase letters (`A-Z`)
    * Digits (`0-9`)
    * Special characters (`!@#$%`)
* **Clipboard Integration:** Fast copying to system clipboard via `Clipboard.SetText`.
* **Modern Dark Mode UI:** Custom styling using `FlatStyle.Flat` for a clean desktop interface.

### 🛠️ Tech Stack
* **Language:** C#
* **Framework:** .NET Framework / Windows Forms (WinForms)
* **IDE:** Visual Studio

### 🚀 Getting Started
1. Clone the repository:
   ```bash
   git clone [https://github.com/Optiblur/pass-forge.git](https://github.com/Optiblur/pass-forge.git)
