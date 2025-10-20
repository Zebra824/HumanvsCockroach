using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using Mirror;

public class AnimationController : NetworkBehaviour
{
    public ccController cc;
    private CockroachsState state;
    private Animator animator;

    // Start is called before the first frame update
    void Start()
    {
        state = CockroachsState.idle;
        cc = GetComponent<ccController>();
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        state = cc.getCCState();
        //Debug.Log(state);
        CmdAnimationControl();
    }

    public void CmdAnimationControl()
    {
        switch (state)
        {
            case CockroachsState.flying:
                //SoundManager.instance.stopSFX("ccEat");
                animator.SetBool("flying", true);
                //SoundManager.instance.playSFX("ccFly", 1f, true);
                break;
            case CockroachsState.eating:
                //SoundManager.instance.stopSFX("ccFly");
                animator.SetBool("eating", true);
                //SoundManager.instance.playSFX("ccEat", 1f, true);
                break;
            case CockroachsState.walking:
                animator.SetBool("walking", true);
                break;
            case CockroachsState.idle:
                animator.SetBool("flying", false);
                animator.SetBool("eating", false);
                animator.SetBool("walking", false);
                break;
        }
    }
}
