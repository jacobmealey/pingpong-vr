using UnityEngine;
using Unity.Mathematics;
using UnityEngine.InputSystem;  // 1. The Input System "using" statement

public class BallTracker : MonoBehaviour
{
    public BallCollider pingPongBall;
    public Rigidbody target;
    public float acceleration = 0.001f;
    public float maxVelocity = 10.0f;

    Vector3 originalPosition;
    Rigidbody paddleRigidbody;
    bool shouldserver = false;

    InputAction serveAction;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        serveAction = InputSystem.actions.FindAction("Serve");
        paddleRigidbody = GetComponentInParent<Rigidbody>();
        originalPosition = paddleRigidbody.position;
    }

    // Update is called once per frame
    void Update()
    {
        if(serveAction.WasPressedThisFrame()) {
            shouldserver = true;
        }
    }
    void FixedUpdate()
    {
        if(shouldserver) {
            paddleRigidbody.position = originalPosition;
            pingPongBall.setPosition(originalPosition - new Vector3(0f, 0f, 0.15f));
            pingPongBall.launchBall(target, new Vector3(0f, 0f, 0f));
            shouldserver = false;
            return;
        }

        paddleRigidbody.MovePosition(
            new Vector3(
                pingPongBall.position().x,
                pingPongBall.position().y,
                transform.position.z
            )
        );
        
    }

}
