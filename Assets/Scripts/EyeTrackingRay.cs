//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.InputSystem; // For Keyboard.current
//using XR = UnityEngine.XR;    // Alias to avoid InputDevice name conflict

//[RequireComponent(typeof(LineRenderer))]
//public class EyeTrackingRay : MonoBehaviour
//{
//    [Header("Ray Settings")]
//    [SerializeField] private float rayDistance = 10f;
//    [SerializeField] private float rayWidth = 0.01f;
//    [SerializeField] private LayerMask layersToInclude = ~0;
//    [SerializeField] private Color rayColorDefaultState = Color.yellow;
//    [SerializeField] private Color rayColorHoverState = Color.red;

//    [Header("Ball and Start Point")]
//    [SerializeField] public GameObject ballPrefab;
//    public GameObject startPointPrefab;
//    public Key ballSpawnKey = Key.Y;

//    [Header("End Point")]
//    [SerializeField] public GameObject endPointPrefab;
//    public Key endPointSpawnKey = Key.H;

//    private LineRenderer lineRenderer;
//    private bool spawnBallRequested;
//    private bool spawnPointRequested;

//    void Start()
//    {
//        lineRenderer = GetComponent<LineRenderer>();
//        SetupRay();
//    }

//    void SetupRay()
//    {
//        lineRenderer.useWorldSpace = true;
//        lineRenderer.positionCount = 2;
//        lineRenderer.startWidth = rayWidth;
//        lineRenderer.endWidth = rayWidth;
//        lineRenderer.startColor = rayColorDefaultState;
//        lineRenderer.endColor = rayColorDefaultState;
//    }

//    void Update()
//    {
//        if (Keyboard.current[ballSpawnKey].wasPressedThisFrame)
//            spawnBallRequested = true;
//        if (Keyboard.current[endPointSpawnKey].wasPressedThisFrame)
//            spawnPointRequested = true;

//        UpdateRay();
//        ProcessRayCast();
//    }

//    void UpdateRay()
//    {
//        GetGazeRay(out var origin, out var direction);
//        lineRenderer.SetPosition(0, origin);
//        lineRenderer.SetPosition(1, origin + direction * rayDistance);
//    }

//    void ProcessRayCast()
//    {
//        GetGazeRay(out var origin, out var direction);

//        if (Physics.Raycast(origin, direction, out RaycastHit hit, rayDistance, layersToInclude))
//        {
//            lineRenderer.startColor = rayColorHoverState;
//            lineRenderer.endColor = rayColorHoverState;

//            if (spawnBallRequested && ballPrefab != null)
//            {
//                int currentBallNumber = ExperimentSceneManager.Instance.RequestBallSpawn();
//                var ball = Instantiate(ballPrefab, hit.point, Quaternion.identity);
//                ball.name = $"Ball_{currentBallNumber}";
//                Debug.Log($"Spawned ball at {hit.point}");

//                var startPoint = Instantiate(startPointPrefab, hit.point, Quaternion.identity);
//                startPoint.name = $"StartPoint_{currentBallNumber}";
//                var mr = startPoint.GetComponent<MeshRenderer>();
//                if (mr) mr.enabled = false;
//                Debug.Log($"Spawned start point at {hit.point}");
//            }

//            if (spawnPointRequested && endPointPrefab != null)
//            {
//                Instantiate(endPointPrefab, hit.point, Quaternion.LookRotation(hit.normal));
//                Debug.Log($"Spawned end point at {hit.point}");
//            }
//        }
//        else
//        {
//            lineRenderer.startColor = rayColorDefaultState;
//            lineRenderer.endColor = rayColorDefaultState;
//        }

//        spawnBallRequested = false;
//        spawnPointRequested = false;
//    }

//    private bool TryGetEyeGaze(out Vector3 origin, out Vector3 direction)
//    {
//        origin = default;
//        direction = default;

//        var devices = new List<XR.InputDevice>();
//        XR.InputDevices.GetDevicesWithCharacteristics(XR.InputDeviceCharacteristics.EyeTracking, devices);

//        if (devices.Count == 0)
//        {
//            Debug.LogWarning("[EyeTrackingRay] No XR eye tracking devices found.");
//            return false;
//        }
//        else
//        {
//            Debug.Log($"[EyeTrackingRay] Found {devices.Count} eye tracking device(s). First device: {devices[0].name}");
//        }

//        var device = devices[0];
//        if (!device.
//
//        (XR.CommonUsages.eyesData, out XR.Eyes eyes))
//        {
//            Debug.LogWarning("[EyeTrackingRay] Device present but eyesData is not available.");
//            return false;
//        }

//        // Try fixation point
//        if (eyes.TryGetFixationPoint(out Vector3 fixation))
//        {
//            var cam = Camera.main;
//            var camPos = cam ? cam.transform.position : transform.position;

//            origin = camPos;
//            direction = (fixation - camPos).normalized;

//            Debug.Log("[EyeTrackingRay] Using fixation point gaze.");
//            return true;
//        }
//        else
//        {
//            Debug.LogWarning("[EyeTrackingRay] eyesData present but fixation point not available.");
//        }

//        // Try right eye pose
//        if (eyes.TryGetRightEyePosition(out Vector3 rightPos) &&
//            eyes.TryGetRightEyeRotation(out Quaternion rightRot))
//        {
//            origin = rightPos;
//            direction = (rightRot * Vector3.forward).normalized;
//            Debug.Log("[EyeTrackingRay] Using right eye pose for gaze.");
//            return true;
//        }
//        else
//        {
//            Debug.LogWarning("[EyeTrackingRay] Right eye pose not available.");
//        }

//        // Try left eye pose
//        if (eyes.TryGetLeftEyePosition(out Vector3 leftPos) &&
//            eyes.TryGetLeftEyeRotation(out Quaternion leftRot))
//        {
//            origin = leftPos;
//            direction = (leftRot * Vector3.forward).normalized;
//            Debug.Log("[EyeTrackingRay] Using left eye pose for gaze.");
//            return true;
//        }
//        else
//        {
//            Debug.LogWarning("[EyeTrackingRay] Left eye pose not available.");
//        }

//        Debug.LogWarning("[EyeTrackingRay] No usable eye tracking data, will fallback to head gaze.");
//        return false;
//    }

//    void GetGazeRay(out Vector3 origin, out Vector3 direction)
//    {
//        // Eye gaze (Quest Pro etc.)
//        if (TryGetEyeGaze(out origin, out direction)) return;

////        // Head gaze fallback (works on Quest 2/3)
////#if UNITY_EDITOR
////        var cam = Camera.main != null ? Camera.main : FindObjectOfType<Camera>();
////        if (cam != null)
////        {
////            if (UnityEngine.InputSystem.Mouse.current != null)
////            {
////                var mousePos = UnityEngine.InputSystem.Mouse.current.position.ReadValue();
////                var ray = cam.ScreenPointToRay(mousePos);
////                origin = ray.origin;
////                direction = ray.direction.normalized;
////                return;
////            }
////        }
////#endif

//        var head = Camera.main != null ? Camera.main.transform : transform;
//        origin = head.position;
//        direction = head.forward;

//    }
//}

//using System.Collections;
//using System.Collections.Generic;
//using UnityEngine;
//using UnityEngine.InputSystem;
////#if META_XR_AVAILABLE
//using Meta.XR;
////#endif
////using Meta.XR;

//[RequireComponent(typeof(LineRenderer))]
//public class EyeTrackingRay : MonoBehaviour
//{
//    [Header("Ray Settings")]
//    [SerializeField]
//    private float rayDistance = 10f;
//    [SerializeField]
//    private float rayWidth = 0.01f;
//    [SerializeField]
//    private LayerMask layersToInclude;
//    [SerializeField]
//    private Color rayColorDefaultState = Color.yellow;
//    [SerializeField]
//    private Color rayColorHoverState = Color.red;


//    [Header("Ball and Start Point")]
//    [SerializeField]
//    public GameObject ballPrefab;
//    public GameObject startPointPrefab;
//    public Key ballSpawnKey = Key.Y;

//    [Header("End Point")]
//    [SerializeField]
//    public GameObject endPointPrefab;
//    public Key endPointSpawnKey = Key.H;

//    private LineRenderer lineRenderer;
//    private bool spawnBallRequested = false;
//    private bool spawnPointRequested = false;



//    void SetupRay()
//    {
//        lineRenderer.useWorldSpace = true;
//        lineRenderer.positionCount = 2;
//        lineRenderer.startWidth = rayWidth;
//        lineRenderer.endWidth = rayWidth;
//        lineRenderer.startColor = rayColorDefaultState;
//        lineRenderer.endColor = rayColorDefaultState;
//    }

//    void Start()
//    {
//        lineRenderer = GetComponent<LineRenderer>();
//        SetupRay();
//    }

//    void Update()
//    {
//        if (Keyboard.current[ballSpawnKey].wasPressedThisFrame)
//        {
//            spawnBallRequested = true;
//        }

//        if (Keyboard.current[endPointSpawnKey].wasPressedThisFrame)
//        {
//            spawnPointRequested = true;
//        }

//        UpdateRay();
//        ProcessRayCast();
//    }

//    void UpdateRay()
//    {
//        Vector3 origin, direction;
//        GetGazeRay(out origin, out direction);

//        lineRenderer.SetPosition(0, origin);
//        lineRenderer.SetPosition(1, origin + direction * rayDistance);
//    }

//    private void ProcessRayCast()
//    {
//        Vector3 origin, direction;
//        GetGazeRay(out origin, out direction);

//        if (Physics.Raycast(origin, direction, out RaycastHit hit, rayDistance, layersToInclude))
//        {
//            lineRenderer.startColor = rayColorHoverState;
//            lineRenderer.endColor = rayColorHoverState;

//            if (spawnBallRequested && ballPrefab != null)
//            {
//                int currentBallNumber = ExperimentSceneManager.Instance.RequestBallSpawn();
//                GameObject ball = Instantiate(ballPrefab, hit.point, Quaternion.identity);
//                ball.name = $"Ball_{currentBallNumber}";
//                Debug.Log($"Spawned ball at {hit.point}");

//                GameObject startPoint = Instantiate(startPointPrefab, hit.point, Quaternion.identity);
//                startPoint.name = $"StartPoint_{currentBallNumber}";
//                startPoint.GetComponent<MeshRenderer>().enabled = false;
//                Debug.Log($"Spawned start point at {hit.point}");
//            }

//            if (spawnPointRequested && endPointPrefab != null)
//            {
//                Instantiate(endPointPrefab, hit.point, Quaternion.LookRotation(hit.normal));
//                Debug.Log($"Spawned ball at {hit.point}");
//            }
//        }
//        else
//        {
//            lineRenderer.startColor = rayColorDefaultState;
//            lineRenderer.endColor = rayColorDefaultState;
//        }

//        spawnBallRequested = false;
//        spawnPointRequested = false;
//    }

//    private void GetGazeRay(out Vector3 origin, out Vector3 direction)
//    {
//        //#if META_XR_AVAILABLE
//        //if (Meta.XR.EyeTrackingRay.EyetrackingProvider.GazeAvailable) {
//        //    origin = Meta.XR.EyeTrackingRay.EyetrackingProvider.GazeOrigin;
//        //    direction = Meta.XR.EyeTrackingRay.EyetrackingProvider.GazeDirection;
//        //    return;
//        //}
//        //#endif

//        // Fallback to camera gaze if eye tracking is not available
//        //origin = Camera.main.transform.position;
//        //direction = Camera.main.transform.forward;
//        origin = Meta.XR.EyeTrackingRay.EyetrackingProvider.GazeOrigin;
//        direction = Meta.XR.EyeTrackingRay.EyetrackingProvider.GazeDirection;



//    }

//}

// 引入Oculus VR命名空间以使用OVREyeGaze
//using Oculus.VR;
//using System.Collections;
//using System.Collections.Generic;
//using System.Diagnostics;
//using UnityEngine;
//using UnityEngine.InputSystem;

//// 注意：这个版本的脚本依赖于场景中的OVRCameraRig和OVREyeGaze组件
//[RequireComponent(typeof(LineRenderer))]
//public class EyeTrackingRay : MonoBehaviour
//{
//    [Header("射线设置 (Ray Settings)")]
//    [SerializeField]
//    private float rayDistance = 10f;
//    [SerializeField]
//    private float rayWidth = 0.01f;
//    [SerializeField]
//    private LayerMask layersToInclude;
//    [SerializeField]
//    private Color rayColorDefaultState = Color.yellow;
//    [SerializeField]
//    private Color rayColorHoverState = Color.red;

//    [Header("生成物预制件 (Prefabs)")]
//    [SerializeField]
//    public GameObject ballPrefab;
//    [SerializeField]
//    public GameObject startPointPrefab;
//    [SerializeField]
//    public GameObject endPointPrefab;

//    [Header("输入按键 (Input Keys)")]
//    [SerializeField]
//    public Key ballSpawnKey = Key.Y;
//    [SerializeField]
//    public Key endPointSpawnKey = Key.H;

//    private LineRenderer lineRenderer;
//    private bool spawnBallRequested = false;
//    private bool spawnEndPointRequested = false;

//    // 添加一个私有变量来缓存OVREyeGaze的引用，以提高效率
//    private OVREyeGaze ovrEyeGaze;

//    void Awake()
//    {
//        lineRenderer = GetComponent<LineRenderer>();
//    }

//    void Start()
//    {
//        SetupRay();
//        // 尝试在开始时就找到OVREyeGaze组件
//        ovrEyeGaze = FindObjectOfType<OVREyeGaze>();
//        if (ovrEyeGaze == null)
//        {
//            UnityEngine.Debug.LogError("场景中未找到 OVREyeGaze 组件！请确保场景中存在配置正确的 OVRCameraRig。");
//        }
//    }

//    void SetupRay()
//    {
//        lineRenderer.useWorldSpace = true;
//        lineRenderer.positionCount = 2;
//        lineRenderer.startWidth = rayWidth;
//        lineRenderer.endWidth = rayWidth;
//        lineRenderer.startColor = rayColorDefaultState;
//        lineRenderer.endColor = rayColorDefaultState;
//        lineRenderer.material = new Material(Shader.Find("Legacy Shaders/Particles/Alpha Blended Premultiply"));
//    }

//    void Update()
//    {
//        if (Keyboard.current[ballSpawnKey].wasPressedThisFrame)
//        {
//            spawnBallRequested = true;
//        }

//        if (Keyboard.current[endPointSpawnKey].wasPressedThisFrame)
//        {
//            spawnEndPointRequested = true;
//        }

//        Vector3 gazeOrigin, gazeDirection;
//        GetGazeRay(out gazeOrigin, out gazeDirection);

//        UpdateRayVisuals(gazeOrigin, gazeDirection);
//        ProcessRaycast(gazeOrigin, gazeDirection);
//    }

//    /// <summary>
//    /// 【替代方案】使用传统的OVREyeGaze组件获取射线数据。
//    /// </summary>
//    private void GetGazeRay(out Vector3 origin, out Vector3 direction)
//    {
//        // 检查是否已成功找到OVREyeGaze组件并且其处于激活状态
//        if (ovrEyeGaze != null && ovrEyeGaze.gameObject.activeInHierarchy)
//        {
//            // OVREyeGaze对象的transform.position就是射线的原点
//            origin = ovrEyeGaze.transform.position;
//            // OVREyeGaze对象的transform.forward就是射线的方向
//            direction = ovrEyeGaze.transform.forward;
//            return;
//        }

//        // 【回退机制】如果找不到OVREyeGaze，或者它未激活
//        // 我们依然回退到使用主摄像机（头显）的朝向
//        UnityEngine.Debug.LogWarning("OVREyeGaze 组件不可用，回退到使用头部朝向。(OVREyeGaze component not available. Falling back to head pose.)");
//        var mainCamera = Camera.main;
//        if (mainCamera != null)
//        {
//            origin = mainCamera.transform.position;
//            direction = mainCamera.transform.forward;
//        }
//        else
//        {
//            UnityEngine.Debug.LogError("主摄像机未找到！(Main Camera not found!)");
//            origin = Vector3.zero;
//            direction = Vector3.forward;
//        }
//    }

//    private void UpdateRayVisuals(Vector3 origin, Vector3 direction)
//    {
//        lineRenderer.SetPosition(0, origin);
//        lineRenderer.SetPosition(1, origin + direction * rayDistance);
//    }

//    private void ProcessRaycast(Vector3 origin, Vector3 direction)
//    {
//        if (Physics.Raycast(origin, direction, out RaycastHit hit, rayDistance, layersToInclude))
//        {
//            lineRenderer.startColor = rayColorHoverState;
//            lineRenderer.endColor = rayColorHoverState;

//            if (spawnBallRequested && ballPrefab != null)
//            {
//                Instantiate(ballPrefab, hit.point, Quaternion.identity);
//                if (startPointPrefab != null)
//                {
//                    GameObject startPoint = Instantiate(startPointPrefab, hit.point, Quaternion.identity);
//                    if (startPoint.GetComponent<MeshRenderer>() != null)
//                    {
//                        startPoint.GetComponent<MeshRenderer>().enabled = false;
//                    }
//                }
//                spawnBallRequested = false;
//            }

//            if (spawnEndPointRequested && endPointPrefab != null)
//            {
//                Instantiate(endPointPrefab, hit.point, Quaternion.LookRotation(hit.normal));
//                spawnEndPointRequested = false;
//            }
//        }
//        else
//        {
//            lineRenderer.startColor = rayColorDefaultState;
//            lineRenderer.endColor = rayColorDefaultState;
//        }
//    }
//}

using Oculus.VR;
using System.Collections;
using System.Collections.Generic;
using System.Diagnostics;
using System.Security.Cryptography;
using UnityEngine;
using UnityEngine.InputSystem;

// 注意：这个版本的脚本依赖于场景中的OVRCameraRig和OVREyeGaze组件
[RequireComponent(typeof(LineRenderer))]
public class EyeTrackingRay : MonoBehaviour
{
    [Header("射线设置 (Ray Settings)")]
    [SerializeField]
    private float rayDistance = 10f;
    [SerializeField]
    private float rayWidth = 0.01f;
    [SerializeField]
    private LayerMask layersToInclude;
    [SerializeField]
    private Color rayColorDefaultState = Color.yellow;
    [SerializeField]
    private Color rayColorHoverState = Color.red;

    [Header("生成物预制件 (Prefabs)")]
    [SerializeField]
    public GameObject ballPrefab;
    public GameObject ballPrefab1;
    private bool toggle = false;
    [SerializeField]
    public GameObject startPointPrefab;
    [SerializeField]
    public GameObject endPointPrefab;

    [Header("输入按键 (Input Keys)")]
    [SerializeField]
    public Key ballSpawnKey = Key.Y;
    [SerializeField]
    public Key endPointSpawnKey = Key.H;

    [Header("射线开关 (Toggle Ray)")]
    [SerializeField]
    public Key toggleRayKey = Key.Q; // 按 Q 开关射线
    private bool isRayEnabled = true; // 当前射线是否可见/启用

    private LineRenderer lineRenderer;
    private bool spawnBallRequested = false;
    private bool spawnEndPointRequested = false;

    // 添加一个私有变量来缓存OVREyeGaze的引用，以提高效率
    private OVREyeGaze ovrEyeGaze;

    // Tracking space of OVRCameraRig. If null, we'll try to auto-detect it.
    [SerializeField] private Transform trackingSpace;


    void Awake()
    {
        lineRenderer = GetComponent<LineRenderer>();
    }

    void Start()
    {
        SetupRay();

        // Try cache OVREyeGaze (your original logic)
        ovrEyeGaze = FindObjectOfType<OVREyeGaze>();
        if (ovrEyeGaze == null)
        {
            UnityEngine.Debug.LogWarning("OVREyeGaze not found. We'll still try raw OVRPlugin gaze.");
        }

        // Auto-detect trackingSpace (from OVRCameraRig)
        if (trackingSpace == null)
        {
            var rig = FindObjectOfType<OVRCameraRig>();
            if (rig != null && rig.trackingSpace != null)
            {
                trackingSpace = rig.trackingSpace;
            }
            else
            {
                // Fallback: try OVRManager's transform as a last resort
                if (OVRManager.instance != null)
                    trackingSpace = OVRManager.instance.transform;

                if (trackingSpace == null)
                    UnityEngine.Debug.LogWarning("TrackingSpace not found. World conversion may be incorrect.");
            }
        }
    }


    void SetupRay()
    {
        lineRenderer.useWorldSpace = true;
        lineRenderer.positionCount = 2;
        lineRenderer.startWidth = rayWidth;
        lineRenderer.endWidth = rayWidth;


        Gradient gradient = new Gradient();
        lineRenderer.startColor = rayColorDefaultState;
        lineRenderer.endColor = rayColorDefaultState;
        lineRenderer.material = new Material(Shader.Find("Legacy Shaders/Particles/Alpha Blended Premultiply"));
        lineRenderer.enabled = isRayEnabled; // 按照当前状态决定是否显示
    }

    void Update()
    {
        // 先处理开关键，确保即使射线隐藏也能切换回来
        if (Keyboard.current[toggleRayKey].wasPressedThisFrame)
        {
            ToggleRay();
        }

        // 如果射线被关闭，则不进行后续的输入处理和射线检测
        if (!isRayEnabled)
        {
            return;
        }

        // 以下输入仅在射线开启时有效
        if (Keyboard.current[ballSpawnKey].wasPressedThisFrame)
        {
            spawnBallRequested = true;
        }

        if (Keyboard.current[endPointSpawnKey].wasPressedThisFrame)
        {
            spawnEndPointRequested = true;
        }

        Vector3 gazeOrigin, gazeDirection;
        GetGazeRay(out gazeOrigin, out gazeDirection);

        UpdateRayVisuals(gazeOrigin, gazeDirection);
        ProcessRaycast(gazeOrigin, gazeDirection);
    }

    /// <summary>
    /// 切换射线开关
    /// </summary>
    private void ToggleRay()
    {
        isRayEnabled = !isRayEnabled;

        // 切换 LineRenderer 显示
        if (lineRenderer != null)
        {
            lineRenderer.enabled = isRayEnabled;
            if (isRayEnabled)
            {
                // 恢复默认颜色（可选）
                lineRenderer.startColor = rayColorDefaultState;
                lineRenderer.endColor = rayColorDefaultState;
            }
        }

        // 关闭时清理未处理的生成请求，避免重新开启后误触发
        if (!isRayEnabled)
        {
            spawnBallRequested = false;
            spawnEndPointRequested = false;
        }
    }

    private void GetGazeRay(out Vector3 origin, out Vector3 direction)
    {
        // --- 1) Try raw eye tracking from OVRPlugin (PCVR: works in Editor via Link) ---
        // This returns eye poses in *tracking space*.
        OVRPlugin.EyeGazesState eyeState = default;
        bool gotState = OVRPlugin.GetEyeGazesState(OVRPlugin.Step.Render, -1, ref eyeState);

        if (gotState)
        {
            // Prefer a "combined" gaze by averaging valid eyes; otherwise pick whichever is valid.
            bool leftValid = eyeState.EyeGazes[0].IsValid;
            bool rightValid = eyeState.EyeGazes[1].IsValid;

            if (leftValid || rightValid)
            {
                // Accumulate
                Vector3 posTS = Vector3.zero; // position in Tracking Space
                Vector3 dirTS = Vector3.zero; // direction in Tracking Space
                int count = 0;

                if (leftValid)
                {
                    ToUnityTrackingSpace(eyeState.EyeGazes[0].Pose, out var p, out var d);
                    posTS += p; dirTS += d; count++;
                }
                if (rightValid)
                {
                    ToUnityTrackingSpace(eyeState.EyeGazes[1].Pose, out var p, out var d);
                    posTS += p; dirTS += d; count++;
                }


                if (count > 0)
                {
                    posTS /= count;
                    dirTS = dirTS.normalized;

                    // Convert from Tracking Space → World Space
                    if (trackingSpace != null)
                    {
                        origin = trackingSpace.TransformPoint(posTS);
                        direction = trackingSpace.TransformDirection(dirTS).normalized;
                    }
                    else
                    {
                        // If we don't know the tracking space, approximate using the main camera parent,
                        // or fallback to world space as-is (less accurate).
                        var cam = Camera.main;
                        if (cam != null && cam.transform.parent != null)
                        {
                            var ts = cam.transform.parent; // often the tracking space
                            origin = ts.TransformPoint(posTS);
                            direction = ts.TransformDirection(dirTS).normalized;
                        }
                        else
                        {
                            origin = posTS; // already in tracking space; world conversion unknown
                            direction = dirTS.normalized;
                        }
                    }
                    return;
                }
            }
        }

        // --- 2) Fallback to OVREyeGaze transform (if you still want it as a secondary source) ---
        if (ovrEyeGaze != null && ovrEyeGaze.gameObject.activeInHierarchy)
        {
            origin = ovrEyeGaze.transform.position;
            direction = ovrEyeGaze.transform.forward;
            return;
        }

        // --- 3) Last resort: head-forward (works everywhere) ---
        var mainCamera = Camera.main;
        if (mainCamera != null)
        {
            origin = mainCamera.transform.position;
            direction = mainCamera.transform.forward;
        }
        else
        {
            origin = Vector3.zero;
            direction = Vector3.forward;
        }
    }


    private void UpdateRayVisuals(Vector3 origin, Vector3 direction)
    {
        // 当 LineRenderer 被禁用时，这里一般不会被调用，但为了稳妥也可判断
        if (!lineRenderer.enabled) return;

        lineRenderer.SetPosition(0, origin);
        lineRenderer.SetPosition(1, origin + direction * rayDistance);
    }

    private void ProcessRaycast(Vector3 origin, Vector3 direction)
    {
        // Alternate between the two ball prefabs; fall back to ballPrefab if ballPrefab1 is unassigned.
        GameObject spawnedBall = (toggle && ballPrefab1 != null) ? ballPrefab1 : ballPrefab;
        if (Physics.Raycast(origin, direction, out RaycastHit hit, rayDistance, layersToInclude))
        {
            lineRenderer.startColor = rayColorHoverState;
            lineRenderer.endColor = rayColorHoverState;

            if (spawnBallRequested && spawnedBall != null)
            {
                Instantiate(spawnedBall, hit.point, Quaternion.identity);
                toggle = !toggle;
                if (startPointPrefab != null)
                {
                    GameObject startPoint = Instantiate(startPointPrefab, hit.point, Quaternion.identity);
                    if (startPoint.GetComponent<MeshRenderer>() != null)
                    {
                        startPoint.GetComponent<MeshRenderer>().enabled = false;
                    }
                }
                spawnBallRequested = false;
            }

            if (spawnEndPointRequested && endPointPrefab != null)
            {
                Instantiate(endPointPrefab, hit.point, Quaternion.LookRotation(hit.normal));
                spawnEndPointRequested = false;
            }
        }
        else
        {
            lineRenderer.startColor = rayColorDefaultState;
            lineRenderer.endColor = rayColorDefaultState;
        }
    }

    /// <summary>
    /// Convert OVRPlugin.Posef (OVR tracking space, right-handed, -Z forward)
    /// to Unity tracking space (left-handed, +Z forward) with correct orientation.
    /// </summary>
    private static void ToUnityTrackingSpace(OVRPlugin.Posef poseTS, out Vector3 posTS, out Vector3 dirTS)
    {
        // Position: flip Z axis (OVR -Z forward → Unity +Z forward)
        var p = poseTS.Position; // OVRPlugin.Vector3f
        posTS = new Vector3(p.x, p.y, -p.z);

        // Rotation: convert right-handed (OVR) to left-handed (Unity)
        // 原本的版本直接反轉了 x,y，會造成上下左右互換
        // 正確做法是只反轉 Z 軸來修正手性
        var q = poseTS.Orientation; // OVRPlugin.Quatf
        var rotTS = new Quaternion(q.x, q.y, -q.z, -q.w);

        // Unity's forward is +Z
        dirTS = (rotTS * Vector3.forward).normalized;
    }


}