using System.Collections.Generic;
using UnityEngine;

public class GameManager : MonoBehaviour
{
    public static GameManager Instance;

    [Header("Inventory Buttons")]
    [SerializeField] private List<InventorySlotButton> slotButtons = new List<InventorySlotButton>();

    [Header("Equipped Items (SO)")]
    public InventoryItemSO equippedWeapon;
    public InventoryItemSO equippedEquipment;

    [Header("Inventory UI")]
    [SerializeField] private GameObject inventoryPanel;

    [Header("Player Reference")]
    [SerializeField] private PlayerController player;

    private void Awake()
    {
        if (Instance != null && Instance != this)
        {
            Destroy(gameObject);
            return;
        }

        Instance = this;
        DontDestroyOnLoad(gameObject);
    }

    private void Start()
    {
        if (player == null)
            player = FindFirstObjectByType<PlayerController>();

        if (inventoryPanel != null)
            inventoryPanel.SetActive(false);
    }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.I) && inventoryPanel != null)
        {
            inventoryPanel.SetActive(!inventoryPanel.activeSelf);
        }
    }

    public void SelectItemButton(InventorySlotButton clickedButton)
    {
        if (clickedButton == null || clickedButton.item == null) return;

        ItemType targetType = clickedButton.item.itemType;

        foreach (InventorySlotButton slot in slotButtons)
        {
            if (slot != null && slot.item != null && slot.item.itemType == targetType)
            {
                slot.SetSelected(false);
            }
        }

        clickedButton.SetSelected(true);

        if (targetType == ItemType.Weapon)
        {
            equippedWeapon = clickedButton.item;
            Debug.Log("Arma equipada: " + equippedWeapon.itemName);
        }
        else if (targetType == ItemType.Equipment)
        {
            equippedEquipment = clickedButton.item;
            Debug.Log("Equipamiento equipado: " + equippedEquipment.itemName);
        }

        if (player != null)
        {
            player.ApplyEquippedFromManager(equippedWeapon, equippedEquipment);
        }
    }
}
