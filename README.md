# DirDiff

A command-line tool that compares two folders and shows which files were removed, added, or modified.
Files are compared recursively by their relative paths, and their contents are checked by size and SHA-256 hash.

## Requirements

- Windows x64
- [.NET 11 SDK](https://dotnet.microsoft.com/download) to build and install
- For Native AOT publishing: the [Native AOT prerequisites](https://learn.microsoft.com/dotnet/core/deploying/native-aot/#prerequisites)

## Installation

Build the package and install it as a global .NET tool from the repository root:

```powershell
dotnet pack -c Release
dotnet tool install --global DirDiff --add-source .\bin\Release
```

To uninstall:

```powershell
dotnet tool uninstall --global DirDiff
```

## Usage

```powershell
dirdiff <first-folder> <second-folder>
```

Both absolute and relative paths are supported.

To run without installing:

```powershell
dotnet run -- <first-folder> <second-folder>
```

### Example

```powershell
dirdiff .\release-v1 .\release-v2
```

```text
[-] docs\old-notes.txt
[+] plugins\export.dll
[M] app.config
```

| Marker | Color  | Meaning                                       |
|--------|--------|-----------------------------------------------|
| `[-]`  | Red    | The file exists only in the first folder      |
| `[+]`  | Green  | The file exists only in the second folder     |
| `[M]`  | Yellow | The file exists in both, but contents differ  |

Results are grouped in the order above and sorted by path within each group.
If there are no differences, nothing is printed.

## Notes

- On Windows, file paths are matched case-insensitively.
- Only files are compared, so empty folders are ignored.
- A renamed or moved file is reported as one removed and one added file.
- Both folders must exist and all their files must be readable, otherwise the tool fails with an error.
- The exit code does not indicate whether differences were found.

## License

[MIT](LICENSE) © 2026 sabaka-chabaka

---

<p align="center">
  Part of <a href="https://github.com/sabaka-chabaka"><b>sabaka-chabaka's community</b></a> 🐾
</p>