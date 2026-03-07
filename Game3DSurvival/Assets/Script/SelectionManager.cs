using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SelectionManager : MonoBehaviour
{
    public static SelectionManager Instance { get; set; }
    [SerializeField] private GameObject interaction_Info_UI;
    public Text interaction_text;
    public GameObject selectedObject;
    public bool onTarget;
    [SerializeField] private GameObject CenterDot, HandMouseDot;
    public GameObject selectedTree;
    public GameObject chopHolder;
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
    private void Start()
    {
        interaction_text = interaction_Info_UI.GetComponent<Text>();
    }

    void Update()
    {
        Ray ray = Camera.main.ScreenPointToRay(Input.mousePosition);
        RaycastHit hit;
        if (Physics.Raycast(ray, out hit))
        {
            var selectionTransform = hit.transform;
            InteractableObject interactable = selectionTransform.GetComponent<InteractableObject>();
            ChoppableTree choppableTree = selectionTransform.GetComponent<ChoppableTree>();
            if (choppableTree && choppableTree.playerInRange )
            {
                choppableTree.canBeChopped = true;
                selectedTree = choppableTree.gameObject;
                chopHolder.SetActive(true);
            }
            else
            {
                if (selectedTree)
                {
                    selectedTree.GetComponent<ChoppableTree>().canBeChopped = false;
                    selectedTree = null;
                    
                }
                chopHolder.SetActive(false);
            }
            if (interactable && interactable.playerInRange && interactable.CompareTag("Pickable"))
            {
                onTarget = true;
                selectedObject = interactable.gameObject;
                interaction_text.text = interactable.GetItemName();
                interaction_Info_UI.SetActive(true);
                HandMouseDot.SetActive(true);
                CenterDot.SetActive(false);
            }
            else
            {
                onTarget = false;
                interaction_Info_UI.SetActive(false);
                HandMouseDot.SetActive(false);
                CenterDot.SetActive(true);
            }

        }
        else
        {
            onTarget = false;
            interaction_Info_UI.SetActive(false);
            HandMouseDot.SetActive(false);
            CenterDot.SetActive(true);
            //if (selectedTree)
            //{
            //    selectedTree.GetComponent<ChoppableTree>().canBeChopped = false;
            //    selectedTree = null;
            //}
            //chopHolder.SetActive(false);
        }
    }
}