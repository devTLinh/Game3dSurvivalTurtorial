using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class CraftingSystem : MonoBehaviour
{
    public static CraftingSystem Instance { get; set; }
    [SerializeField] private GameObject craftingScreenUI;
    [SerializeField] private GameObject toolsScreenUI;
    private Dictionary<string,int> iventoryItemList = new Dictionary<string, int>();

    public bool isOpen;
    //Catagory buttons
    private Button toolsBtn;
    //Crafting buttons
    private Button craftAxeBtn;
    //Requirements texts
    [SerializeField]private List<Text> axeReqTextList = new List<Text>();
    //All blueprints
    [SerializeField] private Blueprint axeBlueprint;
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
        isOpen = false;
        toolsBtn = craftingScreenUI.transform.Find("ToolsBtn").GetComponent<Button>();
        toolsBtn.onClick.AddListener(delegate { OpenToolsCatagory(); });
        //Axe
        craftAxeBtn = toolsScreenUI.transform.Find("Axe").transform.Find("Button").GetComponent<Button>();
        craftAxeBtn.onClick.AddListener(delegate { CraftAnyItem("Axe");});
        foreach(Transform child in toolsScreenUI.transform.Find("Axe").transform)
        {
            if(child.name.Contains("req"))
            {
                axeReqTextList.Add(child.GetComponent<Text>());
            }
        }
    }

    private void CraftAnyItem(string itemName)
    {
        InventorySystem.Instance.AddItemToInventory(itemName);
        foreach(var reqItem in axeBlueprint.requiredItems)
        {
            InventorySystem.Instance.RemoveItem(reqItem.itemName, reqItem.amount);
        }
    }

    public void RefreshNeededItem()
    {
        iventoryItemList = InventorySystem.Instance.GetInventoryItemList();
        //Axe
        int index = 0;
        bool canCraftAxe = true;
        foreach ( var reqItem in axeBlueprint.requiredItems)
        {
            int quantityInInventory = iventoryItemList.ContainsKey(reqItem.itemName) ? iventoryItemList[reqItem.itemName] : 0;
            axeReqTextList[index].text = reqItem.amount.ToString() + " " + reqItem.itemName + " [" + quantityInInventory.ToString() + "]";
            if (reqItem.amount > quantityInInventory)
            {
                canCraftAxe = false;
            }
            index++;
        }
        if(canCraftAxe)
        {
            craftAxeBtn.gameObject.SetActive(true);
        }
        else
        {
            craftAxeBtn.gameObject.SetActive(false);
        }
    }

    private void OpenToolsCatagory()
    {
        craftingScreenUI.SetActive(false);
        toolsScreenUI.SetActive(true);
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.C) && !isOpen)
        {
            craftingScreenUI.SetActive(true);
            isOpen = true;
            Cursor.lockState = CursorLockMode.None;
            Cursor.visible = true;
        }
        else if (Input.GetKeyDown(KeyCode.C) && isOpen)
        {
            craftingScreenUI.SetActive(false);
            toolsScreenUI.SetActive(false);
            isOpen = false;
            if (!InventorySystem.Instance.isOpen)
            {
                Cursor.lockState = CursorLockMode.Locked;
                Cursor.visible = false;
            }
            
        }
    }
}
