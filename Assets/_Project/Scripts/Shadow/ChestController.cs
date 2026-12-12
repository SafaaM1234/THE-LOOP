
using System.Collections;
using UnityEngine;

public sealed class ChestController : MonoBehaviour
{
    [Header("Chest Settings")]
    [SerializeField] private Transform lid;
    [SerializeField] private GameObject exitKey;
    [SerializeField] private float openAngleX = -86.73f;
    [SerializeField, Min(0.05f)] private float openDuration = 1f;

    private Quaternion closed;
    private InteractionState state = InteractionState.Locked;
    private bool referencesReady;

    public bool IsReady => referencesReady && lid && exitKey;

    private void Awake()
    {
        if (!lid)
        {
            Transform[] parts = GetComponentsInChildren<Transform>(true);
            foreach (Transform part in parts)
                if (part != transform && part.name.IndexOf("cover", System.StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    lid = part;
                    break;
                }
        }
        if (!exitKey)
        {
            GameObject[] sceneObjects = FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);
            foreach (GameObject candidate in sceneObjects)
                if (candidate.scene == gameObject.scene && candidate.name == "ExitKey")
                {
                    exitKey = candidate;
                    break;
                }
        }

        InitializeReferences();
    }

    public bool UnlockAndOpen()
    {
        if (!IsReady || state != InteractionState.Locked)
            return false;

        state = InteractionState.Opening;
        StartCoroutine(Open());
        return true;
    }

    public void ConfigureExitKey(GameObject sceneExitKey)
    {
        if (!sceneExitKey)
            return;

        exitKey = sceneExitKey;
        InitializeReferences();
    }

    private void InitializeReferences()
    {
        if (!lid || !exitKey)
        {
            Debug.LogError("ChestController requires a Lid and ExitKey reference.", this);
            referencesReady = false;
            return;
        }

        closed = lid.localRotation;
        exitKey.SetActive(false);
        referencesReady = true;
    }

    private IEnumerator Open()
    {
        Quaternion target = closed * Quaternion.Euler(openAngleX, 0f, 0f);

        float elapsed = 0f;

        while (elapsed < openDuration)
        {
            elapsed += Time.deltaTime;
            float t = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(elapsed / openDuration));
            lid.localRotation = Quaternion.Slerp(closed, target, t);
            yield return null;
        }

        lid.localRotation = target;
        state = InteractionState.Open;
        PositionExitKeyOnChest();
        exitKey.SetActive(true);

        ExitKeyPickup pickup = exitKey.GetComponent<ExitKeyPickup>();
        if (!pickup)
        {
            Debug.LogError("ChestController cannot auto-collect ExitKey because ExitKeyPickup is missing.", exitKey);
            yield break;
        }

        Inventory inventory = FindFirstObjectByType<Inventory>();
        pickup.CollectAutomatically(inventory);
    }

    private void PositionExitKeyOnChest()
    {
        Renderer chestBodyRenderer = FindChestBodyRenderer();
        if (!chestBodyRenderer)
        {
            Debug.LogError("ChestController could not find the chest body renderer to place the ExitKey.", this);
            return;
        }

        float keyHalfHeight = 0f;
        Renderer[] keyRenderers = exitKey.GetComponentsInChildren<Renderer>(true);
        foreach (Renderer keyRenderer in keyRenderers)
            keyHalfHeight = Mathf.Max(keyHalfHeight, keyRenderer.bounds.extents.y);

        Bounds chestBounds = chestBodyRenderer.bounds;
        Vector3 keyPosition = chestBounds.center;
        keyPosition.y = chestBounds.max.y + keyHalfHeight + 0.015f;
        exitKey.transform.position = keyPosition;
    }

    private Renderer FindChestBodyRenderer()
    {
        Renderer fallback = null;
        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);

        foreach (Renderer chestRenderer in renderers)
        {
            if (lid && (chestRenderer.transform == lid || chestRenderer.transform.IsChildOf(lid)))
                continue;

            if (string.Equals(chestRenderer.transform.name, "Chest002", System.StringComparison.OrdinalIgnoreCase))
                return chestRenderer;

            if (!fallback)
                fallback = chestRenderer;
        }

        return fallback;
    }
}
