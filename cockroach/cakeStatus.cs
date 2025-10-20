using System.Collections;
using System.Collections.Generic;
using Mirror;
using UnityEngine;

public class cakeStatus : NetworkBehaviour
{
    public float maxHP = 100;
    public float recoverHP = 10;

    [SyncVar]
    private float curHP;
    // Start is called before the first frame update
    [SerializeField]private GameRefree _referee;
    void Start()
    {
        _referee = GameObject.Find("GameReferee").GetComponent<GameRefree>();
        curHP = maxHP;
        if (isServer)
        {
            GetComponent<NetworkIdentity>()?.AssignClientAuthority(
                GameObject.FindWithTag("CocPlayer")?
                    .GetComponent<NetworkIdentity>()
                    .connectionToClient);
            Register();
        }
    }
    private void Register()
    {
        _referee.CmdRegisterCake(this.gameObject);
    }
    private void UnRegister()
    {
        _referee.CmdUnRegisterCake(this.gameObject);
        NetworkServer.Destroy(gameObject);
    }
    void Update()
    {
        if (curHP <= 0)
        {
            if(isServer)
            UnRegister();
           
        }
    }
    [Command]
    public void CmdBeingAte(float rate)
    {
        curHP -= rate;
    }

    [ClientRpc]
    public void RpcBeingAte()
    {
        //PlaySFX
    }

    private void OnDisable()
    {
        UnRegister();
    }
}
