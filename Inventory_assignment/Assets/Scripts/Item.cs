using UnityEngine;

[System.Serializable]
public class Item
{
    public ItemSO data; 
    public bool isEquipped; 

    public Item(ItemSO data)
    {
        this.data = data;
        isEquipped = false;
    }
}
