using UnityEngine;
using UnityEngine.SceneManagement;

/// <summary>
/// Connects the puzzle scripts to the named props already present in the Shadow scene.
/// All canvases and interaction components remain code-created; no hierarchy setup is required.
/// </summary>
public sealed class ShadowRoomPuzzleBootstrap : MonoBehaviour
{
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void InstallForShadowScene()
    {
        if (SceneManager.GetActiveScene().name != "Shadow") return;
        if (FindSceneObject("ShadowRoomPuzzleBootstrap")) return;
        new GameObject("ShadowRoomPuzzleBootstrap").AddComponent<ShadowRoomPuzzleBootstrap>();
    }

    void Awake()
    {
        GameObject smallKeyObject = FindSceneObject("SmallKey");
        DrawerInteractable tableDrawer = FindFirstObjectByType<DrawerInteractable>();
        if (smallKeyObject && tableDrawer)
        {
            smallKeyObject.SetActive(false);
            EnsureRaycastCollider(smallKeyObject);
            if (!smallKeyObject.GetComponent<InteractableItem>())
                smallKeyObject.AddComponent<InteractableItem>();
            tableDrawer.ConfigureKey(smallKeyObject);
        }
        else
        {
            Debug.LogError("Shadow puzzle setup could not find the table drawer and SmallKey model.", this);
        }

        GameObject note = FindSceneObjectContaining("4271");
        if (note)
        {
            Transform cupboardPart = note.transform.parent;
            if (cupboardPart)
            {
                ClosetInteractable cupboardInteraction = cupboardPart.GetComponent<ClosetInteractable>();
                if (!cupboardInteraction)
                    cupboardInteraction = cupboardPart.gameObject.AddComponent<ClosetInteractable>();
                EnsureRaycastCollider(cupboardPart.gameObject);
            }
        }
        else
        {
            Debug.LogError("Shadow puzzle setup could not find the 4271 note model.", this);
        }

        GameObject exitKey = FindSceneObject("ExitKey");
        if (exitKey)
        {
            ExitKeyPickup pickup = exitKey.GetComponent<ExitKeyPickup>();
            if (!pickup)
                pickup = exitKey.AddComponent<ExitKeyPickup>();

            Debug.Log($"[ShadowPuzzle] Automatic ExitKey collection is configured on '{exitKey.name}'.", exitKey);
        }
        else
        {
            Debug.LogError("Shadow puzzle setup could not find the ExitKey model.", this);
        }

        GameObject chestObject = FindSceneObject("Chest");
        ChestController chestController = null;
        if (chestObject)
        {
            chestController = chestObject.GetComponent<ChestController>();
            if (!chestController) chestController = chestObject.AddComponent<ChestController>();
            if (exitKey) chestController.ConfigureExitKey(exitKey);
        }

        GameObject keypadObject = FindSceneObject("Keypad");
        if (keypadObject)
        {
            EnsureRootRaycastCollider(keypadObject);
            KeypadTerminal keypadTerminal = keypadObject.GetComponent<KeypadTerminal>();
            if (!keypadTerminal) keypadTerminal = keypadObject.AddComponent<KeypadTerminal>();
            keypadTerminal.SetChestController(chestController);

            MonoBehaviour[] modelBehaviours = keypadObject.GetComponentsInChildren<MonoBehaviour>(true);
            foreach (MonoBehaviour behaviour in modelBehaviours)
            {
                if (behaviour == keypadTerminal) continue;
                if (behaviour is NavKeypad.KeypadButton || behaviour is NavKeypad.KeypadInteractionFPV ||
                    behaviour is NavKeypad.Keypad)
                    behaviour.enabled = false;
            }
        }
        else
        {
            Debug.LogError("Shadow puzzle setup could not find the Keypad model.", this);
        }

        Destroy(gameObject);
    }

    static GameObject FindSceneObject(string objectName)
    {
        GameObject[] objects = FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (GameObject candidate in objects)
            if (candidate.scene.IsValid() && candidate.scene.isLoaded && candidate.name == objectName)
                return candidate;
        return null;
    }

    static GameObject FindSceneObjectContaining(string text)
    {
        GameObject[] objects = FindObjectsByType<GameObject>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (GameObject candidate in objects)
            if (candidate.scene.IsValid() && candidate.scene.isLoaded &&
                candidate.name.IndexOf(text, System.StringComparison.OrdinalIgnoreCase) >= 0)
                return candidate;
        return null;
    }

    static void EnsureRaycastCollider(GameObject target)
    {
        if (target.GetComponentInChildren<Collider>(true)) return;
        BoxCollider box = target.AddComponent<BoxCollider>();
        Renderer[] renderers = target.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
        {
            box.size = Vector3.one * 0.15f;
            return;
        }

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
        Vector3 scale = target.transform.lossyScale;
        box.center = target.transform.InverseTransformPoint(bounds.center);
        box.size = new Vector3(
            scale.x == 0f ? 0.15f : Mathf.Max(0.15f, bounds.size.x / Mathf.Abs(scale.x)),
            scale.y == 0f ? 0.15f : Mathf.Max(0.15f, bounds.size.y / Mathf.Abs(scale.y)),
            scale.z == 0f ? 0.15f : Mathf.Max(0.15f, bounds.size.z / Mathf.Abs(scale.z)));
    }

    static void EnsureRootRaycastCollider(GameObject target)
    {
        Collider[] rootColliders = target.GetComponents<Collider>();
        foreach (Collider collider in rootColliders)
            if (collider.enabled && !collider.isTrigger) return;

        BoxCollider box = target.AddComponent<BoxCollider>();
        Renderer[] renderers = target.GetComponentsInChildren<Renderer>(true);
        if (renderers.Length == 0)
        {
            box.size = Vector3.one * 0.15f;
            return;
        }

        Bounds bounds = renderers[0].bounds;
        for (int i = 1; i < renderers.Length; i++) bounds.Encapsulate(renderers[i].bounds);
        Vector3 scale = target.transform.lossyScale;
        box.center = target.transform.InverseTransformPoint(bounds.center);
        box.size = new Vector3(
            scale.x == 0f ? 0.15f : Mathf.Max(0.15f, bounds.size.x / Mathf.Abs(scale.x)),
            scale.y == 0f ? 0.15f : Mathf.Max(0.15f, bounds.size.y / Mathf.Abs(scale.y)),
            scale.z == 0f ? 0.15f : Mathf.Max(0.15f, bounds.size.z / Mathf.Abs(scale.z)));
    }
}
