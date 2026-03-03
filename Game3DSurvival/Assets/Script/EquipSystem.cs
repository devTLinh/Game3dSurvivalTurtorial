using System.Collections;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.UI;

public class EquipSystem : MonoBehaviour
{
    public static EquipSystem Instance { get; set; }
    //UI
    public GameObject equipSlotPanel;
    public GameObject numbersHolder;
    public GameObject toolHolder;
    public GameObject selectedItemModel;
    public List<GameObject> equipSlotList = new List<GameObject>();

    public int selectedSlot = -1;
    public GameObject selectedItem;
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
    // Start is called before the first frame update
    void Start()
    {
        PopulateSlotList();
    }
    public void PopulateSlotList()
    {
        foreach(Transform child in equipSlotPanel.transform)
            if(child.CompareTag("QuickSlot"))
            {
                equipSlotList.Add(child.gameObject);
            }
    }
    public void AddToQuickSlot(GameObject itemToEquip)
    {
        GameObject availableSot = FindNextEmptySlot();
        itemToEquip.transform.SetParent(availableSot.transform);
        itemToEquip.transform.localPosition = Vector2.zero;
        InventorySystem.Instance.PopulateItemList();
    }
    private GameObject FindNextEmptySlot()
    {
        foreach(GameObject slot in equipSlotList)
        {
            if(slot.transform.childCount == 0)
            {
                return slot;
            }
        }
        return null;
    }
    public bool CheckIsFull()
    {
        foreach (GameObject slot in equipSlotList)
        {
            if (slot.transform.childCount == 0)
            {
                return false;
            }
        }
        return true;

    }
    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.Alpha1))
        {
            SelectQuickSlot(1);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha2))
        {
            SelectQuickSlot(2);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha3))
        {
            SelectQuickSlot(3);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha4))
        {
            SelectQuickSlot(4);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha5))
        {
            SelectQuickSlot(5);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha6))
        {
            SelectQuickSlot(6);
        }
        else if (Input.GetKeyDown(KeyCode.Alpha7))
        {
            SelectQuickSlot(7);
        }
    }
    private void SelectQuickSlot(int number) 
    {
        if (equipSlotList[number -1].transform.childCount > 0)
        {
            if(selectedSlot != -1)
            {
                numbersHolder.transform.GetChild(selectedSlot - 1).Find("Text").GetComponent<Text>().color = Color.gray;
                selectedItem.GetComponent<InventoryItem>().SetDragDrop(true);
                if(selectedItemModel != null)
                {
                    DestroyImmediate(selectedItemModel);
                }
            }
            if(selectedSlot != number)
            {
                numbersHolder.transform.GetChild(number - 1).Find("Text").GetComponent<Text>().color = Color.white;
                selectedSlot = number;
                selectedItem = GetSelectedItem();
                //selectedItem.GetComponent<InventoryItem>().isSelected = true;
                selectedItem.GetComponent<InventoryItem>().SetDragDrop(false);
                SetEquippedModel();
            }
            else
            {
                selectedSlot = -1;
                DestroyImmediate(selectedItemModel);
                selectedItemModel = null;
            }
        }
        
    }
    private void SetEquippedModel()
    {
        string itemName = selectedItem.name.Replace("(Clone)", "").Trim();
        selectedItemModel = Instantiate(Resources.Load<GameObject>(itemName + "_Model"), toolHolder.transform);
        selectedItemModel.transform.SetParent(toolHolder.transform);
        selectedItemModel.transform.localPosition = new Vector3(1.5f, -0.5f, 0.65f);
        selectedItemModel.transform.localRotation = Quaternion.Euler(130, 0, 130);
        selectedItemModel.transform.localScale = Vector3.one * 2f;
    }
    public GameObject GetSelectedItem()
    {
        if(selectedSlot != -1)
        {
            return equipSlotList[selectedSlot - 1].transform.GetChild(0).gameObject;
        }
        return null;
    }
}
