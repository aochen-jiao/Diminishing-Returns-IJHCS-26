using UnityEngine;
using Oculus.Interaction;
using TMPro;

public class BlockUnifiedInteractionRecorder : MonoBehaviour
{
    [Header("Interactable View for block itself (Visuals)")]
    public InteractableGroupView blockView;

    [Header("Interactable View for handle")]
    public InteractableGroupView handleView;

    [Header("Handle Transform")]
    public Transform handle;

    [Header("Block ID")]
    public TextMeshProUGUI segmentLabel;

    private InteractableState prevBlockState;
    private InteractableState prevHandleState;

    private Mesh mesh;

    private float recordedStartPosition;
    private float recordedStartLength;

    private string currentInteractionType = null;

    void Start()
    {
        if (blockView == null || handleView == null || handle == null)
        {
            Debug.LogError("[BlockUnifiedInteractionRecorder] Missing references.");
            enabled = false;
            return;
        }

        MeshFilter mf = GetComponent<MeshFilter>();
        if (mf == null)
        {
            Debug.LogError("[BlockUnifiedInteractionRecorder] No MeshFilter found.");
            enabled = false;
            return;
        }

        mesh = mf.mesh;

        prevBlockState = blockView.State;
        prevHandleState = handleView.State;
    }

    void Update()
    {
        InteractableState currBlock = blockView.State;
        InteractableState currHandle = handleView.State;

        // Drag: block is grabbed
        if (currBlock == InteractableState.Select && prevBlockState != InteractableState.Select)
        {
            currentInteractionType = "drag";
            RecordStart();
        }

        if (currBlock != InteractableState.Select && prevBlockState == InteractableState.Select && currentInteractionType == "drag")
        {
            RecordEnd("drag");
            currentInteractionType = null;
        }

        // Scale: handle is grabbed
        if (currHandle == InteractableState.Select && prevHandleState != InteractableState.Select)
        {
            currentInteractionType = "scale";
            RecordStart();
        }

        if (currHandle != InteractableState.Select && prevHandleState == InteractableState.Select && currentInteractionType == "scale")
        {
            RecordEnd("scale");
            currentInteractionType = null;
        }

        prevBlockState = currBlock;
        prevHandleState = currHandle;
    }

    void RecordStart()
    {
        recordedStartPosition = GetLeftEdgeXInParent();
        recordedStartLength = GetMeshLengthX();
        PanelLogger.Instance?.RecordStart(segmentLabel.text, currentInteractionType, recordedStartPosition, recordedStartLength);
    }

    void RecordEnd(string type)
    {
        float endPosition = GetLeftEdgeXInParent();
        float endLength = GetMeshLengthX();
        PanelLogger.Instance?.RecordEnd(segmentLabel.text, type, endPosition, endLength);
    }

    float GetLeftEdgeXInParent()
    {
        if (mesh == null || transform.parent == null) return 0f;

        float minX = float.MaxValue;
        foreach (var v in mesh.vertices)
        {
            Vector3 world = transform.TransformPoint(v);
            Vector3 parentLocal = transform.parent.InverseTransformPoint(world);
            if (parentLocal.x < minX)
                minX = parentLocal.x;
        }
        return transform.parent.transform.localPosition.x + minX * transform.localScale.x;
    }

    float GetMeshLengthX()
    {
        float minX = float.MaxValue;
        float maxX = float.MinValue;
        foreach (var v in mesh.vertices)
        {
            if (v.x < minX) minX = v.x;
            if (v.x > maxX) maxX = v.x;
        }
        return maxX - minX;
    }
}
