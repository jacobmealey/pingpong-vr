using UnityEngine;
using TMPro;

public class ScoreTrack : MonoBehaviour
{
    public GameStateManager state;
    public TextMeshPro player1text; 
    public TextMeshPro player2text; 
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        var (p1score, p2score) = state.getScore();
        player1text.SetText("{}", p1score);
        player2text.SetText("{}", p2score);
    }
}
