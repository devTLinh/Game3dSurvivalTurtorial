using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

public class InventoryItem : MonoBehaviour, IPointerDownHandler, IPointerUpHandler, IPointerEnterHandler, IPointerExitHandler
{
    public bool isTrashable;
    [Header("Item Information")]
    public string itemName;
    [SerializeField] private string itemDescription;
    [SerializeField] private string itemFunctionality;
    //Consumption effect
    [Header("Consumption Effect")]
    private GameObject itemPendingConsumption;
    [SerializeField] private bool isConsumable;
    [SerializeField] private float healthEffect;
    [SerializeField] private float caloriesEffect;
    [SerializeField] private float hydrationEffect;
    [Header("Equipping")]
    public bool isEquippable;
    private GameObject itemPendingEquipping;
    public bool isInsideQuickSlot;
    public bool isSelected;

    public void OnPointerDown(PointerEventData eventData)
    {
        if(eventData.button == PointerEventData.InputButton.Right)
        {
            if (isConsumable)
            {
                itemPendingConsumption = gameObject;
                ConsumingFunction(healthEffect, caloriesEffect, hydrationEffect);
            }
            else if (isEquippable && !isInsideQuickSlot && !EquipSystem.Instance.CheckIsFull())
            {
                isInsideQuickSlot = true;
                EquipSystem.Instance.AddToQuickSlot(gameObject);
            }
        }
    }

    private void ConsumingFunction(float healthEffect, float caloriesEffect, float hydrationEffect)
    {
        PlayerStateSystem.Instance.SetHealth(PlayerStateSystem.Instance.currentHealth + healthEffect);
        PlayerStateSystem.Instance.SetCalories(PlayerStateSystem.Instance.currentCalories + caloriesEffect);
        PlayerStateSystem.Instance.SetHydrationPercent(PlayerStateSystem.Instance.currentHydrationPercent + hydrationEffect);
    }

    public void OnPointerUp(PointerEventData eventData)
    {
        if(eventData.button == PointerEventData.InputButton.Right)
        {
            if (isConsumable && itemPendingConsumption == gameObject)
            {
                InventorySystem.Instance.RemoveItem(gameObject);
            }
        }
    }
    public void OnPointerEnter(PointerEventData eventData)
    {
        InventorySystem.Instance.itemInfoUI.SetActive(true);
        InventorySystem.Instance.itemInfoUI_itemName.text = itemName;
        InventorySystem.Instance.itemInfoUI_itemDescription.text = itemDescription;
        InventorySystem.Instance.itemInfoUI_itemFunctionality.text = itemFunctionality;
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        InventorySystem.Instance.itemInfoUI.SetActive(false);
    }
    public void SetDragDrop(bool active)
    {
        gameObject.GetComponent<DragDrop>().enabled = active;
    }

}
