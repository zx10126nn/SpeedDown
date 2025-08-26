using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class LineRender : MonoBehaviour
{
    private LineRenderer lineRenderer;

    public Transform startPoint;
    public Transform endPoint;

    void Start()
    {
        lineRenderer = GetComponent<LineRenderer>();
    }

    void Update()
    {
        lineRenderer.SetPosition(0,startPoint.position);
        lineRenderer.SetPosition(1,endPoint.position);
    }
}
