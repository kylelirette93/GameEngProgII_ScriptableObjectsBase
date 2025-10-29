using UnityEngine;

public class GameManager : MonoBehaviour
{
    [Header("Ref. ItemDisplay")]
    [SerializeField] ItemDisplay itemDisplay;

    public ItemData itemToDisplay;

    

    void Start()
    {
        itemDisplay.DisplayItem(itemToDisplay);
    }
}