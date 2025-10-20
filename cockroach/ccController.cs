using System;
using Mirror;
using UnityEngine;
using UnityEngine.UI;
using System.Collections.Generic;
using System.Collections;
using UnityEngine.SceneManagement;

public enum CockroachsState
{
    idle,
    walking,
    flying,
    eating
}

public class ccController : NetworkBehaviour
{
    [Header("Status")]
    public float speed;
    public float flyingSpeed;
    public float rotationSpeed;
    public float eatingSpeed;
    public Transform camera;

    [Header("Stamina")]
    public float maxStamina;
    public float staminaRecoverRate;
    public float staminaDecreaseRate;
    private Image staminaImage;
    private bool isRecovering = false;

    [Header("Dash")]
    public float maxDashCD;
    public float dashForce;

    [Header("HP")]
    public float maxHP;
    [SyncVar] public float curHP;
    public Slider HPSlider;

    private float horizontal;
    private float vertical;
    private float trunSmoothTime = 0.1f;
    private Rigidbody rb;
    private bool isStunned;

    [SyncVar]
    private float currentStamina;
    private float curDashCD;
    private bool _initialized;
    public GameObject[] InstantiateObjects;

    [SyncVar]
    private bool inShadow;
    private bool onGround;
    private float ccSpeed;

    [SyncVar]
    private CockroachsState state;

    public delegate void OnValueChanged(float value);

    public event OnValueChanged dizzying;


    private List<Slider> GetAllSliders(Transform parent)
    {
        List<Slider> sliders = new List<Slider>();

        foreach (Transform child in parent)
        {
            // 检查子物体是否有 Slider 组件
            Slider slider = child.GetComponent<Slider>();
            if (slider != null)
            {
                sliders.Add(slider);
            }

            //GetAllSliders(child);
            // 递归检查子物体
            sliders.AddRange(GetAllSliders(child));
        }

        return sliders;
    }

    private List<Image> GetAllImages(Transform parent)
    {
        List<Image> images = new List<Image>();

        foreach (Transform child in parent)
        {
            // 检查子物体是否有 Slider 组件
            Image image = child.GetComponent<Image>();
            if (image != null)
            {
                images.Add(image);
            }

            //GetAllSliders(child);
            // 递归检查子物体
            images.AddRange(GetAllImages(child));
        }

        return images;
    }

    public void Initialize(Vector3 Position)
    {
        isStunned = false;
        transform.position = Position;
        state = CockroachsState.idle;
        if (!isLocalPlayer) return;
        GameObject uiGameObject = null;
        List<Slider> sliders = new List<Slider>();
        List<Image> images = new List<Image>();
        foreach (var VARIABLE in InstantiateObjects)
        {
            var obj = GameObject.Instantiate(VARIABLE);
            if (obj.name == "CockroachUI(Clone)")
            {
                //Debug.Log("setobj");
                uiGameObject = obj;
            }
        }
        rb = GetComponent<Rigidbody>();
        if (uiGameObject != null)
        {
            sliders = GetAllSliders(uiGameObject.transform);
            // 你可以在这里对 allSliders 数组进行处理
            images = GetAllImages(uiGameObject.transform);
        }
        else
        {
            Debug.LogWarning("CockroachUI GameObject not found.");
        }

        foreach (var slider in sliders)
        {
            if (slider.gameObject.name == "HPSlider")
            {
                HPSlider = slider;
            }
        }

        foreach (var image in images)
        {
            if (image.gameObject.name == "StaminaCircle")
            {
                staminaImage = image;
            }
            else if (image.gameObject.name == "Mine")
            {
                GetComponent<skillMine>().Initialize(image);
            }
        }

        staminaImage.fillAmount = 1f;

        HPSlider.maxValue = maxHP;
        HPSlider.value = maxHP;

        currentStamina = maxStamina;
        curHP = maxHP;
        curDashCD = maxDashCD;
        camera = Camera.main.transform;
        _initialized = true;
    }

    private void FixedUpdate()
    {
        if (!isLocalPlayer) return;
        if (!_initialized) return;

        if (!isStunned)
        {
            movement();
            speedControl();

            if (Input.GetKey(KeyCode.Space) && currentStamina > 0 && !inShadow)
            {
                fly();
                state = CockroachsState.flying;
            }

            if (Input.GetKey(KeyCode.LeftShift) && curDashCD <= 0 && !inShadow)
            {
                dash();
            }
if(staminaImage!=null)
            staminaImage.fillAmount = currentStamina / maxStamina;
if(HPSlider!=null)
            HPSlider.value = curHP;

            curDashCD -= Time.deltaTime;
            if (curDashCD < 0)
            {
                curDashCD = 0;
            }
        }

    }

    // Update is called once per frame
    void Update()
    {
        if (!isLocalPlayer) return;
        if (!_initialized) return;
        myInput();
        if (Input.GetKeyDown(KeyCode.Tab))
        {
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible=true;
            StartCoroutine(ExitAndReturnToMenu());
        }
        ccSpeed = rb.velocity.magnitude;
        if (ccSpeed > 0.1f && onGround)
        {
            state = CockroachsState.walking;
        }

        if (ccSpeed <= 0.1f && onGround && state != CockroachsState.eating)
        {
            state = CockroachsState.idle;
        }

        if (Input.GetMouseButtonUp(0))
        {
            state = CockroachsState.idle;
        }

        if (Input.GetKeyUp(KeyCode.Space))
        {
            state = CockroachsState.idle;
        }

    }
    private IEnumerator ExitAndReturnToMenu()
    {
        if (isServer && isClient)
        {
            NetworkManager.singleton.GetComponent<NetworkManager>().autoCreatePlayer = true;
            NetworkManager.singleton.GetComponent<NetWorksManager>()
                ._started = false;
            NetworkManager.singleton.StopHost();
        }
        else if (isClient)
        {
            // Client
            //CmdNotifyHostToShutdown();
            NetworkManager.singleton.StopClient();
            //NetworkManager.singleton.StopHost();
            

        }

        // 等待一段时间以确保端口释放
        yield return new WaitForSeconds(2.0f);

        ReturnToMenu();
    }
    void ReturnToMenu()
    {
        NetworkManager.singleton.GetComponent<NetworkManager>().autoCreatePlayer = true;
        NetworkManager.singleton.GetComponent<NetWorksManager>()
            ._started = false;
        SceneManager.LoadScene("StartMenuScene");
    }
    private void myInput()
    {
        horizontal = Input.GetAxis("Horizontal");
        vertical = Input.GetAxis("Vertical");
    }

    private void movement()
    {
        Vector3 direction = new Vector3(horizontal, 0f, vertical);
        if (direction.magnitude >= 0.1f)
        {
            float targetAngle = Mathf.Atan2(direction.x, direction.z) * Mathf.Rad2Deg + camera.eulerAngles.y;
            float angle = Mathf.SmoothDampAngle(transform.eulerAngles.y, targetAngle, ref rotationSpeed, trunSmoothTime);
            transform.rotation = Quaternion.Euler(0f, angle, 0f);

            Vector3 moveDir = Quaternion.Euler(0f, targetAngle, 0f) * Vector3.forward;
            rb.AddForce(moveDir.normalized * speed);
        }
    }

    private void fly()
    {
        rb.AddForce(transform.up * flyingSpeed);
        currentStamina -= staminaDecreaseRate * Time.deltaTime;
        if (currentStamina < 0)
        {
            currentStamina = 0;
        }
    }
    [Command]
    private void CmdrecoverStamina()
    {
        currentStamina += staminaRecoverRate * Time.deltaTime;
        if (currentStamina > maxStamina)
        {
            currentStamina = maxStamina;
        }
    }

    private void dash()
    {
        curDashCD = maxDashCD;
        rb.AddForce(transform.forward * dashForce, ForceMode.Impulse);
    }

    private void OnTriggerStay(Collider other)
    {

        if (!isLocalPlayer) return;
        if (other.gameObject.CompareTag("food"))
        {
            if (Input.GetMouseButtonDown(0))
            {
                state = CockroachsState.eating;
                other.gameObject.GetComponent<cakeStatus>().CmdBeingAte(eatingSpeed);
                curHP += other.GetComponent<cakeStatus>().recoverHP;
            }
            
        }
    }

    private void OnTriggerExit(Collider other)
    {
        if (!isLocalPlayer) return;
        if (other.gameObject.CompareTag("food"))
        {
            state = CockroachsState.idle;
        }
    }

    private void OnCollisionStay(Collision collision)
    {
        if (!isLocalPlayer) return;

        if (collision.gameObject.CompareTag("ground") && !isRecovering)
        {
            StartCoroutine("RecoverStaminaOverTime");
            onGround = true;
        }
    }

    private void OnCollisionExit(Collision collision)
    {
        if (collision.gameObject.CompareTag("ground"))
        {
            StopAllCoroutines();  // 停止所有协程
            isRecovering = false;  // 重置标志位
            onGround = false;
        }
    }

    private IEnumerator RecoverStaminaOverTime()
    {
        isRecovering = true;
       
        while (true)
        {
            CmdrecoverStamina();  // 每次恢复耐力
            yield return new WaitForEndOfFrame();
        }
    }

    private void speedControl()
    {
        Vector3 currVelocity = new Vector3(rb.velocity.x, 0f, rb.velocity.z);

        if (currVelocity.magnitude > speed)
        {
            Vector3 newVelocity = currVelocity.normalized * speed;
            rb.velocity = newVelocity;
        }
    }
    [Command]
    public void enterShadow()
    {
        inShadow = true;
    }

    [Command]
    public void existShadow()
    {
        inShadow = false;
    }

    public bool getInShadow()
    {
        return inShadow;
    }

    [Command]
    public void beingAttack(float atk)
    {
        curHP -= atk;
        SoundManager.instance.playSFX("slipperHitCC", 1f, false, transform.position);
    }

    [Command]
    public void beStunned(float stunTime)
    {
        SoundManager.instance.playSFX("ccGlue", 1f, false, transform.position);
        isStunned = true;
        dizzying.Invoke(stunTime);
        Invoke("beNotStunned", stunTime);
    }

    private void beNotStunned()
    {
        isStunned = false;
    }

    public CockroachsState getCCState()
    {
        return state;
    }

    public float getCCSpeed()
    {
        return ccSpeed;
    }

    public void playFootstepSound()
    {
        SoundManager.instance.playSFX("ccFS", 0.8f, false, transform.position);
    }

}
