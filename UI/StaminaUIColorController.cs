using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class StaminaUIColorController : MonoBehaviour
{
    public Color _100Per;
    public Color _75Per;
    public Color _50Per;
    public Color _25Per;

    private float fillAmount;
    private Image image;

    // Start is called before the first frame update
    void Start()
    {
        image = GetComponent<Image>();
    }

    // Update is called once per frame
    void Update()
    {
        fillAmount = image.fillAmount;

        if (fillAmount <= 1f && fillAmount > 0.75f)
        {
            image.color = _100Per;
        }
        else if (fillAmount <= 0.75f && fillAmount > 0.5f)
        {
            image.color = _75Per;
        }
        else if (fillAmount <= 0.5f && fillAmount > 0.25f)
        {
            image.color = _50Per;
        }
        else if (fillAmount <= 0.25f)
        {
            image.color = _25Per;
        }
    }
}
