using System;
using UnityEngine;

public class KillZone : MonoBehaviour
{
    void OnTriggerEnter(Collider collision)
    {
        if (collision.tag == "Ball")
        {
            GameManager.instance.SpawnBall();
            if (GameManager.instance.deathNumber < 4)
            {
                ScoreManager.instance.objectif = MathF.Round(ScoreManager.instance.objectif * 1.5f);
            }
            else if (GameManager.instance.deathNumber < 8)
            {
                ScoreManager.instance.objectif = MathF.Round(ScoreManager.instance.objectif * 1.3f);
            }
            else
            {
                ScoreManager.instance.objectif = MathF.Round(ScoreManager.instance.objectif * 1.1f);
            }
            ScoreManager.instance.AddScore(0);
            GameManager.instance.deathNumber++;
        }
    }
}
