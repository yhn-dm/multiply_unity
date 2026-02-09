using System.Collections;
using System.Collections.Generic;
using UnityEngine;
#if ENABLE_INPUT_SYSTEM
using UnityEngine.InputSystem;
#endif

public class CrossBuilder : MonoBehaviour
{
    [Header("Prefab")]
    [SerializeField] GameObject cubePrefab;

    [Header("Cross")]
    [SerializeField] int branchLength = 5;

    [Header("Timing")]
    [SerializeField] float cubeDelay = 0.25f;
    [SerializeField] float explosionDelay = 5f;

    [Header("Explosion")]
    [SerializeField] float explosionForce = 10f;

    List<GameObject> coloredCubes = new List<GameObject>();
    List<GameObject> allCubes = new List<GameObject>();

    bool isBuilding;
    bool hasBuilt;
    int totalCubesCreated = 0;

    void Update()
    {
        if (!IsBuildRequested() || isBuilding || hasBuilt)
            return;

        if (cubePrefab == null)
            return;

        StartCoroutine(BuildCross());
    }

    bool IsBuildRequested()
    {
#if ENABLE_INPUT_SYSTEM
        var keyboard = Keyboard.current;
        return keyboard != null && keyboard.sKey.wasPressedThisFrame;
#else
        return Input.GetKeyDown(KeyCode.S);
#endif
    }

    IEnumerator BuildCross()
    {
        isBuilding = true;
        hasBuilt = true;

        Vector3 center = Vector3.zero;
        CreateCube(center, false);
        yield return new WaitForSeconds(cubeDelay);

        Vector3[] directions = new Vector3[4];
        directions[0] = new Vector3(1, 1, 0).normalized;
        directions[1] = new Vector3(-1, 1, 0).normalized;
        directions[2] = new Vector3(1, -1, 0).normalized;
        directions[3] = new Vector3(-1, -1, 0).normalized;

        int cubesPerBranch = branchLength - 1;
        if (cubesPerBranch < 0)
        {
            cubesPerBranch = 0;
        }
        float cubeSpacing = Mathf.Sqrt(2.0f);

        for (int branchIndex = 0; branchIndex < directions.Length; branchIndex++)
        {
            Vector3 direction = directions[branchIndex];

            for (int i = 1; i <= cubesPerBranch; i++)
            {
                Vector3 position = center + direction * (i * cubeSpacing);
                bool isEndCube = i == cubesPerBranch;
                CreateCube(position, isEndCube);
                yield return new WaitForSeconds(cubeDelay);
            }
        }

        isBuilding = false;

        StartCoroutine(ExplodeAfterDelay());
    }

    void CreateCube(Vector3 position, bool colorize)
    {
        GameObject cube = Instantiate(cubePrefab, position, Quaternion.identity);
        allCubes.Add(cube);
        totalCubesCreated = totalCubesCreated + 1;

        if (colorize == true)
        {
            ColorCube(cube);
            coloredCubes.Add(cube);
        }
    }

    void ColorCube(GameObject cube)
    {
        if (cube == null)
        {
            return;
        }

        Renderer renderer = cube.GetComponent<Renderer>();
        if (renderer == null)
        {
            return;
        }

        Material material = new Material(renderer.material);
        Color randomColor = Random.ColorHSV(0f, 1f, 0.5f, 1f, 0.5f, 1f);
        material.color = randomColor;
        renderer.material = material;
        
        Material material2 = renderer.material;
    }

    IEnumerator ExplodeAfterDelay()
    {
        yield return new WaitForSeconds(explosionDelay);
        ExplodeCubes();
    }

    void ExplodeCubes()
    {
        Vector3 center = new Vector3(0, 0, 0);

        for (int i = 0; i < coloredCubes.Count; i++)
        {
            GameObject cube = coloredCubes[i];
            if (cube == null)
            {
                continue;
            }

            Rigidbody rb = cube.GetComponent<Rigidbody>();
            if (rb == null)
            {
                continue;
            }

            Vector3 cubePosition = cube.transform.position;
            Vector3 direction = (cubePosition - center).normalized;
            float force = explosionForce;
            rb.AddForce(direction * force, ForceMode.Impulse);
        }
    }

    [ContextMenu("Reset State")]
    void ResetState()
    {
        hasBuilt = false;
        isBuilding = false;
        coloredCubes.Clear();
    }
}
