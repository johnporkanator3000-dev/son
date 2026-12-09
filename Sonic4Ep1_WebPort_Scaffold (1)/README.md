# Sonic 4 Ep.1 -> WebAssembly, "bring your own files" version (UNTESTED)

Built from Sonic4Ep1-WP7-Decompilation (C#/XNA). Route: C# -> .NET Blazor WebAssembly + KNI (XNA on WebGL).
No game files are in the repo or the website. The page asks you to pick your own package; it is unpacked in browser memory.

## What the scaffold adds on top of the decompilation
- `GlobalUsings.cs`   redirects `TitleContainer` and `Thread` (used all over the game code) to shims, so the shared code is unmodified.
- `WebFileStore.cs`, `WebTitleContainer.cs`   in-memory file system for the Content/ folder (AMB archives, PNG, WAV...).
- `WebContentManager.cs`, `WebSonic.cs`   serve the .xnb assets (fonts, music stubs) from that store.
- `WebThread.cs`   single-threaded stand-in: boss-data loading and saving just run synchronously.
- `App.razor`   file picker (.xap or Content zip), unpacks with System.IO.Compression, then starts the game loop.
- `wwwroot/renderJS.js`   requestAnimationFrame -> `TickDotNet()` -> `Game.Tick()`.

## Build with GitHub (public repo is fine: no game files inside)
1. New GitHub repo. Put the decompilation's contents at the repo root (Sonic4Episode1.Shared, Stubs, ...). Use GitHub Desktop or git; the web uploader caps at ~100 files.
2. Copy `Sonic4Episode1.Web/` and `.github/` from this zip to the repo root.
3. Settings -> Pages -> Source: "GitHub Actions".
4. Actions tab -> "Build web port" -> Run workflow. Paste any red errors to Claude.
5. Open the site, choose `Sonic4Ep1_Content_ready.zip` (has .ogg music) or your `dump.xap` (no music: browsers can't play WMA).

## Things I could not verify (expect to adjust)
- Exact KNI Blazor glue: package version, extra <script> tags in index.html, and `Game.Tick()` / `ContentManager.OpenStream` signatures.
  If the build complains, compare with the official "KNI Blazor GL" project template.
- Music: `Content.Load<Song>` may not work in KNI Blazor; the game may crash at the title screen. Fix is to stub or replace music playback.
- The game's own known bugs (Casino Street Act 3, Lost Labyrinth Act 2 not completable).
- Memory: the package (~110 MB) is held in RAM, twice briefly while unpacking. Desktop browsers only.
- Keyboard works only if the game's built-in keyboard handling works under KNI; menus are touch/mouse.
