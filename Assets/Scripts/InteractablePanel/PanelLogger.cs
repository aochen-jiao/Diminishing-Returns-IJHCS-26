using System.Collections.Generic;
using System.IO;
using UnityEngine;

public class PanelLogger : MonoBehaviour
{
    public static PanelLogger Instance { get; private set; }

    [Header("Export")]
    public string defaultExportFolder = "Assets/PanelLogs";

    [Header("Timing Control")]
    public KeyCode toggleKey = KeyCode.Space; 
    public bool isTiming = false;              
    private float timer = 0f;

    private class LogEntry
    {
        public string segmentLabel;
        public string interactionType; // "drag" or "scale"
        public float startTime;         
        public float endTime;
        public float initialPosition;
        public float finalPosition;
        public float initialLength;
        public float finalLength;
    }

    private List<LogEntry> entries = new List<LogEntry>();

    private class PendingLog
    {
        public string segmentLabel;
        public string interactionType;
        public float startTime;         
        public float initialPosition;
        public float initialLength;
    }

    private Dictionary<string, PendingLog> activeLogs = new Dictionary<string, PendingLog>();

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }
        Instance = this;
        DontDestroyOnLoad(gameObject);
        Debug.Log("[Logger] PanelLogger initialized. Ready to record interactions.");
    }

    private void Update()
    {
        if (Input.GetKeyDown(toggleKey))
        {
            ToggleTiming();
        }

        if (isTiming)
        {
            timer += Time.deltaTime;
        }
    }

    private void OnApplicationQuit()
    {
        string fileName = $"InteractionLog_{System.DateTime.Now:yyyyMMdd_HHmmss}.csv";
        string defaultExportPath = Path.Combine(defaultExportFolder, fileName);
        Debug.Log($"[Logger] Application exiting. Exporting log to {defaultExportPath}...");
        ExportToCSV(defaultExportPath);
    }

    // ===== Timing APIs =====
    public void StartTiming()
    {
        if (isTiming) return;
        isTiming = true;
        Debug.Log($"[Logger] Timing START at t={timer:F3}");
    }

    public void StopTiming()
    {
        if (!isTiming) return;
        isTiming = false;

        int dropped = activeLogs.Count;
        activeLogs.Clear();
        if (dropped > 0)
        {
            Debug.LogWarning($"[Logger] Timing STOP at t={timer:F3}. Dropped {dropped} active entries crossing timing boundary.");
        }
        else
        {
            Debug.Log($"[Logger] Timing STOP at t={timer:F3}");
        }
    }

    public void ToggleTiming()
    {
        if (isTiming) StopTiming();
        else StartTiming();
    }

    // ===== Recording APIs =====
    public void RecordStart(string segmentLabel, string interactionType, float initialPosition, float initialLength)
    {
        if (!isTiming) return;

        string key = segmentLabel + ":" + interactionType;
        if (!activeLogs.ContainsKey(key))
        {
            activeLogs[key] = new PendingLog
            {
                segmentLabel = segmentLabel,
                interactionType = interactionType,
                startTime = timer,             
                initialPosition = initialPosition,
                initialLength = initialLength
            };
        }
    }

    public void RecordEnd(string segmentLabel, string interactionType, float finalPosition, float finalLength)
    {
        if (!isTiming) return;

        string key = segmentLabel + ":" + interactionType;
        if (activeLogs.TryGetValue(key, out PendingLog pending))
        {
            entries.Add(new LogEntry
            {
                segmentLabel = pending.segmentLabel,
                interactionType = pending.interactionType,
                startTime = pending.startTime,
                endTime = timer,                
                initialPosition = pending.initialPosition,
                finalPosition = finalPosition,
                initialLength = pending.initialLength,
                finalLength = finalLength
            });
            activeLogs.Remove(key);
        }
    }

    public void ExportToCSV(string path)
    {
        string dir = Path.GetDirectoryName(path);
        if (!string.IsNullOrEmpty(dir))
        {
            Directory.CreateDirectory(dir);
        }

        using (StreamWriter writer = new StreamWriter(path))
        {
            writer.WriteLine("segmentLabel,interactionType,startTime,endTime,initialPosition,finalPosition,initialLength,finalLength");
            foreach (var entry in entries)
            {
                writer.WriteLine($"{entry.segmentLabel},{entry.interactionType},{entry.startTime:F3},{entry.endTime:F3},{entry.initialPosition:F3},{entry.finalPosition:F3},{entry.initialLength:F3},{entry.finalLength:F3}");
            }
        }
        Debug.Log("Interaction log exported to " + path);
    }
}
