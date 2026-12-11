using System.Collections;
using UnityEngine;
using UnityEngine.Serialization;

public class Tutorial : MonoBehaviour
{
    public GameObject paddleText;
    public GameObject bumperHolder;
    public GameObject bumperText;
    public GameObject itemHolder;
    public GameObject itemRecupText;
    public GameObject itemText;
    public GameObject portal;
    public GameObject portalText;

    [HideInInspector] public bool paddleInputTutoDone = true;
    [HideInInspector] public bool bumperTutoDone = true;
    [HideInInspector] public bool itemRecupTutoDone = true;
    [HideInInspector] public bool itemTutoDone = true;

    [HideInInspector] public bool bumperPoint;
    [HideInInspector] public bool bumperMult;
    
    Coroutine currentCoroutine = null;

    public void PaddleTutorialDone()
    {
        if (currentCoroutine != null) StopCoroutine(currentCoroutine);
        StartCoroutine(ChangeTexte(bumperText, paddleText, bumperHolder));
        paddleInputTutoDone = false;
    }

    public void BumperTutorialDone()
    {
        if (bumperPoint && bumperMult)
        {
            if (currentCoroutine != null) StopCoroutine(currentCoroutine);
            StartCoroutine(ChangeTexte(itemRecupText, bumperText, itemHolder));
            bumperTutoDone = false;
        }
    }

    public void ItemRecupTutorialDone()
    {
        if (currentCoroutine != null) StopCoroutine(currentCoroutine);
        StartCoroutine(ChangeTexte(itemText, itemRecupText));
        itemRecupTutoDone = false;
    }

    public void ItemTutorialDone()
    {
        if (currentCoroutine != null) StopCoroutine(currentCoroutine);
        StartCoroutine(ChangeTexte(portalText, itemText, portal));
        itemTutoDone = false;
    }

    private IEnumerator ChangeTexte(GameObject textToApear, GameObject textToDeapear, GameObject objectToApear = null)
    {
        yield return new WaitForSeconds(2f);
        textToApear.SetActive(true);
        textToDeapear.SetActive(false);
        if (objectToApear) objectToApear.SetActive(true);
    }
}
