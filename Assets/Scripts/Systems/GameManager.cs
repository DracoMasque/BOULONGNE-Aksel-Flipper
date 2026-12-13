using TMPro;
using Unity.Cinemachine;
using UnityEngine;
using UnityEngine.Serialization;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    
    public GameObject ball;
    public TextMeshProUGUI lifeCountText;
    public Transform originePos;
    public CinemachineCamera currentCamera;
    [HideInInspector] public float seconde;
    [HideInInspector] public int minute;
    [HideInInspector] public int deathNumber;

    void Awake()
    {
        instance = this;
    }

    void Start()
    {
        SpawnBall();
    }
    
    public void SpawnBall()
    {
        ball.GetComponent<Rigidbody>().linearVelocity = Vector3.zero;
        ball.transform.position = originePos.position;
    }

    void Update()
    {
        seconde += Time.unscaledDeltaTime;
        if (seconde > 60)
        {
            minute++;
            seconde = 0;
        }
    }
}
