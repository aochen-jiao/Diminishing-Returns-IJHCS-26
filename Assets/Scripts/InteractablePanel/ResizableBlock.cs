using UnityEngine;

[RequireComponent(typeof(MeshFilter))]
[RequireComponent(typeof(BoxCollider))]
public class ResizableBlock : MonoBehaviour
{
    public Transform handle;
    public float rightEdgeXThreshold = -0.2f;

    private MeshFilter meshFilter;
    private BoxCollider boxCollider;

    private Mesh deformingMesh;
    private Vector3[] originalVertices;
    private Vector3[] modifiedVertices;

    void Start()
    {
        meshFilter = GetComponent<MeshFilter>();
        boxCollider = GetComponent<BoxCollider>();

        deformingMesh = meshFilter.mesh;
        originalVertices = deformingMesh.vertices;
        modifiedVertices = new Vector3[originalVertices.Length];
        originalVertices.CopyTo(modifiedVertices, 0);
    }

    void LateUpdate()
    {
        if (handle == null) return;

        Vector3 handleLocal = transform.InverseTransformPoint(handle.position);
        float targetX = handleLocal.x;

        for (int i = 0; i < originalVertices.Length; i++)
        {
            Vector3 v = originalVertices[i];
            if (v.x >= rightEdgeXThreshold)
                v.x = targetX;

            modifiedVertices[i] = v;
        }

        deformingMesh.vertices = modifiedVertices;
        deformingMesh.RecalculateNormals();
        deformingMesh.RecalculateBounds();

        meshFilter.mesh = deformingMesh;

        UpdateBoxCollider(deformingMesh.bounds);
    }

    private void UpdateBoxCollider(Bounds meshBounds)
    {
        boxCollider.center = meshBounds.center;
        boxCollider.size = meshBounds.size;
    }
}
