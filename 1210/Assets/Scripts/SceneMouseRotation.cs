
using UnityEngine;

public class SceneMouseRotation : MonoBehaviour
{
    public Transform sceneRoot;

    public float speed = 5f;

    private Vector3 previousMousePosition;

    void Update()
    {
        if (Input.GetMouseButtonDown(0))
        {
            Ray ray = Camera.main.ScreenPointToRay(
                Input.mousePosition
            );

            if (Physics.Raycast(ray, out RaycastHit hit))
            {
                previousMousePosition = Input.mousePosition;
            }
        }

        if (Input.GetMouseButton(0))
        {
            Vector3 current = Input.mousePosition;

            float dx = current.x - previousMousePosition.x;
            float dy = current.y - previousMousePosition.y;

            sceneRoot.Rotate(
                Vector3.up,
                dx * speed,
                Space.World
            );

            sceneRoot.Rotate(
                Vector3.right,
                -dy * speed,
                Space.World
            );

            previousMousePosition = current;
        }
    }
}
