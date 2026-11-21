using UnityEngine;

public class PickUp : MonoBehaviour, IInteractable
{
    [SerializeField] private InventoryItemSO itemToGive; 

    public void Interact()
    {
        PlayerController player = FindFirstObjectByType<PlayerController>();
        if (player == null) return;

        // Agrega el objeto a la lista de inventario del jugador
        if (itemToGive != null)
        {
            player.AddItem(itemToGive);
        }

        // Mantiene tu lógica actual de recursos
        player.totalResources++;
        Debug.Log("Recursos: " + player.totalResources);

        Destroy(gameObject);
    }
}