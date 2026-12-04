using TMPro;
using UnityEngine;
using UnityEngine.Serialization;

public class EndPortal : MonoBehaviour
{
    [SerializeField] private GameObject UI;
    
    [Header("End Game")]
    [SerializeField] private GameObject endGameScreen;
    [SerializeField] private TextMeshProUGUI timeText;

    void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Ball"))
        {
            
            Time.timeScale = 0;
            endGameScreen.SetActive(true);
            timeText.text = GameManager.instance.minute + "MIN "+ Mathf.Floor(GameManager.instance.seconde) +"S"
                /*string.Format("{00 min 00 s}", GameManager.instance.minute, Mathf.Floor(GameManager.instance.seconde))*/;
            UI.SetActive(false);
        }
    }
}
