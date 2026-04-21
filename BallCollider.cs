using UnityEngine;
using UnityEngine.InputSystem;
using Unity.Mathematics;
using static GameStateManager;

public class BallCollider : MonoBehaviour
{
    public Rigidbody player;
    public Rigidbody autoRacket;
    public GameStateManager state;
    InputAction returnAction; // At any point launch the ball towards the autoracket.
    Rigidbody myRigidbody; // rigid body of the ball

    Rigidbody? launchTarget;
    Vector3 targetOffset;
    

    void Start()
    {
        Debug.Log("Starting Ball collider...");
        returnAction = InputSystem.actions.FindAction("Return");
        myRigidbody = GetComponentInParent<Rigidbody>();
        myRigidbody.linearDamping = 1.25f;
        launchTarget = null;
    }

    // Update is called once per frame
    void Update()
    {
        if(returnAction.WasPressedThisFrame())
        {
            Debug.Log("Returning ball to auto racket!");
            launchBall(autoRacket, new Vector3(0f, 0f, 0f));
        }

        if(myRigidbody.position.magnitude > 50)
        {
            myRigidbody.linearVelocity *= 0f;
        }
    }
    
    void FixedUpdate()
    {
        if(launchTarget is not null)
        {
            launchBall(launchTarget, targetOffset);
            launchTarget = null;
        }
    }
    

    public Vector3 position()
    {
        return myRigidbody.position;
    }

    public void setPosition(Vector3 pos)
    {
        myRigidbody.linearVelocity = new Vector3(0f, 0f, 0f);
        myRigidbody.MovePosition(pos);
    }
    public void launchBall(Rigidbody target, Vector3 offset)
    {
        // based on cannon code from https://discussions.unity.com/t/how-to-calculate-force-needed-to-jump-towards-target-point/607902/6
        Debug.Log("Launching ball from " + myRigidbody.position + " to " + target.position);
        var p = target.position + offset;
        var g = Physics.gravity.magnitude;

        var angle = UnityEngine.Random.Range(15.0f, 25f) * Mathf.Deg2Rad; // random angle

        Vector3 planarTarget = new Vector3(p.x, 0, p.z);
        Vector3 planarPostion = new Vector3(transform.position.x, 0, transform.position.z);

        // Planar distance between objects
        float distance = Vector3.Distance(planarTarget, planarPostion);
        // Distance along the y axis between objects
        float yOffset = transform.position.y - p.y;

        float initialVelocity = (1 / Mathf.Cos(angle)) * Mathf.Sqrt((0.5f * g * Mathf.Pow(distance, 2)) / (distance * Mathf.Tan(angle) + yOffset));
        if(float.IsNaN(initialVelocity)) { // Better NaN check
            Debug.Log("Got NAN ... returning");
            myRigidbody.linearVelocity = Vector3.zero;
            return;
        }

        Vector3 velocity = new Vector3(0, initialVelocity * Mathf.Sin(angle), initialVelocity * Mathf.Cos(angle));
    
        float angleBetweenObjects = Vector3.SignedAngle(Vector3.forward, planarTarget - planarPostion, Vector3.up);
    
        Vector3 finalVelocity = Quaternion.AngleAxis(angleBetweenObjects, Vector3.up) * velocity;
        // Fire!
        myRigidbody.linearVelocity = finalVelocity;
    }   
    private void OnCollisionEnter(Collision collision)
    {
        CollideZone zone = CollideZone.Ground;
        var contact = collision.contacts[0].otherCollider.name;
        var point = collision.contacts[0].point;
        Debug.Log("Collided with " + contact);
        if(contact == "AutoRacket")
        {
            launchTarget = player;
            targetOffset = new Vector3(
                UnityEngine.Random.Range(-0.5f, 0.5f),
                UnityEngine.Random.Range(-0.5f, 0.5f),
                UnityEngine.Random.Range(-0.5f, 0.5f)
            );
            zone = CollideZone.Player2Paddle;
        }
        else if(contact == "Racket")
        {
            zone = CollideZone.Player1Paddle;
            var normal = collision.contacts[0].normal;

            targetOffset = new Vector3(0f, 0f, 0f);
            launchTarget = autoRacket;
        }
        else if(contact == "Table")
        {
            if(point.z > 0)
            {
                zone = CollideZone.Player2Table;
            }
            else
            {
                zone = CollideZone.Player1Table;
            }
        }
        else
        {
            zone = CollideZone.Ground;
        }

        state.HandleBallCollision(zone);
    }
}
