using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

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

    private void OnEnable()
    {
        SceneManager.sceneLoaded += OnSceneLoaded;
    }

    private void OnDisable()
    {
        SceneManager.sceneLoaded -= OnSceneLoaded;
    }

    private void OnSceneLoaded(Scene scene, LoadSceneMode mode)
    {
        player = FindFirstObjectByType<PlayerController>();

        GameObject foundPanel = FindInventoryPanelInScene();
        if (foundPanel != null)
        {
            inventoryPanel = foundPanel;
        }

        slotButtons.Clear();
        if (inventoryPanel != null)
        {
            slotButtons.AddRange(inventoryPanel.GetComponentsInChildren<InventorySlotButton>(true));
            inventoryPanel.SetActive(false);
        }

        if (player != null && (equippedWeapon != null || equippedEquipment != null))
        {
            player.ApplyEquippedFromManager(equippedWeapon, equippedEquipment);
        }
    }

    private GameObject FindInventoryPanelInScene()
    {
        foreach (GameObject obj in Resources.FindObjectsOfTypeAll<GameObject>())
        {
            if (obj.scene.IsValid() && obj.name == "InventoryPanel")
            {
                return obj;
            }
        }
        return null;
    }

    private void Start()
    {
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
