using System.Collections.Generic;
using System.Threading;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class Grid : MonoBehaviour
{
    public static Grid instance;

    // Camera
    public Camera cam;

    // Grid
    public GameObject gridObj = null;
    private List<(LineRenderer lr, Vector3 p0, Vector3 p1)> originLines = new List<(LineRenderer, Vector3, Vector3)>();

    public Vector3 gridOffset = new Vector3(0, -0.9f, 0);

    // Line Values
    public Material defaultMaterial;
    public Color startColor;
    public Color endColor;
    public float startWidth = 0.3f;
    public float endWidth = 0.3f;

    // Variables
    public bool isGrid = false;

    void Start()
    {
        instance = this;
    }

    private void Update()
    {
        if (isGrid)
        {
            if (gridObj != null)
                PullingGrid();
        }
    }

    void FixedUpdate()
    {
        if (isGrid)
        {
            if (gridObj == null)
                CreateGrid();
        }
        else
        {
            if (gridObj != null)
            {
                DeleteGrid();
            }
        }
    }

    public void CreateGrid()
    {
        gridObj = GameObject.Find("Grid");
        if(gridObj == null)
            gridObj = new GameObject("Grid");

        DrawGrid();
    }

    void DrawGrid()
    {
        float height = (cam.orthographicSize * 2) * 1.5f; // Screen.height * 1.5f;
        float width = (height * (Screen.width / Screen.height)) * 1.5f;
        float noteInterval = GeneralValue.noteInterval;

        // Draw Vertical Line
        for (int w = 0; (int)(width/noteInterval) > w; w++)
        {
            Vector3 startPos = new Vector3((-width / 2) + (w * noteInterval), height / 2, 0);
            Vector3 endPos = new Vector3((-width / 2) + (w * noteInterval), -height / 2, 0);
            CreateLine("ver" + w, startPos + gridOffset, endPos + gridOffset);
        }
        // Draw Horizontal Line
        for (int h = 0; (int)(height/noteInterval) > h; h++)
        {
            Vector3 startPos = new Vector3(width / 2, (-height / 2) + (h * noteInterval), 0);
            Vector3 endPos = new Vector3(-width / 2, (-height / 2) + (h * noteInterval), 0);
            CreateLine("hor" + h, startPos + gridOffset, endPos + gridOffset);
        }
    }

    void CreateLine(string id, Vector3 startPos, Vector3 endPos)
    {
        GameObject lineObj = new GameObject("Line_" + id);
        lineObj.transform.parent = gridObj.transform;
        lineObj.transform.position = Vector3.zero;

        LineRenderer curLine = lineObj.AddComponent<LineRenderer>();
        curLine.material = defaultMaterial;
        curLine.startColor = startColor;
        curLine.endColor = endColor;
        curLine.startWidth = startWidth;
        curLine.endWidth = endWidth;
        curLine.numCornerVertices = 5;
        curLine.numCapVertices = 5;

        curLine.positionCount = 2;

        curLine.SetPosition(0, startPos);
        curLine.SetPosition(1, endPos);

        originLines.Add((curLine, startPos, endPos));
    }

    public void DeleteGrid()
    {
        foreach (var lineObjs in gridObj.GetComponentsInChildren<LineRenderer>())
        {
            GameObject.Destroy(lineObjs.gameObject);
        }
        originLines.Clear();
        gridObj = null;
    }

    public void PullingGrid()
    {
        Vector3 camPos = cam.transform.position;
        float interval = GeneralValue.noteInterval;

        // 카메라 위치를 interval 단위로 스냅
        float snapX = Mathf.Floor(camPos.x / interval) * interval;
        float snapY = Mathf.Floor(camPos.y / interval) * interval;

        Vector3 offset = new Vector3(snapX, snapY, 0);

        // 원본 위치 + offset 적용
        for (int i = 0; i < originLines.Count; i++)
        {
            var data = originLines[i];
            data.lr.SetPosition(0, data.p0 + offset);
            data.lr.SetPosition(1, data.p1 + offset);
        }
    }
}
