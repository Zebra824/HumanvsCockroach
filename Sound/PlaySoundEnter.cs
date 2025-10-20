using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlaySoundEnter : StateMachineBehaviour
{
    [SerializeField] private string clipName;
    [SerializeField] private bool loop;
    [SerializeField, Range(0, 1)] private float volume = 1;
    
    override public void OnStateEnter(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        Transform transform = animator.transform;
        SoundManager.instance.playSFX(clipName, volume, loop, transform.position);
    }

    public override void OnStateExit(Animator animator, AnimatorStateInfo stateInfo, int layerIndex)
    {
        SoundManager.instance.stopSFX(clipName);
        
    }
}
