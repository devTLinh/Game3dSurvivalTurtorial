using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(Animator))]
public class EquipableItem : MonoBehaviour
{
    [SerializeField] private Animator animator;
    [SerializeField] private int damage;
    // Start is called before the first frame update
    void Start()
    {
        animator = GetComponent<Animator>();
    }

    // Update is called once per frame
    void Update()
    {
        if (Input.GetMouseButtonDown(0) && !InventorySystem.Instance.isOpen && !CraftingSystem.Instance.isOpen && !SelectionManager.Instance.onTarget)
        {
            animator.SetTrigger("hit");
        }
    }
    public void Hit()
    {
        if (SelectionManager.Instance.selectedTree)
        {
            Debug.Log("Hit tree");
            SelectionManager.Instance.selectedTree.GetComponent<ChoppableTree>().GetHit(damage);
        }
    }
}
