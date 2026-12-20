using Unity.VisualScripting;
using UnityEngine;

public class OnePrimitive : MonoBehaviour
{
    GameObject obj;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        obj = GameObject.CreatePrimitive(PrimitiveType.Cube);

        obj.transform.position = new Vector3(2,1.5f, 3);
        obj.GetComponent<Renderer>().material.color = Color.red;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
