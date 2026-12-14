# ClawPad – Touch Trackpad & Control Overlay for Meccha Chameleon
*by SprtnDio*

**ClawPad** is a lightweight, 100% offline Windows touch overlay designed for handheld PCs without a physical trackpad (built and tested on the **MSI Claw 8 AI+**, also compatible with ROG Ally, Legion Go, Surface, and other Windows 10/11 touchscreens).

It turns your entire touchscreen into a **relative trackpad** with custom gestures, a **360° Camera Orbit pad**, a **mini on-screen chat keyboard**, and quick-access shortcuts for **Meccha Chameleon**—without stealing game focus or breaking your **Steam Input Community Layout**.

---

## Features

- **No Focus Stealing:** Uses `WS_EX_NOACTIVATE` and automatic game-window focus tracking so Steam Input stays in your active Community Layout and the game never pauses on touch.
- **Fullscreen Relative Trackpad (`F8` or `PAD ON/OFF`):**
  - **1-Finger Slide:** Relative mouse movement with adjustable sensitivity (`0.20x – 2.00x`).
  - **Quick Tap:** Left-click.
  - **Tap-and-Drag:** *Tap → Lift → Quickly touch & hold/drag* holds the Left Mouse Button down for smooth, precise painting until you lift your finger.
  - **2-Finger Tap:** Right-click.
  - **2-Finger Pinch / Spread:** Smoothly adjusts **Brush Size** (holds Right-Click + horizontal drag).
- **Floating 360° Orbit Pad (`ORBIT`):**
  - Circular touch pad to rotate the camera smoothly around your character.
  - Switchable between **`MMB`** (holds Middle Mouse Button for Paint Mode orbit) and **`LOOK`** (free mouse look for Spectator / Free Cam).
  - Includes its own drop-out with **Orbit Sensitivity (`0.30x – 3.00x`)** and **Orbit Opacity (`25% – 100%`)** sliders, plus **`MOVE`** to drag anywhere on screen.
- **Edge-Dockable Compact Bar (`EDGE`):**
  - Snaps flush to **Top / Left / Bottom / Right** screen edges with uniform buttons, or drag freely via **`≡`**.
  - Quick controls: `PAD ON/OFF` (`F8`), `PAINT (F)`, `PICKER` (`Space`), `ORBIT`, `ZOOM +`, `ZOOM -`, `EDGE`.
- **Categorized Drop-Out Menu (`▼`):**
  - **Trackpad Sensitivity (`SENS`)** & **Global Opacity (`OPAC`)** sliders (`25% – 100%`).
  - **Always-visible Favorites:** `CLONE (Q)`, `CLR CLN (X)`, `LIKE (G)`, `USE (E)`.
  - **Tabs:**
    - `PAINT`: `POSE (R)`, `SHADOW (V)`, `NAMES (2)`, `X-RAY (3)`, `DETACH` (`Shift`), `ESC`
    - `ACTION`: `TAUNT (1)`, `CHAT (T)`, `MENU (Tab)`, `CROUCH` (`Ctrl`), `JUMP` (`Space`), `ESC`
    - `SPEC`: `FREE CAM (5)`, `CAM (4)`, `PREV (Q)`, `NEXT (E)`, `UP (Spc)`, `DOWN (Ctrl)`
- **Mini On-Screen Chat Keyboard:**
  - Tapping **`CHAT (T)`** opens the in-game chat and pops up a compact touch keyboard (`SHIFT`/`CAPS`, `SEND` = `Enter` + close, `ESC`, `HIDE`, draggable via `≡`).

---

## Requirements & Recommended Handheld Setup

1. **Windows 10 / 11 (64-bit)** – No extra SDKs, Python, or Visual Studio needed (uses the built-in Windows `.NET Framework 4.0` C# compiler).
2. **In Meccha Chameleon:** Set Display Mode to **Borderless Windowed** *(exclusive fullscreen hides Windows overlays)*.
3. **On Handhelds (MSI Claw / ROG Ally / Legion Go):** Set your device Control Mode manually to **Gamepad Mode** (do not leave it on *Auto*, otherwise touching an overlay may trigger Desktop Mode).
4. *(Optional)* If your Steam Input layout emulates Keyboard + Mouse and button prompts flicker in Paint Mode, set in-game Input mode to **Keyboard/Mouse**.

---

## Included Files

- `ClawPad.cs` – Full C# source code
- `MakeIcon.cs` – Generates `ClawPad.ico` during build
- `build.bat` – One-click compile script
- `logo.png` *(optional)* – Place your own PNG logo here before building to use a custom `.exe` icon (otherwise a default icon is generated automatically)

---

## How to Build & Run

1. Extract all files into a folder (e.g., `ClawPad`).
2. *(Optional)* Place a `logo.png` in the same folder if you want a custom icon.
3. Double-click **`build.bat`**.
   - It compiles `MakeIcon.cs`, creates `ClawPad.ico`, and compiles **`ClawPad.exe`** using Windows' built-in `csc.exe`.
4. Launch **Meccha Chameleon** (click once into the game window).
5. Run **`ClawPad.exe`**.
6. Press **`PAD ON`** (or **`F8`**, which you can also bind to a back paddle like `M1`/`M2`) to toggle the touchscreen trackpad on/off anytime!

---

## Privacy & Safety

- 100% open-source single-file C# application (`ClawPad.cs`).
- No internet access, no telemetry, no memory reading, and no DLL injection—uses only standard Windows `SendInput` and `WM_POINTER` APIs.

---

## License

MIT License – feel free to modify and share with credit.