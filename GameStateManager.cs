using UnityEngine;

public class GameStateManager : MonoBehaviour
{
    public enum CollideZone {
        Player1Paddle,
        Player2Paddle,
        Player1Table,
        Player2Table,
        Ground
    };

    public enum PlayerPossession {
        Player1,
        Player2,
    };

    private PlayerPossession possession = PlayerPossession.Player1;
    private CollideZone previousZone = CollideZone.Player1Paddle;
    private int player1Score = 0;
    private int player2score = 0;
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        Debug.Log("Starting game state manager...");
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    // The only thing that can happen is the ball hits either a paddle, the table
    // or the ground. This is a state machine driven architecture. The transitions
    // generally are:
    //  p1 has control of the ball, which happens in a couple of ways
    //    1. p1 touches the ball
    //    2. The ball lands on p1 side.
    //  If the ball double bounces on a side, or hits the ground, then p2 gains a
    //  point - assuming p1 is in possession of the ball.
    public void HandleBallCollision(CollideZone zone) {
        // Handle changes in possession
        if (zone == CollideZone.Player1Paddle || zone == CollideZone.Player1Table)
        {
            possession = PlayerPossession.Player1;
        }
        else if (zone == CollideZone.Player2Paddle || zone == CollideZone.Player2Table)
        {
            possession = PlayerPossession.Player2;
        }

        // handle hitting the ground
        if (zone == CollideZone.Ground)
        {
            if (possession == PlayerPossession.Player1)
            {
                player2score++;
                Serve(PlayerPossession.Player2);
            }
            else
            {
                player1Score++;
                Serve(PlayerPossession.Player1);
            }
        }

        previousZone = zone;
    }

    public PlayerPossession getPossession()
    {
        return possession;
    }

    public (int, int) getScore()
    {
        return (player1Score, player2score);
    }

    private void Serve(PlayerPossession player)
    {
        possession = player;
        // do something with resetting ball controls?
    }
}
