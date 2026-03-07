using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class ResourceHealthBar : MonoBehaviour
{
    public Slider slider;
    private void Awake()
    {
        slider = GetComponent<Slider>();
    }
    // Update is called once per frame
    void Update()
    {
        slider.value = GlobalState.Instance.resourceHealth / GlobalState.Instance.resourceMaxHealth;
    }
}
