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

    private void Awake()
    {
        instance = this;
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        scoreText = GameObject.Find("ScoreText").GetComponent<TextMeshProUGUI>();
        scoreAnimation = GameObject.Find("ScoreText").GetComponent<Animation>();
        modifierText = GameObject.Find("ModifierText").GetComponent<TextMeshProUGUI>();
        modifierAnimation = GameObject.Find("ModifierText").GetComponent<Animation>();
        RefreshScoreText();
        RefreshModifierText();
    }

    public void AddScore(float points)
    {
        score += points * zonesModifiers[activeZone];
        IsScoreObjetif();
        RefreshScoreText();
    }

    void RefreshScoreText()
    {
        if (scoreText != null)
        {
            scoreText.text = "Objectif : " + score + "/" + objectif;
            scoreAnimation.Play();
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
