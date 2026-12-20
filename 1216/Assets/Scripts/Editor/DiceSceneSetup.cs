using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Editor utility that creates the 6 dice materials, builds the Dice prefab,
/// and configures SampleScene with a Ground, initial Dice, and DiceSpawner.
/// </summary>
public static class DiceSceneSetup
{
    private const string DiceImagesDir = "Assets/DiceImages";
    private const string MaterialsDir = "Assets/Materials";
    private const string PrefabsDir = "Assets/Prefabs";
    private const string DicePrefabPath = "Assets/Prefabs/Dice.prefab";
    private const string ScenePath = "Assets/Scenes/SampleScene.unity";

    [MenuItem("Tools/Setup Dice Scene")]
    public static void SetupScene()
    {
        EnsureFolder("Assets", "Materials");
        EnsureFolder("Assets", "Prefabs");

        Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
        if (urpLit == null)
        {
            urpLit = Shader.Find("Standard");
        }

        Material[] faceMaterials = CreateFaceMaterials(urpLit);
        Material groundMaterial = CreateGroundMaterial(urpLit);

        GameObject diceInstance = DiceBuilder.CreateDice(faceMaterials, "Dice");
        GameObject dicePrefab = PrefabUtility.SaveAsPrefabAsset(diceInstance, DicePrefabPath);
        Object.DestroyImmediate(diceInstance);

        Scene scene = EditorSceneManager.OpenScene(ScenePath, OpenSceneMode.Single);

        DestroyExistingByName("Ground");
        DestroyExistingByName("Dice");
        DestroyExistingByName("DiceSpawner");

        // Create Ground plane
        GameObject ground = GameObject.CreatePrimitive(PrimitiveType.Plane);
        ground.name = "Ground";
        ground.transform.position = Vector3.zero;
        ground.transform.localScale = new Vector3(2f, 1f, 2f);
        if (groundMaterial != null)
        {
            ground.GetComponent<Renderer>().sharedMaterial = groundMaterial;
        }

        // Place one reference Dice resting flat on the ground (Front=1, Right=2, Top=3)
        GameObject initialDice = (GameObject)PrefabUtility.InstantiatePrefab(dicePrefab, scene);
        initialDice.name = "Dice";
        initialDice.transform.position = new Vector3(0f, 0.5f, 0f);
        initialDice.transform.rotation = Quaternion.identity;

        // Create DiceSpawner
        GameObject spawnerGo = new GameObject("DiceSpawner");
        DiceSpawner spawner = spawnerGo.AddComponent<DiceSpawner>();
        SerializedObject serializedSpawner = new SerializedObject(spawner);
        serializedSpawner.FindProperty("dicePrefab").objectReferenceValue = dicePrefab;

        SerializedProperty fallbackProp = serializedSpawner.FindProperty("fallbackFaceMaterials");
        fallbackProp.arraySize = faceMaterials.Length;
        for (int i = 0; i < faceMaterials.Length; i++)
        {
            fallbackProp.GetArrayElementAtIndex(i).objectReferenceValue = faceMaterials[i];
        }
        serializedSpawner.ApplyModifiedPropertiesWithoutUndo();

        // Frame Main Camera to clearly see the dice and falling area
        Camera mainCam = Camera.main;
        if (mainCam != null)
        {
            mainCam.transform.position = new Vector3(0f, 3.5f, -7.5f);
            mainCam.transform.LookAt(new Vector3(0f, 1.2f, 0f));
        }

        EditorSceneManager.MarkSceneDirty(scene);
        EditorSceneManager.SaveScene(scene);
        AssetDatabase.SaveAssets();
        AssetDatabase.Refresh();

        Debug.Log("DiceSceneSetup completed successfully.");
    }

    private static Material[] CreateFaceMaterials(Shader shader)
    {
        Material[] materials = new Material[6];
        for (int i = 0; i < 6; i++)
        {
            int faceNumber = i + 1;
            string texPath = $"{DiceImagesDir}/Dice-{faceNumber}.jpg";
            Texture2D tex = AssetDatabase.LoadAssetAtPath<Texture2D>(texPath);
            if (tex == null)
            {
                Debug.LogError($"Could not load texture at {texPath}");
            }

            string matPath = $"{MaterialsDir}/Dice-{faceNumber}.mat";
            Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
            if (mat == null)
            {
                mat = new Material(shader);
                AssetDatabase.CreateAsset(mat, matPath);
            }
            else
            {
                mat.shader = shader;
            }

            if (mat.HasProperty("_BaseMap"))
            {
                mat.SetTexture("_BaseMap", tex);
            }
            if (mat.HasProperty("_MainTex"))
            {
                mat.SetTexture("_MainTex", tex);
            }
            EditorUtility.SetDirty(mat);
            materials[i] = mat;
        }
        return materials;
    }

    private static Material CreateGroundMaterial(Shader shader)
    {
        string matPath = $"{MaterialsDir}/Ground.mat";
        Material mat = AssetDatabase.LoadAssetAtPath<Material>(matPath);
        if (mat == null)
        {
            mat = new Material(shader);
            AssetDatabase.CreateAsset(mat, matPath);
        }
        else
        {
            mat.shader = shader;
        }

        Color groundColor = new Color(0.28f, 0.32f, 0.36f, 1f);
        if (mat.HasProperty("_BaseColor"))
        {
            mat.SetColor("_BaseColor", groundColor);
        }
        if (mat.HasProperty("_Color"))
        {
            mat.SetColor("_Color", groundColor);
        }
        EditorUtility.SetDirty(mat);
        return mat;
    }

    private static void EnsureFolder(string parent, string folderName)
    {
        string fullPath = $"{parent}/{folderName}";
        if (!AssetDatabase.IsValidFolder(fullPath))
        {
            AssetDatabase.CreateFolder(parent, folderName);
        }
    }

    private static void DestroyExistingByName(string objectName)
    {
        GameObject existing = GameObject.Find(objectName);
        if (existing != null)
        {
            Object.DestroyImmediate(existing);
        }
    }
}
