using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(BoxCollider))]
public class RoombaHazard : MonoBehaviour
{
    public static void ConfigureSceneObjects()
    {
        Transform[] sceneTransforms = UnityEngine.Object.FindObjectsByType<Transform>();
        for (int i = 0; i < sceneTransforms.Length; i++)
        {
            Transform candidate = sceneTransforms[i];
            if (!candidate.gameObject.activeInHierarchy || HasMatchingAncestor(candidate))
                continue;

            if (candidate.name.IndexOf("rug", StringComparison.OrdinalIgnoreCase) >= 0)
                ConfigureTriggerObject(candidate, "Untagged", HazardType.FrictionMat);
            else if (IsFanName(candidate.name))
                ConfigureTriggerObject(candidate, "Untagged", HazardType.Fan);
            else if (IsBouncePadName(candidate.name))
                ConfigureTriggerObject(candidate, "Untagged", HazardType.BouncePad);
            else if (IsPuddleName(candidate.name))
                ConfigureTriggerObject(candidate, "Untagged", HazardType.ElectricPuddle);
            else if (IsAssetInstanceName(candidate.name, "pillow"))
                ConfigureTriggerObject(candidate, "Dock", null);
            else if (IsAssetInstanceName(candidate.name, "bear"))
                ConfigureTriggerObject(candidate, "Trash", null);
        }
    }

    private static bool HasMatchingAncestor(Transform candidate)
    {
        for (Transform parent = candidate.parent; parent != null; parent = parent.parent)
        {
            if (IsClassifiedObjectName(parent.name))
                return true;
        }

        return false;
    }

    private static bool IsClassifiedObjectName(string objectName)
    {
        return objectName.IndexOf("rug", StringComparison.OrdinalIgnoreCase) >= 0 ||
            IsFanName(objectName) ||
            IsBouncePadName(objectName) ||
            IsPuddleName(objectName) ||
            IsAssetInstanceName(objectName, "pillow") ||
            IsAssetInstanceName(objectName, "bear");
    }

    private static bool IsFanName(string objectName)
    {
        return objectName.IndexOf("fan", StringComparison.OrdinalIgnoreCase) >= 0 ||
            objectName.IndexOf("wind", StringComparison.OrdinalIgnoreCase) >= 0 ||
            objectName.IndexOf("airvent", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private static bool IsBouncePadName(string objectName)
    {
        return objectName.IndexOf("bouncepad", StringComparison.OrdinalIgnoreCase) >= 0 ||
            objectName.IndexOf("bounce pad", StringComparison.OrdinalIgnoreCase) >= 0 ||
            objectName.IndexOf("bumper", StringComparison.OrdinalIgnoreCase) >= 0 ||
            objectName.IndexOf("trampoline", StringComparison.OrdinalIgnoreCase) >= 0 ||
            objectName.IndexOf("spring pad", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private static bool IsPuddleName(string objectName)
    {
        return objectName.IndexOf("puddle", StringComparison.OrdinalIgnoreCase) >= 0 ||
            (objectName.IndexOf("water", StringComparison.OrdinalIgnoreCase) >= 0 &&
             objectName.IndexOf("spill", StringComparison.OrdinalIgnoreCase) >= 0) ||
            (objectName.IndexOf("wet", StringComparison.OrdinalIgnoreCase) >= 0 &&
             objectName.IndexOf("floor", StringComparison.OrdinalIgnoreCase) >= 0);
    }

    private static bool IsAssetInstanceName(string objectName, string assetName)
    {
        if (string.Equals(objectName, assetName, StringComparison.OrdinalIgnoreCase))
            return true;

        string duplicatePrefix = assetName + " (";
        if (!objectName.StartsWith(duplicatePrefix, StringComparison.OrdinalIgnoreCase) ||
            !objectName.EndsWith(")", StringComparison.Ordinal))
            return false;

        string instanceNumber = objectName.Substring(duplicatePrefix.Length, objectName.Length - duplicatePrefix.Length - 1);
        if (instanceNumber.Length == 0)
            return false;

        for (int i = 0; i < instanceNumber.Length; i++)
        {
            if (instanceNumber[i] < '0' || instanceNumber[i] > '9')
                return false;
        }

        return true;
    }

    public static bool IsBearObject(Transform candidate)
    {
        for (Transform current = candidate; current != null; current = current.parent)
        {
            if (IsAssetInstanceName(current.name, "bear"))
                return true;
        }

        return false;
    }

    private static void ConfigureTriggerObject(Transform root, string tag, HazardType? hazardType)
    {
        Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
        if (!TryGetLocalBounds(root, renderers, out Bounds localBounds))
        {
            Debug.LogError("RoombaHazard: Cannot size trigger for '" + root.name + "' because it has no enabled renderers.", root);
            return;
        }

        BoxCollider trigger = root.GetComponent<BoxCollider>();
        if (trigger == null)
            trigger = root.gameObject.AddComponent<BoxCollider>();

        trigger.center = localBounds.center;
        trigger.size = localBounds.size;
        trigger.isTrigger = true;
        root.gameObject.tag = tag;

        if (hazardType.HasValue)
        {
            RoombaHazard hazard = root.GetComponent<RoombaHazard>();
            if (hazard == null)
                hazard = root.gameObject.AddComponent<RoombaHazard>();
            hazard.SetHazardType(hazardType.Value);
        }
    }

    private static bool TryGetLocalBounds(Transform root, Renderer[] renderers, out Bounds bounds)
    {
        bounds = default;
        bool hasBounds = false;

        for (int i = 0; i < renderers.Length; i++)
        {
            Renderer renderer = renderers[i];
            if (renderer == null || !renderer.enabled || !renderer.gameObject.activeInHierarchy)
                continue;

            Bounds worldBounds = renderer.bounds;
            for (int corner = 0; corner < 8; corner++)
            {
                Vector3 worldPoint = new Vector3(
                    (corner & 1) == 0 ? worldBounds.min.x : worldBounds.max.x,
                    (corner & 2) == 0 ? worldBounds.min.y : worldBounds.max.y,
                    (corner & 4) == 0 ? worldBounds.min.z : worldBounds.max.z);
                Vector3 localPoint = root.InverseTransformPoint(worldPoint);

                if (!hasBounds)
                {
                    bounds = new Bounds(localPoint, Vector3.zero);
                    hasBounds = true;
                }
                else
                {
                    bounds.Encapsulate(localPoint);
                }
            }
        }

        return hasBounds;
    }

    public enum HazardType
    {
        FrictionMat,
        BreakableVase,
        Vent,
        HiddenButton,
        ElectricPuddle,
        Fan,
        BouncePad
    }

    [Tooltip("FrictionMat pauses at the tile center. ElectricPuddle inverts controls for 20 seconds, then adds 10 seconds per re-entry. BreakableVase ends the level. Vent teleports to exitVent. HiddenButton opens its linked door. Fan forcibly changes the next movement direction. BouncePad reverses by one tile only when approached along its configured direction.")]
    [SerializeField] private HazardType hazardType = HazardType.BreakableVase;

    public HazardType Type => hazardType;
    public Vector2Int ForceDirection
    {
        get
        {
            switch (forcedDirection)
            {
                case FanDirection.Up:
                    return Vector2Int.up;
                case FanDirection.Down:
                    return Vector2Int.down;
                case FanDirection.Left:
                    return Vector2Int.left;
                default:
                    return Vector2Int.right;
            }
        }
    }

    [Header("Fan / Bounce Pad")]
    [Tooltip("Direction the fan pushes or the bounce pad compares against the Roomba's entry direction.")]
    public FanDirection forcedDirection = FanDirection.Right;
    [Tooltip("Optional custom wind sound. Leave empty to use the built-in short fan sound.")]
    public AudioClip fanSound;
    [Range(0f, 1f)]
    public float fanSoundVolume = 0.8f;

    public enum FanDirection
    {
        Up,
        Down,
        Left,
        Right
    }

    [Header("Vent Pair (set in the Inspector for each entry)")]
    [Tooltip("The entry portal associated with this vent hazard.")]
    public Transform entryVent;
    [Tooltip("The destination portal associated with this entry.")]
    public Transform exitVent;
    [Min(0f)]
    [Tooltip("Time spent animating at the entry before teleporting.")]
    public float teleportDelaySeconds = 1f;
    [Tooltip("Optional sound played at the entry when the vent activates.")]
    public AudioClip teleportSound;
    [Range(0f, 1f)]
    public float teleportSoundVolume = 1f;

    [Header("Hidden Button")]
    [Tooltip("Leave empty to use this object as the button.")]
    public Transform hiddenButton;
    public Transform hiddenDoor;
    public Transform hiddenWallDoor;
    [Min(0f)]
    [Tooltip("Distance the button moves down when pressed.")]
    public float hiddenButtonPressDepth = 0.007f;
    [Min(0f)]
    [Tooltip("Duration of the hidden door's 90-degree opening rotation.")]
    public float hiddenDoorOpenDurationSeconds = 1f;
    public AudioClip hiddenButtonPressSound;
    [Range(0f, 1f)]
    public float hiddenButtonSoundVolume = 1f;
    public AudioClip hiddenDoorOpenSound;
    [Range(0f, 1f)]
    public float hiddenDoorSoundVolume = 1f;

    private bool hasTriggered;
    private bool ventActivationPending;
    private bool hiddenButtonTriggered;
    private int puddleEntryCount;
    private readonly Dictionary<RoombaController3D, int> puddleContacts =
        new Dictionary<RoombaController3D, int>();

    private void Awake()
    {
        GetComponent<BoxCollider>().isTrigger = true;
    }

    public void SetHazardType(HazardType type)
    {
        hazardType = type;
    }

    private void OnTriggerEnter(Collider other)
    {
        HandleTrigger(other);
    }

    private void OnTriggerStay(Collider other)
    {
        if (hazardType == HazardType.Vent)
            HandleTrigger(other);
    }

    private void OnTriggerExit(Collider other)
    {
        if (hazardType == HazardType.Vent &&
            other.GetComponentInParent<RoombaController3D>() != null)
            ventActivationPending = false;

        if (hazardType == HazardType.ElectricPuddle)
        {
            RoombaController3D roomba = other.GetComponentInParent<RoombaController3D>();
            if (roomba != null && puddleContacts.TryGetValue(roomba, out int contactCount))
            {
                if (contactCount <= 1)
                    puddleContacts.Remove(roomba);
                else
                    puddleContacts[roomba] = contactCount - 1;
            }
        }
    }

    private void HandleTrigger(Collider other)
    {
        RoombaController3D roomba = other.GetComponentInParent<RoombaController3D>();
        if (roomba == null || (hazardType == HazardType.BreakableVase && hasTriggered))
            return;

        if (hazardType == HazardType.ElectricPuddle)
        {
            int contactCount = puddleContacts.TryGetValue(roomba, out int currentContacts)
                ? currentContacts
                : 0;
            puddleContacts[roomba] = contactCount + 1;
            if (contactCount == 0)
            {
                puddleEntryCount++;
                roomba.ApplyElectricShock(puddleEntryCount == 1 ? 20f : 10f);
            }
            return;
        }

        if (hazardType == HazardType.FrictionMat)
        {
            AudioManager.PlayFrictionMat();
            roomba.RequestFrictionStop();
            return;
        }

        if (hazardType == HazardType.Fan)
        {
            roomba.ApplyForcedDirection(GetForcedDirection());
            PlayFanActivationSound();
            return;
        }

        if (hazardType == HazardType.BouncePad)
            return;

        if (hazardType == HazardType.Vent)
        {
            if (!ventActivationPending && roomba.TryTeleportThroughVent(this))
                ventActivationPending = true;
            return;
        }

        if (hazardType == HazardType.HiddenButton)
        {
            ActivateHiddenButton();
            return;
        }

        hasTriggered = true;
        roomba.HandleVaseCollision();
        Destroy(gameObject);
    }

    private Vector2Int GetForcedDirection()
    {
        switch (forcedDirection)
        {
            case FanDirection.Up:
                return Vector2Int.up;
            case FanDirection.Down:
                return Vector2Int.down;
            case FanDirection.Left:
                return Vector2Int.left;
            default:
                return Vector2Int.right;
        }
    }

    public void PlayFanActivationSound()
    {
        if (fanSound != null)
            AudioManager.PlaySfxClip(fanSound, fanSoundVolume);
        else
            AudioManager.PlayFanWind();
    }

    private void ActivateHiddenButton()
    {
        if (hiddenButtonTriggered)
            return;

        if (hiddenDoor == null || hiddenWallDoor == null)
        {
            Debug.LogError("RoombaHazard: HiddenButton '" + name + "' must reference both hiddenDoor and hiddenWallDoor.", this);
            return;
        }

        hiddenButtonTriggered = true;
        Transform button = hiddenButton != null ? hiddenButton : transform;
        Vector3 buttonPosition = button.localPosition;
        button.localPosition = new Vector3(
            buttonPosition.x,
            buttonPosition.y - Mathf.Max(0f, hiddenButtonPressDepth),
            buttonPosition.z);

        if (!DisableBoxColliders(hiddenDoor))
            Debug.LogWarning("RoombaHazard: No BoxCollider was found on hiddenDoor '" + hiddenDoor.name + "'.", hiddenDoor);
        if (!DisableBoxColliders(hiddenWallDoor))
            Debug.LogWarning("RoombaHazard: No BoxCollider was found on hiddenWallDoor '" + hiddenWallDoor.name + "'.", hiddenWallDoor);

        if (hiddenButtonPressSound != null)
            AudioManager.PlaySfxClip(hiddenButtonPressSound, hiddenButtonSoundVolume);
        else
            Debug.LogWarning("RoombaHazard: No button press sound is assigned for '" + name + "'.", this);

        if (hiddenDoorOpenSound != null)
            AudioManager.PlaySfxClip(hiddenDoorOpenSound, hiddenDoorSoundVolume);
        else
            Debug.LogWarning("RoombaHazard: No door opening sound is assigned for '" + name + "'.", this);

        StartCoroutine(OpenHiddenDoor());
    }

    private static bool DisableBoxColliders(Transform root)
    {
        BoxCollider[] colliders = root.GetComponentsInChildren<BoxCollider>(true);
        for (int i = 0; i < colliders.Length; i++)
            colliders[i].enabled = false;

        return colliders.Length > 0;
    }

    private IEnumerator OpenHiddenDoor()
    {
        Quaternion startRotation = hiddenDoor.localRotation;
        Quaternion endRotation = startRotation * Quaternion.Euler(0f, 90f, 0f);
        float duration = Mathf.Max(0f, hiddenDoorOpenDurationSeconds);
        if (duration <= 0f)
        {
            hiddenDoor.localRotation = endRotation;
            yield break;
        }

        float elapsed = 0f;
        while (elapsed < duration)
        {
            elapsed += Time.deltaTime;
            hiddenDoor.localRotation = Quaternion.Slerp(startRotation, endRotation, Mathf.Clamp01(elapsed / duration));
            yield return null;
        }

        hiddenDoor.localRotation = endRotation;
    }
}
