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
        _itemName = serializedObject.FindProperty("itemName");
        _itemType = serializedObject.FindProperty("itemType");
        _damage = serializedObject.FindProperty("damage");
        _attackSpeed = serializedObject.FindProperty("attackSpeed");
        _extraHealth = serializedObject.FindProperty("extraHealth");
    }

    public override void OnInspectorGUI()
    {
        serializedObject.Update();

        InventoryItemSO targetReference = (InventoryItemSO)target;

        EditorGUILayout.PropertyField(_itemName);
        EditorGUILayout.PropertyField(_itemType);

        if (targetReference.itemType == ItemType.Weapon)
        {
            EditorGUILayout.PropertyField(_damage);
            EditorGUILayout.PropertyField(_attackSpeed);
        }

        if (targetReference.itemType == ItemType.Equipment)
        {
            EditorGUILayout.PropertyField(_extraHealth);
        }

        serializedObject.ApplyModifiedProperties();
    }

}
