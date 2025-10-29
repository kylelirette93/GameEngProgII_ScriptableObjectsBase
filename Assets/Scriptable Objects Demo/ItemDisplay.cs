using UnityEngine;
using UnityEngine.UI;
using TMPro;

public class ItemDisplay : MonoBehaviour
{
    public TextMeshProUGUI itemNameText;
    public Image itemIcon;

    public void DisplayItem(ItemData itemData)
    {
        itemNameText.text = itemData.itemName;
        itemIcon.sprite = itemData.itemIcon;
    }
}
