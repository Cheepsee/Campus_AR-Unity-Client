using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class MapInitialize : MonoBehaviour
{
    // Start is called before the first frame update
    void Start()
    {
        InitializeCorners();
    }

    void InitializeCorners()
    {
        Bounds bounds = GetComponent<MeshRenderer>().bounds;
        Vector3 center = bounds.center;
        Vector3 extents = bounds.extents;
        // 计算四个角的世界坐标
        Vector2 l_t = new Vector2(center.x - extents.x, center.y + extents.y);
        Vector2 l_b = new Vector2(center.x - extents.x, center.y - extents.y);
        Vector2 r_t = new Vector2(center.x + extents.x, center.y + extents.y);
        Vector2 r_b = new Vector2(center.x + extents.x, center.y - extents.y);

        EventTable.TriggerMapInitialized(
            l_t,   // 左上角
            l_b,   // 左下角
            r_t,   // 右上角
            r_b    // 右下角
        );
    }
}
