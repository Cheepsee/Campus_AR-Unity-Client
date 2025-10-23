using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowArUco : MonoBehaviour
{
    Vector2 l_t, l_b, r_t, r_b; // 地图左上、左下、右上、右下四个角落的坐标
    Vector2 targetPos; // 目标位置坐标s
    Rigidbody rb;

    [SerializeField] float smoothTime = 0.3f;   // 阻尼时间，越小移动越快
    [SerializeField] float maxSpeed = 20f;     // 最大移动速度
    [SerializeField] float deadZone = 0.2f;     // 死区半径，位移的模小于此距离不移动

    Vector3 velocity = Vector3.zero;    // 当前速度，用于SmoothDamp函数
    private void Awake()
    {
        EventTable.OnMapInitialized += InitializeMapArea;
        EventTable.OnMarkerReceived += UpdateTarget;
    }
    private void Start()
    {
        targetPos = Vector2.zero;
        rb = GetComponent<Rigidbody>();
    }
    private void OnDestroy()
    {
        EventTable.OnMapInitialized -= InitializeMapArea;
        EventTable.OnMarkerReceived -= UpdateTarget;
    }

    private void Update()
    {
    }

    private void FixedUpdate()
    {
        //rb.MovePosition(new Vector3(targetPos.x, targetPos.y, transform.position.z));
        // 平滑移动到目标位置
        Vector3 curPos = transform.position;
        Vector3 targetPos3D = new Vector3(targetPos.x, targetPos.y, curPos.z);

        float distance = Vector3.Distance(curPos, targetPos3D);
        if(distance > deadZone)
        {
            Vector3 interPos = Vector3.SmoothDamp(curPos, targetPos3D, ref velocity, smoothTime, maxSpeed, Time.fixedDeltaTime);
            rb.MovePosition(interPos);
        }
        else
        {
            velocity = Vector3.zero;
        }
        
        
    }

    // 初始化活动区域的四个角落：左上、左下、右上、右下
    void InitializeMapArea(Vector2 l_t, Vector2 l_b, Vector2 r_t, Vector2 r_b)
    {
        this.l_t = l_t;
        this.l_b = l_b;
        this.r_t = r_t;
        this.r_b = r_b;
    }

    void UpdateTarget(float u, float v)
    {
        v = 1.0f - v; // 取反v坐标，因为uv坐标系的y轴和Unity的y轴方向相反
        targetPos = new Vector2(
            Mathf.Lerp(l_t.x, r_t.x, u),
            Mathf.Lerp(l_b.y, l_t.y, v)
        );
        // Debug.Log(targetPos);
        // rb.MovePosition(new Vector3(targetPos.x, targetPos.y, transform.position.z));
    }

    
}
