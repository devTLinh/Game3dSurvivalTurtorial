using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerStateSystem : MonoBehaviour
{
    public static PlayerStateSystem Instance { get; private set; }
    public float dropDistance = 1.5f;
    //Health
    [Header("Health Status")]
    public float currentHealth;
    public float maxHealth = 100;
    //Calories
    [Header("Calories Status")]
    public float currentCalories;
    public float maxCalories = 2000;
    public GameObject playerBody;
    private float distanceTravelled = 0;
    private Vector3 lastPosition;
    private const float DistanceThreshold = 15f;
    //Hydration
    [Header("Hydration Status")]
    public float currentHydrationPercent;
    public float maxHydrationPercent = 100;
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
        currentHealth = maxHealth;
        currentCalories = maxCalories;
        currentHydrationPercent = maxHydrationPercent;
        StartCoroutine(DecreaseHydrationOverTime());
    }
    private IEnumerator DecreaseHydrationOverTime()
    {
        while (true)
        {
            yield return new WaitForSeconds(10f);
            currentHydrationPercent -= 1f;
        }
    }
    // Update is called once per frame
    void Update()
    {
        if(Input.GetKeyDown(KeyCode.H))
        {
            currentHealth -= 10;
        }
        distanceTravelled += Vector3.Distance(playerBody.transform.position, lastPosition);
        lastPosition = playerBody.transform.position;
        if (distanceTravelled >= DistanceThreshold)
        {
            currentCalories -= 1;
            distanceTravelled = 0;
        }
    }
    public void SetHealth(float health)
    {
        currentHealth = Mathf.Clamp(health, 0, maxHealth);
    }
    public void SetCalories(float calories)
    {
        currentCalories = Mathf.Clamp(calories, 0, maxCalories);
    }
    public void SetHydrationPercent(float hydration)
    {
        currentHydrationPercent = Mathf.Clamp(hydration, 0, maxHydrationPercent);
    }
}
