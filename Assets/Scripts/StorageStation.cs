using UnityEngine;

/// Temporary Storage for player to take ingredients letter we can add manual resource gathering
public class StorageStation : MonoBehaviour, IInteractable
{
    public ItemSO[] StoredItems;
    
    public void Interact(Player player)
    {
        player.Pickup(StoredItems[Random.Range(0, StoredItems.Length)]);
    }
    
    private void OnCollisionEnter2D(Collision2D collision)
    {
        if (collision.gameObject.CompareTag("Player"))
        {
            Interact(collision.gameObject.GetComponent<Player>());
        }
    }
}