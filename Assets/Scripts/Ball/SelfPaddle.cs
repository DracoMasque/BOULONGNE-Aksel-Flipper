using System.Collections;
using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.Serialization;

public class SelfPaddle : MonoBehaviour
{
    
    private Camera mainCamera;
    private InputAction mousePos;
    private Animation anim;
    private GameObject ball;
    private Rigidbody rb;
    private RecupItem propulsionItems;
    [SerializeField] private Tutorial tuto;

    [Header("Indicateur")]
    [SerializeField] private GameObject paddle;
    [SerializeField] private GameObject wings;
    private SpriteRenderer wingsRenderer;
    private Material paddleMaterial;
    [SerializeField] private Color colorLV1;
    [SerializeField] private Color colorLV2;
    [SerializeField] private Color colorLV3;
    private float lerpValue = 0;
    private Color actualColor;
    private Color nextColor;

    [Header("Stat")]
    [SerializeField] private int powerLevel = 1;
    [Range(5f,50.0f)] public float strenghtLevel1;
    [Range(5f,50.0f)] public float strenghtLevel2;
    [Range(5f,50.0f)] public float strenghtLevel3;
    [HideInInspector] public float strenght = 1;
    [SerializeField] [Range(0, 1f)] private float scaleTime;
    public float timeToLevel1 = 1f;
    public float timeToLevel2 = 2f;
    
    [Header("Direction")]
    public GameObject point1;
    public GameObject point2;
    
    private bool timerLancer = false;
    private float timer = 0;
    
    private bool canShoot = false;

    void Start()
    {
        mainCamera = Camera.main;
        anim = GetComponent<Animation>();
        mousePos = InputSystem.actions["MousePos"];
        ball = GameObject.FindWithTag("Ball");
        rb = ball.GetComponent<Rigidbody>();
        propulsionItems = ball.GetComponent<RecupItem>();
        strenghtLevel1 = strenght;
        paddleMaterial = paddle.transform.GetChild(0).GetComponent<MeshRenderer>().material;
        wingsRenderer = wings.GetComponent<SpriteRenderer>();
    }

    // Update is called once per frame
    void Update()
    {
        transform.rotation = Quaternion.Euler(0, 0, MouseRotation());
        if (timerLancer)
        {
            timer += Time.unscaledDeltaTime;
            paddleMaterial.color = Color.Lerp(actualColor, nextColor, lerpValue);
            wingsRenderer.color = Color.Lerp(actualColor, nextColor, lerpValue);
            lerpValue += Time.unscaledDeltaTime;
            ChangePower();
        }
    }
    
    public void SelfPaddleAction(InputAction.CallbackContext ctx)
    {
        if (propulsionItems.propultionItems.Count > 0)
        {
            if (ctx.started && !MenuManager.instance.paused)
            {
                lerpValue = 0;
                actualColor = colorLV1;
                nextColor = colorLV2;
                strenght = strenghtLevel1;
                Time.timeScale = scaleTime;
                wings.SetActive(true);
                paddle.SetActive(true);
                timerLancer = true;
                canShoot = true;
                if (propulsionItems.propultionItems.Count > 1)
                {
                    propulsionItems.propultionItems[^2].SetActive(true);
                    propulsionItems.propultionItems.RemoveAt(propulsionItems.propultionItems.Count-2);
                }
                else
                {
                    propulsionItems.propultionItems[^1].SetActive(true);
                    propulsionItems.propultionItems.RemoveAt(propulsionItems.propultionItems.Count-1);
                }
                propulsionItems.RefreshNumber();
            }
        }
        
        if (ctx.canceled && canShoot)
        {
            Time.timeScale = 1;
            anim.Play();
            if (tuto && tuto.itemTutoDone)
            {
                tuto.ItemTutorialDone();
            }
        }
        
    }

    private void ChangePower()
    {
        if (timer > timeToLevel1 && powerLevel == 1)
        {
            powerLevel++;
            strenght = strenghtLevel2;
            actualColor = colorLV2;
            nextColor = colorLV3;
            lerpValue = 0;
        }
        else if (timer > timeToLevel2 && powerLevel == 2)
        {
            powerLevel++;
            strenght = strenghtLevel3;
            actualColor = colorLV3;
        }
    }

    private float MouseRotation()
    {
        Vector3 rotation = mainCamera.ScreenToWorldPoint(mousePos.ReadValue<Vector2>()) - transform.position;
        return Mathf.Atan2(rotation.y, rotation.x) * Mathf.Rad2Deg;
    }

    public void PropulceBall()
    {
        Vector3 force;
        rb.linearVelocity = Vector3.zero;
        force = (point2.transform.position - point1.transform.position).normalized*strenght;
        rb.AddForce(force, ForceMode.Impulse);
        powerLevel = 1;
        timerLancer = false;
        timer = 0;
        canShoot  = false;
    }
    
}
