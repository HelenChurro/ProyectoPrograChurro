using UnityEngine;
using UnityEditor;
[CustomEditor(typeof(InventoryItemSO))]
public class InventorySOEditor : Editor
{
    SerializedProperty _itemName;
    SerializedProperty _itemType;
    SerializedProperty _damage;
    SerializedProperty _attackSpeed;
    SerializedProperty _extraHealth;

    private void OnEnable()
    {
        _itemName = serializedObject.FindProperty("item");
        _itemType = serializedObject.FindProperty("itemType");
        _damage = serializedObject.FindProperty("damage");
        _attackSpeed = serializedObject.FindProperty("attackSpeed");
        _extraHealth = serializedObject.FindProperty("extraHealth");
    }

    

}
