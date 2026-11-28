using System.Collections.Generic;
using System.IO;
using UnityEngine;
using UnityEngine.InputSystem;

public enum ExperimentMode { Single, Double, Interaction }

[System.Serializable] public class TimedPoint { public float t; public Vector3 p; }
[System.Serializable] public class TimedPose { public string objectName; public float t; public Vector3 p; }

[System.Serializable]
public class TrajectoryData
{
    public string objectName;
    public List<TimedPoint> points = new List<TimedPoint>();
}

[System.Serializable]
public class EventData
{
    public List<TimedPose> startPositions = new List<TimedPose>(); // 首见 Start：t=0；之后新出现：t=timer
    public List<TimedPose> endPositions = new List<TimedPose>(); // 首见 End：t=timer；退出时再追加最终快照
    public List<TrajectoryData> trajectories = new List<TrajectoryData>();
    public float elapsedTime; // 有效计时
}

public class ExperimentSceneManager : MonoBehaviour
{
    public static ExperimentSceneManager Instance { get; private set; }
    public ExperimentMode experimentMode = ExperimentMode.Single;
    public static ExperimentMode mode;

    [Header("Timer Settings")]
    public Key launchKey = Key.Space;   // 空格用于计时开/停
    public bool isTiming = false;
    private float timer = 0f;           // 仅在 isTiming=true 时累加

    [Header("Pause Settings (pause the movement of the whole scene)")]
    public Key pauseKey = Key.P;
    private bool isPaused = false;

    [Header("Data Reduction")]
    [Tooltip("最小位移阈值（米）。小于该位移变化不记录新点。")]
    public float minPositionDelta = 0.0001f; // 1mm
    private float minDeltaSqr;

    private EventData currentEvent = null;
    private string exportFolderPath = "Assets/ExperimentLogs";
    public int ballCounter { get; private set; } = 0;

    private readonly Dictionary<int, TrajectoryData> trajById = new Dictionary<int, TrajectoryData>();
    private bool startCapturedAtZero = false;

    // 首见去重（用 instanceID）
    private readonly HashSet<int> seenStartIDs = new HashSet<int>();
    private readonly HashSet<int> seenEndIDs = new HashSet<int>();

    void Awake()
    {
        if (Instance != null && Instance != this) { Destroy(gameObject); }
        else { Instance = this; }
    }

    void Start()
    {
        mode = experimentMode;
        minDeltaSqr = minPositionDelta * minPositionDelta;

        if (!Directory.Exists(exportFolderPath))
        {
            Directory.CreateDirectory(exportFolderPath);
            Debug.Log($"[Experiment] Created export folder at {exportFolderPath}");
        }
    }

    void Update()
    {
        // 计时开/停（空格）
        if (Keyboard.current[launchKey].wasPressedThisFrame)
        {
            ToggleTiming();
        }

        // 全局暂停（不影响我们的计时门禁）
        if (Keyboard.current[pauseKey].wasPressedThisFrame)
        {
            Time.timeScale = isPaused ? 1f : 0f;
            isPaused = !isPaused;
            Debug.Log($"[Experiment] TimeScale toggled -> {(isPaused ? 0f : 1f)}");
        }

        // 计时累加 & 采样
        if (isTiming)
        {
            timer += Time.deltaTime;

            if (currentEvent != null)
            {
                // 轨迹采样（Movable）——仅在位置发生变化时追加
                GameObject[] movables = GameObject.FindGameObjectsWithTag("Movable");
                for (int i = 0; i < movables.Length; i++)
                {
                    GameObject go = movables[i];
                    int id = go.GetInstanceID();

                    if (!trajById.TryGetValue(id, out TrajectoryData traj))
                    {
                        traj = new TrajectoryData { objectName = go.name };
                        trajById[id] = traj;
                        currentEvent.trajectories.Add(traj);
                    }

                    Vector3 pos = go.transform.position;
                    bool shouldRecord = true;

                    if (traj.points.Count > 0)
                    {
                        Vector3 last = traj.points[traj.points.Count - 1].p;
                        shouldRecord = (pos - last).sqrMagnitude >= minDeltaSqr;
                    }

                    if (shouldRecord)
                    {
                        traj.points.Add(new TimedPoint { t = timer, p = pos });
                    }
                }

                // 轮询“首见 Start/End”并记录出现时间（有效计时）
                CaptureFirstSeenIfAny("Start", currentEvent.startPositions, seenStartIDs, timer);
                CaptureFirstSeenIfAny("End", currentEvent.endPositions, seenEndIDs, timer);
            }
        }
    }

    private void ToggleTiming()
    {
        isTiming = !isTiming;

        if (isTiming)
        {
            if (currentEvent == null)
            {
                currentEvent = new EventData();
                trajById.Clear();
                seenStartIDs.Clear();
                seenEndIDs.Clear();
                startCapturedAtZero = false;
            }

            // 首次开始：把当下所有 Start 作为 t=0 记录，并加入已见集合
            if (!startCapturedAtZero && currentEvent.startPositions.Count == 0)
            {
                CaptureSnapshotWithTime("Start", currentEvent.startPositions, 0f, seenStartIDs);
                startCapturedAtZero = true;
                Debug.Log("[Experiment] Captured Start poses at t=0");
            }

            Debug.Log($"[Experiment] Timing START at t={timer:F3}");
        }
        else
        {
            Debug.Log($"[Experiment] Timing STOP at t={timer:F3}");
        }
    }

    private void OnApplicationQuit()
    {
        if (currentEvent == null)
        {
            currentEvent = new EventData();
        }

        // 兜底：若没有记录过 t=0 的 StartPoint，这里补一次
        if (currentEvent.startPositions.Count == 0)
        {
            CaptureSnapshotWithTime("Start", currentEvent.startPositions, 0f, null);
            Debug.Log("[Experiment] Fallback capture of Start poses at t=0");
        }

        // 退出时抓 End 的最终快照，t=timer（有效计时）
        CaptureSnapshotWithTime("End", currentEvent.endPositions, timer, null);

        currentEvent.elapsedTime = timer;

        string timestamp = System.DateTime.Now.ToString("yyyyMMdd_HHmmss");
        string path = Path.Combine(exportFolderPath, $"event_{timestamp}.json");

        string dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(dir)) Directory.CreateDirectory(dir);

        string json = JsonUtility.ToJson(currentEvent, true);
        File.WriteAllText(path, json);
        Debug.Log($"[Experiment] event_{timestamp}.json saved at {path}");
    }

    // 在计时运行中：捕捉首次出现的某标签物体，时间戳为 captureTime
    private void CaptureFirstSeenIfAny(string tag, List<TimedPose> targetList, HashSet<int> seenSet, float captureTime)
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag(tag);
        foreach (var obj in objs)
        {
            int id = obj.GetInstanceID();
            if (seenSet.Contains(id)) continue;

            targetList.Add(new TimedPose { objectName = obj.name, t = captureTime, p = obj.transform.position });
            seenSet.Add(id);
        }
    }

    // 快照式采集：把当前所有某标签物体按给定时间戳写入，并可选加入已见集合
    private void CaptureSnapshotWithTime(string tag, List<TimedPose> targetList, float captureTime, HashSet<int> optionalSeenSet)
    {
        GameObject[] objs = GameObject.FindGameObjectsWithTag(tag);
        foreach (var obj in objs)
        {
            targetList.Add(new TimedPose { objectName = obj.name, t = captureTime, p = obj.transform.position });
            optionalSeenSet?.Add(obj.GetInstanceID());
        }
        Debug.Log($"[Experiment] Captured {tag} snapshot: {objs.Length} entries at t={captureTime:F3}");
    }

    public int RequestBallSpawn() => ++ballCounter - 1;
}
