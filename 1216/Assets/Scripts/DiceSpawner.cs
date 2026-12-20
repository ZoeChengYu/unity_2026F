using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

/// <summary>
/// Spawns a dice from above with random position and rotation whenever Space is pressed.
/// </summary>
public class DiceSpawner : MonoBehaviour
{
    [SerializeField] private GameObject dicePrefab;
    [SerializeField] private Material[] fallbackFaceMaterials;
    [SerializeField] private float spawnHeight = 8f;
    [SerializeField] private Vector2 spawnRangeXZ = new Vector2(3f, 3f);
    [SerializeField] private float maxInitialSpin = 10f;

    private void Update()
    {
        if (IsSpacePressedThisFrame())
        {
            SpawnRandomDice();
        }
    }

    private static bool IsSpacePressedThisFrame()
    {
#if ENABLE_INPUT_SYSTEM
        return Keyboard.current != null && Keyboard.current.spaceKey.wasPressedThisFrame;
#elif ENABLE_LEGACY_INPUT_MANAGER
        return Input.GetKeyDown(KeyCode.Space);
#else
        return false;
#endif
    }

    /// <summary>
    /// Instantiates a dice above the play area with random horizontal offset, rotation, and spin.
    /// </summary>
    public void SpawnRandomDice()
    {
        Vector3 spawnPos = new Vector3(
            Random.Range(-spawnRangeXZ.x, spawnRangeXZ.x),
            spawnHeight,
            Random.Range(-spawnRangeXZ.y, spawnRangeXZ.y)
        );
        Quaternion spawnRot = Random.rotation;

        GameObject dice;
        if (dicePrefab != null)
        {
            dice = Instantiate(dicePrefab, spawnPos, spawnRot);
        }
        else
        {
            dice = DiceBuilder.CreateDice(fallbackFaceMaterials, "SpawnedDice");
            dice.transform.SetPositionAndRotation(spawnPos, spawnRot);
        }

        Rigidbody rb = dice.GetComponent<Rigidbody>();
        if (rb != null)
        {
            rb.angularVelocity = Random.insideUnitSphere * maxInitialSpin;
        }
    }
}
