using System;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.Serialization;

public class Bumper : MonoBehaviour
{
    [Range(10.0f,50.0f)] public float strenght;
    public Animation animation;
    public float score = 10;
    public bool giveScore = true;
    public float incremantModifier = 1.0f;
    
    private void OnCollisionEnter(Collision collision)
    {
        Vector3 force;
        force = (collision.transform.position - transform.position).normalized*strenght;
        collision.rigidbody.AddForce(force, ForceMode.Impulse);
        
        if(ScoreManager.instance != null)
        {
            if (giveScore)
            {
                ScoreManager.instance.AddScore(score);
            }
            else
            {
                ScoreManager.instance.zonesModifiers[ScoreManager.instance.activeZone] += incremantModifier;
                ScoreManager.instance.RefreshModifierText();
            }
        }
        
        animation.Play();
    }
}
