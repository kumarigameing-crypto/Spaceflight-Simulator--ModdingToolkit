# Unity CI setup

## Set up the Unity license

1. In GitHub, open **Actions** and run **Get Unity License File**.
2. Download the `Unity_v6000.1.17f1.alf` artifact from that run.
3. Submit the `.alf` file through Unity's [manual activation page](https://license.unity3d.com/manual) and download the resulting `.ulf` license file.
4. In the repository, open **Settings → Secrets and variables → Actions** and add a repository secret named `UNITY_LICENSE`. Set its value to the complete contents of the `.ulf` file.
5. Re-run **Build SFS Mobile Part Pack**.

The activation workflow and project both target Unity `6000.1.17f1`. Do not commit either license file or add it to the repository as a regular file.

## Generate the drilling kit assets

Build the custom module assembly against the SFS game files first:

```sh
dotnet build SFSDrillingKit.csproj -p:SFSManagedDir="/path/to/Spaceflight Simulator_Data/Managed"
```

The output is written to the Unity project's ignored `Assets/Plugins` folder. Open the Unity project and run **SFS → Drilling Kit → Create Pack Assets**. This creates original part geometry and sprite artwork for the drilling rig, ore tank, and refinery, along with the ore resource type, pack metadata, and the `sfs-drilling-kit` asset-bundle label. Use **SFS → Build Pack** to create the `.pack` file, and select `SFSDrillingKit.dll` when asked for a custom module assembly.

The repository does not include the SFS game assemblies needed to compile and validate the module; the managed directory path must come from an installed SFS version. Do not commit the game files or the generated DLL. The GitHub build workflow also calls `SFS.Builds.BuildPackEditor.BuildAllPacks`, which is not implemented, so CI cannot produce a pack yet even after adding the Unity license secret.

This project has no repository `LICENSE` file. That is separate from the Unity editor license: choose and add a source license only if you have the rights and intend to grant those permissions.
