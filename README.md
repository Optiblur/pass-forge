# PassForge — Password & PIN Generator

<img width="798" height="478" alt="preview" src="https://github.com/user-attachments/assets/f9e202e5-db43-4e60-ac73-ffa150405b37" />

> 🇬🇧 **[English](#-english)** | 🇵🇱 **[Polski](#-polski)**

---

<a name="-english"></a>
## 🇬🇧 English

### 📌 Overview
**PassForge** is a desktop application written in **C# (Windows Forms / .NET Framework)** designed to generate strong, customizable, and cryptographically secure passwords and PINs.

### 🔒 Technical Features & Security
* **Cryptographically Secure PRNG (CSPRNG):** Utilizes `RNGCryptoServiceProvider` to fetch entropy directly from the operating system.
* **Unbiased Index Mapping (Rejection Sampling):** Raw byte buffers are converted via `BitConverter.ToUInt32`, then mapped onto the character pool using rejection sampling — values that would introduce modulo bias are discarded and re-rolled, guaranteeing a truly uniform distribution across all allowed characters.
* **Input Validation:** `Length` enforces a strict 4–64 character range and `Generate()` requires at least one character type to be selected, both throwing descriptive exceptions (`ArgumentOutOfRangeException`, `InvalidOperationException`) instead of failing silently.
* **Unit Tested:** Core generation and validation logic is covered by an xUnit test suite (`PassForge.Tests`), run independently of the UI.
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
* **Framework:** .NET Framework 4.7.2 / Windows Forms (WinForms)
* **Testing:** xUnit
* **IDE:** Visual Studio

### 🚀 Getting Started
1. Clone the repository:
```bash
   git clone https://github.com/Optiblur/pass-forge.git
```

---

<a name="-polski"></a>
## 🇵🇱 Polski

### 📌 O projekcie
**PassForge** to aplikacja okienkowa napisana w **C# (Windows Forms / .NET Framework)**, przeznaczona do generowania silnych, w pełni dostosowanych i bezpiecznych haseł oraz kodów PIN.

### 🔒 Funkcje techniczne i bezpieczeństwo
* **Kryptograficzny generator (CSPRNG):** Wykorzystuje klasę `RNGCryptoServiceProvider` do pobierania entropii bezpośrednio z systemu operacyjnego.
* **Bezstronne mapowanie indeksów (rejection sampling):** Surowe bajty są konwertowane przez `BitConverter.ToUInt32`, a następnie mapowane na pulę znaków za pomocą rejection samplingu — wartości, które wprowadzałyby obciążenie modulo, są odrzucane i losowane ponownie, co gwarantuje w pełni równomierny rozkład wśród wszystkich dozwolonych znaków.
* **Walidacja danych wejściowych:** `Length` wymusza zakres 4–64 znaków, a `Generate()` wymaga zaznaczenia co najmniej jednego typu znaków — oba przypadki rzucają czytelne wyjątki (`ArgumentOutOfRangeException`, `InvalidOperationException`) zamiast zawodzić po cichu.
* **Pokryte testami jednostkowymi:** Kluczowa logika generowania i walidacji jest sprawdzana zestawem testów xUnit (`PassForge.Tests`), niezależnie od interfejsu.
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
* **Platforma:** .NET Framework 4.7.2 / Windows Forms (WinForms)
* **Testy:** xUnit
* **Środowisko:** Visual Studio

### 🚀 Jak uruchomić
1. Sklonuj repozytorium:
```bash
   git clone https://github.com/Optiblur/pass-forge.git
```
