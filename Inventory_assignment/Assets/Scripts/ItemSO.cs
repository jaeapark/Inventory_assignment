using UnityEngine;

[CreateAssetMenu(fileName = "NewItem", menuName = "Inventory/Item")]
public class ItemSO : ScriptableObject
{
    public Sprite icon;
    public bool isEquipable;

    public int atkBonus;
    public int defBonus;
}
