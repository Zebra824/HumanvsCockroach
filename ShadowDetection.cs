using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using System.Linq;
using Mirror;

public class ShadowDetection : MonoBehaviour
{
    [SerializeField]
    private bool _isAuto = true;
    [SerializeField]
    private List<Light> Lights;
    [SerializeField]
    private List<GameObject> Targets;

    private CustomFixedUpdate _CustomFixedUpdate;

    public float _raycastinRate = 60f;
    //public ccController ccController;

    void Awake()
    {
        _CustomFixedUpdate = new CustomFixedUpdate(1.0f / _raycastinRate, _FixedUpdate);
        //ccController = GetComponent<ccController>();
    }

    // Start is called before the first frame update
    void Start()
    {
        if (_isAuto)
        {
            Lights = FindObjectsOfType<Light>().ToList();
            Targets = GameObject.FindGameObjectsWithTag("CocPlayer").ToList();
        }
    }

    // Update is called once per frame
    void Update()
    {
        _CustomFixedUpdate.Update(Time.deltaTime);
    }

    void _FixedUpdate()
    {
       
        if (NetworkServer.connections.Count > 0)
        {
            if (Lights == null)
                return;
            for (int i = 0; i < Targets.Count; i++)
            {
                GameObject curGameObject = Targets[i];
                if(curGameObject==null)return;
                bool inShadow = !IsOnLight(Lights, curGameObject.transform.position);
                ccController controller = curGameObject.GetComponent<ccController>();

                if (inShadow)
                {
                    controller.enterShadow();
                }
                else
                {
                    controller.existShadow();
                }
            }
        }
        
    }

    /// <summary>
    /// Detect if your character is on Light
    /// </summary>
    /// <param name="light"></param>
    /// <returns></returns>
    public bool IsOnLight(List<Light> light, Vector3 target_position)
    {
        bool onLight = false;
        //Browse the list of lights
        for (int i = 0; i < light.Count; ++i)
        {
            bool boolLight = IsOnSingleLight(light[i], target_position);
            onLight = onLight || boolLight;
        }
        return onLight;
    }
    /// <summary>
    /// Detect if your character is on Light
    /// </summary>
    /// <param name="light"></param>
    /// <returns></returns>
    public bool IsOnSingleLight(Light light, Vector3 target_position)
    {
        if (!light.isActiveAndEnabled || light.intensity == 0 || light == null)
            return false;

        //0: Spot - 1: Directional - 2: Point
        switch ((int)light.type)
        {
            case 0:
                return IsOnSpotlLight(light, target_position);
            case 1:
                return IsOnDirectionalLight(light, target_position);
            case 2:
                return IsOnPointLight(light, target_position);
            default:
                return false;
        }
    }

    bool IsOnDirectionalLight(Light light, Vector3 target_position)
    {
        Debug.Log("directional");
        RaycastHit hit;
        Ray ray = new Ray(target_position, -light.transform.forward);

        if (Physics.Raycast(ray, out hit, Mathf.Infinity))
        {
            // Do Stuff if you want
            return false;
        }

        return true;
    }
    bool IsOnSpotlLight(Light light, Vector3 target_position)
    {
        Vector3 FromLightToCharacter = target_position - light.transform.position;

        if (FromLightToCharacter.magnitude > light.range || Vector3.Angle(light.transform.forward, FromLightToCharacter) > light.spotAngle)
        {
            return false;
        }

        RaycastHit hit;
        Ray ray = new Ray(light.transform.position, FromLightToCharacter);

        if (Physics.Raycast(ray, out hit, FromLightToCharacter.magnitude))
        {
            if (hit.collider.tag != "CocPlayer")
            {
                return false;
            }
        }

        return true;
    }

    bool IsOnPointLight(Light light, Vector3 target_position)
    {
        Vector3 FromCharacterToLight = light.transform.position - target_position;

        if (FromCharacterToLight.magnitude >= light.range)
            return false;

        RaycastHit hit;
        Ray ray = new Ray(target_position, FromCharacterToLight);

        if (Physics.Raycast(ray, out hit, FromCharacterToLight.magnitude))
        {
            if (hit.collider.tag != "CocPlayer")
            {
                return false;
            }
        }

        return true;
    }
}

