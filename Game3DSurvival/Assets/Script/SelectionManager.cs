using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

public class SelectionManager : MonoBehaviour
{
    public static SelectionManager instance { get; set; }
    [SerializeField] private GameObject interaction_Info_UI;
    public Text interaction_text;
    public GameObject selectedObject;
    public bool onTarget;
    [SerializeField] private GameObject CenterDot, HandMouseDot;
    private void Awake()
    {
        if (instance != null && instance != this)
        {
            Destroy(gameObject);
        }
        else
        {
            instance = this;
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
            var interactable = selectionTransform.GetComponent<InteractableObject>();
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
        }
    }
}