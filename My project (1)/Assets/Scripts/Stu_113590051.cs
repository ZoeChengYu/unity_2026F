using UnityEngine;

public class Stu_113590051 : MonoBehaviour
{
    private GameObject ringGroup; // 用來組合 8 個圓柱體的同進退大物件

    void Start()
    {
        // 1. 建立白色地板（獨立物件，不放入同進退大物件中，作為承接掉落物的地面）
        GameObject plane = GameObject.CreatePrimitive(PrimitiveType.Plane);
        plane.name = "GroundPlane";
        plane.transform.position = Vector3.zero;
        plane.GetComponent<Renderer>().material.color = Color.white;

        // 2. 建立「同進退的大物件」母容器
        ringGroup = new GameObject("CylinderRingGroup");
        ringGroup.transform.position = Vector3.zero;

        // 為大物件加上 Rigidbody（所有子物件的 Collider 會自動組成複合碰撞器）
        Rigidbody groupRb = ringGroup.AddComponent<Rigidbody>();
        groupRb.useGravity = true;
        groupRb.isKinematic = true; // 讓原始展示用的圓環先穩固停在地面上

        // 3. 定義 8 個圓柱體的顏色（從 +Z 軸起算，每 45 度順時針排列）
        Color[] colors = new Color[]
        {
            Color.white,    // 0°   (+Z)
            Color.black,    // 45°  (+X, +Z)
            Color.red,      // 90°  (+X)
            Color.green,    // 135° (+X, -Z)
            Color.blue,     // 180° (-Z)
            Color.yellow,   // 225° (-X, -Z)
            Color.cyan,     // 270° (-X)
            Color.magenta   // 315° (-X, +Z)
        };

        // 4. 運用 local 特性建立 8 個圓柱並歸入 ringGroup 底下
        float radius = 3.5f;
        float height = 0.5f;
        float angleStep = 45f;

        for (int i = 0; i < colors.Length; i++)
        {
            GameObject pivot = new GameObject("Pivot_" + i);
            pivot.transform.SetParent(ringGroup.transform);
            pivot.transform.localPosition = new Vector3(0f, height, 0f);
            pivot.transform.localEulerAngles = new Vector3(0f, i * angleStep, 0f);

            GameObject cylinder = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            cylinder.name = "Cylinder_" + i;
            cylinder.transform.SetParent(pivot.transform);
            cylinder.transform.localPosition = new Vector3(0f, 0f, radius);
            cylinder.transform.localEulerAngles = new Vector3(0f, 0f, 90f);
            cylinder.GetComponent<Renderer>().material.color = colors[i];
        }
    }

    void Update()
    {
        // 當按下鍵盤上的 "1" 鍵（包含主鍵盤 1 與右側數字鍵盤 1）
        if (Input.GetKeyDown(KeyCode.Alpha1) || Input.GetKeyDown(KeyCode.Keypad1))
        {
            // 產生隨機位置：x: (-4.5f, 4.5f), y = 10f, z: (-4.5f, 4.5f)
            float randomX = Random.Range(-4.5f, 4.5f);
            float randomZ = Random.Range(-4.5f, 4.5f);
            Vector3 spawnPos = new Vector3(randomX, 10f, randomZ);

            // 透過 Instantiate 生成複製的大物件
            GameObject cloneRing = Instantiate(ringGroup, spawnPos, Quaternion.identity);
            cloneRing.name = "CylinderRingClone";

            // 開啟物理動態，讓此複製物件伴隨重力往下降落
            Rigidbody rb = cloneRing.GetComponent<Rigidbody>();
            rb.isKinematic = false;
            rb.useGravity = true;
        }
    }
}