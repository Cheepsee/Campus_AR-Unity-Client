using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class FollowMouse : MonoBehaviour
{
    public float accMultiplier = 10f;
    public float maxSpeed = 30f;
    public float accDecay = 5f;
    public float velocityDecay = 3f;
    public float mouseSensitivity = 0.1f;
    // public float decayThreshold = 100f;

    private Vector3 velocity = Vector3.zero;
    private Vector3 acc = Vector3.zero;
    private Rigidbody rb;

    void Start()
    {
        rb = GetComponent<Rigidbody>();
    }

    // Update is called once per frame
    void Update()
    {
        float mouseX = Input.GetAxis("Mouse X");
        float mouseY = Input.GetAxis("Mouse Y");
        acc = new Vector3(mouseX, mouseY, 0f) * accMultiplier * mouseSensitivity;

        if (velocity.magnitude > maxSpeed)
            velocity = velocity.normalized * maxSpeed;
        else
            velocity += acc * Time.deltaTime;

        acc = Vector3.Lerp(acc, Vector3.zero, accDecay * Time.deltaTime);
        velocity = Vector3.Lerp(velocity, Vector3.zero, velocityDecay * Time.deltaTime);

        rb.velocity = velocity;
    }
}
