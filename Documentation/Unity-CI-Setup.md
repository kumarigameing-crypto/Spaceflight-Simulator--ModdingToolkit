# Unity CI setup

## Set up the Unity Personal license from a phone

The **Request Unity Activation File** workflow runs Unity `6000.1.17f1` in GitHub Actions' cloud runner and uploads the manual activation request. No Unity installation or computer is needed on your device.

1. In GitHub, open **Actions → Request Unity Activation File**, select **Run workflow**, choose `main`, and start it.
2. Open the completed run and download the `Unity_v6000.1.17f1.alf` artifact. GitHub may download it as a ZIP; extract the `.alf` file on your phone.
3. Submit the `.alf` through Unity's [manual activation page](https://license.unity3d.com/manual) and download the resulting `.ulf` file.
4. In the repository, open **Settings → Secrets and variables → Actions** and add:
   - `UNITY_LICENSE`: the complete contents of the `.ulf` file
   - `UNITY_EMAIL`: the email address for the Unity account
   - `UNITY_PASSWORD`: the password for the Unity account
5. Re-run **Build SFS Mobile Part Pack**.

Do not commit the license file or credentials. For a Professional license, use the matching GameCI setup with `UNITY_SERIAL` instead of the Personal license steps.

## Generate the drilling kit assets

Build the custom module assembly against the SFS game files first:

```sh
dotnet build SFSDrillingKit.csproj -p:SFSManagedDir="/path/to/Spaceflight Simulator_Data/Managed"
```

The output is written to the Unity project's ignored `Assets/Plugins` folder. Open the Unity project and run **SFS → Drilling Kit → Create Pack Assets**. This creates original part geometry and sprite artwork for the drilling rig, ore tank, and refinery, along with the ore resource type, pack metadata, and the `sfs-drilling-kit` asset-bundle label. Use **SFS → Build Pack** to create the `.pack` file, and select `SFSDrillingKit.dll` when asked for a custom module assembly.

The repository does not include the SFS game assemblies needed to compile and validate the module; the managed directory path must come from an installed SFS version. Do not commit the game files or the generated DLL. The GitHub build workflow also calls `SFS.Builds.BuildPackEditor.BuildAllPacks`, which is not implemented, so CI cannot produce a pack yet even after setting up the Unity license secrets.

This project has no repository `LICENSE` file. That is separate from the Unity editor license: choose and add a source license only if you have the rights and intend to grant those permissions.
