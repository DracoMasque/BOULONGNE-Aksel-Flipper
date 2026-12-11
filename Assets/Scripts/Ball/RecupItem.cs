using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RecupItem : MonoBehaviour
{
    public List<GameObject> propultionItems;
    public TextMeshProUGUI dashNumber;
    [SerializeField] private Animation dashNumberAnimation;
    
    [SerializeField] private Tutorial tuto;

    void Start()
    {
        if (!dashNumberAnimation) dashNumberAnimation = dashNumber.GetComponentInParent<Animation>();    
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "PropultionItem")
        {
            propultionItems.Add(other.gameObject);
            other.gameObject.SetActive(false);
            RefreshNumber();
            if (tuto && tuto.itemRecupTutoDone)
            {
                tuto.ItemRecupTutorialDone();
            }
        }
    }

    public void RefreshNumber()
    {
        dashNumber.text = propultionItems.Count.ToString();
        dashNumberAnimation.Play();
    }
}
