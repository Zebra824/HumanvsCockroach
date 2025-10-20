using UnityEngine;
using Mirror;

public class Visibility : NetworkBehaviour
{
    private ccController controller;
    [SyncVar]
    private bool isVisible;
    private bool preIsVisible;
    private int humanLayerIndex;
    private int ccLayerIndex;
    [SerializeField, Range(0f, 1f)]
    private float transparency;  // 0f cc is not visible, 1f cc is compeletely visible.

    public GameObject[] parts;

    void Start()
    {
        controller = GetComponent<ccController>();
        humanLayerIndex = LayerMask.NameToLayer("Human");
        ccLayerIndex = LayerMask.NameToLayer("Cockroach");
        isVisible = false;
        preIsVisible = false;
    }

    private void Update()
    {
        isVisible = !controller.getInShadow();

        if (isVisible != preIsVisible)
        {
            CmdSetVisibility(isVisible);
            setMaterial(isVisible);
        }
        

        preIsVisible = isVisible;
    }

    [ClientRpc]
    public void RpcSetVisibility(bool isVisible)
    {
        setAllChildrenLayer(gameObject, isVisible ? humanLayerIndex : ccLayerIndex);
    }

    private void setMaterial(bool isVisible)
    {
       foreach (GameObject obj in parts)
       {
            SkinnedMeshRenderer renderer;
            if (obj.TryGetComponent<SkinnedMeshRenderer>(out renderer))
            {
                var material = renderer.material;
                if (material.HasProperty("_AlphaAdjust"))
                {
                    if (isVisible)
                    {
                        material.SetFloat("_AlphaAdjust", 1f);
                    }
                    else
                    {
                        material.SetFloat("_AlphaAdjust", transparency);
                    }
                }
            }
        }
    }


    [Command]
    void CmdSetVisibility(bool isVisible)
    {
        RpcSetVisibility(isVisible);
        
    }

    private void setAllChildrenLayer(GameObject obj, int layerIndex)
    {
        obj.layer = layerIndex;
        foreach (Transform child in obj.transform)
        {
            setAllChildrenLayer(child.gameObject, layerIndex);
        }
    }
}