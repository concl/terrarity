# terrarity

A Terraria mod built with tModLoader.

## Development setup

1. Install tModLoader through Steam and the .NET 8 SDK for the current mod target.
2. From the repository root, copy the local configuration template:

   ```powershell
   Copy-Item tModLoader.local.props.example tModLoader.local.props
   ```

3. Edit `TModLoaderPath` in `tModLoader.local.props` to point to your tModLoader
   installation folder (the folder containing `tMLMod.targets`). You can locate it
   through Steam's **Manage > Browse local files** for tModLoader.
4. Open `TerrarityMod/TerrarityMod.csproj` in your C# editor and build from the
   repository root:

   ```powershell
   dotnet build ./TerrarityMod/TerrarityMod.csproj
   ```

5. Launch tModLoader, enable/reload the mod, and playtest. After the first successful
   external build, the project can appear in **Workshop > Develop Mods** for
   subsequent **Build + Reload** runs.

Commit the shared `.csproj` and `.props.example` template. Each developer's
`tModLoader.local.props` is ignored by Git so installation paths stay local.
Source, localization, and assets belong in `TerrarityMod/`; build output is ignored.
