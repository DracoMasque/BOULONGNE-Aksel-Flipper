using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RecupItem : MonoBehaviour
{
    public List<GameObject> propultionItems;
    public TextMeshProUGUI dashNumber;
    private Animation dashNumberAnimation;
    
    [SerializeField] private Tutorial tuto;

    void Start()
    {
        dashNumberAnimation = dashNumber.gameObject.GetComponentInParent<Animation>();    
    }
    
    private void OnTriggerEnter(Collider other)
    {
        if (other.tag == "PropultionItem")
        {
            propultionItems.Add(other.gameObject);
            other.gameObject.SetActive(false);
            RefreshNumber();
            if (tuto != null && tuto.itemRecupTextDone)
            {
                tuto.RecupItemDone();
            }
        }
    }

    public void RefreshNumber()
    {
        dashNumber.text = propultionItems.Count.ToString();
        dashNumberAnimation.Play();
    }
}
