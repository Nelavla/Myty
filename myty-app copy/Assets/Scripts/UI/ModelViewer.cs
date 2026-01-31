using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

/// <summary>
/// Displays a 3D model in UI using a RenderTexture.
/// Supports rotation via drag gestures.
/// </summary>
public class ModelViewer : MonoBehaviour, IDragHandler, IBeginDragHandler
{
    [Header("Render Setup")]
    [SerializeField] private RawImage displayImage;
    [SerializeField] private Vector2Int renderTextureSize = new Vector2Int(512, 512);

    [Header("Model Settings")]
    [SerializeField] private Vector3 modelOffset = new Vector3(0, 0, 0);
    [SerializeField] private float modelScale = 1f;
    [SerializeField] private float cameraDistance = 2f;
    [SerializeField] private float cameraHeight = 0.5f;

    [Header("Rotation")]
    [SerializeField] private bool allowRotation = true;
    [SerializeField] private float rotationSpeed = 0.5f;
    [SerializeField] private bool autoRotate = true;
    [SerializeField] private float autoRotateSpeed = 20f;

    [Header("Lighting")]
    [SerializeField] private Color ambientColor = new Color(0.3f, 0.3f, 0.35f);
    [SerializeField] private Color lightColor = Color.white;
    [SerializeField] private float lightIntensity = 1f;

    private RenderTexture _renderTexture;
    private Camera _modelCamera;
    private Light _modelLight;
    private GameObject _modelContainer;
    private GameObject _currentModel;
    private GameObject _modelPivot; // Parent for position locking
    private float _currentRotationY;
    private bool _isDragging;
    private bool _lockPosition;
    private Vector3 _lockedPosition;
    private Vector2 _lastDisplaySize;

    private void Awake()
    {
        SetupRenderSystem();
    }

    private void OnEnable()
    {
        // Ensure render system exists when enabled
        if (_modelContainer == null)
        {
            SetupRenderSystem();
        }
    }

    private void OnDestroy()
    {
        CleanupRenderSystem();
    }

    private void Update()
    {
        if (_currentModel != null)
        {
            if (autoRotate && !_isDragging)
            {
                _currentRotationY += autoRotateSpeed * Time.deltaTime;
                UpdateModelRotation();
            }

            // Lock position if enabled (fixes root motion drift)
            if (_lockPosition && _modelPivot != null)
            {
                _modelPivot.transform.localPosition = _lockedPosition;
            }
        }

        // Check if display size changed and update RenderTexture to match aspect ratio
        if (displayImage != null)
        {
            Vector2 currentSize = displayImage.rectTransform.rect.size;
            if (currentSize.x > 0 && currentSize.y > 0 && currentSize != _lastDisplaySize)
            {
                UpdateRenderTextureSize(currentSize);
                _lastDisplaySize = currentSize;
            }
        }
    }

    private void UpdateRenderTextureSize(Vector2 displaySize)
    {
        // Calculate new texture size maintaining aspect ratio
        int width = Mathf.Max(128, Mathf.RoundToInt(displaySize.x));
        int height = Mathf.Max(128, Mathf.RoundToInt(displaySize.y));

        // Cap at reasonable max size
        int maxSize = 1024;
        if (width > maxSize || height > maxSize)
        {
            float ratio = Mathf.Min((float)maxSize / width, (float)maxSize / height);
            width = Mathf.RoundToInt(width * ratio);
            height = Mathf.RoundToInt(height * ratio);
        }

        // Only recreate if size actually changed significantly
        if (_renderTexture != null &&
            Mathf.Abs(_renderTexture.width - width) < 10 &&
            Mathf.Abs(_renderTexture.height - height) < 10)
        {
            return;
        }

        // Release old texture
        if (_renderTexture != null)
        {
            if (_modelCamera != null)
                _modelCamera.targetTexture = null;
            _renderTexture.Release();
            Destroy(_renderTexture);
        }

        // Create new texture with correct aspect ratio
        _renderTexture = new RenderTexture(width, height, 32, RenderTextureFormat.ARGB32);
        _renderTexture.antiAliasing = 1;
        _renderTexture.useMipMap = false;
        _renderTexture.autoGenerateMips = false;
        _renderTexture.Create();

        // Assign to camera and display
        if (_modelCamera != null)
            _modelCamera.targetTexture = _renderTexture;
        if (displayImage != null)
            displayImage.texture = _renderTexture;

        Debug.Log($"[ModelViewer] RenderTexture resized to {width}x{height}");
    }

    private void SetupRenderSystem()
    {
        Debug.Log("[ModelViewer] Setting up render system...");

        // Create render texture with URP-compatible settings
        _renderTexture = new RenderTexture(renderTextureSize.x, renderTextureSize.y, 32, RenderTextureFormat.ARGB32);
        _renderTexture.antiAliasing = 1;
        _renderTexture.useMipMap = false;
        _renderTexture.autoGenerateMips = false;
        _renderTexture.Create();

        Debug.Log($"[ModelViewer] RenderTexture created: {_renderTexture.width}x{_renderTexture.height}, format: {_renderTexture.format}, created: {_renderTexture.IsCreated()}");

        if (displayImage != null)
        {
            displayImage.texture = _renderTexture;
            Debug.Log("[ModelViewer] RenderTexture assigned to displayImage");
        }
        else
        {
            Debug.LogError("[ModelViewer] displayImage is NULL! Assign it in the inspector.");
        }

        // Create container for model and camera (positioned far away)
        _modelContainer = new GameObject("ModelViewer_Container");
        _modelContainer.transform.position = new Vector3(1000, 1000, 1000);
        // Don't use DontDestroyOnLoad - it can cause issues with URP

        // Create camera
        var cameraGO = new GameObject("ModelViewer_Camera");
        cameraGO.transform.SetParent(_modelContainer.transform);
        _modelCamera = cameraGO.AddComponent<Camera>();
        _modelCamera.targetTexture = _renderTexture;
        _modelCamera.clearFlags = CameraClearFlags.SolidColor;
        _modelCamera.backgroundColor = new Color(0.1f, 0.1f, 0.12f, 1f);
        _modelCamera.cullingMask = -1; // Render everything
        _modelCamera.fieldOfView = 35f;
        _modelCamera.nearClipPlane = 0.1f;
        _modelCamera.farClipPlane = 100f;
        _modelCamera.enabled = true;
        _modelCamera.depth = -100;

        // URP: Ensure camera renders independently
#if UNITY_URP || UNITY_2019_3_OR_NEWER
        // Try to get UniversalAdditionalCameraData and configure for URP
        var urpCameraData = cameraGO.GetComponent("UniversalAdditionalCameraData");
        if (urpCameraData == null)
        {
            // Try to add it via reflection for URP compatibility
            var urpType = System.Type.GetType("UnityEngine.Rendering.Universal.UniversalAdditionalCameraData, Unity.RenderPipelines.Universal.Runtime");
            if (urpType != null)
            {
                urpCameraData = cameraGO.AddComponent(urpType);
                // Set render type to Base camera
                var renderTypeProp = urpType.GetProperty("renderType");
                if (renderTypeProp != null)
                {
                    // CameraRenderType.Base = 0
                    renderTypeProp.SetValue(urpCameraData, 0);
                }
                Debug.Log("[ModelViewer] URP camera data configured");
            }
        }
#endif

        // Position camera - centered on model
        _modelCamera.transform.localPosition = new Vector3(0, 0.5f, -cameraDistance);
        _modelCamera.transform.LookAt(_modelContainer.transform.position + Vector3.up * 0.3f);

        // Create main light
        var lightGO = new GameObject("ModelViewer_Light");
        lightGO.transform.SetParent(_modelContainer.transform);
        _modelLight = lightGO.AddComponent<Light>();
        _modelLight.type = LightType.Directional;
        _modelLight.color = lightColor;
        _modelLight.intensity = lightIntensity * 2f; // Increase intensity
        lightGO.transform.rotation = Quaternion.Euler(50, -30, 0);

        // Create fill light for better visibility
        var fillLightGO = new GameObject("ModelViewer_FillLight");
        fillLightGO.transform.SetParent(_modelContainer.transform);
        var fillLight = fillLightGO.AddComponent<Light>();
        fillLight.type = LightType.Directional;
        fillLight.color = new Color(0.6f, 0.6f, 0.7f);
        fillLight.intensity = lightIntensity * 0.5f;
        fillLightGO.transform.rotation = Quaternion.Euler(-20, 150, 0);

        // Create point light near model for guaranteed illumination
        var pointLightGO = new GameObject("ModelViewer_PointLight");
        pointLightGO.transform.SetParent(_modelContainer.transform);
        var pointLight = pointLightGO.AddComponent<Light>();
        pointLight.type = LightType.Point;
        pointLight.color = Color.white;
        pointLight.intensity = 2f;
        pointLight.range = 10f;
        pointLightGO.transform.localPosition = new Vector3(0, 1f, -1.5f);

        Debug.Log($"[ModelViewer] Render system ready. Container at {_modelContainer.transform.position}, Camera at {_modelCamera.transform.position}");
    }

    private void CleanupRenderSystem()
    {
        if (_currentModel != null)
        {
            Destroy(_currentModel);
        }

        if (_modelContainer != null)
        {
            Destroy(_modelContainer);
        }

        if (_renderTexture != null)
        {
            _renderTexture.Release();
            Destroy(_renderTexture);
        }
    }

    /// <summary>
    /// Display a 3D model in the viewer
    /// </summary>
    public void SetModel(GameObject modelPrefab)
    {
        Debug.Log($"[ModelViewer] SetModel called with: {(modelPrefab != null ? modelPrefab.name : "null")}");

        // Ensure render system is set up
        if (_modelContainer == null)
        {
            Debug.Log("[ModelViewer] Container is null, setting up render system...");
            SetupRenderSystem();
        }

        // Clear existing model
        if (_currentModel != null)
        {
            Destroy(_currentModel);
            _currentModel = null;
        }

        if (modelPrefab == null)
        {
            Debug.Log("[ModelViewer] Model prefab is null, hiding display");
            if (displayImage != null)
                displayImage.gameObject.SetActive(false);
            return;
        }

        if (_modelContainer == null)
        {
            Debug.LogError("[ModelViewer] Failed to setup render system!");
            return;
        }

        // Instantiate new model
        _currentModel = Instantiate(modelPrefab, _modelContainer.transform);
        _currentModel.transform.localPosition = modelOffset;
        _currentModel.transform.localScale = Vector3.one * modelScale;

        // Set layer for all children to ensure camera can see them
        SetLayerRecursively(_currentModel, LayerMask.NameToLayer("Default"));

        // Check model materials
        var modelRenderers = _currentModel.GetComponentsInChildren<Renderer>();
        foreach (var r in modelRenderers)
        {
            Debug.Log($"[ModelViewer] Renderer: {r.name}, Material: {(r.sharedMaterial != null ? r.sharedMaterial.name : "NULL")}, Enabled: {r.enabled}");
        }

        // Auto-fit model to view (this also applies initial rotation from settings)
        FitModelToView();

        Debug.Log($"[ModelViewer] Final model position: {_currentModel.transform.position}, scale: {_currentModel.transform.localScale}, rotation: {_currentRotationY}");

        if (displayImage != null)
        {
            displayImage.gameObject.SetActive(true);
            displayImage.color = Color.white;
            displayImage.uvRect = new Rect(0, 0, 1, 1); // Ensure full UV coverage
            displayImage.texture = _renderTexture; // Re-assign texture
            displayImage.SetAllDirty(); // Force refresh

            // Log parent canvas info
            var canvas = displayImage.GetComponentInParent<Canvas>();
            Debug.Log($"[ModelViewer] Display image - texture: {displayImage.texture != null}, size: {displayImage.rectTransform.rect.size}, canvas: {(canvas != null ? canvas.name : "NONE")}, renderMode: {(canvas != null ? canvas.renderMode.ToString() : "N/A")}");
        }
        else
        {
            Debug.LogError("[ModelViewer] displayImage is not assigned!");
        }

        // Force camera to render
        if (_modelCamera != null)
        {
            _modelCamera.Render();
        }

        Debug.Log($"[ModelViewer] Model instantiated at {_currentModel.transform.position}, scale: {_currentModel.transform.localScale}");
        Debug.Log($"[ModelViewer] Camera at {_modelCamera.transform.position}, looking at container at {_modelContainer.transform.position}");

        // Check model renderers
        var renderers = _currentModel.GetComponentsInChildren<Renderer>();
        Debug.Log($"[ModelViewer] Model has {renderers.Length} renderers");
    }

    private void SetLayerRecursively(GameObject obj, int layer)
    {
        obj.layer = layer;
        foreach (Transform child in obj.transform)
        {
            SetLayerRecursively(child.gameObject, layer);
        }
    }

    /// <summary>
    /// Clear the current model
    /// </summary>
    public void ClearModel()
    {
        if (_currentModel != null)
        {
            if (Application.isPlaying)
                Destroy(_currentModel);
            else
                DestroyImmediate(_currentModel);
            _currentModel = null;
        }

        if (_modelPivot != null)
        {
            if (Application.isPlaying)
                Destroy(_modelPivot);
            else
                DestroyImmediate(_modelPivot);
            _modelPivot = null;
        }

        _lockPosition = false;

        if (displayImage != null)
            displayImage.gameObject.SetActive(false);
    }

    /// <summary>
    /// Check if model viewer is ready
    /// </summary>
    public bool IsReady => _modelContainer != null && _renderTexture != null;

    /// <summary>
    /// Refresh the current model (re-apply fitting and settings)
    /// </summary>
    public void RefreshCurrentModel()
    {
        if (_currentModel != null)
        {
            FitModelToView();
            Debug.Log("[ModelViewer] Model refreshed");
        }
    }

    private void FitModelToView()
    {
        if (_currentModel == null) return;

        // Check for per-model settings
        var settings = _currentModel.GetComponent<ModelViewerSettings>();

        // Handle animation settings FIRST (before any calculations)
        HandleAnimationSettings(settings);

        // Force animator to update so we get consistent pose
        var animator = _currentModel.GetComponent<Animator>();
        if (animator != null)
        {
            animator.Update(0f);
        }

        // Reset transform first
        _currentModel.transform.localPosition = Vector3.zero;
        _currentModel.transform.localRotation = Quaternion.identity;
        _currentModel.transform.localScale = Vector3.one;

        float scale;
        Vector3 centerOffset;

        // Use manual bounds if specified (for problematic animated models)
        if (settings != null && settings.useManualBounds)
        {
            // Use manual settings - completely skip bounds calculation
            if (settings.overrideScale > 0)
            {
                scale = settings.overrideScale;
            }
            else
            {
                float targetSize = 1.2f;
                scale = settings.manualSize > 0 ? (targetSize / settings.manualSize) * modelScale : modelScale;
            }
            centerOffset = settings.manualCenterOffset;
            Debug.Log($"[ModelViewer] Using manual bounds: scale={scale}, centerOffset={centerOffset}");
        }
        else
        {
            // Calculate bounds automatically
            var renderers = _currentModel.GetComponentsInChildren<Renderer>();
            if (renderers.Length == 0) return;

            Bounds bounds = new Bounds(_currentModel.transform.position, Vector3.zero);
            foreach (var renderer in renderers)
            {
                bounds.Encapsulate(renderer.bounds);
            }

            // Calculate scale to fit within target size
            if (settings != null && settings.overrideScale > 0)
            {
                scale = settings.overrideScale;
            }
            else
            {
                float maxSize = Mathf.Max(bounds.size.x, bounds.size.y, bounds.size.z);
                float targetSize = 1.2f;
                scale = maxSize > 0 ? (targetSize / maxSize) * modelScale : modelScale;
            }

            centerOffset = bounds.center - _currentModel.transform.position;
        }

        _currentModel.transform.localScale = Vector3.one * scale;

        // Calculate final position
        Vector3 additionalOffset = settings != null ? settings.positionOffset : Vector3.zero;
        Vector3 finalPosition = -centerOffset * scale + modelOffset + additionalOffset;

        // Setup position locking for root motion
        _lockPosition = settings != null && settings.lockPosition;
        if (_lockPosition)
        {
            // Create a pivot parent to maintain position
            if (_modelPivot == null)
            {
                _modelPivot = new GameObject("ModelPivot");
                _modelPivot.transform.SetParent(_modelContainer.transform);
                _modelPivot.transform.localRotation = Quaternion.identity;
            }
            _modelPivot.transform.localPosition = finalPosition;
            _currentModel.transform.SetParent(_modelPivot.transform);
            _currentModel.transform.localPosition = Vector3.zero;
            _currentModel.transform.localRotation = Quaternion.identity;
            _lockedPosition = finalPosition;
        }
        else
        {
            _currentModel.transform.localPosition = finalPosition;
        }

        // Apply initial rotation
        _currentRotationY = settings != null ? settings.initialRotation : 0f;
        UpdateModelRotation();

        Debug.Log($"[ModelViewer] Applied initial rotation: {_currentRotationY}, lockPosition: {_lockPosition}");

        // Adjust camera distance if specified
        if (settings != null && settings.overrideCameraDistance > 0 && _modelCamera != null)
        {
            _modelCamera.transform.localPosition = new Vector3(0, 0.5f, -settings.overrideCameraDistance);
            _modelCamera.transform.LookAt(_modelContainer.transform.position + Vector3.up * 0.3f);
        }

        Debug.Log($"[ModelViewer] FitModelToView: scale={scale}, lockPosition={_lockPosition}, useManual={settings?.useManualBounds ?? false}");
    }

    private void HandleAnimationSettings(ModelViewerSettings settings)
    {
        if (settings == null) return;

        var animator = _currentModel.GetComponent<Animator>();
        var animation = _currentModel.GetComponent<Animation>();

        switch (settings.animationMode)
        {
            case ModelViewerSettings.AnimationMode.DisableAnimator:
                if (animator != null) animator.enabled = false;
                if (animation != null) animation.enabled = false;
                break;

            case ModelViewerSettings.AnimationMode.FreezeFirstFrame:
                if (animator != null)
                {
                    animator.enabled = true;
                    animator.speed = 0f;
                    animator.Update(0f); // Sample first frame
                }
                if (animation != null)
                {
                    animation.enabled = false;
                }
                break;

            case ModelViewerSettings.AnimationMode.IdleOnly:
                if (animator != null)
                {
                    animator.enabled = true;
                    // Try to play idle animation
                    animator.Play("Idle", 0, 0f);
                }
                break;

            case ModelViewerSettings.AnimationMode.PlayAnimation:
            default:
                // Play override clip if specified
                if (settings.overrideClip != null && animator != null)
                {
                    var overrideController = new AnimatorOverrideController(animator.runtimeAnimatorController);
                    // This is a simplified approach - for complex setups you might need different handling
                    animator.Play(settings.overrideClip.name, 0, 0f);
                }
                break;
        }

        // Disable root motion to prevent drifting
        if (animator != null)
        {
            animator.applyRootMotion = false;
        }
    }

    private void UpdateModelRotation()
    {
        if (_currentModel == null) return;

        // Apply rotation to pivot if using position lock, otherwise to model directly
        if (_lockPosition && _modelPivot != null)
        {
            _modelPivot.transform.localRotation = Quaternion.Euler(0, _currentRotationY, 0);
        }
        else
        {
            _currentModel.transform.localRotation = Quaternion.Euler(0, _currentRotationY, 0);
        }
    }

    public void OnBeginDrag(PointerEventData eventData)
    {
        _isDragging = true;
    }

    public void OnDrag(PointerEventData eventData)
    {
        if (!allowRotation || _currentModel == null) return;

        _currentRotationY -= eventData.delta.x * rotationSpeed;
        UpdateModelRotation();
    }

    public void OnEndDrag(PointerEventData eventData)
    {
        _isDragging = false;
    }

    // Called when drag ends (implement IEndDragHandler if needed)
    private void LateUpdate()
    {
        if (_isDragging && !Input.GetMouseButton(0))
        {
            _isDragging = false;
        }
    }

    [ContextMenu("Force Refresh Display")]
    public void ForceRefreshDisplay()
    {
        if (displayImage != null && _renderTexture != null)
        {
            displayImage.texture = null;
            displayImage.texture = _renderTexture;
            displayImage.SetAllDirty();
            Canvas.ForceUpdateCanvases();
            Debug.Log("[ModelViewer] Display refreshed");
        }
    }

    [ContextMenu("Debug Render Texture")]
    public void DebugRenderTexture()
    {
        if (_renderTexture != null)
        {
            Debug.Log($"[ModelViewer] RT: {_renderTexture.width}x{_renderTexture.height}, created: {_renderTexture.IsCreated()}, format: {_renderTexture.format}");
        }
        if (_modelCamera != null)
        {
            Debug.Log($"[ModelViewer] Camera enabled: {_modelCamera.enabled}, targetTexture: {_modelCamera.targetTexture != null}");
        }
        if (displayImage != null)
        {
            Debug.Log($"[ModelViewer] RawImage texture: {displayImage.texture != null}, material: {(displayImage.material != null ? displayImage.material.name : "default")}, uvRect: {displayImage.uvRect}");
        }
    }

    [ContextMenu("Test With Cube")]
    private void TestWithCube()
    {
        var cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
        cube.transform.SetParent(_modelContainer.transform);
        cube.transform.localPosition = modelOffset;

        if (_currentModel != null)
            Destroy(_currentModel);
        _currentModel = cube;

        _currentRotationY = 0;
        UpdateModelRotation();

        if (displayImage != null)
            displayImage.gameObject.SetActive(true);
    }
}
