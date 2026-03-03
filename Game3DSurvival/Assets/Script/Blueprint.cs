using System.Collections;
using System.Collections.Generic;
using UnityEngine;
[CreateAssetMenu(fileName = "New Blueprint", menuName = "Crafting/Blueprint")]
public class Blueprint : ScriptableObject
{
    public string blueprintName;
    public List<RequiredItem> requiredItems;
}

[System.Serializable]
public class RequiredItem
{
    public string itemName;
    public int amount;
}