# Unity CI setup

## Set up the Unity Personal license from a phone

Unity refused the manual `.alf` request for this account, so use the browser-based Linux desktop in GitHub Codespaces instead. The repository's Codespaces configuration installs Unity Hub and provides a private noVNC desktop; no emulator or local computer is needed.

1. In GitHub, open this repository, tap **Code → Codespaces → Create codespace on main**, choose the 2-core machine if prompted, and wait for setup to finish. GitHub Free currently includes 120 Codespaces hours and 15 GB-month of storage. Stop the codespace when finished to conserve the allowance.
2. Open the Codespaces **Ports** tab and tap the link for **Private cloud desktop** (port 6080). Connect to the desktop using the password `codespaces`.
3. In Unity Hub, sign in, open **Preferences → Licenses → Add**, and activate a free Personal license. This is online account activation, not an offline license request.
4. In the Codespaces terminal, run:

   ```sh
   python3 -m http.server 8080 --bind 0.0.0.0 --directory "$HOME/.local/share/unity3d/Unity"
   ```

   Open the private forwarded port **8080** from the **Ports** tab and download `Unity_lic.ulf` to your phone. The file stays in your private Codespace until downloaded; do not commit it.
5. In repository **Settings → Secrets and variables → Actions**, add:
   - `UNITY_LICENSE`: the complete contents of the `.ulf` file
   - `UNITY_EMAIL`: the email address for the Unity account
   - `UNITY_PASSWORD`: the password for the Unity account
6. Stop the Codespace to conserve your free compute hours. These secrets fix license activation only; the Actions pack build still has a separate missing build-method issue and cannot yet produce the pack.

The forwarded desktop and file-download ports are configured as private. Do not change their visibility to public or commit license files or credentials. For a Professional license, use the matching GameCI setup with `UNITY_SERIAL` instead of the Personal license steps.

## Generate the drilling kit assets

Build the custom module assembly against the SFS game files first:

```sh
dotnet build SFSDrillingKit.csproj -p:SFSManagedDir="/path/to/Spaceflight Simulator_Data/Managed"
```

The output is written to the Unity project's ignored `Assets/Plugins` folder. Open the Unity project and run **SFS → Drilling Kit → Create Pack Assets**. This creates original part geometry and sprite artwork for the drilling rig, ore tank, and refinery, along with the ore resource type, pack metadata, and the `sfs-drilling-kit` asset-bundle label. Use **SFS → Build Pack** to create the `.pack` file, and select `SFSDrillingKit.dll` when asked for a custom module assembly.

The repository does not include the SFS game assemblies needed to compile and validate the module; the managed directory path must come from an installed SFS version. Do not commit the game files or the generated DLL. The GitHub build workflow also calls `SFS.Builds.BuildPackEditor.BuildAllPacks`, which is not implemented, so CI cannot produce a pack yet even after setting up the Unity license secrets.

This project has no repository `LICENSE` file. That is separate from the Unity editor license: choose and add a source license only if you have the rights and intend to grant those permissions.
