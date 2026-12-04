using System;
using UnityEngine;

public class KillZone : MonoBehaviour
{
    
    
    void OnTriggerEnter(Collider collision)
    {
        if (collision.tag == "Ball")
        {
            GameManager.instance.SpawnBall();
            ScoreManager.instance.objectif = MathF.Round(ScoreManager.instance.objectif * 1.5f);
            ScoreManager.instance.AddScore(0);
        }
    }
}
