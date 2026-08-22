
# PassForge — Password & PIN Generator

<img width="798" height="478" alt="preview" src="https://github.com/user-attachments/assets/f9e202e5-db43-4e60-ac73-ffa150405b37" />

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


---

<a name="-polski"></a>
## 🇵🇱 Polski

### 📌 O projekcie
**PassForge** to aplikacja okienkowa napisana w **C# (Windows Forms / .NET)**, przeznaczona do generowania silnych, w pełni dostosowanych i bezpiecznych haseł oraz kodów PIN.

### 🔒 Funkcje techniczne i bezpieczeństwo
* **Kryptograficzny generator (CSPRNG):** Wykorzystuje klasę `RNGCryptoServiceProvider` do pobierania entropii bezpośrednio z systemu operacyjnego.
* **Bezstronne mapowanie indeksów:** Konwertuje surowe bajty za pomocą `BitConverter.ToUInt32` i mapuje je operatorem modulo (`%`) na dynamicznej puli znaków.
* **Architektura obiektowa (OOP):** Rygorystyczny podział na interfejs użytkownika (`Form1.cs`) oraz klasę logiki biznesowej (`PasswordGenerator.cs`).
* **Pełna personalizacja parametrów:**
  * Kontrola długości w czasie rzeczywistym za pomocą `TrackBar` z dynamiczną aktualizacją etykiety.
  * Niezależne przełączniki wyboru (`CheckBox`):
    * Małe litery (`a-z`)
    * Wielkie litery (`A-Z`)
    * Cyfry (`0-9`)
    * Znaki specjalne (`!@#$%`)
* **Integracja ze schowkiem:** Szybkie kopiowanie do schowka systemowego za pomocą `Clipboard.SetText`.
* **Nowoczesny interfejs Dark Mode:** Dedykowane stylizowanie kontrolek przy użyciu `FlatStyle.Flat`.

### 🛠️ Technologie
* **Język:** C#
* **Platforma:** .NET Framework / Windows Forms (WinForms)
* **Środowisko:** Visual Studio

### 🚀 Jak uruchomić
1. Sklonuj repozytorium:
   ```bash
   git clone [https://github.com/Optiblur/pass-forge.git](https://github.com/Optiblur/pass-forge.git)
