# Kursor

[Português](../README.md) · [Windows download](https://github.com/pMedeirosA/Kursor/releases/tag/v0.4.0) · [Report an issue](https://github.com/pMedeirosA/Kursor/issues)

Create and animate pixel art cursors locally. Start with a blank 24 × 24 grid or customize one of six built-in themes. Kursor saves your work on your computer and requires no account.

![Kursor Studio showing a pixel art animation and its twelve frames](studio-escuro.png)

## Try the 0.4.0 alpha

**Windows x64** — Extract the entire Windows ZIP and run **App/Kursor.exe**. Keep the DLLs alongside it. This unsigned development build requires .NET Framework 4.8 and Microsoft Edge WebView2 Runtime. To build it yourself, run `./Fonte/build.ps1` from the project root in PowerShell.

**Linux GNOME** — Experimental. With Python 3, GTK 3, PyGObject and WebKit2GTK 4.1 installed, run `python3 Fonte/kursor_linux.py`. Xcursor file generation has been tested. Applying a theme in a live GNOME session still needs verification.

## Create a theme

1. Switch the interface to English under **Configurações → Idioma**.
2. Choose **Studio → New theme**. Draw a pointer, then use the crosshair to mark its hotspot.
3. Pick any of the 17 roles. Busy and Working each have 12 frames and independent playback speeds.
4. Select **Preview cursor**, choose a size from 12 to 64 px, then select **Apply**. Blank secondary roles use the base theme.

Use **Settings → Previous theme** to undo the last change. **Before Kursor** restores the scheme used before the first application. Keep the original cursor files in place.

Kursor code is available under the [GNU GPL v3](../LICENSE). Microsoft WebView2 components retain their [own license](WebView2-LICENSE.txt).
