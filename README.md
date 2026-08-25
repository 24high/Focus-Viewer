# Focus Viewer

A reading application built to hold your attention on the page. It opens web
pages and EPUB books in a Chromium view, and adds the things that help when
reading is hard work:

- **Sentence and paragraph highlighting** — the passage you are on is marked,
  so your eye does not lose its place.
- **Colour inversion** for lower contrast strain.
- **Text to voice** — read aloud through the built-in Windows speech engine or
  through an ElevenLabs voice, configured under *Elevenlabs.io Settings*.
- **Open File / Open Page** — local documents and the web in the same reader.

Windows only. WinForms on .NET Framework 4.7.2, using CefSharp.

> The product is called Focus Viewer, the window says *Focus Reader*, the
> solution file says *Focus Browser* and the executable is `Focus Reader.exe`.
> Worth settling on one name before this is sold.

## Building

The project pulls CefSharp and the Chromium Embedded Framework from NuGet;
Visual Studio restores them from `packages.config`. Expect several hundred
megabytes.

```bash
LicenseKit/tools/fetch-bouncycastle.sh packages
LicenseKit/tools/build-net-framework.sh "Focus Browser.csproj"
```

## Third-party components

See [THIRD-PARTY-NOTICES.md](THIRD-PARTY-NOTICES.md).

## Licensing

Focus Viewer has a **7-day free trial**. It starts on first run — no
registration, no account, no network connection needed. While it runs, the
remaining days appear in the window title. When the trial ends, the program
asks for a licence key and will not start without one.

- **Buy a licence:** <https://decipher2k.com/Tools/psychology/focus-viewer/>
- A key is issued to one email address and covers up to three machines.
  Activate with the same address you bought it with — the key on its own is not
  enough.
- After activation the program runs offline. It revalidates in the background
  and keeps working for weeks if the licence server cannot be reached, so a
  connection problem never locks you out.

The same operations are available from the command line:

```bash
Focus Reader.exe --activate <KEY> --email <ADDRESS>
Focus Reader.exe --license-status
Focus Reader.exe --deactivate          # release this machine's slot
```

On a machine with no internet access, add `--offline-challenge` to the activate
command and it prints a code instead of contacting the server. Send that code
to <info@bitgrund.de> and paste the response back with `--offline-activate
<RESPONSE>`. The same flow sits behind the "Offline activation" link in the
dialog.

The trial record is signed with an HMAC and kept in two places, so deleting the
configuration folder or winding the clock back does not grant a second trial.
To be plain about it: this deters casual reuse. It is not copy protection.

The code in `licensing` is vendored from LicenseKit — change it there and
re-vendor, not here.
