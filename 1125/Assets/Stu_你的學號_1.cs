using UnityEngine;

public class Stu_你的學號_1 : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        GenerateDiagonals();
    }

    [ContextMenu("Generate Diagonals")]
    public void GenerateDiagonals()
    {
        // 1. 若場景中尚未有 Plane，則自動建立一個 10x10 的標準 Plane 作為底座
        GameObject plane = GameObject.Find("Plane");
        if (plane == null)
        {
            plane = GameObject.CreatePrimitive(PrimitiveType.Plane);
            plane.name = "Plane";
            plane.transform.position = Vector3.zero;
        }

        // 2. 在兩對角線上生成綠色 PrimitiveType.Sphere
        // 範圍從 -4 到 4，步長為 1 (中心點為 0)
        for (int i = -4; i <= 4; i++)
        {
            for (int j = -4; j <= 4; j++)
            {
                // 主對角線: i == j
                // 次對角線: i == -j
                // 兩者滿足其一即生成球體（中心點 (0,0) 只會生成一次，不會重複）
                if (i == j || i == -j)
                {
                    GameObject sphere = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                    sphere.name = $"Sphere_({i},{j})";

                    // 球體半徑為 0.5，y 設為 0.5f 可剛好貼齊 y = 0 的 Plane 表面
                    sphere.transform.position = new Vector3(i, 0.5f, j);

                    // 將材質顏色設為綠色
                    sphere.GetComponent<Renderer>().material.color = Color.green;
                }
            }
        }
    }
}
