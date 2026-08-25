# Third-Party Notices

Focus Viewer includes third-party components. Those components remain under
their own licences, which are not affected by the End User License Agreement in
`LICENSE`.

The components are declared in `packages.config` and resolved from nuget.org at
build time:

| Package | Purpose |
|---|---|
| CefSharp.Common, CefSharp.WinForms | Chromium-based browser control |
| cef.redist.x64, chromiumembeddedframework.runtime.win-x64 / win-x86 | Chromium Embedded Framework runtime |
| System.Speech | text-to-speech |
| VersOne.Epub | EPUB reading |
| HtmlAgilityPack | HTML parsing |
| IvanAkcheurov.NTextCat.Lib | language detection |
| DeviceId | device identification |
| FMUtils.KeyboardHook | global keyboard hook |
| BCrypt, BlowFish | hashing and encryption helpers |
| WMPLib | media playback interop |

Each package carries its own licence, available from its entry on nuget.org and
in the local package folder after restore. The Chromium Embedded Framework in
particular is covered by the BSD 3-Clause licence plus the licences of the
Chromium project it embeds.

`Microsoft.Speech.dll` is redistributed under the terms of the Microsoft Speech
Platform Runtime licence.
