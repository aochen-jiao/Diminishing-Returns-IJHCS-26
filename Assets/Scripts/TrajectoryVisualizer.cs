using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.XR;


[RequireComponent(typeof(LineRenderer))]
public class TrajectoryVisualizer : MonoBehaviour
{
    [SerializeField] private float pointSpacing = 0.05f;
    [SerializeField] private float updateInterval = 0.1f;
    [SerializeField] private int maxPoints = 500;

    private LineRenderer lineRenderer;
    private List<Vector3> points = new List<Vector3>();
    private float timeSinceLastPoint = 0f;
    public bool isTracking = false;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = 0;
        lineRenderer.widthMultiplier = 0.005f;

        Color objectColor = GetObjectColor(gameObject);
        lineRenderer.material = new Material(Shader.Find("Sprites/Default"));
        lineRenderer.startColor = objectColor;
        lineRenderer.endColor = objectColor;
    }

    void Update()
    {
        if (!isTracking)
        {
            return;
        }

        timeSinceLastPoint += Time.deltaTime;

        if (timeSinceLastPoint >= updateInterval)
        {
            Vector3 currentPosition = transform.position;
            if (points.Count == 0 || Vector3.Distance(points[points.Count - 1], currentPosition) >= pointSpacing)
            {
                points.Add(currentPosition);
                if (points.Count > maxPoints)
                {
                    points.RemoveAt(0);
                }

                lineRenderer.positionCount = points.Count;
                lineRenderer.SetPositions(points.ToArray());
            }

            timeSinceLastPoint = 0f;
        }
    }

    public void StartTracking()
    {
        isTracking = true;
    }

    public void StopTracking()
    {
        isTracking = false;
    }

    Color GetObjectColor(GameObject obj)
    {
        Transform meshTransform = transform.Find("Mesh");
        if (meshTransform != null)
        {
            Renderer renderer = meshTransform.GetComponent<Renderer>();
            if (renderer != null && renderer.material != null)
            {
                return renderer.material.color;
            }
        }

        Debug.LogWarning("No Renderer or Material found on the object. Using default color.");
        return Color.white; // Default color if no material is found
    }
}
