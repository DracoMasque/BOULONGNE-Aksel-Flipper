using Unity.Cinemachine;
using UnityEngine;

public class BumperNormal : MonoBehaviour
{
    [Range(10.0f,50.0f)] public float strenght;
    public Animation animation;
    public int score = 10;
    public bool giveScore = true;
    public float incremantModifier = 1.0f;
    public float globalForce = 1f;
    
    private CinemachineImpulseSource impulseSource;
    
    public Tutorial tuto;
    
    void Start()
    {
        impulseSource = GetComponent<CinemachineImpulseSource>();
    }
    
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
                if (tuto && tuto.bumperTutoDone)
                {
                    tuto.bumperPoint = true;
                    if (tuto.bumperMult && tuto.bumperPoint) tuto.BumperTutorialDone();
                }
            }
            else
            {
                ScoreManager.instance.zonesModifiers[ScoreManager.instance.activeZone] += incremantModifier;
                ScoreManager.instance.RefreshModifierText();
                impulseSource.GenerateImpulseWithForce(globalForce);
                if (tuto && tuto.bumperTutoDone)
                {
                    tuto.bumperMult = true;
                    if (tuto.bumperMult && tuto.bumperPoint) tuto.BumperTutorialDone();
                }
            }
        }
        animation.Play();
    }
}
