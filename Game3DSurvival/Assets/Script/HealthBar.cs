using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class HealthBar : MonoBehaviour
{
    private Slider slider;
    [SerializeField] private Text healthText;
    // Start is called before the first frame update
    void Start()
    {
        slider = GetComponent<Slider>();
    }

    // Update is called once per frame
    void Update()
    {
        slider.value = PlayerStateSystem.Instance.currentHealth / PlayerStateSystem.Instance.maxHealth;
        healthText.text = PlayerStateSystem.Instance.currentHealth + " / " + PlayerStateSystem.Instance.maxHealth;
    }
}
