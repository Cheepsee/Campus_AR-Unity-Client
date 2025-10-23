using System;
using UnityEngine;

public static class EventTable
{
    // 位置信息接收事件
    public static event Action<float, float> OnMarkerReceived;

    // 地图区域初始化事件
    public static event Action<Vector2, Vector2, Vector2, Vector2> OnMapInitialized;

    public static void TriggerMarkerReceived(float u, float v)
    {
        OnMarkerReceived?.Invoke(u, v);
    }
    public static void TriggerMapInitialized(Vector2 l_t, Vector2 l_b, Vector2 r_t, Vector2 r_b)
    {
        OnMapInitialized?.Invoke(l_t, l_b, r_t, r_b);
    }
}
