using UnityEngine;

/// Base script for all workstation or if u guyz want to keep it simple we can use enums to define the station type and keep each station logic into this single class 
public class Workstation : MonoBehaviour, IInteractable
{
    [SerializeField] private Transform itemHolder;
    public ItemSO CurrentItem;
    
    public void Interact(Player player)
    {
        if (CurrentItem != null)
        {
            if (player.Pickup(CurrentItem))
            {
                if (itemHolder.childCount > 0) Destroy(itemHolder.GetChild(0).gameObject);
                CurrentItem = null;
            }
        }
        else
        {
            if (player.Drop(this, out ItemSO item))
            {
                CurrentItem = item;
                Instantiate(CurrentItem.Prefab, itemHolder, false);
            }
        }
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Interact(collision.gameObject.GetComponent<Player>());
        }
    }
}