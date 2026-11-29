using UnityEngine;
using System.Collections.Generic;

public class VerletRope : MonoBehaviour
{
    [Header("绳索参数")]
    public int nodeCount = 80;
    public float segmentLength = 0.05f;
    public int constraintIterations = 10;
    public Vector3 gravity = new Vector3(0, -9.81f, 0);
    public float damping = 0.98f;

    [Header("固定点")]
    public Transform anchor;
    public Vector3 anchorOffset = Vector3.zero;

    [Header("渲染")]
    public float ropeRadius = 0.02f;

    private List<Vector3> currentPositions = new List<Vector3>();
    private List<Vector3> previousPositions = new List<Vector3>();
    private LineRenderer lineRenderer;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
        lineRenderer.positionCount = nodeCount;
        lineRenderer.startWidth = ropeRadius;
        lineRenderer.endWidth = ropeRadius;
        lineRenderer.useWorldSpace = true;

        Vector3 startPos = anchor != null ? anchor.position : transform.position;
        for (int i = 0; i < nodeCount; i++)
        {
            Vector3 pos = startPos + Vector3.down * (segmentLength * i);
            currentPositions.Add(pos);
            previousPositions.Add(pos);
        }
    }

    void FixedUpdate()
    {
        float dt = Time.fixedDeltaTime;

        if (anchor != null)
        {
            currentPositions[0] = anchor.position + anchorOffset;
            previousPositions[0] = currentPositions[0];
        }

        for (int i = 1; i < nodeCount; i++)
        {
            Vector3 velocity = (currentPositions[i] - previousPositions[i]) * damping;
            previousPositions[i] = currentPositions[i];
            currentPositions[i] += velocity + gravity * (dt * dt);
        }

        for (int iter = 0; iter < constraintIterations; iter++)
        {
            if (anchor != null)
                currentPositions[0] = anchor.position + anchorOffset;

            for (int i = 0; i < nodeCount - 1; i++)
            {
                Vector3 delta = currentPositions[i + 1] - currentPositions[i];
                float dist = delta.magnitude;
                if (dist <= 0.0001f) continue;
                float difference = (dist - segmentLength) / dist;

                if (i == 0)
                {
                    currentPositions[i + 1] -= delta * difference;
                }
                else
                {
                    currentPositions[i] += delta * difference * 0.5f;
                    currentPositions[i + 1] -= delta * difference * 0.5f;
                }
            }
        }

        lineRenderer.SetPositions(currentPositions.ToArray());
    }
}