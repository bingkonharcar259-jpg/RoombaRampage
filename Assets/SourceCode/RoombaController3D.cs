using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[RequireComponent(typeof(Rigidbody), typeof(BoxCollider))]
public class RoombaController3D : MonoBehaviour
{
    private sealed class ElectricLedMaterial
    {
        public Renderer Renderer;
        public int MaterialIndex;
        public Material Material;
        public Material OriginalMaterial;
    }

    private static readonly Color ElectricLedColor = new Color(1f, 0.78f, 0.05f, 1f);

    [Header("Movement Settings")]
    [Min(0.01f)]
    public float moveSpeed = 0.2f;

    private Rigidbody rb;
    private BoxCollider boxCol;
    private GameManager gameManager;
    private readonly List<Bounds> floorCells = new List<Bounds>();
    private readonly HashSet<Transform> configuredFlowerPots = new HashSet<Transform>();
    private Collider[] obstacleColliders;
    private Renderer[] obstacleRenderers;
    private Vector3 targetPosition;
    private int currentCell = -1;
    private int targetCell = -1;
    private RoombaHazard pendingVent;
    private int pendingVentEntryCell = -1;
    private int pendingVentExitCell = -1;
    private Vector2Int pendingVentDirection;
    private Vector2Int activeDirection;
    private Vector2Int lastRequestedDirection;
    private Transform suppressedExitVent;
    private int suppressedExitCell = -1;
    private Quaternion initialRotation;
    private bool isMoving;
    private bool movementLocked;
    private bool frictionStopPending;
    private Vector2Int pendingForcedDirection;
    private Vector2Int pendingBounceDirection;
    private bool oneTileBouncePending;
    private float electricUntilTime;
    private float electricStartTime;
    private float nextElectricLedToggleTime;
    private bool electricEffectsActive;
    private bool electricLedLit;
    private readonly List<ElectricLedMaterial> electricLedMaterials =
        new List<ElectricLedMaterial>();

    private void Awake()
    {
        rb = GetComponent<Rigidbody>();
        boxCol = GetComponent<BoxCollider>();
        initialRotation = transform.rotation;

        rb.useGravity = false;
        rb.isKinematic = true;
        rb.interpolation = RigidbodyInterpolation.Interpolate;
        rb.constraints = RigidbodyConstraints.FreezeRotation | RigidbodyConstraints.FreezePositionY;
        CacheElectricLedMaterials();
    }

    private void Start()
    {
        gameManager = FindAnyObjectByType<GameManager>();
        RoombaHazard.ConfigureSceneObjects();
        ConfigureFlowerPotHazards();
        InvokeRepeating(nameof(ConfigureFlowerPotHazards), 1f, 1f);
        BuildFloorGrid();
        CacheObstacleBounds();

        if (floorCells.Count == 0)
        {
            Debug.LogError("RoombaController3D: No floorFull tile colliders were found; movement is disabled.", this);
            movementLocked = true;
            return;
        }

        if (!TryFindCell(rb.position, out currentCell))
        {
            Debug.LogError("RoombaController3D: The Roomba does not start over a floor tile; movement is disabled.", this);
            movementLocked = true;
            return;
        }

        Vector3 cellCenter = floorCells[currentCell].center;
        targetPosition = new Vector3(cellCenter.x, rb.position.y, cellCenter.z);
        rb.position = targetPosition;
        ConfigureCameraControls();
    }

    private void ConfigureCameraControls()
    {
        Camera mainCamera = Camera.main;
        if (mainCamera == null)
        {
            Debug.LogWarning("RoombaController3D: No active MainCamera was found; camera controls are disabled.", this);
            return;
        }

        TopDownCameraController cameraController = mainCamera.GetComponent<TopDownCameraController>();
        if (cameraController == null)
            cameraController = mainCamera.gameObject.AddComponent<TopDownCameraController>();

        cameraController.SetFocusTarget(transform);
    }

    private void Update()
    {
        if (gameManager != null && gameManager.IsGameEnded)
        {
            SetElectricEffectsActive(false);
            gameManager.SetElectricStatus(0f, 0f);
            return;
        }

        if (Time.timeScale <= 0f)
            return;

        UpdateElectricState();

        Vector2Int inputDirection = Vector2Int.zero;
        if (Input.GetKeyDown(KeyCode.W) || Input.GetKeyDown(KeyCode.UpArrow))
            inputDirection = Vector2Int.up;
        else if (Input.GetKeyDown(KeyCode.S) || Input.GetKeyDown(KeyCode.DownArrow))
            inputDirection = Vector2Int.down;
        else if (Input.GetKeyDown(KeyCode.A) || Input.GetKeyDown(KeyCode.LeftArrow))
            inputDirection = Vector2Int.left;
        else if (Input.GetKeyDown(KeyCode.D) || Input.GetKeyDown(KeyCode.RightArrow))
            inputDirection = Vector2Int.right;

        if (inputDirection != Vector2Int.zero && Time.time < electricUntilTime)
            inputDirection = -inputDirection;

        if (inputDirection != Vector2Int.zero && !movementLocked &&
            !isMoving && activeDirection == Vector2Int.zero)
        {
            lastRequestedDirection = inputDirection;
            activeDirection = inputDirection;
            if (TryMove(activeDirection, true))
            {
                if (gameManager != null)
                    gameManager.RegisterMove();
            }
            else
            {
                activeDirection = Vector2Int.zero;
            }
        }
    }

    private void FixedUpdate()
    {
        if (!isMoving || movementLocked)
            return;

        Vector3 nextPosition = Vector3.MoveTowards(rb.position, targetPosition, moveSpeed * Time.fixedDeltaTime);
        rb.MovePosition(nextPosition);

        if ((nextPosition - targetPosition).sqrMagnitude <= 0.00000001f)
        {
            rb.MovePosition(targetPosition);
            currentCell = targetCell;
            isMoving = false;
            if (suppressedExitVent != null && currentCell != suppressedExitCell)
                suppressedExitVent = null;

            ApplyFanForceForCurrentTile();
            ApplyBouncePadForceForCurrentTile();

            if (pendingVent != null)
            {
                if (currentCell == pendingVentEntryCell)
                {
                    RoombaHazard vent = pendingVent;
                    int exitCell = pendingVentExitCell;
                    Vector2Int direction = pendingVentDirection;
                    pendingVent = null;
                    pendingVentEntryCell = -1;
                    pendingVentExitCell = -1;
                    pendingVentDirection = Vector2Int.zero;
                    BeginVentTeleport(vent, exitCell, direction);
                    return;
                }

                pendingVent = null;
                pendingVentEntryCell = -1;
                pendingVentExitCell = -1;
                pendingVentDirection = Vector2Int.zero;
            }

            if (pendingForcedDirection != Vector2Int.zero)
            {
                Vector2Int forcedDirection = pendingForcedDirection;
                pendingForcedDirection = Vector2Int.zero;
                lastRequestedDirection = forcedDirection;
                activeDirection = forcedDirection;
                if (!TryMove(forcedDirection))
                    activeDirection = Vector2Int.zero;
                return;
            }

            if (pendingBounceDirection != Vector2Int.zero)
            {
                Vector2Int bounceDirection = pendingBounceDirection;
                pendingBounceDirection = Vector2Int.zero;
                oneTileBouncePending = true;
                lastRequestedDirection = bounceDirection;
                activeDirection = bounceDirection;
                if (!TryMove(bounceDirection))
                {
                    activeDirection = Vector2Int.zero;
                    oneTileBouncePending = false;
                }
                return;
            }

            if (oneTileBouncePending)
            {
                oneTileBouncePending = false;
                activeDirection = Vector2Int.zero;
            }

            if (frictionStopPending)
            {
                frictionStopPending = false;
                activeDirection = Vector2Int.zero;
            }
            else if (activeDirection != Vector2Int.zero &&
                !TryMove(activeDirection))
            {
                activeDirection = Vector2Int.zero;
            }
        }
    }

    public void ApplyElectricShock(float durationSeconds)
    {
        if (Time.time >= electricUntilTime)
            electricStartTime = Time.time;

        electricUntilTime = Mathf.Max(Time.time, electricUntilTime) + Mathf.Max(0f, durationSeconds);
        AudioManager.PlayElectricZap();
        SetElectricEffectsActive(true);
    }

    private void UpdateElectricState()
    {
        bool isElectrified = Time.time < electricUntilTime;
        if (isElectrified != electricEffectsActive)
            SetElectricEffectsActive(isElectrified);

        if (isElectrified && Time.unscaledTime >= nextElectricLedToggleTime)
        {
            electricLedLit = !electricLedLit;
            SetElectricLedMaterialsActive(electricLedLit);
            nextElectricLedToggleTime = Time.unscaledTime + 0.25f;
        }

        if (gameManager != null)
            gameManager.SetElectricStatus(
                isElectrified ? electricUntilTime - Time.time : 0f,
                isElectrified ? electricUntilTime - electricStartTime : 0f);
    }

    private void SetElectricEffectsActive(bool active)
    {
        if (electricEffectsActive == active)
            return;

        electricEffectsActive = active;
        electricLedLit = false;
        SetElectricLedMaterialsActive(false);
        nextElectricLedToggleTime = Time.unscaledTime + 0.25f;
        AudioManager.SetElectricState(active);
    }

    private void CacheElectricLedMaterials()
    {
        Renderer[] renderers = GetComponentsInChildren<Renderer>(true);
        for (int rendererIndex = 0; rendererIndex < renderers.Length; rendererIndex++)
        {
            Renderer renderer = renderers[rendererIndex];
            if (renderer == null)
                continue;

            MeshFilter meshFilter = renderer.GetComponent<MeshFilter>();
            SkinnedMeshRenderer skinnedRenderer = renderer as SkinnedMeshRenderer;
            string meshName = meshFilter != null && meshFilter.sharedMesh != null
                ? meshFilter.sharedMesh.name
                : skinnedRenderer != null && skinnedRenderer.sharedMesh != null
                    ? skinnedRenderer.sharedMesh.name
                    : string.Empty;
            bool rendererIsLed = IsElectricLedName(renderer.name) ||
                IsElectricLedName(renderer.transform.name) ||
                IsElectricLedName(meshName);

            Material[] materials = renderer.sharedMaterials;
            bool changedMaterials = false;
            for (int materialIndex = 0; materialIndex < materials.Length; materialIndex++)
            {
                Material source = materials[materialIndex];
                if (!rendererIsLed &&
                    (source == null || !IsElectricLedName(source.name)))
                    continue;

                Material ledMaterial = source != null
                    ? new Material(source)
                    : CreateElectricLedMaterial();
                if (ledMaterial == null)
                    continue;

                ledMaterial.name = source != null
                    ? source.name + " (Electric LED)"
                    : "Electric LED";
                string colorProperty = ledMaterial.HasProperty("_BaseColor")
                    ? "_BaseColor"
                    : ledMaterial.HasProperty("_Color")
                        ? "_Color"
                        : null;
                if (colorProperty != null)
                    ledMaterial.SetColor(colorProperty, ElectricLedColor);
                if (ledMaterial.HasProperty("_EmissionColor"))
                {
                    ledMaterial.SetColor("_EmissionColor", ElectricLedColor * 0.65f);
                    ledMaterial.EnableKeyword("_EMISSION");
                }
                electricLedMaterials.Add(new ElectricLedMaterial
                {
                    Renderer = renderer,
                    MaterialIndex = materialIndex,
                    Material = ledMaterial,
                    OriginalMaterial = source
                });
                materials[materialIndex] = null;
                changedMaterials = true;
            }

            if (changedMaterials)
                renderer.sharedMaterials = materials;
        }

        if (electricLedMaterials.Count == 0)
        {
            Debug.LogWarning(
                "RoombaController3D: No renderer or material named 'LEDs' was found; electric LED blinking is unavailable.",
                this);
        }
    }

    private static Material CreateElectricLedMaterial()
    {
        Shader shader = Shader.Find("Universal Render Pipeline/Lit");
        if (shader == null)
            shader = Shader.Find("Standard");
        return shader != null ? new Material(shader) : null;
    }

    private static bool IsElectricLedName(string value)
    {
        return !string.IsNullOrEmpty(value) &&
            value.IndexOf("LED", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private void SetElectricLedMaterialsActive(bool active)
    {
        for (int i = 0; i < electricLedMaterials.Count; i++)
        {
            ElectricLedMaterial led = electricLedMaterials[i];
            if (led.Material == null || led.Renderer == null)
                continue;

            Material[] materials = led.Renderer.sharedMaterials;
            if (led.MaterialIndex >= materials.Length)
                continue;

            Material materialToAssign = active ? led.Material : null;
            if (materials[led.MaterialIndex] != materialToAssign)
            {
                materials[led.MaterialIndex] = materialToAssign;
                led.Renderer.sharedMaterials = materials;
            }
        }
    }

    private void OnDestroy()
    {
        for (int i = 0; i < electricLedMaterials.Count; i++)
        {
            ElectricLedMaterial led = electricLedMaterials[i];
            if (led.Renderer != null)
            {
                Material[] materials = led.Renderer.sharedMaterials;
                if (led.MaterialIndex < materials.Length &&
                    (materials[led.MaterialIndex] == null ||
                     materials[led.MaterialIndex] == led.Material))
                {
                    materials[led.MaterialIndex] = led.OriginalMaterial;
                    led.Renderer.sharedMaterials = materials;
                }
            }

            Material material = led.Material;
            if (material != null)
                Destroy(material);
        }
    }

    public void RequestFrictionStop()
    {
        if (!movementLocked)
            frictionStopPending = true;
    }

    public void ApplyForcedDirection(Vector2Int direction)
    {
        if (movementLocked || direction == Vector2Int.zero)
            return;

        pendingForcedDirection = direction;
    }

    public bool ApplyBouncePadDirection(Vector2Int configuredDirection)
    {
        if (movementLocked || configuredDirection == Vector2Int.zero ||
            pendingBounceDirection != Vector2Int.zero || oneTileBouncePending)
            return false;

        if (activeDirection == -configuredDirection)
        {
            pendingBounceDirection = configuredDirection;
            return true;
        }

        return false;
    }

    private void ApplyFanForceForCurrentTile()
    {
        if (pendingForcedDirection != Vector2Int.zero || currentCell < 0)
            return;

        RoombaHazard[] hazards = FindObjectsByType<RoombaHazard>();
        for (int i = 0; i < hazards.Length; i++)
        {
            RoombaHazard hazard = hazards[i];
            if (hazard == null || hazard.Type != RoombaHazard.HazardType.Fan)
                continue;

            if (!TryFindCell(hazard.transform.position, out int hazardCell) ||
                hazardCell != currentCell)
                continue;

            ApplyForcedDirection(GetFanDirection(hazard));
            hazard.PlayFanActivationSound();
            return;
        }
    }

    private void ApplyBouncePadForceForCurrentTile()
    {
        if (pendingBounceDirection != Vector2Int.zero ||
            oneTileBouncePending ||
            currentCell < 0)
            return;

        RoombaHazard[] hazards = FindObjectsByType<RoombaHazard>();
        for (int i = 0; i < hazards.Length; i++)
        {
            RoombaHazard hazard = hazards[i];
            if (hazard == null || hazard.Type != RoombaHazard.HazardType.BouncePad)
                continue;

            if (!TryFindCell(hazard.transform.position, out int hazardCell) ||
                hazardCell != currentCell)
                continue;

            if (ApplyBouncePadDirection(GetFanDirection(hazard)))
                AudioManager.PlayBouncePad();
            return;
        }
    }

    private static Vector2Int GetFanDirection(RoombaHazard hazard)
    {
        return hazard.ForceDirection;
    }

    public bool TryTeleportThroughVent(RoombaHazard vent)
    {
        if (vent == null || movementLocked)
            return false;

        if (pendingVent != null)
            return pendingVent == vent;

        Vector2Int teleportDirection = activeDirection != Vector2Int.zero
            ? activeDirection
            : lastRequestedDirection;
        if (teleportDirection == Vector2Int.zero)
            return false;

        if (suppressedExitVent != null && currentCell == suppressedExitCell &&
            (IsSameOrNestedTransform(vent.transform, suppressedExitVent) ||
             (vent.entryVent != null && IsSameOrNestedTransform(vent.entryVent, suppressedExitVent))))
            return false;

        if (vent.entryVent == null || vent.exitVent == null)
        {
            Debug.LogError("RoombaController3D: Vent '" + vent.name + "' must reference both entryVent and exitVent.", vent);
            return false;
        }

        if (!TryFindCell(vent.entryVent.position, out int entryCell))
        {
            Debug.LogError("RoombaController3D: entryVent '" + vent.entryVent.name + "' is not positioned over a floor tile.", vent.entryVent);
            return false;
        }

        if (!TryFindCell(vent.exitVent.position, out int exitCell))
        {
            Debug.LogError("RoombaController3D: exitVent '" + vent.exitVent.name + "' is not positioned over a floor tile.", vent.exitVent);
            return false;
        }

        if (isMoving)
        {
            if (targetCell != entryCell)
                return false;

            pendingVent = vent;
            pendingVentEntryCell = entryCell;
            pendingVentExitCell = exitCell;
            pendingVentDirection = teleportDirection;
            return true;
        }

        if (currentCell != entryCell)
            return false;

        BeginVentTeleport(vent, exitCell, teleportDirection);
        return true;
    }

    private void BeginVentTeleport(RoombaHazard vent, int exitCell, Vector2Int direction)
    {
        Vector3 exitCenter = floorCells[exitCell].center;
        Vector3 destination = new Vector3(exitCenter.x, rb.position.y, exitCenter.z);
        movementLocked = true;
        activeDirection = direction;
        frictionStopPending = false;
        targetPosition = rb.position;
        StartCoroutine(CompleteVentTeleport(vent, exitCell, destination));
    }

    private IEnumerator CompleteVentTeleport(RoombaHazard vent, int exitCell, Vector3 destination)
    {
        if (vent.entryVent != null)
        {
            if (vent.teleportSound != null)
                AudioManager.PlaySfxClip(vent.teleportSound, vent.teleportSoundVolume);
            else
                AudioManager.PlayVent();
        }

        float duration = Mathf.Max(0f, vent.teleportDelaySeconds);
        if (duration > 0f)
            yield return new WaitForSeconds(duration);

        rb.position = destination;
        currentCell = exitCell;
        targetCell = exitCell;
        targetPosition = destination;
        suppressedExitVent = vent.exitVent;
        suppressedExitCell = exitCell;

        movementLocked = false;
        frictionStopPending = true;
        if (!TryMove(activeDirection))
        {
            frictionStopPending = false;
            activeDirection = Vector2Int.zero;
        }
    }

    private static bool IsSameOrNestedTransform(Transform first, Transform second)
    {
        return first == second || first.IsChildOf(second) || second.IsChildOf(first);
    }

    public void HandleVaseCollision()
    {
        if (movementLocked)
            return;

        movementLocked = true;
        isMoving = false;
        activeDirection = Vector2Int.zero;
        AudioManager.PlayVaseHit();

        if (gameManager != null)
            gameManager.LoseGame();
        else
            Debug.LogError("RoombaController3D: A vase was hit, but no GameManager was found to end the level.", this);
    }

    private void ConfigureFlowerPotHazards()
    {
        Transform[] sceneTransforms = FindObjectsByType<Transform>();
        for (int i = 0; i < sceneTransforms.Length; i++)
        {
            Transform pot = sceneTransforms[i];
            if (!IsFlowerPotName(pot.name) || configuredFlowerPots.Contains(pot) ||
                HasFlowerPotAncestor(pot))
                continue;

            Renderer[] renderers = pot.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0)
            {
                Debug.LogError("RoombaController3D: Flower pot '" + pot.name + "' has no renderers for sizing its trigger.", pot);
                configuredFlowerPots.Add(pot);
                continue;
            }

            if (!ConfigureTriggerBounds(pot, pot.GetComponent<BoxCollider>(), renderers))
            {
                configuredFlowerPots.Add(pot);
                continue;
            }

            BoxCollider trigger = pot.GetComponent<BoxCollider>();
            if (trigger == null)
                trigger = pot.gameObject.AddComponent<BoxCollider>();
            trigger.isTrigger = true;

            RoombaHazard hazard = pot.GetComponent<RoombaHazard>();
            if (hazard == null)
                hazard = pot.gameObject.AddComponent<RoombaHazard>();
            hazard.SetHazardType(RoombaHazard.HazardType.BreakableVase);
            configuredFlowerPots.Add(pot);
        }
    }

    private static bool IsFlowerPotName(string objectName)
    {
        return objectName.IndexOf("pottedPlant", StringComparison.OrdinalIgnoreCase) >= 0 ||
            objectName.IndexOf("flowerPot", StringComparison.OrdinalIgnoreCase) >= 0 ||
            objectName.IndexOf("plantPot", StringComparison.OrdinalIgnoreCase) >= 0 ||
            objectName.IndexOf("plantSmall1", StringComparison.OrdinalIgnoreCase) >= 0 ||
            objectName.IndexOf("vase", StringComparison.OrdinalIgnoreCase) >= 0;
    }

    private static bool HasFlowerPotAncestor(Transform candidate)
    {
        for (Transform parent = candidate.parent; parent != null; parent = parent.parent)
        {
            if (IsFlowerPotName(parent.name))
                return true;
        }

        return false;
    }

    private static bool ConfigureTriggerBounds(Transform root, BoxCollider trigger, Renderer[] renderers)
    {
        Bounds localBounds = default;
        bool hasBounds = false;

        for (int i = 0; i < renderers.Length; i++)
        {
            Renderer renderer = renderers[i];
            if (renderer == null || !renderer.enabled)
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
                    localBounds = new Bounds(localPoint, Vector3.zero);
                    hasBounds = true;
                }
                else
                {
                    localBounds.Encapsulate(localPoint);
                }
            }
        }

        if (!hasBounds)
            return false;

        if (trigger == null)
            trigger = root.gameObject.AddComponent<BoxCollider>();
        trigger.center = localBounds.center;
        trigger.size = localBounds.size;
        trigger.isTrigger = true;
        return true;
    }

    private void BuildFloorGrid()
    {
        BoxCollider[] colliders = FindObjectsByType<BoxCollider>();
        List<BoxCollider> tiles = new List<BoxCollider>();

        for (int i = 0; i < colliders.Length; i++)
        {
            BoxCollider candidate = colliders[i];
            if (candidate == boxCol || !candidate.enabled || !candidate.gameObject.activeInHierarchy ||
                !candidate.gameObject.name.StartsWith("floorFull", StringComparison.OrdinalIgnoreCase))
                continue;

            Bounds bounds = candidate.bounds;
            if (bounds.size.x <= 0f || bounds.size.z <= 0f ||
                Mathf.Abs(bounds.size.x - bounds.size.z) > Mathf.Max(bounds.size.x, bounds.size.z) * 0.1f)
                continue;

            tiles.Add(candidate);
        }

        if (tiles.Count == 0)
            return;

        for (int i = 0; i < tiles.Count; i++)
            floorCells.Add(tiles[i].bounds);
    }

    private void CacheObstacleBounds()
    {
        Collider[] colliders = FindObjectsByType<Collider>();
        List<Collider> obstacles = new List<Collider>();
        HashSet<Transform> rootsWithColliders = new HashSet<Transform>();

        for (int i = 0; i < colliders.Length; i++)
        {
            Collider candidate = colliders[i];
            Transform obstacleRoot = FindBlockingPropRoot(candidate.transform);
            if (candidate.transform == transform || candidate.transform.IsChildOf(transform) ||
                candidate.isTrigger || !candidate.enabled ||
                !candidate.gameObject.activeInHierarchy || IsFloorObject(candidate.transform) ||
                IsPickupOrDock(candidate.transform))
                continue;

            obstacles.Add(candidate);
            if (obstacleRoot != null)
                rootsWithColliders.Add(obstacleRoot);
        }

        Renderer[] renderers = FindObjectsByType<Renderer>();
        List<Renderer> renderersWithoutColliders = new List<Renderer>();

        for (int i = 0; i < renderers.Length; i++)
        {
            Renderer candidate = renderers[i];
            if (!candidate.enabled || !candidate.gameObject.activeInHierarchy)
                continue;

            Transform obstacleRoot = FindBlockingPropRoot(candidate.transform);
            if (obstacleRoot != null && !rootsWithColliders.Contains(obstacleRoot))
                renderersWithoutColliders.Add(candidate);
        }

        obstacleColliders = obstacles.ToArray();
        obstacleRenderers = renderersWithoutColliders.ToArray();
        if (obstacleColliders.Length == 0 && obstacleRenderers.Length == 0)
            Debug.LogError("RoombaController3D: No wall, bed, or cabinet obstacles were found; obstacle blocking cannot be guaranteed.", this);
    }

    private static Transform FindBlockingPropRoot(Transform candidate)
    {
        for (Transform current = candidate; current != null; current = current.parent)
        {
            if (IsFlowerPotName(current.name))
                return null;

            if (IsNamedBlockingProp(current.gameObject.name))
                return current;
        }

        return null;
    }

    private static bool IsNamedBlockingProp(string objectName)
    {
        return objectName.StartsWith("wall", StringComparison.OrdinalIgnoreCase) ||
            objectName.StartsWith("rebuilt perimeter", StringComparison.OrdinalIgnoreCase) ||
            objectName.StartsWith("bed", StringComparison.OrdinalIgnoreCase) ||
            objectName.StartsWith("desk", StringComparison.OrdinalIgnoreCase) ||
            objectName.IndexOf("cabinet", StringComparison.OrdinalIgnoreCase) >= 0 ||
            objectName.IndexOf("bathroom", StringComparison.OrdinalIgnoreCase) >= 0 ||
            objectName.IndexOf("sink", StringComparison.OrdinalIgnoreCase) >= 0 ||
            objectName.IndexOf("vanity", StringComparison.OrdinalIgnoreCase) >= 0 ||
            objectName.StartsWith("wardrobe", StringComparison.OrdinalIgnoreCase) ||
            objectName.StartsWith("cupboard", StringComparison.OrdinalIgnoreCase) ||
            objectName.StartsWith("closet", StringComparison.OrdinalIgnoreCase) ||
            objectName.StartsWith("dresser", StringComparison.OrdinalIgnoreCase) ||
            objectName.StartsWith("chest", StringComparison.OrdinalIgnoreCase) ||
            objectName.StartsWith("nightstand", StringComparison.OrdinalIgnoreCase) ||
            objectName.StartsWith("sideTable", StringComparison.OrdinalIgnoreCase);
    }

    private static bool IsFloorObject(Transform candidate)
    {
        for (Transform current = candidate; current != null; current = current.parent)
        {
            if (current.gameObject.name.StartsWith("floor", StringComparison.OrdinalIgnoreCase))
                return true;
        }

        return false;
    }

    private static bool IsPickupOrDock(Transform candidate)
    {
        for (Transform current = candidate; current != null; current = current.parent)
        {
            string tag = current.gameObject.tag;
            if (tag == "Trash" || tag == "Dock")
                return true;
        }

        return false;
    }

    private bool TryFindCell(Vector3 position, out int cell)
    {
        cell = -1;
        float closestDistance = float.PositiveInfinity;

        for (int i = 0; i < floorCells.Count; i++)
        {
            Bounds tileBounds = floorCells[i];
            if (position.x < tileBounds.min.x || position.x > tileBounds.max.x ||
                position.z < tileBounds.min.z || position.z > tileBounds.max.z)
                continue;

            Vector3 offset = position - tileBounds.center;
            float distance = offset.x * offset.x + offset.z * offset.z;
            if (distance < closestDistance)
            {
                closestDistance = distance;
                cell = i;
            }
        }

        return cell >= 0;
    }

    private bool TryMove(Vector2Int direction, bool logFailure = false)
    {
        if (moveSpeed <= 0f || currentCell < 0 || currentCell >= floorCells.Count)
        {
            if (logFailure)
                Debug.LogWarning("RoombaController3D: Cannot move because speed is zero or the current floor cell is invalid.", this);
            return false;
        }

        int nextCell = TryFindNeighborCell(currentCell, direction);
        if (nextCell < 0)
        {
            if (logFailure)
                Debug.LogWarning("RoombaController3D: No adjacent floor tile was found in direction " +
                    direction + " from " + floorCells[currentCell].center + ".", this);
            return false;
        }

        Vector3 center = floorCells[nextCell].center;
        Vector3 destination = new Vector3(center.x, rb.position.y, center.z);
        if (!IsFootprintOnTile(destination))
        {
            if (logFailure)
                Debug.LogWarning("RoombaController3D: The Roomba footprint would not fit on the destination floor tile.", this);
            return false;
        }

        if (IsBlockedByObstacle(rb.position, destination))
        {
            AudioManager.PlayWallHit();
            if (logFailure)
                Debug.LogWarning("RoombaController3D: An obstacle collider blocks the path to the next floor tile.", this);
            return false;
        }

        targetCell = nextCell;
        targetPosition = destination;
        float yaw = Mathf.Atan2(direction.x, direction.y) * Mathf.Rad2Deg;
        rb.MoveRotation(Quaternion.AngleAxis(yaw, Vector3.up) * initialRotation);
        isMoving = true;
        AudioManager.PlayVacuumStep();
        return true;
    }

    private int TryFindNeighborCell(int sourceCell, Vector2Int direction)
    {
        Bounds source = floorCells[sourceCell];
        bool alongX = direction.x != 0;
        float sourceExtent = alongX ? source.extents.x : source.extents.z;
        float gapTolerance = Mathf.Max(sourceExtent * 0.75f, 0.01f);
        float closestDistance = float.PositiveInfinity;
        int closestCell = -1;

        for (int i = 0; i < floorCells.Count; i++)
        {
            if (i == sourceCell)
                continue;

            Bounds candidate = floorCells[i];
            float gap;
            float perpendicularOffset;
            float perpendicularTolerance;

            if (alongX)
            {
                gap = direction.x > 0
                    ? candidate.min.x - source.max.x
                    : source.min.x - candidate.max.x;
                perpendicularOffset = candidate.center.z - source.center.z;
                perpendicularTolerance = Mathf.Max(source.extents.z, candidate.extents.z);
            }
            else
            {
                gap = direction.y > 0
                    ? candidate.min.z - source.max.z
                    : source.min.z - candidate.max.z;
                perpendicularOffset = candidate.center.x - source.center.x;
                perpendicularTolerance = Mathf.Max(source.extents.x, candidate.extents.x);
            }

            if (gap < -gapTolerance || gap > gapTolerance ||
                Mathf.Abs(perpendicularOffset) > perpendicularTolerance)
                continue;

            float distance = gap * gap + perpendicularOffset * perpendicularOffset;
            if (distance < closestDistance)
            {
                closestDistance = distance;
                closestCell = i;
            }
        }

        return closestCell;
    }

    private bool IsFootprintOnTile(Vector3 position)
    {
        Vector3 colliderOffset = boxCol.bounds.center - rb.position;
        Vector3 center = position + colliderOffset;
        Vector3 extents = boxCol.bounds.extents;

        for (int i = 0; i < floorCells.Count; i++)
        {
            Bounds tileBounds = floorCells[i];
            if (center.x - extents.x >= tileBounds.min.x &&
                center.x + extents.x <= tileBounds.max.x &&
                center.z - extents.z >= tileBounds.min.z &&
                center.z + extents.z <= tileBounds.max.z)
                return true;
        }

        return false;
    }

    private bool IsBlockedByObstacle(Vector3 start, Vector3 destination)
    {
        Vector3 colliderOffset = boxCol.bounds.center - rb.position;
        Vector3 startCenter = start + colliderOffset;
        Vector3 destinationCenter = destination + colliderOffset;
        Vector3 extents = boxCol.bounds.extents;
        Bounds sweptBounds = new Bounds(
            (startCenter + destinationCenter) * 0.5f,
            new Vector3(
                Mathf.Abs(destinationCenter.x - startCenter.x) + extents.x * 2f,
                extents.y * 2f,
                Mathf.Abs(destinationCenter.z - startCenter.z) + extents.z * 2f));

        for (int i = 0; i < obstacleColliders.Length; i++)
        {
            Collider obstacle = obstacleColliders[i];
            if (obstacle != null && obstacle.enabled && !obstacle.isTrigger &&
                obstacle.gameObject.activeInHierarchy && OverlapsHorizontally(sweptBounds, obstacle.bounds))
                return true;
        }

        for (int i = 0; i < obstacleRenderers.Length; i++)
        {
            Renderer obstacle = obstacleRenderers[i];
            if (obstacle == null || !obstacle.enabled || !obstacle.gameObject.activeInHierarchy)
                continue;

            if (OverlapsHorizontally(sweptBounds, obstacle.bounds))
                return true;
        }

        return false;
    }

    private static bool OverlapsHorizontally(Bounds first, Bounds second)
    {
        return first.min.x < second.max.x &&
            first.max.x > second.min.x &&
            first.min.z < second.max.z &&
            first.max.z > second.min.z;
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Trash") && RoombaHazard.IsBearObject(other.transform))
        {
            if (gameManager != null)
                gameManager.CollectBear();
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Trash"))
        {
            if (gameManager != null)
                gameManager.CollectTrash();
            Destroy(other.gameObject);
        }
        else if (other.CompareTag("Dock"))
        {
            movementLocked = true;
            isMoving = false;
            activeDirection = Vector2Int.zero;
            frictionStopPending = false;
            if (gameManager != null)
                gameManager.WinGame();
            else
                Debug.LogError("RoombaController3D: The pillow was reached, but no GameManager was found to show the win screen.", this);
        }
    }
}
