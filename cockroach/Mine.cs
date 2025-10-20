using System.Collections;
using System.Collections.Generic;
using Mirror;
using UnityEngine;

public class Mine : NetworkBehaviour
{
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("HumanPlayer"))
        {
            CallBackStartDiz(other.gameObject);
            Destroy(gameObject);
        }
    }
    public void CallBackStartDiz(GameObject gameObject)
    {
        gameObject.GetComponent<HumanContraller>().StartDizzIness();
    }
}
