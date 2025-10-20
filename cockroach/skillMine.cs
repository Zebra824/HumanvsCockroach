using System.Collections;
using System.Collections.Generic;
using Mirror;
using UnityEngine;
using UnityEngine.UI;

public class skillMine : NetworkBehaviour
{
    public Image mineImage;
    public float maxSkillEnergy;
    public float energyRecovRate;
    public GameObject minePrefab;

    [SyncVar]
    private float curSkillEnergy;

    private bool _initialized;
    private ccController controller;
    // Start is called before the first frame update
    public void Initialize(Image image)
    {
        mineImage = image;
        image.fillAmount = 0f;
        curSkillEnergy = 0;
        _initialized = true;
    }

    private void Start()
    {
        controller = GetComponent<ccController>();
    }

    void Update()
    {
        if (!_initialized) return;
        if (!isLocalPlayer) return;
        bool inShadow = controller.getInShadow();
        useMine();

        if (!inShadow)
        {
            CmdupdateEnergy();
        }

        mineImage.fillAmount = curSkillEnergy / maxSkillEnergy;
    }
    [Command]
    private void CmdupdateEnergy()
    {
        if (curSkillEnergy < maxSkillEnergy)
        {
            curSkillEnergy += energyRecovRate * Time.deltaTime;
            if (curSkillEnergy >= maxSkillEnergy)
            {
                curSkillEnergy = maxSkillEnergy;
            }
        }
    }

    private void useMine()
    {
        if (curSkillEnergy >= maxSkillEnergy)
        {
            if (Input.GetKeyDown(KeyCode.F))
            {
                CmdUseMine();
            }
        }
    }

    [Command]
    private void CmdUseMine()
    {
        curSkillEnergy = 0;
        NetworkServer.Spawn(Instantiate(minePrefab,
            transform.position, transform.rotation));
    }
    [ClientRpc]
    private void RpcUseMine()
    {
        //Play SFX
    }


}
