using UnityEngine;

public class ClickObject : MonoBehaviour
{
    void Update()
    {
        // 偵測滑鼠左鍵點擊
        if (Input.GetMouseButtonDown(0))
        {
            // 從攝影機發射射線
            Ray ray = Camera.main.ScreenPointToRay(
                Input.mousePosition
            );

            RaycastHit hit;

            // 偵測是否碰到物件
            if (Physics.Raycast(ray, out hit))
            {
                // 取得被點擊的物件
                GameObject obj = hit.collider.gameObject;

                Debug.Log("Click Object: " + obj.name);

                // 執行被點擊物件的處理
                obj.transform.Rotate(0, 30, 0);
                //obj.GetComponent<Renderer>().material.color = Color.gold;
                //Resources.Load("Materialmages/texture-5");
                obj.GetComponent<Renderer>().material.mainTexture = Resources.Load("MateriaLmages/stone-5") as Texture;

            }
        }
    }
}