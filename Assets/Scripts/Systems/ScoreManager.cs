using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;
    
    public TextMeshProUGUI scoreText;
    public TextMeshProUGUI modifierText;
    public float score;
    public float objectif = 500;
    
    [SerializeField] public Dictionary<Zones, float> zonesModifiers =  new Dictionary<Zones, float>()
    {
        { Zones.Zone1, 1f },
        { Zones.Zone2, 0.5f },
        { Zones.Zone3, 2f },
    };
    [HideInInspector] public Zones activeZone = Zones.Zone1;

    private void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText = GameObject.Find("ScoreText").GetComponent<TextMeshProUGUI>();
        modifierText = GameObject.Find("ModifierText").GetComponent<TextMeshProUGUI>();
        RefreshScoreText();
        RefreshModifierText();
    }

    public void AddScore(float points)
    {
        score += points * zonesModifiers[activeZone];
        score = Mathf.Clamp(score, 0, objectif);
        RefreshScoreText();
    }

    void RefreshScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Objectif : " + score + "/" + objectif;
        }
    }
    
    public void RefreshModifierText()
    {
        if (modifierText != null)
        {
            modifierText.text = "X" + zonesModifiers[activeZone];
        }
    }
}
