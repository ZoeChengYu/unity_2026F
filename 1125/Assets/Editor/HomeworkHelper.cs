#if UNITY_EDITOR
using UnityEditor;
using UnityEngine;
using System.IO;

[InitializeOnLoad]
public class HomeworkHelper : EditorWindow
{
    private static readonly string ScreenshotSavePath = "SceneScreenshot_1.png";
    private static readonly string BrainArtifactPath = @"C:\Users\ChengYu\.gemini\antigravity\brain\71912335-cce9-47af-9356-212ef5ec8dd6\SceneScreenshot_1.png";

    static HomeworkHelper()
    {
        // 當腳本編譯完成後，自動在 Editor 執行一次生成與視角對齊
        EditorApplication.delayCall += () =>
        {
            if (!SessionState.GetBool("Homework1_Initialized", false))
            {
                SessionState.SetBool("Homework1_Initialized", true);
                SetupAndCapture();
            }
        };
    }

    [MenuItem("作業工具 (Tools)/一鍵完成題目 1 (生成球體 + 對齊視角 + 截圖)")]
    public static void SetupAndCapture()
    {
        GenerateObjects();
        AlignSceneView();

        EditorApplication.delayCall += () =>
        {
            CaptureSceneView();
        };
    }

    [MenuItem("作業工具 (Tools)/僅生成對角線球體 (Generate Primitives)")]
    public static void GenerateObjects()
    {
        // 確保 Plane 存在
        GameObject plane = GameObject.Find("Plane");
        if (plane == null)
        {
            plane = GameObject.CreatePrimitive(PrimitiveType.Plane);
            plane.name = "Plane";
            plane.transform.position = Vector3.zero;
            Undo.RegisterCreatedObjectUndo(plane, "Create Plane");
        }

        // 清理先前已生成的球體（避免重複疊加）
        GameObject root = GameObject.Find("DiagonalsRoot");
        if (root != null)
        {
            Undo.DestroyObjectImmediate(root);
        }

        root = new GameObject("DiagonalsRoot");
        Undo.RegisterCreatedObjectUndo(root, "Create Diagonals Root");

        // 在兩對角線上生成綠色球體
        // 範圍 -4 到 4，步長為 1 (中心為 0)
        for (int i = -4; i <= 4; i++)
        {
            for (int j = -4; j <= 4; j++)
            {
                if (i == j || i == -j)
                {
                    GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    sphere.name = $"Sphere_({i},{j})";
                    sphere.transform.parent = root.transform;
                    sphere.transform.position = new Vector3(i, 0.5f, j);

                    // 設為綠色
                    Material mat = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
                    mat.color = Color.green;
                    sphere.GetComponent<Renderer>().material = mat;
                }
            }
        }

        Debug.Log("題目 1: 成功生成對角線球體 (共 17 顆)！");
    }

    [MenuItem("作業工具 (Tools)/僅對齊 Scene 視角 (Align Scene View)")]
    public static void AlignSceneView()
    {
        SceneView sceneView = SceneView.lastActiveSceneView;
        if (sceneView == null)
        {
            sceneView = EditorWindow.GetWindow<SceneView>();
        }

        if (sceneView != null)
        {
            sceneView.orthographic = false;
            sceneView.pivot = new Vector3(0, 0, 0);

            // 觀察參考圖 Gizmo:
            // Y 向上，X 向右偏下，Z 向右偏上
            // 視角旋轉：俯角約 34 度，偏航角約 -42 度
            sceneView.rotation = Quaternion.Euler(34f, -42f, 0f);
            sceneView.size = 8.5f;

            // 將 Scene 視圖著色模式設為 Shaded Wireframe
            sceneView.cameraMode = SceneView.GetBuiltinCameraMode(DrawCameraMode.TexturedWire);

            sceneView.Repaint();
            Debug.Log("Scene 視角已對齊至參考角度，並切換至 Shaded Wireframe 顯示！");
        }
    }

    [MenuItem("作業工具 (Tools)/僅截取 Scene 視圖截圖 (Capture Screenshot)")]
    public static void CaptureSceneView()
    {
        SceneView sceneView = SceneView.lastActiveSceneView;
        if (sceneView == null)
        {
            sceneView = EditorWindow.GetWindow<SceneView>();
        }

        if (sceneView == null || sceneView.camera == null)
        {
            Debug.LogError("無法獲取 SceneView 相機！");
            return;
        }

        Camera cam = sceneView.camera;
        int width = (int)sceneView.position.width;
        int height = (int)sceneView.position.height;

        if (width <= 0 || height <= 0)
        {
            width = 1280;
            height = 720;
        }

        RenderTexture rt = new RenderTexture(width, height, 24);
        RenderTexture prevRt = cam.targetTexture;
        cam.targetTexture = rt;
        cam.Render();
        cam.targetTexture = prevRt;

        RenderTexture.active = rt;
        Texture2D tex = new Texture2D(width, height, TextureFormat.RGB24, false);
        tex.ReadPixels(new Rect(0, 0, width, height), 0, 0);
        tex.Apply();
        RenderTexture.active = null;
        DestroyImmediate(rt);

        byte[] bytes = tex.EncodeToPNG();
        DestroyImmediate(tex);

        string fullPath = Path.Combine(Application.dataPath, "..", ScreenshotSavePath);
        File.WriteAllBytes(fullPath, bytes);

        try
        {
            File.WriteAllBytes(BrainArtifactPath, bytes);
        }
        catch { }

        Debug.Log($"SceneView 截圖已儲存至: {fullPath}");
    }
}
#endif
