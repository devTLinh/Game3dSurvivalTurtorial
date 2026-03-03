using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.UI;

public class InventorySystem : MonoBehaviour
{

    public static InventorySystem Instance { get; set; }
    public GameObject inventoryScreenUI;
    [Header("Item Information")]
    public GameObject itemInfoUI;
    public Text itemInfoUI_itemName;
    public Text itemInfoUI_itemDescription;
    public Text itemInfoUI_itemFunctionality;
    [Header("Inventory Slots")]
    [SerializeField] private List<GameObject> slotList = new List<GameObject>();
    private Dictionary<string, int> itemList = new Dictionary<string, int>();
    [SerializeField] private GameObject itemToAdd;
    [SerializeField] private GameObject whatIsSlotEquip;
    public bool isOpen;
    [Header("Pickup Alert Popup")]
    [SerializeField] private GameObject PopupAlert;
    [SerializeField] private Text pickupName;
    [SerializeField] private Image pickupIcon;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            Instance = this;
        }
    }


    void Start()
    {
        isOpen = false;
        PopulateSlotList();
        foreach (GameObject slot in slotList)
        {
            if (slot.transform.childCount > 0)
            {
                string itemName = slot.transform.GetChild(0).name.Replace("(Clone)", "").Trim();
                AddItemToList(itemName);
            }
        }
    }

    public void PopulateItemList()
    {
        itemList = new Dictionary<string, int>();
        foreach (GameObject slot in slotList)
        {
            if (slot.transform.childCount > 0)
            {
                string itemName = slot.transform.GetChild(0).name.Replace("(Clone)", "").Trim();
                AddItemToList(itemName);
            }
        }
        CraftingSystem.Instance.RefreshNeededItem();
    }

    private void PopulateSlotList()
    {
        foreach (Transform child in inventoryScreenUI.transform)
        {
            if (child.CompareTag("Slot"))
            {
                slotList.Add(child.gameObject);
            }
        }
    }

    void Update()
    {

        if (Input.GetKeyDown(KeyCode.I) && !isOpen)
        {
            inventoryScreenUI.SetActive(true);
            isOpen = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if (Input.GetKeyDown(KeyCode.I) && isOpen)
        {
            inventoryScreenUI.SetActive(false);
            itemInfoUI.SetActive(false);
            isOpen = false;
            if (!CraftingSystem.Instance.isOpen)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
        }
    }
    public void AddItemToInventory(string itemName)
    {
        whatIsSlotEquip = FindNextEmptySlot();
        itemToAdd = Instantiate(Resources.Load<GameObject>(itemName), whatIsSlotEquip.transform);
        itemToAdd.transform.localPosition = Vector3.zero;
        itemToAdd.transform.localRotation = Quaternion.identity;
        itemToAdd.transform.localScale = new Vector3(0.8f, 0.8f, 1f);
        itemToAdd.transform.SetParent(whatIsSlotEquip.transform);
        AddItemToList(itemName);
        CraftingSystem.Instance.RefreshNeededItem();
        TriggerPickupPopup(itemName, itemToAdd.GetComponent<Image>().sprite);
    }
    private void TriggerPickupPopup(string itemName, Sprite itemIcon)
    {
        PopupAlert.SetActive(true);
        pickupName.text = itemName;
        pickupIcon.sprite = itemIcon;
        Invoke("PopupDelay", 1f);
    }
    private void PopupDelay()
    {
        PopupAlert.SetActive(false);
    }
    private void AddItemToList(string itemName)
    {
        if(itemList.ContainsKey(itemName))
        {
            itemList[itemName]++;
        }
        else
        {
            itemList[itemName] = 1;
        }
    }

    private GameObject FindNextEmptySlot()
    {
        foreach(GameObject slot in slotList)
        {
            if(slot.transform.childCount == 0)
            {
                return slot;
            }
        }
        return new GameObject();
    }
    public bool CheckIfFull()
    {
        foreach(GameObject slot in slotList)
        {
            if(slot.transform.childCount == 0)
            {
                return false;
            }
        }
        return true;
    }
    public void RemoveItem(string itemName, int quantity)
    {
        int count = quantity;
        foreach (GameObject slot in slotList)
        {
            if(slot.transform.childCount > 0)
            {
                string currentItemName = slot.transform.GetChild(0).name.Replace("(Clone)", "").Trim();
                if(currentItemName == itemName && count > 0)
                {
                    Destroy(slot.transform.GetChild(0).gameObject);
                    count--;
                }
                if(count == 0)
                {
                    break;
                }
            }
        }
        itemList[itemName] -= quantity;
        CraftingSystem.Instance.RefreshNeededItem();
    }
    public void RemoveItem(GameObject gameObject)
    {        
        string itemName = gameObject.name.Replace("(Clone)", "").Trim();
        if (itemList.ContainsKey(itemName))
        {
            itemList[itemName]--;
        }
        DestroyImmediate(gameObject);
        CraftingSystem.Instance.RefreshNeededItem();
    }
    public Dictionary<string,int> GetInventoryItemList()
    {
        return itemList;
    }
    public void DropItemToWorld(string itemName)
    {
        Vector3 dropPosition = PlayerStateSystem.Instance.playerBody.transform.position + PlayerStateSystem.Instance.playerBody.transform.forward * PlayerStateSystem.Instance.dropDistance;
        Addressables.InstantiateAsync(itemName + "_Addr", dropPosition, Quaternion.identity);
    }
}