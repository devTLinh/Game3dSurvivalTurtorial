using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[RequireComponent(typeof(BoxCollider))]
public class ChoppableTree : MonoBehaviour
{
    [SerializeField]private Animator animator;
    public bool playerInRange;
    public bool canBeChopped;
    [SerializeField]private float maxHealth;
    private float currentHealth;
    [SerializeField] private float caloriesSpentChoppingWood;
    private void Awake()
    {
        currentHealth = maxHealth;
        animator = transform.parent.GetComponent<Animator>();
    }
    // Update is called once per frame
    void Update()
    {
        if (canBeChopped)
        {
            GlobalState.Instance.resourceHealth = currentHealth;
            GlobalState.Instance.resourceMaxHealth = maxHealth;
        }
    }
    private void OnTriggerEnter(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = true;
        } 
    }
    private void OnTriggerExit(Collider other)
    {
        if (other.CompareTag("Player"))
        {
            playerInRange = false;
        }
    }
    public void GetHit(int damage)
    {
        animator.SetTrigger("shake");
        PlayerStateSystem.Instance.SetCalories(PlayerStateSystem.Instance.currentCalories - caloriesSpentChoppingWood);
        if (currentHealth <= damage)
        {
            TreeIsDead();
        }
        else
        {
            currentHealth -= damage;
        }
    }
    private void TreeIsDead()
    {
        Vector3 treePosition = transform.position;
        canBeChopped = false;
        SelectionManager.Instance.selectedTree = null;
        SelectionManager.Instance.chopHolder.SetActive(false);
        Destroy(transform.parent.transform.parent.gameObject);
        GameObject brokenTree = Instantiate(Resources.Load<GameObject>("ChoppedTree"), treePosition, Quaternion.identity);
    }
}
