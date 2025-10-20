using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class HumanMine : MonoBehaviour
{

    public float stunTime;
    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        
    }

    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("CocPlayer"))
        {
            other.GetComponent<ccController>().beStunned(stunTime);
            
        }
    }
}
