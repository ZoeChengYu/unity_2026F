using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UIElements;

public class ObjectInstantiate : MonoBehaviour
{
    GameObject gobj, gobj2;
    List<GameObject> list;  // store the objects that have been instantiated,
                            // and then check their positions to see if they have fallen below a certain height
    Color[] colors = { Color.red, Color.green, Color.blue, Color.yellow, Color.cyan, Color.magenta };

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        list = new List<GameObject>();

        //*
        // case 1: four bars
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
        obj.transform.position += obj.transform.up * 0.5f;
        obj.GetComponent<Renderer>().material.color = Color.red;

        gobj = genFourBars(5);
        //*/

        /*
        // case 2: radial bars
        GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
        obj.GetComponent<Renderer>().material.color = Color.red;

        gobj2 = genRadialBars(12);
        gobj2.transform.position = new Vector3(0, 0, 0);
        //*/
    }

    GameObject genRadialBars(int n)
    {
        GameObject gobj = new GameObject();
        gobj.name = "RadialBars";
        gobj.transform.position = Vector3.zero;

        float deg = 360f / n;
        float side = 1f;
        float len = 2;
        // apply the formula for the distance from the center to the end-cross-surface of the bar
        float d = side / 2f / Mathf.Tan(Mathf.PI / n) + len / 2f;

        for (int k = 0; k < n; k++)
        {
            GameObject obj2 = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            
            obj2.transform.parent = gobj.transform;  // obj2 依附於 gobj

            obj2.transform.Rotate(90, 0, k * deg);
            obj2.transform.position += obj2.transform.up * d + obj2.transform.forward * (-0.5f);
            obj2.GetComponent<Renderer>().material.color = new Color(Random.value, Random.value, Random.value);
            //obj2.AddComponent<Rigidbody>();
        }

        return gobj;
    }


    GameObject genFourBars(float scale)
    {
        float s = scale;
        GameObject gobj = new GameObject();
        gobj.name = "FourBars";

        for (int k = 0; k < 4; k++)
        {
            GameObject obj = GameObject.CreatePrimitive(PrimitiveType.Cube);
            obj.transform.localScale = new Vector3(1, 1, s);
            obj.transform.Rotate(0, k * 90, 0);
            obj.transform.position += obj.transform.right * s / 2f +
                                      obj.transform.forward * 0.5f;
            obj.GetComponent<Renderer>().material.color = colors[k];
            obj.transform.parent = gobj.transform;
        }
        
        return gobj;
    }

    void genPrimitiveStack(PrimitiveType type, int side, Vector3 pos, bool falling)
    {
        //GameObject gobj = new GameObject();

        GameObject obj;
        Color color = new Color(Random.value, Random.value, Random.value);

        float halfD = 0.5f, halfH = 0.5f;
        if (type == PrimitiveType.Capsule || type == PrimitiveType.Cylinder)
        {
            halfH = 1f;
        }

        for (float y = halfH; y <= side - halfH; y += halfH*2)
        {
            for (float x = -side / 2 + halfD; x <= side / 2 - halfD; x += halfD*2)
            {
                for (float z = -side / 2 + halfD; z <= side / 2 - halfD; z += halfD*2)
                {
                    obj = GameObject.CreatePrimitive(type);
                    obj.transform.position = new Vector3(x, y, z) + pos;
                    obj.GetComponent<Renderer>().material.color = color;
                    //obj.transform.parent = gobj.transform;
                    if (falling)
                    {
                        obj.AddComponent<Rigidbody>();
                    }
                    list.Add(obj);
                }
            }
        }
        
        //return gobj;
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.D))
        {
            Destroy(gobj);
        }
        //-------------------------------------------------------------------------------------
        if (Input.GetKeyDown(KeyCode.G))
        {
            int index = Random.Range(0, 10) % 4;

            if (index == 0)
            {
                genPrimitiveStack(PrimitiveType.Cube, 4, new Vector3(0, 10, 0), true);
            }
            else if (index == 1)
            {
                genPrimitiveStack(PrimitiveType.Sphere, 4, new Vector3(0, 10, 0), true);
            }
            else if (index == 2)
            {
                genPrimitiveStack(PrimitiveType.Cylinder, 4, new Vector3(0, 10, 0), true);
            }
            else
            {
                genPrimitiveStack(PrimitiveType.Capsule, 4, new Vector3(0, 10, 0), true);
            }
        }
        //-------------------------------------------------------------------------------------
        if (Input.GetKeyDown(KeyCode.Space))
        {
            GameObject obj;
            int index = Random.Range(0, 10) % 2;
            if (index == 0)
            {
                obj = GameObject.Instantiate(gobj);
            }
            else 
            {
                obj = GameObject.Instantiate(gobj2);
            }

            obj.transform.position = new Vector3(Random.Range(-5f, 5f), 10, Random.Range(-5f, 5f));
            obj.AddComponent<Rigidbody>();

            list.Add(obj);
        }

        checkList();  // remove objects that have fallen below a certain height
    }

    void checkList()
    {
        for (int k = list.Count - 1; k >= 0; k--)
        {
            if (list[k] != null)
            {
                GameObject g = list[k];
                if (g.transform.position.y < -50)
                {
                    Debug.Log($"Destroying object at index {k}");
                    Destroy(g);
                    list.RemoveAt(k);
                }
            }
        }
    }
}
