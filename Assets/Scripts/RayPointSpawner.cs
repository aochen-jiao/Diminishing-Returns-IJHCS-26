using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.InputSystem;

public class RayPointSpawner : MonoBehaviour
{
    [Header("Ray Settings")]
    public Transform fingerTip;         
    public float rayLength = 10f;
    public LineRenderer lineRenderer;

    [Header("Ball Spawning")]
    public GameObject ballPrefab;
    public GameObject ballPrefab1;
    private bool toggle = false;
    public GameObject startPointPrefab;
    public Key ballSpawnKey = Key.T;
    
    [Header("End Point")]
    public GameObject endPointPrefab;
    public Key endPointSpawnKey = Key.G;

    private bool isPointing = false;

    void Update()
    {
        if (!isPointing)
        {
            lineRenderer.enabled = false;
            return;
        }

        // Enable the line renderer and set its positions
        lineRenderer.enabled = true;
        Vector3 origin = fingerTip.position;
        Vector3 direction = fingerTip.forward;

        lineRenderer.SetPosition(0, origin);

        // Raycast to find the target position
        if (Physics.Raycast(origin, direction, out RaycastHit hit, rayLength))
        {
            lineRenderer.SetPosition(1, hit.point);

            if (Keyboard.current[ballSpawnKey].wasPressedThisFrame)
            {
                Vector3 spawnPosition = hit.point;
                Quaternion spawnRotation = Quaternion.LookRotation(hit.normal);

                int currentBallNumber = ExperimentSceneManager.Instance.RequestBallSpawn();

                // Alternate between the two ball prefabs; fall back to ballPrefab if ballPrefab1 is unassigned.
                GameObject spawnedTarget = (toggle && ballPrefab1 != null) ? ballPrefab1 : ballPrefab;
                GameObject spawnedBall = Instantiate(spawnedTarget, spawnPosition, spawnRotation);
                toggle = !toggle;
                spawnedBall.name = $"Ball_{currentBallNumber}";
                Debug.Log($"Spawned ball at {spawnPosition}");

                GameObject startPoint = Instantiate(startPointPrefab, spawnPosition, spawnRotation);
                startPoint.name = $"StartPoint_{currentBallNumber}";
                // Set startpoint mesh renderer to false (invisible)
                startPoint.GetComponent<MeshRenderer>().enabled = false;
                Debug.Log($"Spawned start point at {spawnPosition}");
            }

            if (Keyboard.current[endPointSpawnKey].wasPressedThisFrame)
            {
                Vector3 spawnPosition = hit.point;
                Quaternion spawnRotation = Quaternion.LookRotation(hit.normal);
                Instantiate(endPointPrefab, spawnPosition, spawnRotation);
                Debug.Log($"Spawned end point at {spawnPosition}");
            }
        }
        else
        {
            lineRenderer.SetPosition(1, origin + direction * rayLength);
        }
    }

    public void OnPointGestureStarted()
    {
        isPointing = true;
    }

    public void OnPointGestureEnded()
    {
        isPointing = false;
    }
}
