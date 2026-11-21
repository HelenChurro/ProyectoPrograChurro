using UnityEngine;
using UnityEngine.UI;

[RequireComponent(typeof(Button))]
public class InventorySlotButton : MonoBehaviour
{
    [Header("Item y Selection Visual")]
    public InventoryItemSO item;
    public Image selectionHighlight;

    private void Awake()
    {
        Button button = GetComponent<Button>();
        button.onClick.AddListener(OnClick);

        SetSelected(false);
    }

    private void OnClick()
    {
        if (GameManager.Instance != null && item != null)
        {
            GameManager.Instance.SelectItemButton(this);
        }
    }

    public void SetSelected(bool selected)
    {
        if (selectionHighlight != null)
        {
            selectionHighlight.enabled = selected;
        }

    }

}
