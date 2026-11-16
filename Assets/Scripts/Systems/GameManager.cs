using TMPro;
using Unity.Cinemachine;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager instance;
    
    public GameObject ball;
    public TextMeshProUGUI lifeCountText;
    public Transform originePos;
    public CinemachineCamera currentCamera;
    private float timer;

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
        timer += Time.unscaledDeltaTime;
    }
}
