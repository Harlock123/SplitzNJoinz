# Splitz_n_Joinz

A small cross-platform desktop tool (Avalonia, .NET 10) that splits a file into numbered chunks
of a chosen maximum size, and joins the chunks back into the original.

## Splitz

1. **Browse…** for the file to split.
2. Set the **maximum chunk size** (bytes, KB, MB or GB; 1 KB = 1024 bytes).
3. The chunks go beside the file unless you choose another folder.
4. **Split.** `movie.mkv` becomes `movie.mkv.001`, `movie.mkv.002`, … (four or more digits past 999 chunks).

The source file is never changed. A split stops at 10,000 chunks, and won't mix with chunks of the same
file already in the folder unless you tick *Replace chunks* (which removes all of the old ones first).
Cancelling or a failure removes the chunks written so far.

## Joinz

1. **Browse…** for any one of the chunks; the others are found beside it, and any missing numbers are listed.
2. The joined file goes beside the chunks under its original name, unless you choose another.
3. **Join.** The file is built under a temporary name and only moved into place when complete,
   and an existing file is only replaced if you tick *Overwrite*.

## Build and run

```sh
dotnet run --project src/SplitzNJoinz
dotnet test
```

Publish a self-contained build for any desktop platform:

```sh
dotnet publish src/SplitzNJoinz -c Release -r linux-x64 --self-contained \
  -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:IncludeAllContentForSelfExtract=true
```

(Or `win-x64`, `win-arm64`, `osx-arm64`, `osx-x64`, `linux-arm64` and the rest; CI makes the macOS `.app`
bundle on a Mac.)

## Downloads

Every push to `main` refreshes the **Latest build (main)** pre-release on the Releases page, and tagging `v*`
(e.g. `v1.1.0`) makes a proper release. Each download is one self-contained program (no .NET to install), with
the app's icon:

- **Windows** (`win-x64`, `win-arm64`, `win-x86`): unzip and run `Splitz_n_Joinz.exe`.
- **macOS** (`osx-arm64` for Apple silicon, `osx-x64` for Intel): untar and open `Splitz_n_Joinz.app`. It isn't
  signed with an Apple developer ID, so the first time macOS won't open it: choose **Done**, then go to
  **System Settings › Privacy & Security**, scroll down to the note about Splitz_n_Joinz and click
  **Open Anyway**. If macOS says instead that the app "is damaged and can't be opened", it isn't: in Terminal,
  in the folder the app is in, run this once and open it again:
  ```sh
  xattr -dr com.apple.quarantine Splitz_n_Joinz.app
  ```
- **Linux** (`linux-x64`, `linux-arm64`, `linux-arm`; `linux-musl-*` for Alpine): untar and run
  `./Splitz_n_Joinz`. To put it in the app launcher with its icon, run `./Splitz_n_Joinz install-desktop` once
  (again after moving it; `uninstall-desktop` takes it out).

`Splitz_n_Joinz --version` prints the version and exits.

## Layout

| Project | |
|---|---|
| `src/SplitzNJoinz.Core` | Splitting, joining and chunk naming; no UI |
| `src/SplitzNJoinz` | The Avalonia app (`Splitz_n_Joinz` executable); its icon in `Assets/` |
| `packaging` | The macOS bundle's `Info.plist` and the release notes' install section |
| `tests/SplitzNJoinz.Tests` | Round trips and edge cases for the core |
| `tests/SplitzNJoinz.UiTests` | The window and view model, headless |

## License

MIT; see [LICENSE](LICENSE).
