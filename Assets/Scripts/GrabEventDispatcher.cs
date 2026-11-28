using Oculus.Interaction;
using UnityEngine;

[RequireComponent(typeof(InteractableGroupView))]
[RequireComponent(typeof(TrajectoryVisualizer))]
public class GrabEventDispatcher : MonoBehaviour
{
    private InteractableGroupView groupView;
    private TrajectoryVisualizer trajectoryVisualizer;

    private bool wasGrabbing = false;

    void Awake()
    {
        groupView = GetComponent<InteractableGroupView>();
        trajectoryVisualizer = GetComponent<TrajectoryVisualizer>();

        if (trajectoryVisualizer == null)
        {
            Debug.LogWarning("TrajectoryVisualizer not found.");
        }
    }

    void Update()
    {
        if (groupView == null || trajectoryVisualizer == null) return;

        bool isGrabbing = groupView.State == InteractableState.Select;

        if (isGrabbing && !wasGrabbing)
        {
            trajectoryVisualizer.StartTracking();
        }
        else if (!isGrabbing && wasGrabbing)
        {
            trajectoryVisualizer.StopTracking();
        }

        wasGrabbing = isGrabbing;
    }
}
