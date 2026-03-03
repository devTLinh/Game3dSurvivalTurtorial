using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;
public class CaloriesBar : MonoBehaviour
{
    private Slider slider;
    [SerializeField] private Text caloriesText;
    // Start is called before the first frame update
    void Start()
    {
        slider = GetComponent<Slider>();
    }

    // Update is called once per frame
    void Update()
    {
        slider.value = PlayerStateSystem.Instance.currentCalories / PlayerStateSystem.Instance.maxCalories;
        caloriesText.text = PlayerStateSystem.Instance.currentCalories + " / " + PlayerStateSystem.Instance.maxCalories;
    }
}
