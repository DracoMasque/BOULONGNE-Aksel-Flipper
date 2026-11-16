using System;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

public class RecupItem : MonoBehaviour
{
    public List<GameObject> propultionItems;
    public TextMeshProUGUI dashNumber;
    
    [SerializeField] private Tutorial tuto;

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
    }
}
