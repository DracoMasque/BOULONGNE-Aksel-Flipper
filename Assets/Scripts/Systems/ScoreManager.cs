using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class ScoreManager : MonoBehaviour
{
    public static ScoreManager instance;
    
    public TextMeshProUGUI scoreText;
    private Animation scoreAnimation;
    public TextMeshProUGUI modifierText;
    private Animation modifierAnimation;
    public float score;
    public float objectif = 500;
    
    [SerializeField] public Dictionary<Zones, float> zonesModifiers =  new Dictionary<Zones, float>()
    {
        { Zones.Zone1, 1f },
        { Zones.Zone2, 0.5f },
        { Zones.Zone3, 2f },
    };
    [HideInInspector] public Zones activeZone = Zones.Zone1;
    
    [SerializeField] private GameObject endPortalCountainer;

    public Tutorial tuto;

    private void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if (!tuto)
        {
            scoreText = GameObject.Find("ScoreText").GetComponent<TextMeshProUGUI>();
            modifierText = GameObject.Find("ModifierText").GetComponent<TextMeshProUGUI>();
        }
        scoreAnimation = scoreText.GetComponent<Animation>();
        modifierAnimation = modifierText.GetComponent<Animation>();
        RefreshScoreText();
        RefreshModifierText();
    }

    public void AddScore(float points)
    {
        score += points * zonesModifiers[activeZone];
        if (!tuto) IsScoreObjetif();
        RefreshScoreText();
    }

    void RefreshScoreText()
    {
        if (scoreText != null)
        {
            if (tuto)
            {
                scoreText.text = score.ToString();
                scoreAnimation.Play();
            }
            else
            {
                scoreText.text = "Objectif : " + score + "/" + objectif;
                scoreAnimation.Play(); 
            }
        }
    }
    
    public void RefreshModifierText()
    {
        if (modifierText != null)
        {
            modifierText.text = "X" + zonesModifiers[activeZone];
            modifierAnimation.Play();
        }
    }

    void IsScoreObjetif()
    {
        if (score >= objectif)
        {
            endPortalCountainer.SetActive(true);
        }
        else
        {
            endPortalCountainer.SetActive(false);
        }
    }
}
