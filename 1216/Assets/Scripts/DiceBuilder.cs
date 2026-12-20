using UnityEngine;

/// <summary>
/// Builds a 6-sided dice from a Cube and six child Quad faces.
/// Face rule (when resting flat): Front = 1, Right = 2, Top = 3,
/// with opposite faces summing to 7 (Back = 6, Left = 5, Bottom = 4).
/// </summary>
public static class DiceBuilder
{
    private readonly struct FaceSpec
    {
        public readonly string Name;
        public readonly int MaterialIndex;
        public readonly Vector3 LocalPosition;
        public readonly Vector3 LocalEulerAngles;

        public FaceSpec(string name, int materialIndex, Vector3 localPosition, Vector3 localEulerAngles)
        {
            Name = name;
            MaterialIndex = materialIndex;
            LocalPosition = localPosition;
            LocalEulerAngles = localEulerAngles;
        }
    }

    // Offset slightly outside the unit cube (-0.5..0.5) to prevent z-fighting.
    private const float FaceOffset = 0.501f;

    // Unity's Quad primitive faces -Z (Vector3.back) by default.
    private static readonly FaceSpec[] Faces =
    {
        new FaceSpec("Face_1_Front",  0, new Vector3(0f, 0f, -FaceOffset), new Vector3(0f, 0f, 0f)),
        new FaceSpec("Face_2_Right",  1, new Vector3(FaceOffset, 0f, 0f),  new Vector3(0f, -90f, 0f)),
        new FaceSpec("Face_3_Top",    2, new Vector3(0f, FaceOffset, 0f),  new Vector3(90f, 0f, 0f)),
        new FaceSpec("Face_4_Bottom", 3, new Vector3(0f, -FaceOffset, 0f), new Vector3(-90f, 0f, 0f)),
        new FaceSpec("Face_5_Left",   4, new Vector3(-FaceOffset, 0f, 0f), new Vector3(0f, 90f, 0f)),
        new FaceSpec("Face_6_Back",   5, new Vector3(0f, 0f, FaceOffset),  new Vector3(0f, 180f, 0f)),
    };

    /// <summary>
    /// Creates a Cube-based dice GameObject with 6 textured Quad children and a Rigidbody.
    /// </summary>
    /// <param name="faceMaterials">Array of 6 materials ordered 1 through 6.</param>
    /// <param name="name">Name of the root dice GameObject.</param>
    public static GameObject CreateDice(Material[] faceMaterials, string name = "Dice")
    {
        GameObject diceRoot = GameObject.CreatePrimitive(PrimitiveType.Cube);
        diceRoot.name = name;

        if (diceRoot.GetComponent<Rigidbody>() == null)
        {
            diceRoot.AddComponent<Rigidbody>();
        }

        foreach (FaceSpec face in Faces)
        {
            GameObject quad = GameObject.CreatePrimitive(PrimitiveType.Quad);
            quad.name = face.Name;
            quad.transform.SetParent(diceRoot.transform, false);
            quad.transform.localPosition = face.LocalPosition;
            quad.transform.localEulerAngles = face.LocalEulerAngles;
            quad.transform.localScale = Vector3.one;

            // Remove the Quad's MeshCollider so the parent Cube's BoxCollider handles physics cleanly.
            Collider quadCollider = quad.GetComponent<Collider>();
            if (quadCollider != null)
            {
                if (Application.isPlaying)
                {
                    Object.Destroy(quadCollider);
                }
                else
                {
                    Object.DestroyImmediate(quadCollider);
                }
            }

            if (faceMaterials != null && face.MaterialIndex < faceMaterials.Length && faceMaterials[face.MaterialIndex] != null)
            {
                Renderer quadRenderer = quad.GetComponent<Renderer>();
                if (quadRenderer != null)
                {
                    quadRenderer.sharedMaterial = faceMaterials[face.MaterialIndex];
                }
            }
        }

        return diceRoot;
    }
}
