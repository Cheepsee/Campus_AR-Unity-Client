
using UnityEngine;
using WebSocketSharp;
using System;
using System.Collections.Generic;

[Serializable] public class Marker { public int id;  public float[] uv; }
[Serializable] public class Payload { public List<Marker> markers; public double ts; }

public class WSClient : MonoBehaviour {
    public string wsUrl = "ws://127.0.0.1:8765";
    WebSocket ws;
    private Stack<Marker> markerStack = new Stack<Marker>();
    void Start() {
        try
        {
            ws = new WebSocket(wsUrl);
            Debug.Log("WebSocket Connected Successfully!!!");
        }
        catch (Exception e)
        {
            Debug.LogWarning($"WebSocket Connecting failed!!!: {e}");
        }
        
        ws.OnMessage += (s, e) => {
            try {
                var p = JsonUtility.FromJson<Payload>(e.Data);
                if (p != null && p.markers != null) {
                    foreach (var m in p.markers) {
                        EventTable.TriggerMarkerReceived(m.uv[0], m.uv[1]);
                        // markerStack.Push(m);
                        // string uv = (m.uv != null && m.uv.Length==2) ? $"({m.uv[0]:F3},{m.uv[1]:F3})" : "None";
                        // Debug.Log($"Marker {m.id}, uv={uv}");
                        // TODO: Map uv to regions and trigger effects.
                    }
                }
            } catch (Exception ex) { Debug.LogWarning("Parse failed: "+ex.Message); }
        };
        ws.ConnectAsync();
    }
    //public Marker get_laterst_position()
    //{
    //    Marker latestPos = markerStack.Count > 0 ? markerStack.Pop() : null;
    //    markerStack.Clear();
    //    return latestPos;
    //}
    void OnDestroy(){ try{ if(ws!=null && ws.IsAlive) ws.CloseAsync(); }catch{} }

}
