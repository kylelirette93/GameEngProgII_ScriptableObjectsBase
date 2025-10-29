using UnityEngine;

[CreateAssetMenu(fileName = "Item", menuName = "Items", order = 1)]
public class ItemData : ScriptableObject
{
    public string itemName;
    public string itemDescription;
    public Sprite itemIcon;
    public int effectValue;
}
