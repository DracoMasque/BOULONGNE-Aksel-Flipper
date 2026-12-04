using UnityEngine;

public class BumperNormal : MonoBehaviour
{
    [Range(10.0f,50.0f)] public float strenght;
    public Animation animation;
    public int score = 10;
    public bool giveScore = true;
    public float incremantModifier = 1.0f;
    
    private void OnCollisionEnter(Collision collision)
    {
        Vector3 force;
        force = -collision.contacts[0].normal*strenght;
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
