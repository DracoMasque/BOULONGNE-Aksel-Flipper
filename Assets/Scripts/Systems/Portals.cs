using Unity.Cinemachine;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

public class Portals : MonoBehaviour
{
    [SerializeField] private GameObject target;
    public Transform newSpawnPoint;
    public CinemachineCamera newCamera;
    public Zones targetZone;
    public Color newColor;

    private Camera Background;
    
    [SerializeField] private SceneAsset targetScene;
    [SerializeField] private bool changeScene = false;

    void Start()
    {
        Background = Camera.main;
        Background.clearFlags = CameraClearFlags.SolidColor;
    }

    void OnTriggerEnter(Collider other)
    {
        if (other.gameObject.tag == "Ball")
        {
            if (changeScene)
            {
                SceneManager.LoadScene(targetScene.name);
            }
            else
            {
                other.transform.position = target.transform.position;
                GameManager.instance.originePos = newSpawnPoint;
                GameManager.instance.currentCamera.gameObject.SetActive(false);
                newCamera.gameObject.SetActive(true);
                GameManager.instance.currentCamera = newCamera;
                ScoreManager.instance.activeZone = targetZone;
                ScoreManager.instance.RefreshModifierText();
                Background.backgroundColor = newColor;
            }
        }
    }
    
    
}
