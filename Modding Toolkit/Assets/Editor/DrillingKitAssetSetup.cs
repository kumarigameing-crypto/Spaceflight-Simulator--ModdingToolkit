#if UNITY_EDITOR
using System;
using System.IO;
using System.Reflection;
using ModLoader;
using SFS.Builds;
using SFS.DrillingKit;
using SFS.Parts;
using SFS.Parts.Modules;
using SFS.Variables;
using UnityEditor;
using UnityEditor.Events;
using UnityEngine;

public static class DrillingKitAssetSetup
{
    const string BundleName = "sfs-drilling-kit";
    const string KitFolder = "Assets/Drilling Kit";
    const string PartsFolder = KitFolder + "/Parts";
    const string ArtFolder = KitFolder + "/Art";
    const string OreAssetPath = KitFolder + "/SFS_Drilling_Kit_Ore.asset";
    const string PackDataPath = KitFolder + "/SFS Drilling Kit.asset";

    [MenuItem("SFS/Drilling Kit/Create Pack Assets")]
    public static void CreatePackAssets()
    {
        EnsureFolder("Assets", "Drilling Kit");
        EnsureFolder(KitFolder, "Parts");
        EnsureFolder(KitFolder, "Art");

        Sprite housing = CreateSprite("drill-housing.png", CreateHousingPixels());
        Sprite bit = CreateSprite("drill-bit.png", CreateBitPixels());
        Sprite oreMarking = CreateSprite("ore-tank-marking.png", CreateOreTankPixels());
        Sprite refinery = CreateSprite("refinery-panel.png", CreateRefineryPixels());
        ResourceType oreType = CreateOreType();
        CreatePackData();
        PickCategory category = AssetDatabase.LoadAssetAtPath<PickCategory>("Assets/Resources/Pick Categories/Other.asset");
        if (category == null)
            throw new FileNotFoundException("Could not find the Other pick category.", "Assets/Resources/Pick Categories/Other.asset");

        CreatePartPrefab(
            "SFS Drilling Rig",
            "A surface-mounted drill that mines ore into an Ore Tank. Requires surface contact and an Ore Tank.",
            typeof(DrillModule),
            "SFS Drilling Rig.prefab",
            category,
            4,
            new Vector2[]
            {
                new Vector2(-0.45f, -0.35f), new Vector2(-0.45f, 0.38f), new Vector2(-0.3f, 0.5f),
                new Vector2(0.3f, 0.5f), new Vector2(0.45f, 0.38f), new Vector2(0.45f, -0.35f),
                new Vector2(0.2f, -0.35f), new Vector2(0, -0.55f), new Vector2(-0.2f, -0.35f)
            },
            oreType,
            housing,
            bit,
            0);
        CreatePartPrefab(
            "SFS Ore Tank",
            "Stores ore mined by the SFS Drilling Kit.",
            null,
            "SFS Ore Tank.prefab",
            category,
            4,
            new Vector2[]
            {
                new Vector2(-0.42f, -0.5f), new Vector2(-0.5f, -0.4f), new Vector2(-0.5f, 0.4f),
                new Vector2(-0.4f, 0.5f), new Vector2(0.4f, 0.5f), new Vector2(0.5f, 0.4f),
                new Vector2(0.5f, -0.4f), new Vector2(0.4f, -0.5f)
            },
            oreType,
            oreMarking,
            null,
            20);
        CreatePartPrefab(
            "SFS Refinery",
            "Turns stored ore into liquid fuel while active.",
            typeof(RefineryModule),
            "SFS Refinery.prefab",
            category,
            6,
            new Vector2[]
            {
                new Vector2(-0.5f, -0.4f), new Vector2(-0.4f, -0.5f), new Vector2(0.4f, -0.5f),
                new Vector2(0.5f, -0.4f), new Vector2(0.5f, 0.4f), new Vector2(0.4f, 0.5f),
                new Vector2(-0.4f, 0.5f), new Vector2(-0.5f, 0.4f)
            },
            oreType,
            refinery,
            null,
            0);

        SetBundleLabel(OreAssetPath);
        SetBundleLabel(PackDataPath);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();
        Debug.Log("SFS Drilling Kit assets created. Select the sfs-drilling-kit bundle in SFS/Build Pack.");
    }

    static ResourceType CreateOreType()
    {
        ResourceType ore = AssetDatabase.LoadAssetAtPath<ResourceType>(OreAssetPath);
        if (ore == null)
        {
            ore = ScriptableObject.CreateInstance<ResourceType>();
            AssetDatabase.CreateAsset(ore, OreAssetPath);
        }

        ore.name = "SFS_Drilling_Kit_Ore";
        ore.displayName = CreatePlainText("Ore");
        ore.resourceUnit = CreatePlainText("kg");
        ore.resourceMass = 1;
        ore.transferRate = 1;
        EditorUtility.SetDirty(ore);
        return ore;
    }

    static PackData CreatePackData()
    {
        PackData pack = AssetDatabase.LoadAssetAtPath<PackData>(PackDataPath);
        if (pack == null)
        {
            pack = ScriptableObject.CreateInstance<PackData>();
            AssetDatabase.CreateAsset(pack, PackDataPath);
        }

        pack.DisplayName = "SFS Drilling Kit";
        pack.Version = "1.0.0";
        pack.Description = "SFS Drilling Kit is a simple custom part that allows you to extract resources from the planets.";
        pack.Author = "Omari";
        pack.ShowIcon = false;
        EditorUtility.SetDirty(pack);
        return pack;
    }

    static void CreatePartPrefab(
        string displayName,
        string description,
        Type moduleType,
        string fileName,
        PickCategory category,
        double dryMass,
        Vector2[] polygonVertices,
        ResourceType oreType,
        Sprite overlay,
        Sprite bit,
        double tankWetMass)
    {
        GameObject instance = new GameObject(displayName);
        try
        {
            OrientationModule orientation = instance.AddComponent<OrientationModule>();
            VariablesModule variables = instance.AddComponent<VariablesModule>();
            Part part = instance.AddComponent<Part>();
            part.orientation = orientation;
            part.variablesModule = variables;
            part.mass = new Composed_Float("mass");
            part.centerOfMass = new Composed_Vector2(Vector2.zero);
            variables.doubleVariables.saves.Add(new VariableSave("mass")
            {
                save = false,
                data = SerializeDouble(dryMass)
            });
            SetPlainText(part, "displayName", displayName);
            SetPlainText(part, "description", description);

            part.variants = new[]
            {
                new Variants
                {
                    tags = new[] { new Variants.PickTag { tag = category, priority = 0 } },
                    variants = new[]
                    {
                        new Variants.Variant
                        {
                            changes = Array.Empty<Variants.Variable>(),
                            tags = Array.Empty<Variants.PickTag>(),
                            cost = 0
                        }
                    }
                }
            };

            SerializedObject serializedPart = new SerializedObject(part);
            SetObjectReference(serializedPart, "mass.variables", variables);
            SetObjectReference(serializedPart, "centerOfMass.x.variables", variables);
            SetObjectReference(serializedPart, "centerOfMass.y.variables", variables);
            serializedPart.ApplyModifiedPropertiesWithoutUndo();

            CustomPolygon shape = instance.AddComponent<CustomPolygon>();
            shape.polygonVertices = new System.Collections.Generic.List<Vector2>(polygonVertices);
            shape.Output();
            PolygonCollider collider = instance.AddComponent<PolygonCollider>();
            collider.polygon = shape;

            if (tankWetMass > 0)
            {
                ResourceModule resource = instance.AddComponent<ResourceModule>();
                resource.resourceType = oreType;
                resource.wetMass.localValue = tankWetMass;
                resource.dryMassPercent.localValue = dryMass / tankWetMass;
                resource.resourcePercent.localValue = 0;
                resource.setMass = true;
                resource.mass.referenceToVariables = variables;
                SerializedObject serializedResource = new SerializedObject(resource);
                SerializedProperty massVariable = serializedResource.FindProperty("mass.variableName");
                if (massVariable == null)
                    throw new InvalidOperationException("Could not configure the Ore Tank mass variable.");
                massVariable.stringValue = "mass";
                serializedResource.ApplyModifiedPropertiesWithoutUndo();
            }

            if (moduleType != null)
            {
                Component module = instance.AddComponent(moduleType);
                SerializedObject serializedModule = new SerializedObject(module);
                SerializedProperty partProperty = serializedModule.FindProperty("part");
                if (partProperty == null)
                    throw new InvalidOperationException($"The {moduleType.Name} component has no part field.");
                partProperty.objectReferenceValue = part;

                if (moduleType == typeof(DrillModule))
                {
                    Transform bitTransform = AddVisual(instance.transform, "Drill Bit", bit, new Vector3(0, -0.38f, -0.1f), 100);
                    SerializedProperty drillBit = serializedModule.FindProperty("drillBit");
                    if (drillBit == null)
                        throw new InvalidOperationException("The DrillModule component has no drillBit field.");
                    drillBit.objectReferenceValue = bitTransform;
                    AddVisual(instance.transform, "Drill Housing", overlay, new Vector3(0, 0, -0.1f), 100);
                    if (part.onPartUsed == null)
                        part.onPartUsed = new Part.UsePartUnityEvent();
                    UnityEventTools.AddPersistentListener(part.onPartUsed, ((DrillModule)module).OnPartUsed);
                }
                else
                {
                    AddVisual(instance.transform, "Refinery Panel", overlay, new Vector3(0, 0, -0.1f), 100);
                    if (part.onPartUsed == null)
                        part.onPartUsed = new Part.UsePartUnityEvent();
                    UnityEventTools.AddPersistentListener(part.onPartUsed, ((RefineryModule)module).OnPartUsed);
                }

                serializedModule.ApplyModifiedPropertiesWithoutUndo();
            }
            else if (overlay != null)
            {
                AddVisual(instance.transform, "Ore Tank Marking", overlay, new Vector3(0, 0, -0.1f), 100);
            }

            SetLayerRecursively(instance.transform, 8);
            string path = PartsFolder + "/" + fileName;
            if (PrefabUtility.SaveAsPrefabAsset(instance, path) == null)
                throw new InvalidOperationException("Could not save generated prefab: " + path);
            SetBundleLabel(path);
        }
        finally
        {
            UnityEngine.Object.DestroyImmediate(instance);
        }
    }

    static byte[] SerializeDouble(double value)
    {
        using (MemoryStream stream = new MemoryStream())
        {
            new System.Runtime.Serialization.Formatters.Binary.BinaryFormatter().Serialize(stream, value);
            return stream.ToArray();
        }
    }

    static void SetObjectReference(SerializedObject serializedObject, string propertyPath, UnityEngine.Object value)
    {
        SerializedProperty property = serializedObject.FindProperty(propertyPath);
        if (property == null)
            throw new InvalidOperationException("Could not configure serialized reference: " + propertyPath);
        property.objectReferenceValue = value;
    }

    static void SetPlainText(Part part, string propertyName, string value)
    {
        SerializedObject serializedPart = new SerializedObject(part);
        SerializedProperty name = serializedPart.FindProperty(propertyName + ".TranslatableName");
        SerializedProperty plainText = serializedPart.FindProperty(propertyName + ".plainText");
        if (name == null || plainText == null)
            throw new InvalidOperationException($"Could not set the {propertyName} translation on the Part.");

        name.stringValue = value;
        plainText.boolValue = true;
        serializedPart.ApplyModifiedPropertiesWithoutUndo();
    }

    static SFS.Translations.TranslationVariable CreatePlainText(string value)
    {
        SFS.Translations.TranslationVariable translation = new SFS.Translations.TranslationVariable();
        Type type = typeof(SFS.Translations.TranslationVariable);
        FieldInfo name = type.GetField("TranslatableName", BindingFlags.Instance | BindingFlags.NonPublic);
        FieldInfo plainText = type.GetField("plainText", BindingFlags.Instance | BindingFlags.NonPublic);
        if (name == null || plainText == null)
            throw new InvalidOperationException("Could not configure a plain-text translation.");

        name.SetValue(translation, value);
        plainText.SetValue(translation, true);
        return translation;
    }

    static Transform AddVisual(Transform parent, string name, Sprite sprite, Vector3 position, int sortingOrder)
    {
        if (sprite == null)
            return null;

        GameObject visual = new GameObject(name);
        visual.transform.SetParent(parent, false);
        visual.transform.localPosition = position;
        SpriteRenderer renderer = visual.AddComponent<SpriteRenderer>();
        renderer.sprite = sprite;
        renderer.sortingOrder = sortingOrder;
        return visual.transform;
    }

    static void SetLayerRecursively(Transform transform, int layer)
    {
        transform.gameObject.layer = layer;
        for (int i = 0; i < transform.childCount; i++)
            SetLayerRecursively(transform.GetChild(i), layer);
    }

    static Sprite CreateSprite(string fileName, Color32[] pixels)
    {
        string path = ArtFolder + "/" + fileName;
        byte[] png;
        Texture2D texture = new Texture2D(64, 64, TextureFormat.RGBA32, false);
        texture.SetPixels32(pixels);
        texture.Apply();
        png = texture.EncodeToPNG();
        UnityEngine.Object.DestroyImmediate(texture);
        File.WriteAllBytes(path, png);
        AssetDatabase.ImportAsset(path, ImportAssetOptions.ForceUpdate);

        TextureImporter importer = (TextureImporter)AssetImporter.GetAtPath(path);
        importer.textureType = TextureImporterType.Sprite;
        importer.spritePixelsPerUnit = 64;
        importer.filterMode = FilterMode.Bilinear;
        importer.textureCompression = TextureImporterCompression.Uncompressed;
        importer.alphaIsTransparency = true;
        importer.SaveAndReimport();
        return AssetDatabase.LoadAssetAtPath<Sprite>(path);
    }

    static Color32[] CreateHousingPixels()
    {
        Color32[] pixels = EmptyPixels();
        FillRect(pixels, 10, 23, 54, 46, new Color32(57, 67, 76, 255));
        FillRect(pixels, 14, 27, 50, 42, new Color32(132, 145, 153, 255));
        FillRect(pixels, 16, 38, 48, 42, new Color32(241, 130, 41, 255));
        FillRect(pixels, 20, 29, 44, 34, new Color32(190, 201, 202, 255));
        FillRect(pixels, 25, 30, 39, 33, new Color32(57, 67, 76, 255));
        FillRect(pixels, 11, 24, 13, 45, new Color32(30, 37, 43, 255));
        FillRect(pixels, 51, 24, 53, 45, new Color32(30, 37, 43, 255));
        return pixels;
    }

    static Color32[] CreateBitPixels()
    {
        Color32[] pixels = EmptyPixels();
        FillRect(pixels, 13, 35, 51, 42, new Color32(57, 67, 76, 255));
        FillRect(pixels, 18, 30, 46, 34, new Color32(132, 145, 153, 255));
        FillRect(pixels, 27, 17, 37, 30, new Color32(132, 145, 153, 255));
        FillTriangle(pixels, 32, 2, 20, 18, 44, 18, new Color32(190, 201, 202, 255));
        FillTriangle(pixels, 32, 2, 29, 18, 35, 18, new Color32(57, 67, 76, 255));
        FillRect(pixels, 24, 20, 40, 23, new Color32(241, 130, 41, 255));
        return pixels;
    }

    static Color32[] CreateRefineryPixels()
    {
        Color32[] pixels = EmptyPixels();
        FillRect(pixels, 10, 14, 54, 50, new Color32(57, 67, 76, 255));
        FillRect(pixels, 14, 18, 50, 46, new Color32(132, 145, 153, 255));
        FillRect(pixels, 19, 29, 45, 41, new Color32(241, 130, 41, 255));
        FillRect(pixels, 22, 32, 42, 38, new Color32(57, 67, 76, 255));
        FillRect(pixels, 18, 21, 22, 25, new Color32(190, 201, 202, 255));
        FillRect(pixels, 26, 21, 30, 25, new Color32(190, 201, 202, 255));
        FillRect(pixels, 34, 21, 38, 25, new Color32(190, 201, 202, 255));
        return pixels;
    }

    static Color32[] CreateOreTankPixels()
    {
        Color32[] pixels = EmptyPixels();
        FillRect(pixels, 18, 19, 46, 45, new Color32(57, 67, 76, 255));
        FillRect(pixels, 22, 23, 42, 41, new Color32(132, 145, 153, 255));
        FillTriangle(pixels, 27, 29, 23, 35, 31, 35, new Color32(190, 201, 202, 255));
        FillTriangle(pixels, 36, 27, 32, 34, 41, 34, new Color32(190, 201, 202, 255));
        FillTriangle(pixels, 31, 35, 27, 40, 35, 40, new Color32(57, 67, 76, 255));
        FillRect(pixels, 19, 19, 45, 22, new Color32(241, 130, 41, 255));
        return pixels;
    }

    static Color32[] EmptyPixels()
    {
        Color32[] pixels = new Color32[64 * 64];
        for (int i = 0; i < pixels.Length; i++)
            pixels[i] = new Color32(0, 0, 0, 0);
        return pixels;
    }

    static void FillRect(Color32[] pixels, int minX, int minY, int maxX, int maxY, Color32 color)
    {
        for (int y = minY; y <= maxY; y++)
            for (int x = minX; x <= maxX; x++)
                pixels[y * 64 + x] = color;
    }

    static void FillTriangle(Color32[] pixels, int tipX, int tipY, int leftX, int baseY, int rightX, Color32 color)
    {
        for (int y = tipY; y <= baseY; y++)
        {
            float t = (float)(y - tipY) / (baseY - tipY);
            int left = Mathf.RoundToInt(Mathf.Lerp(tipX, leftX, t));
            int right = Mathf.RoundToInt(Mathf.Lerp(tipX, rightX, t));
            FillRect(pixels, left, y, right, y, color);
        }
    }

    static void EnsureFolder(string parent, string name)
    {
        string path = parent + "/" + name;
        if (!AssetDatabase.IsValidFolder(path))
            AssetDatabase.CreateFolder(parent, name);
    }

    static void SetBundleLabel(string path)
    {
        AssetImporter importer = AssetImporter.GetAtPath(path);
        if (importer == null)
            throw new FileNotFoundException("Could not configure the asset bundle for " + path);

        importer.SetAssetBundleNameAndVariant(BundleName, string.Empty);
    }
}
#endif
